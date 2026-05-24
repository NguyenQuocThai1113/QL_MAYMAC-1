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
            MessageBox.Show("Chức năng Thêm Màu Sắc (sẽ phát triển sau)", "Thông báo",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnSua_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Chức năng Sửa Màu Sắc (sẽ phát triển sau)", "Thông báo",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnXoa_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Chức năng Xóa Màu Sắc (sẽ phát triển sau)", "Thông báo",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
