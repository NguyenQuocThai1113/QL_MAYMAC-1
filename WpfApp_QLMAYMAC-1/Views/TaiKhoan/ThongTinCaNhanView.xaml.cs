using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WpfApp_QLMAYMAC_1.Views.TaiKhoan
{
    public partial class ThongTinCaNhanView : UserControl
    {
        public ThongTinCaNhanView()
        {
            InitializeComponent();
            LoadDuLieuMau();
        }

        private void LoadDuLieuMau()
        {
            // Lấy trực tiếp từ PhienLamViec đang đăng nhập
            TxtMaNV.Text = PhienLamViec.TenDangNhap ?? "NV001";
            TxtBoPhan.Text = PhienLamViec.BoPhan ?? "Ban Giám đốc";
            TxtChucVu.Text = PhienLamViec.VaiTro ?? "Giám đốc";
            TxtTrangThai.Text = "Đang làm việc";

            TxtHoTen.Text = PhienLamViec.HoTen ?? "Giám đốc Admin";
            CmbGioiTinh.SelectedIndex = 0; // Nam
            DpNgaySinh.SelectedDate = new DateTime(1990, 1, 1);
            TxtSoDienThoai.Text = "0901234567";
            TxtEmail.Text = "admin@ctymay.com";
            TxtDiaChi.Text = "KCN Tân Bình, TP. Hồ Chí Minh";
        }

        private async void BtnLuu_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtHoTen.Text))
            {
                ShowMessage("Họ tên không được để trống!", isError: true);
                return;
            }

            try
            {
                BtnLuu.IsEnabled = false;
                BtnLuu.Content = "Đang lưu...";

                // TODO: Gọi API cập nhật thông tin cá nhân ở đây
                await System.Threading.Tasks.Task.Delay(500);

                ShowMessage("✔ Cập nhật thông tin thành công!", isError: false);
            }
            catch (Exception ex)
            {
                ShowMessage("Lỗi: " + ex.Message, isError: true);
            }
            finally
            {
                BtnLuu.IsEnabled = true;
                BtnLuu.Content = "Lưu Thay Đổi";
            }
        }

        private void ShowMessage(string msg, bool isError)
        {
            TxtThongBao.Text = msg;
            TxtThongBao.Foreground = isError ? Brushes.Red : Brushes.Green;
        }
    }
}