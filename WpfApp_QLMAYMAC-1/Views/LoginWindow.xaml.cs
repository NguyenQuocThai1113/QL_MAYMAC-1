using System;
using System.Windows;
using System.Windows.Input;
using WpfApp_QLMAYMAC_1.Services;

namespace WpfApp_QLMAYMAC_1.Views
{
    public partial class LoginWindow : Window
    {
        // Class DTO nhận dữ liệu từ API đăng nhập trả về
        public class DangNhapResponseDTO
        {
            public bool ThanhCong { get; set; }
            public string ThongBao { get; set; } = "";
            public string? Token { get; set; }
            public string? TenDangNhap { get; set; }
            public string? HoTen { get; set; }
            public string? VaiTro { get; set; }
            public string? BoPhan { get; set; }
            public string? MaNhanVien { get; set; }
        }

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

                // GỌI API ĐĂNG NHẬP THẬT
                var req = new { TenDangNhap = maNV, MatKhau = matKhau };
                var res = await ApiClient.Instance.PostAsync<object, DangNhapResponseDTO>("auth/dangnhap", req);

                if (res != null && res.ThanhCong)
                {
                    // LƯU VÀO PHIÊN LÀM VIỆC
                    PhienLamViec.Token = res.Token ?? "";
                    PhienLamViec.HoTen = res.HoTen ?? "";
                    PhienLamViec.VaiTro = res.VaiTro ?? "";
                    PhienLamViec.BoPhan = res.BoPhan ?? "";
                    PhienLamViec.MaNhanVien = res.MaNhanVien ?? "";

                    // Cập nhật Token vào Header cho các request sau
                    ApiClient.Instance.UpdateAuthorizationHeader();

                    MainWindow main = new MainWindow();
                    main.Show();
                    this.Close();
                }
                //else
                //{
                //    ShowError(res?.ThongBao ?? "Tên đăng nhập hoặc mật khẩu không đúng!");
                //}
                else
                {
                    // Lấy thông báo từ API (nếu có)
                    string rawApiMessage = res?.ThongBao ?? "";

                    // Kiểm tra xem nguyên nhân có phải do tài khoản bị khoá hay không
                    if (rawApiMessage.ToLower().Contains("khoá") || rawApiMessage.ToLower().Contains("khóa"))
                    {
                        // Hiển thị MessageBox với nội dung tự định nghĩa (Không dùng rawApiMessage để bảo mật)
                        MessageBox.Show("Tài khoản của bạn đã bị khóa hoặc vô hiệu hóa.\n\nVui lòng liên hệ Quản trị viên (Admin) hoặc phòng Nhân sự để được hỗ trợ mở khóa.",
                                        "Tài Khoản Bị Khóa", MessageBoxButton.OK, MessageBoxImage.Warning);

                        // Hiển thị câu lỗi ngắn gọn trên giao diện (giấu API)
                        ShowError("Tài khoản đã bị khóa.");
                    }
                    else
                    {
                        // Với các lỗi khác, quy về một lỗi chung để bảo mật, tránh kỹ thuật dò quét (brute-force) API
                        ShowError("Tên đăng nhập hoặc mật khẩu không đúng!");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError("Lỗi kết nối: " + ex.Message);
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