using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp_QLMAYMAC_1.Data;
using WebApp_QLMAYMAC_1.DTOs;
using WebApp_QLMAYMAC_1.Models;

namespace WebApp_QLMAYMAC_1.Controllers
{
    /// <summary>
    /// Quản lý Sản phẩm Chi tiết (Lô sản xuất)
    /// Phân quyền:
    ///   GET (xem ds, xem chi tiết, tìm kiếm): Admin, QuanLySanXuat, QuanLyKiemDinhChatLuong, QuanLyKho
    ///   POST (tạo lô mới):                    Admin, QuanLySanXuat
    ///   PUT  (sửa lô):                         Admin, QuanLySanXuat
    ///   POST kiemdinh (nhập KQ):               Admin, QuanLyKiemDinhChatLuong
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
        // Tất cả 4 role xem được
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
        // Tất cả 4 role xem được
        // Hiển thị: NguoiSanXuat, NguoiKiemDinh, NguoiSuaLoi (nếu có), lịch sử QC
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
                ? NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy lô sản xuất." })
                : Ok(result);
        }

        // POST api/sanphamchitiet — Tạo lô sản xuất mới
        // Chỉ Admin và QuanLySanXuat
        [HttpPost]
        [Authorize(Roles = "Admin,QuanLySanXuat")]
        public async Task<IActionResult> TaoLo([FromBody] TaoLoSanXuatRequest req)
        {
            if (!await _db.SanPhams.AnyAsync(sp => sp.MaSanPham == req.MaSanPham && sp.TrangThai))
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Sản phẩm không tồn tại hoặc đã ngừng kinh doanh." });

            if (!await _db.SanPham_MauSacs.AnyAsync(x => x.MaSanPham == req.MaSanPham && x.MaMau == req.MaMau))
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Màu sắc không hợp lệ với sản phẩm này." });

            if (!await _db.SanPham_KichThuocs.AnyAsync(x => x.MaSanPham == req.MaSanPham && x.MaSize == req.MaSize))
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Kích thước không hợp lệ với sản phẩm này." });

            if (!await _db.NhanViens.AnyAsync(nv => nv.MaNhanVien == req.NguoiSanXuatId && nv.TrangThai))
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Người sản xuất không hợp lệ." });

            if (req.SoLuongSanXuat <= 0)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Số lượng sản xuất phải lớn hơn 0." });

            var lo = new SanPhamChiTiet
            {
                MaSanPham        = req.MaSanPham,
                MaMau            = req.MaMau,
                MaSize           = req.MaSize,
                NgaySanXuat      = req.NgaySanXuat,
                SoLuongSanXuat   = req.SoLuongSanXuat,
                NguoiSanXuatId   = req.NguoiSanXuatId,
                TrangThaiKiemDinh = "Chưa kiểm định",
                GhiChu           = req.GhiChu
            };

            _db.SanPhamChiTiets.Add(lo);
            await _db.SaveChangesAsync();

            return Ok(new ApiResponse
            {
                ThanhCong = true,
                ThongBao  = "Tạo lô sản xuất thành công.",
                Data      = new { lo.MaChiTiet }
            });
        }

        // PUT api/sanphamchitiet/{id} — Sửa lô
        // Chỉ Admin và QuanLySanXuat, chỉ khi lô chưa chất
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,QuanLySanXuat")]
        public async Task<IActionResult> SuaLo(int id, [FromBody] SuaLoSanXuatRequest req)
        {
            var lo = await _db.SanPhamChiTiets.FindAsync(id);
            if (lo == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy lô sản xuất." });

            if (lo.TrangThaiKiemDinh == "Đã kiểm định")
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Không thể sửa lô đã được chất." });

            if (req.SoLuongSanXuat <= 0)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Số lượng sản xuất phải lớn hơn 0." });

            lo.NgaySanXuat    = req.NgaySanXuat;
            lo.SoLuongSanXuat = req.SoLuongSanXuat;
            lo.NguoiSuaLoiId  = req.NguoiSuaLoiId;
            lo.GhiChu         = req.GhiChu;
            lo.NgayCapNhat    = DateTime.Now;

            await _db.SaveChangesAsync();
            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Cập nhật lô sản xuất thành công." });
        }

        // POST api/sanphamchitiet/{id}/kiemdinh — Nhập kết quả kiểm định
        // Chỉ Admin và QuanLyKiemDinhChatLuong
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
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy lô sản xuất." });

            if (lo.TrangThaiKiemDinh == "Đã kiểm định")
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Lô đã được chất, không thể nhập thêm kết quả kiểm định." });

            if (req.SoLuongDat < 0 || req.SoLuongKhongDat < 0)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Số lượng không được âm." });

            if (req.SoLuongDat + req.SoLuongKhongDat > lo.SoLuongSanXuat)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Tổng số lượng vật quá số lượng sản xuất." });

            if (!await _db.NhanViens.AnyAsync(nv => nv.MaNhanVien == req.NguoiKiemDinhId && nv.TrangThai))
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Người kiểm định không hợp lệ." });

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
            // Trigger TR_LichSuKiemDinh_CapNhatLo để cập nhật TrangThaiKiemDinh trên DB

            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Nhập kết quả kiểm định thành công.", Data = new { LanKiemDinh = lanQC + 1 } });
        }

        // POST api/sanphamchitiet/{id}/chotlo — Chốt lô (kết thúc "Đã kiểm định")
        // Chỉ Admin và QuanLyKiemDinhChatLuong
        [HttpPost("{id}/chotlo")]
        [Authorize(Roles = "Admin,QuanLyKiemDinhChatLuong")]
        public async Task<IActionResult> ChotLo(int id)
        {
            var lo = await _db.SanPhamChiTiets.FindAsync(id);
            if (lo == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy lô sản xuất." });

            if (lo.TrangThaiKiemDinh == "Đã kiểm định")
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Lô đã được chất trước đó." });

            if (lo.TrangThaiKiemDinh == "Đang sửa lỗi")
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Lô đang sửa lỗi, cần nhập kết quả kiểm định trước khi chốt." });

            lo.TrangThaiKiemDinh = "Đã kiểm định";
            lo.NgayCapNhat       = DateTime.Now;
            await _db.SaveChangesAsync();

            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Chốt lô thành công." });
        }
    }
}
