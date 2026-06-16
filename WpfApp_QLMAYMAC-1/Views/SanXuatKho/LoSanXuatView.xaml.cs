using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace WpfApp_QLMAYMAC_1.Views.SanXuatKho
{
    public partial class LoSanXuatView : UserControl
    {
        private static readonly HttpClient _http = new HttpClient(
            new HttpClientHandler { ServerCertificateCustomValidationCallback = (_, _, _, _) => true })
        {
            BaseAddress = new System.Uri("https://localhost:7016/"),
            Timeout = System.TimeSpan.FromSeconds(15)
        };

        private readonly bool _laAdmin;
        private readonly bool _laSanXuat;
        private readonly bool _laKiemDinh;

        public LoSanXuatView()
        {
            InitializeComponent();

            string vaiTro = PhienLamViec.VaiTro?.Trim() ?? "";
            _laAdmin    = vaiTro == "Admin";
            _laSanXuat  = vaiTro == "QuanLySanXuat";
            _laKiemDinh = vaiTro == "QuanLyKiemDinhChatLuong";

            // Phân quyền theo Usecase v3:
            // Tạo lô: Admin, QuanLySanXuat
            BtnThem.Visibility  = (_laAdmin || _laSanXuat) ? Visibility.Visible : Visibility.Collapsed;
            // Sửa lô: Admin, QuanLySanXuat
            BtnSua.Visibility   = (_laAdmin || _laSanXuat) ? Visibility.Visible : Visibility.Collapsed;
            // Nhập KQ QC: Admin, QuanLyKiemDinhChatLuong
            BtnNhapQC.Visibility  = (_laAdmin || _laKiemDinh) ? Visibility.Visible : Visibility.Collapsed;
            // Chốt lô: Admin, QuanLyKiemDinhChatLuong
            BtnChotLo.Visibility  = (_laAdmin || _laKiemDinh) ? Visibility.Visible : Visibility.Collapsed;

            Loaded += async (_, _) => await TaiDuLieuAsync();
        }

        private async Task TaiDuLieuAsync(string? tuKhoa = null)
        {
            TxtTrangThai.Text       = "Đang tải dữ liệu...";
            TxtTrangThai.Foreground = System.Windows.Media.Brushes.Gray;
            DgLoSanXuat.ItemsSource = null;
            try
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", PhienLamViec.Token);

                // Tải TẤT CẢ dữ liệu từ server (không filter ở server)
                var ds = await _http.GetFromJsonAsync<System.Collections.Generic.List<LoItem>>("api/sanphamchitiet");
                
                // ✅ Lọc client-side - Tìm kiếm đa cột
                if (!string.IsNullOrWhiteSpace(tuKhoa))
                {
                    tuKhoa = tuKhoa.Trim();
                    ds = ds?.Where(lo =>
                        // Tìm theo mã lô
                        lo.MaChiTiet.ToString().Contains(tuKhoa, StringComparison.OrdinalIgnoreCase) ||
                        // Tìm theo tên sản phẩm
                        lo.TenSanPham.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase) ||
                        // Tìm theo màu sắc
                        lo.TenMau.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase) ||
                        // Tìm theo size
                        lo.TenSize.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase) ||
                        // Tìm theo trạng thái kiểm định
                        lo.TrangThaiKiemDinh.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase) ||
                        // Tìm theo người sản xuất (nếu có)
                        (lo.NguoiSanXuat != null && lo.NguoiSanXuat.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase)) ||
                        // Tìm theo ghi chú (nếu có)
                        (lo.GhiChu != null && lo.GhiChu.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase))
                    ).ToList();
                }
                
                // ✅ Sắp xếp theo MaChiTiet từ nhỏ đến lớn
                ds = ds?.OrderBy(lo => lo.MaChiTiet).ToList();
                
                DgLoSanXuat.ItemsSource = ds ?? new();
                TxtTrangThai.Text = $"Tổng: {ds?.Count ?? 0} lô";
                TxtTrangThai.Foreground = System.Windows.Media.Brushes.Black;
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

        private async void BtnTimKiem_Click(object sender, RoutedEventArgs e)
            => await TaiDuLieuAsync(TxtTimKiem.Text.Trim());

        private async void TxtTimKiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter) await TaiDuLieuAsync(TxtTimKiem.Text.Trim());
        }

        // ── Tạo lô ──────────────────────────────────────────────────────
        private async void BtnThem_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new TaoLoSanXuatDialog(_http) { Owner = Window.GetWindow(this) };
            if (dlg.ShowDialog() == true)
                await TaiDuLieuAsync(TxtTimKiem.Text.Trim());
        }

        // ── Sửa lô ──────────────────────────────────────────────────────
        private async void BtnSua_Click(object sender, RoutedEventArgs e)
        {
            if (DgLoSanXuat.SelectedItem is not LoItem lo)
            {
                TxtTrangThai.Text = "⚠️  Vui lòng chọn một lô cần sửa.";
                return;
            }
            if (lo.TrangThaiKiemDinh == "Đã kiểm định")
            {
                MessageBox.Show("Không thể sửa lô đã được chốt.", "Thông báo",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var dto = new SuaLoSanXuatDialog.LoItem(
                lo.MaChiTiet, lo.TenSanPham, lo.TenMau, lo.TenSize,
                lo.SoLuongSanXuat, lo.NgaySanXuat, lo.GhiChu);

            var dlg = new SuaLoSanXuatDialog(_http, dto) { Owner = Window.GetWindow(this) };
            if (dlg.ShowDialog() == true)
                await TaiDuLieuAsync(TxtTimKiem.Text.Trim());
        }

        // ── Nhập kết quả QC ─────────────────────────────────────────────
        private async void BtnNhapQC_Click(object sender, RoutedEventArgs e)
        {
            if (DgLoSanXuat.SelectedItem is not LoItem lo)
            {
                TxtTrangThai.Text = "⚠️  Vui lòng chọn một lô để nhập kết quả QC.";
                return;
            }
            if (lo.TrangThaiKiemDinh == "Đã kiểm định")
            {
                MessageBox.Show("Lô đã được chốt, không thể nhập thêm kết quả QC.", "Thông báo",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var dto = new NhapKetQuaQCDialog.LoItem(
                lo.MaChiTiet, lo.TenSanPham, lo.TenMau, lo.TenSize, lo.SoLuongSanXuat);

            var dlg = new NhapKetQuaQCDialog(_http, dto) { Owner = Window.GetWindow(this) };
            if (dlg.ShowDialog() == true)
                await TaiDuLieuAsync(TxtTimKiem.Text.Trim());
        }

        // ── Chốt lô ─────────────────────────────────────────────────────
        private async void BtnChotLo_Click(object sender, RoutedEventArgs e)
        {
            if (DgLoSanXuat.SelectedItem is not LoItem lo)
            {
                TxtTrangThai.Text = "⚠️  Vui lòng chọn một lô để chốt.";
                return;
            }

            var kq = MessageBox.Show(
                $"Xác nhận chốt lô #{lo.MaChiTiet} — {lo.TenSanPham}?\nHành động này không thể hoàn tác.",
                "Xác nhận chốt lô", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (kq != MessageBoxResult.Yes) return;

            try
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", PhienLamViec.Token);
                var resp = await _http.PostAsync($"api/sanphamchitiet/{lo.MaChiTiet}/chotlo", null);
                var body = await resp.Content.ReadFromJsonAsync<ApiResponse>();
                MessageBox.Show(body?.ThongBao ?? (resp.IsSuccessStatusCode ? "Thành công." : "Lỗi."),
                    resp.IsSuccessStatusCode ? "Thành công" : "Lỗi",
                    MessageBoxButton.OK,
                    resp.IsSuccessStatusCode ? MessageBoxImage.Information : MessageBoxImage.Error);
                if (resp.IsSuccessStatusCode)
                    await TaiDuLieuAsync(TxtTimKiem.Text.Trim());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi kết nối: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ── Chi tiết lô ─────────────────────────────────────────────────
        private void BtnChiTiet_Click(object sender, RoutedEventArgs e)
        {
            var lo = ((sender as Button)?.Tag as LoItem) ?? DgLoSanXuat.SelectedItem as LoItem;
            if (lo == null) return;
            var dlg = new ChiTietLoSanXuatDialog(_http, lo.MaChiTiet) { Owner = Window.GetWindow(this) };
            dlg.ShowDialog();
        }

        // ── DTO ─────────────────────────────────────────────────────────
        public class LoItem
        {
            public int     MaChiTiet         { get; set; }
            public int     MaSanPham         { get; set; }
            public string  TenSanPham        { get; set; } = "";
            public string  TenMau            { get; set; } = "";
            public string  TenSize           { get; set; } = "";
            public DateOnly NgaySanXuat      { get; set; }
            public int     SoLuongSanXuat    { get; set; }
            public int?    SoLuongDat        { get; set; }
            public int?    SoLuongKhongDat   { get; set; }
            public decimal? TiLeDat          { get; set; }
            public string  TrangThaiKiemDinh { get; set; } = "";
            public string? NguoiSanXuat      { get; set; }
            public string? GhiChu            { get; set; }
        }

        private record ApiResponse(bool ThanhCong, string ThongBao);
    }
}
