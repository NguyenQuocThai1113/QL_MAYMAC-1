using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Windows;
using System.Windows.Media;

namespace WpfApp_QLMAYMAC_1.Views.NhanVien
{
    public partial class ChiTietNhanVienDialog : Window
    {
        private readonly HttpClient _http;
        private readonly int        _maNhanVien;

        public ChiTietNhanVienDialog(HttpClient http, int maNhanVien)
        {
            InitializeComponent();
            _http       = http;
            _maNhanVien = maNhanVien;
            Loaded += async (_, _) => await TaiChiTietAsync();
        }

        private async Task TaiChiTietAsync()
        {
            try
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", PhienLamViec.Token);

                var json = await _http.GetFromJsonAsync<JsonElement>($"api/nhanvien/{_maNhanVien}");

                LblMaNV.Text      = json.GetProperty("maNhanVien").GetInt32().ToString();
                LblHoTen.Text     = json.GetProperty("hoTen").GetString() ?? "";
                LblGioiTinh.Text  = GetString(json, "gioiTinh")  ?? "(Ch?a c?p nh?t)";
                LblNgaySinh.Text  = GetString(json, "ngaySinh")  ?? "(Ch?a c?p nh?t)";
                LblSoDT.Text      = GetString(json, "soDienThoai") ?? "(Ch?a c?p nh?t)";
                LblEmail.Text     = GetString(json, "email")      ?? "(Ch?a c?p nh?t)";
                LblDiaChi.Text    = GetString(json, "diaChi")     ?? "(Ch?a c?p nh?t)";
                LblBoPhan.Text    = GetString(json, "boPhan")     ?? "(Ch?a phân công)";
                LblChucVu.Text    = GetString(json, "chucVu")     ?? "(Ch?a phân công)";

                string trangThaiNV = GetString(json, "trangThaiNV") ?? "";
                LblTrangThai.Text       = trangThaiNV;
                LblTrangThai.Foreground = trangThaiNV == "?ang làm vi?c"
                    ? new SolidColorBrush(Color.FromRgb(5, 150, 105))
                    : new SolidColorBrush(Color.FromRgb(220, 38, 38));

                // Tài kho?n (có th? null)
                if (json.TryGetProperty("taiKhoan", out var tk) && tk.ValueKind != JsonValueKind.Null)
                {
                    LblTenDN.Text  = GetString(tk, "tenDangNhap") ?? "";
                    LblVaiTro.Text = GetString(tk, "vaiTro")      ?? "";
                    string trangThaiTK = GetString(tk, "trangThaiTK") ?? "";
                    LblTrangThaiTK.Text       = trangThaiTK;
                    LblTrangThaiTK.Foreground = trangThaiTK == "Ho?t ??ng"
                        ? new SolidColorBrush(Color.FromRgb(5, 150, 105))
                        : new SolidColorBrush(Color.FromRgb(220, 38, 38));
                }
                else
                {
                    LblTenDN.Text       = "(Ch?a có tài kho?n)";
                    LblVaiTro.Text      = "";
                    LblTrangThaiTK.Text = "";
                }

                Title = $"Chi Ti?t — {LblHoTen.Text}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không th? t?i thông tin: {ex.Message}", "L?i",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                Close();
            }
        }

        private static string? GetString(JsonElement el, string prop)
        {
            if (el.TryGetProperty(prop, out var val) && val.ValueKind == JsonValueKind.String)
                return val.GetString();
            return null;
        }

        private void BtnDong_Click(object sender, RoutedEventArgs e) => Close();
    }
}
