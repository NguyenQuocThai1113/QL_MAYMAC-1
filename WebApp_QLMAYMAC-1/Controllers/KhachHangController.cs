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
    [Authorize(Roles = "Ban Giám đốc - Giám đốc, Bán hàng - Quản lý")]
    public class KhachHangController : ControllerBase
    {
        private readonly AppDbContext _db;
        public KhachHangController(AppDbContext db) => _db = db;

        // GET: api/KhachHang - Xem danh sách & Tìm kiếm Khách hàng
        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] string? tuKhoa)
        {
            var query = _db.KhachHangs.AsQueryable();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                var tk = tuKhoa.Trim();
                query = query.Where(k => k.TenKh.Contains(tk) || k.MaKh.ToString().Contains(tk));
            }

            var result = await query
                .Select(k => new
                {
                    k.MaKh,
                    TenKh = k.TenKh,
                    TongSoDonDaDat = k.TongSoDonDaDat
                })
                .OrderBy(k => k.MaKh)
                .ToListAsync();

            return Ok(new ApiResponse
            {
                ThanhCong = true,
                ThongBao = "Lấy danh sách khách hàng thành công.",
                Data = result
            });
        }

        // GET: api/KhachHang/{id} - Xem chi tiết Khách hàng
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var kh = await _db.KhachHangs
                .Select(k => new
                {
                    k.MaKh,
                    TenKh = k.TenKh,
                    TongSoDonDaDat = k.TongSoDonDaDat
                })
                .FirstOrDefaultAsync(k => k.MaKh == id);

            if (kh == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy khách hàng." });

            return Ok(new ApiResponse { ThanhCong = true, Data = kh });
        }

        // POST: api/KhachHang - Thêm Khách hàng mới
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] KhachHangCreateRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.TenKh))
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Tên khách hàng không được để trống!" });

            var checkExist = await _db.KhachHangs.AnyAsync(k => k.TenKh.ToLower() == req.TenKh.Trim().ToLower());
            if (checkExist)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Tên khách hàng/doanh nghiệp đã tồn tại." });

            var kh = new KhachHang
            {
                TenKh = req.TenKh.Trim(),
                TongSoDonDaDat = 0
            };

            _db.KhachHangs.Add(kh);
            await _db.SaveChangesAsync();

            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Thêm khách hàng thành công.", Data = kh });
        }

        // PUT: api/KhachHang/{id} - Sửa khách hàng
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] KhachHangCreateRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.TenKh))
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Tên khách hàng không được để trống!" });

            var kh = await _db.KhachHangs.FirstOrDefaultAsync(k => k.MaKh == id);
            if (kh == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy khách hàng." });

            var checkExist = await _db.KhachHangs.AnyAsync(k => k.TenKh.ToLower() == req.TenKh.Trim().ToLower() && k.MaKh != id);
            if (checkExist)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Tên khách hàng mới bị trùng lắp với dữ liệu có sẵn." });

            kh.TenKh = req.TenKh.Trim();
            
            // Tự động kiểm đếm đồng bộ số lượng đơn thực tế để tránh sai lệch của db lỗi cũ
            kh.TongSoDonDaDat = await _db.DonDatHangs.CountAsync(d => d.MaKh == id);

            _db.KhachHangs.Update(kh);
            await _db.SaveChangesAsync();

            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Cập nhật khách hàng thành công." });
        }

        // DELETE: api/KhachHang/{id} - Xóa Khách hàng (Chỉ được xóa khi chưa có đơn hàng nào)
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var kh = await _db.KhachHangs.FirstOrDefaultAsync(k => k.MaKh == id);
            if (kh == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy khách hàng cần xóa." });

            var hasOrder = await _db.DonDatHangs.AnyAsync(d => d.MaKh == id);
            if (hasOrder)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Không thể xóa khách hàng này vì khách đã từng có Đơn đặt hàng trên hệ thống." });

            _db.KhachHangs.Remove(kh);
            await _db.SaveChangesAsync();

            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Xoá Khách hàng thành công." });
        }
    }
}

namespace WebApp_QLMAYMAC_1.DTOs
{
    public class KhachHangCreateRequest
    {
        public string TenKh { get; set; } = null!;
    }
}
