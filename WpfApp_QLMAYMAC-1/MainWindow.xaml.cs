using System;
using System.Windows;
using WpfApp_QLMAYMAC_1.Views.TaiKhoan;

namespace WpfApp_QLMAYMAC_1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // 1. Phân quyền sơ bộ khi mở app
            PhanQuyenMenu();

            // 2. Mặc định vừa vào app sẽ nạp màn hình "Thông tin cá nhân" vào khung bên phải
            MainFrame.Navigate(new ThongTinCaNhanView());
        }

        private void PhanQuyenMenu()
        {
            // Giả sử lấy từ PhienLamViec hiện tại
            string maNV = "NV001";
            string chucVu = "Giám đốc";

            TxtXinChao.Text = $"Xin chào: {maNV}";
            TxtChucVu.Text = $"Chức vụ: {chucVu}";

            // Nghiệp vụ Module 2: Chỉ Admin mới được quản lý nhân viên
            if (chucVu != "Giám đốc")
            {
                MenuNhanVien.Visibility = Visibility.Collapsed;
            }
        }

        // --- ĐIỀU HƯỚNG NHÓM TÀI KHOẢN ---
        private void Menu_ThongTinCaNhan_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ThongTinCaNhanView());
        }

        private void Menu_DoiMatKhau_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new DoiMatKhauView());
        }

        // --- ĐIỀU HƯỚNG CÁC MODULE NGHIỆP VỤ ---
        private void Menu_NhanVien_Click(object sender, RoutedEventArgs e)
        {
            // MainFrame.Navigate(new NhanVienPage()); // Mở Module 2 ở đây
        }

        private void Menu_SanPham_Click(object sender, RoutedEventArgs e) { /* ... */ }
        private void Menu_Kho_Click(object sender, RoutedEventArgs e) { /* ... */ }
        private void Menu_DonHang_Click(object sender, RoutedEventArgs e) { /* ... */ }
        private void Menu_GiaoHang_Click(object sender, RoutedEventArgs e) { /* ... */ }

        // --- ĐĂNG XUẤT ---
        private void Menu_DangXuat_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                Views.LoginWindow login = new Views.LoginWindow();
                login.Show();
                this.Close();
            }
        }
    }
}