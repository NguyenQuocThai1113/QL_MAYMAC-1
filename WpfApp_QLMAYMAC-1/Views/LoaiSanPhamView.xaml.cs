using System.Windows;
using System.Windows.Controls;

namespace WpfApp_QLMAYMAC_1.Views
{
    public partial class LoaiSanPhamView : UserControl
    {
        public LoaiSanPhamView()
        {
            InitializeComponent();
        }

        private void BtnThem_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Mở dialog thêm loại sản phẩm
            MessageBox.Show("Chức năng Thêm Loại Sản Phẩm (sẽ phát triển sau)", "Thông báo",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnSua_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Mở dialog sửa loại sản phẩm
            MessageBox.Show("Chức năng Sửa Loại Sản Phẩm (sẽ phát triển sau)", "Thông báo",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnXoa_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Xác nhận và xóa loại sản phẩm
            MessageBox.Show("Chức năng Xóa Loại Sản Phẩm (sẽ phát triển sau)", "Thông báo",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
