using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp_QLMAYMAC_1.Data;
using WebApp_QLMAYMAC_1.DTOs;

namespace WebApp_QLMAYMAC_1.Controllers
{
    /// <summary>
    /// Quản lý Nhân viên — Admin (Giám đốc)
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Giám đốc,Admin")]
    public class NhanVienController : ControllerBase
    {
        private readonly AppDbContext _db;
        public NhanVienController(AppDbContext db) => _db = db;

        // GET api/nhanvien?tuKhoa=&maBoPhan=&maChucVu=&trangThaiLamViec=&trangThaiTaiKhoan=
        [HttpGet]
        public async Task<IActionResult> DanhSach(
            [FromQuery] string? tuKhoa,
            [FromQuery] int? maBoPhan,
            [FromQuery] int? maChucVu,
            [FromQuery] byte? trangThaiLamViec,
            [FromQuery] byte? trangThaiTaiKhoan)
        {
            var query = _db.NhanViens
                .Include(nv => nv.MaBoPhanNavigation)
                .Include(nv => nv.MaChucVuNavigation)
                .Include(nv => nv.TaiKhoan)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                var keyword = tuKhoa.Trim();
                query = query.Where(nv => nv.HoTen.Contains(keyword) || nv.MaNhanVien.Contains(keyword));
            }
            if (maBoPhan.HasValue)
                query = query.Where(nv => nv.MaBoPhan == maBoPhan);
            if (maChucVu.HasValue)
                query = query.Where(nv => nv.MaChucVu == maChucVu);
            if (trangThaiLamViec.HasValue)
                query = query.Where(nv => nv.TrangThaiLamViec == trangThaiLamViec);
            if (trangThaiTaiKhoan.HasValue)
                query = query.Where(nv => nv.TaiKhoan != null && nv.TaiKhoan.TrangThaiTaiKhoan == trangThaiTaiKhoan);

            var result = await query.OrderBy(nv => nv.MaNhanVien).Select(nv => new
            {
                nv.MaNhanVien,
                nv.HoTen,
                GioiTinh = nv.GioiTinh == 0 ? "Nam" : "Nữ",
                nv.SoDienThoai,
                nv.Email,
                nv.DiaChi,
                BoPhan = nv.MaBoPhanNavigation != null ? nv.MaBoPhanNavigation.TenBoPhan : "Chưa Phân Công",
                ChucVu = nv.MaChucVuNavigation != null ? nv.MaChucVuNavigation.TenChucVu : "Chưa Phân Công",
                TrangThaiNV = nv.TrangThaiLamViec == 0 ? "Chưa làm việc" :
                              nv.TrangThaiLamViec == 1 ? "Đang làm việc" :
                              nv.TrangThaiLamViec == 2 ? "Nghỉ phép" :
                              nv.TrangThaiLamViec == 3 ? "Đã nghỉ việc" : "Chưa Phân Công",
                TenDangNhap = nv.MaNhanVien,
                VaiTro = nv.MaChucVuNavigation != null ? nv.MaChucVuNavigation.TenChucVu : "",
                TrangThaiTK = nv.TaiKhoan == null ? "Đã khoá"
                              : nv.TaiKhoan.TrangThaiTaiKhoan == 1 ? "Hoạt động" : "Bị khoá"
            }).ToListAsync();

            return Ok(result);
        }

        // GET api/nhanvien/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> ChiTiet(string id)
        {
            var result = await _db.NhanViens
                .Where(nv => nv.MaNhanVien == id)
                .Select(nv => new
                {
                    nv.MaNhanVien,
                    nv.HoTen,
                    nv.NgaySinh,
                    GioiTinh = nv.GioiTinh == 0 ? "Nam" : "Nữ",
                    nv.SoDienThoai,
                    nv.Email,
                    nv.DiaChi,
                    nv.NgayTao,
                    nv.NgayCapNhat,
                    MaBoPhan = nv.MaBoPhan,
                    BoPhan = nv.MaBoPhanNavigation != null ? nv.MaBoPhanNavigation.TenBoPhan : "Chưa Phân Công",
                    MaChucVu = nv.MaChucVu,
                    ChucVu = nv.MaChucVuNavigation != null ? nv.MaChucVuNavigation.TenChucVu : "Chưa Phân Công",
                    TrangThaiNV = nv.TrangThaiLamViec == 0 ? "Chưa làm việc" :
                                  nv.TrangThaiLamViec == 1 ? "Đang làm việc" :
                                  nv.TrangThaiLamViec == 2 ? "Nghỉ phép" :
                                  nv.TrangThaiLamViec == 3 ? "Đã nghỉ việc" : "Chưa Phân Công",
                    TrangThai = nv.TrangThaiLamViec,
                    MậtKhau = nv.TaiKhoan != null ? nv.TaiKhoan.MatKhau : null,
                    TaiKhoan = nv.TaiKhoan == null ? null : (object)new
                    {
                        nv.TaiKhoan.MaNhanVien,
                        TenDangNhap = nv.TaiKhoan.MaNhanVien,
                        TrangThaiTK = nv.TaiKhoan.TrangThaiTaiKhoan == 1 ? "Hoạt động" : "Bị khoá"
                    }
                })
                .FirstOrDefaultAsync();

            return result == null ? NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy nhân viên." }) : Ok(result);
        }

