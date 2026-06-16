using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Windows;

namespace WpfApp_QLMAYMAC_1.Views.SanXuatKho
{
    public partial class SuaLoSanXuatDialog : Window
    {
        private readonly HttpClient _http;
        private readonly int _maChiTiet;

        public SuaLoSanXuatDialog(HttpClient http, LoItem lo)
        {
            InitializeComponent();
            _http = http;
            _maChiTiet = lo.MaChiTiet;

            TxtMaLo.Text   = lo.MaChiTiet.ToString();
            TxtTenSP.Text  = lo.TenSanPham;
            TxtMau.Text    = lo.TenMau;
            TxtSize.Text   = lo.TenSize;
            TxtSoLuong.Text = lo.SoLuongSanXuat.ToString();
            TxtGhiChu.Text  = lo.GhiChu ?? "";
            if (lo.NgaySanXuat != default)
                DpNgaySanXuat.SelectedDate = lo.NgaySanXuat.ToDateTime(TimeOnly.MinValue);
        }

        private async void BtnLuu_Click(object sender, RoutedEventArgs e)
        {
            if (DpNgaySanXuat.SelectedDate is null)        { HienThiLoi("Vui lòng ch?n ngày s?n xu?t."); return; }
            if (!int.TryParse(TxtSoLuong.Text.Trim(), out int soLuong) || soLuong <= 0)
            { HienThiLoi("S? l??ng ph?i là s? nguyên d??ng."); return; }

            PanelLoi.Visibility = Visibility.Collapsed;
            BtnLuu.IsEnabled = false; BtnLuu.Content = "?ang l?u...";
            try
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", PhienLamViec.Token);
                var req = new
                {
                    NgaySanXuat    = DpNgaySanXuat.SelectedDate!.Value.ToString("yyyy-MM-dd"),
                    SoLuongSanXuat = soLuong,
                    GhiChu         = string.IsNullOrWhiteSpace(TxtGhiChu.Text) ? null : TxtGhiChu.Text.Trim()
                };
                var resp = await _http.PutAsync($"api/sanphamchitiet/{_maChiTiet}",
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
            finally { BtnLuu.IsEnabled = true; BtnLuu.Content = "L?u Thay ??i"; }
        }

        private void BtnHuy_Click(object sender, RoutedEventArgs e) => DialogResult = false;
        private void HienThiLoi(string msg) { TxtLoi.Text = msg; PanelLoi.Visibility = Visibility.Visible; }
        private record ApiResponse(bool ThanhCong, string ThongBao);

        // DTO dùng chung — ph?i kh?p v?i LoItem trong LoSanXuatView
        public record LoItem(
            int MaChiTiet, string TenSanPham, string TenMau, string TenSize,
            int SoLuongSanXuat, DateOnly NgaySanXuat, string? GhiChu);
    }
}
