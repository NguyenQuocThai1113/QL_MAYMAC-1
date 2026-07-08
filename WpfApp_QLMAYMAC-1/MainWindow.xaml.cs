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
            string maNV = PhienLamViec.MaNhanVien;
            string hoTen = PhienLamViec.HoTen;
            string chucvu = PhienLamViec.ChucVu; //(Giám đốc; Quản lý; Nhân viên; Chưa phân công)
            string bophan = PhienLamViec.BoPhan; //(Ban Giám đốc; Bán hàng; Sản xuất; Kiểm định Chất lượng; Kho; Giao hàng; Chưa phân công)
                                                 //ví dụ : Bán hàng - Quản lý



            TxtXinChao.Text = $"Xin chào: {hoTen}";
            TxtMaNV.Text = $"Mã NV: {maNV}";
            TxtChucVu.Text = $"Chức vụ: {chucvu}";

            // Kiểm tra quyền Giám đốc / Admin
            bool laGiamDoc = chucvu.Contains("Giám đốc");

            // 1. Quản lý Nhân viên: Chỉ Giám đốc
            SetVisible(MenuNhanVien, laGiamDoc);

            // 2. Quản lý Loại sản phẩm: CHỈ GIÁM ĐỐC ĐƯỢC DÙNG
            SetVisible(MenuLoaiSanPham, laGiamDoc);

            // (Nếu Màu sắc và Kích thước cũng chỉ Giám đốc dùng thì thêm vào đây)
            // SetVisible(MenuMauSac, laGiamDoc);
            // SetVisible(MenuKichThuoc, laGiamDoc);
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

        private void Menu_LoaiSanPham_Click(object sender, RoutedEventArgs e) 
        {
            MainFrame.Navigate(new Views.LoaiSanPham.LoaiSanPhamView());
        }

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