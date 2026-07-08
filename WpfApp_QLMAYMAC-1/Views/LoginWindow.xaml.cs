using System;
using System.Windows;
using System.Windows.Input;

namespace WpfApp_QLMAYMAC_1.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            TxtTenDangNhap.Focus();
        }

        private void Input_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter) BtnDangNhap_Click(sender, e);
        }

        private async void BtnDangNhap_Click(object sender, RoutedEventArgs e)
        {
            string maNV = TxtTenDangNhap.Text.Trim();
            string matKhau = TxtMatKhau.Password;

            if (string.IsNullOrEmpty(maNV) || string.IsNullOrEmpty(matKhau))
            {
                ShowError("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!");
                return;
            }

            try
            {
                TxtThongBaoLoi.Visibility = Visibility.Collapsed;
                BtnDangNhap.IsEnabled = false;
                TxtDangXuLy.Visibility = Visibility.Visible;

                // TODO: Gọi API kiểm tra đăng nhập tại đây
                await System.Threading.Tasks.Task.Delay(500); // Giả lập chờ mạng

                // Giả lập đăng nhập thành công
                MainWindow main = new MainWindow();
                main.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                ShowError("Đăng nhập thất bại: " + ex.Message);
            }
            finally
            {
                BtnDangNhap.IsEnabled = true;
                TxtDangXuLy.Visibility = Visibility.Collapsed;
            }
        }

        private void ShowError(string message)
        {
            TxtThongBaoLoi.Text = message;
            TxtThongBaoLoi.Visibility = Visibility.Visible;
        }
    }
}