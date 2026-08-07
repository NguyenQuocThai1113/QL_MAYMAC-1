using System;
using System.Windows;
using System.Windows.Controls;
using WpfApp_QLMAYMAC_1.Services; // Thêm using này để dùng ApiClient

namespace WpfApp_QLMAYMAC_1.Views.TaiKhoan
{
    public partial class DoiMatKhauView : UserControl
    {
        // DTO hứng kết quả từ API trả về (khớp với ApiResponse trong Backend)
        public class ApiResponseDTO
        {
            public bool ThanhCong { get; set; }
            public string ThongBao { get; set; } = "";
        }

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

            if (passCu == passMoi)
            {
                ShowError("Mật khẩu mới không được trùng với mật khẩu hiện tại!");
                return;
            }
            if (passMoi.Length != 6 || passCu.Length !=6)
            {
                ShowError("Mật khẩu chỉ được 6 ký tự!");
                return;
            }

            try
            {
                TxtThongBao.Visibility = Visibility.Collapsed;
                BtnXacNhan.IsEnabled = false;
                BtnXacNhan.Content = "⏳ Đang xử lý...";

                // GỌI API ĐỔI MẬT KHẨU XUỐNG SERVER
                var req = new
                {
                    MatKhauCu = passCu,
                    MatKhauMoi = passMoi
                };

                var res = await ApiClient.Instance.PostAsync<object, ApiResponseDTO>("auth/doimatkhau", req);

                if (res != null && res.ThanhCong)
                {
                    MessageBox.Show(
                        "✔ Đổi mật khẩu thành công!\nVui lòng sử dụng mật khẩu mới cho lần đăng nhập tiếp theo.",
                        "Thông báo",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information
                    );

                    // Xóa form sau khi đổi thành công
                    TxtMatKhauCu.Clear();
                    TxtMatKhauMoi.Clear();
                    TxtXacNhanMatKhau.Clear();
                }
                else
                {
                    ShowError(res?.ThongBao ?? "Mật khẩu hiện tại không đúng hoặc đổi mật khẩu thất bại!");
                }
            }
            catch (Exception ex)
            {
                ShowError("Lỗi kết nối: " + ex.Message);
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