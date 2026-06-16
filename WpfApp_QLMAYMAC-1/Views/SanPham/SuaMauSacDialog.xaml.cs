using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Media;

namespace WpfApp_QLMAYMAC_1.Views.SanPham
{
    public partial class SuaMauSacDialog : Window
    {
        private readonly HttpClient _http;
        private readonly int _maMau;

        public SuaMauSacDialog(HttpClient http, int maMau, string tenMau, string? maHex)
        {
            InitializeComponent();
            _http  = http;
            _maMau = maMau;

            TxtTenMau.Text = tenMau;
            TxtMaHex.Text  = maHex ?? "";
            CapNhatXemMau(maHex ?? "");
            
            // Mặc định trạng thái là true (đang kinh doanh)
            ChkTrangThai.IsChecked = true;
        }

        private void TxtMaHex_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
            => CapNhatXemMau(TxtMaHex.Text.Trim());

        private void CapNhatXemMau(string hex)
        {
            try
            {
                if (Regex.IsMatch(hex, @"^#([0-9A-Fa-f]{6})$"))
                    BdrXemMau.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
                else
                    BdrXemMau.Background = Brushes.White;
            }
            catch { BdrXemMau.Background = Brushes.White; }
        }

        private async void BtnLuu_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtTenMau.Text))
            { HienThiLoi("Tên màu không được để trống."); return; }

            PanelLoi.Visibility = Visibility.Collapsed;
            BtnLuu.IsEnabled    = false;
            BtnLuu.Content      = "Đang lưu...";

            try
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", PhienLamViec.Token);

                var req = new
                {
                    TenMau    = TxtTenMau.Text.Trim(),
                    MaHex     = string.IsNullOrWhiteSpace(TxtMaHex.Text) ? null : TxtMaHex.Text.Trim().ToUpper(),
                    TrangThai = ChkTrangThai.IsChecked ?? true
                };

                var json    = JsonSerializer.Serialize(req);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var resp    = await _http.PutAsync($"api/mausac/{_maMau}", content);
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
                BtnLuu.Content   = "Lưu thay đổi";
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
