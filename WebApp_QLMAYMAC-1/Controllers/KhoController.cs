using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp_QLMAYMAC_1.Data;
using WebApp_QLMAYMAC_1.DTOs;

namespace WebApp_QLMAYMAC_1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Ban Giám đốc - Giám đốc, Kho - Quản lý")]
    public class KhoController : ControllerBase
    {
        private readonly AppDbContext _db;
        public KhoController(AppDbContext db) => _db = db;

        // GET api/kho/tonkho
        [HttpGet("tonkho")]
        public async Task<IActionResult> TonKho(
            [FromQuery] string? maSanPham,
            [FromQuery] string? tuKhoa)
        {
            var query = _db.Khos
                .Include(k => k.MaLoNavigation)
                .Include(k => k.MaSpctNavigation).ThenInclude(spct => spct.MaSanPhamNavigation).ThenInclude(sp => sp.MaLoaiNavigation)
                .Include(k => k.MaSpctNavigation).ThenInclude(spct => spct.MaMauNavigation)
                .Include(k => k.MaSpctNavigation).ThenInclude(spct => spct.MaKichThuocNavigation)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(maSanPham))
                query = query.Where(k => k.MaSpctNavigation.MaSanPham == maSanPham);

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                var tk = tuKhoa.Trim();
                query = query.Where(k => k.MaSpctNavigation.MaSanPhamNavigation.TenSanPham.Contains(tk) 
                                      || k.MaLo.Contains(tk) 
                                      || k.MaSpct.Contains(tk));
            }

            var result = await query.Select(k => new
            {
                k.MaLo,
                k.MaSpct,
                TenSanPham = k.MaSpctNavigation.MaSanPhamNavigation.TenSanPham,
                TenLoai    = k.MaSpctNavigation.MaSanPhamNavigation.MaLoaiNavigation.TenLoai,
                TenMau     = k.MaSpctNavigation.MaMauNavigation.TenMau,
                TenSize    = k.MaSpctNavigation.MaKichThuocNavigation.TenKichThuoc,
                k.SoLuongChuaKiemDinh,
                k.SoLuongQcdat,
                k.SoLuongQcloi,
                k.SoLuongNhapKho,
                k.SoLuongXuatKho,
                SoLuongTonKhaDung = k.SoLuongQcdat - k.SoLuongXuatKho // Tồn kho có thể đem xuất
            }).OrderBy(k => k.TenSanPham).ToListAsync();

            return Ok(new ApiResponse
            {
                ThanhCong = true,
                ThongBao = "Lấy danh sách tồn kho thành công.",
                Data = result
            });
        }
    }
}