using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Windows;

namespace WpfApp_QLMAYMAC_1.Views.SanXuatKho
{
    public partial class TaoLoSanXuatDialog : Window
    {
        private readonly HttpClient _http;
        private List<SanPhamItem> _dsSanPham = new();

        public TaoLoSanXuatDialog(HttpClient http)
        {
            InitializeComponent();
            _http = http;
            DpNgaySanXuat.SelectedDate = DateTime.Today;
            Loaded += async (_, _) => await TaiDanhSachAsync();
        }

        private async Task TaiDanhSachAsync()
        {
            try
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", PhienLamViec.Token);
                var ds = await _http.GetFromJsonAsync<List<SanPhamItem>>("api/sanpham");
                _dsSanPham = ds?.Where(s => s.TrangThai == "?ang kinh doanh").ToList() ?? new();
                CboSanPham.ItemsSource = _dsSanPham;
            }
            catch (Exception ex) { HienThiLoi($"Không t?i ???c danh sách: {ex.Message}"); }
        }

        private async void CboSanPham_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            CboMau.ItemsSource = null;
            CboSize.ItemsSource = null;
            if (CboSanPham.SelectedValue is not int maSP) return;
            try
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", PhienLamViec.Token);
                var sp = await _http.GetFromJsonAsync<JsonElement>($"api/sanpham/{maSP}");
                if (sp.TryGetProperty("danhSachMau", out var mauArr))
                    CboMau.ItemsSource = mauArr.EnumerateArray()
                        .Select(m => new MauItem(m.GetProperty("maMau").GetInt32(), GetStr(m, "tenMau") ?? ""))
                        .ToList();
                if (sp.TryGetProperty("danhSachSize", out var sizeArr))
                    CboSize.ItemsSource = sizeArr.EnumerateArray()
                        .Select(s => new SizeItem(s.GetProperty("maSize").GetInt32(), GetStr(s, "tenSize") ?? ""))
                        .ToList();
            }
            catch { }
        }

        private async void BtnLuu_Click(object sender, RoutedEventArgs e)
        {
            if (CboSanPham.SelectedValue is not int maSP) { HienThiLoi("Vui lòng ch?n s?n ph?m."); return; }
            if (CboMau.SelectedValue is not int maMau)    { HienThiLoi("Vui lòng ch?n màu s?c."); return; }
            if (CboSize.SelectedValue is not int maSize)  { HienThiLoi("Vui lòng ch?n kích th??c."); return; }
            if (DpNgaySanXuat.SelectedDate is null)       { HienThiLoi("Vui lòng ch?n ngày s?n xu?t."); return; }
            if (!int.TryParse(TxtSoLuong.Text.Trim(), out int soLuong) || soLuong <= 0)
            { HienThiLoi("S? l??ng ph?i là s? nguyên d??ng."); return; }

            PanelLoi.Visibility = System.Windows.Visibility.Collapsed;
            BtnLuu.IsEnabled = false; BtnLuu.Content = "?ang l?u...";
            try
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", PhienLamViec.Token);
                var req = new
                {
                    MaSanPham      = maSP,
                    MaMau          = maMau,
                    MaSize         = maSize,
                    NgaySanXuat    = DpNgaySanXuat.SelectedDate!.Value.ToString("yyyy-MM-dd"),
                    SoLuongSanXuat = soLuong,
                    NguoiSanXuatId = PhienLamViec.MaNhanVien,
                    GhiChu         = string.IsNullOrWhiteSpace(TxtGhiChu.Text) ? null : TxtGhiChu.Text.Trim()
                };
                var resp = await _http.PostAsync("api/sanphamchitiet",
                    new StringContent(JsonSerializer.Serialize(req), Encoding.UTF8, "application/json"));
                var body = await resp.Content.ReadFromJsonAsync<ApiResponse>();
                if (resp.IsSuccessStatusCode && (body?.ThanhCong ?? false))
                {
                    MessageBox.Show(body.ThongBao, "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                    DialogResult = true;
                }
                else HienThiLoi(body?.ThongBao ?? "L?i không xác ??nh.");
            }
            catch (Exception ex) { HienThiLoi($"L?i k?t n?i: {ex.Message}"); }
            finally { BtnLuu.IsEnabled = true; BtnLuu.Content = "T?o Lô"; }
        }

        private void BtnHuy_Click(object sender, RoutedEventArgs e) => DialogResult = false;
        private void HienThiLoi(string msg) { TxtLoi.Text = msg; PanelLoi.Visibility = System.Windows.Visibility.Visible; }
        private static string? GetStr(JsonElement e, string key)
            => e.TryGetProperty(key, out var v) ? v.GetString() : null;

        private record SanPhamItem(int MaSanPham, string TenSanPham, string TrangThai);
        private record MauItem(int MaMau, string TenMau);
        private record SizeItem(int MaSize, string TenSize);
        private record ApiResponse(bool ThanhCong, string ThongBao);
    }
}
