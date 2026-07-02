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

namespace WpfApp_QLMAYMAC_1.Views.GiaoHang
{
    /// <summary>
    /// Interaction logic for GiaoHangView.xaml
    /// </summary>
    public partial class GiaoHangView : UserControl
    {
        public GiaoHangView()
        {
            InitializeComponent();
        }

        private void BtnThem_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new LapPhieuGiaoHangDialog();
            dialog.Owner = Window.GetWindow(this);
            dialog.ShowDialog();
            // Refresh data
        }

        private void BtnCapNhat_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button != null)
            {
                var phieuGiao = button.Tag;
                var dialog = new CapNhatGiaoHangDialog(phieuGiao);
                dialog.Owner = Window.GetWindow(this);
                dialog.ShowDialog();
                // Refresh data
            }
        }
    }
}
