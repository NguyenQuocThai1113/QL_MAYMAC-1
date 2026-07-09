using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp_QLMAYMAC_1.Models;
using WebApp_QLMAYMAC_1.DTOs;
using WebApp_QLMAYMAC_1.Data;

namespace WebApp_QLMAYMAC_1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Yêu cầu phải đăng nhập (có token) mới được gọi API
    public class LoSanXuatController : ControllerBase
    {
        private readonly AppDbContext _db;

        public LoSanXuatController(AppDbContext db)
        {
            _db = db;
        }

        // GET: api/LoSanXuat?tuKhoa=&trangThaiSanXuat=&trangThaiKiemDinh=
        // Lấy danh sách Lô Sản Xuất có hỗ trợ tìm kiếm và lọc bộ lọc
        [HttpGet]
        public async Task<IActionResult> GetDanhSachLoSanXuat(
            [FromQuery] string? tuKhoa,
            [FromQuery] byte? trangThaiSanXuat,
            [FromQuery] byte? trangThaiKiemDinh)
        {
            var query = _db.LoSanXuats
                .Include(l => l.NguoiTaoLo) // Lấy thông tin Tên nhân viên tạo lô
                .AsQueryable();

            // Tìm kiếm theo từ khóa (Mã Lô, Mã Đơn Hàng hoặc Tên Người tạo)
            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                var keyword = tuKhoa.Trim();
                query = query.Where(l => l.MaLo.Contains(keyword) 
                                      || l.MaDonHang.Contains(keyword) 
                                      || (l.NguoiTaoLo != null && l.NguoiTaoLo.HoTen.Contains(keyword)));
            }

            // Lọc theo Trạng thái sản xuất
            if (trangThaiSanXuat.HasValue)
            {
                query = query.Where(l => l.TrangThaiSanXuat == trangThaiSanXuat.Value);
            }

            // Lọc theo Trạng thái kiểm định
            if (trangThaiKiemDinh.HasValue)
            {
                query = query.Where(l => l.TrangThaiKiemDinh == trangThaiKiemDinh.Value);
            }

            var dsLo = await query
                .OrderByDescending(l => l.NgayTaoLo) // Sắp xếp lô mới tạo lên đầu
                .Select(l => new
                {
                    l.MaLo,
                    l.MaDonHang,
                    l.NgayTaoLo,
                    NguoiTaoLoId = l.NguoiTaoLoId,
                    NguoiTao = l.NguoiTaoLo.HoTen,
                    l.TrangThaiSanXuat,
                    l.TrangThaiKiemDinh
                })
                .ToListAsync();

            return Ok(new ApiResponse
            {
                ThanhCong = true,
                ThongBao = "Lấy danh sách lô sản xuất thành công.",
                Data = dsLo
            });
        }

        // GET: api/LoSanXuat/{id}
        // Lấy chi tiết 1 Lô Sản Xuất kèm danh sách SKU được định dạng phẳng gọn gàng
        [HttpGet("{id}")]
        public async Task<IActionResult> GetChiTietLoSanXuat(string id)
        {
            var loSanXuat = await _db.LoSanXuats
                .Include(l => l.NguoiTaoLo)
                .Include(l => l.LoSanXuatChiTiets)
                    .ThenInclude(ct => ct.MaSpctNavigation)
                        .ThenInclude(spct => spct.MaSanPhamNavigation)
                .Include(l => l.LoSanXuatChiTiets)
                    .ThenInclude(ct => ct.MaSpctNavigation)
                        .ThenInclude(spct => spct.MaMauNavigation)
                .Include(l => l.LoSanXuatChiTiets)
                    .ThenInclude(ct => ct.MaSpctNavigation)
                        .ThenInclude(spct => spct.MaKichThuocNavigation)
                .FirstOrDefaultAsync(l => l.MaLo == id);

            if (loSanXuat == null)
            {
                return NotFound(new ApiResponse
                {
                    ThanhCong = false,
                    ThongBao = "Không tìm thấy Lô sản xuất này trong hệ thống!"
                });
            }

            var result = new
            {
                loSanXuat.MaLo,
                loSanXuat.MaDonHang,
                loSanXuat.NgayTaoLo,
                loSanXuat.NguoiTaoLoId,
                NguoiTao = loSanXuat.NguoiTaoLo?.HoTen ?? "N/A",
                loSanXuat.TrangThaiSanXuat,
                loSanXuat.TrangThaiKiemDinh,
                ChiTietLos = loSanXuat.LoSanXuatChiTiets.Select(ct => new
                {
                    ct.MaChiTietLo,
                    ct.MaSpct,
                    TenSanPham = ct.MaSpctNavigation?.MaSanPhamNavigation?.TenSanPham ?? "N/A",
                    TenSpct = ct.MaSpctNavigation?.TenSpct ?? "N/A",
                    MauSac = ct.MaSpctNavigation?.MaMauNavigation?.TenMau ?? "N/A",
                    KichThuoc = ct.MaSpctNavigation?.MaKichThuocNavigation?.TenKichThuoc ?? "N/A",
                    ct.SoLuongSanXuat,
                    NgayBatDauMay = ct.NgayBatDauMay.ToString("yyyy-MM-dd")
                }).ToList()
            };

            return Ok(new ApiResponse
            {
                ThanhCong = true,
                ThongBao = "Lấy chi tiết lô sản xuất thành công.",
                Data = result
            });
        }

        // POST: api/LoSanXuat
        // Tạo mới Lô Sản Xuất (1 Lô cha + Nhiều Lô chi tiết) - Tự sinh Mã Lô tăng dần LO-ddMMyy-XXX
        [HttpPost]
        public async Task<IActionResult> TaoMoiLoSanXuat([FromBody] TaoLoSanXuatDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Dữ liệu đầu vào không hợp lệ." });

            // Kiểm tra Đơn hàng có tồn tại và đã duyệt chưa
            var donHang = await _db.DonDatHangs.FindAsync(dto.MaDonHang);
            if (donHang == null)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Đơn đặt hàng không tồn tại." });

            if (donHang.TrangThai != 1) // 1 = Đã duyệt
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Chỉ được tạo Lô cho Đơn hàng đang ở trạng thái 'Đã duyệt'." });

            // Sử dụng Transaction: Đảm bảo tính toàn vẹn dữ liệu
            using var transaction = await _db.Database.BeginTransactionAsync();
            try
            {
                // PHÁT SINH MÃ LÔ TỰ ĐỘNG: LO-ddMMyy-XXX
                var dateStr = DateTime.Today.ToString("ddMMyy");
                var prefix = $"LO-{dateStr}-";

                var maxMaLoToday = await _db.LoSanXuats
                    .Where(l => l.MaLo.StartsWith(prefix))
                    .Select(l => l.MaLo)
                    .ToListAsync();

                // Lấy hậu tố số từ vị trí prefix dài ra, quy về số lớn nhất rồi tăng 1
                var nextNumber = maxMaLoToday
                    .Select(m => int.TryParse(m.Substring(prefix.Length), out int num) ? num : 0)
                    .DefaultIfEmpty(0)
                    .Max() + 1;

                var finalMaLo = $"{prefix}{nextNumber:D3}"; // Định dạng LO-ddMMyy-001, LO-ddMMyy-002...

                // 1. Lưu Master Lô
                var loMoi = new LoSanXuat
                {
                    MaLo = finalMaLo,
                    MaDonHang = dto.MaDonHang,
                    NgayTaoLo = DateTime.Now,
                    NguoiTaoLoId = dto.NguoiTaoLoId,
                    TrangThaiSanXuat = 1, // 1: Đang sản xuất
                    TrangThaiKiemDinh = 0 // 0: Chưa kiểm định
                };
                _db.LoSanXuats.Add(loMoi);

                // Cần SaveChanges trước để tạo Lô cha trong DB, làm khóa ngoại cho Lô con
                await _db.SaveChangesAsync();

                // 2. Lưu danh sách Chi tiết Lô
                var listChiTiet = new List<LoSanXuatChiTiet>();
                foreach (var item in dto.ChiTietLos)
                {
                    listChiTiet.Add(new LoSanXuatChiTiet
                    {
                        MaLo = finalMaLo,
                        MaSpct = item.MaSPCT,
                        SoLuongSanXuat = item.SoLuongSanXuat,
                        NgayBatDauMay = item.NgayBatDauMay
                    });
                }

                _db.LoSanXuatChiTiets.AddRange(listChiTiet);

                // Lưu ý: Sau khi lưu, Trigger dưới DB sẽ tự động chuyển trạng thái đơn hàng thành 2 (Đang SX) và InitKho rỗng cho SPCT.
                await _db.SaveChangesAsync();

                // Xác nhận giao dịch thành công
                await transaction.CommitAsync();

                return Ok(new ApiResponse
                {
                    ThanhCong = true,
                    ThongBao = "Khởi tạo Lô sản xuất thành công!",
                    Data = new { maLo = finalMaLo }
                });
            }
            catch (Exception ex)
            {
                // Xảy ra lỗi bất kỳ thì hủy bỏ toàn bộ thay đổi
                await transaction.RollbackAsync();
                return StatusCode(500, new ApiResponse
                {
                    ThanhCong = false,
                    ThongBao = "Lỗi hệ thống khi tạo Lô: " + (ex.InnerException?.Message ?? ex.Message)
                });
            }
        }

        // PUT: api/LoSanXuat/{id}/trang-thai-san-xuat
        // Cập nhật TIẾN ĐỘ SẢN XUẤT của Lô (0: Chưa SX -> 1: Đang SX -> 2: Đã SX xong).
        // KHÔNG đụng chạm tới Kho hay Kiểm định (QC). Việc kiểm định do QC nhập tay qua api/kho/kiem-dinh,
        // và chốt đạt chuẩn do Admin thực hiện qua api/kho/chot-lo (đúng luồng E -> F -> I của đặc tả).
        // Actor: Admin, Quản lý Sản xuất.
        [HttpPut("{id}/trang-thai-san-xuat")]
        [Authorize(Roles = "Ban Giám đốc - Giám đốc, Sản xuất - Quản lý")]
        public async Task<IActionResult> CapNhatTrangThaiSanXuat(string id, [FromBody] CapNhatTrangThaiSanXuatDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Trạng thái sản xuất không hợp lệ." });

            var loSanXuat = await _db.LoSanXuats.FindAsync(id);
            if (loSanXuat == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy mã Lô này!" });

            // Lô đã đạt chuẩn QC (đã chốt) thì khóa luôn tiến độ sản xuất để bảo toàn dữ liệu
            if (loSanXuat.TrangThaiKiemDinh == 3)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Lô đã đạt chuẩn QC (đã chốt), không thể thay đổi trạng thái sản xuất." });

            // Không cho lùi tiến độ về mốc thấp hơn (chỉ tiến 0 -> 1 -> 2)
            if (dto.TrangThaiSanXuat < loSanXuat.TrangThaiSanXuat)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Không thể lùi trạng thái sản xuất về mốc trước đó." });

            loSanXuat.TrangThaiSanXuat = dto.TrangThaiSanXuat;

            try
            {
                await _db.SaveChangesAsync();
                return Ok(new ApiResponse
                {
                    ThanhCong = true,
                    ThongBao = "Cập nhật trạng thái sản xuất thành công.",
                    Data = new { loSanXuat.MaLo, loSanXuat.TrangThaiSanXuat }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse
                {
                    ThanhCong = false,
                    ThongBao = "Lỗi hệ thống khi cập nhật trạng thái sản xuất: " + ex.Message
                });
            }
        }

        // DELETE: api/LoSanXuat/{id}
        // Xóa lô sản xuất nếu người dùng nhập sai, có kiểm tra các ràng buộc thực thể liên quan
        [HttpDelete("{id}")]
        public async Task<IActionResult> XoaLoSanXuat(string id)
        {
            var loSanXuat = await _db.LoSanXuats
                .Include(l => l.LoSanXuatChiTiets)
                .Include(l => l.PhieuNhapKhos)
                .Include(l => l.PhieuXuatKhos)
                .Include(l => l.PhieuGiaoHangs)
                .Include(l => l.Khos)
                .FirstOrDefaultAsync(l => l.MaLo == id);

            if (loSanXuat == null)
            {
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy Lô sản xuất này." });
            }

            // Ràng buộc 1: Nếu đã có phiếu nhập kho, xuất kho hoặc giao hàng từ lô này, không được xóa
            if (loSanXuat.PhieuNhapKhos.Any() || loSanXuat.PhieuXuatKhos.Any() || loSanXuat.PhieuGiaoHangs.Any())
            {
                return BadRequest(new ApiResponse
                {
                    ThanhCong = false,
                    ThongBao = "Không thể xóa Lô sản xuất này vì đã phát sinh chứng từ liên quan (Phiếu nhập, Phiếu xuất hoặc Phiếu giao hàng)."
                });
            }

            // Ràng buộc 2: Nếu kho đã có số lượng hàng thực tế (đã nhập kho thành công), không được xóa
            if (loSanXuat.Khos.Any(k => k.SoLuongQcdat > 0 || k.SoLuongChuaKiemDinh > 0 || k.SoLuongXuatKho > 0))
            {
                return BadRequest(new ApiResponse
                {
                    ThanhCong = false,
                    ThongBao = "Không thể xóa Lô sản xuất này vì kho đã ghi nhận số lượng tồn thực tế."
                });
            }

            using var transaction = await _db.Database.BeginTransactionAsync();
            try
            {
                // Xóa kệ kho rỗng liên quan
                if (loSanXuat.Khos.Any())
                {
                    _db.Khos.RemoveRange(loSanXuat.Khos);
                }

                // Xóa chi tiết lô sản xuất trước
                _db.LoSanXuatChiTiets.RemoveRange(loSanXuat.LoSanXuatChiTiets);

                // Xóa master lô sản xuất
                _db.LoSanXuats.Remove(loSanXuat);

                await _db.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new ApiResponse
                {
                    ThanhCong = true,
                    ThongBao = "Đã xóa Lô sản xuất thành công."
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new ApiResponse
                {
                    ThanhCong = false,
                    ThongBao = "Lỗi hệ thống khi xóa lô sản xuất: " + ex.Message
                });
            }
        }

        [HttpGet("dondathang-cho-san-xuat")]
        public async Task<IActionResult> GetDonHangChoSanXuat()
        {
            var list = await _db.DonDatHangs
                .Where(d => d.TrangThai == 1 && !_db.LoSanXuats.Any(l => l.MaDonHang == d.MaDonHang))
                .Select(d => new { d.MaDonHang, d.TenKh })
                .ToListAsync();

            return Ok(list);
        }
    }
}