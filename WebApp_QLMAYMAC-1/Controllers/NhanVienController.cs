using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp_QLMAYMAC_1.Data;
using WebApp_QLMAYMAC_1.DTOs;

namespace WebApp_QLMAYMAC_1.Controllers
{
    /// <summary>
    /// Quản lý Nhân viên — Admin (Admin - Admin)
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin - Admin")]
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
                var keyword = tuKhoa.Trim().ToLower();

                // 1. Phân tích trước từ khóa cho các Trạng Thái (viết bằng C# trước để Entity Framework dễ chuyển thành SQL)
                bool isChuaLam = "chưa làm việc".Contains(keyword);
                bool isDangLam = "đang làm việc".Contains(keyword);
                bool isNghiPhep = "nghỉ phép".Contains(keyword);
                bool isDaNghi = "đã nghỉ việc".Contains(keyword);

                bool isHoatDong = "hoạt động".Contains(keyword);
                bool isBiKhoa = "bị khoá".Contains(keyword) || "đã khoá".Contains(keyword);

                // 2. Mở rộng điều kiện Where cho tất cả 6 cột trên DataGrid
                query = query.Where(nv =>
                    // Tìm theo Mã và Họ tên
                    nv.MaNv.ToLower().Contains(keyword) ||
                    nv.HoTen.ToLower().Contains(keyword) ||

                    // Tìm theo Tên Bộ Phận & Chức vụ (thông qua Navigation)
                    (nv.MaBoPhanNavigation != null && nv.MaBoPhanNavigation.TenBoPhan.ToLower().Contains(keyword)) ||
                    (nv.MaChucVuNavigation != null && nv.MaChucVuNavigation.TenChucVu.ToLower().Contains(keyword)) ||

                    // Tìm theo Trạng thái làm việc (Làm việc)
                    (isChuaLam && nv.TrangThaiLamViec == 0) ||
                    (isDangLam && nv.TrangThaiLamViec == 1) ||
                    (isNghiPhep && nv.TrangThaiLamViec == 2) ||
                    (isDaNghi && nv.TrangThaiLamViec == 3) ||

                    // Tìm theo Trạng thái tài khoản (Tài Khoản)
                    (isHoatDong && nv.TaiKhoan != null && nv.TaiKhoan.TrangThaiTk == 1) ||
                    (isBiKhoa && (nv.TaiKhoan == null || nv.TaiKhoan.TrangThaiTk == 0))
                );
            }
            if (maBoPhan.HasValue)
                query = query.Where(nv => nv.MaBoPhan == maBoPhan);
            if (maChucVu.HasValue)
                query = query.Where(nv => nv.MaChucVu == maChucVu);
            if (trangThaiLamViec.HasValue)
                query = query.Where(nv => nv.TrangThaiLamViec == trangThaiLamViec);
            if (trangThaiTaiKhoan.HasValue)
                query = query.Where(nv => nv.TaiKhoan != null && nv.TaiKhoan.TrangThaiTk == trangThaiTaiKhoan);

            var result = await query.OrderBy(nv => nv.MaNv).Select(nv => new
            {
                nv.MaNv,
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
                TenDangNhap = nv.MaNv,
                TrangThaiTK = nv.TaiKhoan == null ? "Đã khoá"
                              : nv.TaiKhoan.TrangThaiTk == 1 ? "Hoạt động" : "Bị khoá"
            }).ToListAsync();

            return Ok(result);
        }

        // GET api/nhanvien/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> ChiTiet(string id)
        {
            var result = await _db.NhanViens
                .Where(nv => nv.MaNv == id)
                .Select(nv => new
                {
                    nv.MaNv,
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
                        nv.TaiKhoan.MaNv,
                        TenDangNhap = nv.TaiKhoan.MaNv,
                        TrangThaiTK = nv.TaiKhoan.TrangThaiTk == 1 ? "Hoạt động" : "Bị khoá"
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
                // Tự động sinh mã nhân viên kế tiếp (NV001, NV002...)
                var maxId = await _db.NhanViens
                    .Where(nv => nv.MaNv.StartsWith("NV"))
                    .Select(nv => nv.MaNv)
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
                    MaNv = maNhanVien,
                    HoTen = req.HoTen,
                    NgaySinh = req.NgaySinh,
                    GioiTinh = req.GioiTinh,
                    SoDienThoai = req.SoDienThoai,
                    Email = req.Email,
                    DiaChi = req.DiaChi,
                    MaBoPhan = maBoPhanValue,
                    MaChucVu = maChucVuValue,
                    TrangThaiLamViec = 0, // "Chưa làm việc" làm mặc định
                    NgayTao = DateTime.Now,
                    NgayCapNhat = DateTime.Now
                };
                _db.NhanViens.Add(nv);
                await _db.SaveChangesAsync();

                // Hashes "123456" làm mặc định bằng Bcrypt
                string hashedPassword = "$2a$12$2rGy5lnIfY8uIetYHf2pGuXufJqdJyZ.vuiHw4fS5q/8a5YjR5ec2";
                if (!string.IsNullOrWhiteSpace(req.MatKhauTamThoi) && req.MatKhauTamThoi != "123456")
                {
                    hashedPassword = BCrypt.Net.BCrypt.HashPassword(req.MatKhauTamThoi);
                }

                var tk = new Models.TaiKhoan
                {
                    MaNv = nv.MaNv,
                    MatKhau = hashedPassword,
                    TrangThaiTk = 0 // default 0 [Đã khoá (mặc định)]
                };
                _db.TaiKhoans.Add(tk);
                await _db.SaveChangesAsync();

                await transaction.CommitAsync();
                return Ok(new ApiResponse
                {
                    ThanhCong = true,
                    ThongBao = "Thêm nhân viên và tài khoản thành công.",
                    Data = new { nv.MaNv }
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
            var tk = await _db.TaiKhoans.FirstOrDefaultAsync(x => x.MaNv == id);
            if (tk == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Tài khoản không tồn tại." });

            tk.TrangThaiTk = req.TrangThaiMoi;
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
            var tk = await _db.TaiKhoans.FirstOrDefaultAsync(x => x.MaNv == id);
            if (tk == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Tài khoản không tồn tại." });

            tk.MatKhau = "$2a$12$2rGy5lnIfY8uIetYHf2pGuXufJqdJyZ.vuiHw4fS5q/8a5YjR5ec2"; // Hash BCrypt của "123456"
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

            if (!string.IsNullOrWhiteSpace(req.Email) && await _db.NhanViens.AnyAsync(x => x.Email == req.Email && x.MaNv != id))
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

            // Bộ phận và chức vụ fallback về 7 và 4
            if (req.MaBoPhan.HasValue)
                nv.MaBoPhan = req.MaBoPhan.Value == 0 ? 7 : req.MaBoPhan.Value;
            if (req.MaChucVu.HasValue)
                nv.MaChucVu = req.MaChucVu.Value == 0 ? 4 : req.MaChucVu.Value;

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
                .Include(x => x.PhieuNhapKhos)
                .Include(x => x.PhieuXuatKhos)
                // SỬA LẠI THÀNH 2 DÒNG NÀY:
                .Include(x => x.PhieuGiaoHangNguoiLapPhieuNavigations)
                .Include(x => x.PhieuGiaoHangMaNhanVienGiaoHangNavigations)
                .FirstOrDefaultAsync(x => x.MaNv == id);

            if (nv == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy nhân viên." });

            // Ràng buộc 1: Đã khoá tài khoản
            if (nv.TaiKhoan != null && nv.TaiKhoan.TrangThaiTk == 1)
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

            // Ràng buộc 3: Không có dính ràng buộc khoá ngoại (CẬP NHẬT LẠI LOGIC KIỂM TRA PHIẾU GIAO)
            if (nv.DonDatHangs.Any() ||
                nv.LoSanXuats.Any() ||
                nv.PhieuNhapKhos.Any() ||
                nv.PhieuXuatKhos.Any() ||
                nv.PhieuGiaoHangNguoiLapPhieuNavigations.Any() ||
                nv.PhieuGiaoHangMaNhanVienGiaoHangNavigations.Any())
            {
                return BadRequest(new ApiResponse
                {
                    ThanhCong = false,
                    ThongBao = "Không thể xoá nhân viên vì đang có liên kết dữ liệu trong hệ thống (Đơn hàng, Lô sản xuất, hoặc các chứng từ xuất/nhập/giao)."
                });
            }

            if (nv.TaiKhoan != null) _db.TaiKhoans.Remove(nv.TaiKhoan);
            _db.NhanViens.Remove(nv);
            await _db.SaveChangesAsync();

            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Đã xoá nhân viên." });
        }

    }
}