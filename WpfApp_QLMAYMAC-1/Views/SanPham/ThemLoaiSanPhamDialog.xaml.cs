using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Windows;

namespace WpfApp_QLMAYMAC_1.Views.SanPham
{
    public partial class ThemLoaiSanPhamDialog : Window
    {
        private readonly HttpClient _http;

        public ThemLoaiSanPhamDialog(HttpClient http)
        {
            InitializeComponent();
            _http = http;
        }

        private async void BtnLuu_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtTenLoai.Text))
            { HienThiLoi("Tên loại không được để trống."); return; }

            PanelLoi.Visibility = Visibility.Collapsed;
            BtnLuu.IsEnabled    = false;
            BtnLuu.Content      = "Đang lưu...";

            try
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", PhienLamViec.Token);

                var req = new
                {
                    TenLoai = TxtTenLoai.Text.Trim(),
                    MoTa    = string.IsNullOrWhiteSpace(TxtMoTa.Text) ? null : TxtMoTa.Text.Trim()
                };

                var json    = JsonSerializer.Serialize(req);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var resp    = await _http.PostAsync("api/loaisanpham", content);
                var body    = await resp.Content.ReadFromJsonAsync<ApiResponse>();

                if (resp.IsSuccessStatusCode && (body?.ThanhCong ?? false))
                {
                    MessageBox.Show(body.ThongBao, "Thành công",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    DialogResult = true;
                }
                else
                {
                    HienThiLoi(body?.ThongBao ?? "Lỗi không xác định.");
                }
            }
            catch (Exception ex)
            {
                HienThiLoi($"Lỗi kết nối: {ex.Message}");
            }
            finally
            {
                BtnLuu.IsEnabled = true;
                BtnLuu.Content   = "Thêm Loại";
            }
        }

        private void BtnHuy_Click(object sender, RoutedEventArgs e) => DialogResult = false;

        private void HienThiLoi(string msg)
        {
            TxtLoi.Text = msg;
            PanelLoi.Visibility = Visibility.Visible;
        }

        private record ApiResponse(bool ThanhCong, string ThongBao);
    }
}
