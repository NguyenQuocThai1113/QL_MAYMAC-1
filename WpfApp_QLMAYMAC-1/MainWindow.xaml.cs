using System.Windows;
using System.Windows.Controls;
using WpfApp_QLMAYMAC_1.Views;

namespace WpfApp_QLMAYMAC_1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            HienThiThongTinNguoiDung();
            ApDungQuyenMenu();
            // Mặc định hiển thị Dashboard
            ContentArea.Content = new DashboardView();
        }

        private void HienThiThongTinNguoiDung()
        {
            TxtNguoiDung.Text       = $"👤 {PhienLamViec.HoTen}  |  {PhienLamViec.VaiTro}";
            TxtSidebarHoTen.Text    = PhienLamViec.HoTen;
            TxtSidebarVaiTro.Text   = $"🛡️ {PhienLamViec.VaiTro}";
            TxtSidebarBoPhan.Text   = string.IsNullOrEmpty(PhienLamViec.BoPhan)
                                        ? "" : $"🏢 {PhienLamViec.BoPhan}";
        }

        private void ApDungQuyenMenu()
        {
            string vaiTro = PhienLamViec.VaiTro?.Trim() ?? "";
            bool laAdmin   = vaiTro == "Admin";
            bool laSanXuat = vaiTro == "QuanLySanXuat";
            bool laKiemDinh = vaiTro == "QuanLyKiemDinhChatLuong";
            bool laKho     = vaiTro == "QuanLyKho";

            // ── Nhóm Sản Phẩm ──────────────────────────────────────────────
            // Tất cả role đều thấy SP (SanPhamView tự ẩn nút admin với non-Admin)
            GrpSanPham.Visibility = Visibility.Visible;
            BtnSanPham.Visibility = Visibility.Visible;
            // Loại/Màu/Kích thước: chỉ Admin
            SetVisible(BtnLoaiSanPham, laAdmin);
            SetVisible(BtnMauSac,      laAdmin);
            SetVisible(BtnKichThuoc,   laAdmin);

            // ── Nhóm Sản Xuất & Kiểm Định ──────────────────────────────────
            // Tất cả 4 role đều thấy Lô Sản Xuất
            bool thayLoSanXuat = laAdmin || laSanXuat || laKiemDinh || laKho;
            SetVisible(GrpSanXuat,   thayLoSanXuat);
            SetVisible(BtnLoSanXuat, thayLoSanXuat);

            // ── Nhóm Kho ───────────────────────────────────────────────────
            // Phiếu NK/XK: tất cả 4 role xem được
            bool thayPhieu = laAdmin || laSanXuat || laKiemDinh || laKho;
            // Tồn kho: chỉ Admin và QuanLyKho
            bool thayTonKho = laAdmin || laKho;
            // Hiện nhóm Kho nếu thấy ít nhất một mục
            SetVisible(GrpKho,      thayPhieu);
            SetVisible(BtnTonKho,   thayTonKho);
            SetVisible(BtnPhieuKho, thayPhieu);

            // ── Nhóm Nhân Sự — chỉ Admin ───────────────────────────────────
            SetVisible(GrpNhanSu,   laAdmin);
            SetVisible(BtnNhanVien, laAdmin);

            // ── Nhóm Tài Khoản — tất cả role (luôn hiển thị) ──────────────
        }

        private static void SetVisible(UIElement element, bool hienThi)
            => element.Visibility = hienThi ? Visibility.Visible : Visibility.Collapsed;

        private void MenuButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string tag)
            {
                ContentArea.Content = tag switch
                {
                    "Dashboard"      => (object)new DashboardView(),
                    "SanPham"        => new SanPhamView(),
                    "LoaiSanPham"    => new LoaiSanPhamView(),
                    "MauSac"         => new MauSacView(),
                    "KichThuoc"      => new KichThuocView(),
                    "LoSanXuat"      => new Views.SanXuatKho.LoSanXuatView(),
                    "TonKho"         => new Views.SanXuatKho.TonKhoView(),
                    "PhieuKho"       => new Views.SanXuatKho.PhieuKhoView(),
                    "NhanVien"       => new NhanVienView(),
                    "ThongTinCaNhan" => new ThongTinCaNhanView(),
                    "DoiMatKhau"     => new DoiMatKhauView(),
                    _                => new DashboardView()
                };
            }
        }

        private void BtnDangXuat_Click(object sender, RoutedEventArgs e)
        {
            var confirm = MessageBox.Show("Bạn có chắc muốn đăng xuất?", "Xác nhận",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (confirm == MessageBoxResult.Yes)
            {
                PhienLamViec.Token       = "";
                PhienLamViec.TenDangNhap = "";
                PhienLamViec.HoTen       = "";
                PhienLamViec.VaiTro      = "";
                PhienLamViec.BoPhan      = "";

                var loginWindow = new LoginWindow();
                loginWindow.Show();
                this.Close();
            }
        }
    }
}