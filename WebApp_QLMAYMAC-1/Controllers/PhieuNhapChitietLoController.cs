using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using WebApp_QLMAYMAC_1.Data;
using WebApp_QLMAYMAC_1.DTOs;
using WebApp_QLMAYMAC_1.Models;


namespace WebApp_QLMAYMAC_1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PhieuNhapChitietLoController : ControllerBase
    {
        private readonly AppDbContext _db;
        public PhieuNhapChitietLoController(AppDbContext db) => _db = db;

        // GET api/PhieuNhapKho
        //[HttpGet]
        //[Authorize]
        //public async Task<IActionResult> GetDanhSachNhapKho([FromQuery] DateOnly? tuNgay, [FromQuery] DateOnly? denNgay)
        //{
        //    var query = _db.PhieuNhapKhos
        //        .Include(p => p.NguoiLapPhieuNavigation)
        //        .Include(p => p.ChiTietPhieuNhaps)
        //            .ThenInclude(ct => ct.MaSpctNavigation).ThenInclude(s => s.MaSpNavigation).ThenInclude(sp => sp.MaLoaiNavigation)
        //        .AsQueryable();

        //    if (tuNgay.HasValue)
        //        query = query.Where(p => p.ThoiGianLap >= tuNgay.Value.ToDateTime(TimeOnly.MinValue));
        //    if (denNgay.HasValue)
        //        query = query.Where(p => p.ThoiGianLap <= denNgay.Value.ToDateTime(TimeOnly.MaxValue));

        //    var result = await query.Select(p => new
        //    {
        //        MaPhieu = p.MaPhieuNhap,
        //        p.LoaiNhanPhieuNhap,
        //        p.MaLo,
        //        p.ThoiGianLap,
        //        NguoiLap = p.NguoiLapPhieu,
        //        ChiTiets = p.ChiTietPhieuNhaps.Select(ct => new { ct.MaSpct, ct.SoLuongNhap }).ToList()
        //    }).OrderByDescending(p => p.ThoiGianLap).ToListAsync();

        //    return Ok(new ApiResponse { ThanhCong = true, Data = result });
        //}

        // GET api/PhieuNhapKho
        [HttpGet]
        [Authorize]
        // 1. Thêm tham số [FromQuery] string? tuKhoa
        public async Task<IActionResult> GetDanhSachNhapKho([FromQuery] string? tuKhoa, [FromQuery] DateOnly? tuNgay, [FromQuery] DateOnly? denNgay)
        {
            var query = _db.PhieuNhapKhos
                .Include(p => p.NguoiLapPhieuNavigation)
                .Include(p => p.ChiTietPhieuNhaps)
                    .ThenInclude(ct => ct.MaSpctNavigation).ThenInclude(s => s.MaSpNavigation).ThenInclude(sp => sp.MaLoaiNavigation)
                .AsQueryable();

            // 2. Lọc theo từ khóa (Mã phiếu, Nhãn, Mã lô, Người lập)
            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                var kw = tuKhoa.Trim().ToLower();
                query = query.Where(p =>
                    p.MaPhieuNhap.ToLower().Contains(kw) ||
                    p.LoaiNhanPhieuNhap.ToLower().Contains(kw) ||
                    p.MaLo.ToLower().Contains(kw) ||
                    p.NguoiLapPhieu.ToLower().Contains(kw));
            }

            if (tuNgay.HasValue)
                query = query.Where(p => p.ThoiGianLap >= tuNgay.Value.ToDateTime(TimeOnly.MinValue));
            if (denNgay.HasValue)
                query = query.Where(p => p.ThoiGianLap <= denNgay.Value.ToDateTime(TimeOnly.MaxValue));

            var result = await query.Select(p => new
            {
                MaPhieu = p.MaPhieuNhap,
                p.LoaiNhanPhieuNhap,
                p.MaLo,
                p.ThoiGianLap,
                NguoiLap = p.NguoiLapPhieu,
                ChiTiets = p.ChiTietPhieuNhaps.Select(ct => new { ct.MaSpct, ct.SoLuongNhap }).ToList()
            }).OrderByDescending(p => p.ThoiGianLap).ToListAsync();

            return Ok(new ApiResponse { ThanhCong = true, Data = result });
        }


        // POST api/PhieuNhapKho
        [HttpPost]
        [Authorize(Roles = "Kho - Quản lý")]
        public async Task<IActionResult> TaoPhieuNhap([FromBody] LapPhieuNhapKhoRequest req)
        {
            try
            {
                // Validate request
                if (req == null)
                    return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Request không hợp lệ (null)." });

                if (!req.ChiTiets.Any()) 
                    return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Chi tiết phiếu không được rỗng!" });

                // Validate lô sản xuất
                var loSanXuat = await _db.LoSanXuats.FirstOrDefaultAsync(l => l.MaLo == req.MaLo);
                if (loSanXuat == null) 
                    return NotFound(new ApiResponse { ThanhCong = false, ThongBao = $"Không tìm thấy lô sản xuất: {req.MaLo}" });

                // Validate nhân viên
                var nhanVien = await _db.NhanViens.FirstOrDefaultAsync(nv => nv.MaNv == req.NguoiLapId);
                if (nhanVien == null)
                    return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = $"Nhân viên không tồn tại: {req.NguoiLapId}" });

                if (nhanVien.TrangThaiLamViec != 1)
                    return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = $"Nhân viên '{nhanVien.HoTen}' không trong tình trạng đang làm việc." });

                // ⚠️ QUAN TRỌNG: Kiểm tra trước điều kiện của trigger TR_PHIEU_NHAP_KHO_VALIDATION.
                // Nếu để trigger RAISERROR + ROLLBACK bên trong transaction của EF sẽ sinh lỗi 500 khó hiểu.
                // Bảng mã: 0 Chưa SX, 1 Đang SX, 2 Đang sửa, 3 Đã sửa xong, 4 Đã sản xuất xong.
                if (req.LoaiPhieuNhap == "Nhập kho thành phẩm" && loSanXuat.TrangThaiSanXuat != 4)
                {
                    return BadRequest(new ApiResponse
                    {
                        ThanhCong = false,
                        ThongBao = $"Không thể lập Phiếu nhập thành phẩm: Lô '{req.MaLo}' đang ở trạng thái sản xuất {loSanXuat.TrangThaiSanXuat}. Yêu cầu phải là '4: Đã sản xuất xong'."
                    });
                }

                if (req.LoaiPhieuNhap == "Nhập kho sau sửa" && loSanXuat.TrangThaiSanXuat != 3)
                {
                    return BadRequest(new ApiResponse
                    {
                        ThanhCong = false,
                        ThongBao = $"Không thể lập Phiếu nhập sau sửa: Lô '{req.MaLo}' đang ở trạng thái sản xuất {loSanXuat.TrangThaiSanXuat}. Yêu cầu phải là '3: Đã sửa xong'."
                    });
                }

                // Group and sum duplicated items
                var groupedDetails = req.ChiTiets
                    .GroupBy(c => c.MaSpct)
                    .Select(g => new { MaSpct = g.Key, SoLuong = g.Sum(x => x.SoLuong) })
                    .ToList();

                // Validate all MaSpct exist
                var spctList = await _db.SanPhamChiTiets.Where(s => groupedDetails.Select(g => g.MaSpct).Contains(s.MaSpct)).ToListAsync();
                if (spctList.Count != groupedDetails.Count)
                {
                    var missingSkus = groupedDetails
                        .Select(g => g.MaSpct)
                        .Except(spctList.Select(s => s.MaSpct))
                        .ToList();
                    return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = $"Các SKU không tồn tại: {string.Join(", ", missingSkus)}" });
                }

                using var transaction = await _db.Database.BeginTransactionAsync();
                try
                {
                    // Generate unique ID with proper locking
                    var prefix = $"PN-{DateTime.Today:ddMMyy}-";
                    var today = DateTime.Today;
                    var tomorrowStart = today.AddDays(1);
                    
                    var maxPhieu = await _db.PhieuNhapKhos
                        .Where(p => p.MaPhieuNhap.StartsWith(prefix) && p.ThoiGianLap >= today && p.ThoiGianLap < tomorrowStart)
                        .OrderByDescending(p => p.MaPhieuNhap)
                        .Select(p => p.MaPhieuNhap)
                        .FirstOrDefaultAsync();

                    int nextNum = 1;
                    if (!string.IsNullOrEmpty(maxPhieu))
                    {
                        var numPart = maxPhieu.Substring(prefix.Length);
                        if (int.TryParse(numPart, out int parsed))
                            nextNum = parsed + 1;
                    }
                    
                    var finalMaPhieu = $"{prefix}{nextNum:D3}";

                    // Check duplicate (race condition protection)
                    if (await _db.PhieuNhapKhos.AnyAsync(p => p.MaPhieuNhap == finalMaPhieu))
                    {
                        await transaction.RollbackAsync();
                        return Conflict(new ApiResponse { ThanhCong = false, ThongBao = "Mã phiếu bị trùng, vui lòng thử lại." });
                    }

                    // 1. Create master record
                    var phieu = new PhieuNhapKho
                    {
                        MaPhieuNhap = finalMaPhieu,
                        LoaiNhanPhieuNhap = req.LoaiPhieuNhap,
                        ThoiGianLap = DateTime.Now,
                        MaLo = req.MaLo,
                        MaDonDatHang = loSanXuat.MaDonDatHang,
                        NguoiLapPhieuId = req.NguoiLapId,
                        NguoiLapPhieu = nhanVien.HoTen,
                        TongSoLuongNhap = groupedDetails.Sum(d => d.SoLuong),
                        GhiChu = req.GhiChu ?? "",
                        MaPhieuGiaoHoanTra = req.LoaiPhieuNhap == "Nhập kho hàng bị hoàn trả"
                            ? (string.IsNullOrWhiteSpace(req.MaPhieuGiaoHoanTra) ? null : req.MaPhieuGiaoHoanTra.Trim())
                            : null
                    };
                    _db.PhieuNhapKhos.Add(phieu);
                    await _db.SaveChangesAsync(); // Lưu master trước

                    // 2. Create detail records.
                    // ⚠️ KHÔNG cập nhật CHI_TIET_LO_TON_KHO tại đây!
                    // Trigger TR_CHI_TIET_PHIEU_NHAP_AFTER_INSERT trong DB đã tự động:
                    //   - Cộng SoLuongNhapKho
                    //   - Cộng SoLuongChuaKiemDinh (với "Nhập kho thành phẩm" / "Nhập kho sau sửa")
                    //   - Trừ SoLuongCanSua, cập nhật TrangThaiKho / TongSoLuongTonKho của Lô
                    // Nếu cộng thêm ở C# sẽ làm tồn kho bị nhân đôi.
                    foreach (var detail in groupedDetails)
                    {
                        _db.ChiTietPhieuNhaps.Add(new ChiTietPhieuNhap
                        {
                            MaPhieuNhap = finalMaPhieu,
                            MaSpct = detail.MaSpct,
                            SoLuongNhap = detail.SoLuong
                        });
                    }

                    await _db.SaveChangesAsync();
                    await transaction.CommitAsync();

                    return Ok(new ApiResponse 
                    { 
                        ThanhCong = true, 
                        ThongBao = "✔ Lập phiếu nhập thành công.", 
                        Data = new { MaPhieuNhap = finalMaPhieu } 
                    });
                }
                catch (DbUpdateException dbEx)
                {
                    await transaction.RollbackAsync();
                    var innerMsg = dbEx.InnerException?.Message ?? dbEx.Message;

                    // Lỗi do RAISERROR trong trigger nghiệp vụ -> trả 400 kèm thông điệp gốc
                    if (dbEx.InnerException is SqlException sqlEx)
                    {
                        if (sqlEx.Class == 16 || innerMsg.Contains("[LỖI NGHIỆP VỤ") || innerMsg.Contains("[RÀNG BUỘC"))
                        {
                            return BadRequest(new ApiResponse
                            {
                                ThanhCong = false,
                                ThongBao = sqlEx.Message
                            });
                        }

                        return StatusCode(500, new ApiResponse
                        {
                            ThanhCong = false,
                            ThongBao = $"❌ Lỗi cập nhật database (SQL {sqlEx.Number}): {sqlEx.Message}"
                        });
                    }

                    return StatusCode(500, new ApiResponse 
                    { 
                        ThanhCong = false, 
                        ThongBao = $"❌ Lỗi cập nhật database:\n{innerMsg}" 
                    });
                }
                catch (Exception innerEx)
                {
                    await transaction.RollbackAsync();
                    return StatusCode(500, new ApiResponse 
                    { 
                        ThanhCong = false, 
                        ThongBao = $"❌ Lỗi xử lý transaction:\n{innerEx.GetType().Name}: {innerEx.Message}" 
                    });
                }
            }
            catch (DbUpdateException dbEx)
            {
                var innerMsg = dbEx.InnerException?.Message ?? dbEx.Message;
                return StatusCode(500, new ApiResponse 
                { 
                    ThanhCong = false, 
                    ThongBao = $"❌ Lỗi cơ sở dữ liệu:\n{innerMsg}" 
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse 
                { 
                    ThanhCong = false, 
                    ThongBao = $"❌ Lỗi hệ thống:\n{ex.GetType().Name}: {ex.Message}\n\nStack: {ex.StackTrace?.Substring(0, Math.Min(200, ex.StackTrace.Length))}" 
                });
            }
        }
    }
}