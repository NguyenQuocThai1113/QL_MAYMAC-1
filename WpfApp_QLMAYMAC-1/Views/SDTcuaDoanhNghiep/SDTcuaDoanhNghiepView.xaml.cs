using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using WpfApp_QLMAYMAC_1.Services;

namespace WpfApp_QLMAYMAC_1.Views.SDTcuaDoanhNghiep
{
    /// <summary>
    /// Interaction logic for SDTcuaDoanhNghiepView.xaml
    /// </summary>
    public partial class SDTcuaDoanhNghiepView : UserControl
    {
        // --- DTOs KHỚP VỚI API ---
        public class SDTDTO
        {
            public int MaSoDienThoai { get; set; } // Khớp với API
            public string SoDienThoai { get; set; }
            public int MaKh { get; set; } // Khớp với API
            public string TenKhachHang { get; set; } // Khớp với API
        }

        public class KhachHangDTO
        {
            public int MaKh { get; set; } // Sửa cho giống CSDL
            public string TenKh { get; set; } // Sửa cho giống CSDL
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
            public T Data { get; set; }
        }

        private int _selectedId = 0; // ID của SĐT đang được chọn
        private bool _coQuyenThaoTac = false;

        public SDTcuaDoanhNghiepView()
        {
            InitializeComponent();
            this.Loaded += View_Loaded;
        }

        private async void View_Loaded(object sender, RoutedEventArgs e)
        {
            PhanQuyenGiaoDien();
            await LoadKhachHangComboBox();
            await LoadDanhSach();
            LamMoiForm();
        }

        // Theo nghiệp vụ: Admin + "Bán hàng - Quản lý" được Thêm/Sửa/Xóa.
        // "Giao hàng - Quản lý" chỉ Xem + Tìm (ẩn nút Thêm/Sửa/Xóa và các control nhập liệu).
        private void PhanQuyenGiaoDien()
        {
            bool laAdmin = PhienLamViec.VaiTro == "Admin - Admin" || PhienLamViec.MaNhanVien == "NV001";
            bool laQuanLyBanHang = PhienLamViec.VaiTro == "Bán hàng - Quản lý" || laAdmin;
            _coQuyenThaoTac = laQuanLyBanHang;

            CmbKhachHang.IsEnabled = _coQuyenThaoTac;
            txtSoDienThoai.IsEnabled = _coQuyenThaoTac;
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
                    CmbKhachHang.ItemsSource = response.Data;
                    CmbKhachHang.DisplayMemberPath = "TenKh"; // Phải sửa lại cho khớp với API Khách hàng
                    CmbKhachHang.SelectedValuePath = "MaKh";  // Phải sửa lại cho khớp với API Khách hàng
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
                string endpoint = "sodienthoai"; // Sửa lại path nếu Controller đặt là sodienthoai
                if (!string.IsNullOrWhiteSpace(tuKhoa))
                {
                    endpoint += $"?tuKhoa={Uri.EscapeDataString(tuKhoa)}";
                }
                var response = await ApiClient.Instance.GetAsync<ApiResponseDTO<List<SDTDTO>>>(endpoint);
                if (response != null && response.ThanhCong && response.Data != null)
                {
                    dgSDT.ItemsSource = response.Data;
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Lỗi tải danh sách SĐT: " + ex.Message, true);
            }
        }

        private void DgSDT_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgSDT.SelectedItem is SDTDTO item)
            {
                _selectedId = item.MaSoDienThoai;
                txtSoDienThoai.Text = item.SoDienThoai;
                CmbKhachHang.SelectedValue = item.MaKh;

                btnSua.IsEnabled = _coQuyenThaoTac;
                btnXoa.IsEnabled = _coQuyenThaoTac;
                btnThem.IsEnabled = false;
                ShowMessage($"Đang chọn SĐT: {item.SoDienThoai}", false);
            }
        }

        private void BtnLamMoi_Click(object sender, RoutedEventArgs e)
        {
            LamMoiForm();
            txtTimKiem.Clear();
            LoadDanhSach();
        }

        private void LamMoiForm()
        {
            _selectedId = 0;
            txtSoDienThoai.Clear();
            CmbKhachHang.SelectedIndex = -1;
            dgSDT.SelectedItem = null;

            btnSua.IsEnabled = false;
            btnXoa.IsEnabled = false;
            btnThem.IsEnabled = _coQuyenThaoTac;
            ShowMessage("Sẵn sàng để thêm mới.", false);
        }

        private async void BtnThem_Click(object sender, RoutedEventArgs e)
        {
            if (!_coQuyenThaoTac) { ShowMessage("Bạn không có quyền thực hiện thao tác này!", true); return; }
            if (!ValidateInput()) return;

            // Trong BtnThem_Click và BtnSua_Click
            var request = new
            {
                SoDienThoai = txtSoDienThoai.Text.Trim(),
                MaKh = (int)CmbKhachHang.SelectedValue // Dùng MaKh thay vì IdKhachHang
            };

            try
            {
                var response = await ApiClient.Instance.PostAsync<object, ApiResponseDTO>("sodienthoai", request);
                if (response != null && response.ThanhCong)
                {
                    ShowMessage("✔ Thêm SĐT thành công!", false);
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

            // Trong BtnThem_Click và BtnSua_Click
            var request = new
            {
                SoDienThoai = txtSoDienThoai.Text.Trim(),
                MaKh = (int)CmbKhachHang.SelectedValue // Dùng MaKh thay vì IdKhachHang
            };

            try
            {
                var response = await ApiClient.Instance.PutAsync<object, ApiResponseDTO>($"sodienthoai/{_selectedId}", request);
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

            var confirm = MessageBox.Show($"Bạn có chắc muốn xóa số điện thoại này?", "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (confirm == MessageBoxResult.Yes)
            {
                try
                {
                    var success = await ApiClient.Instance.DeleteAsync($"sodienthoai/{_selectedId}");
                    if (success)
                    {
                        ShowMessage("✔ Xóa thành công!", false);
                        LamMoiForm();
                        await LoadDanhSach();
                    }
                }
                catch (Exception ex)
                {
                    ShowMessage($"Lỗi: {ex.Message}", true);
                }
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtSoDienThoai.Text))
            {
                ShowMessage("Số điện thoại không được để trống.", true);
                return false;
            }
            if (CmbKhachHang.SelectedValue == null)
            {
                ShowMessage("Vui lòng chọn khách hàng (công ty).", true);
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
    }
}
