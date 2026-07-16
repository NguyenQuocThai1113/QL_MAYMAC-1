using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using WpfApp_QLMAYMAC_1.Services;

namespace WpfApp_QLMAYMAC_1.Views.NguoiDaiDien
{
    public partial class NguoiDaiDienView : UserControl
    {
        // --- DTOs KHỚP VỚI API ---
        public class NguoiDaiDienDTO
        {
            public int MaNguoiDaiDien { get; set; }
            public int MaKh { get; set; } // Khớp với API
            public string TenKhachHang { get; set; } // Khớp với API
            public string TenNguoiDaiDien { get; set; }

        }

        public class KhachHangDTO
        {
            public int MaKh { get; set; }
            public string TenKh { get; set; }
        }

        public class ApiResponseDTO
        {
            public bool ThanhCong { get; set; }
            public string ThongBao { get; set; }
        }
        public class ApiResponseDTO<T>
        {
            public bool ThanhCong { get; set; }
            public string ThongBao { get; set; }
            public T Data { get; set; } // Thuộc tính này sẽ hứng cái ruột danh sách từ API
        }

        private int _selectedId = 0; // ID của người đại diện đang được chọn
        private bool _coQuyenThaoTac = false;

        public NguoiDaiDienView()
        {
            InitializeComponent();
            this.Loaded += View_Loaded;
        }

        private async void View_Loaded(object sender, RoutedEventArgs e)
        {
            PhanQuyenGiaoDien();
            await LoadKhachHangComboBox();
            await LoadDanhSach();
        }

        // Theo nghiệp vụ: Admin + "Bán hàng - Quản lý" được Thêm/Sửa/Xóa.
        // "Giao hàng - Quản lý" chỉ Xem + Tìm (ẩn nút Thêm/Sửa/Xóa và các control nhập liệu).
        private void PhanQuyenGiaoDien()
        {
            bool laAdmin = PhienLamViec.VaiTro == "Admin - Admin" || PhienLamViec.MaNhanVien == "NV001";
            bool laQuanLyBanHang = PhienLamViec.VaiTro == "Bán hàng - Quản lý" || laAdmin;
            _coQuyenThaoTac = laQuanLyBanHang;

            CmbKhachHang.IsEnabled = _coQuyenThaoTac;
            txtTen.IsEnabled = _coQuyenThaoTac;
            PanelNutThaoTac.Visibility = _coQuyenThaoTac ? Visibility.Visible : Visibility.Collapsed;
            btnXoa.Visibility = _coQuyenThaoTac ? Visibility.Visible : Visibility.Collapsed;
        }

        private async Task LoadKhachHangComboBox()
        {
            try
            {
                var response = await ApiClient.Instance.GetAsync<ApiResponseDTO<List<KhachHangDTO>>>("khachhang");

                if (response != null && response.ThanhCong && response.Data != null)
                {
                    CmbKhachHang.ItemsSource = response.Data; // Lấy ruột Data gán vào
                    CmbKhachHang.DisplayMemberPath = "TenKh";
                    CmbKhachHang.SelectedValuePath = "MaKh";
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Lỗi tải danh sách khách hàng: " + ex.Message, true);
            }
        }

        private async Task LoadDanhSach(string tuKhoa = null)
        {
            try
            {
                string endpoint = "nguoidaidien";
                if (!string.IsNullOrWhiteSpace(tuKhoa))
                {
                    endpoint += $"?tuKhoa={Uri.EscapeDataString(tuKhoa)}";
                }

                var response = await ApiClient.Instance.GetAsync<ApiResponseDTO<List<NguoiDaiDienDTO>>>(endpoint);

                if (response != null && response.ThanhCong && response.Data != null)
                {
                    dgNguoiDaiDien.ItemsSource = response.Data; // Lấy ruột Data gán vào lưới
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Lỗi tải danh sách người đại diện: " + ex.Message, true);
            }
        }

        private void DgNguoiDaiDien_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgNguoiDaiDien.SelectedItem is NguoiDaiDienDTO item)
            {
                _selectedId = item.MaNguoiDaiDien;
                txtTen.Text = item.TenNguoiDaiDien;
                CmbKhachHang.SelectedValue = item.MaKh;

                btnSua.IsEnabled = _coQuyenThaoTac;
                btnXoa.IsEnabled = _coQuyenThaoTac;
                ShowMessage($"Đang chọn: {item.TenNguoiDaiDien}", false);
            }
        }

