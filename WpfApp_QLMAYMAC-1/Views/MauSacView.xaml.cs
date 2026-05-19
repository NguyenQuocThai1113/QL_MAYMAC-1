using System.Windows;
using System.Windows.Controls;

namespace WpfApp_QLMAYMAC_1.Views
{
    public partial class MauSacView : UserControl
    {
        public MauSacView()
        {
            InitializeComponent();
        }

        private void BtnThem_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Ch?c n?ng Thêm Màu S?c (s? phát tri?n sau)", "Thông báo",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnSua_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Ch?c n?ng S?a Màu S?c (s? phát tri?n sau)", "Thông báo",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnXoa_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Ch?c n?ng Xóa Màu S?c (s? phát tri?n sau)", "Thông báo",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
