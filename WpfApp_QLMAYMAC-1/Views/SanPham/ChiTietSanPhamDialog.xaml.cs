using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WpfApp_QLMAYMAC_1.Views.SanPham
{
    public partial class ChiTietSanPhamDialog : Window
    {
        private readonly HttpClient _http;
        private readonly int        _maSanPham;

        public ChiTietSanPhamDialog(HttpClient http, int maSanPham)
        {
            InitializeComponent();
            _http      = http;
            _maSanPham = maSanPham;
            Loaded += async (_, _) => await TaiChiTietAsync();
        }

        private async Task TaiChiTietAsync()
        {
            try
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", PhienLamViec.Token);

                var json = await _http.GetFromJsonAsync<JsonElement>($"api/sanpham/{_maSanPham}");

                LblMaSP.Text  = json.GetProperty("maSanPham").GetInt32().ToString();
                LblTenSP.Text = GetStr(json, "tenSanPham") ?? "";
                LblLoai.Text  = GetStr(json, "loai")       ?? "";
                LblDonVi.Text = GetStr(json, "donViTinh")  ?? "";
                LblMoTa.Text  = GetStr(json, "moTa")       ?? "(Chua co mo ta)";

                string trangThai = GetStr(json, "trangThai") ?? "";
                LblTrangThai.Text       = trangThai;
                LblTrangThai.Foreground = trangThai == "Dang kinh doanh"
                    ? new SolidColorBrush(Color.FromRgb(5, 150, 105))
                    : new SolidColorBrush(Color.FromRgb(220, 38, 38));

                if (json.TryGetProperty("ngayTao", out var ngayTao))
                    LblNgayTao.Text = ngayTao.GetString() ?? "";

                Title = $"Chi tiet - {LblTenSP.Text}";

                // Màu s?c — hi?n th? d??i d?ng badge
                PanelMauSac.Children.Clear();
                if (json.TryGetProperty("danhSachMau", out var dsMau))
                {
                    foreach (var mau in dsMau.EnumerateArray())
                    {
                        string tenMau = GetStr(mau, "tenMau") ?? "";
                        string? maHex = GetStr(mau, "maHex");

                        var badge = new Border
                        {
                            CornerRadius = new CornerRadius(5),
                            Padding      = new Thickness(10, 4, 10, 4),
                            Margin       = new Thickness(0, 0, 6, 6),
                            Background   = maHex != null
                                ? (Brush)new SolidColorBrush(
                                    (Color)ColorConverter.ConvertFromString(maHex))
                                : new SolidColorBrush(Color.FromRgb(226, 232, 240))
                        };
                        badge.Child = new TextBlock
                        {
                            Text       = tenMau,
                            FontSize   = 12,
                            Foreground = maHex != null
                                ? Brushes.White
                                : new SolidColorBrush(Color.FromRgb(55, 65, 81))
                        };
                        PanelMauSac.Children.Add(badge);
                    }
                }
                if (PanelMauSac.Children.Count == 0)
                    PanelMauSac.Children.Add(new TextBlock
                    {
                        Text = "(Chua co mau)",
                        Foreground = Brushes.Gray, FontSize = 12
                    });

                // Kích th??c — badge ??n gi?n
                PanelKichThuoc.Children.Clear();
                if (json.TryGetProperty("danhSachSize", out var dsSize))
                {
                    foreach (var size in dsSize.EnumerateArray())
                    {
                        string tenSize = GetStr(size, "tenSize") ?? "";
                        var badge = new Border
                        {
                            CornerRadius = new CornerRadius(5),
                            Padding      = new Thickness(12, 4, 12, 4),
                            Margin       = new Thickness(0, 0, 6, 6),
                            Background   = new SolidColorBrush(Color.FromRgb(239, 246, 255)),
                            BorderBrush  = new SolidColorBrush(Color.FromRgb(37, 99, 235)),
                            BorderThickness = new Thickness(1)
                        };
                        badge.Child = new TextBlock
                        {
                            Text       = tenSize,
                            FontSize   = 12,
                            FontWeight = FontWeights.SemiBold,
                            Foreground = new SolidColorBrush(Color.FromRgb(37, 99, 235))
                        };
                        PanelKichThuoc.Children.Add(badge);
                    }
                }
                if (PanelKichThuoc.Children.Count == 0)
                    PanelKichThuoc.Children.Add(new TextBlock
                    {
                        Text = "(Chua co kich thuoc)",
                        Foreground = Brushes.Gray, FontSize = 12
                    });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Khong the tai thong tin: {ex.Message}", "Loi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                Close();
            }
        }

        private static string? GetStr(JsonElement el, string prop)
        {
            if (el.TryGetProperty(prop, out var val) && val.ValueKind == JsonValueKind.String)
                return val.GetString();
            return null;
        }

        private void BtnDong_Click(object sender, RoutedEventArgs e) => Close();
    }
}
