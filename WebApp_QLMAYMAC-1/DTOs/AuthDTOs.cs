namespace WebApp_QLMAYMAC_1.DTOs
{
    // ---- Auth ----
    public class DangNhapRequest
    {
        public string TenDangNhap { get; set; } = string.Empty;
        public string MatKhau { get; set; } = string.Empty;
    }

    public class DangNhapResponse
    {
        public bool ThanhCong { get; set; }
        public string ThongBao { get; set; } = string.Empty;
        public string? Token { get; set; }
        public string? TenDangNhap { get; set; }
        public string? HoTen { get; set; }
        public string? VaiTro { get; set; }
        public string? BoPhan { get; set; }
    }

    public class DoiMatKhauRequest
    {
        public string MatKhauCu { get; set; } = string.Empty;
        public string MatKhauMoi { get; set; } = string.Empty;
    }

    // ---- NhanVien ----
    public class ThemNhanVienRequest
    {
        public string HoTen { get; set; } = string.Empty;
        public DateOnly? NgaySinh { get; set; }
        public string? GioiTinh { get; set; }
        public string? SoDienThoai { get; set; }
        public string? Email { get; set; }
        public string? DiaChi { get; set; }
        public int? MaBoPhan { get; set; }
        public int? MaChucVu { get; set; }
        public string TenDangNhap { get; set; } = string.Empty;
        public string MatKhauTamThoi { get; set; } = string.Empty;
        public int MaVaiTro { get; set; }
    }

    public class CapNhatThongTinRequest
    {
        public string? SoDienThoai { get; set; }
        public string? Email { get; set; }
    }

    public class DoiTrangThaiTaiKhoanRequest
    {
        public byte TrangThaiMoi { get; set; }  // 0: Khoá, 1: M? khoá
    }

    public class ApiResponse
    {
        public bool ThanhCong { get; set; }
        public string ThongBao { get; set; } = string.Empty;
        public object? Data { get; set; }
    }
}
