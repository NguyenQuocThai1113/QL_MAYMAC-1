using System;

namespace WpfApp_QLMAYMAC_1.Services
{
    public static class PhienLamViec
    {
        public static string? Token { get; set; } = "";
        public static string? TenDangNhap { get; set; } = ""; // Mã NV (char(5))
        public static string? HoTen { get; set; } = "";
        public static string? VaiTro { get; set; } = "";      // Ghép: "Ban Giám đốc - Giám đốc"
        public static string? BoPhan { get; set; } = "";
        public static string? MaNhanVien { get; set; } = "";

        // Hàm xóa dữ liệu khi người dùng Đăng xuất
        public static void XoaPhien()
        {
            Token = "";
            TenDangNhap = "";
            HoTen = "";
            VaiTro = "";
            BoPhan = "";
            MaNhanVien = "";
        }
    }
}