using System;
using System.Windows;
using WpfApp_QLMAYMAC_1.Services;

namespace WpfApp_QLMAYMAC_1.Views.TaiKhoan
{
    /// <summary>
    /// Interaction logic for DoiMatKhauDialog.xaml
    /// </summary>
    public partial class DoiMatKhauDialog : Window
    {
        public DoiMatKhauDialog()
        {
            InitializeComponent();
        }

        private async void BtnLuu_Click(object sender, RoutedEventArgs e)
        {
            if (PwdMatKhauMoi.Password != PwdXacNhanMatKhau.Password)
            {
                MessageBox.Show("M?t kh?u m?i và xác nh?n m?t kh?u không kh?p.", "L?i", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var changePasswordDto = new
            {
                MatKhauCu = PwdMatKhauCu.Password,
                MatKhauMoi = PwdMatKhauMoi.Password
            };

            var response = await ApiClient.Instance.PostAsync<object, object>("auth/doimatkhau", changePasswordDto);
            if (response != null)
            {
                MessageBox.Show("??i m?t kh?u thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                this.DialogResult = true;
                this.Close();
            }
        }

        private void BtnHuy_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
