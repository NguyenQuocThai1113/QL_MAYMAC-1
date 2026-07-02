using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using WpfApp_QLMAYMAC_1.Services;

namespace WpfApp_QLMAYMAC_1.Views.TaiKhoan
{
    /// <summary>
    /// Interaction logic for ThongTinCaNhanView.xaml
    /// </summary>
    public partial class ThongTinCaNhanView : UserControl
    {
        public ThongTinCaNhanView()
        {
            InitializeComponent();
            Loaded += async (s, e) => await LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            var userInfo = await ApiClient.Instance.GetAsync<ThongTinCaNhanDto>("auth/me");
            if (userInfo != null)
            {
                TxtMaNV.Text = userInfo.MaNV;
                TxtHoTen.Text = userInfo.HoTen;
                DpNgaySinh.SelectedDate = userInfo.NgaySinh;
                CboGioiTinh.Text = userInfo.GioiTinh;
                TxtSoDienThoai.Text = userInfo.SoDienThoai;
                TxtEmail.Text = userInfo.Email;
                TxtDiaChi.Text = userInfo.DiaChi;
                TxtBoPhan.Text = userInfo.BoPhan;
                TxtChucVu.Text = userInfo.ChucVu;
            }
        }

        private async void BtnLuu_Click(object sender, RoutedEventArgs e)
        {
            var updateDto = new
            {
                HoTen = TxtHoTen.Text,
                NgaySinh = DpNgaySinh.SelectedDate,
                GioiTinh = (CboGioiTinh.SelectedItem as ComboBoxItem)?.Content.ToString(),
                SoDienThoai = TxtSoDienThoai.Text,
                Email = TxtEmail.Text,
                DiaChi = TxtDiaChi.Text
            };

            var response = await ApiClient.Instance.PutAsync<object, object>("auth/capnhatthongtin", updateDto);
            if (response != null)
            {
                MessageBox.Show("Cập nhật thông tin thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                await LoadDataAsync();
            }
        }

        private void BtnDoiMatKhau_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new DoiMatKhauDialog();
            dialog.Owner = Window.GetWindow(this);
            dialog.ShowDialog();
        }

        private class ThongTinCaNhanDto
        {
            public string? MaNV { get; set; }
            public string? HoTen { get; set; }
            public DateTime? NgaySinh { get; set; }
            public string? GioiTinh { get; set; }
            public string? SoDienThoai { get; set; }
            public string? Email { get; set; }
            public string? DiaChi { get; set; }
            public string? BoPhan { get; set; }
            public string? ChucVu { get; set; }
        }
    }
}
