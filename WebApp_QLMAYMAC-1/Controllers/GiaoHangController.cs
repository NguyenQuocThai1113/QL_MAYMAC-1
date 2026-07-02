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
    [Authorize(Roles = "Ban Giám đốc - Giám đốc, Bán hàng - Quản lý, Giao hàng - Quản lý, Giao hàng - Nhân viên")]
    public class GiaoHangController : ControllerBase
    {
        private readonly AppDbContext _db;
        public GiaoHangController(AppDbContext db) => _db = db;

        // GET: api/GiaoHang - Xem danh sách phiếu giao hàng
        [HttpGet]
        public async Task<IActionResult> GetDanhSachGiaoHang(
            [FromQuery] string? tuKhoa,
            [FromQuery] byte? trangThai,
            [FromQuery] string? maDonHang)
        {
            var query = _db.PhieuGiaoHangs.AsQueryable();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                var tk = tuKhoa.Trim();
                query = query.Where(p => p.MaPhieuGiao.Contains(tk) 
                                      || p.TenKh.Contains(tk) 
                                      || p.TenNguoiGiao.Contains(tk) 
                                      || p.DiaChiGiaoHang.Contains(tk));
            }

            if (trangThai.HasValue)
                query = query.Where(p => p.TrangThai == trangThai.Value);

            if (!string.IsNullOrWhiteSpace(maDonHang))
                query = query.Where(p => p.MaDonHang == maDonHang);

            var result = await query
                .Select(p => new
                {
                    p.MaPhieuGiao,
                    p.MaDonHang,
                    p.MaPhieuXuat,
                    p.MaLo,
                    p.TenKh,
                    p.DiaChiGiaoHang,
                    p.MaNv,
                    TenNguoiGiao = p.TenNguoiGiao,
                    p.TrangThai,
                    p.GhiChu,
                    p.NgayLap
                })
                .OrderByDescending(p => p.NgayLap)
                .ToListAsync();

            return Ok(new ApiResponse { ThanhCong = true, Data = result });
        }

        // GET: api/GiaoHang/{id} - Xem chi tiết phiếu giao và sản phẩm chi tiết của lô trong phiếu giao
        [HttpGet("{id}")]
        public async Task<IActionResult> GetChiTietGiaoHang(string id)
        {
            var phieu = await _db.PhieuGiaoHangs
                .Include(p => p.PhieuGiaoHangChiTiets)
                    .ThenInclude(ct => ct.MaSpctNavigation).ThenInclude(spct => spct.MaSanPhamNavigation)
                .Include(p => p.PhieuGiaoHangChiTiets)
                    .ThenInclude(ct => ct.MaSpctNavigation).ThenInclude(spct => spct.MaMauNavigation)
                .Include(p => p.PhieuGiaoHangChiTiets)
                    .ThenInclude(ct => ct.MaSpctNavigation).ThenInclude(spct => spct.MaKichThuocNavigation)
                .FirstOrDefaultAsync(p => p.MaPhieuGiao == id);

            if (phieu == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy phiếu giao hàng." });

            var result = new
            {
                phieu.MaPhieuGiao,
                phieu.MaDonHang,
                phieu.MaPhieuXuat,
                phieu.MaLo,
                phieu.TenKh,
                phieu.DiaChiGiaoHang,
                phieu.MaNv,
                phieu.TenNguoiGiao,
                phieu.TrangThai,
                phieu.GhiChu,
                phieu.NgayLap,
                ChiTiets = phieu.PhieuGiaoHangChiTiets.Select(ct => new
                {
                    ct.MaSpct,
                    TenSanPhamChiTiet = ct.MaSpctNavigation.TenSpct,
                    TenMau = ct.MaSpctNavigation.MaMauNavigation.TenMau,
                    TenKichThuoc = ct.MaSpctNavigation.MaKichThuocNavigation.TenKichThuoc,
                    ct.SoLuongCanGiao,
                    ct.SoLuongThucTe,
                    SoLuongChuaGiao = ct.SoLuongChuaGiao ?? (ct.SoLuongCanGiao - ct.SoLuongThucTe)
                }).ToList()
            };

            return Ok(new ApiResponse { ThanhCong = true, Data = result });
        }

        // GET: api/GiaoHang/phieu-xuat-kha-dung - Lọc danh sách Phiếu xuất kho giao hàng Chưa được gán vào phiếu giao nào
        [HttpGet("phieu-xuat-kha-dung")]
        public async Task<IActionResult> GetPhieuXuatKhaDung([FromQuery] string maDonHang)
        {
            if (string.IsNullOrWhiteSpace(maDonHang))
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Vui lòng cung cấp mã đơn đặt hàng." });

            // Lấy phiếu xuất kho loại "Xuất giao hàng" (hoặc "Xuất sản xuất") chưa có trong bảng PhieuGiaoHangs
            var assignedPhieuXuats = await _db.PhieuGiaoHangs.Select(pg => pg.MaPhieuXuat).ToListAsync();

            var phieuXuats = await _db.PhieuXuatKhos
                .Where(px => px.MaDonHang == maDonHang && !assignedPhieuXuats.Contains(px.MaPhieuXuat))
                .Select(px => new
                {
                    px.MaPhieuXuat,
                    px.MaLo,
                    px.NgayLap,
                    SoLuongSp = px.PhieuXuatKhoChiTiets.Sum(ct => ct.SoLuong)
                })
                .ToListAsync();

            return Ok(new ApiResponse { ThanhCong = true, Data = phieuXuats });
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
                    n.MaNhanVien,
                    n.HoTen,
                    n.SoDienThoai,
                    ChucVu = n.MaChucVuNavigation.TenChucVu
                })
                .ToListAsync();

            return Ok(new ApiResponse { ThanhCong = true, Data = txs });
        }

        // POST: api/GiaoHang - Lập phiếu giao hàng mới
        [HttpPost]
        public async Task<IActionResult> TaoPhieuGiao([FromBody] LapPhieuGiaoHangRequest req)
        {
            var donHang = await _db.DonDatHangs.FirstOrDefaultAsync(d => d.MaDonHang == req.MaDonHang);
            if (donHang == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy đơn hàng tương ứng." });

            // Ràng buộc nghiệp vụ: Đơn hàng phải ở trạng thái "3: Đã Chốt lô" hoặc "4: Đang giao"
            if (donHang.TrangThai != 3 && donHang.TrangThai != 4)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Trạng thái đơn hàng không hợp lệ để tạo phiếu giao (Chỉ chấp nhận Đơn Đang giao hoặc Đã Chốt lô)." });

            // Đi tìm phiếu xuất kho và kiểm định xem đã gán vận đơn chưa
            var phieuXuat = await _db.PhieuXuatKhos
                .Include(p => p.PhieuXuatKhoChiTiets)
                .FirstOrDefaultAsync(px => px.MaPhieuXuat == req.MaPhieuXuat && px.MaDonHang == req.MaDonHang);

            if (phieuXuat == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy phiếu xuất kho giao hàng phù hợp." });

            var isAssigned = await _db.PhieuGiaoHangs.AnyAsync(g => g.MaPhieuXuat == req.MaPhieuXuat);
            if (isAssigned)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Phiếu xuất kho này đã được lên đơn giao nhận khác trước đó." });

            var taiXe = await _db.NhanViens.FirstOrDefaultAsync(n => n.MaNhanVien == req.MaNv && n.TrangThaiLamViec == 1);
            if (taiXe == null)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Tài xế/Nhân viên giao hàng không tồn tại hoặc đã nghỉ việc." });

            using var transaction = await _db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
            try
            {
                // SINH MÃ TỰ ĐỘNG: PG-ddMMyy-XXX
                var prefix = $"PG-{DateTime.Today:ddMMyy}-";
                var listToday = await _db.PhieuGiaoHangs
                    .Where(p => p.MaPhieuGiao.StartsWith(prefix))
                    .Select(p => p.MaPhieuGiao)
                    .ToListAsync();

                int nextNum = 1;
                if (listToday.Any())
                {
                    nextNum = listToday
                        .Select(m => int.TryParse(m.Substring(prefix.Length), out int num) ? num : 0)
                        .Max() + 1;
                }
                var finalMaPhieuGiao = $"{prefix}{nextNum:D3}";

                // Khởi tạo vận phiếu giao hàng
                var pg = new PhieuGiaoHang
                {
                    MaPhieuGiao = finalMaPhieuGiao,
                    MaDonHang = req.MaDonHang,
                    MaPhieuXuat = req.MaPhieuXuat,
                    MaLo = phieuXuat.MaLo,
                    TenKh = donHang.TenKh,
                    DiaChiGiaoHang = req.DiaChiGiaoHang.Trim(),
                    MaNv = req.MaNv,
                    TenNguoiGiao = taiXe.HoTen,
                    TrangThai = 0, // 0: Chưa giao
                    GhiChu = string.Empty,
                    NgayLap = DateTime.Now
                };

                _db.PhieuGiaoHangs.Add(pg);

                // Import từng sản phẩm từ phiếu xuất kho sang phiếu giao hàng chi tiết
                foreach (var item in phieuXuat.PhieuXuatKhoChiTiets)
                {
                    _db.PhieuGiaoHangChiTiets.Add(new PhieuGiaoHangChiTiet
                    {
                        MaPhieuGiao = finalMaPhieuGiao,
                        MaSpct = item.MaSpct,
                        SoLuongCanGiao = item.SoLuong,
                        SoLuongThucTe = 0,
                        SoLuongChuaGiao = item.SoLuong
                    });
                }

                await _db.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Tạo phiếu giao hàng thành công.", Data = new { finalMaPhieuGiao } });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new ApiResponse { ThanhCong = false, ThongBao = "Lỗi hệ thống: " + ex.Message });
            }
        }

        // PUT: api/GiaoHang/{id}/tien-do - Cập nhật tiến độ giao hàng & Xác nhận hoàn tất (Tích hợp Trigger đồng bộ Đơn hàng)
        [HttpPut("{id}/tien-do")]
        public async Task<IActionResult> CapNhatTienDo(string id, [FromBody] CapNhatTienDoGiaoHangRequest req)
        {
            var pg = await _db.PhieuGiaoHangs
                .Include(p => p.PhieuGiaoHangChiTiets)
                .FirstOrDefaultAsync(p => p.MaPhieuGiao == id);

            if (pg == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy phiếu giao hàng." });

            if (pg.TrangThai == 3)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Phiếu giao hàng này đã hoàn tất trước đó, không thể chỉnh sửa." });

            if (req.TrangThai < 0 || req.TrangThai > 4)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Trạng thái giao hàng không hợp lệ." });

            // Yêu cầu nhập lý do ghi chú nếu "Giao một phần" hoặc "Giao thất bại"
            if ((req.TrangThai == 2 || req.TrangThai == 4) && string.IsNullOrWhiteSpace(req.GhiChu))
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Vui lòng nhập ghi chú nguyên nhân do hàng bị lỗi một phần hoặc thất bại." });

            using var transaction = await _db.Database.BeginTransactionAsync();
            try
            {
                pg.TrangThai = req.TrangThai;
                pg.GhiChu = req.GhiChu?.Trim() ?? string.Empty;

                // Xử lý cập nhật số lượng chi tiết thực nhận nếu trạng thái là 2 (giao một phần), 3 (giao hoàn tất), 4 (thất bại)
                if (req.TrangThai == 3) // Giao hoàn tất 100%
                {
                    foreach (var ct in pg.PhieuGiaoHangChiTiets)
                    {
                        ct.SoLuongThucTe = ct.SoLuongCanGiao;
                        ct.SoLuongChuaGiao = 0;
                    }
                }
                else if (req.TrangThai == 4) // Giao thất bại hoàn toàn
                {
                    foreach (var ct in pg.PhieuGiaoHangChiTiets)
                    {
                        ct.SoLuongThucTe = 0;
                        ct.SoLuongChuaGiao = ct.SoLuongCanGiao;
                    }
                }
                else if (req.TrangThai == 2) // Giao một phần (Phải cung cấp danh sách số lượng thực tế nhận khách đã ký)
                {
                    if (req.CapNhatChiTiets == null || !req.CapNhatChiTiets.Any())
                        return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Thiếu danh sách chi tiết cập nhật số lượng thực tế bàn giao." });

                    foreach (var ct in pg.PhieuGiaoHangChiTiets)
                    {
                        var updateInfo = req.CapNhatChiTiets.FirstOrDefault(u => u.MaSpct == ct.MaSpct);
                        if (updateInfo == null || updateInfo.SoLuongThucTe < 0 || updateInfo.SoLuongThucTe > ct.SoLuongCanGiao)
                        {
                            return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = $"Số lượng thực nhận của SKU {ct.MaSpct} không hợp lệ (Không được < 0 hoặc vượt quá số lượng giao {ct.SoLuongCanGiao})." });
                        }

                        ct.SoLuongThucTe = updateInfo.SoLuongThucTe;
                        ct.SoLuongChuaGiao = ct.SoLuongCanGiao - updateInfo.SoLuongThucTe;
                    }
                }

                await _db.SaveChangesAsync();

                // DƯỚI ĐÂY LÀ ĐOẠN ĐỒNG BỘ TRẠNG THÁI TOÀN DATABASE (TRIGGER NGHIỆP VỤ BẰNG CODE)
                var donHang = await _db.DonDatHangs
                    .Include(d => d.DonDatHangChiTiets)
                    .FirstOrDefaultAsync(d => d.MaDonHang == pg.MaDonHang);

                if (donHang != null)
                {
                    // 1. Nếu chuyển sang Đang giao (TrangThai = 1) -> Đơn hàng tự búng sang "4: Đang giao"
                    if (pg.TrangThai == 1)
                    {
                        donHang.TrangThai = 4; // 4: Đang giao
                    }
                    // 2. Nếu phiếu giao hoàn tất thành công (TrangThai = 3) hoặc bàn giao 1 phần (TrangThai = 2)
                    else if (pg.TrangThai == 3 || pg.TrangThai == 2)
                    {
                        // Truy vấn tổng số lượng thực tế nhận từ TOÀN BỘ các phiếu giao hàng đã thành công của đơn hàng này
                        var tatCaPhieuGiaoThanhCong = await _db.PhieuGiaoHangs
                            .Include(p => p.PhieuGiaoHangChiTiets)
                            .Where(p => p.MaDonHang == donHang.MaDonHang && (p.TrangThai == 3 || p.TrangThai == 2))
                            .ToListAsync();

                        // Cộng dồn tiến độ giao hàng cho Đơn đặt hàng chi tiết
                        int tongSoDaGiaoCuaDon = 0;
                        foreach (var targetCt in donHang.DonDatHangChiTiets)
                        {
                            int tongThucGiaoSpct = tatCaPhieuGiaoThanhCong
                                .SelectMany(p => p.PhieuGiaoHangChiTiets)
                                .Where(ct => ct.MaSpct == targetCt.MaSpct)
                                .Sum(ct => ct.SoLuongThucTe);

                            targetCt.SoLuongDaGiao = tongThucGiaoSpct;
                            targetCt.SoLuongConLai = targetCt.SoLuongDat - tongThucGiaoSpct;
                            if (targetCt.SoLuongConLai < 0) targetCt.SoLuongConLai = 0;

                            tongSoDaGiaoCuaDon += tongThucGiaoSpct;
                        }

                        donHang.TongSoLuongDaGiao = tongSoDaGiaoCuaDon;

                        // Đối chiếu xem mọi mặt hàng chi tiết đã được giao đủ hết 100% chưa
                        bool checkDaGiaoDuHeThong = donHang.DonDatHangChiTiets.All(ct => ct.SoLuongDaGiao >= ct.SoLuongDat);

                        if (checkDaGiaoDuHeThong)
                        {
                            donHang.TrangThai = 5; // 5: Hoàn tất đơn hàng hoàn toàn
                        }
                        else
                        {
                            donHang.TrangThai = 4; // Vẫn đang tiếp tục gom hàng các đợt lắt nhắc khác
                        }
                    }
                }

                await _db.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Cập nhật tiến độ giao hàng và đồng bộ hệ thống thành công." });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new ApiResponse { ThanhCong = false, ThongBao = "Lỗi hệ thống: " + ex.Message });
            }
        }
    }
}

namespace WebApp_QLMAYMAC_1.DTOs
{
    public class LapPhieuGiaoHangRequest
    {
        public string MaDonHang { get; set; } = null!;
        public string MaPhieuXuat { get; set; } = null!;
        public string DiaChiGiaoHang { get; set; } = null!;
        public string MaNv { get; set; } = null!;
    }

    public class CapNhatTienDoGiaoHangRequest
    {
        public byte TrangThai { get; set; } // 1: Đang giao, 2: Đã giao một phần, 3: Đã giao hoàn tất, 4: Giao thất bại
        public string? GhiChu { get; set; }
        public List<CapNhatChiTietGiaoHang>? CapNhatChiTiets { get; set; }
    }

    public class CapNhatChiTietGiaoHang
    {
        public string MaSpct { get; set; } = null!;
        public int SoLuongThucTe { get; set; }
    }
}
