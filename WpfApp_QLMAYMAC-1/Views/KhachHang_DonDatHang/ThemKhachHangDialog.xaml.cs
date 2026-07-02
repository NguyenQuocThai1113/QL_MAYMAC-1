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

namespace WpfApp_QLMAYMAC_1.Views.KhachHang_DonDatHang
{
    /// <summary>
    /// Interaction logic for ThemKhachHangDialog.xaml
    /// </summary>
    public partial class ThemKhachHangDialog : Window
    {
        public ThemKhachHangDialog()
        {
            InitializeComponent();
        }

        private void BtnLuu_Click(object sender, RoutedEventArgs e)
        {
            // Logic to save new customer
            this.DialogResult = true;
        }

        private void BtnHuy_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
        }
    }
}
