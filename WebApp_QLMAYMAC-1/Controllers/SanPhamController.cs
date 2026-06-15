using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp_QLMAYMAC_1.Data;
using WebApp_QLMAYMAC_1.DTOs;
using WebApp_QLMAYMAC_1.Models;

namespace WebApp_QLMAYMAC_1.Controllers
{
    /// <summary>
    /// Quản lý Sản phẩm — Admin (xem: tất cả vai trò)
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class SanPhamController : ControllerBase
    {
        private readonly AppDbContext _db;
        public SanPhamController(AppDbContext db) => _db = db;

        // GET api/sanpham?tuKhoa=&maLoai=  — tất cả vai trò xem được
        [HttpGet]
        public async Task<IActionResult> DanhSach([FromQuery] string? tuKhoa, [FromQuery] int? maLoai)
        {
            var query = _db.SanPhams
                .Include(sp => sp.LoaiSanPham)
                .Include(sp => sp.SanPham_MauSacs).ThenInclude(x => x.MauSac)
                .Include(sp => sp.SanPham_KichThuocs).ThenInclude(x => x.KichThuoc)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
                query = query.Where(sp => sp.TenSanPham.Contains(tuKhoa));
            if (maLoai.HasValue)
                query = query.Where(sp => sp.MaLoai == maLoai);

            var result = await query
                .OrderBy(sp => sp.MaSanPham)
                .Select(sp => new
                {
                    sp.MaSanPham,
                    sp.TenSanPham,
                    sp.MaLoai,
                    Loai         = sp.LoaiSanPham!.TenLoai,
                    sp.MoTa,
                    sp.DonViTinh,
                    TrangThai    = sp.TrangThai ? "Đang kinh doanh" : "Ngừng kinh doanh",
                    DanhSachMau  = sp.SanPham_MauSacs.Select(x => new { x.MaMau, x.MauSac!.TenMau }),
                    DanhSachSize = sp.SanPham_KichThuocs.Select(x => new { x.MaSize, x.KichThuoc!.TenSize })
                }).ToListAsync();

            return Ok(result);
        }

        // GET api/sanpham/{id}  ← ĐÃ SỬA: dùng Select tránh object cycle
        [HttpGet("{id}")]
        public async Task<IActionResult> ChiTiet(int id)
        {
            var result = await _db.SanPhams
                .Where(sp => sp.MaSanPham == id)
                .Select(sp => new
                {
                    sp.MaSanPham,
                    sp.TenSanPham,
                    sp.MaLoai,
                    Loai         = sp.LoaiSanPham!.TenLoai,
                    sp.MoTa,
                    sp.DonViTinh,
                    sp.NgayTao,
                    sp.NgayCapNhat,
                    TrangThai    = sp.TrangThai ? "Đang kinh doanh" : "Ngừng kinh doanh",
                    DanhSachMau  = sp.SanPham_MauSacs.Select(x => new { x.MaMau, x.MauSac!.TenMau, x.MauSac.MaHex }),
                    DanhSachSize = sp.SanPham_KichThuocs.Select(x => new { x.MaSize, x.KichThuoc!.TenSize })
                })
                .FirstOrDefaultAsync();

            return result == null
                ? NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy sản phẩm." })
                : Ok(result);
        }

        // POST api/sanpham  ← ĐÃ SỬA: dùng DTO thay vì entity thô
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Them([FromBody] ThemSanPhamRequest req)
        {
            // Kiểm tra loại sản phẩm tồn tại
            if (!await _db.LoaiSanPhams.AnyAsync(l => l.MaLoai == req.MaLoai))
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Loại sản phẩm không tồn tại." });

            var sp = new SanPham
            {
                TenSanPham = req.TenSanPham,
                MaLoai     = req.MaLoai,
                MoTa       = req.MoTa,
                DonViTinh  = req.DonViTinh,
                HinhAnh    = req.HinhAnh,
                TrangThai  = true
            };
            _db.SanPhams.Add(sp);
            await _db.SaveChangesAsync();

            // Gán màu sắc
            if (req.DanhSachMaMau.Any())
            {
                var mauSacs = req.DanhSachMaMau.Select(maMau => new SanPham_MauSac
                {
                    MaSanPham = sp.MaSanPham,
                    MaMau     = maMau
                });
                _db.SanPham_MauSacs.AddRange(mauSacs);
            }

            // Gán kích thước
            if (req.DanhSachMaSize.Any())
            {
                var kichThuocs = req.DanhSachMaSize.Select(maSize => new SanPham_KichThuoc
                {
                    MaSanPham = sp.MaSanPham,
                    MaSize    = maSize
                });
                _db.SanPham_KichThuocs.AddRange(kichThuocs);
            }

            await _db.SaveChangesAsync();

            return Ok(new ApiResponse
            {
                ThanhCong = true,
                ThongBao  = "Thêm sản phẩm thành công.",
                Data      = new { sp.MaSanPham }
            });
        }

        // PUT api/sanpham/{id}  ← ĐÃ SỬA: dùng DTO thay vì entity thô
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CapNhat(int id, [FromBody] CapNhatSanPhamRequest req)
        {
            var sp = await _db.SanPhams
                .Include(x => x.SanPham_MauSacs)
                .Include(x => x.SanPham_KichThuocs)
                .FirstOrDefaultAsync(x => x.MaSanPham == id);
            if (sp == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy sản phẩm." });

            sp.TenSanPham  = req.TenSanPham;
            sp.MaLoai      = req.MaLoai;
            sp.MoTa        = req.MoTa;
            sp.DonViTinh   = req.DonViTinh;
            sp.HinhAnh     = req.HinhAnh;
            sp.TrangThai   = req.TrangThai;
            sp.NgayCapNhat = DateTime.Now;

            // Cập nhật màu sắc: xóa cũ, thêm mới
            _db.SanPham_MauSacs.RemoveRange(sp.SanPham_MauSacs);
            if (req.DanhSachMaMau.Any())
                _db.SanPham_MauSacs.AddRange(
                    req.DanhSachMaMau.Select(maMau => new SanPham_MauSac { MaSanPham = id, MaMau = maMau }));

            // Cập nhật kích thước: xóa cũ, thêm mới
            _db.SanPham_KichThuocs.RemoveRange(sp.SanPham_KichThuocs);
            if (req.DanhSachMaSize.Any())
                _db.SanPham_KichThuocs.AddRange(
                    req.DanhSachMaSize.Select(maSize => new SanPham_KichThuoc { MaSanPham = id, MaSize = maSize }));

            await _db.SaveChangesAsync();
            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Cập nhật sản phẩm thành công." });
        }

        // DELETE api/sanpham/{id}  — Soft delete
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Xoa(int id)
        {
            var sp = await _db.SanPhams.FindAsync(id);
            if (sp == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy sản phẩm." });

            sp.TrangThai = false;
            await _db.SaveChangesAsync();

            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Đã ngừng kinh doanh sản phẩm." });
        }
    }
}
