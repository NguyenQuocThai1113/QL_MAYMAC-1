using System;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp_QLMAYMAC_1.Views.TaiKhoan
{
    public partial class DoiMatKhauView : UserControl
    {
        public DoiMatKhauView()
        {
            InitializeComponent();
        }

        private async void BtnXacNhan_Click(object sender, RoutedEventArgs e)
        {
            string passCu = TxtMatKhauCu.Password;
            string passMoi = TxtMatKhauMoi.Password;
            string xacNhan = TxtXacNhanMatKhau.Password;

            if (string.IsNullOrEmpty(passCu) || string.IsNullOrEmpty(passMoi))
            {
                ShowError("Vui lòng nhập đầy đủ mật khẩu!");
                return;
            }

            if (passMoi.Length < 6)
            {
                ShowError("Mật khẩu mới phải từ 6 ký tự trở lên!");
                return;
            }

            if (passMoi != xacNhan)
            {
                ShowError("Xác nhận mật khẩu mới không khớp!");
                return;
            }

            try
            {
                TxtThongBao.Visibility = Visibility.Collapsed;
                BtnXacNhan.IsEnabled = false;
                BtnXacNhan.Content = "Đang xử lý...";

                // TODO: Gọi API đổi mật khẩu ở đây
                await System.Threading.Tasks.Task.Delay(500);

                MessageBox.Show("Đổi mật khẩu thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);

                // Xóa form sau khi đổi thành công
                TxtMatKhauCu.Clear();
                TxtMatKhauMoi.Clear();
                TxtXacNhanMatKhau.Clear();
            }
            catch (Exception ex)
            {
                ShowError("Lỗi: " + ex.Message);
            }
            finally
            {
                BtnXacNhan.IsEnabled = true;
                BtnXacNhan.Content = "Xác Nhận Đổi";
            }
        }

        private void ShowError(string msg)
        {
            TxtThongBao.Text = msg;
            TxtThongBao.Visibility = Visibility.Visible;
        }
    }
}