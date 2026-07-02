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
    [Authorize(Roles = "Ban Giám đốc - Giám đốc, Kho - Quản lý, Sản xuất - Quản lý, Kiểm định Chất lượng - Quản lý")]
    public class PhieuNhapKhoController : ControllerBase
    {
        private readonly AppDbContext _db;
        public PhieuNhapKhoController(AppDbContext db) => _db = db;

        // GET api/PhieuNhapKho
        [HttpGet]
        public async Task<IActionResult> GetDanhSachNhapKho([FromQuery] DateOnly? tuNgay, [FromQuery] DateOnly? denNgay)
        {
            var query = _db.PhieuNhapKhos
                .Include(p => p.NguoiLap)
                .Include(p => p.PhieuNhapKhoChiTiets)
                    .ThenInclude(ct => ct.MaSpctNavigation).ThenInclude(s => s.MaSanPhamNavigation).ThenInclude(sp => sp.MaLoaiNavigation)
                .AsQueryable();

            if (tuNgay.HasValue)
                query = query.Where(p => p.NgayLap >= tuNgay.Value.ToDateTime(TimeOnly.MinValue));
            if (denNgay.HasValue)
                query = query.Where(p => p.NgayLap <= denNgay.Value.ToDateTime(TimeOnly.MaxValue));

            var result = await query.Select(p => new
            {
                MaPhieu = p.MaPhieuNhap,
                p.LoaiPhieuNhap,
                p.MaLo,
                p.NgayLap,
                NguoiLap = p.NguoiLap.HoTen,
                ChiTiets = p.PhieuNhapKhoChiTiets.Select(ct => new { ct.MaSpct, ct.SoLuong }).ToList()
            }).OrderByDescending(p => p.NgayLap).ToListAsync();

            return Ok(new ApiResponse { ThanhCong = true, Data = result });
        }

        // POST api/PhieuNhapKho
        [HttpPost]
        [Authorize(Roles = "Ban Giám đốc - Giám đốc, Kho - Quản lý, Kiểm định Chất lượng - Quản lý")]
        public async Task<IActionResult> TaoPhieuNhap([FromBody] LapPhieuNhapKhoRequest req)
        {
            if (!req.ChiTiets.Any()) return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Chi tiết rỗng!" });

            var loSanXuat = await _db.LoSanXuats.FirstOrDefaultAsync(l => l.MaLo == req.MaLo);
            if (loSanXuat == null) return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy lô sản xuất." });

            if (!await _db.NhanViens.AnyAsync(nv => nv.MaNhanVien == req.NguoiLapId && nv.TrangThaiLamViec == 1))
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Nhân viên không hợp lệ." });

            var groupedDetails = req.ChiTiets
                .GroupBy(c => c.MaSpct)
                .Select(g => new { MaSpct = g.Key, SoLuong = g.Sum(x => x.SoLuong) })
                .ToList();

            using var transaction = await _db.Database.BeginTransactionAsync();
            try
            {
                // Sinh mã tự động
                var prefix = $"PNK-{DateTime.Today:ddMMyy}-";
                var maxPhieu = await _db.PhieuNhapKhos.Where(p => p.MaPhieuNhap.StartsWith(prefix)).MaxAsync(p => (string?)p.MaPhieuNhap);
                int nextNum = maxPhieu == null ? 1 : int.Parse(maxPhieu.Substring(prefix.Length)) + 1;
                var finalMaPhieu = $"{prefix}{nextNum:D3}";

                // 1. Master
                var phieu = new PhieuNhapKho
                {
                    MaPhieuNhap = finalMaPhieu,
                    LoaiPhieuNhap = req.LoaiPhieuNhap,
                    NgayLap = DateTime.Now,
                    MaLo = req.MaLo,
                    MaDonHang = loSanXuat.MaDonHang,
                    NguoiLapId = req.NguoiLapId
                };
                _db.PhieuNhapKhos.Add(phieu);

                // 2. Chi tiết & Cập nhật Tồn kho
                foreach (var detail in groupedDetails)
                {
                    _db.PhieuNhapKhoChiTiets.Add(new PhieuNhapKhoChiTiet
                    {
                        MaPhieuNhap = finalMaPhieu,
                        MaSpct = detail.MaSpct,
                        SoLuong = detail.SoLuong
                    });

                    var khoRecord = await _db.Khos.FirstOrDefaultAsync(k => k.MaLo == req.MaLo && k.MaSpct == detail.MaSpct);
                    if (khoRecord != null)
                    {
                        // ĐÃ XÓA: khoRecord.SoLuongNhapKho += detail.SoLuong; (Sẽ tự tăng nhờ TR_PhieuNhapKho_XuLy)

                        // Áp dụng Logic phân loại Nhập kho hoàn trả (Nhiệm vụ 3)
                        if (req.LoaiPhieuNhap == "Nhập kho hàng bị hoàn trả")
                        {
                            khoRecord.SoLuongQcdat += detail.SoLuong;
                        }
                        else
                        {
                            khoRecord.SoLuongChuaKiemDinh += detail.SoLuong;
                        }
                    }
                    else
                    {
                        _db.Khos.Add(new Kho
                        {
                            MaLo = req.MaLo,
                            MaSpct = detail.MaSpct,
                            SoLuongNhapKho = 0, // SQL Trigger tự tính cộng dồn từ 0 tránh nhân đôi
                            SoLuongChuaKiemDinh = req.LoaiPhieuNhap == "Nhập kho hàng bị hoàn trả" ? 0 : detail.SoLuong, 
                            SoLuongQcdat = req.LoaiPhieuNhap == "Nhập kho hàng bị hoàn trả" ? detail.SoLuong : 0, 
                            SoLuongXuatKho = 0,
                            TrangThaiKho = 1,
                            TrangThaiKiemDinh = 0
                        });
                    }
                }

                await _db.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Lập phiếu nhập thành công.", Data = new { finalMaPhieu } });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new ApiResponse { ThanhCong = false, ThongBao = "Lỗi hệ thống: " + ex.Message });
            }
        }
    }
}