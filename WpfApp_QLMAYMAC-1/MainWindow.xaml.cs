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
            // Đọc thông tin thực tế từ phiên làm việc
            string maNV = PhienLamViec.MaNhanVien ?? "";
            string hoTen = PhienLamViec.HoTen ?? "Người dùng";
            string vaiTro = PhienLamViec.VaiTro?.Trim() ?? ""; // VD: "Ban Giám đốc - Giám đốc"

            // Hiển thị lên Header Sidebar
            TxtXinChao.Text = $"👤 {hoTen}";
            TxtMaNV.Text = $"🆔 {maNV}";
            TxtChucVu.Text = $"🏢 {vaiTro}";

            // =========================================================================
            // 1. PHÂN QUYỀN CHÍNH XÁC THEO TỪNG ROLE (BỘ PHẬN - CHỨC VỤ)
            // =========================================================================
            bool laAdmin = vaiTro == "Admin - Admin" || maNV == "NV001";
            bool laQuanLySanXuat = vaiTro == "Sản xuất - Quản lý" || laAdmin;
            bool laQuanLyQC = vaiTro == "Kiểm định Chất lượng - Quản lý" || laAdmin;
            bool laQuanLyKho = vaiTro == "Kho - Quản lý" || laAdmin;
            bool laQuanLyBanHang = vaiTro == "Bán hàng - Quản lý" || laAdmin;
            bool laQuanLyGiaoHang = vaiTro == "Giao hàng - Quản lý" || laAdmin;
            bool laNhanVienGiaoHang = vaiTro == "Giao hàng - Nhân viên" || laQuanLyGiaoHang;

            // =========================================================================
            // 2. ẨN / HIỆN MENU THEO NGHIỆP VỤ
            // =========================================================================

            // Nhóm 1: Quản trị Hệ thống & Danh mục (CHỈ ADMIN: Ban Giám đốc - Giám đốc)
            SetVisible(MenuNhanVien, laAdmin);
            SetVisible(MenuLoaiSanPham, laAdmin);
            SetVisible(MenuMauSac, laAdmin);
            SetVisible(MenuKichThuoc, laAdmin);

            //// Nhóm 2: Quản lý Sản phẩm (Admin, QL Sản xuất, QL QC, QL Kho, QL Bán hàng)
            SetVisible(MenuSanPham, laAdmin || laQuanLySanXuat || laQuanLyQC || laQuanLyKho || laQuanLyBanHang);
            SetVisible(MenuSanPhamChiTiet, laAdmin || laQuanLySanXuat || laQuanLyQC || laQuanLyKho || laQuanLyBanHang);

            //// Nhóm 3: Quản lý Kho & Lô sản xuất (Admin, QL Kho, QL Sản xuất, QL QC)
            SetVisible(MenuKho, laQuanLySanXuat || laQuanLyQC || laQuanLyKho);

            //// Nhóm 4: Quản lý Đơn đặt hàng & Khách hàng (Admin, QL Bán hàng)
            SetVisible(MenuDonHang, laAdmin ||  laQuanLyBanHang || laQuanLyGiaoHang || laNhanVienGiaoHang);

            //// Nhóm 5: Quản lý Giao hàng (Admin, QL Giao hàng, Nhân viên Giao hàng, QL Kho)
            SetVisible(MenuGiaoHang, laAdmin || laQuanLyGiaoHang || laNhanVienGiaoHang || laQuanLyKho);

            SetVisible(MenuLoSanXuat, laAdmin || laQuanLySanXuat || laQuanLyQC || laQuanLyKho);

            SetVisible(MenuKhachHang, laQuanLyBanHang || laAdmin);
            SetVisible(MenuNguoiDaiDien, laQuanLyBanHang || laAdmin || laQuanLyGiaoHang);
            SetVisible(MenuSDTcuaDoanhNghiep, laQuanLyBanHang || laAdmin || laQuanLyGiaoHang);
            SetVisible(MenuDiaChicuaDoanhNghiep, laQuanLyBanHang || laAdmin || laQuanLyGiaoHang);



            SetVisible(MenuPhieuNhap, laAdmin || laQuanLySanXuat || laQuanLyQC || laQuanLyKho || laQuanLyBanHang || laQuanLyGiaoHang || laNhanVienGiaoHang);
            SetVisible(MenuPhieuXuat, laAdmin || laQuanLySanXuat || laQuanLyQC || laQuanLyKho || laQuanLyBanHang || laQuanLyGiaoHang || laNhanVienGiaoHang);

        }

        // Hàm phụ trợ giúp ẩn/hiện control an toàn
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
        
        private void Menu_SanPham_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new Views.SanPham.SanPhamView());
        }

        private void Menu_SanPhamChiTiet_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new Views.SanPhamChiTiet.SanPhamChiTietView());
        }
       

        private void Menu_MauSac_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new Views.MauSac.MauSacView());
        }

        private void Menu_KichThuoc_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new Views.KichThuoc.KichThuocView());
        }
        
        private void Menu_LoSanXuat_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new Views.LoSanXuat.LoSanXuatView());
        }

        private void Menu_Kho_Click(object sender, RoutedEventArgs e) 
        {
            MainFrame.Navigate(new Views.Kho.KhoView());
        }

        private void Menu_PhieuNhap_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new Views.PhieuNhap.PhieuNhapView());
        }

        private void Menu_PhieuXuat_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new Views.PhieuXuat.PhieuXuatView());
        }
        private void Menu_DonHang_Click(object sender, RoutedEventArgs e) 
        {
            MainFrame.Navigate(new Views.DonDatHang.DonDatHangView());
        }
        private void Menu_GiaoHang_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new Views.GiaoHang.GiaoHangView());
        }
        private void Menu_KhachHang_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new Views.KhachHang.KhachHangView());
        }
        

        private void Menu_NguoiDaiDien_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new Views.NguoiDaiDien.NguoiDaiDienView());
        }

        private void Menu_SDTcuaDoanhNghiep_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new Views.SDTcuaDoanhNghiep.SDTcuaDoanhNghiepView());
        }

        private void Menu_DiaChicuaDoanhNghiep_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new Views.DiaChicuaDoanhNghiep.DiaChicuaDoanhNghiepView());
        }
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