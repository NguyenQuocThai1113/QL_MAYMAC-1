using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp_QLMAYMAC_1.Data;
using WebApp_QLMAYMAC_1.DTOs;
using WebApp_QLMAYMAC_1.Models;

namespace WebApp_QLMAYMAC_1.Controllers
{
    /// <summary>
    /// Qu?n lý S?n ph?m Chi ti?t (Lô s?n xu?t)
    /// Phân quy?n:
    ///   GET (xem ds, xem chi ti?t, tìm ki?m): Admin, QuanLySanXuat, QuanLyKiemDinhChatLuong, QuanLyKho
    ///   POST (t?o lô m?i):                    Admin, QuanLySanXuat
    ///   PUT  (s?a lô):                         Admin, QuanLySanXuat
    ///   POST kiemdinh (nh?p KQ):               Admin, QuanLyKiemDinhChatLuong
    ///   POST chotlo:                            Admin, QuanLyKiemDinhChatLuong
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class SanPhamChiTietController : ControllerBase
    {
        private readonly AppDbContext _db;
        public SanPhamChiTietController(AppDbContext db) => _db = db;

        // GET api/sanphamchitiet?maSanPham=&trangThai=&tuKhoa=
        // T?t c? 4 role xem ???c
        [HttpGet]
        public async Task<IActionResult> DanhSach(
            [FromQuery] int? maSanPham,
            [FromQuery] string? trangThai,
            [FromQuery] string? tuKhoa)
        {
            var query = _db.SanPhamChiTiets
                .Include(s => s.SanPham).ThenInclude(sp => sp!.LoaiSanPham)
                .Include(s => s.MauSac)
                .Include(s => s.KichThuoc)
                .Include(s => s.NguoiSanXuat)
                .AsQueryable();

            if (maSanPham.HasValue)
                query = query.Where(s => s.MaSanPham == maSanPham);
            if (!string.IsNullOrWhiteSpace(trangThai))
                query = query.Where(s => s.TrangThaiKiemDinh == trangThai);
            if (!string.IsNullOrWhiteSpace(tuKhoa))
                query = query.Where(s => s.SanPham!.TenSanPham.Contains(tuKhoa));

            var result = await query.OrderByDescending(s => s.NgayTao).Select(s => new
            {
                s.MaChiTiet,
                s.MaSanPham,
                TenSanPham       = s.SanPham!.TenSanPham,
                TenLoai          = s.SanPham.LoaiSanPham!.TenLoai,
                TenMau           = s.MauSac!.TenMau,
                TenSize          = s.KichThuoc!.TenSize,
                s.NgaySanXuat,
                s.SoLuongSanXuat,
                s.SoLuongDat,
                s.SoLuongKhongDat,
                s.TiLeDat,
                s.TrangThaiKiemDinh,
                NguoiSanXuat     = s.NguoiSanXuat!.HoTen,
                s.NgayTao,
                s.NgayCapNhat
            }).ToListAsync();

            return Ok(result);
        }

        // GET api/sanphamchitiet/{id}
        // T?t c? 4 role xem ???c
        // Hi?n th?: NguoiSanXuat, NguoiKiemDinh, NguoiSuaLoi (n?u có), l?ch s? QC
        [HttpGet("{id}")]
        public async Task<IActionResult> ChiTiet(int id)
        {
            var result = await _db.SanPhamChiTiets
                .Where(s => s.MaChiTiet == id)
                .Select(s => new
                {
                    s.MaChiTiet,
                    s.MaSanPham,
                    TenSanPham        = s.SanPham!.TenSanPham,
                    TenLoai           = s.SanPham.LoaiSanPham!.TenLoai,
                    TenMau            = s.MauSac!.TenMau,
                    TenSize           = s.KichThuoc!.TenSize,
                    s.NgaySanXuat,
                    s.SoLuongSanXuat,
                    s.SoLuongDat,
                    s.SoLuongKhongDat,
                    s.TiLeDat,
                    s.TrangThaiKiemDinh,
                    s.GhiChu,
                    NguoiSanXuat      = s.NguoiSanXuat != null ? s.NguoiSanXuat.HoTen : null,
                    NguoiKiemDinh     = s.NguoiKiemDinh != null ? s.NguoiKiemDinh.HoTen : null,
                    NguoiSuaLoi       = s.NguoiSuaLoi != null ? s.NguoiSuaLoi.HoTen : null,
                    s.NgayTao,
                    s.NgayCapNhat,
                    LichSuKiemDinh = s.LichSuKiemDinhs
                        .OrderBy(l => l.LanKiemDinh)
                        .Select(l => new
                        {
                            l.MaLichSu,
                            l.LanKiemDinh,
                            l.SoLuongDat,
                            l.SoLuongKhongDat,
                            NguoiKiemDinh = l.NguoiKiemDinh != null ? l.NguoiKiemDinh.HoTen : null,
                            l.NgayKiemDinh,
                            l.GhiChu
                        })
                })
                .FirstOrDefaultAsync();

            return result == null
                ? NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm th?y lô s?n xu?t." })
                : Ok(result);
        }

        // POST api/sanphamchitiet — T?o lô s?n xu?t m?i
        // Ch? Admin và QuanLySanXuat
        [HttpPost]
        [Authorize(Roles = "Admin,QuanLySanXuat")]
        public async Task<IActionResult> TaoLo([FromBody] TaoLoSanXuatRequest req)
        {
            if (!await _db.SanPhams.AnyAsync(sp => sp.MaSanPham == req.MaSanPham && sp.TrangThai))
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "S?n ph?m không t?n t?i ho?c ?ã ng?ng kinh doanh." });

