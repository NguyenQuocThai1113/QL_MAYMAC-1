using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp_QLMAYMAC_1.Views.NhanVien
{
    public partial class SuaNhanVienDialog : Window
    {
        private readonly HttpClient _http;
        private readonly int        _maNhanVien;

        public SuaNhanVienDialog(HttpClient http, int maNhanVien, string hoTen,
                                  string? soDienThoai, string? email)
        {
            InitializeComponent();
            _http       = http;
            _maNhanVien = maNhanVien;

            TxtHoTen.Text       = hoTen;
            TxtSoDienThoai.Text = soDienThoai ?? "";
            TxtEmail.Text       = email        ?? "";

            Loaded += async (_, _) => await TaiDuLieuAsync();
        }

        private async Task TaiDuLieuAsync()
        {
            try
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", PhienLamViec.Token);

                var boPhanTask = _http.GetFromJsonAsync<List<BoPhanItem>>("api/bophan");
                var chucVuTask = _http.GetFromJsonAsync<List<ChucVuItem>>("api/chucvu");
                var chiTietTask = _http.GetFromJsonAsync<JsonElement>($"api/nhanvien/{_maNhanVien}");

                await Task.WhenAll(boPhanTask, chucVuTask, chiTietTask);

                CboBoPhan.ItemsSource = boPhanTask.Result ?? new();
                CboChucVu.ItemsSource = chucVuTask.Result ?? new();

                // ?i?n thông tin hi?n t?i t? chi ti?t nhân viên
                var ct = chiTietTask.Result;

                if (ct.TryGetProperty("hoTen", out var hoTen))
                    TxtHoTen.Text = hoTen.GetString() ?? "";

                if (ct.TryGetProperty("gioiTinh", out var gt) && gt.ValueKind != JsonValueKind.Null)
                {
                    foreach (ComboBoxItem item in CboGioiTinh.Items)
                        if (item.Content?.ToString() == gt.GetString())
                        { CboGioiTinh.SelectedItem = item; break; }
                }

                if (ct.TryGetProperty("ngaySinh", out var ns) && ns.ValueKind != JsonValueKind.Null)
                {
                    if (DateTime.TryParse(ns.GetString(), out var ngay))
                        DpkNgaySinh.SelectedDate = ngay;
                }

                if (ct.TryGetProperty("diaChi", out var dc) && dc.ValueKind != JsonValueKind.Null)
                    TxtDiaChi.Text = dc.GetString() ?? "";

                if (ct.TryGetProperty("soDienThoai", out var sdt) && sdt.ValueKind != JsonValueKind.Null)
                    TxtSoDienThoai.Text = sdt.GetString() ?? "";

                if (ct.TryGetProperty("email", out var em) && em.ValueKind != JsonValueKind.Null)
                    TxtEmail.Text = em.GetString() ?? "";

                if (ct.TryGetProperty("maBoPhan", out var maBp) && maBp.ValueKind != JsonValueKind.Null)
                    CboBoPhan.SelectedValue = maBp.GetInt32();

                if (ct.TryGetProperty("maChucVu", out var maCv) && maCv.ValueKind != JsonValueKind.Null)
                    CboChucVu.SelectedValue = maCv.GetInt32();

                if (ct.TryGetProperty("trangThai", out var tt))
                {
                    bool dangLam = tt.GetBoolean();
                    RbDangLamViec.IsChecked = dangLam;
                    RbDaNghi.IsChecked      = !dangLam;
                }
            }
            catch (Exception ex)
            {
                TxtLoi.Text = $"L?i t?i d? li?u: {ex.Message}";
                PanelLoi.Visibility = Visibility.Visible;
            }
        }

        private async void BtnLuu_Click(object sender, RoutedEventArgs e)
        {
            PanelLoi.Visibility = Visibility.Collapsed;

            if (string.IsNullOrWhiteSpace(TxtHoTen.Text))
            {
                TxtLoi.Text = "H? tên không ???c ?? tr?ng.";
                PanelLoi.Visibility = Visibility.Visible;
                return;
            }

            BtnLuu.IsEnabled = false;
            BtnLuu.Content   = "?ang l?u...";

            try
            {
                var gioiTinh = (CboGioiTinh.SelectedItem as ComboBoxItem)?.Content?.ToString();
                var ngaySinh = DpkNgaySinh.SelectedDate.HasValue
                    ? (object?)DpkNgaySinh.SelectedDate.Value.ToString("yyyy-MM-dd")
                    : null;

                var req = new
                {
                    HoTen       = TxtHoTen.Text.Trim(),
                    GioiTinh    = string.IsNullOrWhiteSpace(gioiTinh)          ? null : gioiTinh,
                    NgaySinh    = ngaySinh,
                    DiaChi      = string.IsNullOrWhiteSpace(TxtDiaChi.Text)    ? null : TxtDiaChi.Text.Trim(),
                    SoDienThoai = string.IsNullOrWhiteSpace(TxtSoDienThoai.Text) ? null : TxtSoDienThoai.Text.Trim(),
                    Email       = string.IsNullOrWhiteSpace(TxtEmail.Text)     ? null : TxtEmail.Text.Trim(),
                    MaBoPhan    = CboBoPhan.SelectedValue as int?,
                    MaChucVu    = CboChucVu.SelectedValue as int?,
                    TrangThai   = RbDangLamViec.IsChecked == true
                };

                var json    = JsonSerializer.Serialize(req);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", PhienLamViec.Token);

                var resp = await _http.PutAsync($"api/nhanvien/{_maNhanVien}/thongtin", content);
                var body = await resp.Content.ReadFromJsonAsync<ApiResponse>();

                if (resp.IsSuccessStatusCode && (body?.ThanhCong ?? false))
                {
                    MessageBox.Show(body.ThongBao, "Thành công",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    DialogResult = true;
                }
                else
                {
                    TxtLoi.Text = body?.ThongBao ?? "L?i không xác ??nh.";
                    PanelLoi.Visibility = Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                TxtLoi.Text = $"L?i k?t n?i: {ex.Message}";
                PanelLoi.Visibility = Visibility.Visible;
            }
            finally
            {
                BtnLuu.IsEnabled = true;
                BtnLuu.Content   = "L?u Thay ??i";
            }
        }

        private void BtnHuy_Click(object sender, RoutedEventArgs e) => DialogResult = false;

        private record BoPhanItem(int MaBoPhan, string TenBoPhan);
        private record ChucVuItem(int MaChucVu, string TenChucVu);
        private record ApiResponse(bool ThanhCong, string ThongBao);
    }
}
