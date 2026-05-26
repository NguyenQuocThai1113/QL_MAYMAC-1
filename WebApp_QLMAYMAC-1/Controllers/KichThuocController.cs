using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp_QLMAYMAC_1.Data;
using WebApp_QLMAYMAC_1.DTOs;
using WebApp_QLMAYMAC_1.Models;

namespace WebApp_QLMAYMAC_1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class KichThuocController : ControllerBase
    {
        private readonly AppDbContext _db;
        public KichThuocController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> DanhSach()
        {
            var result = await _db.KichThuocs
                .OrderBy(k => k.TenSize)
                .Select(k => new { k.MaSize, k.TenSize })
                .ToListAsync();
            return Ok(result);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Them([FromBody] ThemKichThuocRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.TenSize))
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Tên kích th??c không ???c ?? tr?ng." });

            bool trung = await _db.KichThuocs.AnyAsync(k => k.TenSize == req.TenSize);
            if (trung)
                return Conflict(new ApiResponse { ThanhCong = false, ThongBao = "Tên kích th??c ?ã t?n t?i." });

            _db.KichThuocs.Add(new KichThuoc { TenSize = req.TenSize.Trim() });
            await _db.SaveChangesAsync();
            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Thêm kích th??c thành công." });
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CapNhat(int id, [FromBody] CapNhatKichThuocRequest req)
        {
            var kt = await _db.KichThuocs.FindAsync(id);
            if (kt == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm th?y kích th??c." });

            bool trung = await _db.KichThuocs.AnyAsync(k => k.TenSize == req.TenSize && k.MaSize != id);
            if (trung)
                return Conflict(new ApiResponse { ThanhCong = false, ThongBao = "Tên kích th??c ?ã t?n t?i." });

            kt.TenSize = req.TenSize.Trim();
            await _db.SaveChangesAsync();
            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "C?p nh?t kích th??c thành công." });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Xoa(int id)
        {
            var kt = await _db.KichThuocs
                .Include(k => k.SanPham_KichThuocs)
                .FirstOrDefaultAsync(k => k.MaSize == id);
            if (kt == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm th?y kích th??c." });

            if (kt.SanPham_KichThuocs.Any())
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Không th? xóa kích th??c ?ang ???c dùng b?i s?n ph?m." });

            _db.KichThuocs.Remove(kt);
            await _db.SaveChangesAsync();
            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Xóa kích th??c thành công." });
        }
    }
}