            if (!await _db.SanPham_MauSacs.AnyAsync(x => x.MaSanPham == req.MaSanPham && x.MaMau == req.MaMau))
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Màu s?c không h?p l? v?i s?n ph?m này." });

            if (!await _db.SanPham_KichThuocs.AnyAsync(x => x.MaSanPham == req.MaSanPham && x.MaSize == req.MaSize))
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Kích th??c không h?p l? v?i s?n ph?m này." });

            if (!await _db.NhanViens.AnyAsync(nv => nv.MaNhanVien == req.NguoiSanXuatId && nv.TrangThai))
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Ng??i s?n xu?t không h?p l?." });

            if (req.SoLuongSanXuat <= 0)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "S? l??ng s?n xu?t ph?i l?n h?n 0." });

            var lo = new SanPhamChiTiet
            {
                MaSanPham        = req.MaSanPham,
                MaMau            = req.MaMau,
                MaSize           = req.MaSize,
                NgaySanXuat      = req.NgaySanXuat,
                SoLuongSanXuat   = req.SoLuongSanXuat,
                NguoiSanXuatId   = req.NguoiSanXuatId,
                TrangThaiKiemDinh = "Ch? ki?m ??nh",
                GhiChu           = req.GhiChu
            };

            _db.SanPhamChiTiets.Add(lo);
            await _db.SaveChangesAsync();

            return Ok(new ApiResponse
            {
                ThanhCong = true,
                ThongBao  = "T?o lô s?n xu?t thành công.",
                Data      = new { lo.MaChiTiet }
            });
        }

        // PUT api/sanphamchitiet/{id} — S?a lô
        // Ch? Admin và QuanLySanXuat, ch? khi lô ch?a ch?t
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,QuanLySanXuat")]
        public async Task<IActionResult> SuaLo(int id, [FromBody] SuaLoSanXuatRequest req)
        {
            var lo = await _db.SanPhamChiTiets.FindAsync(id);
            if (lo == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm th?y lô s?n xu?t." });

            if (lo.TrangThaiKiemDinh == "?ã ki?m ??nh")
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Không th? s?a lô ?ã ???c ch?t." });

            if (req.SoLuongSanXuat <= 0)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "S? l??ng s?n xu?t ph?i l?n h?n 0." });

            lo.NgaySanXuat    = req.NgaySanXuat;
            lo.SoLuongSanXuat = req.SoLuongSanXuat;
            lo.NguoiSuaLoiId  = req.NguoiSuaLoiId;
            lo.GhiChu         = req.GhiChu;
            lo.NgayCapNhat    = DateTime.Now;

            await _db.SaveChangesAsync();
            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "C?p nh?t lô s?n xu?t thành công." });
        }

        // POST api/sanphamchitiet/{id}/kiemdinh — Nh?p k?t qu? ki?m ??nh
        // Ch? Admin và QuanLyKiemDinhChatLuong
        [HttpPost("{id}/kiemdinh")]
        [Authorize(Roles = "Admin,QuanLyKiemDinhChatLuong")]
        public async Task<IActionResult> NhapKetQuaKiemDinh(int id, [FromBody] NhapKetQuaKiemDinhRequest req)
        {
            req.MaChiTiet = id;

            var lo = await _db.SanPhamChiTiets
                .Where(s => s.MaChiTiet == id)
                .Select(s => new { s.MaChiTiet, s.SoLuongSanXuat, s.TrangThaiKiemDinh })
                .FirstOrDefaultAsync();

            if (lo == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm th?y lô s?n xu?t." });

            if (lo.TrangThaiKiemDinh == "?ã ki?m ??nh")
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Lô ?ã ???c ch?t, không th? nh?p thêm k?t qu? ki?m ??nh." });

            if (req.SoLuongDat < 0 || req.SoLuongKhongDat < 0)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "S? l??ng không ???c âm." });

            if (req.SoLuongDat + req.SoLuongKhongDat > lo.SoLuongSanXuat)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "T?ng s? l??ng v??t quá s? l??ng s?n xu?t." });

            if (!await _db.NhanViens.AnyAsync(nv => nv.MaNhanVien == req.NguoiKiemDinhId && nv.TrangThai))
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Ng??i ki?m ??nh không h?p l?." });

            var lanQC = await _db.LichSuKiemDinhs
                .Where(l => l.MaChiTiet == id)
                .MaxAsync(l => (int?)l.LanKiemDinh) ?? 0;

            var lichSu = new LichSuKiemDinh
            {
                MaChiTiet       = id,
                LanKiemDinh     = lanQC + 1,
                SoLuongDat      = req.SoLuongDat,
                SoLuongKhongDat = req.SoLuongKhongDat,
                NguoiKiemDinhId = req.NguoiKiemDinhId,
                GhiChu          = req.GhiChu
            };

            _db.LichSuKiemDinhs.Add(lichSu);
            await _db.SaveChangesAsync();
            // Trigger TR_LichSuKiemDinh_CapNhatLo t? c?p nh?t TrangThaiKiemDinh trên DB

            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Nh?p k?t qu? ki?m ??nh thành công.", Data = new { LanKiemDinh = lanQC + 1 } });
        }

        // POST api/sanphamchitiet/{id}/chotlo — Ch?t lô (k?t thúc ? "?ã ki?m ??nh")
        // Ch? Admin và QuanLyKiemDinhChatLuong
        [HttpPost("{id}/chotlo")]
        [Authorize(Roles = "Admin,QuanLyKiemDinhChatLuong")]
        public async Task<IActionResult> ChotLo(int id)
        {
            var lo = await _db.SanPhamChiTiets.FindAsync(id);
            if (lo == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm th?y lô s?n xu?t." });

            if (lo.TrangThaiKiemDinh == "?ã ki?m ??nh")
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Lô ?ã ???c ch?t tr??c ?ó." });

            if (lo.TrangThaiKiemDinh == "?ang s?a l?i")
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Lô ?ang s?a l?i, c?n nh?p k?t qu? ki?m ??nh tr??c khi ch?t." });

            lo.TrangThaiKiemDinh = "?ã ki?m ??nh";
            lo.NgayCapNhat       = DateTime.Now;
            await _db.SaveChangesAsync();

            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Ch?t lô thành công." });
        }
    }
}
