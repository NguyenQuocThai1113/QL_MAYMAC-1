using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp_QLMAYMAC_1.Data;
using WebApp_QLMAYMAC_1.DTOs;

namespace WebApp_QLMAYMAC_1.Controllers
{
    /// <summary>
    /// Quản lý Nhân viên — chỉ Admin
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class NhanVienController : ControllerBase
    {
        private readonly AppDbContext _db;
        public NhanVienController(AppDbContext db) => _db = db;

        // GET api/nhanvien?tuKhoa=&maBoPhan=&maChucVu=
        [HttpGet]
        public async Task<IActionResult> DanhSach(
            [FromQuery] string? tuKhoa,
            [FromQuery] int? maBoPhan,
            [FromQuery] int? maChucVu)
        {
            var query = _db.NhanViens
                .Include(nv => nv.BoPhan)
                .Include(nv => nv.ChucVu)
                .Include(nv => nv.TaiKhoan)
                    .ThenInclude(tk => tk!.VaiTro)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
                query = query.Where(nv => nv.HoTen.Contains(tuKhoa));
            if (maBoPhan.HasValue)
                query = query.Where(nv => nv.MaBoPhan == maBoPhan);
            if (maChucVu.HasValue)
                query = query.Where(nv => nv.MaChucVu == maChucVu);

            var result = await query.OrderBy(nv => nv.MaNhanVien).Select(nv => new
            {
                nv.MaNhanVien,
                nv.HoTen,
                nv.GioiTinh,
                nv.SoDienThoai,
                nv.Email,
                BoPhan      = nv.BoPhan != null ? nv.BoPhan.TenBoPhan : "(Chưa phân công)",
                ChucVu      = nv.ChucVu != null ? nv.ChucVu.TenChucVu : "(Chưa phân công)",
                TrangThaiNV = nv.TrangThai ? "Đang làm việc" : "Đã nghỉ",
                TenDangNhap = nv.TaiKhoan != null ? nv.TaiKhoan.TenDangNhap : "(Chưa có tài khoản)",
                VaiTro      = nv.TaiKhoan != null && nv.TaiKhoan.VaiTro != null
                              ? nv.TaiKhoan.VaiTro.TenVaiTro : "",
                TrangThaiTK = nv.TaiKhoan == null ? "(Chưa có tài khoản)"
                              : nv.TaiKhoan.TrangThai == 1 ? "Hoạt động" : "Bị khoá"
            }).ToListAsync();

            return Ok(result);
        }

        // GET api/nhanvien/{id}  ← ĐÃ SỬA: dùng Select thay vì trả entity trực tiếp
        [HttpGet("{id}")]
        public async Task<IActionResult> ChiTiet(int id)
        {
            var result = await _db.NhanViens
                .Where(nv => nv.MaNhanVien == id)
                .Select(nv => new
                {
                    nv.MaNhanVien,
                    nv.HoTen,
                    nv.NgaySinh,
                    nv.GioiTinh,
                    nv.SoDienThoai,
                    nv.Email,
                    nv.DiaChi,
                    nv.NgayTao,
                    nv.NgayCapNhat,
                    MaBoPhan    = nv.MaBoPhan,
                    BoPhan      = nv.BoPhan != null ? nv.BoPhan.TenBoPhan : "(Chưa phân công)",
                    MaChucVu    = nv.MaChucVu,
                    ChucVu      = nv.ChucVu != null ? nv.ChucVu.TenChucVu : "(Chưa phân công)",
                    TrangThaiNV = nv.TrangThai ? "Đang làm việc" : "Đã nghỉ",
                    TrangThai   = nv.TrangThai,
                    TaiKhoan    = nv.TaiKhoan == null ? null : (object)new
                    {
                        nv.TaiKhoan.MaTaiKhoan,
                        nv.TaiKhoan.TenDangNhap,
                        nv.TaiKhoan.MaVaiTro,
                        VaiTro      = nv.TaiKhoan.VaiTro != null ? nv.TaiKhoan.VaiTro.TenVaiTro : "",
                        TrangThaiTK = nv.TaiKhoan.TrangThai == 1 ? "Hoạt động" : "Bị khoá"
                    }
                })
                .FirstOrDefaultAsync();

            return result == null ? NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy nhân viên." }) : Ok(result);
        }

        // POST api/nhanvien  — thêm nhân viên + tài khoản
        [HttpPost]
        public async Task<IActionResult> Them([FromBody] ThemNhanVienRequest req)
        {
            if (await _db.TaiKhoans.AnyAsync(tk => tk.TenDangNhap == req.TenDangNhap))
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Tên đăng nhập đã tồn tại." });

            if (req.Email != null && await _db.NhanViens.AnyAsync(nv => nv.Email == req.Email))
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Email đã được đăng ký." });

            using var transaction = await _db.Database.BeginTransactionAsync();
            try
            {
                var nv = new Models.NhanVien
                {
                    HoTen       = req.HoTen,
                    NgaySinh    = req.NgaySinh,
                    GioiTinh    = req.GioiTinh,
                    SoDienThoai = req.SoDienThoai,
                    Email       = req.Email,
                    DiaChi      = req.DiaChi,
                    MaBoPhan    = req.MaBoPhan,
                    MaChucVu    = req.MaChucVu
                };
                _db.NhanViens.Add(nv);
                await _db.SaveChangesAsync();

                var tk = new Models.TaiKhoan
                {
                    MaNhanVien  = nv.MaNhanVien,
                    TenDangNhap = req.TenDangNhap,
                    MatKhau     = BCrypt.Net.BCrypt.HashPassword(req.MatKhauTamThoi),
                    MaVaiTro    = req.MaVaiTro
                };
                _db.TaiKhoans.Add(tk);
                await _db.SaveChangesAsync();

                await transaction.CommitAsync();
                return Ok(new ApiResponse
                {
                    ThanhCong = true,
                    ThongBao  = "Thêm nhân viên và tài khoản thành công.",
                    Data      = new { nv.MaNhanVien }
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new ApiResponse { ThanhCong = false, ThongBao = ex.Message });
            }
        }

        // PUT api/nhanvien/{id}/trangthai-taikhoan — khoá / mở khoá
        [HttpPut("{id}/trangthai-taikhoan")]
        public async Task<IActionResult> DoiTrangThaiTaiKhoan(int id, [FromBody] DoiTrangThaiTaiKhoanRequest req)
        {
            var tk = await _db.TaiKhoans.FirstOrDefaultAsync(x => x.MaNhanVien == id);
            if (tk == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Tài khoản không tồn tại." });

            tk.TrangThai = req.TrangThaiMoi;
            await _db.SaveChangesAsync();

            return Ok(new ApiResponse
            {
                ThanhCong = true,
                ThongBao  = req.TrangThaiMoi == 0 ? "Đã khoá tài khoản." : "Đã mở khoá tài khoản."
            });
        }

        // PUT api/nhanvien/{id}/thongtin — cập nhật thông tin nhân viên (Admin)
        [HttpPut("{id}/thongtin")]
        public async Task<IActionResult> CapNhatThongTin(int id, [FromBody] CapNhatThongTinAdminRequest req)
        {
            var nv = await _db.NhanViens.FindAsync(id);
            if (nv == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Nhân viên không tồn tại." });

            if (!string.IsNullOrWhiteSpace(req.Email) && await _db.NhanViens.AnyAsync(x => x.Email == req.Email && x.MaNhanVien != id))
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Email đã được sử dụng." });

            if (!string.IsNullOrWhiteSpace(req.HoTen))    nv.HoTen       = req.HoTen.Trim();
            nv.GioiTinh    = string.IsNullOrWhiteSpace(req.GioiTinh)    ? nv.GioiTinh    : req.GioiTinh.Trim();
            nv.NgaySinh    = req.NgaySinh    ?? nv.NgaySinh;
            nv.DiaChi      = string.IsNullOrWhiteSpace(req.DiaChi)      ? nv.DiaChi      : req.DiaChi.Trim();
            nv.SoDienThoai = string.IsNullOrWhiteSpace(req.SoDienThoai) ? nv.SoDienThoai : req.SoDienThoai.Trim();
            nv.Email       = string.IsNullOrWhiteSpace(req.Email)       ? nv.Email       : req.Email.Trim();
            nv.MaBoPhan    = req.MaBoPhan ?? nv.MaBoPhan;
            nv.MaChucVu    = req.MaChucVu ?? nv.MaChucVu;
            nv.TrangThai   = req.TrangThai;
            nv.NgayCapNhat = DateTime.Now;

            await _db.SaveChangesAsync();

            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Cập nhật thành công." });
        }

        // DELETE api/nhanvien/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Xoa(int id)
        {
            var nv = await _db.NhanViens
                .Include(x => x.TaiKhoan)
                .FirstOrDefaultAsync(x => x.MaNhanVien == id);

            if (nv == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy nhân viên." });

            if (nv.TaiKhoan?.TrangThai == 1)
                return BadRequest(new ApiResponse
                {
                    ThanhCong = false,
                    ThongBao  = "Không thể xoá nhân viên khi tài khoản vẫn đang hoạt động. Hãy khoá tài khoản trước."
                });

            if (nv.TaiKhoan != null) _db.TaiKhoans.Remove(nv.TaiKhoan);
            _db.NhanViens.Remove(nv);
            await _db.SaveChangesAsync();

            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Đã xoá nhân viên." });
        }
    }
}
