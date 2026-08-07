using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using WpfApp_QLMAYMAC_1.Services;

namespace WpfApp_QLMAYMAC_1.Views.NhanVien
{
    public partial class NhanVienView : UserControl
    {
        // --- CÁC CLASS DTO KHỚP VỚI BACKEND ---
        public class NhanVienDTO
        {
            public string MaNv { get; set; } = "";
            public string HoTen { get; set; } = "";
            public string GioiTinh { get; set; } = "";
            public string? SoDienThoai { get; set; }
            public string? Email { get; set; }
            public string? DiaChi { get; set; }
            public string BoPhan { get; set; } = "";
            public string ChucVu { get; set; } = "";
            public string TrangThaiNV { get; set; } = "";
            public string TenDangNhap { get; set; } = "";
            public string TrangThaiTK { get; set; } = "";
        }

        public class ChiTietNhanVienDTO
        {
            public string MaNv { get; set; } = "";
            public string HoTen { get; set; } = "";
            public DateOnly? NgaySinh { get; set; }
            public string GioiTinh { get; set; } = "";
            public string? SoDienThoai { get; set; }
            public string? Email { get; set; }
            public string? DiaChi { get; set; }
            public DateTime NgayTao { get; set; }
            public DateTime NgayCapNhat { get; set; }
            public int MaBoPhan { get; set; }
            public string BoPhan { get; set; } = "";
            public int MaChucVu { get; set; }
            public string ChucVu { get; set; } = "";
            public string TrangThaiNV { get; set; } = "";
            public byte TrangThai { get; set; }
            public string? MậtKhau { get; set; }
            public TaiKhoanInfo? TaiKhoan { get; set; }
        }

        public class TaiKhoanInfo
        {
            public string MaNv { get; set; } = "";
            public string TenDangNhap { get; set; } = "";
            public string TrangThaiTK { get; set; } = "";
        }

        public class ApiResponseDTO
        {
            public bool ThanhCong { get; set; }
            public string ThongBao { get; set; } = "";
        }

        public class ItemCombo { public int Ma { get; set; } public string Ten { get; set; } = ""; }

        private string _selectedMaNV = "";
        private string _currentTrangThaiTK = "";

        public NhanVienView()
        {
            InitializeComponent();
            LoadComboBoxData();
            this.Loaded += (s, e) => LoadDanhSach();
        }

        private void LoadComboBoxData()
        {
            // Danh sách Bộ phận khớp 100% với bảng BoPhan trong SQL
            CmbBoPhan.ItemsSource = new List<ItemCombo>
            {
                new ItemCombo { Ma = 1, Ten = "Ban Giám đốc" },
                new ItemCombo { Ma = 2, Ten = "Bán hàng" },
                new ItemCombo { Ma = 3, Ten = "Sản xuất" },
                new ItemCombo { Ma = 4, Ten = "Kiểm định Chất lượng" },
                new ItemCombo { Ma = 5, Ten = "Kho" },
                new ItemCombo { Ma = 6, Ten = "Giao hàng" },
                new ItemCombo { Ma = 7, Ten = "Chưa phân công" }
            };

            // Danh sách Chức vụ khớp 100% với bảng ChucVu trong SQL
            CmbChucVu.ItemsSource = new List<ItemCombo>
            {
                new ItemCombo { Ma = 1, Ten = "Giám đốc" },
                new ItemCombo { Ma = 2, Ten = "Quản lý" },
                new ItemCombo { Ma = 3, Ten = "Nhân viên" },
                new ItemCombo { Ma = 4, Ten = "Chưa phân công" }
            };
        }

        private async void LoadDanhSach(string? tuKhoa = null)
        {
            try
            {
                string endpoint = "nhanvien";
                if (!string.IsNullOrWhiteSpace(tuKhoa))
                    endpoint += $"?tuKhoa={Uri.EscapeDataString(tuKhoa)}";

                var list = await ApiClient.Instance.GetAsync<List<NhanVienDTO>>(endpoint);
                DgNhanVien.ItemsSource = list;
            }
            catch (Exception ex)
            {
                ShowMessage("Lỗi tải danh sách: " + ex.Message, true);
            }
        }

        // --- TÌM KIẾM & LÀM MỚI ---
        private void BtnTimKiem_Click(object sender, RoutedEventArgs e) => LoadDanhSach(TxtTimKiem.Text.Trim());
        private void TxtTimKiem_KeyDown(object sender, KeyEventArgs e) { if (e.Key == Key.Enter) BtnTimKiem_Click(sender, e); }
        private void BtnLamMoi_Click(object sender, RoutedEventArgs e)
        {
            TxtTimKiem.Clear();
            LoadDanhSach();
            LamTrongForm();
        }

