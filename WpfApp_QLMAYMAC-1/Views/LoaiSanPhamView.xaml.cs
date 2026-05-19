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
            // TODO: M? dialog thêm lo?i s?n ph?m
            MessageBox.Show("Ch?c n?ng Thêm Lo?i S?n Ph?m (s? phát tri?n sau)", "Thông báo",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnSua_Click(object sender, RoutedEventArgs e)
        {
            // TODO: M? dialog s?a lo?i s?n ph?m
            MessageBox.Show("Ch?c n?ng S?a Lo?i S?n Ph?m (s? phát tri?n sau)", "Thông báo",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnXoa_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Xác nh?n và xóa lo?i s?n ph?m
            MessageBox.Show("Ch?c n?ng Xóa Lo?i S?n Ph?m (s? phát tri?n sau)", "Thông báo",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
