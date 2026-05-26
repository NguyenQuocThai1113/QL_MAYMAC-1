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
    public class MauSacController : ControllerBase
    {
        private readonly AppDbContext _db;
        public MauSacController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> DanhSach()
        {
            var result = await _db.MauSacs
                .OrderBy(m => m.TenMau)
                .Select(m => new { m.MaMau, m.TenMau, m.MaHex })
                .ToListAsync();
            return Ok(result);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Them([FromBody] ThemMauSacRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.TenMau))
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Tên màu không ???c ?? tr?ng." });

            bool trung = await _db.MauSacs.AnyAsync(m => m.TenMau == req.TenMau);
            if (trung)
                return Conflict(new ApiResponse { ThanhCong = false, ThongBao = "Tên màu ?ã t?n t?i." });

            // Validate MaHex n?u có
            if (!string.IsNullOrWhiteSpace(req.MaHex) && !System.Text.RegularExpressions.Regex.IsMatch(req.MaHex, @"^#([0-9A-Fa-f]{6})$"))
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Mã Hex không h?p l? (ví d?: #FF5733)." });

            var mau = new MauSac { TenMau = req.TenMau.Trim(), MaHex = req.MaHex?.Trim().ToUpper() };
            _db.MauSacs.Add(mau);
            await _db.SaveChangesAsync();
            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Thêm màu s?c thành công." });
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CapNhat(int id, [FromBody] CapNhatMauSacRequest req)
        {
            var mau = await _db.MauSacs.FindAsync(id);
            if (mau == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm th?y màu s?c." });

            bool trung = await _db.MauSacs.AnyAsync(m => m.TenMau == req.TenMau && m.MaMau != id);
            if (trung)
                return Conflict(new ApiResponse { ThanhCong = false, ThongBao = "Tên màu ?ã t?n t?i." });

            if (!string.IsNullOrWhiteSpace(req.MaHex) && !System.Text.RegularExpressions.Regex.IsMatch(req.MaHex, @"^#([0-9A-Fa-f]{6})$"))
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Mã Hex không h?p l? (ví d?: #FF5733)." });

            mau.TenMau = req.TenMau.Trim();
            mau.MaHex  = string.IsNullOrWhiteSpace(req.MaHex) ? null : req.MaHex.Trim().ToUpper();
            await _db.SaveChangesAsync();
            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "C?p nh?t màu s?c thành công." });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Xoa(int id)
        {
            var mau = await _db.MauSacs
                .Include(m => m.SanPham_MauSacs)
                .FirstOrDefaultAsync(m => m.MaMau == id);
            if (mau == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm th?y màu s?c." });

            if (mau.SanPham_MauSacs.Any())
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Không th? xóa màu ?ang ???c dùng b?i s?n ph?m." });

            _db.MauSacs.Remove(mau);
            await _db.SaveChangesAsync();
            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Xóa màu s?c thành công." });
        }
    }
}
