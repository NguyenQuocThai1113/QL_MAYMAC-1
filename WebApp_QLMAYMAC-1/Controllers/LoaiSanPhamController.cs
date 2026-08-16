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
        [Authorize(Roles = "Admin - Admin, Sản xuất - Quản lý, Kiểm định Chất lượng - Quản lý, Bán hàng - Quản lý, Kho - Quản lý, Giao hàng - Quản lý")]
        public async Task<IActionResult> DanhSach([FromQuery] string? tuKhoa) // <-- Thêm tham số ở đây
        {
            var query = _db.LoaiSanPhams.AsQueryable();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                var keyword = tuKhoa.Trim().ToLower();

                // Chuẩn bị biến map trạng thái (1 = Đang kinh doanh, 0 = Ngừng)
                bool isDangKD = "đang kinh doanh".Contains(keyword) || "đang".Contains(keyword);
                bool isNgungKD = "ngừng kinh doanh".Contains(keyword) || "ngừng".Contains(keyword) || "ngung".Contains(keyword);

                query = query.Where(l =>
                    // Tìm theo Mã loại (phải ép kiểu int sang string)
                    l.MaLoai.ToString().Contains(keyword) ||
                    // Tìm theo Tên loại
                    l.TenLoai.ToLower().Contains(keyword) ||
                    // Tìm theo Mô tả (check null trước khi ToLower)
                    (l.MoTa != null && l.MoTa.ToLower().Contains(keyword)) ||
                    // Tìm theo trạng thái
                    (isDangKD && l.TrangThai == 1) ||
                    (isNgungKD && l.TrangThai == 0)
                );
            }

            var result = await query
                .OrderBy(l => l.MaLoai)
                .Select(l => new { l.MaLoai, l.TenLoai, l.MoTa, l.TrangThai, l.NgayTao })
                .ToListAsync();

            return Ok(result);
        }
        //public async Task<IActionResult> DanhSach()
        //{
        //    var result = await _db.LoaiSanPhams
        //        .OrderBy(l => l.MaLoai)
        //        .Select(l => new { l.MaLoai, l.TenLoai, l.MoTa, l.TrangThai, l.NgayTao })
        //        .ToListAsync();
        //    return Ok(result);
        //}

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin - Admin, Sản xuất - Quản lý, Kiểm định Chất lượng - Quản lý, Bán hàng - Quản lý")]
        public async Task<IActionResult> ChiTiet(int id)
        {
            var loai = await _db.LoaiSanPhams.FindAsync(id);
            if (loai == null) return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy loại sản phẩm." });
            return Ok(new { loai.MaLoai, loai.TenLoai, loai.MoTa, loai.TrangThai, loai.NgayTao });
        }

        [HttpPost]
        [Authorize(Roles = "Admin - Admin")]
        public async Task<IActionResult> Them([FromBody] ThemLoaiSanPhamRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.TenLoai))
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Tên loại không được để trống." });

            bool trung = await _db.LoaiSanPhams.AnyAsync(l => l.TenLoai == req.TenLoai);
            if (trung)
                return Conflict(new ApiResponse { ThanhCong = false, ThongBao = "Tên loại đã tồn tại." });

            var loai = new LoaiSanPham
            {
                TenLoai = req.TenLoai.Trim(),
                MoTa = req.MoTa?.Trim(),
                TrangThai = req.TrangThai ? (byte)1 : (byte)0,
                NgayTao = DateTime.Now
            };
            _db.LoaiSanPhams.Add(loai);
            await _db.SaveChangesAsync();
            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Thêm loại sản phẩm thành công." });
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin - Admin")]
        public async Task<IActionResult> CapNhat(int id, [FromBody] CapNhatLoaiSanPhamRequest req)
        {
            var loai = await _db.LoaiSanPhams.FindAsync(id);
            if (loai == null) return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy loại sản phẩm." });

            bool trung = await _db.LoaiSanPhams.AnyAsync(l => l.TenLoai == req.TenLoai && l.MaLoai != id);
            if (trung)
                return Conflict(new ApiResponse { ThanhCong = false, ThongBao = "Tên loại đã tồn tại." });

            loai.TenLoai = req.TenLoai.Trim();
            loai.MoTa = req.MoTa?.Trim();

            byte newStatus = req.TrangThai ? (byte)1 : (byte)0;

            // RÀNG BUỘC 1: Nếu đang từ "Đang kinh doanh" (1) chuyển sang "Ngừng kinh doanh" (0) -> Tắt dây chuyền
            if (loai.TrangThai == 1 && newStatus == 0)
            {
                await _db.SanPhams.Where(sp => sp.MaLoai == id)
                    .ExecuteUpdateAsync(s => s.SetProperty(p => p.TrangThai, (byte)0).SetProperty(p => p.NgayCapNhat, DateTime.Now));

                await _db.SanPhamChiTiets.Where(spct => spct.MaSpNavigation.MaLoai == id)
                    .ExecuteUpdateAsync(s => s.SetProperty(p => p.TrangThai, (byte)0).SetProperty(p => p.NgayCapNhat, DateTime.Now));
            }

            loai.TrangThai = newStatus;
            await _db.SaveChangesAsync();
            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Cập nhật loại sản phẩm thành công." });
        }

        // Soft delete — ngừng kinh doanh loại sản phẩm (KHÔNG xóa cứng theo Usecase)
        // Cascading: tự động ngừng kinh doanh tất cả Sản phẩm và Sản phẩm Chi tiết thuộc Loại này
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin - Admin")]
        public async Task<IActionResult> NgungKinhDoanh(int id)
        {
            var loai = await _db.LoaiSanPhams.FindAsync(id);
            if (loai == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy loại sản phẩm." });

            // Dùng ExecuteUpdateAsync() để sửa trực tiếp trên Database siêu tốc:
            // 1. Ngừng kinh doanh Loại
            loai.TrangThai = 0;

            // 2. Tự động ngừng kinh doanh tất cả Sản Phẩm thuộc Loại này
            await _db.SanPhams
                .Where(sp => sp.MaLoai == id)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(p => p.TrangThai, (byte)0)
                    .SetProperty(p => p.NgayCapNhat, DateTime.Now));

            // 3. Tự động ngừng kinh doanh tất cả Sản phẩm Chi tiết (SPCT) thuộc các Sản Phẩm trên
            await _db.SanPhamChiTiets
                .Where(spct => spct.MaSpNavigation.MaLoai == id) // EF tự hiểu Join sang bảng SanPham
                .ExecuteUpdateAsync(s => s
                    .SetProperty(p => p.TrangThai, (byte)0)
                    .SetProperty(p => p.NgayCapNhat, DateTime.Now));

            await _db.SaveChangesAsync(); // Lưu lại thay đổi của 'loai'
            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Đã ngừng kinh doanh loại sản phẩm và toàn bộ Sản phẩm, Sản phẩm Chi tiết liên quan." });
        }
    }
}