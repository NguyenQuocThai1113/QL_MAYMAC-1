using System;
using System.Windows;
using System.Windows.Controls;
using WpfApp_QLMAYMAC_1.Services;
using WpfApp_QLMAYMAC_1.Views.TaiKhoan;
using WpfApp_QLMAYMAC_1.Views.NhanVien;
using WpfApp_QLMAYMAC_1.Views.LoaiSanPham;
// Thêm các using View khác của bạn tại đây khi làm tới (như SanPham, Kho, DonHang...)

namespace WpfApp_QLMAYMAC_1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // 1. Phân quyền menu theo Bộ phận - Chức vụ từ PhienLamViec
            PhanQuyenMenu();

            // 2. Mặc định vừa vào app sẽ nạp màn hình "Thông tin cá nhân" vào khung bên phải
            MainFrame.Navigate(new ThongTinCaNhanView());
        }

        private void PhanQuyenMenu()
        {
            // Lấy thông tin thực tế từ phiên đăng nhập (Không hardcode nữa)
            string maNV = PhienLamViec.MaNhanVien ?? "Chưa đăng nhập";
            string hoTen = PhienLamViec.HoTen ?? "Người dùng";
            string vaiTro = PhienLamViec.VaiTro ?? ""; // VD: "Ban Giám đốc - Giám đốc"

            // Hiển thị lên Header Sidebar
            TxtXinChao.Text = $"👤 {hoTen}";
            TxtMaNV.Text = $"🆔 {maNV}";
            TxtChucVu.Text = $"🏢 {vaiTro}";

            // =========================================================================
            // ĐỊNH NGHĨA CÁC CỜ PHÂN QUYỀN (Dựa trên từ khóa trong Bộ phận / Chức vụ)
            // =========================================================================
            bool laAdmin = vaiTro.Contains("Giám đốc") || vaiTro.Contains("Admin") || maNV == "NV001";
            bool laSanXuat = vaiTro.Contains("Sản xuất") || laAdmin;
            bool laQC = vaiTro.Contains("Kiểm định") || laAdmin;
            bool laKho = vaiTro.Contains("Kho") || laAdmin;
            bool laBanHang = vaiTro.Contains("Bán hàng") || laAdmin;
            bool laGiaoHang = vaiTro.Contains("Giao hàng") || vaiTro.Contains("Điều vận") || laAdmin;

            // =========================================================================
            // ÁP DỤNG ẨN / HIỆN CÁC NÚT MENU (Gọi hàm phụ trợ SetVisible)
            // =========================================================================

            // 1. Nhóm Tài khoản: Tất cả mọi người đều được dùng (Luôn hiện)

            // 2. Nhóm Quản trị hệ thống (Chỉ Admin / Giám đốc)
            SetVisible(MenuNhanVien, laAdmin);
            SetVisible(MenuLoaiSanPham, laAdmin); // Và tương tự cho MauSac, KichThuoc nếu có
            SetVisible(MenuMauSac, laAdmin);
            SetVisible(MenuKichThuoc, laAdmin);

            // 3. Nhóm Sản phẩm (Admin, Bán hàng, Sản xuất, QC, Kho đều cần xem để làm việc)
            SetVisible(MenuSanPham, laAdmin || laBanHang || laSanXuat || laQC || laKho);

            // 4. Nhóm Quản lý Kho & Lô sản xuất (Admin, Kho, Sản xuất, QC)
            SetVisible(MenuKho, laKho || laSanXuat || laQC);

            // 5. Nhóm Đơn đặt hàng & Khách hàng (Admin, Bán hàng)
            SetVisible(MenuDonHang, laBanHang);
            // SetVisible(MenuKhachHang, laBanHang); // Mở ra khi bạn có nút này trong XAML

            // 6. Nhóm Giao hàng (Admin, Giao hàng / Điều vận, Kho)
            SetVisible(MenuGiaoHang, laGiaoHang || laKho);
        }

        // Hàm phụ trợ giúp ẩn/hiện control an toàn, tránh lỗi Null nếu XAML chưa đặt x:Name
        private void SetVisible(UIElement? element, bool hienThi)
        {
            if (element != null)
            {
                element.Visibility = hienThi ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        // --- ĐIỀU HƯỚNG NHÓM TÀI KHOẢN ---
        private void Menu_ThongTinCaNhan_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new ThongTinCaNhanView());
        private void Menu_DoiMatKhau_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new DoiMatKhauView());

        // --- ĐIỀU HƯỚNG CÁC MODULE NGHIỆP VỤ ---
        private void Menu_NhanVien_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new NhanVienView()); // Đã nối Module Quản lý Nhân viên
        }

        private void Menu_LoaiSanPham_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new LoaiSanPhamView()); // Đã nối Module Quản lý Loại Sản phẩm
        }

        private void Menu_SanPham_Click(object sender, RoutedEventArgs e) { /* MainFrame.Navigate(new SanPhamView()); */ }

        private void Menu_MauSac_Click(object sender, RoutedEventArgs e) { /* ... */ }
        private void Menu_KichThuoc_Click(object sender, RoutedEventArgs e) { /* ... */ }


        private void Menu_Kho_Click(object sender, RoutedEventArgs e) { /* ... */ }
        private void Menu_DonHang_Click(object sender, RoutedEventArgs e) { /* ... */ }
        private void Menu_GiaoHang_Click(object sender, RoutedEventArgs e) { /* ... */ }

        // --- ĐĂNG XUẤT ---
        private void Menu_DangXuat_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn đăng xuất khỏi hệ thống?", "Xác nhận đăng xuất", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                // 1. Xóa sạch thông tin phiên làm việc
                PhienLamViec.XoaPhien();

                // 2. Xóa Token khỏi Header của ApiClient
                ApiClient.Instance.UpdateAuthorizationHeader();

                // 3. Mở lại màn hình đăng nhập và đóng MainWindow
                Views.LoginWindow login = new Views.LoginWindow();
                login.Show();
                this.Close();
            }
        }
    }
}