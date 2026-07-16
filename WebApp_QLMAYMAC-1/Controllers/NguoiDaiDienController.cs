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
    public class NguoiDaiDienController : ControllerBase
    {
        private readonly AppDbContext _db;
        public NguoiDaiDienController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> GetDanhSach([FromQuery] int? maKh, [FromQuery] string? tuKhoa)
        {
            var query = _db.NguoiDaiDiens
                .Include(n => n.MaKhNavigation)
                .AsQueryable();

            if (maKh.HasValue)
                query = query.Where(n => n.MaKh == maKh.Value);

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                var tk = tuKhoa.Trim();
                query = query.Where(n => n.TenNguoiDaiDien.Contains(tk)
                                      || n.MaKhNavigation.TenKh.Contains(tk));
            }

            var result = await query.Select(n => new
            {
                n.MaNguoiDaiDien,
                n.MaKh,
                TenKhachHang = n.MaKhNavigation.TenKh,
                n.TenNguoiDaiDien
            }).ToListAsync();

            return Ok(new ApiResponse { ThanhCong = true, Data = result });
        }

        [HttpPost]
        [Authorize(Roles = "Admin - Admin, Bán hàng - Quản lý")]
        public async Task<IActionResult> Them([FromBody] ThemNguoiDaiDienRequest req)
        {
            if (!ModelState.IsValid)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Dữ liệu không hợp lệ." });

            if (!await _db.KhachHangs.AnyAsync(k => k.MaKh == req.MaKh))
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy khách hàng." });

            var nguoi = new NguoiDaiDien
            {
                MaKh = req.MaKh,
                TenNguoiDaiDien = req.TenNguoiDaiDien
            };

            _db.NguoiDaiDiens.Add(nguoi);
            await _db.SaveChangesAsync();

            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Thêm người đại diện thành công." });
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin - Admin, Bán hàng - Quản lý")]
        public async Task<IActionResult> CapNhat(int id, [FromBody] ThemNguoiDaiDienRequest req)
        {
            var nguoi = await _db.NguoiDaiDiens.FindAsync(id);
            if (nguoi == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy người đại diện." });

            if (!await _db.KhachHangs.AnyAsync(k => k.MaKh == req.MaKh))
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy khách hàng." });

            // Cập nhật cả địa chỉ VÀ mã khách hàng (công ty)
            nguoi.MaKh = req.MaKh;
            nguoi.TenNguoiDaiDien = req.TenNguoiDaiDien;
            await _db.SaveChangesAsync();

            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Cập nhật người đại diện thành công." });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin - Admin, Bán hàng - Quản lý")]
        public async Task<IActionResult> Xoa(int id)
        {
            var nguoi = await _db.NguoiDaiDiens.FindAsync(id);
            if (nguoi == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy người đại diện." });

            if (await _db.DonDatHangs.AnyAsync(d => d.TenNguoiDaiDien == nguoi.TenNguoiDaiDien))
                return BadRequest(new ApiResponse
                {
                    ThanhCong = false,
                    ThongBao = "Không thể xóa người đại diện đã có trong đơn hàng."
                });

            _db.NguoiDaiDiens.Remove(nguoi);
            await _db.SaveChangesAsync();

            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Xóa người đại diện thành công." });
        }
    }

    public class ThemNguoiDaiDienRequest
    {
        public int MaKh { get; set; }
        public string TenNguoiDaiDien { get; set; } = null!;
    }
}