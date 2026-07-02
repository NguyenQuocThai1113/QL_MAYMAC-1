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

namespace WpfApp_QLMAYMAC_1.Views.SanXuatKho
{
    /// <summary>
    /// Interaction logic for NhapKiemDinhDialog.xaml
    /// </summary>
    public partial class NhapKiemDinhDialog : Window
    {
        public NhapKiemDinhDialog(object sanPhamChiTiet)
        {
            InitializeComponent();
            // Use the sanPhamChiTiet object to populate the fields
            // For example: TxtTenSPCT.Text = sanPhamChiTiet.TenSPCT;
        }

        private void BtnLuu_Click(object sender, RoutedEventArgs e)
        {
            // Logic to save the quality control results
            this.DialogResult = true;
        }

        private void BtnHuy_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
        }
    }
}
