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
    public class GiaoHangController : ControllerBase
    {
        private readonly AppDbContext _db;
        public GiaoHangController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> GetDanhSach(
            [FromQuery] string? tuKhoa,
            [FromQuery] byte? trangThai,
            [FromQuery] string? maDonHang)
        {
            var query = _db.PhieuGiaoHangs
                .Include(p => p.MaDonDatHangNavigation)
                .Include(p => p.MaNhanVienGiaoHangNavigation)
                .Include(p => p.ChiTietPhieuGiaos)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                var tk = tuKhoa.Trim();
                query = query.Where(p => p.MaPhieuGiao.Contains(tk)
                                      || p.TenKh.Contains(tk)
                                      || p.TenNhanVienGiaoHang.Contains(tk));
            }

            if (trangThai.HasValue)
                query = query.Where(p => p.TrangThaiGiaoHang == trangThai.Value);

            if (!string.IsNullOrWhiteSpace(maDonHang))
                query = query.Where(p => p.MaDonDatHang == maDonHang);

            var result = await query.Select(p => new
            {
                p.MaPhieuGiao,
                p.MaDonDatHang,
                p.MaPhieuXuat,
                p.MaLo,
                p.TenKh,
                p.TenNguoiDaiDien,
                MaNv = p.MaNhanVienGiaoHang,
                TenNguoiGiao = p.TenNhanVienGiaoHang,
                p.TrangThaiGiaoHang,
                GhiChu = p.GhiChuChuyenDi,
                NgayLap = p.ThoiGianLap
            }).OrderByDescending(p => p.NgayLap).ToListAsync();

            return Ok(new ApiResponse { ThanhCong = true, Data = result });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetChiTiet(string id)
        {
            var phieu = await _db.PhieuGiaoHangs
                .Include(p => p.MaDonDatHangNavigation)
                .Include(p => p.MaNhanVienGiaoHangNavigation)
                .Include(p => p.ChiTietPhieuGiaos)
                    .ThenInclude(ct => ct.MaSpctNavigation)
                .FirstOrDefaultAsync(p => p.MaPhieuGiao == id);

            if (phieu == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy phiếu giao hàng." });

            var result = new
            {
                phieu.MaPhieuGiao,
                phieu.MaDonDatHang,
                phieu.MaPhieuXuat,
                phieu.MaLo,
                phieu.TenKh,
                phieu.TenNguoiDaiDien,
                phieu.SoDienThoai,
                phieu.DiaChiGiaoHang,
                MaNv = phieu.MaNhanVienGiaoHang,
                TenNguoiGiao = phieu.TenNhanVienGiaoHang,
                phieu.TrangThaiGiaoHang,
                GhiChu = phieu.GhiChuChuyenDi,
                NgayLap = phieu.ThoiGianLap,
                ChiTiets = phieu.ChiTietPhieuGiaos.Select(ct => new
                {
                    ct.MaSpct,
                    TenSPCT = ct.MaSpctNavigation.TenSpct,
                    ct.SoLuongCanGiao,
                    ct.SoLuongThucTe,
                    SoLuongChuaGiao = ct.SoLuongCanGiao - ct.SoLuongThucTe
                }).ToList()
            };

            return Ok(new ApiResponse { ThanhCong = true, Data = result });
        }

        // GET: api/GiaoHang/phieu-xuat-kha-dung - Lọc danh sách Phiếu xuất kho giao hàng Chưa được gán vào phiếu giao nào
        [HttpGet("phieu-xuat-kha-dung")]
        public async Task<IActionResult> GetPhieuXuatKhaDung([FromQuery] string? maDonHang)
        {
            var query = _db.PhieuXuatKhos
                .Include(px => px.MaDonDatHangNavigation)
                .Include(px => px.ChiTietPhieuXuats)
                .Where(px => px.LoaiNhanPhieuXuat == "Xuất kho giao hàng"
                          && !_db.PhieuGiaoHangs.Any(pg => pg.MaPhieuXuat == px.MaPhieuXuat)
                          // Đơn đã Hoàn tất (5) hoặc Đã hủy (6) thì không cho phát sinh thêm chuyến giao
                          && px.MaDonDatHangNavigation.TrangThaiDon != 5
                          && px.MaDonDatHangNavigation.TrangThaiDon != 6)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(maDonHang))
                query = query.Where(px => px.MaDonDatHang == maDonHang);

            var result = await query.Select(px => new
            {
                px.MaPhieuXuat,
                px.MaLo,
                px.MaDonDatHang,
                NgayLap = px.ThoiGianLap,
                SoLuongSp = px.ChiTietPhieuXuats.Sum(ct => ct.SoLuongXuat)
            }).ToListAsync();

            return Ok(new ApiResponse { ThanhCong = true, Data = result });
        }

        // GET: api/GiaoHang/tai-xe-kha-dung - Danh sách tài xế hợp lệ để gán vận chuyển
        [HttpGet("tai-xe-kha-dung")]
        public async Task<IActionResult> GetTaiXeKhaDung()
        {
            var txs = await _db.NhanViens
                .Include(n => n.MaBoPhanNavigation)
                .Where(n => n.TrangThaiLamViec == 1 && n.MaBoPhanNavigation.TenBoPhan.Contains("Giao hàng"))
                .Select(n => new
                {
                    n.MaNv,
                    n.HoTen,
                    n.SoDienThoai,
                    ChucVu = n.MaChucVuNavigation.TenChucVu
                })
                .ToListAsync();

            return Ok(new ApiResponse { ThanhCong = true, Data = txs });
        }

        // POST: api/GiaoHang - Lập phiếu giao hàng mới
        [HttpPost]
        public async Task<IActionResult> TaoPhieuGiao([FromBody] TaoPhieuGiaoRequest req)
        {
            if (!ModelState.IsValid)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Dữ liệu không hợp lệ." });

            var donHang = await _db.DonDatHangs
                .Include(d => d.MaKhNavigation)
                .FirstOrDefaultAsync(d => d.MaDonDatHang == req.MaDonHang);
            if (donHang == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy đơn hàng." });

            var phieuXuat = await _db.PhieuXuatKhos
                .Include(p => p.ChiTietPhieuXuats)
                .FirstOrDefaultAsync(px => px.MaPhieuXuat == req.MaPhieuXuat && px.MaDonDatHang == req.MaDonHang);

            if (phieuXuat == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy phiếu xuất kho." });

            if (_db.PhieuGiaoHangs.Any(pg => pg.MaPhieuXuat == req.MaPhieuXuat))
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Phiếu xuất này đã có phiếu giao hàng." });

            // Chặn tạo chuyến giao mới cho đơn đã Hoàn tất hoặc Đã hủy (tránh vòng lặp phiếu giao vô tận)
            if (donHang.TrangThaiDon == 5)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Đơn hàng đã Hoàn tất, không thể lập thêm phiếu giao." });
            if (donHang.TrangThaiDon == 6)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Đơn hàng đã bị hủy, không thể lập phiếu giao." });


            var taiXe = await _db.NhanViens.FirstOrDefaultAsync(n => n.MaNv == req.MaNv && n.TrangThaiLamViec == 1);
            if (taiXe == null)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Nhân viên giao hàng không hợp lệ." });

            using var transaction = await _db.Database.BeginTransactionAsync();
            try
            {
                var prefix = $"PG-{DateTime.Today:ddMMyy}-";
                var maxPhieu = await _db.PhieuGiaoHangs
                    .Where(p => p.MaPhieuGiao.StartsWith(prefix))
                    .MaxAsync(p => (string?)p.MaPhieuGiao);

                int nextNum = maxPhieu == null ? 1 : int.Parse(maxPhieu.Substring(prefix.Length)) + 1;
                var finalMaPhieu = $"{prefix}{nextNum:D3}";

                var nguoiLap = await _db.NhanViens
                    .Where(n => n.MaNv == req.NguoiLapId)
                    .Select(n => n.HoTen)
                    .FirstOrDefaultAsync();

                var phieu = new PhieuGiaoHang
                {
                    MaPhieuGiao = finalMaPhieu,
                    MaDonDatHang = req.MaDonHang,
                    MaPhieuXuat = req.MaPhieuXuat,
                    MaLo = phieuXuat.MaLo,
                    TenKh = donHang.MaKhNavigation.TenKh,
                    TenNguoiDaiDien = req.TenNguoiDaiDien,
                    SoDienThoai = req.SoDienThoai,
                    DiaChiGiaoHang = req.DiaChiGiao,
                    NguoiLapPhieuId = req.NguoiLapId,
                    NguoiLapPhieu = nguoiLap ?? "",
                    MaNhanVienGiaoHang = req.MaNv,
                    TenNhanVienGiaoHang = taiXe.HoTen,
                    TrangThaiGiaoHang = 0,
                    GhiChuChuyenDi = req.GhiChu ?? "",
                    ThoiGianLap = DateTime.Now
                };

                _db.PhieuGiaoHangs.Add(phieu);

                foreach (var item in phieuXuat.ChiTietPhieuXuats)
                {
                    _db.ChiTietPhieuGiaos.Add(new ChiTietPhieuGiao
                    {
                        MaPhieuGiao = finalMaPhieu,
                        MaSpct = item.MaSpct,
                        SoLuongCanGiao = item.SoLuongXuat,
                        SoLuongThucTe = 0
                    });
                }

                await _db.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new ApiResponse
                {
                    ThanhCong = true,
                    ThongBao = "Tạo phiếu giao hàng thành công.",
                    Data = new { MaPhieuGiao = finalMaPhieu }
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new ApiResponse { ThanhCong = false, ThongBao = "Lỗi hệ thống: " + ex.Message });
            }
        }

        // PUT: api/GiaoHang/{id}/trang-thai
        // Bảng mã trạng thái giao hàng: 0 Chưa giao, 1 Đang giao, 2 Giao thành công, 3 Giao thất bại.
        [HttpPut("{id}/trang-thai")]
        [Authorize(Roles = "Admin - Admin, Giao hàng - Quản lý")]
        public async Task<IActionResult> CapNhatTrangThai(string id, [FromBody] CapNhatTrangThaiGiaoRequest req)
        {
            if (req.TrangThai > 3)
                return BadRequest(new ApiResponse
                {
                    ThanhCong = false,
                    ThongBao = "Trạng thái giao hàng chỉ nhận 0 (Chưa giao), 1 (Đang giao), 2 (Giao thành công) hoặc 3 (Giao thất bại)."
                });

            var phieu = await _db.PhieuGiaoHangs
                .Include(p => p.ChiTietPhieuGiaos)
                .FirstOrDefaultAsync(p => p.MaPhieuGiao == id);

            if (phieu == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy phiếu giao hàng." });

            phieu.TrangThaiGiaoHang = req.TrangThai;

            if (req.TrangThai == 2)
            {
                // Giao thành công: số lượng thực tế = số lượng cần giao
                foreach (var ct in phieu.ChiTietPhieuGiaos)
                    ct.SoLuongThucTe = ct.SoLuongCanGiao;
            }
            else if (req.TrangThai == 3)
            {
                // Giao thất bại: không giao được món nào
                foreach (var ct in phieu.ChiTietPhieuGiaos)
                    ct.SoLuongThucTe = 0;
            }
            else if (req.TrangThai == 1 && req.ChiTiets != null)
            {
                foreach (var updateInfo in req.ChiTiets)
                {
                    var ct = phieu.ChiTietPhieuGiaos.FirstOrDefault(c => c.MaSpct == updateInfo.MaSpct);
                    if (ct != null) ct.SoLuongThucTe = updateInfo.SoLuongThucTe;
                }
            }

            await _db.SaveChangesAsync();

            // Đồng bộ trạng thái Đơn đặt hàng theo tiến độ giao hàng
            var trangThaiDon = await DongBoTrangThaiDonHangAsync(phieu.MaDonDatHang, phieu.MaLo);

            return Ok(new ApiResponse
            {
                ThanhCong = true,
                ThongBao = trangThaiDon.HasValue
                    ? $"Cập nhật trạng thái giao hàng thành công. Đơn hàng đã chuyển sang '{TenTrangThaiDon(trangThaiDon.Value)}'."
                    : "Cập nhật trạng thái giao hàng thành công."
            });
        }

        /// <summary>
        /// Quy tắc: 1 Lô = 1 Đơn hàng, 1 Đơn có nhiều Phiếu giao hàng (giao nhiều đợt, có thể giao lại sau khi thất bại).
        /// Đồng bộ trạng thái Đơn đặt hàng theo SỐ LƯỢNG ĐÃ GIAO THÀNH CÔNG, không phụ thuộc việc
        /// có tồn tại phiếu giao thất bại hay không (phiếu thất bại chỉ là 1 lần thử, sẽ được giao lại):
        ///   - Đã giao đủ số lượng đặt của tất cả SKU  -> Đơn = 5 (Hoàn tất).
        ///   - Chưa đủ nhưng đã phát sinh phiếu giao   -> Đơn = 4 (Đang giao).
        /// Trả về trạng thái mới nếu có thay đổi, null nếu không đổi.
        /// </summary>
        private async Task<byte?> DongBoTrangThaiDonHangAsync(string maDonDatHang, string? maLo)
        {
            if (string.IsNullOrWhiteSpace(maDonDatHang))
                return null;

            var donHang = await _db.DonDatHangs.FirstOrDefaultAsync(d => d.MaDonDatHang == maDonDatHang);
            if (donHang == null) return null;

            // Đơn đã hủy thì không tự động đổi
            if (donHang.TrangThaiDon == 6) return null;

            // Phải có ít nhất 1 phiếu giao mới bắt đầu tính tiến độ giao
            bool coPhieuGiao = await _db.PhieuGiaoHangs.AnyAsync(p => p.MaDonDatHang == maDonDatHang);
            if (!coPhieuGiao) return null;

            // Số lượng đặt theo từng SKU của đơn
            var soLuongDat = await _db.ChiTietDonDatHangs
                .Where(ct => ct.MaDonDatHang == maDonDatHang)
                .GroupBy(ct => ct.MaSpct)
                .Select(g => new { MaSpct = g.Key, SoLuong = g.Sum(x => x.TongSoLuongDat) })
                .ToListAsync();

            if (soLuongDat.Count == 0) return null;

            // Số lượng đã giao thành công (chỉ tính phiếu giao ở trạng thái 2)
            var soLuongDaGiao = await _db.ChiTietPhieuGiaos
                .Where(ct => ct.MaPhieuGiaoNavigation.MaDonDatHang == maDonDatHang
                          && ct.MaPhieuGiaoNavigation.TrangThaiGiaoHang == 2)
                .GroupBy(ct => ct.MaSpct)
                .Select(g => new { MaSpct = g.Key, SoLuong = g.Sum(x => x.SoLuongThucTe) })
                .ToListAsync();

            bool daGiaoDu = soLuongDat.All(dat =>
                (soLuongDaGiao.FirstOrDefault(g => g.MaSpct == dat.MaSpct)?.SoLuong ?? 0) >= dat.SoLuong);

            byte trangThaiMoi = daGiaoDu ? (byte)5 : (byte)4;

            if (donHang.TrangThaiDon == trangThaiMoi) return null;

            donHang.TrangThaiDon = trangThaiMoi;
            await _db.SaveChangesAsync();
            return trangThaiMoi;
        }

        private static string TenTrangThaiDon(byte trangThai) => trangThai switch
        {
            0 => "Chưa duyệt",
            1 => "Đã duyệt - Chờ sản xuất",
            2 => "Đang sản xuất",
            3 => "Đã chốt lô - Chờ giao hàng",
            4 => "Đang giao",
            5 => "Hoàn tất",
            6 => "Đã hủy",
            _ => $"Trạng thái {trangThai}"
        };
    }

    public class TaoPhieuGiaoRequest
    {
        public string MaDonHang { get; set; } = null!;
        public string MaPhieuXuat { get; set; } = null!;
        public string NguoiLapId { get; set; } = null!;
        public string MaNv { get; set; } = null!;
        public string TenNguoiDaiDien { get; set; } = null!;
        public string SoDienThoai { get; set; } = null!;
        public string DiaChiGiao { get; set; } = null!;
        public string? GhiChu { get; set; }
    }

    public class CapNhatTrangThaiGiaoRequest
    {
        public byte TrangThai { get; set; }
        public List<ChiTietGiaoUpdate>? ChiTiets { get; set; }
    }

    public class ChiTietGiaoUpdate
    {
        public string MaSpct { get; set; } = null!;
        public int SoLuongThucTe { get; set; }
    }
}
