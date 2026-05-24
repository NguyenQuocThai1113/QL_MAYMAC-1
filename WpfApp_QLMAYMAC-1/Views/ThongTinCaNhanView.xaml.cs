using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WpfApp_QLMAYMAC_1.Views
{
    public partial class ThongTinCaNhanView : UserControl
    {
        public ThongTinCaNhanView()
        {
            InitializeComponent();
            HienThiThongTinPhien();
        }

        private void HienThiThongTinPhien()
        {
            TxtHoTen.Text    = PhienLamViec.HoTen;
            TxtVaiTro.Text   = $"??? {PhienLamViec.VaiTro}";
            TxtBoPhan.Text   = PhienLamViec.BoPhan;
            // Các tr??ng còn l?i (ChucVu, GioiTinh...) s? load t? API sau
        }

        private void BtnLuuThongTin_Click(object sender, RoutedEventArgs e)
        {
            // TODO: G?i API PUT /api/auth/thongtincanhan
            HienThiThongBao("Chức năng cập nhật thông tin (sẽ phát triển sau)", isError: false);
        }

        private void HienThiThongBao(string thongBao, bool isError)
        {
            TxtThongBao.Text               = thongBao;
            PanelThongBao.Background       = isError ? new SolidColorBrush(Color.FromRgb(0xFE, 0xF2, 0xF2))
                                                      : new SolidColorBrush(Color.FromRgb(0xF0, 0xFD, 0xF4));
            TxtThongBao.Foreground         = isError ? new SolidColorBrush(Color.FromRgb(0xDC, 0x26, 0x26))
                                                      : new SolidColorBrush(Color.FromRgb(0x05, 0x96, 0x69));
            PanelThongBao.Visibility       = Visibility.Visible;
        }
    }
}
