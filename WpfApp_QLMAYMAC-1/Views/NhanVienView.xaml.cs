using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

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

        // ── Thao tác hàng ────────────────────────────────────────────────
        private void BtnThem_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Chức năng Thêm Nhân Viên (sẽ phát triển sau)", "Thông báo",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnChiTiet_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Chức năng Xem Chi Tiết Nhân Viên (sẽ phát triển sau)", "Thông báo",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnSua_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Chức năng Cập Nhật Nhân Viên (sẽ phát triển sau)", "Thông báo",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnKhoa_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Chức năng Khoá / Mở Khoá Tài Khoản (sẽ phát triển sau)", "Thông báo",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnResetMK_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Chức năng Đặt Lại Mật Khẩu (sẽ phát triển sau)", "Thông báo",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnXoa_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Chức năng Xóa Nhân Viên (sẽ phát triển sau)", "Thông báo",
                MessageBoxButton.OK, MessageBoxImage.Information);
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
    }
}
