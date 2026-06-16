using System.Globalization;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using WpfApp_QLMAYMAC_1.Views.SanPham;

namespace WpfApp_QLMAYMAC_1.Views
{
    public partial class MauSacView : UserControl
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

        private List<MauSacItem> _danhSachGoc = new();

        public MauSacView()
        {
            InitializeComponent();
            Loaded += async (_, _) => await TaiDuLieuAsync();
            TxtTimKiem.TextChanged += (_, _) => LocDuLieu();
        }

        private async Task TaiDuLieuAsync()
        {
            try
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", PhienLamViec.Token);

                var ds = await _http.GetFromJsonAsync<List<MauSacItem>>("api/mausac");
                _danhSachGoc       = ds ?? new();
                DgMauSac.ItemsSource = _danhSachGoc;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải dữ liệu: {ex.Message}", "Lỗi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LocDuLieu()
        {
            var tuKhoa = TxtTimKiem.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(tuKhoa))
                DgMauSac.ItemsSource = _danhSachGoc;
            else
                DgMauSac.ItemsSource = _danhSachGoc
                    .Where(m => m.TenMau.ToLower().Contains(tuKhoa))
                    .ToList();
        }

        private async void BtnThem_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new ThemMauSacDialog(_http) { Owner = Window.GetWindow(this) };
            if (dialog.ShowDialog() == true)
                await TaiDuLieuAsync();
        }

        private async void BtnSua_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is not MauSacItem mau) return;

            var dialog = new SuaMauSacDialog(_http, mau.MaMau, mau.TenMau, mau.MaHex)
            {
                Owner = Window.GetWindow(this)
            };
            if (dialog.ShowDialog() == true)
                await TaiDuLieuAsync();
        }

        // ── Ngừng/Tiếp tục kinh doanh (soft delete) ───────────────────────
        private async void BtnNgungKD_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is not MauSacItem mau) return;

            string hanhDong = mau.TrangThai ? "ngừng kinh doanh" : "khôi phục kinh doanh";
            var ketQua = MessageBox.Show(
                $"Bạn có chắc muốn {hanhDong} màu \"{mau.TenMau}\"?",
                "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (ketQua != MessageBoxResult.Yes) return;

            try
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", PhienLamViec.Token);

                // Dùng PUT để cập nhật trạng thái
                bool trangThaiMoi = !mau.TrangThai;
                var req = new
                {
                    TenMau    = mau.TenMau,
                    MaHex     = mau.MaHex,
                    TrangThai = trangThaiMoi
                };

                var json    = JsonSerializer.Serialize(req);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var resp    = await _http.PutAsync($"api/mausac/{mau.MaMau}", content);
                var body    = await resp.Content.ReadFromJsonAsync<ApiResponse>();

                MessageBox.Show(body?.ThongBao ?? (resp.IsSuccessStatusCode ? "Thành công." : "Lỗi."),
                    resp.IsSuccessStatusCode ? "Thành công" : "Lỗi",
                    MessageBoxButton.OK,
                    resp.IsSuccessStatusCode ? MessageBoxImage.Information : MessageBoxImage.Error);

                if (resp.IsSuccessStatusCode)
                    await TaiDuLieuAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi kết nối: {ex.Message}", "Lỗi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private class MauSacItem
        {
            public int     MaMau    { get; set; }
            public string  TenMau   { get; set; } = "";
            public string? MaHex    { get; set; }
            public bool    TrangThai { get; set; }

            public Color MaHexColor
            {
                get
                {
                    try
                    {
                        if (string.IsNullOrWhiteSpace(MaHex)) return Colors.Gray;
                        var hex = MaHex.StartsWith("#") ? MaHex : $"#{MaHex}";
                        return (Color)ColorConverter.ConvertFromString(hex);
                    }
                    catch { return Colors.Gray; }
                }
            }
        }

        private record ApiResponse(bool ThanhCong, string ThongBao);
    }

    // ── Converters cho hiển thị trạng thái (share với các view khác) ──
    public class MauSacBoolToTrangThaiTextConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool trangThai)
                return trangThai ? "Đang kinh doanh" : "Ngừng kinh doanh";
            return "Không xác định";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class MauSacBoolToTrangThaiBgConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool trangThai)
                return trangThai 
                    ? new SolidColorBrush((Color)ColorConverter.ConvertFromString("#ECFDF5"))
                    : new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FEF2F2"));
            return new SolidColorBrush(Colors.Gray);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class MauSacBoolToTrangThaiFgConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool trangThai)
                return trangThai 
                    ? new SolidColorBrush((Color)ColorConverter.ConvertFromString("#059669"))
                    : new SolidColorBrush((Color)ColorConverter.ConvertFromString("#DC2626"));
            return new SolidColorBrush(Colors.Gray);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
