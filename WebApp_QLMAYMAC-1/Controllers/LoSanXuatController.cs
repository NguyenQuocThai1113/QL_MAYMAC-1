using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp_QLMAYMAC_1.Data;
using WebApp_QLMAYMAC_1.DTOs;
using WebApp_QLMAYMAC_1.Models;
using System.Linq;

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
        public async Task<IActionResult> GetDanhSach([FromQuery] string? keyword, [FromQuery] byte? trangThaiSanXuat)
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
            // BƯỚC 2: Thêm lệnh Where để lọc theo Tiến độ Sản Xuất
            if (trangThaiSanXuat.HasValue)
            {
                query = query.Where(l => l.TrangThaiSanXuat == trangThaiSanXuat.Value);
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
            // 1️⃣ KIỂM TRA DỮ LIỆU ĐẦU VÀO
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                return BadRequest(new ApiResponse 
                { 
                    ThanhCong = false, 
                    ThongBao = "Dữ liệu không hợp lệ: " + string.Join(", ", errors)
                });
            }

            if (string.IsNullOrWhiteSpace(dto.MaDonHang))
            {
                return BadRequest(new ApiResponse 
                { 
                    ThanhCong = false, 
                    ThongBao = "Mã đơn hàng không được để trống." 
                });
            }

            if (dto.ChiTietLos == null || dto.ChiTietLos.Count == 0)
            {
                return BadRequest(new ApiResponse 
                { 
                    ThanhCong = false, 
                    ThongBao = "Lô sản xuất phải có ít nhất 1 sản phẩm chi tiết." 
                });
            }

            if (string.IsNullOrWhiteSpace(dto.NguoiTaoLoId))
            {
                return BadRequest(new ApiResponse 
                { 
                    ThanhCong = false, 
                    ThongBao = "Mã người tạo lô không được để trống." 
                });
            }

            // 2️⃣ KIỂM TRA ĐƠN HÀNG
            var donHang = await _db.DonDatHangs
                .Include(d => d.ChiTietDonDatHangs)
                .FirstOrDefaultAsync(d => d.MaDonDatHang == dto.MaDonHang.Trim());

            if (donHang == null)
            {
                return NotFound(new ApiResponse 
                { 
                    ThanhCong = false, 
                    ThongBao = $"❌ Không tìm thấy đơn hàng: '{dto.MaDonHang}'" 
                });
            }

            // 3️⃣ KIỂM TRA TRẠNG THÁI ĐƠN HÀNG
            if (donHang.TrangThaiDon != 1)
            {
                var trangThaiTen = GetTenTrangThaiDon(donHang.TrangThaiDon);
                return BadRequest(new ApiResponse 
                { 
                    ThanhCong = false, 
                    ThongBao = $"❌ Đơn hàng không ở trạng thái 'Đã duyệt - Chờ sản xuất'. Trạng thái hiện tại: {trangThaiTen} ({donHang.TrangThaiDon})" 
                });
            }

            // 4️⃣ KIỂM TRA ĐƠN HÀNG ĐÃ CÓ LÔ CHƯA
            if (await _db.LoSanXuats.AnyAsync(l => l.MaDonDatHang == dto.MaDonHang.Trim()))
            {
                return BadRequest(new ApiResponse 
                { 
                    ThanhCong = false, 
                    ThongBao = "❌ Đơn hàng này đã có lô sản xuất rồi. Mỗi đơn hàng chỉ được tạo 1 lô." 
                });
            }

            // 5️⃣ KIỂM TRA NHÂN VIÊN TẠO LÔ
            var nhanVien = await _db.NhanViens.FirstOrDefaultAsync(n => n.MaNv == dto.NguoiTaoLoId.Trim());
            if (nhanVien == null)
            {
                return BadRequest(new ApiResponse
                {
                    ThanhCong = false,
                    ThongBao = $"❌ Mã nhân viên '{dto.NguoiTaoLoId}' không tồn tại trong hệ thống. Vui lòng kiểm tra lại mã nhân viên."
                });
            }

            if (nhanVien.TrangThaiLamViec != 1)
            {
                return BadRequest(new ApiResponse
                {
                    ThanhCong = false,
                    ThongBao = $"❌ Nhân viên '{nhanVien.HoTen}' không đang làm việc. Trạng thái: {GetTenTrangThaiNhanVien(nhanVien.TrangThaiLamViec)}"
                });
            }

            // 6️⃣ KIỂM TRA CÁC SKU TRONG LÔ
            var maSPCTs = dto.ChiTietLos.Select(x => x.MaSPCT.Trim()).Distinct().ToList();
            var sanPhamChiTiets = await _db.SanPhamChiTiets
                .Where(sp => maSPCTs.Contains(sp.MaSpct))
                .ToListAsync();

            var skuKhongTim = maSPCTs.Except(sanPhamChiTiets.Select(sp => sp.MaSpct)).ToList();
            if (skuKhongTim.Any())
            {
                return BadRequest(new ApiResponse
                {
                    ThanhCong = false,
                    ThongBao = $"❌ Sản phẩm chi tiết không tồn tại: {string.Join(", ", skuKhongTim)}"
                });
            }

            // 7️⃣ KIỂM TRA TRÙNG SKU TRONG REQUEST
            var skuTrung = dto.ChiTietLos
                .GroupBy(x => x.MaSPCT.Trim())
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            if (skuTrung.Any())
            {
                return BadRequest(new ApiResponse
                {
                    ThanhCong = false,
                    ThongBao = $"❌ Có sản phẩm chi tiết bị trùng lặp trong lô: {string.Join(", ", skuTrung)}"
                });
            }

            // 8️⃣ KIỂM TRA SỐ LƯỢNG
            var soLuongLoi = dto.ChiTietLos
                .Where(x => x.SoLuongSanXuat <= 0)
                .Select(x => $"SKU {x.MaSPCT} (SL: {x.SoLuongSanXuat})")
                .ToList();

            if (soLuongLoi.Any())
            {
                return BadRequest(new ApiResponse
                {
                    ThanhCong = false,
                    ThongBao = $"❌ Số lượng sản xuất phải > 0: {string.Join(", ", soLuongLoi)}"
                });
            }

            // 9️⃣ KIỂM TRA NGÀY BẮT ĐẦU MAY
            var ngayLoi = dto.ChiTietLos
                .Where(x => x.NgayBatDauMay == default)
                .Select(x => $"SKU {x.MaSPCT}")
                .ToList();

            if (ngayLoi.Any())
            {
                return BadRequest(new ApiResponse
                {
                    ThanhCong = false,
                    ThongBao = $"❌ Ngày bắt đầu may không được để trống: {string.Join(", ", ngayLoi)}"
                });
            }

            // 🔟 TẠO LÔ
            using var transaction = await _db.Database.BeginTransactionAsync();
            try
            {
                var prefix = $"LO-{DateTime.Today:ddMMyy}-";
                var maxLo = await _db.LoSanXuats
                    .Where(l => l.MaLo.StartsWith(prefix))
                    .MaxAsync(l => (string?)l.MaLo);

                int nextNum = maxLo == null ? 1 : int.Parse(maxLo.Substring(prefix.Length)) + 1;
                var finalMaLo = $"{prefix}{nextNum:D3}";

                // ✅ Kiểm tra mã lô không bị trùng (concurrent requests)
                if (await _db.LoSanXuats.AnyAsync(l => l.MaLo == finalMaLo))
                {
                    await transaction.RollbackAsync();
                    return BadRequest(new ApiResponse
                    {
                        ThanhCong = false,
                        ThongBao = $"❌ Mã lô '{finalMaLo}' vừa được tạo bởi người khác. Vui lòng thử lại."
                    });
                }

                // ✅ Chỉ INSERT vào LO_SAN_XUAT.
                // Trigger TR_LO_SAN_XUAT_AFTER_INSERT sẽ tự động:
                //   1. Đổi TrangThaiDon của đơn hàng sang 2
                //   2. INSERT CHI_TIET_LO_SAN_XUAT từ CHI_TIET_DON_DAT_HANG
                //   3. INSERT CHI_TIET_LO_TON_KHO từ CHI_TIET_DON_DAT_HANG
                var lo = new LoSanXuat
                {
                    MaLo = finalMaLo,
                    MaDonDatHang = dto.MaDonHang.Trim(),
                    ThoiGianTao = DateTime.Now,
                    NguoiTaoLoId = dto.NguoiTaoLoId.Trim(),
                    NguoiTaoLo = nhanVien.HoTen ?? "",
                    SoSpct = donHang.ChiTietDonDatHangs.Count,
                    TongSoLuongSanXuat = donHang.ChiTietDonDatHangs.Sum(x => x.TongSoLuongDat),
                    TrangThaiSanXuat = 0,
                    TrangThaiKiemDinh = 0,
                    TrangThaiKho = 0,
                    TongSoLuongTonKho = 0
                };

                _db.LoSanXuats.Add(lo);
                await _db.SaveChangesAsync(); // Trigger chạy tại đây
                await transaction.CommitAsync();

                return Ok(new ApiResponse
                {
                    ThanhCong = true,
                    ThongBao = $"✅ Tạo lô sản xuất thành công. Mã lô: {finalMaLo}",
                    Data = new
                    {
                        MaLo = finalMaLo,
                        SoLuongSKU = donHang.ChiTietDonDatHangs.Count,
                        TongSoLuong = donHang.ChiTietDonDatHangs.Sum(x => x.TongSoLuongDat)
                    }
                });
            }
            catch (DbUpdateException dbEx)
            {
                await transaction.RollbackAsync();
                var innerMsg = dbEx.InnerException?.Message ?? dbEx.Message;

                if (innerMsg.Contains("PRIMARY KEY") || innerMsg.Contains("duplicate key"))
                {
                    return BadRequest(new ApiResponse
                    {
                        ThanhCong = false,
                        ThongBao = $"❌ Lỗi trùng dữ liệu: {innerMsg}"
                    });
                }
                if (innerMsg.Contains("FOREIGN KEY") || innerMsg.Contains("FK_"))
                {
                    return BadRequest(new ApiResponse
                    {
                        ThanhCong = false,
                        ThongBao = $"❌ Lỗi ràng buộc khóa ngoại: {innerMsg}"
                    });
                }

                return StatusCode(500, new ApiResponse
                {
                    ThanhCong = false,
                    ThongBao = $"❌ Lỗi cơ sở dữ liệu: {innerMsg}"
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                var innerMsg = ex.InnerException?.Message ?? ex.Message;
                return StatusCode(500, new ApiResponse
                {
                    ThanhCong = false,
                    ThongBao = $"❌ Lỗi hệ thống: {innerMsg}"
                });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin - Admin")]
        public async Task<IActionResult> SuaLo(string id, [FromBody] SuaLoSanXuatDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Dữ liệu không hợp lệ." });

            var loSanXuat = await _db.LoSanXuats
                .Include(l => l.ChiTietLoSanXuats)
                .FirstOrDefaultAsync(l => l.MaLo == id);

            if (loSanXuat == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy lô sản xuất." });

            if (loSanXuat.TrangThaiSanXuat > 0)
                return BadRequest(new ApiResponse
                {
                    ThanhCong = false,
                    ThongBao = "Chỉ được phép sửa Lô sản xuất khi đang ở trạng thái 'Chưa sản xuất' (0)."
                });

            using var transaction = await _db.Database.BeginTransactionAsync();
            try
            {
                foreach (var ct in dto.ChiTietLos)
                {
                    var existingChiTiet = loSanXuat.ChiTietLoSanXuats
                        .FirstOrDefault(x => x.MaSpct == ct.MaSPCT);

                    if (existingChiTiet != null)
                    {
                        existingChiTiet.NgayBatDauMay = ct.NgayBatDauMay;
                    }
                }

                await _db.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new ApiResponse { ThanhCong = true, ThongBao = "✅ Cập nhật lô sản xuất thành công." });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new ApiResponse { ThanhCong = false, ThongBao = $"❌ Lỗi hệ thống: {ex.Message}" });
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

            if (dto.TrangThaiSanXuat == 4 || dto.TrangThaiSanXuat == 3)
            {
                lo.TrangThaiKiemDinh = 0;
            }

            await _db.SaveChangesAsync();

            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "✅ Cập nhật trạng thái sản xuất thành công." });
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

                return Ok(new ApiResponse { ThanhCong = true, ThongBao = "✅ Xóa lô sản xuất thành công." });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new ApiResponse
                {
                    ThanhCong = false,
                    ThongBao = $"❌ Lỗi hệ thống: {ex.Message}"
                });
            }
        }

        // 🛠️ HELPER METHODS
        private string GetTenTrangThaiDon(byte trangThai)
        {
            return trangThai switch
            {
                0 => "Chưa duyệt",
                1 => "Đã duyệt - Chờ sản xuất",
                2 => "Đang sản xuất",
                3 => "Đã Chốt lô (Chờ giao hàng)",
                4 => "Đang giao",
                5 => "Hoàn tất",
                6 => "Đã hủy",
                _ => "Không xác định"
            };
        }

        private string GetTenTrangThaiNhanVien(byte trangThai)
        {
            return trangThai switch
            {
                0 => "Chưa làm việc",
                1 => "Đang làm việc",
                2 => "Đang nghỉ phép",
                3 => "Đã nghỉ việc",
                _ => "Không xác định"
            };
        }
    }
}