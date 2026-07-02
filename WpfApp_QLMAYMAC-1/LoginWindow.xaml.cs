// ... existing code ...
using WpfApp_QLMAYMAC_1.Services;

namespace WpfApp_QLMAYMAC_1
{
    // ... existing code ...
    public partial class LoginWindow : Window
    {
        // ... existing code ...
        private async void BtnDangNhap_Click(object sender, RoutedEventArgs e)
        {
            // ... existing code ...
            try
            {
                var loginRequest = new
                {
                    username = TxtUsername.Text,
                    password = PwdPassword.Password
                };

                var response = await ApiClient.Instance.PostAsync<object, LoginResponse>("auth/login", loginRequest);

                if (response != null && !string.IsNullOrEmpty(response.Token))
                {
                    PhienLamViec.Token = response.Token;
                    PhienLamViec.HoTen = response.HoTen;
                    PhienLamViec.VaiTro = response.VaiTro;
                    ApiClient.Instance.UpdateAuthorizationHeader();

                    var mainWindow = new MainWindow();
                    mainWindow.Show();
                    this.Close();
                }
                else
                {
                    HienThiThongBao("Tên ??ng nh?p ho?c m?t kh?u không ?úng.", isError: true);
                }
            }
            // ... existing code ...
        }
        // ... existing code ...
        private class LoginResponse
        {
            public string? Token { get; set; }
            public string? HoTen { get; set; }
            public string? VaiTro { get; set; }
        }
    }
}
