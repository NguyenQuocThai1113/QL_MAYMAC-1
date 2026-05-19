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
            MessageBox.Show("Ch?c n?ng Thêm Nhân Viên (s? phát tri?n sau)", "Thông báo",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnChiTiet_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Ch?c n?ng Xem Chi Ti?t Nhân Viên (s? phát tri?n sau)", "Thông báo",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnSua_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Ch?c n?ng C?p Nh?t Nhân Viên (s? phát tri?n sau)", "Thông báo",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnKhoa_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Ch?c n?ng Khoá / M? Khoá Tài Kho?n (s? phát tri?n sau)", "Thông báo",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnResetMK_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Ch?c n?ng ??t L?i M?t Kh?u (s? phát tri?n sau)", "Thông báo",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnXoa_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Ch?c n?ng Xóa Nhân Viên (s? phát tri?n sau)", "Thông báo",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
