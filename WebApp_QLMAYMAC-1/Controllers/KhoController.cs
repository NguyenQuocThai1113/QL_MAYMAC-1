using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp_QLMAYMAC_1.Data;
using WebApp_QLMAYMAC_1.DTOs;
using WebApp_QLMAYMAC_1.Models;

namespace WebApp_QLMAYMAC_1.Controllers
{
    /// <summary>
    /// Qu?n lý Kho
    /// Phân quy?n:
    ///   GET tonkho:      Admin, QuanLyKho
    ///   GET ds phi?u:   Admin, QuanLyKho, QuanLySanXuat, QuanLyKiemDinhChatLuong
    ///   POST nhapkho:   Admin, QuanLyKho, QuanLyKiemDinhChatLuong
    ///   POST xuatkho:   Admin, QuanLyKho
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class KhoController : ControllerBase
    {
        private readonly AppDbContext _db;
        public KhoController(AppDbContext db) => _db = db;

        // GET api/kho/tonkho — Xem t?n kho
        // Ch? Admin và QuanLyKho
        [HttpGet("tonkho")]
        [Authorize(Roles = "Admin,QuanLyKho")]
        public async Task<IActionResult> TonKho(
            [FromQuery] int? maSanPham,
            [FromQuery] string? tuKhoa)
        {
            var query = _db.Khos
                .Include(k => k.SanPham).ThenInclude(sp => sp!.LoaiSanPham)
                .Include(k => k.MauSac)
                .Include(k => k.KichThuoc)
                .AsQueryable();

            if (maSanPham.HasValue)
                query = query.Where(k => k.MaSanPham == maSanPham);
            if (!string.IsNullOrWhiteSpace(tuKhoa))
                query = query.Where(k => k.SanPham!.TenSanPham.Contains(tuKhoa));

            var result = await query.Select(k => new
            {
                k.MaKho,
                k.MaSanPham,
                TenSanPham = k.SanPham!.TenSanPham,
                TenLoai    = k.SanPham.LoaiSanPham!.TenLoai,
                TenMau     = k.MauSac!.TenMau,
                TenSize    = k.KichThuoc!.TenSize,
                k.SoLuongTon
            }).OrderBy(k => k.TenSanPham).ToListAsync();

            return Ok(result);
        }

        // GET api/kho/phieu — Xem danh sách phi?u nh?p/xu?t kho
        // T?t c? 4 role xem ???c
        [HttpGet("phieu")]
        public async Task<IActionResult> DanhSachPhieu(
            [FromQuery] string? loaiPhieu,
            [FromQuery] DateOnly? tuNgay,
            [FromQuery] DateOnly? denNgay,
            [FromQuery] int? maSanPham)
        {
            var query = _db.PhieuNhapXuatKhos
                .Include(p => p.SanPhamChiTiet).ThenInclude(s => s!.SanPham).ThenInclude(sp => sp!.LoaiSanPham)
                .Include(p => p.SanPhamChiTiet).ThenInclude(s => s!.MauSac)
                .Include(p => p.SanPhamChiTiet).ThenInclude(s => s!.KichThuoc)
                .Include(p => p.NguoiLap)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(loaiPhieu))
                query = query.Where(p => p.LoaiPhieu == loaiPhieu);
            if (tuNgay.HasValue)
                query = query.Where(p => p.NgayLap >= tuNgay);
            if (denNgay.HasValue)
                query = query.Where(p => p.NgayLap <= denNgay);
            if (maSanPham.HasValue)
                query = query.Where(p => p.SanPhamChiTiet!.MaSanPham == maSanPham);

            var result = await query.OrderByDescending(p => p.NgayLap).Select(p => new
            {
                p.MaPhieu,
                p.LoaiPhieu,
                p.SoLuong,
                p.NgayLap,
                NguoiLap   = p.NguoiLap!.HoTen,
                TenSanPham = p.SanPhamChiTiet!.SanPham!.TenSanPham,
                TenLoai    = p.SanPhamChiTiet.SanPham.LoaiSanPham!.TenLoai,
                TenMau     = p.SanPhamChiTiet.MauSac!.TenMau,
                TenSize    = p.SanPhamChiTiet.KichThuoc!.TenSize,
                p.GhiChu
            }).ToListAsync();

            return Ok(result);
        }