        // --- CHỌN 1 DÒNG TRÊN BẢNG HIỆN CHI TIẾT ---
        private async void DgNhanVien_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DgNhanVien.SelectedItem is NhanVienDTO row)
            {
                _selectedMaNV = row.MaNv;
                PanelThaoTacTaiKhoan.IsEnabled = true;

                var chiTiet = await ApiClient.Instance.GetAsync<ChiTietNhanVienDTO>($"nhanvien/{_selectedMaNV}");
                if (chiTiet != null)
                {
                    TxtMaNV.Text = chiTiet.MaNv;
                    TxtHoTen.Text = chiTiet.HoTen;
                    CmbGioiTinh.SelectedIndex = chiTiet.GioiTinh == "Nam" ? 0 : 1;

                    // Parse ngày sinh từ DateOnly?
                    if (chiTiet.NgaySinh.HasValue)
                    {
                        DpNgaySinh.SelectedDate = chiTiet.NgaySinh.Value.ToDateTime(TimeOnly.MinValue);
                    }
                    else
                    {
                        DpNgaySinh.SelectedDate = null;
                    }

                    TxtSoDienThoai.Text = chiTiet.SoDienThoai ?? "";
                    TxtEmail.Text = chiTiet.Email ?? "";
                    TxtDiaChi.Text = chiTiet.DiaChi ?? "";

                    CmbBoPhan.SelectedValue = chiTiet.MaBoPhan;
                    CmbChucVu.SelectedValue = chiTiet.MaChucVu;
                    
                    // Trạng thái làm việc: 1 = Đang làm việc, 3 = Đã nghỉ việc
                    CmbTrangThaiLamViec.SelectedIndex = chiTiet.TrangThai == 1 ? 0 : 1;

                    _currentTrangThaiTK = chiTiet.TaiKhoan?.TrangThaiTK ?? "Bị khoá";
                    BtnKhoaTK.Content = _currentTrangThaiTK == "Hoạt động" ? "🔒 Khóa Tài Khoản" : "🔓 Mở Khóa TK";

                    ShowMessage($"Đang chọn: {chiTiet.HoTen} ({chiTiet.MaNv})", false);
                }
            }
        }

        // --- LÀM TRỐNG FORM ĐỂ THÊM MỚI ---
        private void BtnThemMoi_Click(object sender, RoutedEventArgs e) => LamTrongForm();

        private void LamTrongForm()
        {
            DgNhanVien.SelectedItem = null;
            _selectedMaNV = "";
            TxtMaNV.Text = "--- Thêm mới sẽ tự sinh ---";
            TxtHoTen.Clear();
            TxtSoDienThoai.Clear();
            TxtEmail.Clear();
            TxtDiaChi.Clear();
            DpNgaySinh.SelectedDate = null;
            CmbGioiTinh.SelectedIndex = 0;
            CmbBoPhan.SelectedIndex = 6; // Chưa phân công
            CmbChucVu.SelectedIndex = 3; // Chưa phân công
            CmbTrangThaiLamViec.SelectedIndex = 0; // Đang làm việc
            PanelThaoTacTaiKhoan.IsEnabled = false;
            ShowMessage("Hãy nhập thông tin và nhấn Lưu Dữ Liệu để tạo mới.", false);
        }

        // --- LƯU (THÊM MỚI HOẶC CẬP NHẬT) ---
        private async void BtnLuu_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtHoTen.Text))
            {
                ShowMessage("Họ tên không được để trống!", true);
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
                BtnLuu.Content = "⏳ Đang lưu...";

                if (string.IsNullOrEmpty(_selectedMaNV))
                {
                    // THÊM MỚI (POST /api/nhanvien)
                    // Chuyển DateTime? sang DateOnly? nếu có giá trị
                    DateOnly? ngaySinh = null;
                    if (DpNgaySinh.SelectedDate.HasValue)
                    {
                        var dt = DpNgaySinh.SelectedDate.Value;
                        ngaySinh = DateOnly.FromDateTime(dt);
                    }

                    var createReq = new
                    {
                        HoTen = TxtHoTen.Text.Trim(),
                        NgaySinh = ngaySinh,
                        GioiTinh = (byte)(CmbGioiTinh.SelectedIndex == 0 ? 0 : 1),
                        SoDienThoai = TxtSoDienThoai.Text.Trim(),
                        Email = TxtEmail.Text.Trim(),
                        DiaChi = TxtDiaChi.Text.Trim(),
                        MaBoPhan = CmbBoPhan.SelectedValue ?? 7,
                        MaChucVu = CmbChucVu.SelectedValue ?? 4,
                        MatKhauTamThoi = "123456" // Mặc định theo nghiệp vụ
                    };

                    var res = await ApiClient.Instance.PostAsync<object, ApiResponseDTO>("nhanvien", createReq);
                    if (res != null && res.ThanhCong)
                    {
                        ShowMessage("✔ Thêm nhân viên mới thành công (Mật khẩu mặc định: 123456)!", false);
                        LoadDanhSach();
                        LamTrongForm();
                    }
                    else ShowMessage(res?.ThongBao ?? "Thêm thất bại!", true);
                }
                else
                {
                    // CẬP NHẬT (PUT /api/nhanvien/{id}/thongtin)
                    bool isWorking = CmbTrangThaiLamViec.SelectedIndex == 0;
                    
                    // Chuyển DateTime? sang DateOnly? nếu có giá trị
                    DateOnly? ngaySinh = null;
                    if (DpNgaySinh.SelectedDate.HasValue)
                    {
                        var dt = DpNgaySinh.SelectedDate.Value;
                        ngaySinh = DateOnly.FromDateTime(dt);
                    }

                    var updateReq = new
                    {
                        HoTen = TxtHoTen.Text.Trim(),
                        GioiTinh = (byte)(CmbGioiTinh.SelectedIndex == 0 ? 0 : 1),
                        NgaySinh = ngaySinh,
                        SoDienThoai = TxtSoDienThoai.Text.Trim(),
                        Email = TxtEmail.Text.Trim(),
                        DiaChi = TxtDiaChi.Text.Trim(),
                        MaBoPhan = CmbBoPhan.SelectedValue ?? 7,
                        MaChucVu = CmbChucVu.SelectedValue ?? 4,
                        TrangThai = isWorking
                    };

                    var res = await ApiClient.Instance.PutAsync<object, ApiResponseDTO>($"nhanvien/{_selectedMaNV}/thongtin", updateReq);
                    if (res != null && res.ThanhCong)
                    {
                        ShowMessage("✔ Cập nhật thông tin nhân viên thành công!", false);
                        LoadDanhSach();
                    }
                    else ShowMessage(res?.ThongBao ?? "Cập nhật thất bại!", true);
                }
            }
            catch (Exception ex) { ShowMessage("Lỗi: " + ex.Message, true); }
            finally { BtnLuu.IsEnabled = true; BtnLuu.Content = "💾 Lưu Dữ Liệu"; }
        }

        // --- KHÓA / MỞ KHÓA TÀI KHOẢN ---
        private async void BtnKhoaMoKhoa_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_selectedMaNV)) return;
            byte trangThaiMoi = (byte)(_currentTrangThaiTK == "Hoạt động" ? 0 : 1); // 0: Khóa, 1: Mở

            var res = await ApiClient.Instance.PutAsync<object, ApiResponseDTO>($"nhanvien/{_selectedMaNV}/trangthai-taikhoan", new { TrangThaiMoi = trangThaiMoi });
            if (res != null && res.ThanhCong)
            {
                ShowMessage(res.ThongBao, false);
                _currentTrangThaiTK = trangThaiMoi == 1 ? "Hoạt động" : "Bị khoá";
                BtnKhoaTK.Content = _currentTrangThaiTK == "Hoạt động" ? "🔒 Khóa Tài Khoản" : "🔓 Mở Khóa TK";
                LoadDanhSach();
            }
            else ShowMessage(res?.ThongBao ?? "Thao tác thất bại!", true);
        }

        // --- RESET MẬT KHẨU VỀ 123456 ---
        private async void BtnResetPass_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_selectedMaNV)) return;
            if (MessageBox.Show($"Bạn có chắc muốn khôi phục mật khẩu của {_selectedMaNV} về '123456'?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                var res = await ApiClient.Instance.PostAsync<object, ApiResponseDTO>($"nhanvien/{_selectedMaNV}/reset-password", new { });
                if (res != null && res.ThanhCong) ShowMessage("✔ " + res.ThongBao, false);
                else ShowMessage(res?.ThongBao ?? "Reset thất bại!", true);
            }
        }

        // --- XOÁ NHÂN VIÊN ---
        private async void BtnXoa_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_selectedMaNV)) return;
            var confirm = MessageBox.Show($"⚠️ CẢNH BÁO: Xóa nhân viên {_selectedMaNV}?\n\nLưu ý: Hệ thống chỉ cho phép xóa nếu nhân viên đã 'Nghỉ việc', tài khoản đã 'Bị khóa' và không dính ràng buộc đơn hàng/chứng từ.", "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (confirm == MessageBoxResult.Yes)
            {
                var success = await ApiClient.Instance.DeleteAsync($"nhanvien/{_selectedMaNV}");
                if (success)
                {
                    ShowMessage($"✔ Đã xóa nhân viên {_selectedMaNV} khỏi hệ thống!", false);
                    LoadDanhSach();
                    LamTrongForm();
                }
            }
        }

        private void ShowMessage(string msg, bool isError)
        {
            TxtThongBao.Text = msg;
            TxtThongBao.Foreground = isError ? Brushes.Red : Brushes.Green;
        }
    }
}