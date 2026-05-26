using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Windows;
using System.Windows.Controls;
using WpfApp_QLMAYMAC_1.Views.SanPham;

namespace WpfApp_QLMAYMAC_1.Views
{
    public partial class KichThuocView : UserControl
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

        private List<KichThuocItem> _danhSachGoc = new();

        public KichThuocView()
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

                var ds = await _http.GetFromJsonAsync<List<KichThuocItem>>("api/kichthuoc");
                _danhSachGoc = ds ?? new();
                DgKichThuoc.ItemsSource = _danhSachGoc;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Loi tai du lieu: {ex.Message}", "Loi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LocDuLieu()
        {
            var tuKhoa = TxtTimKiem.Text.Trim().ToLower();
            DgKichThuoc.ItemsSource = string.IsNullOrEmpty(tuKhoa)
                ? _danhSachGoc
                : _danhSachGoc.Where(k => k.TenSize.ToLower().Contains(tuKhoa)).ToList();
        }

        private async void BtnThem_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new ThemKichThuocDialog(_http) { Owner = Window.GetWindow(this) };
            if (dialog.ShowDialog() == true)
                await TaiDuLieuAsync();
        }

        private async void BtnSua_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is not KichThuocItem kt) return;
            var dialog = new SuaKichThuocDialog(_http, kt.MaSize, kt.TenSize)
            {
                Owner = Window.GetWindow(this)
            };
            if (dialog.ShowDialog() == true)
                await TaiDuLieuAsync();
        }

        private async void BtnXoa_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is not KichThuocItem kt) return;

            var xacNhan = MessageBox.Show(
                $"Ban co chac muon xoa kich thuoc \"{kt.TenSize}\"?\nThao tac nay khong the hoan tac.",
                "Xac nhan xoa", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (xacNhan != MessageBoxResult.Yes) return;

            try
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", PhienLamViec.Token);

                var resp = await _http.DeleteAsync($"api/kichthuoc/{kt.MaSize}");
                var body = await resp.Content.ReadFromJsonAsync<ApiResponse>();

                MessageBox.Show(body?.ThongBao ?? (resp.IsSuccessStatusCode ? "Xoa thanh cong." : "Loi."),
                    resp.IsSuccessStatusCode ? "Thanh cong" : "Loi",
                    MessageBoxButton.OK,
                    resp.IsSuccessStatusCode ? MessageBoxImage.Information : MessageBoxImage.Error);

                if (resp.IsSuccessStatusCode)
                    await TaiDuLieuAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Loi ket noi: {ex.Message}", "Loi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ── DTOs nội bộ ───────────────────────────────────────────────────
        private class KichThuocItem
        {
            public int    MaSize  { get; set; }
            public string TenSize { get; set; } = "";
        }

        private record ApiResponse(bool ThanhCong, string ThongBao);
    }
}