        private void BtnLamMoi_Click(object sender, RoutedEventArgs e)
        {
            LamMoiForm();
            txtTimKiem.Clear();
            LoadDanhSach();
        }

        private async void BtnTimKiem_Click(object sender, RoutedEventArgs e)
        {
            await LoadDanhSach(txtTimKiem.Text.Trim());
        }

        private void TxtTimKiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                BtnTimKiem_Click(sender, e);
            }
        }

        private void LamMoiForm()
        {
            _selectedId = 0;
            txtTen.Clear();
            CmbKhachHang.SelectedIndex = -1;
            dgNguoiDaiDien.SelectedItem = null;

            btnSua.IsEnabled = false;
            btnXoa.IsEnabled = false;
            btnThem.IsEnabled = _coQuyenThaoTac;
            ShowMessage("Sẵn sàng để thêm mới.", false);
        }

        private async void BtnThem_Click(object sender, RoutedEventArgs e)
        {
            if (!_coQuyenThaoTac) { ShowMessage("Bạn không có quyền thực hiện thao tác này!", true); return; }
            if (!ValidateInput()) return;

            var request = new
            {
                TenNguoiDaiDien = txtTen.Text.Trim(),
                MaKh = (int)CmbKhachHang.SelectedValue // Phải dùng MaKh
            };
            try
            {
                var response = await ApiClient.Instance.PostAsync<object, ApiResponseDTO>("nguoidaidien", request);
                if (response != null && response.ThanhCong)
                {
                    ShowMessage("✔ Thêm người đại diện thành công!", false);
                    LamMoiForm();
                    await LoadDanhSach();
                }
                else
                {
                    ShowMessage(response?.ThongBao ?? "Thêm mới thất bại.", true);
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Lỗi: {ex.Message}", true);
            }
        }

        private async void BtnSua_Click(object sender, RoutedEventArgs e)
        {
            if (!_coQuyenThaoTac || _selectedId == 0 || !ValidateInput()) return;

            var request = new
            {
                TenNguoiDaiDien = txtTen.Text.Trim(),
                MaKh = (int)CmbKhachHang.SelectedValue // Phải dùng MaKh
            };

            try
            {
                var response = await ApiClient.Instance.PutAsync<object, ApiResponseDTO>($"nguoidaidien/{_selectedId}", request);
                if (response != null && response.ThanhCong)
                {
                    ShowMessage("✔ Cập nhật thành công!", false);
                    await LoadDanhSach();
                }
                else
                {
                    ShowMessage(response?.ThongBao ?? "Cập nhật thất bại.", true);
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Lỗi: {ex.Message}", true);
            }
        }

        private async void BtnXoa_Click(object sender, RoutedEventArgs e)
        {
            if (!_coQuyenThaoTac || _selectedId == 0) return;

            var confirm = MessageBox.Show($"Bạn có chắc muốn xóa người đại diện này?", "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (confirm == MessageBoxResult.Yes)
            {
                try
                {
                    var success = await ApiClient.Instance.DeleteAsync($"nguoidaidien/{_selectedId}");
                    if (success)
                    {
                        ShowMessage("✔ Xóa thành công!", false);
                        LamMoiForm();
                        await LoadDanhSach();
                    }
                    // ApiClient.DeleteAsync đã tự xử lý trường hợp thất bại và hiển thị MessageBox
                }
                catch (Exception ex)
                {
                    ShowMessage($"Lỗi: {ex.Message}", true);
                }
            }
        }

        private bool ValidateInput()
        {
            if (CmbKhachHang.SelectedValue == null)
            {
                ShowMessage("Chưa chọn khách hàng!", true);
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtTen.Text))
            {
                ShowMessage("Chưa nhập tên người đại diện!", true);
                return false;
            }
            return true;
        }

        private void ShowMessage(string message, bool isError)
        {
            txtThongBao.Text = message;
            txtThongBao.Foreground = isError ? Brushes.Red : Brushes.Green;
            txtThongBao.Visibility = Visibility.Visible;
        }
    }
}