using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Windows;

namespace WpfApp_QLMAYMAC_1.Views.SanPham
{
    public partial class SuaKichThuocDialog : Window
    {
        private readonly HttpClient _http;
        private readonly int _maSize;

        public SuaKichThuocDialog(HttpClient http, int maSize, string tenSize)
        {
            InitializeComponent();
            _http   = http;
            _maSize = maSize;
            TxtTenSize.Text = tenSize;
            
            // Mặc định trạng thái là true (đang kinh doanh)
            ChkTrangThai.IsChecked = true;
        }

        private async void BtnLuu_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtTenSize.Text))
            { HienThiLoi("Tên kích thước không được để trống."); return; }

            PanelLoi.Visibility = Visibility.Collapsed;
            BtnLuu.IsEnabled    = false;
            BtnLuu.Content      = "Đang lưu...";

            try
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", PhienLamViec.Token);

                var req = new 
                { 
                    TenSize   = TxtTenSize.Text.Trim(),
                    TrangThai = ChkTrangThai.IsChecked ?? true
                };
                var json    = JsonSerializer.Serialize(req);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var resp    = await _http.PutAsync($"api/kichthuoc/{_maSize}", content);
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