        // POST api/kho/nhapkho — L?p phi?u nh?p kho
        // Admin, QuanLyKho, QuanLyKiemDinhChatLuong
        [HttpPost("nhapkho")]
        [Authorize(Roles = "Admin,QuanLyKho,QuanLyKiemDinhChatLuong")]
        public async Task<IActionResult> NhapKho([FromBody] LapPhieuNhapKhoRequest req)
        {
            // Cho phép loại phiếu nhập
            var loaiHopLe = new[] { "Nhập sản xuất", "Nhập sau sửa lỗi" };
            if (!loaiHopLe.Contains(req.LoaiPhieu))
                return BadRequest(new ApiResponse
                {
                    ThanhCong = false,
                    ThongBao  = "Loại phiếu không hợp lệ. Chỉ chấp nhận: 'Nhập sản xuất' hoặc 'Nhập sau sửa lỗi'."
                });

            if (req.SoLuong <= 0)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Số lượng phải lớn hơn 0." });

            if (!await _db.SanPhamChiTiets.AnyAsync(s => s.MaChiTiet == req.MaChiTiet))
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy lô sản xuất." });

            if (!await _db.NhanViens.AnyAsync(nv => nv.MaNhanVien == req.NguoiLapId && nv.TrangThai))
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Người lập phiếu không hợp lệ." });

            var phieu = new PhieuNhapXuatKho
            {
                MaChiTiet  = req.MaChiTiet,
                LoaiPhieu  = req.LoaiPhieu,
                SoLuong    = req.SoLuong,
                NgayLap    = DateOnly.FromDateTime(DateTime.Now),
                NguoiLapId = req.NguoiLapId,
                GhiChu     = req.GhiChu
            };

            _db.PhieuNhapXuatKhos.Add(phieu);
            await _db.SaveChangesAsync();
            // Trigger TR_Phieu_CapNhatKho t? c?p nh?t b?ng Kho

            return Ok(new ApiResponse
            {
                ThanhCong = true,
                ThongBao  = "Lập phiếu nhập kho thành công.",
                Data      = new { phieu.MaPhieu }
            });
        }

        // POST api/kho/xuatkho — Lập phiếu xuất kho
        // Chỉ Admin và QuanLyKho
        [HttpPost("xuatkho")]
        [Authorize(Roles = "Admin,QuanLyKho")]
        public async Task<IActionResult> XuatKho([FromBody] LapPhieuXuatKhoRequest req)
        {
            if (req.SoLuong <= 0)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Số lượng phải lớn hơn 0." });

            var lo = await _db.SanPhamChiTiets
                .Where(s => s.MaChiTiet == req.MaChiTiet)
                .Select(s => new { s.MaChiTiet, s.MaSanPham, s.MaMau, s.MaSize })
                .FirstOrDefaultAsync();

            if (lo == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy lô sản xuất." });

            // Kiểm tra tồn kho để xuất
            var tonKho = await _db.Khos
                .Where(k => k.MaSanPham == lo.MaSanPham && k.MaMau == lo.MaMau && k.MaSize == lo.MaSize)
                .Select(k => k.SoLuongTon)
                .FirstOrDefaultAsync();

            if (tonKho < req.SoLuong)
                return BadRequest(new ApiResponse
                {
                    ThanhCong = false,
                    ThongBao  = $"Tồn kho không đủ. Hiện có: {tonKho}, cần xuất: {req.SoLuong}."
                });

            if (!await _db.NhanViens.AnyAsync(nv => nv.MaNhanVien == req.NguoiLapId && nv.TrangThai))
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Người lập phiếu không hợp lệ." });

            var phieu = new PhieuNhapXuatKho
            {
                MaChiTiet  = req.MaChiTiet,
                LoaiPhieu  = "Xuất sản xuất",
                SoLuong    = req.SoLuong,
                NgayLap    = DateOnly.FromDateTime(DateTime.Now),
                NguoiLapId = req.NguoiLapId,
                GhiChu     = req.GhiChu
            };

            _db.PhieuNhapXuatKhos.Add(phieu);
            await _db.SaveChangesAsync();
            // Trigger TR_Phieu_CapNhatKho để cập nhật bảng Kho

            return Ok(new ApiResponse
            {
                ThanhCong = true,
                ThongBao  = "Lập phiếu xuất kho thành công.",
                Data      = new { phieu.MaPhieu }
            });
        }
    }
}
