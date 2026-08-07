using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using WpfApp_QLMAYMAC_1.Services;

namespace WpfApp_QLMAYMAC_1.Views.TaiKhoan
{
    public partial class ThongTinCaNhanView : UserControl
    {
        // Class DTO khớp 100% với JSON từ GET /api/auth/me trả về
        public class ThongTinCaNhanDTO
        {
            public string MaNv { get; set; } = "";
            public string HoTen { get; set; } = "";
            public byte GioiTinh { get; set; }
            public DateOnly? NgaySinh { get; set; }
            public string? SoDienThoai { get; set; }
            public string? Email { get; set; }
            public string? DiaChi { get; set; }
            public int MaBoPhan { get; set; }
            public string? BoPhan { get; set; }
            public int MaChucVu { get; set; }
            public string? ChucVu { get; set; }
            public byte TrangThaiLamViec { get; set; }
            public string? TrangThai { get; set; }
            public DateTime? NgayTao { get; set; }
            public DateTime? NgayCapNhat { get; set; }
        }

        public class ApiResponseDTO
        {
            public bool ThanhCong { get; set; }
            public string ThongBao { get; set; } = "";
        }

        public ThongTinCaNhanView()
        {
            InitializeComponent();
            this.Loaded += ThongTinCaNhanView_Loaded;
        }

        private async void ThongTinCaNhanView_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadDuLieuThucTe();
        }

        private async Task LoadDuLieuThucTe()
        {
            try
            {
                // GỌI API GET /api/auth/me
                var data = await ApiClient.Instance.GetAsync<ThongTinCaNhanDTO>("auth/me");
                if (data != null)
                {
                    // NẠP VÀO CÁC Ô KHÔNG ĐƯỢC SỬA (CỐ ĐỊNH)
                    TxtMaNV.Text = data.MaNv;
                    TxtBoPhan.Text = data.BoPhan ?? "Chưa phân công";
                    TxtChucVu.Text = data.ChucVu ?? "Chưa phân công";
                    TxtTrangThai.Text = data.TrangThai ?? "Đang làm việc";

                    // NẠP VÀO CÁC Ô ĐƯỢC PHÉP CHỈNH SỬA
                    TxtHoTen.Text = data.HoTen;
                    CmbGioiTinh.SelectedIndex = (data.GioiTinh == 0) ? 0 : 1; // 0: Nam, 1: Nữ

                    // Parse Ngày sinh từ DateOnly
                    if (data.NgaySinh.HasValue)
                    {
                        DpNgaySinh.SelectedDate = data.NgaySinh.Value.ToDateTime(TimeOnly.MinValue);
                    }

                    TxtSoDienThoai.Text = data.SoDienThoai ?? "";
                    TxtEmail.Text = data.Email ?? "";
                    TxtDiaChi.Text = data.DiaChi ?? "";
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Lỗi tải dữ liệu: " + ex.Message, isError: true);
            }
        }

        private async void BtnLuu_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtHoTen.Text))
            {
                ShowMessage("Họ tên không được để trống!", isError: true);
                return;
            }

            // 1. Kiểm tra Số điện thoại (Bắt buộc 10 số, bắt đầu bằng 0, đầu số VN hợp lệ)
            if (!string.IsNullOrWhiteSpace(TxtSoDienThoai.Text))
            {
                string sdt = TxtSoDienThoai.Text.Trim();
                if (!System.Text.RegularExpressions.Regex.IsMatch(sdt, @"^0[0-9]{9}$"))
                {
                    ShowMessage("Số điện thoại không hợp lệ (Phải là 10 số và bắt đầu bằng số 0)!", true);
                    return;
                }
            }

            // 2. Kiểm tra Email (Đúng định dạng abc@xyz.com)
            if (!string.IsNullOrWhiteSpace(TxtEmail.Text))
            {
                string email = TxtEmail.Text.Trim();
                if (!System.Text.RegularExpressions.Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                {
                    ShowMessage("Email không đúng định dạng!", true);
                    return;
                }
            }

            // 3. Kiểm tra Ngày sinh (Phải đủ 18 tuổi)
            if (DpNgaySinh.SelectedDate.HasValue)
            {
                DateTime ngaySinh = DpNgaySinh.SelectedDate.Value;
                int tuoi = DateTime.Now.Year - ngaySinh.Year;

                // Trừ đi 1 tuổi nếu chưa tới ngày sinh nhật trong năm nay
                if (ngaySinh.Date > DateTime.Now.Date.AddYears(-tuoi)) tuoi--;

                if (tuoi < 18)
                {
                    ShowMessage("Nhân viên phải từ đủ 18 tuổi trở lên theo quy định!", true);
                    return;
                }
            }

            try
            {
                BtnLuu.IsEnabled = false;
                BtnLuu.Content = "Đang lưu...";

                // Chuyển DateTime? sang DateOnly? nếu có giá trị
                DateOnly? ngaySinh = null;
                if (DpNgaySinh.SelectedDate.HasValue)
                {
                    var dt = DpNgaySinh.SelectedDate.Value;
                    ngaySinh = DateOnly.FromDateTime(dt);
                }

                // GỬI REQUEST CẬP NHẬT LÊN API PUT /api/auth/capnhatthongtin
                var req = new
                {
                    HoTen = TxtHoTen.Text.Trim(),
                    GioiTinh = (byte)(CmbGioiTinh.SelectedIndex == 0 ? 0 : 1),
                    NgaySinh = ngaySinh,
                    SoDienThoai = TxtSoDienThoai.Text.Trim(),
                    Email = TxtEmail.Text.Trim(),
                    DiaChi = TxtDiaChi.Text.Trim()
                };

                var res = await ApiClient.Instance.PutAsync<object, ApiResponseDTO>("auth/capnhatthongtin", req);
                if (res != null && res.ThanhCong)
                {
                    ShowMessage("✔ Cập nhật thông tin cá nhân thành công!", isError: false);
                    // Đồng bộ lại Tên mới vào phiên làm việc
                    PhienLamViec.HoTen = TxtHoTen.Text.Trim();
                }
                else
                {
                    ShowMessage(res?.ThongBao ?? "Cập nhật thất bại!", isError: true);
                }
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