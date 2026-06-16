using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using System.Windows.Input;

namespace WpfApp_QLMAYMAC_1.Views
{
    public partial class LoginWindow : Window
    {
        // B? qua SSL certificate trong môi tr??ng dev
        private static readonly HttpClient _http = new HttpClient(
            new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (_, _, _, _) => true
            })
        {
            BaseAddress = new Uri("https://localhost:7016/"),
            Timeout = TimeSpan.FromSeconds(15)
        };

        public LoginWindow()
        {
            InitializeComponent();
            TxtTenDangNhap.Focus();
        }

        private void Input_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                BtnDangNhap_Click(sender, e);
        }

        private async void BtnDangNhap_Click(object sender, RoutedEventArgs e)
        {
            string tenDangNhap = TxtTenDangNhap.Text.Trim();
            string matKhau     = TxtMatKhau.Password;

            if (string.IsNullOrWhiteSpace(tenDangNhap) || string.IsNullOrWhiteSpace(matKhau))
            {
                HienThiLoi("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.");
                return;
            }

            DangXuLy(true);

            try
            {
                var response = await _http.PostAsJsonAsync("api/auth/dangnhap", new
                {
                    TenDangNhap = tenDangNhap,
                    MatKhau     = matKhau
                });

                var result = await response.Content.ReadFromJsonAsync<DangNhapResponse>();

                if (result == null)
                {
                    HienThiLoi("Không nhận được phản hồi từ máy chủ.");
                    return;
                }

                if (result.ThanhCong)
                {
                    PhienLamViec.Token       = result.Token ?? "";
                    PhienLamViec.TenDangNhap = result.TenDangNhap ?? "";
                    PhienLamViec.HoTen       = result.HoTen ?? "";
                    PhienLamViec.VaiTro      = result.VaiTro ?? "";
                    PhienLamViec.BoPhan      = result.BoPhan ?? "";
                    PhienLamViec.MaNhanVien  = result.MaNhanVien;

                    MessageBox.Show(
                        $"Đăng nhập thành công!\n\nXin chào: {result.HoTen}\nVai trò: {result.VaiTro}",
                        "Thành Công",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    var mainWindow = new MainWindow();
                    mainWindow.Show();
                    this.Close();
                }
                else
                {
                    HienThiLoi(result.ThongBao ?? "Tên đăng nhập hoặc mật khẩu không đúng.");
                }
            }
            catch (TaskCanceledException)
            {
                HienThiLoi("Hết thời gian chủ. Máy chủ không phản hồi (15s).");
            }
            catch (HttpRequestException ex)
            {
                HienThiLoi($"Không thể kết nối máy chủ.\nHãy chắc chắn API đang chạy tại https://localhost:7016\n\nChi tiết: {ex.Message}");
            }
            catch (Exception ex)
            {
                HienThiLoi($"Lỗi không xác định: {ex.Message}");
            }
            finally
            {
                DangXuLy(false);
            }
        }

        private void HienThiLoi(string thongBao)
        {
            TxtThongBaoLoi.Text = thongBao;
            PanelLoi.Visibility = Visibility.Visible;
        }

        private void DangXuLy(bool dang)
        {
            BtnDangNhap.IsEnabled  = !dang;
            TxtDangXuLy.Visibility = dang ? Visibility.Visible : Visibility.Collapsed;
            if (dang)
                PanelLoi.Visibility = Visibility.Collapsed; // Chỉ ẩn lỗi khi BẮT ĐẦU xử lý
        }

        private class DangNhapResponse
        {
            public bool    ThanhCong    { get; set; }
            public string? ThongBao     { get; set; }
            public string? Token        { get; set; }
            public string? TenDangNhap  { get; set; }
            public string? HoTen        { get; set; }
            public string? VaiTro       { get; set; }
            public string? BoPhan       { get; set; }
            public int     MaNhanVien   { get; set; }
        }
    }
}
