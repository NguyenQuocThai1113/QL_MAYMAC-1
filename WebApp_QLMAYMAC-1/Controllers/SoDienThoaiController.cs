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
    public class SoDienThoaiController : ControllerBase
    {
        private readonly AppDbContext _db;
        public SoDienThoaiController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> GetDanhSach([FromQuery] int? maKh, [FromQuery] string? tuKhoa)
        {
            var query = _db.SoDienThoaiDoanhNghieps
                .Include(s => s.MaKhNavigation)
                .AsQueryable();

            if (maKh.HasValue)
                query = query.Where(s => s.MaKh == maKh.Value);

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                var tk = tuKhoa.Trim();
                query = query.Where(s => s.SoDienThoai.Contains(tk)
                                      || s.MaKhNavigation.TenKh.Contains(tk));
            }

            var result = await query.Select(s => new
            {
                s.MaSoDienThoai,
                s.MaKh,
                TenKhachHang = s.MaKhNavigation.TenKh,
                s.SoDienThoai
            }).ToListAsync();

            return Ok(new ApiResponse { ThanhCong = true, Data = result });
        }

        [HttpPost]
        [Authorize(Roles = "Admin - Admin, Bán hàng - Quản lý")]
        public async Task<IActionResult> Them([FromBody] ThemSoDienThoaiRequest req)
        {
            if (!ModelState.IsValid)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Dữ liệu không hợp lệ." });

            if (!await _db.KhachHangs.AnyAsync(k => k.MaKh == req.MaKh))
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy khách hàng." });

            var sdt = new SoDienThoaiDoanhNghiep
            {
                MaKh = req.MaKh,
                SoDienThoai = req.SoDienThoai
            };

            _db.SoDienThoaiDoanhNghieps.Add(sdt);
            await _db.SaveChangesAsync();

            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Thêm số điện thoại thành công." });
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin - Admin, Bán hàng - Quản lý")]
        public async Task<IActionResult> CapNhat(int id, [FromBody] ThemSoDienThoaiRequest req)
        {
            var sdt = await _db.SoDienThoaiDoanhNghieps.FindAsync(id);
            if (sdt == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy số điện thoại." });

            if (!await _db.KhachHangs.AnyAsync(k => k.MaKh == req.MaKh))
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy khách hàng." });

            // Cập nhật cả số điện thoại VÀ mã khách hàng (công ty)
            sdt.SoDienThoai = req.SoDienThoai;
            sdt.MaKh = req.MaKh;

            await _db.SaveChangesAsync();

            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Cập nhật số điện thoại thành công." });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin - Admin, Bán hàng - Quản lý")]
        public async Task<IActionResult> Xoa(int id)
        {
            var sdt = await _db.SoDienThoaiDoanhNghieps.FindAsync(id);
            if (sdt == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy số điện thoại." });

            if (await _db.DonDatHangs.AnyAsync(d => d.SoDienThoai == sdt.SoDienThoai))
                return BadRequest(new ApiResponse
                {
                    ThanhCong = false,
                    ThongBao = "Không thể xóa số điện thoại đã được sử dụng trong đơn hàng."
                });

            _db.SoDienThoaiDoanhNghieps.Remove(sdt);
            await _db.SaveChangesAsync();

            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Xóa số điện thoại thành công." });
        }
    }

    public class ThemSoDienThoaiRequest
    {
        public int MaKh { get; set; }
        public string SoDienThoai { get; set; } = null!;
    }
}