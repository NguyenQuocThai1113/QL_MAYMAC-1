using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using WpfApp_QLMAYMAC_1.Views.SanPham;

namespace WpfApp_QLMAYMAC_1.Views
{
    public partial class SanPhamView : UserControl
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

        private bool _laAdmin;

        public SanPhamView()
        {
            InitializeComponent();

            _laAdmin = (PhienLamViec.VaiTro?.Trim() ?? "") == "Admin";

            // Ẩn nút Thêm và cột Quản Lý với người không phải Admin
            BtnThem.Visibility    = _laAdmin ? Visibility.Visible   : Visibility.Collapsed;
            ColThaoTac.Visibility = _laAdmin ? Visibility.Visible   : Visibility.Collapsed;

            Loaded += async (_, _) =>
            {
                await TaiDanhSachLoaiAsync();
                await TaiDuLieuAsync();
            };
        }

        // ── Load danh sách loại sản phẩm vào ComboBox ───────────────────
        private async Task TaiDanhSachLoaiAsync()
        {
            try
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", PhienLamViec.Token);

                var danhSachLoai = await _http.GetFromJsonAsync<List<LoaiSanPhamItem>>("api/loaisanpham");
                if (danhSachLoai != null)
                {
                    var items = new List<LoaiSanPhamItem>
                    {
                        new LoaiSanPhamItem { MaLoai = 0, TenLoai = "-- Tat ca loai --" }
                    };
                    items.AddRange(danhSachLoai);
                    CboLoai.ItemsSource       = items;
                    CboLoai.DisplayMemberPath = "TenLoai";
                    CboLoai.SelectedValuePath = "MaLoai";
                    CboLoai.SelectedIndex     = 0;
                    CboLoai.SelectionChanged += async (_, _) => await TaiDuLieuAsync(TxtTimKiem.Text.Trim());
                }
            }
            catch { /* bo qua loi load loai */ }
        }

        // ── Gọi API lấy danh sách sản phẩm ─────────────────────────────
        private async Task TaiDuLieuAsync(string? tuKhoa = null)
        {
            TxtTrangThai.Text       = "Đang tải dữ liệu...";
            TxtTrangThai.Foreground = System.Windows.Media.Brushes.Gray;
            DgSanPham.ItemsSource   = null;

            try
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", PhienLamViec.Token);

                string url        = "api/sanpham";
                var    queryParts = new List<string>();
                if (!string.IsNullOrWhiteSpace(tuKhoa))
                    queryParts.Add($"tuKhoa={Uri.EscapeDataString(tuKhoa)}");
                if (CboLoai.SelectedValue is int maLoai && maLoai > 0)
                    queryParts.Add($"maLoai={maLoai}");
                if (queryParts.Count > 0)
                    url += "?" + string.Join("&", queryParts);

                var danhSach = await _http.GetFromJsonAsync<List<SanPhamItem>>(url);

                DgSanPham.ItemsSource = danhSach ?? new List<SanPhamItem>();
                TxtTrangThai.Text     = $"Tổng: {danhSach?.Count ?? 0} sản phẩm";
                // ColThaoTac đã được set đúng trong constructor, không ghi đè ở đây
            }
            catch (HttpRequestException ex)
            {
                TxtTrangThai.Foreground = System.Windows.Media.Brushes.Red;
                TxtTrangThai.Text       = $"Không kết nối được máy chủ: {ex.Message}";
            }
            catch (Exception ex)
            {
                TxtTrangThai.Foreground = System.Windows.Media.Brushes.Red;
                TxtTrangThai.Text       = $"Lỗi: {ex.Message}";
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

        // ── Thêm sản phẩm ────────────────────────────────────────────────
        private async void BtnThem_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new ThemSanPhamDialog(_http) { Owner = Window.GetWindow(this) };
            if (dialog.ShowDialog() == true)
                await TaiDuLieuAsync(TxtTimKiem.Text.Trim());
        }

        // ── Chi tiết sản phẩm ────────────────────────────────────────────
        private void BtnChiTiet_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is not SanPhamItem sp) return;
            var dialog = new ChiTietSanPhamDialog(_http, sp.MaSanPham)
            {
                Owner = Window.GetWindow(this)
            };
            dialog.ShowDialog();
        }

        // ── Sửa sản phẩm ─────────────────────────────────────────────────
        private async void BtnSua_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is not SanPhamItem sp) return;

            var dialog = new SuaSanPhamDialog(_http, sp.MaSanPham)
            {
                Owner = Window.GetWindow(this)
            };
            if (dialog.ShowDialog() == true)
                await TaiDuLieuAsync(TxtTimKiem.Text.Trim());
        }

        // ── Ngừng kinh doanh (soft delete) ───────────────────────────────
        private async void BtnNgungKD_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is not SanPhamItem sp) return;

            string hanhDong = sp.TrangThai == "Đang kinh doanh" ? "ngừng kinh doanh" : "khôi phục kinh doanh";
            var ketQua = MessageBox.Show(
                $"Bạn có chắc muốn {hanhDong} sản phẩm \"{sp.TenSanPham}\"?",
                "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (ketQua != MessageBoxResult.Yes) return;

            try
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", PhienLamViec.Token);

                // ── Lấy thông tin chi tiết sản phẩm để bảo toàn màu sắc và kích thước ──
                var chiTiet = await _http.GetFromJsonAsync<JsonElement>($"api/sanpham/{sp.MaSanPham}");
                if (chiTiet.ValueKind == JsonValueKind.Null || chiTiet.ValueKind == JsonValueKind.Undefined)
                {
                    MessageBox.Show("Không thể lấy thông tin sản phẩm.", "Lỗi",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Lấy danh sách màu và size hiện tại
                var danhSachMaMau = new List<int>();
                if (chiTiet.TryGetProperty("danhSachMau", out var dsMau))
                {
                    foreach (var mau in dsMau.EnumerateArray())
                    {
                        if (mau.TryGetProperty("maMau", out var maMau))
                            danhSachMaMau.Add(maMau.GetInt32());
                    }
                }

                var danhSachMaSize = new List<int>();
                if (chiTiet.TryGetProperty("danhSachSize", out var dsSize))
                {
                    foreach (var size in dsSize.EnumerateArray())
                    {
                        if (size.TryGetProperty("maSize", out var maSize))
                            danhSachMaSize.Add(maSize.GetInt32());
                    }
                }

                // Dùng PUT để cập nhật trạng thái với đầy đủ thông tin
                bool trangThaiMoi = sp.TrangThai != "Đang kinh doanh";
                var req = new
                {
                    TenSanPham     = sp.TenSanPham,
                    MaLoai         = sp.MaLoai,
                    MoTa           = sp.MoTa,
                    DonViTinh      = sp.DonViTinh ?? "Cái",
                    TrangThai      = trangThaiMoi,
                    DanhSachMaMau  = danhSachMaMau,  // Bảo toàn màu sắc
                    DanhSachMaSize = danhSachMaSize  // Bảo toàn kích thước
                };

                var json    = JsonSerializer.Serialize(req);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var resp    = await _http.PutAsync($"api/sanpham/{sp.MaSanPham}", content);
                var body    = await resp.Content.ReadFromJsonAsync<ApiResponse>();

                MessageBox.Show(body?.ThongBao ?? (resp.IsSuccessStatusCode ? "Thành công." : "Lỗi."),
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
        private class SanPhamItem
        {
            public int     MaSanPham  { get; set; }
            public string  TenSanPham { get; set; } = "";
            public int     MaLoai     { get; set; }
            public string  Loai       { get; set; } = "";
            public string? MoTa       { get; set; }
            public string? DonViTinh  { get; set; }
            public string  TrangThai  { get; set; } = "";
        }

        private class LoaiSanPhamItem
        {
            public int    MaLoai  { get; set; }
            public string TenLoai { get; set; } = "";
        }

        private record ApiResponse(bool ThanhCong, string ThongBao);
    }
}
