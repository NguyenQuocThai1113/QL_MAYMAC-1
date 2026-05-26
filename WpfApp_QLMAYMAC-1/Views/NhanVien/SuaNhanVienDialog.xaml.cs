using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Windows;

namespace WpfApp_QLMAYMAC_1.Views.NhanVien
{
    public partial class SuaNhanVienDialog : Window
    {
        private readonly HttpClient _http;
        private readonly int        _maNhanVien;

        public SuaNhanVienDialog(HttpClient http, int maNhanVien, string hoTen,
                                  string? soDienThoai, string? email)
        {
            InitializeComponent();
            _http       = http;
            _maNhanVien = maNhanVien;

            TxtTenNhanVien.Text  = hoTen;
            TxtSoDienThoai.Text  = soDienThoai ?? "";
            TxtEmail.Text        = email        ?? "";
        }

        private async void BtnLuu_Click(object sender, RoutedEventArgs e)
        {
            PanelLoi.Visibility = Visibility.Collapsed;
            BtnLuu.IsEnabled    = false;
            BtnLuu.Content      = "?ang l?u...";

            try
            {
                var req = new
                {
                    SoDienThoai = string.IsNullOrWhiteSpace(TxtSoDienThoai.Text) ? null : TxtSoDienThoai.Text.Trim(),
                    Email       = string.IsNullOrWhiteSpace(TxtEmail.Text) ? null : TxtEmail.Text.Trim()
                };

                var json    = JsonSerializer.Serialize(req);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", PhienLamViec.Token);

                var resp = await _http.PutAsync($"api/nhanvien/{_maNhanVien}/thongtin", content);
                var body = await resp.Content.ReadFromJsonAsync<ApiResponse>();

                if (resp.IsSuccessStatusCode && (body?.ThanhCong ?? false))
                {
                    MessageBox.Show(body.ThongBao, "Thành công",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    DialogResult = true;
                }
                else
                {
                    TxtLoi.Text = body?.ThongBao ?? "L?i không xác ??nh.";
                    PanelLoi.Visibility = Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                TxtLoi.Text = $"L?i k?t n?i: {ex.Message}";
                PanelLoi.Visibility = Visibility.Visible;
            }
            finally
            {
                BtnLuu.IsEnabled = true;
                BtnLuu.Content   = "L?u Thay ??i";
            }
        }

        private void BtnHuy_Click(object sender, RoutedEventArgs e) => DialogResult = false;

        private record ApiResponse(bool ThanhCong, string ThongBao);
    }
}
