using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using WpfApp_QLMAYMAC_1.Views.NhanVien;
using WpfApp_QLMAYMAC_1.Views.TaiKhoan;

namespace WpfApp_QLMAYMAC_1.Views
{
    public partial class NhanVienView : UserControl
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

        public NhanVienView()
        {
            InitializeComponent();
            Loaded += async (_, _) => await TaiDuLieuAsync();

            // Ẩn nút Thêm nếu không phải Admin
            bool laAdmin = (PhienLamViec.VaiTro?.Trim() ?? "") == "Admin";
            BtnThem.Visibility = laAdmin ? Visibility.Visible : Visibility.Collapsed;
        }

        // ── Gọi API lấy danh sách nhân viên ─────────────────────────────
        private async Task TaiDuLieuAsync(string? tuKhoa = null)
        {
            TxtTrangThai.Text = "Đang tải dữ liệu...";
            TxtTrangThai.Foreground = System.Windows.Media.Brushes.Gray;
            DgNhanVien.ItemsSource = null;

            try
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", PhienLamViec.Token);

                string url = "api/nhanvien";
                if (!string.IsNullOrWhiteSpace(tuKhoa))
                    url += $"?tuKhoa={Uri.EscapeDataString(tuKhoa)}";

                var danhSach = await _http.GetFromJsonAsync<List<NhanVienItem>>(url);

                DgNhanVien.ItemsSource = danhSach ?? new List<NhanVienItem>();
                TxtTrangThai.Text = $"Tổng: {danhSach?.Count ?? 0} nhân viên";
            }
            catch (HttpRequestException ex)
            {
                TxtTrangThai.Foreground = System.Windows.Media.Brushes.Red;
                TxtTrangThai.Text = $"Không kết nối được máy chủ: {ex.Message}";
            }
            catch (Exception ex)
            {
                TxtTrangThai.Foreground = System.Windows.Media.Brushes.Red;
                TxtTrangThai.Text = $"Lỗi: {ex.Message}";
            }
        }

        // ── Tìm kiếm ─────────────────────────────────────────────────────
        private async void BtnTimKiem_Click(object sender, RoutedEventArgs e)
            => await TaiDuLieuAsync(TxtTimKiem.Text.Trim());

        private async void TxtTimKiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                await TaiDuLieuAsync(TxtTimKiem.Text.Trim());
        }

        // ── Thêm nhân viên ───────────────────────────────────────────────
        private async void BtnThem_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new ThemNhanVienDialog(_http) { Owner = Window.GetWindow(this) };
            if (dialog.ShowDialog() == true)
                await TaiDuLieuAsync(TxtTimKiem.Text.Trim());
        }

        // ── Chi tiết ─────────────────────────────────────────────────────
        private void BtnChiTiet_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is not NhanVienItem nv) return;
            var dialog = new ChiTietNhanVienDialog(_http, nv.MaNhanVien)
            {
                Owner = Window.GetWindow(this)
            };
            dialog.ShowDialog();
        }

        // ── Sửa ──────────────────────────────────────────────────────────
        private async void BtnSua_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is not NhanVienItem nv) return;
            var dialog = new SuaNhanVienDialog(_http, nv.MaNhanVien, nv.HoTen,
                                               nv.SoDienThoai, nv.Email)
            {
                Owner = Window.GetWindow(this)
            };
            if (dialog.ShowDialog() == true)
                await TaiDuLieuAsync(TxtTimKiem.Text.Trim());
        }

        // ── Khoá / Mở khoá ───────────────────────────────────────────────
        private async void BtnKhoa_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is not NhanVienItem nv) return;

            bool dangKhoa = nv.TrangThaiTK == "Hoạt động";
            string hanhDong = dangKhoa ? "khoá" : "mở khoá";
            byte trangThaiMoi = dangKhoa ? (byte)0 : (byte)1;

            var ketQua = MessageBox.Show(
                $"Bạn có chắc muốn {hanhDong} tài khoản của {nv.HoTen}?",
                "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (ketQua != MessageBoxResult.Yes) return;

            try
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", PhienLamViec.Token);

                var body    = JsonSerializer.Serialize(new { TrangThaiMoi = trangThaiMoi });
                var content = new StringContent(body, Encoding.UTF8, "application/json");
                var resp    = await _http.PutAsync($"api/nhanvien/{nv.MaNhanVien}/trangthai-taikhoan", content);
                var result  = await resp.Content.ReadFromJsonAsync<ApiResponse>();

                MessageBox.Show(result?.ThongBao ?? (resp.IsSuccessStatusCode ? "Thành công." : "Lỗi."),
                    resp.IsSuccessStatusCode ? "Thành công" : "Lỗi",
                    MessageBoxButton.OK,
                    resp.IsSuccessStatusCode ? MessageBoxImage.Information : MessageBoxImage.Error);

                if (resp.IsSuccessStatusCode)
                    await TaiDuLieuAsync(TxtTimKiem.Text.Trim());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi kết nối: {ex.Message}", "Lỗi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ── Reset mật khẩu ───────────────────────────────────────────────
        private async void BtnResetMK_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is not NhanVienItem nv) return;

            if (nv.TenDangNhap == "(Chưa có tài khoản)")
            {
                MessageBox.Show("Nhân viên này chưa có tài khoản.", "Thông báo",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Hỏi mật khẩu mới
            var dlg = new NhapMatKhauDialog($"Đặt lại mật khẩu cho: {nv.HoTen}")
            {
                Owner = Window.GetWindow(this)
            };
            if (dlg.ShowDialog() != true) return;

            try
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", PhienLamViec.Token);

                // Lấy MaTaiKhoan từ API chi tiết
                var chiTiet = await _http.GetFromJsonAsync<JsonElement>($"api/nhanvien/{nv.MaNhanVien}");
                if (!chiTiet.TryGetProperty("taiKhoan", out var tk) || tk.ValueKind == JsonValueKind.Null)
                {
                    MessageBox.Show("Không tìm thấy tài khoản.", "Lỗi",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                int maTaiKhoan = tk.GetProperty("maTaiKhoan").GetInt32();

                var body    = JsonSerializer.Serialize(new { MaTaiKhoan = maTaiKhoan, MatKhauMoi = dlg.MatKhauMoi });
                var content = new StringContent(body, Encoding.UTF8, "application/json");
                var resp    = await _http.PostAsync("api/auth/datlaiquatkhau", content);
                var result  = await resp.Content.ReadFromJsonAsync<ApiResponse>();

                MessageBox.Show(result?.ThongBao ?? (resp.IsSuccessStatusCode ? "Thành công." : "Lỗi."),
                    resp.IsSuccessStatusCode ? "Thành công" : "Lỗi",
                    MessageBoxButton.OK,
                    resp.IsSuccessStatusCode ? MessageBoxImage.Information : MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ── Xoá nhân viên ────────────────────────────────────────────────
        private async void BtnXoa_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is not NhanVienItem nv) return;

            var ketQua = MessageBox.Show(
                $"Bạn có chắc muốn xoá nhân viên \"{nv.HoTen}\"?\n\n" +
                "Lưu ý: Chỉ xoá được khi tài khoản đã bị khoá hoặc chưa có tài khoản.",
                "Xác nhận xoá", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (ketQua != MessageBoxResult.Yes) return;

            try
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", PhienLamViec.Token);

                var resp   = await _http.DeleteAsync($"api/nhanvien/{nv.MaNhanVien}");
                var result = await resp.Content.ReadFromJsonAsync<ApiResponse>();

                MessageBox.Show(result?.ThongBao ?? (resp.IsSuccessStatusCode ? "Xoá thành công." : "Lỗi."),
                    resp.IsSuccessStatusCode ? "Thành công" : "Lỗi",
                    MessageBoxButton.OK,
                    resp.IsSuccessStatusCode ? MessageBoxImage.Information : MessageBoxImage.Error);

                if (resp.IsSuccessStatusCode)
                    await TaiDuLieuAsync(TxtTimKiem.Text.Trim());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi kết nối: {ex.Message}", "Lỗi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ── DTO nội bộ — ánh xạ JSON trả về từ API ───────────────────────
        private class NhanVienItem
        {
            public int     MaNhanVien  { get; set; }
            public string  HoTen       { get; set; } = "";
            public string? GioiTinh    { get; set; }
            public string? SoDienThoai { get; set; }
            public string? Email       { get; set; }
            public string  BoPhan      { get; set; } = "";
            public string  ChucVu      { get; set; } = "";
            public string  TenDangNhap { get; set; } = "";
            public string  VaiTro      { get; set; } = "";
            public string  TrangThaiTK { get; set; } = "";
            public string  TrangThaiNV { get; set; } = "";
        }

        private record ApiResponse(bool ThanhCong, string ThongBao);
    }
}
