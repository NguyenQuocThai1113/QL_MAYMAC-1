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
    /// Interaction logic for PhieuNhapXuatKhoView.xaml
    /// </summary>
    public partial class PhieuNhapXuatKhoView : UserControl
    {
        public PhieuNhapXuatKhoView()
        {
            InitializeComponent();
        }

        private void BtnLapPhieuNhap_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new LapPhieuNhapKhoDialog();
            dialog.Owner = Window.GetWindow(this);
            dialog.ShowDialog();
            // Refresh data
        }

        private void BtnLapPhieuXuat_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new LapPhieuXuatKhoDialog();
            dialog.Owner = Window.GetWindow(this);
            dialog.ShowDialog();
            // Refresh data
        }

        private void BtnHuyPhieuXuat_Click(object sender, RoutedEventArgs e)
        {
            // Logic to cancel selected export slip
        }
    }
}
