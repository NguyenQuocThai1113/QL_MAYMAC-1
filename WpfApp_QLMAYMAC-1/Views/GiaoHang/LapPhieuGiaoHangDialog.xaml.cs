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
using System.Windows.Shapes;

namespace WpfApp_QLMAYMAC_1.Views.GiaoHang
{
    /// <summary>
    /// Interaction logic for LapPhieuGiaoHangDialog.xaml
    /// </summary>
    public partial class LapPhieuGiaoHangDialog : Window
    {
        public LapPhieuGiaoHangDialog()
        {
            InitializeComponent();
        }

        private void CboDonDatHang_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Logic to filter CboPhieuXuatKho based on selected order
        }

        private void BtnLuu_Click(object sender, RoutedEventArgs e)
        {
            // Logic to save new delivery note
            this.DialogResult = true;
        }

        private void BtnHuy_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
        }
    }
}
