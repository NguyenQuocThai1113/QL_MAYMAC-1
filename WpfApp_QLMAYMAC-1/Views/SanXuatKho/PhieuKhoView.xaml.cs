using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace WpfApp_QLMAYMAC_1.Views.SanXuatKho
{
    public partial class PhieuKhoView : UserControl
    {
        private static readonly HttpClient _http = new HttpClient(
            new HttpClientHandler { ServerCertificateCustomValidationCallback = (_, _, _, _) => true })
        {
            BaseAddress = new System.Uri("https://localhost:7016/"),
            Timeout = System.TimeSpan.FromSeconds(15)
        };

        private readonly bool _laAdmin;
        private readonly bool _laKho;
        private readonly bool _laKiemDinh;

        // Lưu danh sách đầy đủ để lọc client-side theo loại phiếu
        private List<PhieuItem> _dsFull = new();

        public PhieuKhoView()
        {
            InitializeComponent();

            string vaiTro = PhienLamViec.VaiTro?.Trim() ?? "";
            _laAdmin    = vaiTro == "Admin";
            _laKho      = vaiTro == "QuanLyKho";
            _laKiemDinh = vaiTro == "QuanLyKiemDinhChatLuong";

            // Phân quyền theo Usecase v3:
            // Tạo phiếu Nhập: Admin, QuanLyKho, QuanLyKiemDinhChatLuong
            // Tạo phiếu Xuất: Admin, QuanLyKho
            BtnThem.Visibility = (_laAdmin || _laKho || _laKiemDinh)
                ? Visibility.Visible : Visibility.Collapsed;

            Loaded += async (_, _) => await TaiDuLieuAsync();
        }

        private async Task TaiDuLieuAsync(string? tuKhoa = null)
        {
            TxtTrangThai.Text       = "Đang tải dữ liệu...";
            TxtTrangThai.Foreground = System.Windows.Media.Brushes.Gray;
            DgPhieuKho.ItemsSource  = null;
            try
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", PhienLamViec.Token);

                var ds = await _http.GetFromJsonAsync<List<PhieuItem>>("api/kho/phieu");
                _dsFull = ds ?? new();
                ApDungLoc(tuKhoa);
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

        // Lọc client-side theo tuKhoa + CboLoaiPhieu
        private void ApDungLoc(string? tuKhoa = null)
        {
            if (DgPhieuKho == null || TxtTrangThai == null) return;

            var loai = (CboLoaiPhieu.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";
            bool locLoai = !string.IsNullOrEmpty(loai) && !loai.StartsWith("--");

            var ds = _dsFull.AsEnumerable();
            if (locLoai)
                ds = ds.Where(p => p.LoaiPhieu == loai);
            if (!string.IsNullOrWhiteSpace(tuKhoa))
                ds = ds.Where(p =>
                    p.TenSanPham.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase) ||
                    p.TenMau.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase) ||
                    p.TenSize.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase) ||
                    p.NguoiLap.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase) ||
                    p.MaPhieu.ToString().Contains(tuKhoa) ||
                    p.MaChiTiet.ToString().Contains(tuKhoa) ||
                    (p.GhiChu != null && p.GhiChu.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase)));


            // ✅ Sắp xếp theo MaPhieu từ nhỏ đến lớn
            var result = ds.OrderBy(p => p.MaPhieu).ToList();
            
            DgPhieuKho.ItemsSource  = result;
            TxtTrangThai.Text       = $"Tổng: {result.Count} phiếu";
            TxtTrangThai.Foreground = System.Windows.Media.Brushes.Black;
        }

        private async void BtnTimKiem_Click(object sender, RoutedEventArgs e)
            => await TaiDuLieuAsync(TxtTimKiem.Text.Trim());

        private async void TxtTimKiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter) await TaiDuLieuAsync(TxtTimKiem.Text.Trim());
        }

        private void CboLoaiPhieu_SelectionChanged(object sender, SelectionChangedEventArgs e)
            => ApDungLoc(TxtTimKiem.Text.Trim());

        // ── Tạo phiếu: hỏi loại rồi mở dialog tương ứng ──────────────
        private async void BtnThem_Click(object sender, RoutedEventArgs e)
        {
            // Admin & QuanLyKho được cả Nhập & Xuất
            // QuanLyKiemDinhChatLuong chỉ được Nhập
            bool coTheXuat = _laAdmin || _laKho;
            bool coTheNhap = _laAdmin || _laKho || _laKiemDinh;

            bool laNhap;
            if (coTheNhap && coTheXuat)
            {
                var chon = MessageBox.Show(
                    "Chọn loại phiếu cần lập:\n\n[Yes] = Nhập kho\n[No]  = Xuất kho",
                    "Chọn loại phiếu", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
                if (chon == MessageBoxResult.Cancel) return;
                laNhap = chon == MessageBoxResult.Yes;
            }
            else if (coTheNhap)
            {
                laNhap = true; // KiemDinh chi duoc nhap
            }
            else return;

            var dlg = new LapPhieuKhoDialog(_http, laNhap) { Owner = Window.GetWindow(this) };
            if (dlg.ShowDialog() == true)
                await TaiDuLieuAsync(TxtTimKiem.Text.Trim());
        }

        // ── Chi tiết phiếu (hiển thị thông tin cơ bản bằng MessageBox) ─
        private void BtnChiTiet_Click(object sender, RoutedEventArgs e)
        {
            var phieu = ((sender as Button)?.Tag as PhieuItem) ?? DgPhieuKho.SelectedItem as PhieuItem;
            if (phieu == null) { TxtTrangThai.Text = "Vui lòng chọn một phiếu để xem chi tiết."; return; }

            MessageBox.Show(
                $"Mã phiếu  : {phieu.MaPhieu}\n" +
                $"Loại phiếu: {phieu.LoaiPhieu}\n" +
                $"Mã lô     : {phieu.MaChiTiet}\n" +
                $"Sản phẩm  : {phieu.TenSanPham}\n" +
                $"Màu / Size: {phieu.TenMau} / {phieu.TenSize}\n" +
                $"Số lượng  : {phieu.SoLuong}\n" +
                $"Ngày lập  : {phieu.NgayLap}\n" +
                $"Người lập : {phieu.NguoiLap}\n" +
                $"Ghi chú   : {phieu.GhiChu ?? "(không có)"}",
                $"Chi Tiết Phiếu #{phieu.MaPhieu}",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // ── DTO ────────────────────────────────────────────────────────
        private class PhieuItem
        {
            public int     MaPhieu    { get; set; }
            public string  LoaiPhieu  { get; set; } = "";
            public int     MaChiTiet  { get; set; }
            public string  TenSanPham { get; set; } = "";
            public string  TenMau     { get; set; } = "";
            public string  TenSize    { get; set; } = "";
            public int     SoLuong    { get; set; }
            public DateOnly NgayLap   { get; set; }
            public string  NguoiLap  { get; set; } = "";
            public string? GhiChu    { get; set; }
        }
    }
}
