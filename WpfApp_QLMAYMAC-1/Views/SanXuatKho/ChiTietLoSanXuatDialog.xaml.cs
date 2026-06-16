using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Windows;
using System.Windows.Media;

namespace WpfApp_QLMAYMAC_1.Views.SanXuatKho
{
    public partial class ChiTietLoSanXuatDialog : Window
    {
        private readonly HttpClient _http;
        private readonly int _maChiTiet;

        public ChiTietLoSanXuatDialog(HttpClient http, int maChiTiet)
        {
            InitializeComponent();
            _http      = http;
            _maChiTiet = maChiTiet;
            Loaded += async (_, _) => await TaiChiTietAsync();
        }

        private async Task TaiChiTietAsync()
        {
            try
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", PhienLamViec.Token);
                var json = await _http.GetFromJsonAsync<JsonElement>($"api/sanphamchitiet/{_maChiTiet}");

                LblMaLo.Text    = json.GetProperty("maChiTiet").GetInt32().ToString();
                LblSanPham.Text = GetStr(json, "tenSanPham") ?? "";
                LblMauSize.Text = $"{GetStr(json, "tenMau")} / {GetStr(json, "tenSize")}";
                LblNgaySX.Text  = GetStr(json, "ngaySanXuat") ?? "";
                LblSLSX.Text    = json.TryGetProperty("soLuongSanXuat", out var slsx) ? slsx.GetInt32().ToString() : "";
                LblNguoiSX.Text = GetStr(json, "nguoiSanXuat") ?? "(Ch?a có)";
                LblNguoiKD.Text = GetStr(json, "nguoiKiemDinh") ?? "(Ch?a có)";
                LblNguoiSL.Text = GetStr(json, "nguoiSuaLoi")   ?? "(Không có)";

                string? trangThai = GetStr(json, "trangThaiKiemDinh");
                LblTrangThai.Text = trangThai ?? "";
                LblTrangThai.Foreground = trangThai switch
                {
                    "?ã ki?m ??nh"   => new SolidColorBrush(Color.FromRgb(5, 150, 105)),
                    "?ang s?a l?i"   => new SolidColorBrush(Color.FromRgb(220, 38, 38)),
                    _                 => new SolidColorBrush(Color.FromRgb(245, 158, 11))
                };

                int slDat    = json.TryGetProperty("soLuongDat",      out var d) && d.ValueKind != JsonValueKind.Null ? d.GetInt32() : 0;
                int slKhong  = json.TryGetProperty("soLuongKhongDat", out var k) && k.ValueKind != JsonValueKind.Null ? k.GetInt32() : 0;
                LblSLDatLoi.Text = $"{slDat} ??t / {slKhong} l?i";

                Title = $"Chi ti?t lô #{_maChiTiet}";

                // L?ch s? ki?m ??nh
                if (json.TryGetProperty("lichSuKiemDinh", out var ls))
                {
                    var lichSu = ls.EnumerateArray().Select(l => new LichSuItem
                    {
                        LanKiemDinh     = l.TryGetProperty("lanKiemDinh",     out var lan)  ? lan.GetInt32()  : 0,
                        SoLuongDat      = l.TryGetProperty("soLuongDat",      out var sld)  ? sld.GetInt32()  : 0,
                        SoLuongKhongDat = l.TryGetProperty("soLuongKhongDat", out var slk)  ? slk.GetInt32()  : 0,
                        NguoiKiemDinh   = GetStr(l, "nguoiKiemDinh") ?? "",
                        NgayKiemDinh    = GetStr(l, "ngayKiemDinh")  ?? "",
                        GhiChu          = GetStr(l, "ghiChu")         ?? ""
                    }).ToList();
                    DgLichSu.ItemsSource = lichSu;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"L?i t?i chi ti?t: {ex.Message}", "L?i", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnDong_Click(object sender, RoutedEventArgs e) => Close();

        private static string? GetStr(JsonElement e, string key)
            => e.TryGetProperty(key, out var v) && v.ValueKind != JsonValueKind.Null ? v.GetString() : null;

        private class LichSuItem
        {
            public int    LanKiemDinh     { get; set; }
            public int    SoLuongDat      { get; set; }
            public int    SoLuongKhongDat { get; set; }
            public string NguoiKiemDinh   { get; set; } = "";
            public string NgayKiemDinh    { get; set; } = "";
            public string GhiChu          { get; set; } = "";
        }
    }
}
