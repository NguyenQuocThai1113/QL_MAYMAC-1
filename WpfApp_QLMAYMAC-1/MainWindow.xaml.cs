using System;
using System.Windows;
using WpfApp_QLMAYMAC_1.Services;
using WpfApp_QLMAYMAC_1.Services.WpfApp_QLMAYMAC_1.Services;
using WpfApp_QLMAYMAC_1.Views.TaiKhoan;

namespace WpfApp_QLMAYMAC_1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // 1. Phân quyền và hiển thị đúng tên User đang đăng nhập
            PhanQuyenMenu();

            // 2. Mặc định vào app nạp trang Thông tin cá nhân
            MainFrame.Navigate(new ThongTinCaNhanView());
        }

        private void PhanQuyenMenu()
        {
            // ĐỌC THÔNG TIN TỪ PHIÊN LÀM VIỆC (Không hardcode nữa)
            string maNV = PhienLamViec.TenDangNhap;
            string hoTen = PhienLamViec.HoTen;
            string vaiTro = PhienLamViec.VaiTro; // Ví dụ: "Ban Giám đốc - Giám đốc"

            TxtXinChao.Text = $"Xin chào: {hoTen} ({maNV})";
            TxtChucVu.Text = $"Chức vụ: {vaiTro}";

            // Chỉ Admin hoặc Giám đốc mới thấy menu Quản lý Nhân viên
            if (!vaiTro.Contains("Giám đốc") && !vaiTro.Contains("Admin") && maNV != "NV001")
            {
                MenuNhanVien.Visibility = Visibility.Collapsed;
            }
            else
            {
                MenuNhanVien.Visibility = Visibility.Visible;
            }
        }

        // --- ĐIỀU HƯỚNG NHÓM TÀI KHOẢN ---
        private void Menu_ThongTinCaNhan_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new ThongTinCaNhanView());
        private void Menu_DoiMatKhau_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new DoiMatKhauView());

        // --- ĐIỀU HƯỚNG CÁC MODULE NGHIỆP VỤ ---
        private void Menu_NhanVien_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new Views.NhanVien.NhanVienView());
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
                // XÓA SẠCH PHIÊN LÀM VIỆC & HEADER TOKEN
                PhienLamViec.XoaPhien();
                ApiClient.Instance.UpdateAuthorizationHeader();

                Views.LoginWindow login = new Views.LoginWindow();
                login.Show();
                this.Close();
            }
        }
    }
}