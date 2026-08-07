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
            _db = db;
            _jwt = jwt;
        }

        // POST api/auth/dangnhap
        [HttpPost("dangnhap")]
        [AllowAnonymous]
        public async Task<IActionResult> DangNhap([FromBody] DangNhapRequest req)
        {
            var taiKhoan = await _db.TaiKhoans
                .Include(tk => tk.MaNvNavigation)
                    .ThenInclude(nv => nv.MaBoPhanNavigation)
                .Include(tk => tk.MaNvNavigation)
                    .ThenInclude(nv => nv.MaChucVuNavigation)
                .FirstOrDefaultAsync(tk => tk.MaNv == req.TenDangNhap);

            if (taiKhoan == null || !BCrypt.Net.BCrypt.Verify(req.MatKhau, taiKhoan.MatKhau))
                return Unauthorized(new DangNhapResponse
                {
                    ThanhCong = false,
                    ThongBao = "Tên đăng nhập hoặc mật khẩu không đúng."
                });

            if (taiKhoan.TrangThaiTk == 0)
                return Unauthorized(new DangNhapResponse
                {
                    ThanhCong = false,
                    ThongBao = "Tài khoản đã bị khoá. Vui lòng liên hệ Admin."
                });

            var token = _jwt.TaoToken(taiKhoan);

            var boPhan = taiKhoan.MaNvNavigation?.MaBoPhanNavigation?.TenBoPhan ?? "Chưa Phân Công";
            var chucVu = taiKhoan.MaNvNavigation?.MaChucVuNavigation?.TenChucVu ?? "Chưa Phân Công";

            return Ok(new DangNhapResponse
            {
                ThanhCong = true,
                ThongBao = "Đăng nhập thành công.",
                Token = token,
                TenDangNhap = taiKhoan.MaNv,
                HoTen = taiKhoan.MaNvNavigation?.HoTen,
                VaiTro = $"{boPhan} - {chucVu}", // Trả về vai trò kết hợp cho Client xử lý giao diện
                BoPhan = boPhan,
                MaNhanVien = taiKhoan.MaNv
            });
        }

        // POST api/auth/doimatkhau (người dùng tự đổi)
        [HttpPost("doimatkhau")]
        [Authorize]
        public async Task<IActionResult> DoiMatKhau([FromBody] DoiMatKhauRequest req)
        {
            var maNhanVien = User.FindFirstValue("MaNhanVien") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(maNhanVien))
                return Unauthorized(new ApiResponse { ThanhCong = false, ThongBao = "Không thể xác định danh tính từ Token." });

            var taiKhoan = await _db.TaiKhoans.FindAsync(maNhanVien);
            if (taiKhoan == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Tài khoản không tồn tại." });

            if (!BCrypt.Net.BCrypt.Verify(req.MatKhauCu, taiKhoan.MatKhau))
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Mật khẩu hiện tại không đúng." });

            if (req.MatKhauMoi == req.MatKhauCu)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Mật khẩu mới phải khác mật khẩu hiện tại." });
            
            if (req.MatKhauMoi.Length != 6 || req.MatKhauCu.Length !=6)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Mật khẩu chỉ được 6 ký tự." });

            taiKhoan.MatKhau = BCrypt.Net.BCrypt.HashPassword(req.MatKhauMoi);
            await _db.SaveChangesAsync();

            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Đổi mật khẩu thành công." });
        }

        // POST api/auth/datlaimatkhau (Chỉ Ban Giám đốc được phép reset mật khẩu của người khác)
        [HttpPost("datlaimatkhau")]
        [Authorize(Roles = "Admin - Admin")]
        public async Task<IActionResult> DatLaiMatKhau([FromBody] DatLaiMatKhauRequest req)
        {
            var taiKhoan = await _db.TaiKhoans.FindAsync(req.MaNhanVien);
            if (taiKhoan == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Tài khoản không tồn tại." });

            // Password mặc định: 123456 (Hash BCrypt tương ứng: $2a$12$2rGy5lnIfY8uIetYHf2pGuXufJqdJyZ.vuiHw4fS5q/8a5YjR5ec2)
            taiKhoan.MatKhau = "$2a$12$2rGy5lnIfY8uIetYHf2pGuXufJqdJyZ.vuiHw4fS5q/8a5YjR5ec2";
            await _db.SaveChangesAsync();

            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Đặt lại mật khẩu thành công. Mật khẩu mặc định đã được thiết lập là '123456'." });
        }

        // GET api/auth/me (xem thông tin cá nhân)
        [HttpGet("me")]
        [Authorize]
        public async Task<IActionResult> ThongTinCaNhan()
        {
            var maNhanVien = User.FindFirstValue("MaNhanVien") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(maNhanVien))
                return Unauthorized(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy token hợp lệ." });

            var result = await _db.NhanViens
                .Include(x => x.MaBoPhanNavigation)
                .Include(x => x.MaChucVuNavigation)
                .Include(x => x.TaiKhoan)
                .Where(x => x.MaNv == maNhanVien)
                .Select(nv => new
                {
                    nv.MaNv,
                    nv.HoTen,
                    nv.GioiTinh,
                    nv.NgaySinh,
                    nv.SoDienThoai,
                    nv.Email,
                    nv.DiaChi,
                    nv.MaBoPhan,
                    BoPhan = nv.MaBoPhanNavigation != null ? nv.MaBoPhanNavigation.TenBoPhan : null,
                    nv.MaChucVu,
                    ChucVu = nv.MaChucVuNavigation != null ? nv.MaChucVuNavigation.TenChucVu : null,
                    nv.TrangThaiLamViec,
                    TrangThai = nv.TrangThaiLamViec == 1 ? "Đang làm việc" :
                                nv.TrangThaiLamViec == 2 ? "Nghỉ phép" :
                                nv.TrangThaiLamViec == 3 ? "Đã nghỉ việc" : "Chưa làm việc",
                    nv.NgayTao,
                    nv.NgayCapNhat,
                })
                .FirstOrDefaultAsync();

            return result == null ? NotFound() : Ok(result);
        }

        // PUT api/auth/capnhatthongtin
        [HttpPut("capnhatthongtin")]
        [Authorize]
        public async Task<IActionResult> CapNhatThongTin([FromBody] CapNhatThongTinRequest req)
        {
            var maNhanVien = User.FindFirstValue("MaNhanVien") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(maNhanVien))
                return Unauthorized(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy token hợp lệ." });

            var nhanVien = await _db.NhanViens.FindAsync(maNhanVien);
            if (nhanVien == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy nhân viên." });

            if (!string.IsNullOrWhiteSpace(req.HoTen))
                nhanVien.HoTen = req.HoTen.Trim();

            if (req.GioiTinh.HasValue)
                nhanVien.GioiTinh = req.GioiTinh.Value;

            if (req.NgaySinh.HasValue)
                nhanVien.NgaySinh = req.NgaySinh.Value;

            if (req.SoDienThoai != null)
                nhanVien.SoDienThoai = req.SoDienThoai.Trim();

            if (req.Email != null)
                nhanVien.Email = req.Email.Trim();

            if (req.DiaChi != null)
                nhanVien.DiaChi = req.DiaChi.Trim();

            nhanVien.NgayCapNhat = DateTime.Now;

            await _db.SaveChangesAsync();

            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Cập nhật thông tin thành công." });
        }
    }
}