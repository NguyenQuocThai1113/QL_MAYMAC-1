using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using WpfApp_QLMAYMAC_1.Services;

namespace WpfApp_QLMAYMAC_1.Views.DiaChicuaDoanhNghiep
{
    public partial class DiaChicuaDoanhNghiepView : UserControl
    {
        // --- DTOs KHỚP 100% VỚI API ---
        public class DiaChiDTO
        {
            public int MaDiaChi { get; set; }
            public int MaKh { get; set; }
            public string TenKhachHang { get; set; }
            public string DiaChi { get; set; }
        }

        public class KhachHangDTO
        {
            public int MaKh { get; set; }
            public string TenKh { get; set; }
        }

        public class ApiResponseDTO<T>
        {
            public bool ThanhCong { get; set; }
            public string ThongBao { get; set; }
            public T Data { get; set; }
        }

        private int _selectedId = 0;

        public DiaChicuaDoanhNghiepView()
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
        private void PhanQuyenGiaoDien()
        {
            // Kiểm tra xem user hiện tại có thuộc các vai trò được phép thao tác (Thêm/Sửa/Xóa) Khách hàng không.
            // Dựa theo file Script: $SUA_KHACHHANG = "$ADMIN, $BAN_HANG"
            bool coQuyenThaoTac = PhienLamViec.VaiTro == "Admin - Admin" ||
                                  PhienLamViec.VaiTro == "Bán hàng - Quản lý";

            // 1. Nếu không có quyền thao tác -> Disable toàn bộ khu vực Form nhập liệu
            // Ở file xaml, cậu chưa đặt tên cho StackPanel chứa form, nên ta disable từng thành phần bên trong:
            txtDiaChi.IsEnabled = coQuyenThaoTac;
            CmbKhachHang.IsEnabled = coQuyenThaoTac;

            // 2. Disable các nút thao tác
            btnThem.IsEnabled = coQuyenThaoTac;
            // Nút Lưu và Xóa vốn mặc định là False (đợi click vào Grid mới mở), nên ta gán thêm ràng buộc quyền
            // Nghĩa là: Chỉ được mở khi (Có quyền AND Được click chọn) -> Ta sẽ xử lý tiếp ở hàm DgDiaChi_SelectionChanged

            // Nút Làm mới (Reset form) thì ai cũng bấm được để xem, nên để nguyên IsEnabled = true.

            // 3. (Tùy chọn) Thêm Tooltip để giải thích cho người dùng vì sao bị mờ
            if (!coQuyenThaoTac)
            {
                btnThem.ToolTip = "Bạn không có quyền Thêm địa chỉ mới.";
                btnSua.ToolTip = "Bạn không có quyền Cập nhật địa chỉ.";
                btnXoa.ToolTip = "Bạn không có quyền Xóa địa chỉ.";
            }
        }
        private async Task LoadKhachHangComboBox()
        {
            try
            {
                var response = await ApiClient.Instance.GetAsync<ApiResponseDTO<List<KhachHangDTO>>>("khachhang");
                if (response != null && response.ThanhCong && response.Data != null)
                {
                    CmbKhachHang.ItemsSource = response.Data;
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
                string endpoint = "diachi";
                if (!string.IsNullOrWhiteSpace(tuKhoa))
                {
                    endpoint += $"?tuKhoa={Uri.EscapeDataString(tuKhoa)}";
                }
                var response = await ApiClient.Instance.GetAsync<ApiResponseDTO<List<DiaChiDTO>>>(endpoint);

                if (response != null && response.ThanhCong && response.Data != null)
                {
                    dgDiaChi.ItemsSource = response.Data;
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Lỗi tải danh sách Địa chỉ: " + ex.Message, true);
            }
        }

        private void DgDiaChi_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgDiaChi.SelectedItem is DiaChiDTO item)
            {
                _selectedId = item.MaDiaChi;
                txtDiaChi.Text = item.DiaChi;
                CmbKhachHang.SelectedValue = item.MaKh;

                bool coQuyenThaoTac = PhienLamViec.VaiTro == "Admin - Admin" || PhienLamViec.VaiTro == "Bán hàng - Quản lý";

                //btnSua.IsEnabled = true;
                //btnXoa.IsEnabled = true;
                // Chỉ bật nút Sửa/Xóa khi đã click chọn VÀ có quyền
                btnSua.IsEnabled = coQuyenThaoTac;
                btnXoa.IsEnabled = coQuyenThaoTac;
                btnThem.IsEnabled = false;
                ShowMessage($"Đang chọn Địa chỉ ID: {item.MaDiaChi}", false);
            }
        }

        private async void BtnLamMoi_Click(object sender, RoutedEventArgs e)
        {
            LamMoiForm();
            txtTimKiem.Clear();
            await LoadDanhSach();
        }

        private void LamMoiForm()
        {
            _selectedId = 0;
            txtDiaChi.Clear();
            CmbKhachHang.SelectedIndex = -1;
            dgDiaChi.SelectedItem = null;

            bool coQuyenThaoTac = PhienLamViec.VaiTro == "Admin - Admin" || PhienLamViec.VaiTro == "Bán hàng - Quản lý";

            btnSua.IsEnabled = false;
            btnXoa.IsEnabled = false;
            //btnThem.IsEnabled = true;
            // Chỉ bật nút Thêm khi đang làm mới form VÀ có quyền
            btnThem.IsEnabled = coQuyenThaoTac;


            ShowMessage("Sẵn sàng để thêm mới.", false);
        }

        private async void BtnThem_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput()) return;

            var request = new
            {
                DiaChi = txtDiaChi.Text.Trim(),
                MaKh = (int)CmbKhachHang.SelectedValue
            };

            try
            {
                var response = await ApiClient.Instance.PostAsync<object, ApiResponseDTO<object>>("diachi", request);
                if (response != null && response.ThanhCong)
                {
                    ShowMessage("✔ Thêm địa chỉ thành công!", false);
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
            if (_selectedId == 0 || !ValidateInput()) return;

            var request = new
            {
                DiaChi = txtDiaChi.Text.Trim(),
                MaKh = (int)CmbKhachHang.SelectedValue
            };

            try
            {
                var response = await ApiClient.Instance.PutAsync<object, ApiResponseDTO<object>>($"diachi/{_selectedId}", request);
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
            if (_selectedId == 0) return;

            var confirm = MessageBox.Show($"Bạn có chắc muốn xóa địa chỉ này?", "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (confirm == MessageBoxResult.Yes)
            {
                try
                {
                    var success = await ApiClient.Instance.DeleteAsync($"diachi/{_selectedId}");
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
            if (string.IsNullOrWhiteSpace(txtDiaChi.Text))
            {
                ShowMessage("Địa chỉ không được để trống.", true);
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