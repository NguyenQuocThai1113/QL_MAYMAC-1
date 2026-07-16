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
    public class LoSanXuatController : ControllerBase
    {
        private readonly AppDbContext _db;
        public LoSanXuatController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> GetDanhSach([FromQuery] string? keyword)
        {
            var query = _db.LoSanXuats
                .Include(l => l.NguoiTaoLoNavigation)
                .Include(l => l.MaDonDatHangNavigation)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var kw = keyword.Trim();
                query = query.Where(l => l.MaLo.Contains(kw)
                                      || l.MaDonDatHang.Contains(kw)
                                      || l.NguoiTaoLo.Contains(kw));
            }

            var result = await query
                .OrderByDescending(l => l.ThoiGianTao)
                .Select(l => new
                {
                    l.MaLo,
                    MaDonHang = l.MaDonDatHang,
                    NgayTaoLo = l.ThoiGianTao,
                    l.NguoiTaoLoId,
                    l.NguoiTaoLo,
                    l.SoSpct,
                    l.TongSoLuongSanXuat,
                    l.TrangThaiSanXuat,
                    l.TrangThaiKiemDinh,
                    l.TrangThaiKho,
                    l.TongSoLuongTonKho
                })
                .ToListAsync();

            return Ok(new ApiResponse { ThanhCong = true, Data = result });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetChiTiet(string id)
        {
            var lo = await _db.LoSanXuats
                .Include(l => l.NguoiTaoLoNavigation)
                .Include(l => l.MaDonDatHangNavigation)
                .Include(l => l.ChiTietLoSanXuats)
                    .ThenInclude(ct => ct.MaSpctNavigation)
                .FirstOrDefaultAsync(l => l.MaLo == id);

            if (lo == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy lô sản xuất." });

            var result = new
            {
                lo.MaLo,
                MaDonHang = lo.MaDonDatHang,
                NgayTaoLo = lo.ThoiGianTao,
                lo.NguoiTaoLoId,
                lo.NguoiTaoLo,
                lo.SoSpct,
                lo.TongSoLuongSanXuat,
                lo.TrangThaiSanXuat,
                lo.TrangThaiKiemDinh,
                lo.TrangThaiKho,
                ChiTiets = lo.ChiTietLoSanXuats.Select(ct => new
                {
                    ct.MaSpct,
                    TenSPCT = ct.MaSpctNavigation.TenSpct,
                    ct.SoLuongSanXuat,
                    ct.SoLuongCanSua,
                    ct.NgayBatDauMay
                }).ToList()
            };

            return Ok(new ApiResponse { ThanhCong = true, Data = result });
        }

        [HttpPost]
        [Authorize(Roles = "Admin - Admin")]
        public async Task<IActionResult> TaoLo([FromBody] TaoLoSanXuatDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Dữ liệu không hợp lệ." });

            var donHang = await _db.DonDatHangs
                .Include(d => d.ChiTietDonDatHangs)
                .FirstOrDefaultAsync(d => d.MaDonDatHang == dto.MaDonHang);

            if (donHang == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy đơn hàng." });

            if (donHang.TrangThaiDon != 1)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Chỉ được tạo lô cho đơn hàng đã duyệt (trạng thái = 1)." });

            if (await _db.LoSanXuats.AnyAsync(l => l.MaDonDatHang == dto.MaDonHang))
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Đơn hàng này đã có lô sản xuất." });

            using var transaction = await _db.Database.BeginTransactionAsync();
            try
            {
                var prefix = $"LO-{DateTime.Today:ddMMyy}-";
                var maxLo = await _db.LoSanXuats
                    .Where(l => l.MaLo.StartsWith(prefix))
                    .MaxAsync(l => (string?)l.MaLo);

                int nextNum = maxLo == null ? 1 : int.Parse(maxLo.Substring(prefix.Length)) + 1;
                var finalMaLo = $"{prefix}{nextNum:D3}";

                var nguoiTao = await _db.NhanViens
                    .Where(n => n.MaNv == dto.NguoiTaoLoId)
                    .Select(n => n.HoTen)
                    .FirstOrDefaultAsync();

                // 1. Tạo Lô Master
                var lo = new LoSanXuat
                {
                    MaLo = finalMaLo,
                    MaDonDatHang = dto.MaDonHang,
                    ThoiGianTao = DateTime.Now,
                    NguoiTaoLoId = dto.NguoiTaoLoId,
                    NguoiTaoLo = nguoiTao ?? "",
                    SoSpct = donHang.ChiTietDonDatHangs.Count,
                    TongSoLuongSanXuat = donHang.TongSoLuongDat,
                    TrangThaiSanXuat = 0,
                    TrangThaiKiemDinh = 0,
                    TrangThaiKho = 0,
                    TongSoLuongTonKho = 0
                };

                _db.LoSanXuats.Add(lo);

                // 2. Tạo Chi Tiết Lô & Khởi tạo Tồn Kho rỗng
                var listChiTiet = new List<ChiTietLoSanXuat>();
                var listTonKho = new List<ChiTietLoTonKho>();

                foreach (var ct in dto.ChiTietLos)
                {
                    listChiTiet.Add(new ChiTietLoSanXuat
                    {
                        MaLo = finalMaLo,
                        MaSpct = ct.MaSPCT,
                        SoLuongSanXuat = ct.SoLuongSanXuat,
                        SoLuongCanSua = 0,
                        // DateOnly to DateOnly - no conversion needed
                        NgayBatDauMay = ct.NgayBatDauMay
                    });

                    listTonKho.Add(new ChiTietLoTonKho
                    {
                        MaLo = finalMaLo,
                        MaSpct = ct.MaSPCT,
                        SoLuongSanXuat = ct.SoLuongSanXuat,
                        SoLuongChuaKiemDinh = 0, // Khởi tạo 0 để chờ nhập kho cộng dồn lên
                        SoLuongQcdat = 0,
                        SoLuongQcLoi = 0,
                        SoLuongNhapKho = 0,
                        SoLuongXuatKho = 0
                    });
                }

                _db.ChiTietLoSanXuats.AddRange(listChiTiet);
                _db.ChiTietLoTonKhos.AddRange(listTonKho);

                // 3. Đổi trạng thái đơn hàng
                donHang.TrangThaiDon = 2;

                await _db.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new ApiResponse
                {
                    ThanhCong = true,
                    ThongBao = "Tạo lô sản xuất thành công.",
                    Data = new { MaLo = finalMaLo }
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new ApiResponse { ThanhCong = false, ThongBao = "Lỗi hệ thống: " + ex.Message });
            }
        }
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin - Admin")]
        public async Task<IActionResult> SuaLo(string id, [FromBody] SuaLoSanXuatDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Dữ liệu không hợp lệ." });

            // 1. Kiểm tra Lô tồn tại và lấy chi tiết
            var loSanXuat = await _db.LoSanXuats
                .Include(l => l.ChiTietLoSanXuats)
                .FirstOrDefaultAsync(l => l.MaLo == id);

            if (loSanXuat == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy lô sản xuất." });

            // 2. Chặn sửa nếu đã bắt đầu sản xuất
            if (loSanXuat.TrangThaiSanXuat > 0)
                return BadRequest(new ApiResponse
                {
                    ThanhCong = false,
                    ThongBao = "Chỉ được phép sửa Lô sản xuất khi đang ở trạng thái 'Chưa sản xuất' (0)."
                });

            using var transaction = await _db.Database.BeginTransactionAsync();
            try
            {
                // 3. Tiến hành cập nhật "Ngày bắt đầu may" cho từng SKU
                foreach (var ct in dto.ChiTietLos)
                {
                    var existingChiTiet = loSanXuat.ChiTietLoSanXuats
                        .FirstOrDefault(x => x.MaSpct == ct.MaSPCT);

                    if (existingChiTiet != null)
                    {
                        // DateOnly to DateOnly - no conversion needed
                        existingChiTiet.NgayBatDauMay = ct.NgayBatDauMay;
                    }
                }

                await _db.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Cập nhật lô sản xuất thành công." });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new ApiResponse { ThanhCong = false, ThongBao = "Lỗi hệ thống: " + ex.Message });
            }
        }


        [HttpPut("{id}/trang-thai-san-xuat")]
        [Authorize(Roles = "Admin - Admin, Sản xuất - Quản lý")]
        public async Task<IActionResult> CapNhatTrangThaiSanXuat(string id, [FromBody] CapNhatTrangThaiSanXuatDTO dto)
        {
            var lo = await _db.LoSanXuats.FirstOrDefaultAsync(l => l.MaLo == id);
            if (lo == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy lô sản xuất." });

            lo.TrangThaiSanXuat = dto.TrangThaiSanXuat;
            await _db.SaveChangesAsync();

            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Cập nhật trạng thái sản xuất thành công." });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin - Admin")]
        public async Task<IActionResult> XoaLo(string id)
        {
            var loSanXuat = await _db.LoSanXuats
                .Include(l => l.ChiTietLoTonKhos)
                .Include(l => l.ChiTietLoSanXuats)
                .FirstOrDefaultAsync(l => l.MaLo == id);

            if (loSanXuat == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy lô sản xuất." });

            if (loSanXuat.TrangThaiSanXuat > 0)
                return BadRequest(new ApiResponse
                {
                    ThanhCong = false,
                    ThongBao = "Không thể xóa lô đã bắt đầu sản xuất."
                });

            using var transaction = await _db.Database.BeginTransactionAsync();
            try
            {
                if (loSanXuat.ChiTietLoTonKhos.Any())
                {
                    _db.ChiTietLoTonKhos.RemoveRange(loSanXuat.ChiTietLoTonKhos);
                }

                if (loSanXuat.ChiTietLoSanXuats.Any())
                {
                    _db.ChiTietLoSanXuats.RemoveRange(loSanXuat.ChiTietLoSanXuats);
                }

                _db.LoSanXuats.Remove(loSanXuat);

                var donHang = await _db.DonDatHangs.FirstOrDefaultAsync(d => d.MaDonDatHang == loSanXuat.MaDonDatHang);
                if (donHang != null && donHang.TrangThaiDon == 2)
                {
                    donHang.TrangThaiDon = 1;
                }

                await _db.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Xóa lô sản xuất thành công." });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new ApiResponse
                {
                    ThanhCong = false,
                    ThongBao = "Lỗi hệ thống: " + ex.Message
                });
            }
        }
    }
}