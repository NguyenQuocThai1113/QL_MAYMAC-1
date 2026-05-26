using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Windows;
using System.Windows.Controls;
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

                var ds = await _http.GetFromJsonAsync<List<MauSacDto>>("api/mausac");
                _danhSachGoc = (ds ?? new()).Select(m => new MauSacItem(m)).ToList();
                DgMauSac.ItemsSource = _danhSachGoc;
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
            DgMauSac.ItemsSource = string.IsNullOrEmpty(tuKhoa)
                ? _danhSachGoc
                : _danhSachGoc.Where(m => m.TenMau.ToLower().Contains(tuKhoa) ||
                                          (m.MaHex?.ToLower().Contains(tuKhoa) ?? false)).ToList();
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

        private async void BtnXoa_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is not MauSacItem mau) return;

            var xacNhan = MessageBox.Show(
                $"Ban co chac muon xoa mau \"{mau.TenMau}\"?\nThao tac nay khong the hoan tac.",
                "Xac nhan xoa", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (xacNhan != MessageBoxResult.Yes) return;

            try
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", PhienLamViec.Token);

                var resp = await _http.DeleteAsync($"api/mausac/{mau.MaMau}");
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

        // ── DTOs & ViewModel ──────────────────────────────────────────────
        private class MauSacDto
        {
            public int     MaMau  { get; set; }
            public string  TenMau { get; set; } = "";
            public string? MaHex  { get; set; }
        }

        private class MauSacItem
        {
            public int     MaMau       { get; set; }
            public string  TenMau      { get; set; } = "";
            public string? MaHex       { get; set; }
            public Color   MaHexColor  { get; set; }

            public MauSacItem(MauSacDto dto)
            {
                MaMau  = dto.MaMau;
                TenMau = dto.TenMau;
                MaHex  = dto.MaHex;
                try
                {
                    MaHexColor = !string.IsNullOrWhiteSpace(dto.MaHex)
                        ? (Color)ColorConverter.ConvertFromString(dto.MaHex)
                        : Colors.White;
                }
                catch { MaHexColor = Colors.White; }
            }
        }

        private record ApiResponse(bool ThanhCong, string ThongBao);
    }
}
