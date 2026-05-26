using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Windows;

namespace WpfApp_QLMAYMAC_1.Views.NhanVien
{
    public partial class ThemNhanVienDialog : Window
    {
        private readonly HttpClient _http;

        public ThemNhanVienDialog(HttpClient http)
        {
            InitializeComponent();
            _http = http;
            Loaded += async (_, _) => await TaiDanhSachAsync();
        }

        private async Task TaiDanhSachAsync()
        {
            try
            {
                _http.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", PhienLamViec.Token);

                var boPhanTask  = _http.GetFromJsonAsync<List<BoPhanItem>>("api/bophan");
                var chucVuTask  = _http.GetFromJsonAsync<List<ChucVuItem>>("api/chucvu");
                var vaiTroTask  = _http.GetFromJsonAsync<List<VaiTroItem>>("api/vaitro");

                await Task.WhenAll(boPhanTask, chucVuTask, vaiTroTask);

                CboBoPhan.ItemsSource = boPhanTask.Result ?? new();
                CboChucVu.ItemsSource = chucVuTask.Result ?? new();
                CboVaiTro.ItemsSource = vaiTroTask.Result ?? new();

                // M?c ??nh ch?n vai trò "NhanVien" n?u có
                var nvRole = (vaiTroTask.Result ?? new()).FirstOrDefault(v =>
                    v.TenVaiTro.Equals("NhanVien", StringComparison.OrdinalIgnoreCase));
                if (nvRole != null)
                    CboVaiTro.SelectedValue = nvRole.MaVaiTro;
            }
            catch { /* b? qua – không load ???c dropdown thì v?n cho nh?p */ }
        }

        private async void BtnLuu_Click(object sender, RoutedEventArgs e)
        {
            // Validate
            if (string.IsNullOrWhiteSpace(TxtHoTen.Text))
            { HienThiLoi("H? tên không ???c ?? tr?ng."); return; }
            if (string.IsNullOrWhiteSpace(TxtTenDangNhap.Text))
            { HienThiLoi("Tên ??ng nh?p không ???c ?? tr?ng."); return; }
            if (string.IsNullOrWhiteSpace(PbxMatKhau.Password))
            { HienThiLoi("M?t kh?u t?m th?i không ???c ?? tr?ng."); return; }
            if (CboVaiTro.SelectedValue == null)
            { HienThiLoi("Vui lòng ch?n vai trò."); return; }

            PanelLoi.Visibility = Visibility.Collapsed;
            BtnLuu.IsEnabled = false;
            BtnLuu.Content = "?ang l?u...";

            try
            {
                var req = new
                {
                    HoTen         = TxtHoTen.Text.Trim(),
                    NgaySinh      = DpkNgaySinh.SelectedDate.HasValue
                                    ? (object?)DpkNgaySinh.SelectedDate.Value.ToString("yyyy-MM-dd")
                                    : null,
                    GioiTinh      = (CboGioiTinh.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content?.ToString(),
                    SoDienThoai   = string.IsNullOrWhiteSpace(TxtSoDienThoai.Text) ? null : TxtSoDienThoai.Text.Trim(),
                    Email         = string.IsNullOrWhiteSpace(TxtEmail.Text) ? null : TxtEmail.Text.Trim(),
                    DiaChi        = string.IsNullOrWhiteSpace(TxtDiaChi.Text) ? null : TxtDiaChi.Text.Trim(),
                    MaBoPhan      = CboBoPhan.SelectedValue as int?,
                    MaChucVu      = CboChucVu.SelectedValue as int?,
                    TenDangNhap   = TxtTenDangNhap.Text.Trim(),
                    MatKhauTamThoi = PbxMatKhau.Password,
                    MaVaiTro      = (int)CboVaiTro.SelectedValue!
                };

                var json    = JsonSerializer.Serialize(req);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", PhienLamViec.Token);

                var resp = await _http.PostAsync("api/nhanvien", content);
                var body = await resp.Content.ReadFromJsonAsync<ApiResponse>();

                if (resp.IsSuccessStatusCode && (body?.ThanhCong ?? false))
                {
                    MessageBox.Show(body.ThongBao, "Thành công",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    DialogResult = true;
                }
                else
                {
                    HienThiLoi(body?.ThongBao ?? "L?i không xác ??nh.");
                }
            }
            catch (Exception ex)
            {
                HienThiLoi($"L?i k?t n?i: {ex.Message}");
            }
            finally
            {
                BtnLuu.IsEnabled = true;
                BtnLuu.Content   = "Thêm Nhân Viên";
            }
        }

        private void BtnHuy_Click(object sender, RoutedEventArgs e)
            => DialogResult = false;

        private void HienThiLoi(string msg)
        {
            TxtLoi.Text = msg;
            PanelLoi.Visibility = Visibility.Visible;
        }

        // ?? DTOs n?i b? ??????????????????????????????????????????????????
        private record BoPhanItem(int MaBoPhan, string TenBoPhan);
        private record ChucVuItem(int MaChucVu, string TenChucVu);
        private record VaiTroItem(int MaVaiTro, string TenVaiTro);
        private record ApiResponse(bool ThanhCong, string ThongBao);
    }
}
