using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp_QLMAYMAC_1.Data;
using WebApp_QLMAYMAC_1.DTOs;

namespace WebApp_QLMAYMAC_1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Đăng nhập là truy cập được; quyền chi tiết đặt ở từng action theo đặc tả
    public class ChitietLoTonKhoController : ControllerBase
    {
        private readonly AppDbContext _db;
        public ChitietLoTonKhoController(AppDbContext db) => _db = db;

        // GET api/kho/tonkho
        // Actor: Tất cả User (chỉ cần đăng nhập)
        [HttpGet("tonkho")]
        public async Task<IActionResult> TonKho(
            [FromQuery] string? maSanPham,
            [FromQuery] string? tuKhoa)
        {
            var query = _db.ChiTietLoTonKhos
                .Include(k => k.MaLoNavigation)
                .Include(k => k.MaSpctNavigation).ThenInclude(spct => spct.MaSpNavigation).ThenInclude(sp => sp.MaLoaiNavigation)
                .Include(k => k.MaSpctNavigation).ThenInclude(spct => spct.MaMauNavigation)
                .Include(k => k.MaSpctNavigation).ThenInclude(spct => spct.MaKichThuocNavigation)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(maSanPham))
                query = query.Where(k => k.MaSpctNavigation.MaSp == maSanPham);

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                var tk = tuKhoa.Trim();
                query = query.Where(k => k.MaSpctNavigation.MaSpNavigation.TenSanPham.Contains(tk)
                                      || k.MaLo.Contains(tk)
                                      || k.MaSpct.Contains(tk)
                                      || k.MaLoNavigation.MaDonDatHang.Contains(tk)
                                      || k.MaLoNavigation.NguoiTaoLo.Contains(tk));
            }

            var result = await query.Select(k => new
            {
                k.MaLo,
                k.MaSpct,
                MaDonHang = k.MaLoNavigation.MaDonDatHang,
                TenSanPham = k.MaSpctNavigation.MaSpNavigation.TenSp,
                TenLoai    = k.MaSpctNavigation.MaSpNavigation.MaLoaiNavigation.TenLoai,
                TenMau     = k.MaSpctNavigation.MaMauNavigation.TenMau,
                TenSize    = k.MaSpctNavigation.MaKichThuocNavigation.TenKichThuoc,
                // Tổng số lượng sản xuất lấy từ Lô SX chi tiết (SoLuongChuaKiemDinh sẽ giảm dần khi QC)
                SoLuongSanXuat = _db.ChiTietLoSanXuats
                    .Where(x => x.MaLo == k.MaLo && x.MaSpct == k.MaSpct)
                    .Select(x => (int?)x.SoLuongSanXuat).FirstOrDefault() ?? 0,
                k.SoLuongChuaKiemDinh,
                k.SoLuongQcdat,
                k.SoLuongQcLoi,
                k.SoLuongNhapKho,
                k.SoLuongXuatKho,
                // Đặc tả Module 4: Tồn kho thật = Nhập kho - Xuất kho - Số lượng lỗi
                SoLuongTonKhoThat = k.SoLuongNhapKho - k.SoLuongXuatKho - k.SoLuongQcLoi,
                k.TrangThaiKho,
                k.TrangThaiKiemDinh
            }).OrderBy(r => r.TenSanPham).ToListAsync();

            return Ok(new ApiResponse
            {
                ThanhCong = true,
                ThongBao = "Lấy danh sách tồn kho thành công.",
                Data = result
            });
        }

        // GET api/kho/lo
        // Danh sách LÔ trong kho (gom nhóm) - Actor: Tất cả User
        // Trả về: Mã lô, Mã đơn hàng, Thời gian tạo lô, Người tạo lô,
        //         Số SPCT trong lô, Tổng SL sản xuất, Tổng SL tồn kho.
        [HttpGet("lo")]
        public async Task<IActionResult> DanhSachLo([FromQuery] string? tuKhoa)
        {
            // Chỉ lấy các lô đã phát sinh bản ghi trong Kho
            var query = _db.LoSanXuats
                .Where(l => l.ChiTietLoTonKhos.Any())
                .Include(l => l.NguoiTaoLo)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                var tk = tuKhoa.Trim();
                query = query.Where(l => l.MaLo.Contains(tk)
                                      || l.MaDonDatHang.Contains(tk)
                                      || l.NguoiTaoLo.Contains(tk));
            }

            var result = await query
                .OrderByDescending(l => l.ThoiGianTao)
                .Select(l => new
                {
                    l.MaLo,
                    l.MaDonDatHang,
                    l.ThoiGianTao,
                    NguoiTaoLoId = l.NguoiTaoLoId,
                    NguoiTaoLo   = l.NguoiTaoLo,
                    SoLuongSpct  = l.ChiTietLoTonKhos.Count(),
                    // Tổng SL sản xuất lấy từ Lô SX chi tiết (nguồn gốc số lượng may)
                    TongSoLuongSanXuat = l.ChiTietLoSanXuats.Sum(x => (int?)x.SoLuongSanXuat) ?? 0,
                    // Tổng tồn kho thật = Nhập - Xuất - Lỗi (theo đặc tả Module 4)
                    TongTonKho = l.ChiTietLoTonKhos.Sum(k => k.SoLuongNhapKho - k.SoLuongXuatKho - k.SoLuongQcloi),
                    l.TrangThaiSanXuat,
                    l.TrangThaiKiemDinh
                })
                .ToListAsync();

            return Ok(new ApiResponse
            {
                ThanhCong = true,
                ThongBao = "Lấy danh sách lô trong kho thành công.",
                Data = result
            });
        }

        // PUT api/kho/kiem-dinh
        // API thực hiện kiểm định chất lượng (QC) cho từng sản phẩm chi tiết trong lô
        // Actor: Quản lý Kiểm định Chất lượng (và Admin) - theo Bước F đặc tả
        [HttpPut("kiem-dinh")]
        [Authorize(Roles = "Ban Giám đốc - Giám đốc, Kiểm định Chất lượng - Quản lý")]
        public async Task<IActionResult> KiemDinhSanPham([FromBody] KiemDinhKhoDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Dữ liệu kiểm định không hợp lệ." });

            var khoRecord = await _db.ChiTietLoTonKhos
                .FirstOrDefaultAsync(k => k.MaLo == dto.MaLo && k.MaSpct == dto.MaSpct);

            if (khoRecord == null)
            {
                return NotFound(new ApiResponse
                {
                    ThanhCong = false,
                    ThongBao = "Không tìm thấy thông tin sản phẩm trong lô này tại kho."
                });
            }

            // Lô đã đạt chuẩn (đã Chốt lô) thì không cho kiểm định lại
            if (khoRecord.TrangThaiKiemDinh == 3)
            {
                return BadRequest(new ApiResponse
                {
                    ThanhCong = false,
                    ThongBao = "Lô đã được Chốt (đạt chuẩn QC), không thể kiểm định lại."
                });
            }

            // Tính tổng số lượng ban đầu dựa trên những gì đang có để kiểm tra hợp lệ
            var tongSoLuongKiemDinh = dto.SoLuongQcDat + dto.SoLuongQcLoi;
            var tongSoLuongThucTe = khoRecord.SoLuongChuaKiemDinh + khoRecord.SoLuongQcdat + khoRecord.SoLuongQcloi;

            if (tongSoLuongKiemDinh > tongSoLuongThucTe)
            {
                return BadRequest(new ApiResponse
                {
                    ThanhCong = false,
                    ThongBao = $"Tổng số lượng Đạt và Lỗi ({tongSoLuongKiemDinh}) không được vượt quá tổng sản lượng sản xuất ({tongSoLuongThucTe})."
                });
            }

            // Cập nhật số lượng
            khoRecord.SoLuongQcdat = dto.SoLuongQcDat;
            khoRecord.SoLuongQcloi = dto.SoLuongQcLoi;
            // Số lượng chưa kiểm định = Tổng SX - (Đã ráp đạt + ráp lỗi)
            khoRecord.SoLuongChuaKiemDinh = tongSoLuongThucTe - tongSoLuongKiemDinh;

            // Trạng thái kiểm định theo tiến độ QC.
            // LƯU Ý: KHÔNG set 3 (Đã đạt) ở đây - trạng thái đó chỉ được cấp khi Admin Chốt lô,
            // nếu không trigger TR_Kho_AutoChotLo sẽ tự đẩy Đơn hàng sang "Đã chốt lô" bỏ qua quyền Admin.
            if (khoRecord.SoLuongChuaKiemDinh > 0)
                khoRecord.TrangThaiKiemDinh = 1; // Đang kiểm định (vẫn còn hàng chưa kiểm)
            else if (khoRecord.SoLuongQcloi > 0)
                khoRecord.TrangThaiKiemDinh = 2; // Chưa đạt - Cần sửa (đã kiểm hết nhưng còn lỗi)
            else
                khoRecord.TrangThaiKiemDinh = 1; // Đã kiểm hết & 100% đạt -> chờ Admin Chốt lô

            try
            {
                await _db.SaveChangesAsync();

                return Ok(new ApiResponse
                {
                    ThanhCong = true,
                    ThongBao = "Kiểm định sản phẩm thành công.",
                    Data = new
                    {
                        dto.MaLo,
                        dto.MaSpct,
                        khoRecord.SoLuongChuaKiemDinh,
                        khoRecord.SoLuongQcdat,
                        khoRecord.SoLuongQcloi,
                        khoRecord.TrangThaiKiemDinh
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse
                {
                    ThanhCong = false,
                    ThongBao = "Lỗi hệ thống khi cập nhật kiểm định: " + ex.Message
                });
            }
        }

        // PUT api/kho/chot-lo/{maLo}
        // Chốt lô: CHỈ Admin. Điều kiện: mọi SPCT trong lô phải đủ số lượng (TrangThaiKho = 2)
        // và đạt 100% QC (không còn hàng chưa kiểm định và không còn hàng lỗi).
        // Khi lưu, trigger TR_Kho_AutoChotLo tự động đẩy Đơn đặt hàng sang "3: Đã chốt lô".
        [HttpPut("chot-lo/{maLo}")]
        [Authorize(Roles = "Ban Giám đốc - Giám đốc")]
        public async Task<IActionResult> ChotLo(string maLo)
        {
            if (string.IsNullOrWhiteSpace(maLo))
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Vui lòng cung cấp mã Lô cần chốt." });

            var lo = await _db.LoSanXuats.FirstOrDefaultAsync(l => l.MaLo == maLo);
            if (lo == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy lô sản xuất." });

            if (lo.TrangThaiKiemDinh == 3)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Lô này đã được chốt trước đó." });

            var danhSachKho = await _db.ChiTietLoTonKhos.Where(k => k.MaLo == maLo).ToListAsync();
            if (danhSachKho.Count == 0)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Lô chưa có sản phẩm nào trong kho để chốt." });

            // Kiểm tra điều kiện "chỉ tiêu vàng": đủ số lượng + 100% đạt chất lượng
            var chuaDatChuan = danhSachKho
                .Where(k => k.TrangThaiKho != 2 || k.SoLuongChuaKiemDinh != 0 || k.SoLuongQcLoi != 0)
                .ToList();

            if (chuaDatChuan.Any())
            {
                return BadRequest(new ApiResponse
                {
                    ThanhCong = false,
                    ThongBao = "Chưa thể chốt lô: vẫn còn sản phẩm chi tiết chưa nhập đủ số lượng hoặc chưa đạt 100% kiểm định (còn hàng chưa kiểm/hàng lỗi)."
                });
            }

            // Đạt chuẩn -> Cấp trạng thái "Đã đạt chất lượng" (3) cho toàn bộ Kho của lô và cho Lô
            foreach (var k in danhSachKho)
                k.TrangThaiKiemDinh = 3;
            lo.TrangThaiKiemDinh = 3;

            try
            {
                // Trigger TR_Kho_AutoChotLo sẽ tự đồng bộ Đơn đặt hàng sang trạng thái 3 (Đã chốt lô)
                await _db.SaveChangesAsync();

                return Ok(new ApiResponse
                {
                    ThanhCong = true,
                    ThongBao = "Chốt lô thành công. Đơn đặt hàng đã chuyển sang trạng thái 'Đã chốt lô - Chờ giao hàng'.",
                    Data = new { MaLo = maLo, TrangThaiKiemDinh = lo.TrangThaiKiemDinh }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse
                {
                    ThanhCong = false,
                    ThongBao = "Lỗi hệ thống khi chốt lô: " + ex.Message
                });
            }
        }
    }
}