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
                .OrderBy(k => k.MaSize)
                .Select(k => new { k.MaSize, k.TenSize, k.TrangThai })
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

            kt.TenSize    = req.TenSize.Trim();
            kt.TrangThai  = req.TrangThai;
            await _db.SaveChangesAsync();
            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "C?p nh?t kích th??c thành công." });
        }

        // Soft delete — ng?ng kinh doanh kích th??c (không xóa c?ng)
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> NgungKinhDoanh(int id)
        {
            var kt = await _db.KichThuocs.FindAsync(id);
            if (kt == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm th?y kích th??c." });

            kt.TrangThai = false;
            await _db.SaveChangesAsync();
            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "?ã ng?ng kinh doanh kích th??c." });
        }
    }
}
