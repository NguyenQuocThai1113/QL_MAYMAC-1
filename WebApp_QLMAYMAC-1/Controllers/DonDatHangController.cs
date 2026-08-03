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
    public class DonDatHangController : ControllerBase
    {
        private readonly AppDbContext _db;
        public DonDatHangController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> GetDanhSach(
            [FromQuery] string? tuKhoa,
            [FromQuery] byte? trangThai,
            [FromQuery] DateOnly? tuNgay,
            [FromQuery] DateOnly? denNgay)
        {
            var query = _db.DonDatHangs
                .Include(d => d.MaKhNavigation)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                var tk = tuKhoa.Trim();
                query = query.Where(d => d.MaDonDatHang.Contains(tk)
                                      || d.MaKhNavigation.TenKh.Contains(tk)
                                      || d.NguoiLapDon.Contains(tk));
            }

            if (trangThai.HasValue)
                query = query.Where(d => d.TrangThaiDon == trangThai.Value);

            if (tuNgay.HasValue)
                query = query.Where(d => d.ThoiGianTao >= tuNgay.Value.ToDateTime(TimeOnly.MinValue));

            if (denNgay.HasValue)
                query = query.Where(d => d.ThoiGianTao <= denNgay.Value.ToDateTime(TimeOnly.MaxValue));

            var result = await query.Select(d => new
            {
                MaDonHang = d.MaDonDatHang,
                d.MaKh,
                TenKh = d.MaKhNavigation.TenKh,
                ThoiGianDat = d.ThoiGianTao,
                d.NgayHenGiao,
                d.NguoiLapDon,
                d.TongSoLuongDat,
                d.TongSoLuongDaGiao,
                SoLuongConLai = d.TongSoLuongDat - d.TongSoLuongDaGiao,
                d.TenNguoiDaiDien,
                d.SoDienThoai,
                TrangThai = d.TrangThaiDon
            }).OrderByDescending(d => d.ThoiGianDat).ToListAsync();

            return Ok(new ApiResponse { ThanhCong = true, Data = result });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetChiTiet(string id)
        {
            var don = await _db.DonDatHangs
                .Include(d => d.MaKhNavigation)
                .Include(d => d.ChiTietDonDatHangs)
                    .ThenInclude(ct => ct.MaSpctNavigation)
                .FirstOrDefaultAsync(d => d.MaDonDatHang == id);

            if (don == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy đơn hàng." });

            var result = new
            {
                MaDonHang = don.MaDonDatHang,
                don.MaKh,
                TenKh = don.MaKhNavigation.TenKh,
                ThoiGianDat = don.ThoiGianTao,
                don.NgayHenGiao,
                don.NguoiLapDon,
                don.TenNguoiDaiDien,
                don.SoDienThoai,
                don.TongSoLuongDat,
                don.TongSoLuongDaGiao,
                SoLuongConLai = don.TongSoLuongDat - don.TongSoLuongDaGiao,
                TrangThai = don.TrangThaiDon,
                ChiTiets = don.ChiTietDonDatHangs.Select(ct => new
                {
                    ct.MaSpct,
                    TenSPCT = ct.MaSpctNavigation.TenSpct,
                    ct.TongSoLuongDat,
                    ct.SoLuongDaGiao,
                    SoLuongConLai = ct.TongSoLuongDat - ct.SoLuongDaGiao
                }).ToList()
            };

            return Ok(new ApiResponse { ThanhCong = true, Data = result });
        }

        [HttpPost]
        [Authorize(Roles = "Admin - Admin, Bán hàng - Quản lý")]
        public async Task<IActionResult> TaoDonHang([FromBody] TaoDonHangRequest req)
        {
            if (!ModelState.IsValid)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Dữ liệu không hợp lệ." });

            if (!req.ChiTiets.Any())
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Đơn hàng phải có ít nhất 1 sản phẩm." });

            var kh = await _db.KhachHangs.FindAsync(req.MaKh);
            if (kh == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy khách hàng." });

            var nv = await _db.NhanViens.FirstOrDefaultAsync(n => n.MaNv == req.NguoiLapDonId && n.TrangThaiLamViec == 1);
            if (nv == null)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Nhân viên không hợp lệ." });

            var groupedDetails = req.ChiTiets
                .GroupBy(c => c.MaSpct)
                .Select(g => new { MaSpct = g.Key, SoLuong = g.Sum(x => x.SoLuong) })
                .ToList();

            foreach (var detail in groupedDetails)
            {
                var spct = await _db.SanPhamChiTiets.FirstOrDefaultAsync(s => s.MaSpct == detail.MaSpct);
                if (spct == null)
                    return NotFound(new ApiResponse
                    {
                        ThanhCong = false,
                        ThongBao = $"Không tìm thấy sản phẩm chi tiết: {detail.MaSpct}"
                    });

                if (spct.TrangThai != 1)
                    return BadRequest(new ApiResponse
                    {
                        ThanhCong = false,
                        ThongBao = $"Sản phẩm chi tiết '{spct.TenSpct}' đã ngừng kinh doanh, không thể đặt hàng."
                    });
            }

            using var transaction = await _db.Database.BeginTransactionAsync();
            try
            {
                var prefix = $"DH-{DateTime.Today:ddMMyy}-";
                var maxDon = await _db.DonDatHangs
                    .Where(d => d.MaDonDatHang.StartsWith(prefix))
                    .Select(d => d.MaDonDatHang)
                    .ToListAsync();

                int nextNum = 1;
                if (maxDon.Any())
                {
                    var lastNum = maxDon.Max(d => int.Parse(d.Substring(prefix.Length)));
                    nextNum = lastNum + 1;
                }

                var finalMaDonHang = $"{prefix}{nextNum:D3}";

                var don = new DonDatHang
                {
                    MaDonDatHang = finalMaDonHang,
                    MaKh = req.MaKh,
                    TenNguoiDaiDien = req.TenNguoiDaiDien,
                    SoDienThoai = req.SoDienThoai,
                    NguoiLapDonId = req.NguoiLapDonId,
                    NguoiLapDon = nv.HoTen,
                    ThoiGianTao = DateTime.Now,
                    NgayHenGiao = req.NgayHenGiao,
                    TongSoLuongDat = groupedDetails.Sum(d => d.SoLuong),
                    TongSoLuongDaGiao = 0,
                    TrangThaiDon = 0
                };

                _db.DonDatHangs.Add(don);

                foreach (var detail in groupedDetails)
                {
                    _db.ChiTietDonDatHangs.Add(new ChiTietDonDatHang
                    {
                        MaDonDatHang = finalMaDonHang,
                        MaSpct = detail.MaSpct,
                        TongSoLuongDat = detail.SoLuong,
                        SoLuongDaGiao = 0
                    });
                }

                await _db.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new ApiResponse
                {
                    ThanhCong = true,
                    ThongBao = "Tạo đơn hàng thành công.",
                    Data = new { MaDonHang = finalMaDonHang }
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new ApiResponse { ThanhCong = false, ThongBao = "Lỗi hệ thống: " + ex.Message });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin - Admin, Bán hàng - Quản lý")]
        public async Task<IActionResult> CapNhat(string id, [FromBody] TaoDonHangRequest req)
        {
            var don = await _db.DonDatHangs
                .Include(d => d.ChiTietDonDatHangs)
                .FirstOrDefaultAsync(d => d.MaDonDatHang == id);

            if (don == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy đơn hàng." });

            if (don.TrangThaiDon != 0)
                return BadRequest(new ApiResponse
                {
                    ThanhCong = false,
                    ThongBao = "Chỉ được sửa đơn hàng đang ở trạng thái 'Chưa duyệt'."
                });

            var groupedDetails = req.ChiTiets
                .GroupBy(c => c.MaSpct)
                .Select(g => new { MaSpct = g.Key, SoLuong = g.Sum(x => x.SoLuong) })
                .ToList();

            using var transaction = await _db.Database.BeginTransactionAsync();
            try
            {
                don.TenNguoiDaiDien = req.TenNguoiDaiDien;
                don.SoDienThoai = req.SoDienThoai;
                don.NgayHenGiao = req.NgayHenGiao;
                don.TongSoLuongDat = groupedDetails.Sum(d => d.SoLuong);

                _db.ChiTietDonDatHangs.RemoveRange(don.ChiTietDonDatHangs);

                foreach (var detail in groupedDetails)
                {
                    _db.ChiTietDonDatHangs.Add(new ChiTietDonDatHang
                    {
                        MaDonDatHang = id,
                        MaSpct = detail.MaSpct,
                        TongSoLuongDat = detail.SoLuong,
                        SoLuongDaGiao = 0
                    });
                }

                await _db.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Cập nhật đơn hàng thành công." });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new ApiResponse { ThanhCong = false, ThongBao = "Lỗi hệ thống: " + ex.Message });
            }
        }

        [HttpPut("{id}/duyet")]
        [Authorize(Roles = "Admin - Admin")]
        public async Task<IActionResult> DuyetDon(string id)
        {
            var don = await _db.DonDatHangs.FirstOrDefaultAsync(d => d.MaDonDatHang == id);
            if (don == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy đơn hàng." });

            if (don.TrangThaiDon != 0)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Đơn hàng đã được duyệt hoặc hủy." });

            don.TrangThaiDon = 1;
            await _db.SaveChangesAsync();

            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Duyệt đơn hàng thành công." });
        }

        [HttpPut("{id}/huy")]
        [Authorize(Roles = "Admin - Admin, Bán hàng - Quản lý")]
        public async Task<IActionResult> HuyDon(string id)
        {
            var don = await _db.DonDatHangs.FirstOrDefaultAsync(d => d.MaDonDatHang == id);
            if (don == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy đơn hàng." });

            if (don.TrangThaiDon != 0)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Chỉ được hủy đơn hàng đang ở trạng thái 'Chưa duyệt'." });

            don.TrangThaiDon = 6;
            await _db.SaveChangesAsync();

            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Hủy đơn hàng thành công." });
        }

        [HttpGet("khach-hang")]
        public async Task<IActionResult> GetKhachHang()
        {
            var result = await _db.KhachHangs.Select(k => new
            {
                k.MaKh,
                k.TenKh,
                NguoiDaiDien = k.NguoiDaiDiens.Select(n => new { n.MaNguoiDaiDien, n.TenNguoiDaiDien }).ToList(),
                SoDienThoai = k.SoDienThoaiDoanhNghieps.Select(s => new { s.MaSoDienThoai, s.SoDienThoai }).ToList(),
                DiaChi = k.DiaChiDoanhNghieps.Select(d => new { d.MaDiaChi, d.DiaChi }).ToList()
            }).ToListAsync();

            return Ok(new ApiResponse { ThanhCong = true, Data = result });
        }
    }

    public class TaoDonHangRequest
    {
        public int MaKh { get; set; }
        public string NguoiLapDonId { get; set; } = null!;
        public string TenNguoiDaiDien { get; set; } = null!;
        public string SoDienThoai { get; set; } = null!;
        public DateTime NgayHenGiao { get; set; }
        public List<ChiTietDonHangRequest> ChiTiets { get; set; } = new();
    }

    public class ChiTietDonHangRequest
    {
        public string MaSpct { get; set; } = null!;
        public int SoLuong { get; set; }
    }
}
