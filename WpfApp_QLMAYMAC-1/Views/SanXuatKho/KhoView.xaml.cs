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

namespace WpfApp_QLMAYMAC_1.Views.SanXuatKho
{
    /// <summary>
    /// Interaction logic for KhoView.xaml
    /// </summary>
    public partial class KhoView : UserControl
    {
        public KhoView()
        {
            InitializeComponent();
        }

        private void BtnChotLo_Click(object sender, RoutedEventArgs e)
        {
            // Logic to finalize the batch
        }

        private void BtnNhapKiemDinh_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button != null)
            {
                var sanPhamChiTiet = button.Tag; // This will be the detailed product object
                // Open the NhapKiemDinhDialog, passing the sanPhamChiTiet object
                var dialog = new NhapKiemDinhDialog(sanPhamChiTiet);
                dialog.Owner = Window.GetWindow(this);
                dialog.ShowDialog();
                // Refresh data after dialog is closed
            }
        }
    }
}
