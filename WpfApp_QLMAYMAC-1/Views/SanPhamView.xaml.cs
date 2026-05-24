using System.Windows;
using System.Windows.Controls;

namespace WpfApp_QLMAYMAC_1.Views
{
    public partial class SanPhamView : UserControl
    {
        public SanPhamView()
        {
            InitializeComponent();

            // ?n nút Thêm/S?a n?u không ph?i Admin
            string vaiTro = PhienLamViec.VaiTro?.Trim() ?? "";
            bool laAdmin = vaiTro == "Admin";
            BtnThem.Visibility = laAdmin ? Visibility.Visible : Visibility.Collapsed;
        }

        private void BtnThem_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Chức năng Thêm Sản Phẩm (sẽ phát triển sau)", "Thông báo",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnChiTiet_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Chức năng Xem Chi Tiết Sản Phẩm (sẽ phát triển sau)", "Thông báo",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnSua_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Chức năng Sửa Sản Phẩm (sẽ phát triển sau)", "Thông báo",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
