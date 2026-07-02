using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    /// Interaction logic for TaoDonDatHangDialog.xaml
    /// </summary>
    public partial class TaoDonDatHangDialog : Window
    {
        // Replace 'object' with your actual product detail class
        private ObservableCollection<object> sanPhamDaThem = new ObservableCollection<object>();

        public TaoDonDatHangDialog()
        {
            InitializeComponent();
            DgSanPhamDaThem.ItemsSource = sanPhamDaThem;
        }

        private void BtnThemSanPham_Click(object sender, RoutedEventArgs e)
        {
            // Logic to add selected product to the list
            // var selectedProduct = CboSanPhamChiTiet.SelectedItem;
            // var quantity = int.Parse(TxtSoLuong.Text);
            // sanPhamDaThem.Add(new { ... });
        }

        private void BtnXoaSanPham_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button != null)
            {
                var productToRemove = button.Tag;
                sanPhamDaThem.Remove(productToRemove);
            }
        }

        private void BtnLuu_Click(object sender, RoutedEventArgs e)
        {
            // Logic to save the new order
            this.DialogResult = true;
        }

        private void BtnHuy_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
        }
    }
}
