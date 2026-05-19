using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp_QLMAYMAC_1.Data;
using WebApp_QLMAYMAC_1.DTOs;
using WebApp_QLMAYMAC_1.Services;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace WebApp_QLMAYMAC_1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IJwtService _jwt;

        public AuthController(AppDbContext db, IJwtService jwt)
        {
            _db  = db;
            _jwt = jwt;
        }

        // POST api/auth/dangnhap
        [HttpPost("dangnhap")]
        [AllowAnonymous]
        public async Task<IActionResult> DangNhap([FromBody] DangNhapRequest req)
        {
            var taiKhoan = await _db.TaiKhoans
                .Include(tk => tk.VaiTro)
                .Include(tk => tk.NhanVien)
                    .ThenInclude(nv => nv!.BoPhan)
                .FirstOrDefaultAsync(tk => tk.TenDangNhap == req.TenDangNhap);

            if (taiKhoan == null || !BCrypt.Net.BCrypt.Verify(req.MatKhau, taiKhoan.MatKhau))
                return Unauthorized(new DangNhapResponse
                {
                    ThanhCong = false,
                    ThongBao  = "Tên ??ng nh?p ho?c m?t kh?u không ?úng."
                });

            if (taiKhoan.TrangThai == 0)
                return Unauthorized(new DangNhapResponse
                {
                    ThanhCong = false,
                    ThongBao  = "Tài kho?n ?ã b? khoá. Vui lòng liên h? Admin."
                });

            var token = _jwt.TaoToken(taiKhoan);

            return Ok(new DangNhapResponse
            {
                ThanhCong   = true,
                ThongBao    = "??ng nh?p thành công.",
                Token       = token,
                TenDangNhap = taiKhoan.TenDangNhap,
                HoTen       = taiKhoan.NhanVien?.HoTen,
                VaiTro      = taiKhoan.VaiTro?.TenVaiTro,
                BoPhan      = taiKhoan.NhanVien?.BoPhan?.TenBoPhan
            });
        }

        // POST api/auth/doimatkhau  (ng??i dùng t? ??i)
        [HttpPost("doimatkhau")]
        [Authorize]
        public async Task<IActionResult> DoiMatKhau([FromBody] DoiMatKhauRequest req)
        {
            var maTaiKhoan = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var taiKhoan = await _db.TaiKhoans.FindAsync(maTaiKhoan);
            if (taiKhoan == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Tài kho?n không t?n t?i." });

            if (!BCrypt.Net.BCrypt.Verify(req.MatKhauCu, taiKhoan.MatKhau))
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "M?t kh?u hi?n t?i không ?úng." });

            if (req.MatKhauMoi == req.MatKhauCu)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "M?t kh?u m?i ph?i khác m?t kh?u hi?n t?i." });

            taiKhoan.MatKhau = BCrypt.Net.BCrypt.HashPassword(req.MatKhauMoi);
            await _db.SaveChangesAsync();

            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "??i m?t kh?u thành công." });
        }

        // POST api/auth/datlaiquatkhau  (Admin ??t l?i m?t kh?u cho ng??i khác)
        [HttpPost("datlaiquatkhau")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DatLaiMatKhau([FromBody] DatLaiMatKhauRequest req)
        {
            var taiKhoan = await _db.TaiKhoans.FindAsync(req.MaTaiKhoan);
            if (taiKhoan == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Tài kho?n không t?n t?i." });

            taiKhoan.MatKhau = BCrypt.Net.BCrypt.HashPassword(req.MatKhauMoi);
            await _db.SaveChangesAsync();

            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "??t l?i m?t kh?u thành công. Nhân viên c?n ??i m?t kh?u sau khi ??ng nh?p." });
        }

        // GET api/auth/me  (xem thông tin b?n thân)
        [HttpGet("me")]
        [Authorize]
        public async Task<IActionResult> ThongTinCaNhan()
        {
            var maNhanVien = int.Parse(User.FindFirstValue("MaNhanVien")!);

            var result = await _db.NhanViens
                .Include(x => x.BoPhan)
                .Include(x => x.ChucVu)
                .Include(x => x.TaiKhoan)
                    .ThenInclude(tk => tk!.VaiTro)
                .Where(x => x.MaNhanVien == maNhanVien)
                .Select(nv => new
                {
                    nv.MaNhanVien,
                    nv.HoTen,
                    nv.NgaySinh,
                    nv.GioiTinh,
                    nv.SoDienThoai,
                    nv.Email,
                    nv.DiaChi,
                    BoPhan    = nv.BoPhan != null ? nv.BoPhan.TenBoPhan : null,
                    ChucVu    = nv.ChucVu != null ? nv.ChucVu.TenChucVu : null,
                    VaiTro    = nv.TaiKhoan != null && nv.TaiKhoan.VaiTro != null ? nv.TaiKhoan.VaiTro.TenVaiTro : null,
                    TrangThai = nv.TrangThai ? "?ang làm vi?c" : "?ã ngh?"
                })
                .FirstOrDefaultAsync();

            return result == null ? NotFound() : Ok(result);
        }
    }
}
