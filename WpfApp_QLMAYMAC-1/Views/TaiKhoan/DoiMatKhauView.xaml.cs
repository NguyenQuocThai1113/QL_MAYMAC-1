using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WpfApp_QLMAYMAC_1.Views
{
    public partial class DoiMatKhauView : UserControl
    {
        private static readonly HttpClient _http = new HttpClient(
            new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (_, _, _, _) => true
            })
        {
            BaseAddress = new Uri("https://localhost:7016/"),
            Timeout = TimeSpan.FromSeconds(15)
        };

        public DoiMatKhauView()
        {
            InitializeComponent();
            TxtTenDangNhap.Text = PhienLamViec.TenDangNhap;
        }

        private async void BtnDoiMatKhau_Click(object sender, RoutedEventArgs e)
        {
            string matKhauCu      = TxtMatKhauCu.Password;
            string matKhauMoi     = TxtMatKhauMoi.Password;
            string xacNhanMatKhau = TxtXacNhanMatKhau.Password;

            if (string.IsNullOrWhiteSpace(matKhauCu) ||
                string.IsNullOrWhiteSpace(matKhauMoi) ||
                string.IsNullOrWhiteSpace(xacNhanMatKhau))
            {
                HienThiThongBao("Vui lòng nhập đầy đủ thông tin.", isError: true);
                return;
            }

            if (matKhauMoi.Length < 6)
            {
                HienThiThongBao("Mật khẩu mới phải có ít nhất 6 ký tự.", isError: true);
                return;
            }

            if (matKhauMoi != xacNhanMatKhau)
            {
                HienThiThongBao("Mật khẩu xác nhận không khớp.", isError: true);
                return;
            }

            PanelThongBao.Visibility   = Visibility.Collapsed;
            BtnDoiMatKhau.IsEnabled    = false;
            BtnDoiMatKhau.Content      = "Đang xử lý...";

            try
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", PhienLamViec.Token);

                var req = new
                {
                    MatKhauCu  = matKhauCu,
                    MatKhauMoi = matKhauMoi
                };

                var json    = JsonSerializer.Serialize(req);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var resp    = await _http.PostAsync("api/auth/doimatkhau", content);
                var body    = await resp.Content.ReadFromJsonAsync<ApiResponse>();

                HienThiThongBao(body?.ThongBao ?? (resp.IsSuccessStatusCode ? "Đổi mật khẩu thành công." : "Lỗi."),
                    isError: !resp.IsSuccessStatusCode);

                if (resp.IsSuccessStatusCode)
                {
                    // Xóa các ô mật khẩu sau khi đổi thành công
                    TxtMatKhauCu.Password      = "";
                    TxtMatKhauMoi.Password     = "";
                    TxtXacNhanMatKhau.Password = "";
                }
            }
            catch (Exception ex)
            {
                HienThiThongBao($"Lỗi kết nối: {ex.Message}", isError: true);
            }
            finally
            {
                BtnDoiMatKhau.IsEnabled = true;
                BtnDoiMatKhau.Content   = "🔒  Xác Nhận Đổi Mật Khẩu";
            }
        }

        private void HienThiThongBao(string thongBao, bool isError)
        {
            TxtThongBao.Text         = thongBao;
            PanelThongBao.Background = isError
                ? new SolidColorBrush(Color.FromRgb(0xFE, 0xF2, 0xF2))
                : new SolidColorBrush(Color.FromRgb(0xF0, 0xFD, 0xF4));
            TxtThongBao.Foreground   = isError
                ? new SolidColorBrush(Color.FromRgb(0xDC, 0x26, 0x26))
                : new SolidColorBrush(Color.FromRgb(0x05, 0x96, 0x69));
            PanelThongBao.Visibility = Visibility.Visible;
        }

        private record ApiResponse(bool ThanhCong, string ThongBao);
    }
}
