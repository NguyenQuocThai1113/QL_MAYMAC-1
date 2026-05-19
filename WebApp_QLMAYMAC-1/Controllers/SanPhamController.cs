using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp_QLMAYMAC_1.Data;
using WebApp_QLMAYMAC_1.DTOs;
using WebApp_QLMAYMAC_1.Models;

namespace WebApp_QLMAYMAC_1.Controllers
{
    /// <summary>
    /// Qu?n lý S?n ph?m — Admin
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class SanPhamController : ControllerBase
    {
        private readonly AppDbContext _db;
        public SanPhamController(AppDbContext db) => _db = db;

        // GET api/sanpham?tuKhoa=&maLoai=
        [HttpGet]
        [Authorize]   // T?t c? vai trò ???c xem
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

            var result = await query.OrderBy(sp => sp.LoaiSanPham!.TenLoai).ThenBy(sp => sp.TenSanPham)
                .Select(sp => new
                {
                    sp.MaSanPham,
                    sp.TenSanPham,
                    Loai        = sp.LoaiSanPham!.TenLoai,
                    sp.MoTa,
                    sp.DonViTinh,
                    TrangThai   = sp.TrangThai ? "Đang kinh doanh" : "Ngừng kinh doanh",
                    DanhSachMau  = sp.SanPham_MauSacs.Select(x => x.MauSac!.TenMau),
                    DanhSachSize = sp.SanPham_KichThuocs.Select(x => x.KichThuoc!.TenSize)
                }).ToListAsync();

            return Ok(result);
        }

        // GET api/sanpham/{id}
        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> ChiTiet(int id)
        {
            var sp = await _db.SanPhams
                .Include(x => x.LoaiSanPham)
                .Include(x => x.SanPham_MauSacs).ThenInclude(x => x.MauSac)
                .Include(x => x.SanPham_KichThuocs).ThenInclude(x => x.KichThuoc)
                .FirstOrDefaultAsync(x => x.MaSanPham == id);

            return sp == null ? NotFound() : Ok(sp);
        }

        // POST api/sanpham
        [HttpPost]
        public async Task<IActionResult> Them([FromBody] SanPham sp)
        {
            _db.SanPhams.Add(sp);
            await _db.SaveChangesAsync();
            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Thêm sản phẩm thành công.", Data = new { sp.MaSanPham } });
        }

        // PUT api/sanpham/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> CapNhat(int id, [FromBody] SanPham model)
        {
            var sp = await _db.SanPhams.FindAsync(id);
            if (sp == null) return NotFound();

            sp.TenSanPham = model.TenSanPham;
            sp.MaLoai     = model.MaLoai;
            sp.MoTa       = model.MoTa;
            sp.DonViTinh  = model.DonViTinh;
            sp.TrangThai  = model.TrangThai;
            await _db.SaveChangesAsync();

            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Cập nhật sản phẩm thành công." });
        }

        // DELETE api/sanpham/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Xoa(int id)
        {
            var sp = await _db.SanPhams.FindAsync(id);
            if (sp == null) return NotFound();

            // Soft delete (đổi TrangThai)
            sp.TrangThai = false;
            await _db.SaveChangesAsync();

            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Đã ngừng kinh doanh sản phẩm." });
        }
    }
}
