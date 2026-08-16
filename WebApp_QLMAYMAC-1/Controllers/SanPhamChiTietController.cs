using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using WebApp_QLMAYMAC_1.Data;
using WebApp_QLMAYMAC_1.DTOs;
using WebApp_QLMAYMAC_1.Models;

namespace WebApp_QLMAYMAC_1.Controllers
{
    /// <summary>
    /// Request DTO để thêm sản phẩm chi tiết (Biến thể sản phẩm)
    /// </summary>
    public class ThemSanPhamChiTietDto
    {
        public string MaSanPham { get; set; } = null!;
        public int MaMau { get; set; }
        public int MaKichThuoc { get; set; }
        public string? TenSpct { get; set; } // Nếu để trống, hệ thống tự động sinh: "[TenSanPham] - [TenMau] - [TenKichThuoc]"
        public byte TrangThai { get; set; } = 1; // 0: Ngừng kinh doanh, 1: Đang kinh doanh
    }

    /// <summary>
    /// Request DTO để cập nhật sản phẩm chi tiết
    /// </summary>
    public class CapNhatSanPhamChiTietDto
    {
        public int MaMau { get; set; }
        public int MaKichThuoc { get; set; }
        public string? TenSpct { get; set; }
        public byte TrangThai { get; set; } = 1;
    }

    /// <summary>
    /// Quản lý Sản phẩm Chi tiết — Admin (Admin - Admin)
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class SanPhamChiTietController : ControllerBase
    {
        private readonly AppDbContext _db;

        public SanPhamChiTietController(AppDbContext db)
        {
            _db = db;
        }

        // GET api/sanphamchitiet — Xem danh sách và tìm kiếm biến thể (Mọi User đều xem được)
        [HttpGet]
        public async Task<IActionResult> DanhSach(
            [FromQuery] string? tuKhoa,
            [FromQuery] string? maSanPham,
            [FromQuery] int? maMau,
            [FromQuery] int? maKichThuoc,
            [FromQuery] byte? trangThai)
        {
            var query = _db.SanPhamChiTiets
                .Include(s => s.MaSpNavigation).ThenInclude(sp => sp.MaLoaiNavigation)
                .Include(s => s.MaMauNavigation)
                .Include(s => s.MaKichThuocNavigation)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                var kw = tuKhoa.Trim().ToLower();

                // Chuẩn bị biến map trạng thái (1 = Đang kinh doanh, 0 = Ngừng)
                bool isDangKD = "đang kinh doanh".Contains(kw) || "đang".Contains(kw);
                bool isNgungKD = "ngừng kinh doanh".Contains(kw) || "đã ngừng kinh doanh".Contains(kw) || "ngừng".Contains(kw) || "ngung".Contains(kw);

                query = query.Where(s =>
                    s.TenSpct.ToLower().Contains(kw) ||
                    s.MaSpct.ToLower().Contains(kw) ||
                    (isDangKD && s.TrangThai == 1) ||
                    (isNgungKD && s.TrangThai == 0)
                );
            }

            if (!string.IsNullOrWhiteSpace(maSanPham))
            {
                query = query.Where(s => s.MaSp == maSanPham.Trim());
            }

            if (maMau.HasValue)
            {
                query = query.Where(s => s.MaMau == maMau.Value);
            }

            if (maKichThuoc.HasValue)
            {
                query = query.Where(s => s.MaKichThuoc == maKichThuoc.Value);
            }

            if (trangThai.HasValue)
            {
                query = query.Where(s => s.TrangThai == trangThai.Value);
            }

            var result = await query
                .OrderBy(s => s.MaSpct)
                .Select(s => new
                {
                    s.MaSpct,
                    s.MaSp,
                    TenSanPham   = s.MaSpNavigation.TenSp,
                    TenLoai      = s.MaSpNavigation.MaLoaiNavigation.TenLoai,
                    s.TenSpct,
                    s.MaMau,
                    TenMau       = s.MaMauNavigation.TenMau,
                    s.MaKichThuoc,
                    TenKichThuoc = s.MaKichThuocNavigation.TenKichThuoc,
                    s.TrangThai,
                    TenTrangThai = s.TrangThai == 1 ? "Đang kinh doanh" : "Đã ngừng kinh doanh",
                    s.NgayTao,
                    s.NgayCapNhat
                }).ToListAsync();

            return Ok(result);
        }

