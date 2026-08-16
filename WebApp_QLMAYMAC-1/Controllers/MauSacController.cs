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

        //[HttpGet]
        //public async Task<IActionResult> DanhSach()
        //{
        //    var result = await _db.MauSacs
        //        .OrderBy(m => m.MaMau)
        //        .Select(m => new { m.MaMau, m.TenMau, m.TrangThai })
        //        .ToListAsync();
        //    return Ok(result);
        //}


        [HttpGet]
        public async Task<IActionResult> DanhSach([FromQuery] string? tuKhoa) // Thêm tham số
        {
            var query = _db.MauSacs.AsQueryable();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                var kw = tuKhoa.Trim().ToLower();

                // Xử lý từ khóa trạng thái
                bool isDangSuDung = "đang sử dụng".Contains(kw) || "đang".Contains(kw);
                bool isNgungSuDung = "ngừng sử dụng".Contains(kw) || "ngừng".Contains(kw) || "ngung".Contains(kw);

                query = query.Where(m =>
                    // Tìm theo Mã (Ép kiểu int sang string)
                    m.MaMau.ToString().Contains(kw) ||
                    // Tìm theo Tên
                    m.TenMau.ToLower().Contains(kw) ||
                    // Tìm theo Trạng thái
                    (isDangSuDung && m.TrangThai == 1) ||
                    (isNgungSuDung && m.TrangThai == 0)
                );
            }

            var result = await query
                .OrderBy(m => m.MaMau)
                .Select(m => new { m.MaMau, m.TenMau, m.TrangThai })
                .ToListAsync();

            return Ok(result);
        }

        [HttpPost]
        [Authorize(Roles = "Admin - Admin")]
        public async Task<IActionResult> Them([FromBody] ThemMauSacRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.TenMau))
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Tên màu không được để trống." });

            bool trung = await _db.MauSacs.AnyAsync(m => m.TenMau == req.TenMau.Trim());
            if (trung)
                return Conflict(new ApiResponse { ThanhCong = false, ThongBao = "Tên màu đã tồn tại." });

            var mau = new MauSac 
            { 
                TenMau = req.TenMau.Trim(),
                TrangThai = 1 // 1: Đang hoạt động
            };
            _db.MauSacs.Add(mau);
            await _db.SaveChangesAsync();
            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Thêm màu sắc thành công." });
        }

        //[HttpPut("{id}")]
        //[Authorize(Roles = "Admin - Admin")]
        //public async Task<IActionResult> CapNhat(int id, [FromBody] CapNhatMauSacRequest req)
        //{
        //    var mau = await _db.MauSacs.FindAsync(id);
        //    if (mau == null)
        //        return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy màu sắc." });

        //    bool trung = await _db.MauSacs.AnyAsync(m => m.TenMau == req.TenMau.Trim() && m.MaMau != id);
        //    if (trung)
        //        return Conflict(new ApiResponse { ThanhCong = false, ThongBao = "Tên màu đã tồn tại." });

        //    mau.TenMau = req.TenMau.Trim();
        //    mau.TrangThai = req.TrangThai ? (byte)1 : (byte)0;
        //    await _db.SaveChangesAsync();
        //    return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Cập nhật màu sắc thành công." });
        //}

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin - Admin")]
        public async Task<IActionResult> CapNhat(int id, [FromBody] CapNhatMauSacRequest req)
        {
            var mau = await _db.MauSacs.FindAsync(id);
            if (mau == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy màu sắc." });

            bool trung = await _db.MauSacs.AnyAsync(m => m.TenMau == req.TenMau.Trim() && m.MaMau != id);
            if (trung)
                return Conflict(new ApiResponse { ThanhCong = false, ThongBao = "Tên màu đã tồn tại." });

            mau.TenMau = req.TenMau.Trim();
            byte newStatus = req.TrangThai ? (byte)1 : (byte)0;

            // RÀNG BUỘC TẮT DÂY CHUYỀN
            if (mau.TrangThai == 1 && newStatus == 0)
            {
                await _db.SanPhamChiTiets.Where(spct => spct.MaMau == id)
                    .ExecuteUpdateAsync(s => s
                        .SetProperty(p => p.TrangThai, (byte)0)
                        .SetProperty(p => p.NgayCapNhat, DateTime.Now));
            }

            mau.TrangThai = newStatus;
            await _db.SaveChangesAsync();
            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Cập nhật màu sắc thành công." });
        }




        // Soft delete — ngừng kinh doanh màu sắc (không xóa cứng)
        // Cascading: tự động ngừng kinh doanh tất cả Sản phẩm Chi tiết dùng màu này
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin - Admin")]
        public async Task<IActionResult> NgungKinhDoanh(int id)
        {
            var mau = await _db.MauSacs.FindAsync(id);
            if (mau == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy màu sắc." });

            mau.TrangThai = 0;

            // Ngừng kinh doanh tất cả Sản phẩm Chi tiết đang dùng màu này
            await _db.SanPhamChiTiets
                .Where(spct => spct.MaMau == id)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(p => p.TrangThai, (byte)0)
                    .SetProperty(p => p.NgayCapNhat, DateTime.Now));

            await _db.SaveChangesAsync();
            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Đã ngừng kinh doanh màu sắc và toàn bộ Sản phẩm Chi tiết liên quan." });
        }
    }
}
