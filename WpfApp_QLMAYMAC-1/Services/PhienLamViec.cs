using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp_QLMAYMAC_1.Services
{
    namespace WpfApp_QLMAYMAC_1.Services
    {
        public static class PhienLamViec
        {
            public static string Token { get; set; } = "";
            public static string TenDangNhap { get; set; } = "";
            public static string HoTen { get; set; } = "";
            public static string VaiTro { get; set; } = "";
            public static string BoPhan { get; set; } = "";
            public static string MaNhanVien { get; set; } = "";

            // Hàm làm sạch dữ liệu khi Đăng xuất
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
}
