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
    public class DiaChiController : ControllerBase
    {
        private readonly AppDbContext _db;
        public DiaChiController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> GetDanhSach([FromQuery] int? maKh, [FromQuery] string? tuKhoa)
        {
            var query = _db.DiaChiDoanhNghieps
                .Include(d => d.MaKhNavigation)
                .AsQueryable();

            if (maKh.HasValue)
                query = query.Where(d => d.MaKh == maKh.Value);

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                var tk = tuKhoa.Trim();
                query = query.Where(d => d.DiaChi.Contains(tk)
                                      || d.MaKhNavigation.TenKh.Contains(tk));
            }

            var result = await query.Select(d => new
            {
                d.MaDiaChi,
                d.MaKh,
                TenKhachHang = d.MaKhNavigation.TenKh,
                d.DiaChi
            }).ToListAsync();

            return Ok(new ApiResponse { ThanhCong = true, Data = result });
        }

        [HttpPost]
        [Authorize(Roles = "Admin - Admin, Bán hàng - Quản lý")]
        public async Task<IActionResult> Them([FromBody] ThemDiaChiRequest req)
        {
            if (!ModelState.IsValid)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Dữ liệu không hợp lệ." });

            if (!await _db.KhachHangs.AnyAsync(k => k.MaKh == req.MaKh))
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy khách hàng." });

            var diaChi = new DiaChiDoanhNghiep
            {
                MaKh = req.MaKh,
                DiaChi = req.DiaChi
            };

            _db.DiaChiDoanhNghieps.Add(diaChi);
            await _db.SaveChangesAsync();

            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Thêm địa chỉ thành công." });
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin - Admin, Bán hàng - Quản lý")]
        public async Task<IActionResult> CapNhat(int id, [FromBody] ThemDiaChiRequest req)
        {
            var diaChi = await _db.DiaChiDoanhNghieps.FindAsync(id);
            if (diaChi == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy địa chỉ." });

            if (!await _db.KhachHangs.AnyAsync(k => k.MaKh == req.MaKh))
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy khách hàng." });

            // Cập nhật cả địa chỉ VÀ mã khách hàng (công ty)
            diaChi.DiaChi = req.DiaChi;
            diaChi.MaKh = req.MaKh;

            await _db.SaveChangesAsync();

            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Cập nhật địa chỉ thành công." });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin - Admin, Bán hàng - Quản lý")]
        public async Task<IActionResult> Xoa(int id)
        {
            var diaChi = await _db.DiaChiDoanhNghieps.FindAsync(id);
            if (diaChi == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy địa chỉ." });

            if (await _db.DonDatHangs.AnyAsync(d => d.DiaChiGiaoHang == diaChi.DiaChi))
                return BadRequest(new ApiResponse
                {
                    ThanhCong = false,
                    ThongBao = "Không thể xóa địa chỉ đã được sử dụng trong đơn hàng."
                });

            _db.DiaChiDoanhNghieps.Remove(diaChi);
            await _db.SaveChangesAsync();

            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Xóa địa chỉ thành công." });
        }
    }

    public class ThemDiaChiRequest
    {
        public int MaKh { get; set; }
        public string DiaChi { get; set; } = null!;
    }
}