        // GET api/sanphamchitiet/{id} — Chi tiết Sản phẩm chi tiết
        [HttpGet("{id}")]
        public async Task<IActionResult> ChiTiet(string id)
        {
            var s = await _db.SanPhamChiTiets
                .Include(s => s.MaSpNavigation).ThenInclude(sp => sp.MaLoaiNavigation)
                .Include(s => s.MaMauNavigation)
                .Include(s => s.MaKichThuocNavigation)
                .FirstOrDefaultAsync(s => s.MaSpct == id);

            if (s == null)
            {
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy sản phẩm chi tiết." });
            }

            return Ok(new
            {
                s.MaSpct,
                s.MaSp,
                TenSanPham   = s.MaSpNavigation.TenSp,
                MaLoai       = s.MaSpNavigation.MaLoai,
                TenLoai      = s.MaSpNavigation.MaLoaiNavigation.TenLoai,
                s.TenSpct,
                s.MaMau,
                TenMau       = s.MaMauNavigation.TenMau,
                s.MaKichThuoc,
                TenKichThuoc = s.MaKichThuocNavigation.TenKichThuoc,
                s.TrangThai,
                TenTrangThai = s.TrangThai == 1 ? "Đang kinh doanh" : "Đã ngừng kinh doanh",
                s.NgayTao,
                s.NgayCapNhat
            });
        }

        // POST api/sanphamchitiet — Tạo biến thể mới (Chỉ Admin)
        [HttpPost]
        [Authorize(Roles = "Admin - Admin")]
        public async Task<IActionResult> Them([FromBody] ThemSanPhamChiTietDto req)
        {
            if (string.IsNullOrWhiteSpace(req.MaSanPham))
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Mã sản phẩm không được để trống." });

            var sanPham = await _db.SanPhams
                .Include(sp => sp.MaLoaiNavigation)
                .FirstOrDefaultAsync(sp => sp.MaSp == req.MaSanPham);

            if (sanPham == null)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Sản phẩm gốc không tồn tại." });

            var mau = await _db.MauSacs.FindAsync(req.MaMau);
            if (mau == null || mau.TrangThai != 1)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Màu sắc không hợp lệ hoặc đã ngừng hoạt động." });

            var kichThuoc = await _db.KichThuocs.FindAsync(req.MaKichThuoc);
            if (kichThuoc == null || kichThuoc.TrangThai != 1)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Kích thước không hợp lệ hoặc đã ngừng hoạt động." });

            // Kiểm tra trùng lặp biến thể sản phẩm trong DB
            var isDuplicate = await _db.SanPhamChiTiets
                .AnyAsync(s => s.MaSp == req.MaSanPham && s.MaMau == req.MaMau && s.MaKichThuoc == req.MaKichThuoc);

            if (isDuplicate)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Sản phẩm chi tiết với màu sắc và kích cỡ trùng khớp đã tồn tại." });

            // Tạo mã MaSpct char(9) = MaSanPham(5 ký tự đại diện cho mã loại và mã sp) + 4 ký tự tự tăng
            string prefix = req.MaSanPham.Trim();
            var existingIds = await _db.SanPhamChiTiets
                .Where(s => s.MaSpct.StartsWith(prefix))
                .Select(s => s.MaSpct)
                .ToListAsync();

            int nextNum = existingIds
                .Select(id => id.Length == 9 && int.TryParse(id.Substring(5), out int num) ? num : 0)
                .DefaultIfEmpty(0)
                .Max() + 1;

            string maSpct = $"{prefix}{nextNum:D4}";

            // Tự tạo tên sản phẩm chi tiết chuẩn nếu không chỉ định giá trị
            string tenSpct = !string.IsNullOrWhiteSpace(req.TenSpct)
                ? req.TenSpct.Trim()
                : $"{sanPham.TenSp} - {mau.TenMau} - {kichThuoc.TenKichThuoc}";

            var spct = new SanPhamChiTiet
            {
                MaSpct       = maSpct,
                MaSp    = req.MaSanPham,
                MaMau        = req.MaMau,
                MaKichThuoc  = req.MaKichThuoc,
                TenSpct      = tenSpct,
                TrangThai    = req.TrangThai,
                NgayTao      = DateTime.Now,
                NgayCapNhat  = DateTime.Now
            };

            _db.SanPhamChiTiets.Add(spct);
            await _db.SaveChangesAsync();

            return Ok(new ApiResponse
            {
                ThanhCong = true,
                ThongBao  = "Tạo sản phẩm chi tiết thành công.",
                Data      = new { MaSpct = maSpct }
            });
        }

