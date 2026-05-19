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

            bool laAdmin    = vaiTro == "Admin";
            bool laQLSanXuat   = vaiTro == "Quản lý Sản xuất";
            bool laQLKiemDinh  = vaiTro == "Quản lý Kiểm định Chất lượng";
            bool laQLKho       = vaiTro == "Quản lý Kho";

            // Nhóm Sản Phẩm — tất cả đều thấy nhưng chỉ Admin thấy Loại/Màu/Size
            bool thayNhomSanPham = laAdmin || laQLSanXuat || laQLKiemDinh || laQLKho;
            SetVisible(GrpSanPham,    thayNhomSanPham);
            SetVisible(BtnSanPham,    thayNhomSanPham);
            SetVisible(BtnLoaiSanPham, laAdmin);
            SetVisible(BtnMauSac,     laAdmin);
            SetVisible(BtnKichThuoc,  laAdmin);

            // Nhóm Nhân Sự — chỉ Admin
            SetVisible(GrpNhanSu,   laAdmin);
            SetVisible(BtnNhanVien, laAdmin);

            // Nhóm Tài Khoản — tất cả role (luôn hiển thị)
            // GrpTaiKhoan, BtnThongTinCaNhan, BtnDoiMatKhau: luôn Visible (mặc định)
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