        // POST api/nhanvien  — thêm nhân viên + tài khoản
        [HttpPost]
        public async Task<IActionResult> Them([FromBody] ThemNhanVienRequest req)
        {
            if (req.Email != null && await _db.NhanViens.AnyAsync(nv => nv.Email == req.Email))
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Email đã được đăng ký." });

            using var transaction = await _db.Database.BeginTransactionAsync();
            try
            {
                // Dynamic NV-code auto-increment generation (NV001, NV002...)
                var maxId = await _db.NhanViens
                    .Where(nv => nv.MaNhanVien.StartsWith("NV"))
                    .Select(nv => nv.MaNhanVien)
                    .ToListAsync();
                var nextNumber = maxId
                    .Select(id => int.TryParse(id.Substring(2), out int num) ? num : 0)
                    .DefaultIfEmpty(0)
                    .Max() + 1;
                var maNhanVien = $"NV{nextNumber:D3}";




                // Gán trực tiếp default values là 7 (Bộ phận Chưa phân công) và 4 (Chức vụ Chưa phân công)
                int maBoPhanValue = (req.MaBoPhan == null || req.MaBoPhan == 0) ? 7 : req.MaBoPhan.Value;
                int maChucVuValue = (req.MaChucVu == null || req.MaChucVu == 0) ? 4 : req.MaChucVu.Value;


                var nv = new Models.NhanVien
                {
                    MaNhanVien = maNhanVien,
                    HoTen = req.HoTen,
                    NgaySinh = req.NgaySinh,
                    GioiTinh = req.GioiTinh,
                    SoDienThoai = req.SoDienThoai,
                    Email = req.Email,
                    DiaChi = req.DiaChi,
                    MaBoPhan = maBoPhanValue,
                    MaChucVu = maChucVuValue,
                    TrangThaiLamViec = 0, // "Chưa làm việc" as default
                    NgayTao = DateTime.Now,
                    NgayCapNhat = DateTime.Now
                };
                _db.NhanViens.Add(nv);
                await _db.SaveChangesAsync();

                // Hashes "123456" as default using design specifications hash or BCrypt hashing on custom options
                string hashedPassword = "$2a$12$2rGy5lnIfY8uIetYHf2pGuXufJqdJyZ.vuiHw4fS5q/8a5YjR5ec2";
                if (!string.IsNullOrWhiteSpace(req.MatKhauTamThoi) && req.MatKhauTamThoi != "123456")
                {
                    hashedPassword = BCrypt.Net.BCrypt.HashPassword(req.MatKhauTamThoi);
                }

                var tk = new Models.TaiKhoan
                {
                    MaNhanVien = nv.MaNhanVien,
                    MatKhau = hashedPassword,
                    TrangThaiTaiKhoan = 0 // default 0 [Đã khoá (mặc định)]
                };
                _db.TaiKhoans.Add(tk);
                await _db.SaveChangesAsync();

                await transaction.CommitAsync();
                return Ok(new ApiResponse
                {
                    ThanhCong = true,
                    ThongBao = "Thêm nhân viên và tài khoản thành công.",
                    Data = new { nv.MaNhanVien }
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
        public async Task<IActionResult> DoiTrangThaiTaiKhoan(string id, [FromBody] DoiTrangThaiTaiKhoanRequest req)
        {
            var tk = await _db.TaiKhoans.FirstOrDefaultAsync(x => x.MaNhanVien == id);
            if (tk == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Tài khoản không tồn tại." });

            tk.TrangThaiTaiKhoan = req.TrangThaiMoi;
            await _db.SaveChangesAsync();

            return Ok(new ApiResponse
            {
                ThanhCong = true,
                ThongBao = req.TrangThaiMoi == 0 ? "Đã khoá tài khoản." : "Đã mở khoá tài khoản."
            });
        }

        // POST api/nhanvien/{id}/reset-password - Đặt lại mật khẩu mặc định (123456)
        [HttpPost("{id}/reset-password")]
        public async Task<IActionResult> DatLaiMatKhau(string id)
        {
            var tk = await _db.TaiKhoans.FirstOrDefaultAsync(x => x.MaNhanVien == id);
            if (tk == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Tài khoản không tồn tại." });

            tk.MatKhau = "$2a$12$2rGy5lnIfY8uIetYHf2pGuXufJqdJyZ.vuiHw4fS5q/8a5YjR5ec2"; // Hash of "123456"
            await _db.SaveChangesAsync();

            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Đặt lại mật khẩu thành công. Mật khẩu mặc định là '123456'." });
        }

        // PUT api/nhanvien/{id}/thongtin — cập nhật thông tin nhân viên (Admin)
        [HttpPut("{id}/thongtin")]
        public async Task<IActionResult> CapNhatThongTin(string id, [FromBody] CapNhatThongTinAdminRequest req)
        {
            var nv = await _db.NhanViens.FindAsync(id);
            if (nv == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Nhân viên không tồn tại." });

            if (!string.IsNullOrWhiteSpace(req.Email) && await _db.NhanViens.AnyAsync(x => x.Email == req.Email && x.MaNhanVien != id))
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Email đã được sử dụng." });

            if (!string.IsNullOrWhiteSpace(req.HoTen)) nv.HoTen = req.HoTen.Trim();

            if (req.GioiTinh.HasValue)
            {
                nv.GioiTinh = req.GioiTinh.Value;
            }

            nv.NgaySinh = req.NgaySinh ?? nv.NgaySinh;
            nv.DiaChi = req.DiaChi?.Trim() ?? nv.DiaChi;
            nv.SoDienThoai = req.SoDienThoai?.Trim() ?? nv.SoDienThoai;
            nv.Email = req.Email?.Trim() ?? nv.Email;

            // Nếu cập nhật truyền lên 0 hoặc không truyền, gán fallback về 7 và 4
            if (req.MaBoPhan.HasValue)
                nv.MaBoPhan = req.MaBoPhan.Value == 0 ? 7 : req.MaBoPhan.Value;
            if (req.MaChucVu.HasValue)
                nv.MaChucVu = req.MaChucVu.Value == 0 ? 4 : req.MaChucVu.Value;

            // Map standard work status
            nv.TrangThaiLamViec = req.TrangThai ? (byte)1 : (byte)3; // 1: Đang làm việc, 3: Đã nghỉ việc
            nv.NgayCapNhat = DateTime.Now;

            await _db.SaveChangesAsync();

            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Cập nhật thành công." });
        }

        // DELETE api/nhanvien/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Xoa(string id)
        {
            var nv = await _db.NhanViens
                .Include(x => x.TaiKhoan)
                .Include(x => x.DonDatHangs)
                .Include(x => x.LoSanXuats)
                .Include(x => x.PhieuGiaoHangs)
                .Include(x => x.PhieuNhapKhos)
                .Include(x => x.PhieuXuatKhos)
                .FirstOrDefaultAsync(x => x.MaNhanVien == id);

            if (nv == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy nhân viên." });

            // Ràng buộc 1: Đã khoá tài khoản
            if (nv.TaiKhoan != null && nv.TaiKhoan.TrangThaiTaiKhoan == 1)
                return BadRequest(new ApiResponse
                {
                    ThanhCong = false,
                    ThongBao = "Không thể xoá nhân viên khi tài khoản vẫn đang hoạt động. Hãy khoá tài khoản trước."
                });

            // Ràng buộc 2: Phải là Đã nghỉ việc (3)
            if (nv.TrangThaiLamViec != 3)
                return BadRequest(new ApiResponse
                {
                    ThanhCong = false,
                    ThongBao = "Không thể xoá nhân viên chưa có trạng thái 'Đã nghỉ việc'."
                });

            // Ràng buộc 3: Không có dính ràng buộc khoá ngoại với các thực thể khác
            if (nv.DonDatHangs.Any() || nv.LoSanXuats.Any() || nv.PhieuGiaoHangs.Any() || nv.PhieuNhapKhos.Any() || nv.PhieuXuatKhos.Any())
                return BadRequest(new ApiResponse
                {
                    ThanhCong = false,
                    ThongBao = "Không thể xoá nhân viên vì đang có liên kết dữ liệu trong hệ thống (Đơn hàng, Lô sản xuất, hoặc các chứng từ xuất/nhập/giao)."
                });

            if (nv.TaiKhoan != null) _db.TaiKhoans.Remove(nv.TaiKhoan);
            _db.NhanViens.Remove(nv);
            await _db.SaveChangesAsync();

            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Đã xoá nhân viên." });
        }
    }
}