        // PUT api/sanphamchitiet/{id} — Cập nhật thông tin chi tiết (Chỉ Admin) (Ngoại trừ MaSpct)
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin - Admin")]
        public async Task<IActionResult> CapNhat(string id, [FromBody] CapNhatSanPhamChiTietDto req)
        {
            var spct = await _db.SanPhamChiTiets.FindAsync(id);
            if (spct == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy sản phẩm chi tiết." });

            var mau = await _db.MauSacs.FindAsync(req.MaMau);
            if (mau == null || mau.TrangThai != 1)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Màu sắc không hợp lệ hoặc đã ngừng hoạt động." });

            var kichThuoc = await _db.KichThuocs.FindAsync(req.MaKichThuoc);
            if (kichThuoc == null || kichThuoc.TrangThai != 1)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Kích thước không hợp lệ hoặc đã ngừng hoạt động." });

            // RÀNG BUỘC CHẶN BẬT (Khi người dùng đổi trạng thái thành 1)
            if (req.TrangThai == 1)
            {
                // Lấy Sản phẩm và kèm theo cả Loại sản phẩm để kiểm tra 1 thể
                var sanPhamCha = await _db.SanPhams.Include(s => s.MaLoaiNavigation).FirstOrDefaultAsync(s => s.MaSp == spct.MaSp);

                if (sanPhamCha != null && sanPhamCha.TrangThai == 0)
                    return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Sản phẩm gốc đang ngừng kinh doanh." });

                if (sanPhamCha != null && sanPhamCha.MaLoaiNavigation.TrangThai == 0)
                    return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Loại sản phẩm này đang ngừng kinh doanh." });

                if (mau.TrangThai == 0)
                    return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Màu sắc này đang ngừng kinh doanh." });

                if (kichThuoc.TrangThai == 0)
                    return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Kích thước này đang ngừng kinh doanh." });
            }


            // Kiểm tra trùng lặp với bản ghi khác của cùng sản phẩm gốc
            var isDuplicate = await _db.SanPhamChiTiets
                .AnyAsync(s => s.MaSpct != id && s.MaSp == spct.MaSp && s.MaMau == req.MaMau && s.MaKichThuoc == req.MaKichThuoc);

            if (isDuplicate)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Đã tồn tại biến thể khác trùng khớp màu và kích thước của sản phẩm này." });

            string tenSpct;
            if (!string.IsNullOrWhiteSpace(req.TenSpct))
            {
                tenSpct = req.TenSpct.Trim();
            }
            else
            {
                var sanPham = await _db.SanPhams.FindAsync(spct.MaSp);
                tenSpct = $"{sanPham?.TenSp ?? ""} - {mau.TenMau} - {kichThuoc.TenKichThuoc}";
            }

            spct.MaMau       = req.MaMau;
            spct.MaKichThuoc  = req.MaKichThuoc;
            spct.TenSpct      = tenSpct;
            spct.TrangThai    = req.TrangThai;
            spct.NgayCapNhat  = DateTime.Now;

            await _db.SaveChangesAsync();

            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Cập nhật sản phẩm chi tiết thành công." });
        }

        // DELETE api/sanphamchitiet/{id} — Xóa mềm (Đổi trạng thái về ngừng hoạt động)
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin - Admin")]
        public async Task<IActionResult> Xoa(string id)
        {
            var spct = await _db.SanPhamChiTiets.FindAsync(id);
            if (spct == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy sản phẩm chi tiết." });

            spct.TrangThai   = 0; // 0: Đã ngừng kinh doanh
            spct.NgayCapNhat = DateTime.Now;

            await _db.SaveChangesAsync();

            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Đã cập nhật trạng thái ngừng kinh doanh sản phẩm chi tiết này." });
        }
    }
}
