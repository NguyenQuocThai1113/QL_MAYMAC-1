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

        //[HttpGet]
        //public async Task<IActionResult> DanhSach()
        //{
        //    var result = await _db.KichThuocs
        //        .OrderBy(k => k.MaKichThuoc)
        //        .Select(k => new { MaSize = k.MaKichThuoc, TenSize = k.TenKichThuoc, k.TrangThai })
        //        .ToListAsync();
        //    return Ok(result);
        //}

        [HttpGet]
        public async Task<IActionResult> DanhSach([FromQuery] string? tuKhoa) // Thêm tham số tuKhoa
        {
            var query = _db.KichThuocs.AsQueryable();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                var kw = tuKhoa.Trim().ToLower();

                // Xử lý từ khóa trạng thái
                bool isDangSuDung = "đang sử dụng".Contains(kw) || "đang".Contains(kw);
                bool isNgungSuDung = "ngừng sử dụng".Contains(kw) || "ngừng".Contains(kw) || "ngung".Contains(kw);

                query = query.Where(k =>
                    // Tìm theo Mã Kích thước (Ép kiểu int sang string)
                    k.MaKichThuoc.ToString().Contains(kw) ||
                    // Tìm theo Tên Kích thước
                    k.TenKichThuoc.ToLower().Contains(kw) ||
                    // Tìm theo Trạng thái
                    (isDangSuDung && k.TrangThai == 1) ||
                    (isNgungSuDung && k.TrangThai == 0)
                );
            }

            var result = await query
                .OrderBy(k => k.MaKichThuoc)
                .Select(k => new { MaSize = k.MaKichThuoc, TenSize = k.TenKichThuoc, k.TrangThai })
                .ToListAsync();

            return Ok(result);
        }

        [HttpPost]
        [Authorize(Roles = "Admin - Admin")]
        public async Task<IActionResult> Them([FromBody] ThemKichThuocRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.TenSize))
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Tên kích thước không được để trống." });

            bool trung = await _db.KichThuocs.AnyAsync(k => k.TenKichThuoc == req.TenSize.Trim());
            if (trung)
                return Conflict(new ApiResponse { ThanhCong = false, ThongBao = "Tên kích thước đã tồn tại." });

            var kt = new KichThuoc
            {
                TenKichThuoc = req.TenSize.Trim(),
                TrangThai = 1 // 1: Đang kinh doanh
            };

            _db.KichThuocs.Add(kt);
            await _db.SaveChangesAsync();
            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Thêm kích thước thành công." });
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin - Admin")]
        public async Task<IActionResult> CapNhat(int id, [FromBody] CapNhatKichThuocRequest req)
        {
            var kt = await _db.KichThuocs.FindAsync(id);
            if (kt == null) return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy kích thước." });

            bool trung = await _db.KichThuocs.AnyAsync(k => k.TenKichThuoc == req.TenSize.Trim() && k.MaKichThuoc != id);
            if (trung) return Conflict(new ApiResponse { ThanhCong = false, ThongBao = "Tên kích thước đã tồn tại." });

            kt.TenKichThuoc = req.TenSize.Trim();
            byte newStatus = req.TrangThai ? (byte)1 : (byte)0;

            // RÀNG BUỘC TẮT DÂY CHUYỀN
            if (kt.TrangThai == 1 && newStatus == 0)
            {
                await _db.SanPhamChiTiets.Where(spct => spct.MaKichThuoc == id)
                    .ExecuteUpdateAsync(s => s.SetProperty(p => p.TrangThai, (byte)0).SetProperty(p => p.NgayCapNhat, DateTime.Now));
            }

            kt.TrangThai = newStatus;
            await _db.SaveChangesAsync();
            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Cập nhật kích thước thành công." });
        }

        /*{
            "tenSize": "31",
            "trangThai": true
        }*/

        // Soft delete — ngừng kinh doanh kích thước (không xóa cứng)
        // Cascading: tự động ngừng kinh doanh tất cả Sản phẩm Chi tiết dùng kích thước này
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin - Admin")]
        public async Task<IActionResult> NgungKinhDoanh(int id)
        {
            var kt = await _db.KichThuocs.FindAsync(id);
            if (kt == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy kích thước." });

            kt.TrangThai = 0;

            // Ngừng kinh doanh tất cả Sản phẩm Chi tiết đang dùng kích thước này
            await _db.SanPhamChiTiets
                .Where(spct => spct.MaKichThuoc == id)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(p => p.TrangThai, (byte)0)
                    .SetProperty(p => p.NgayCapNhat, DateTime.Now));

            await _db.SaveChangesAsync();
            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Đã ngừng kinh doanh kích thước và toàn bộ Sản phẩm Chi tiết liên quan." });
        }
    }
}
