using System.Windows;
using System.Windows.Controls;

namespace WpfApp_QLMAYMAC_1.Views
{
    public partial class KichThuocView : UserControl
    {
        public KichThuocView()
        {
            InitializeComponent();
        }

        private void BtnThem_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Chức năng Thêm Kích Thước (sẽ phát triển sau)", "Thông báo",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnSua_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Chức năng Sửa Kích Thước (sẽ phát triển sau)", "Thông báo",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnXoa_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Chức năng Xóa Kích Thước (sẽ phát triển sau)", "Thông báo",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
