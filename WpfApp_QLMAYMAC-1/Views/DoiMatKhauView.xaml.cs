using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WpfApp_QLMAYMAC_1.Views
{
    public partial class DoiMatKhauView : UserControl
    {
        public DoiMatKhauView()
        {
            InitializeComponent();
            TxtTenDangNhap.Text = PhienLamViec.TenDangNhap;
        }

        private void BtnDoiMatKhau_Click(object sender, RoutedEventArgs e)
        {
            string matKhauCu      = TxtMatKhauCu.Password;
            string matKhauMoi     = TxtMatKhauMoi.Password;
            string xacNhanMatKhau = TxtXacNhanMatKhau.Password;

            if (string.IsNullOrWhiteSpace(matKhauCu) ||
                string.IsNullOrWhiteSpace(matKhauMoi) ||
                string.IsNullOrWhiteSpace(xacNhanMatKhau))
            {
                HienThiThongBao("Vui lòng nh?p ??y ?? thông tin.", isError: true);
                return;
            }

            if (matKhauMoi.Length < 6)
            {
                HienThiThongBao("M?t kh?u m?i ph?i có ít nh?t 6 ký t?.", isError: true);
                return;
            }

            if (matKhauMoi != xacNhanMatKhau)
            {
                HienThiThongBao("M?t kh?u xác nh?n không kh?p.", isError: true);
                return;
            }

            // TODO: G?i API POST /api/auth/doimatkhau
            HienThiThongBao("Ch?c n?ng ??i m?t kh?u (s? phát tri?n sau)", isError: false);
        }

        private void HienThiThongBao(string thongBao, bool isError)
        {
            TxtThongBao.Text         = thongBao;
            PanelThongBao.Background = isError ? new SolidColorBrush(Color.FromRgb(0xFE, 0xF2, 0xF2))
                                               : new SolidColorBrush(Color.FromRgb(0xF0, 0xFD, 0xF4));
            TxtThongBao.Foreground   = isError ? new SolidColorBrush(Color.FromRgb(0xDC, 0x26, 0x26))
                                               : new SolidColorBrush(Color.FromRgb(0x05, 0x96, 0x69));
            PanelThongBao.Visibility = Visibility.Visible;
        }
    }
}
