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
                    ThongBao  = "Tên Đăng nhập hoặc mật khẩu không đúng."
                });

            if (taiKhoan.TrangThai == 0)
                return Unauthorized(new DangNhapResponse
                {
                    ThanhCong = false,
                    ThongBao  = "Tài khoản đã bị khoá. Vui lòng liên hệ Admin."
                });

            var token = _jwt.TaoToken(taiKhoan);

            return Ok(new DangNhapResponse
            {
                ThanhCong   = true,
                ThongBao    = "Đăng nhập thành công.",
                Token       = token,
                TenDangNhap = taiKhoan.TenDangNhap,
                HoTen       = taiKhoan.NhanVien?.HoTen,
                VaiTro      = taiKhoan.VaiTro?.TenVaiTro,
                BoPhan      = taiKhoan.NhanVien?.BoPhan?.TenBoPhan,
                MaNhanVien  = taiKhoan.MaNhanVien
            });
        }

        // POST api/auth/doimatkhau  (người dùng tự đổi)
        [HttpPost("doimatkhau")]
        [Authorize]
        public async Task<IActionResult> DoiMatKhau([FromBody] DoiMatKhauRequest req)
        {
            var maTaiKhoan = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var taiKhoan = await _db.TaiKhoans.FindAsync(maTaiKhoan);
            if (taiKhoan == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Tài khoản không tồn tại." });

            if (!BCrypt.Net.BCrypt.Verify(req.MatKhauCu, taiKhoan.MatKhau))
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Mật khẩu hiện tại không đúng." });

            if (req.MatKhauMoi == req.MatKhauCu)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Mật khẩu mới phải khác mật khẩu hiện tại." });

            taiKhoan.MatKhau = BCrypt.Net.BCrypt.HashPassword(req.MatKhauMoi);
            await _db.SaveChangesAsync();

            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Đổi mật khẩu thành công." });
        }

        // POST api/auth/datlaiquatkhau  (Admin đặt lại mật khẩu cho người khác)
        [HttpPost("datlaiquatkhau")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DatLaiMatKhau([FromBody] DatLaiMatKhauRequest req)
        {
            var taiKhoan = await _db.TaiKhoans.FindAsync(req.MaTaiKhoan);
            if (taiKhoan == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Tài khoản không tồn tại." });

            taiKhoan.MatKhau = BCrypt.Net.BCrypt.HashPassword(req.MatKhauMoi);
            await _db.SaveChangesAsync();

            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Đặt lại mật khẩu thành công. Nhân viên cần đổi mật khẩu sau khi đăng nhập." });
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
                    TrangThai = nv.TrangThai ? "Đang làm việc" : "Đã nghỉ"
                })
                .FirstOrDefaultAsync();

            return result == null ? NotFound() : Ok(result);
        }

        // PUT api/auth/capnhatthongtin  (cập nhật thông tin cá nhân của chính mình)
        [HttpPut("capnhatthongtin")]
        [Authorize]
        public async Task<IActionResult> CapNhatThongTin([FromBody] CapNhatThongTinRequest req)
        {
            var maNhanVien = int.Parse(User.FindFirstValue("MaNhanVien")!);

            var nhanVien = await _db.NhanViens.FindAsync(maNhanVien);
            if (nhanVien == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy nhân viên." });

            nhanVien.GioiTinh    = string.IsNullOrWhiteSpace(req.GioiTinh)    ? nhanVien.GioiTinh    : req.GioiTinh.Trim();
            nhanVien.NgaySinh    = req.NgaySinh    ?? nhanVien.NgaySinh;
            nhanVien.DiaChi      = string.IsNullOrWhiteSpace(req.DiaChi)      ? nhanVien.DiaChi      : req.DiaChi.Trim();
            nhanVien.SoDienThoai = string.IsNullOrWhiteSpace(req.SoDienThoai) ? nhanVien.SoDienThoai : req.SoDienThoai.Trim();
            nhanVien.Email       = string.IsNullOrWhiteSpace(req.Email)       ? nhanVien.Email       : req.Email.Trim();
            await _db.SaveChangesAsync();

            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Cập nhật thông tin thành công." });
        }
    }
}
