namespace WpfApp_QLMAYMAC_1
{
    /// <summary>
    /// Lưu thông tin phiên làm việc sau khi đăng nhập thành công.
    /// </summary>
    public static class PhienLamViec
    {
        public static string Token       { get; set; } = "";
        public static string TenDangNhap { get; set; } = "";
        public static string HoTen       { get; set; } = "";
        public static string VaiTro      { get; set; } = "";
        public static string BoPhan      { get; set; } = "";
        public static int    MaNhanVien  { get; set; }
    }
}
