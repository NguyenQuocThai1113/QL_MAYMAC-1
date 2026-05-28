using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WpfApp_QLMAYMAC_1.Views
{
    public partial class ThongTinCaNhanView : UserControl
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

        public ThongTinCaNhanView()
        {
            InitializeComponent();
            Loaded += async (_, _) => await TaiThongTinAsync();
        }

        private async Task TaiThongTinAsync()
        {
            try
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", PhienLamViec.Token);

                var info = await _http.GetFromJsonAsync<ThongTinCaNhanDto>("api/auth/me");
                if (info == null) return;

                // Hiển thị thông tin cố định
                TxtHoTen.Text    = info.HoTen ?? "";
                TxtVaiTro.Text   = $"🎖 {info.VaiTro}";
                TxtBoPhan.Text   = info.BoPhan  ?? "—";
                TxtChucVu.Text   = info.ChucVu  ?? "—";
                TxtGioiTinh.Text = info.GioiTinh ?? "—";
                TxtNgaySinh.Text = info.NgaySinh.HasValue
                    ? info.NgaySinh.Value.ToString("dd/MM/yyyy")
                    : "—";
                TxtDiaChi.Text   = info.DiaChi  ?? "—";
                TxtTrangThai.Text = info.TrangThai ?? "";

                // Điền sẵn vào form cập nhật
                TxtSoDienThoai.Text = info.SoDienThoai ?? "";
                TxtEmail.Text       = info.Email        ?? "";
                TxtDiaChi_Edit.Text = info.DiaChi       ?? "";

                if (!string.IsNullOrWhiteSpace(info.GioiTinh))
                {
                    foreach (ComboBoxItem item in CboGioiTinh.Items)
                        if (item.Content?.ToString() == info.GioiTinh)
                        { CboGioiTinh.SelectedItem = item; break; }
                }

                if (info.NgaySinh.HasValue)
                    DpkNgaySinh.SelectedDate = info.NgaySinh.Value.ToDateTime(TimeOnly.MinValue);
            }
            catch (Exception ex)
            {
                HienThiThongBao($"Lỗi tải thông tin: {ex.Message}", isError: true);
            }
        }

        private async void BtnLuuThongTin_Click(object sender, RoutedEventArgs e)
        {
            PanelThongBao.Visibility   = Visibility.Collapsed;
            BtnLuuThongTin.IsEnabled   = false;
            BtnLuuThongTin.Content     = "Đang lưu...";

            try
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", PhienLamViec.Token);

                var gioiTinh = (CboGioiTinh.SelectedItem as ComboBoxItem)?.Content?.ToString();
                var ngaySinh = DpkNgaySinh.SelectedDate.HasValue
                    ? (object?)DpkNgaySinh.SelectedDate.Value.ToString("yyyy-MM-dd")
                    : null;

                var req = new
                {
                    GioiTinh    = string.IsNullOrWhiteSpace(gioiTinh)              ? null : gioiTinh,
                    NgaySinh    = ngaySinh,
                    DiaChi      = string.IsNullOrWhiteSpace(TxtDiaChi_Edit.Text)   ? null : TxtDiaChi_Edit.Text.Trim(),
                    SoDienThoai = string.IsNullOrWhiteSpace(TxtSoDienThoai.Text)   ? null : TxtSoDienThoai.Text.Trim(),
                    Email       = string.IsNullOrWhiteSpace(TxtEmail.Text)         ? null : TxtEmail.Text.Trim()
                };

                var json    = JsonSerializer.Serialize(req);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var resp    = await _http.PutAsync("api/auth/capnhatthongtin", content);
                var body    = await resp.Content.ReadFromJsonAsync<ApiResponse>();

                HienThiThongBao(body?.ThongBao ?? (resp.IsSuccessStatusCode ? "Thành công." : "Lỗi."),
                    isError: !resp.IsSuccessStatusCode);

                if (resp.IsSuccessStatusCode)
                    await TaiThongTinAsync();
            }
            catch (Exception ex)
            {
                HienThiThongBao($"Lỗi kết nối: {ex.Message}", isError: true);
            }
            finally
            {
                BtnLuuThongTin.IsEnabled = true;
                BtnLuuThongTin.Content   = "Lưu Thay Đổi";
            }
        }

        private void HienThiThongBao(string thongBao, bool isError)
        {
            TxtThongBao.Text         = thongBao;
            PanelThongBao.Background = isError
                ? new SolidColorBrush(Color.FromRgb(0xFE, 0xF2, 0xF2))
                : new SolidColorBrush(Color.FromRgb(0xF0, 0xFD, 0xF4));
            TxtThongBao.Foreground   = isError
                ? new SolidColorBrush(Color.FromRgb(0xDC, 0x26, 0x26))
                : new SolidColorBrush(Color.FromRgb(0x05, 0x96, 0x69));
            PanelThongBao.Visibility = Visibility.Visible;
        }

        // ── DTOs nội bộ ───────────────────────────────────────────────────
        private class ThongTinCaNhanDto
        {
            public string?    HoTen       { get; set; }
            public DateOnly?  NgaySinh    { get; set; }
            public string?    GioiTinh    { get; set; }
            public string?    SoDienThoai { get; set; }
            public string?    Email       { get; set; }
            public string?    DiaChi      { get; set; }
            public string?    BoPhan      { get; set; }
            public string?    ChucVu      { get; set; }
            public string?    VaiTro      { get; set; }
            public string?    TrangThai   { get; set; }
        }

        private record ApiResponse(bool ThanhCong, string ThongBao);
    }
}
