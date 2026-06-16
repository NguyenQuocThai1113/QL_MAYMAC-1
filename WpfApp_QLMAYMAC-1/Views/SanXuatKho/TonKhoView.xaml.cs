using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace WpfApp_QLMAYMAC_1.Views.SanXuatKho
{
    public partial class TonKhoView : UserControl
    {
        private static readonly HttpClient _http = new HttpClient(
            new HttpClientHandler { ServerCertificateCustomValidationCallback = (_, _, _, _) => true })
        {
            BaseAddress = new System.Uri("https://localhost:7016/"),
            Timeout = System.TimeSpan.FromSeconds(15)
        };

        // L?u toàn b? ?? l?c client-side
        private System.Collections.Generic.List<TonKhoItem> _dsFull = new();

        public TonKhoView()
        {
            InitializeComponent();
            Loaded += async (_, _) => await TaiDuLieuAsync();
        }

        private async System.Threading.Tasks.Task TaiDuLieuAsync(string? tuKhoa = null)
        {
            TxtTrangThai.Text       = "?ang t?i d? li?u...";
            TxtTrangThai.Foreground = System.Windows.Media.Brushes.Gray;
            DgTonKho.ItemsSource    = null;
            try
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", PhienLamViec.Token);
                var ds = await _http.GetFromJsonAsync<System.Collections.Generic.List<TonKhoItem>>("api/kho/tonkho");
                _dsFull = ds ?? new();
                ApDungLoc(tuKhoa);
            }
            catch (HttpRequestException ex)
            {
                TxtTrangThai.Foreground = System.Windows.Media.Brushes.Red;
                TxtTrangThai.Text = $"Không k?t n?i ???c máy ch?: {ex.Message}";
            }
            catch (System.Exception ex)
            {
                TxtTrangThai.Foreground = System.Windows.Media.Brushes.Red;
                TxtTrangThai.Text = $"L?i: {ex.Message}";
            }
        }

        private void ApDungLoc(string? tuKhoa = null)
        {
            var ds = string.IsNullOrWhiteSpace(tuKhoa)
                ? _dsFull
                : _dsFull.Where(k =>
                    k.MaKho.ToString().Contains(tuKhoa, System.StringComparison.OrdinalIgnoreCase) ||
                    k.TenSanPham.Contains(tuKhoa, System.StringComparison.OrdinalIgnoreCase) ||
                    k.TenMau.Contains(tuKhoa, System.StringComparison.OrdinalIgnoreCase) ||
                    k.TenSize.Contains(tuKhoa, System.StringComparison.OrdinalIgnoreCase))
                  .ToList();

            // ? S?p x?p theo MaKho t? nh? ??n l?n
            ds = ds.OrderBy(k => k.MaKho).ToList();

            DgTonKho.ItemsSource    = ds;
            TxtTrangThai.Text       = $"T?ng: {ds.Count} m?c";
            TxtTrangThai.Foreground = System.Windows.Media.Brushes.Black;

            int tong = ds.Sum(k => k.SoLuongTon);
            TxtTongTon.Text = tong.ToString("N0");
        }

        private async void BtnTimKiem_Click(object sender, RoutedEventArgs e)
            => await TaiDuLieuAsync(TxtTimKiem.Text.Trim());

        private async void TxtTimKiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter) await TaiDuLieuAsync(TxtTimKiem.Text.Trim());
        }

        private async void BtnLamMoi_Click(object sender, RoutedEventArgs e)
        {
            TxtTimKiem.Text = "";
            await TaiDuLieuAsync();
        }

        private void BtnXuatExcel_Click(object sender, RoutedEventArgs e)
        {
            // Placeholder - có th? tích h?p ClosedXML sau này
            MessageBox.Show("Ch?c n?ng xu?t Excel s? ???c tích h?p trong phiên b?n ti?p theo.",
                "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // ?? DTO ??????????????????????????????????????????????????????????
        private class TonKhoItem
        {
            public int    MaKho      { get; set; }
            public int    MaSanPham  { get; set; }
            public string TenSanPham { get; set; } = "";
            public string TenMau     { get; set; } = "";
            public string TenSize    { get; set; } = "";
            public int    SoLuongTon { get; set; }
            public int    TongNhap   { get; set; }
            public int    TongXuat   { get; set; }
        }
    }
}
