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
    [Authorize(Roles = "Ban Giám đốc - Giám đốc, Sản xuất - Quản lý, Bán hàng - Quản lý")]
    public class DonDatHangController : ControllerBase
    {
        private readonly AppDbContext _db;
        public DonDatHangController(AppDbContext db) => _db = db;

        // GET: api/DonDatHang - Danh sách hoặc tìm kiếm đơn hàng
        [HttpGet]
        public async Task<IActionResult> Get(
            [FromQuery] string? tuKhoa, 
            [FromQuery] byte? trangThai,
            [FromQuery] DateOnly? tuNgay,
            [FromQuery] DateOnly? denNgay)
        {
            var query = _db.DonDatHangs.Include(d => d.MaKhNavigation).AsQueryable();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                var tk = tuKhoa.Trim();
                query = query.Where(d => d.MaDonHang.Contains(tk) 
                                      || d.TenKh.Contains(tk) 
                                      || d.DiaChiGiaoHang.Contains(tk));
            }

            if (trangThai.HasValue)
                query = query.Where(d => d.TrangThai == trangThai.Value);

            if (tuNgay.HasValue)
                query = query.Where(d => d.ThoiGianDat >= tuNgay.Value.ToDateTime(TimeOnly.MinValue));

            if (denNgay.HasValue)
                query = query.Where(d => d.ThoiGianDat <= denNgay.Value.ToDateTime(TimeOnly.MaxValue));

            var result = await query
                .Select(d => new
                {
                    d.MaDonHang,
                    d.MaKh,
                    d.TenKh,
                    d.ThoiGianDat,
                    d.DiaChiGiaoHang,
                    d.NguoiLapDonId,
                    d.NguoiLapDon,
                    d.NgayHenGiao,
                    d.TongSoLuongDat,
                    d.TongSoLuongDaGiao,
                    d.TrangThai
                })
                .OrderByDescending(d => d.ThoiGianDat)
                .ToListAsync();

            return Ok(new ApiResponse { ThanhCong = true, Data = result });
        }

        // GET: api/DonDatHang/{id} - Chi tiết danh sách đặt hàng
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var don = await _db.DonDatHangs
                .Include(d => d.DonDatHangChiTiets)
                    .ThenInclude(ct => ct.MaSpctNavigation).ThenInclude(s => s.MaSanPhamNavigation)
                .Include(d => d.DonDatHangChiTiets)
                    .ThenInclude(ct => ct.MaSpctNavigation).ThenInclude(s => s.MaMauNavigation)
                .Include(d => d.DonDatHangChiTiets)
                    .ThenInclude(ct => ct.MaSpctNavigation).ThenInclude(s => s.MaKichThuocNavigation)
                .FirstOrDefaultAsync(d => d.MaDonHang == id);

            if (don == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy đơn hàng." });

            var result = new
            {
                don.MaDonHang,
                don.MaKh,
                don.TenKh,
                don.ThoiGianDat,
                don.DiaChiGiaoHang,
                don.NguoiLapDonId,
                don.NguoiLapDon,
                don.NgayHenGiao,
                don.TongSoLuongDat,
                don.TongSoLuongDaGiao,
                don.TrangThai,
                ChiTiets = don.DonDatHangChiTiets.Select(ct => new
                {
                    ct.MaSpct,
                    TenSanPhamChiTiet = ct.MaSpctNavigation.TenSpct,
                    TenMau = ct.MaSpctNavigation.MaMauNavigation.TenMau,
                    TenKichThuoc = ct.MaSpctNavigation.MaKichThuocNavigation.TenKichThuoc,
                    ct.SoLuongDat,
                    ct.SoLuongDaGiao,
                    SoLuongConLai = ct.SoLuongConLai ?? (ct.SoLuongDat - ct.SoLuongDaGiao)
                }).ToList()
            };

            return Ok(new ApiResponse { ThanhCong = true, Data = result });
        }

        // POST: api/DonDatHang - Tạo đơn đặt hàng mới
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] DonDatHangCreateRequest req)
        {
            if (req.ChiTiets == null || !req.ChiTiets.Any())
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Danh sách chi tiết sản phẩm rỗng!" });

            if (req.ChiTiets.Any(c => c.SoLuongDat <= 0))
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Số lượng đặt của từng mặt hàng phải lớn hơn 0." });

            var kh = await _db.KhachHangs.FirstOrDefaultAsync(k => k.MaKh == req.MaKh);
            if (kh == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Khách hàng không tồn tại." });

            var nv = await _db.NhanViens.FirstOrDefaultAsync(n => n.MaNhanVien == req.NguoiLapDonId && n.TrangThaiLamViec == 1);
            if (nv == null)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Nhân viên lập đơn hàng không hợp lệ hoặc đã nghỉ việc." });

            // Tránh sập EF Tracking khi gộp dữ liệu trùng SKU
            var groupedDetails = req.ChiTiets
                .GroupBy(c => c.MaSpct)
                .Select(g => new { MaSpct = g.Key, SoLuongDat = g.Sum(x => x.SoLuongDat) })
                .ToList();

            // Xác thực xem SKU nào không hợp lệ trong database
            foreach (var detail in groupedDetails)
            {
                var isExistSp = await _db.SanPhamChiTiets.AnyAsync(s => s.MaSpct == detail.MaSpct);
                if (!isExistSp)
                {
                    return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = $"Mã sản phẩm chi tiết CLS-SKU '{detail.MaSpct}' không tồn tại!" });
                }
            }

            // Chống race-condition ID và trùng lắp thao tác bằng giao dịch Serializable hoàn chỉnh
            using var transaction = await _db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
            try
            {
                // Sinh mã chuẩn: DH-ddMMyy-XXX
                var dateStr = DateTime.Today.ToString("ddMMyy");
                var prefix = $"DH-{dateStr}-";

                var listToday = await _db.DonDatHangs
                    .Where(d => d.MaDonHang.StartsWith(prefix))
                    .Select(d => d.MaDonHang)
                    .ToListAsync();

                int nextNum = 1;
                if (listToday.Any())
                {
                    nextNum = listToday
                        .Select(m => int.TryParse(m.Substring(prefix.Length), out int num) ? num : 0)
                        .Max() + 1;
                }
                var finalMaDonHang = $"{prefix}{nextNum:D3}";

                // Tính toán tổng số lượng đặt
                int totalQty = groupedDetails.Sum(g => g.SoLuongDat);

                // Tạo Master Đơn đặt hàng
                var don = new DonDatHang
                {
                    MaDonHang = finalMaDonHang,
                    MaKh = req.MaKh,
                    TenKh = kh.TenKh,
                    ThoiGianDat = DateTime.Now,
                    DiaChiGiaoHang = req.DiaChiGiaoHang.Trim(),
                    NguoiLapDonId = req.NguoiLapDonId,
                    NguoiLapDon = nv.HoTen, // Tự động gán Họ tên nhân viên
                    NgayHenGiao = req.NgayHenGiao.ToDateTime(TimeOnly.MinValue),
                    TongSoLuongDat = totalQty,
                    TongSoLuongDaGiao = 0,
                    TrangThai = 0 // Mặc định: 0 [Chưa duyệt]
                };
                _db.DonDatHangs.Add(don);

                // Tạo chi tiết đơn đặt hàng
                foreach (var detail in groupedDetails)
                {
                    _db.DonDatHangChiTiets.Add(new DonDatHangChiTiet
                    {
                        MaDonHang = finalMaDonHang,
                        MaSpct = detail.MaSpct,
                        SoLuongDat = detail.SoLuongDat,
                        SoLuongDaGiao = 0,
                        SoLuongConLai = detail.SoLuongDat
                    });
                }

                // XÓA dòng kh.TongSoDonDaDat += 1; vì trigger TR_DonDatHang_CountKhachHang đã tự làm dưới database

                await _db.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new ApiResponse 
                { 
                    ThanhCong = true, 
                    ThongBao = "Tạo đơn đặt hàng mới thành công.", 
                    Data = new { MaDonHang = finalMaDonHang } 
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new ApiResponse { ThanhCong = false, ThongBao = "Lỗi hệ thống: " + ex.Message });
            }
        }

        // PUT: api/DonDatHang/{id} - Cập nhật thông tin đơn hàng (Chỉ cho phép khi trạng thái = 0 [Chưa duyệt])
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] DonDatHangUpdateRequest req)
        {
            var don = await _db.DonDatHangs
                .Include(d => d.DonDatHangChiTiets)
                .FirstOrDefaultAsync(d => d.MaDonHang == id);

            if (don == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy đơn hàng chỉnh sửa." });

            if (don.TrangThai != 0)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Đơn đặt hàng đã vượt qua giai đoạn xử lý thương thảo ban đầu, không được phép sửa." });

            if (req.ChiTiets == null || !req.ChiTiets.Any())
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Chi tiết đơn hàng sửa đổi không được rỗng." });

            if (req.ChiTiets.Any(c => c.SoLuongDat <= 0))
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Hãy nhập số lượng sửa đổi lớn hơn 0." });

            var groupedDetails = req.ChiTiets
                .GroupBy(c => c.MaSpct)
                .Select(g => new { MaSpct = g.Key, SoLuongDat = g.Sum(x => x.SoLuongDat) })
                .ToList();

            using var transaction = await _db.Database.BeginTransactionAsync();
            try
            {
                don.DiaChiGiaoHang = req.DiaChiGiaoHang.Trim();
                don.NgayHenGiao = req.NgayHenGiao.ToDateTime(TimeOnly.MinValue);
                don.TongSoLuongDat = groupedDetails.Sum(g => g.SoLuongDat);

                // Loại bỏ chi tiết cũ để nạp chi tiết mới ghi đè
                _db.DonDatHangChiTiets.RemoveRange(don.DonDatHangChiTiets);

                foreach (var detail in groupedDetails)
                {
                    _db.DonDatHangChiTiets.Add(new DonDatHangChiTiet
                    {
                        MaDonHang = don.MaDonHang,
                        MaSpct = detail.MaSpct,
                        SoLuongDat = detail.SoLuongDat,
                        SoLuongDaGiao = 0,
                        SoLuongConLai = detail.SoLuongDat
                    });
                }

                await _db.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Cập nhật đơn hàng thành công." });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new ApiResponse { ThanhCong = false, ThongBao = "Lỗi cập nhật: " + ex.Message });
            }
        }

        // PUT: api/DonDatHang/{id}/duyet - Duyệt đơn đặt hàng (0 -> 1)
        [HttpPut("{id}/duyet")]
        public async Task<IActionResult> DuyetDon(string id)
        {
            var don = await _db.DonDatHangs.FirstOrDefaultAsync(d => d.MaDonHang == id);
            if (don == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy đơn hàng duyệt." });

            if (don.TrangThai != 0)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Đơn đã được xử lý qua bước duyệt này từ trước." });

            don.TrangThai = 1; // 1: Đã duyệt - Chờ sản xuất
            await _db.SaveChangesAsync();

            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Duyệt đơn đặt hàng thành công." });
        }

        // PUT: api/DonDatHang/{id}/huy - Hủy đơn đặt hàng (Chỉ cho phép khi ở trạng thái 0)
        [HttpPut("{id}/huy")]
        public async Task<IActionResult> HuyDon(string id)
        {
            var don = await _db.DonDatHangs.FirstOrDefaultAsync(d => d.MaDonHang == id);
            if (don == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy đơn hàng cần hủy." });

            if (don.TrangThai != 0)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Chỉ cho phép hủy đơn khi đơn hàng ở trạng thái 'Chưa duyệt'." });

            don.TrangThai = 6; // 6: Đã hủy
            await _db.SaveChangesAsync();

            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Hủy đơn đặt hàng thành công." });
        }

        // GET: api/DonDatHang/cho-san-xuat
        // Lấy danh sách các Đơn đặt hàng ĐÃ DUYỆT (TrangThai == 1) và CHƯA TỪNG tạo Lô sản xuất
        [HttpGet("cho-san-xuat")]
        public async Task<IActionResult> GetDonHangChoSanXuat()
        {
            // Lọc ra các đơn hàng:
            // 1. Có trạng thái = 1 (Đã duyệt)
            // 2. Chưa có mặt trong bảng LoSanXuat (vì 1 Đơn chỉ tạo đúng 1 Lô theo ràng buộc UNIQUE)
            var dsDonHang = await _db.DonDatHangs
                .Where(d => d.TrangThai == 1 && !_db.LoSanXuats.Any(l => l.MaDonHang == d.MaDonHang))
                .Select(d => new
                {
                    d.MaDonHang,
                    d.TenKh,
                    d.NgayHenGiao,
                    d.TongSoLuongDat
                })
                .OrderBy(d => d.NgayHenGiao) // Ưu tiên đơn cần giao sớm lên đầu
                .ToListAsync();

            return Ok(new ApiResponse
            {
                ThanhCong = true,
                ThongBao = "Lấy danh sách đơn hàng chờ sản xuất thành công.",
                Data = dsDonHang
            });
        }
    }
}

namespace WebApp_QLMAYMAC_1.DTOs
{
    public class DonDatHangCreateRequest
    {
        public int MaKh { get; set; }
        public string DiaChiGiaoHang { get; set; } = null!;
        public string NguoiLapDonId { get; set; } = null!;
        public DateOnly NgayHenGiao { get; set; }
        public List<ChiTietDonDatHangRequest> ChiTiets { get; set; } = new();
    }

    public class DonDatHangUpdateRequest
    {
        public string DiaChiGiaoHang { get; set; } = null!;
        public DateOnly NgayHenGiao { get; set; }
        public List<ChiTietDonDatHangRequest> ChiTiets { get; set; } = new();
    }

    public class ChiTietDonDatHangRequest
    {
        public string MaSpct { get; set; } = null!;
        public int SoLuongDat { get; set; }
    }
}
