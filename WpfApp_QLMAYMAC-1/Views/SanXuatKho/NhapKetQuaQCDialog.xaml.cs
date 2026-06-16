using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Windows;

namespace WpfApp_QLMAYMAC_1.Views.SanXuatKho
{
    public partial class NhapKetQuaQCDialog : Window
    {
        private readonly HttpClient _http;
        private readonly int _maChiTiet;
        private readonly int _soLuongSanXuat;
        private bool _isUpdating = false;
        private bool _isInitialized = false;

        public NhapKetQuaQCDialog(HttpClient http, LoItem lo)
        {
            InitializeComponent();
            _http            = http;
            _maChiTiet       = lo.MaChiTiet;
            _soLuongSanXuat  = lo.SoLuongSanXuat;

            LblMaLo.Text    = lo.MaChiTiet.ToString();
            LblSanPham.Text = lo.TenSanPham;
            LblMauSize.Text = $"{lo.TenMau} / {lo.TenSize}";
            LblSoLuong.Text = lo.SoLuongSanXuat.ToString();
            
            _isInitialized = true;
        }

        private async void BtnLuu_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(TxtSoLuongDat.Text.Trim(), out int slDat) || slDat < 0)
            { HienThiLoi("S? l??ng ??t ph?i là s? nguyên không âm."); return; }
            if (!int.TryParse(TxtSoLuongKhongDat.Text.Trim(), out int slKhongDat) || slKhongDat < 0)
            { HienThiLoi("S? l??ng không ??t ph?i là s? nguyên không âm."); return; }
            if (slDat + slKhongDat > _soLuongSanXuat)
            { HienThiLoi($"T?ng SL ??t + SL l?i ({slDat + slKhongDat}) v??t quá SL s?n xu?t ({_soLuongSanXuat})."); return; }
            if (slDat + slKhongDat == 0)
            { HienThiLoi("T?ng s? l??ng ki?m ??nh ph?i l?n h?n 0."); return; }

            PanelLoi.Visibility = Visibility.Collapsed;
            BtnLuu.IsEnabled = false; BtnLuu.Content = "?ang l?u...";
            try
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", PhienLamViec.Token);
                var req = new
                {
                    SoLuongDat      = slDat,
                    SoLuongKhongDat = slKhongDat,
                    NguoiKiemDinhId = PhienLamViec.MaNhanVien,
                    GhiChu          = string.IsNullOrWhiteSpace(TxtGhiChu.Text) ? null : TxtGhiChu.Text.Trim()
                };
                var resp = await _http.PostAsync($"api/sanphamchitiet/{_maChiTiet}/kiemdinh",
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
            finally { BtnLuu.IsEnabled = true; BtnLuu.Content = "L?u K?t Qu? QC"; }
        }

        private void BtnHuy_Click(object sender, RoutedEventArgs e) => DialogResult = false;
        private void HienThiLoi(string msg) { TxtLoi.Text = msg; PanelLoi.Visibility = Visibility.Visible; }
        
        private void TxtSoLuongDat_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            if (!_isInitialized || _isUpdating || TxtSoLuongKhongDat == null) return;
            _isUpdating = true;
            
            try
            {
                if (int.TryParse(TxtSoLuongDat.Text.Trim(), out int slDat) && slDat >= 0 && slDat <= _soLuongSanXuat)
                {
                    int slKhongDat = _soLuongSanXuat - slDat;
                    TxtSoLuongKhongDat.Text = slKhongDat.ToString();
                    if (PanelLoi != null)
                        PanelLoi.Visibility = Visibility.Collapsed;
                }
            }
            finally
            {
                _isUpdating = false;
            }
        }

        private void TxtSoLuongKhongDat_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            if (!_isInitialized || _isUpdating || TxtSoLuongDat == null) return;
            _isUpdating = true;
            
            try
            {
                if (int.TryParse(TxtSoLuongKhongDat.Text.Trim(), out int slKhongDat) && slKhongDat >= 0 && slKhongDat <= _soLuongSanXuat)
                {
                    int slDat = _soLuongSanXuat - slKhongDat;
                    TxtSoLuongDat.Text = slDat.ToString();
                    if (PanelLoi != null)
                        PanelLoi.Visibility = Visibility.Collapsed;
                }
            }
            finally
            {
                _isUpdating = false;
            }
        }

        private record ApiResponse(bool ThanhCong, string ThongBao);

        public record LoItem(int MaChiTiet, string TenSanPham, string TenMau, string TenSize, int SoLuongSanXuat);
    }
}
