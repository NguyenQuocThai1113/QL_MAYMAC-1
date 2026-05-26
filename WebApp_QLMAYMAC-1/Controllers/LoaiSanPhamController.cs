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
    public class LoaiSanPhamController : ControllerBase
    {
        private readonly AppDbContext _db;
        public LoaiSanPhamController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> DanhSach()
        {
            var result = await _db.LoaiSanPhams
                .OrderBy(l => l.TenLoai)
                .Select(l => new { l.MaLoai, l.TenLoai, l.MoTa, l.TrangThai, l.NgayTao })
                .ToListAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ChiTiet(int id)
        {
            var loai = await _db.LoaiSanPhams.FindAsync(id);
            if (loai == null) return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm th?y lo?i s?n ph?m." });
            return Ok(new { loai.MaLoai, loai.TenLoai, loai.MoTa, loai.TrangThai, loai.NgayTao });
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Them([FromBody] ThemLoaiSanPhamRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.TenLoai))
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Tên lo?i không ???c ?? tr?ng." });

            bool trung = await _db.LoaiSanPhams.AnyAsync(l => l.TenLoai == req.TenLoai);
            if (trung)
                return Conflict(new ApiResponse { ThanhCong = false, ThongBao = "Tên lo?i ?ã t?n t?i." });

            var loai = new LoaiSanPham { TenLoai = req.TenLoai.Trim(), MoTa = req.MoTa?.Trim() };
            _db.LoaiSanPhams.Add(loai);
            await _db.SaveChangesAsync();
            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Thêm lo?i s?n ph?m thành công." });
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CapNhat(int id, [FromBody] CapNhatLoaiSanPhamRequest req)
        {
            var loai = await _db.LoaiSanPhams.FindAsync(id);
            if (loai == null) return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm th?y lo?i s?n ph?m." });

            bool trung = await _db.LoaiSanPhams.AnyAsync(l => l.TenLoai == req.TenLoai && l.MaLoai != id);
            if (trung)
                return Conflict(new ApiResponse { ThanhCong = false, ThongBao = "Tên lo?i ?ã t?n t?i." });

            loai.TenLoai = req.TenLoai.Trim();
            loai.MoTa = req.MoTa?.Trim();
            loai.TrangThai = req.TrangThai;
            await _db.SaveChangesAsync();
            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "C?p nh?t lo?i s?n ph?m thành công." });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Xoa(int id)
        {
            var loai = await _db.LoaiSanPhams.Include(l => l.SanPhams).FirstOrDefaultAsync(l => l.MaLoai == id);
            if (loai == null) return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm th?y lo?i s?n ph?m." });

            if (loai.SanPhams.Any())
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Không th? xóa lo?i ?ang có s?n ph?m." });

            _db.LoaiSanPhams.Remove(loai);
            await _db.SaveChangesAsync();
            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Xóa lo?i s?n ph?m thành công." });
        }
    }
}
