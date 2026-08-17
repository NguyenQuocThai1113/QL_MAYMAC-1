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
    public class PhieuXuatChitietLoController : ControllerBase
    {
        private readonly AppDbContext _db;
        public PhieuXuatChitietLoController(AppDbContext db) => _db = db;

        // GET api/PhieuXuatKho
        //[HttpGet]
        //public async Task<IActionResult> GetDanhSachXuatKho([FromQuery] DateOnly? tuNgay, [FromQuery] DateOnly? denNgay)
        //{
        //    var query = _db.PhieuXuatKhos
        //        .Include(p => p.NguoiLapPhieuNavigation)
        //        .Include(p => p.ChiTietPhieuXuats)
        //            .ThenInclude(ct => ct.MaSpctNavigation)
        //        .AsQueryable();

        //    if (tuNgay.HasValue)
        //        query = query.Where(p => p.ThoiGianLap >= tuNgay.Value.ToDateTime(TimeOnly.MinValue));
        //    if (denNgay.HasValue)
        //        query = query.Where(p => p.ThoiGianLap <= denNgay.Value.ToDateTime(TimeOnly.MaxValue));

        //    var result = await query.Select(p => new
        //    {
        //        MaPhieu = p.MaPhieuXuat,
        //        p.LoaiNhanPhieuXuat,
        //        p.MaLo,
        //        p.ThoiGianLap,
        //        NguoiLap = p.NguoiLapPhieu,
        //        ChiTiets = p.ChiTietPhieuXuats.Select(ct => new { ct.MaSpct, ct.SoLuongXuat }).ToList()
        //    }).OrderByDescending(p => p.ThoiGianLap).ToListAsync();

        //    return Ok(new ApiResponse { ThanhCong = true, Data = result });
        //}

        // GET api/PhieuXuatKho
        [HttpGet]
        // 1. Thêm tham số [FromQuery] string? tuKhoa
        public async Task<IActionResult> GetDanhSachXuatKho([FromQuery] string? tuKhoa, [FromQuery] DateOnly? tuNgay, [FromQuery] DateOnly? denNgay)
        {
            var query = _db.PhieuXuatKhos
                .Include(p => p.NguoiLapPhieuNavigation)
                .Include(p => p.ChiTietPhieuXuats)
                    .ThenInclude(ct => ct.MaSpctNavigation)
                .AsQueryable();

            // 2. Lọc theo từ khóa (Mã phiếu, Nhãn, Mã lô, Người lập)
            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                var kw = tuKhoa.Trim().ToLower();
                query = query.Where(p =>
                    p.MaPhieuXuat.ToLower().Contains(kw) ||
                    p.LoaiNhanPhieuXuat.ToLower().Contains(kw) ||
                    p.MaLo.ToLower().Contains(kw) ||
                    p.NguoiLapPhieu.ToLower().Contains(kw));
            }

            if (tuNgay.HasValue)
                query = query.Where(p => p.ThoiGianLap >= tuNgay.Value.ToDateTime(TimeOnly.MinValue));
            if (denNgay.HasValue)
                query = query.Where(p => p.ThoiGianLap <= denNgay.Value.ToDateTime(TimeOnly.MaxValue));

            var result = await query.Select(p => new
            {
                MaPhieu = p.MaPhieuXuat,
                p.LoaiNhanPhieuXuat,
                p.MaLo,
                p.ThoiGianLap,
                NguoiLap = p.NguoiLapPhieu,
                ChiTiets = p.ChiTietPhieuXuats.Select(ct => new { ct.MaSpct, ct.SoLuongXuat }).ToList()
            }).OrderByDescending(p => p.ThoiGianLap).ToListAsync();

            return Ok(new ApiResponse { ThanhCong = true, Data = result });
        }

        // POST api/PhieuXuatKho
        [HttpPost]
        public async Task<IActionResult> TaoPhieuXuat([FromBody] LapPhieuXuatKhoRequest req)
        {
            if (!req.ChiTiets.Any())
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Chi tiết rỗng!" });

            var loSanXuat = await _db.LoSanXuats.FirstOrDefaultAsync(l => l.MaLo == req.MaLo);
            if (loSanXuat == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy lô." });

            if (!await _db.NhanViens.AnyAsync(nv => nv.MaNv == req.NguoiLapId && nv.TrangThaiLamViec == 1))
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Nhân viên không hợp lệ." });

            var groupedDetails = req.ChiTiets
                .GroupBy(c => c.MaSpct)
                .Select(g => new { MaSpct = g.Key, SoLuong = g.Sum(x => x.SoLuong) })
                .ToList();

            using var transaction = await _db.Database.BeginTransactionAsync();
            try
            {
                // SINH MÃ TỰ ĐỘNG
                var prefix = $"PX-{DateTime.Today:ddMMyy}-";
                var maxPhieu = await _db.PhieuXuatKhos
                    .Where(p => p.MaPhieuXuat.StartsWith(prefix))
                    .MaxAsync(p => (string?)p.MaPhieuXuat);

                int nextNum = maxPhieu == null ? 1 : int.Parse(maxPhieu.Substring(prefix.Length)) + 1;
                var finalMaPhieu = $"{prefix}{nextNum:D3}";

                // 1. Tạo Master
                var phieu = new PhieuXuatKho
                {
                    MaPhieuXuat = finalMaPhieu,
                    LoaiNhanPhieuXuat = req.LoaiPhieuXuat,
                    ThoiGianLap = DateTime.Now,
                    MaLo = req.MaLo,
                    MaDonDatHang = loSanXuat.MaDonDatHang,
                    NguoiLapPhieuId = req.NguoiLapId,
                    NguoiLapPhieu = await _db.NhanViens.Where(n => n.MaNv == req.NguoiLapId).Select(n => n.HoTen).FirstOrDefaultAsync() ?? ""
                };
                _db.PhieuXuatKhos.Add(phieu);

                // 2. Validate Tồn kho an toàn và lưu chi tiết
                foreach (var detail in groupedDetails)
                {
                    var khoRecord = await _db.ChiTietLoTonKhos.FirstOrDefaultAsync(k => k.MaLo == req.MaLo && k.MaSpct == detail.MaSpct);
                    if (khoRecord == null)
                    {
                        return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = $"Không tìm thấy SKU {detail.MaSpct} trong Lô này." });
                    }

                    int avail = khoRecord.SoLuongNhapKho - khoRecord.SoLuongXuatKho;
                    if (avail < detail.SoLuong)
                    {
                        return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = $"SKU {detail.MaSpct} không đủ hàng. Còn: {avail}, Cần xuất: {detail.SoLuong}" });
                    }

                    _db.ChiTietPhieuXuats.Add(new ChiTietPhieuXuat
                    {
                        MaPhieuXuat = finalMaPhieu,
                        MaSpct = detail.MaSpct,
                        SoLuongXuat = detail.SoLuong
                    });
                }

                // 3. Đánh giá trạng thái khi có Phiếu xuất sửa lỗi
                if (string.Equals(req.LoaiPhieuXuat?.Trim(), "Xuất kho sửa lỗi", StringComparison.OrdinalIgnoreCase))
                {
                    // Lô quay lại xưởng -> Đổi Tiến độ sản xuất: "Đang sửa hàng lỗi" (2)
                    if (loSanXuat.TrangThaiSanXuat != 2)
                    {
                        loSanXuat.TrangThaiSanXuat = 2;
                    }

                    // Đổi trạng thái QC -> "Có lỗi cần sửa" (2)
                    int tongLoi = await _db.ChiTietLoTonKhos.Where(k => k.MaLo == req.MaLo).SumAsync(k => k.SoLuongQcLoi);
                    if (tongLoi > 0)
                    {
                        loSanXuat.TrangThaiKiemDinh = 2;
                    }
                }

                await _db.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Lập phiếu xuất kho thành công.", Data = new { finalMaPhieu } });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new ApiResponse { ThanhCong = false, ThongBao = "Lỗi hệ thống: " + ex.Message });
            }
        }



        // DELETE api/PhieuXuatKho/{id} - HỦY PHIẾU XUẤT KHO (Nhiệm vụ 2)
        [HttpDelete("{id}")]
        public async Task<IActionResult> HuyPhieuXuat(string id)
        {
            var phieu = await _db.PhieuXuatKhos.FindAsync(id);
            if (phieu == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy phiếu xuất kho cần hủy." });

            try
            {
                _db.PhieuXuatKhos.Remove(phieu);
                await _db.SaveChangesAsync();
                return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Hủy phiếu xuất kho thành công." });
            }
            catch (DbUpdateException ex)
            {
                // Bắt Trigger TR_PhieuXuatKho_SafeDelete ném RAISERROR 16 khi liên kết phiếu giao
                return BadRequest(new ApiResponse 
                { 
                    ThanhCong = false, 
                    ThongBao = "Không thể hủy: " + (ex.InnerException?.Message ?? ex.Message) 
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse { ThanhCong = false, ThongBao = "Lỗi hệ thống: " + ex.Message });
            }
        }
    }
}