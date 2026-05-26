using System.Windows;

namespace WpfApp_QLMAYMAC_1.Views.TaiKhoan
{
    public partial class NhapMatKhauDialog : Window
    {
        public string MatKhauMoi { get; private set; } = "";

        public NhapMatKhauDialog(string tieuDe)
        {
            InitializeComponent();
            TxtTieuDe.Text = tieuDe;
            Title = tieuDe;
        }

        private void BtnXacNhan_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(PbxMatKhau.Password))
            {
                HienThiLoi("M?t kh?u không ???c ?? tr?ng.");
                return;
            }
            if (PbxMatKhau.Password.Length < 6)
            {
                HienThiLoi("M?t kh?u ph?i có ít nh?t 6 ký t?.");
                return;
            }
            if (PbxMatKhau.Password != PbxXacNhan.Password)
            {
                HienThiLoi("M?t kh?u xác nh?n không kh?p.");
                return;
            }

            MatKhauMoi  = PbxMatKhau.Password;
            DialogResult = true;
        }

        private void BtnHuy_Click(object sender, RoutedEventArgs e) => DialogResult = false;

        private void HienThiLoi(string msg)
        {
            TxtLoi.Text = msg;
            PanelLoi.Visibility = Visibility.Visible;
        }
    }
}
