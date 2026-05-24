using System.Windows;
using System.Windows.Controls;

namespace WpfApp_QLMAYMAC_1.Views
{
    public partial class NhanVienView : UserControl
    {
        public NhanVienView()
        {
            InitializeComponent();
        }

        private void BtnThem_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Chức năng Thêm Nhân Viên (sẽ phát triển sau)", "Thông báo",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnChiTiet_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Chức năng Xem Chi Tiết Nhân Viên (sẽ phát triển sau)", "Thông báo",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnSua_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Chức năng Cập Nhật Nhân Viên (sẽ phát triển sau)", "Thông báo",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnKhoa_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Chức năng Khoá / Mở Khoá Tài Khoản (sẽ phát triển sau)", "Thông báo",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnResetMK_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Chức năng Đặt Lại Mật Khẩu (sẽ phát triển sau)", "Thông báo",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnXoa_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Chức năng Xóa Nhân Viên (sẽ phát triển sau)", "Thông báo",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
