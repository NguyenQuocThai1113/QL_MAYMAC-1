using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp_QLMAYMAC_1.Views.KhachHang_DonDatHang
{
    /// <summary>
    /// Interaction logic for DonDatHangView.xaml
    /// </summary>
    public partial class DonDatHangView : UserControl
    {
        public DonDatHangView()
        {
            InitializeComponent();
        }

        private void BtnThem_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new TaoDonDatHangDialog();
            dialog.Owner = Window.GetWindow(this);
            dialog.ShowDialog();
            // Refresh data
        }

        private void BtnDuyet_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button != null)
            {
                var donDatHang = button.Tag;
                // Logic to approve order
            }
        }

        private void BtnHuy_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button != null)
            {
                var donDatHang = button.Tag;
                // Logic to cancel order
            }
        }
    }
}
