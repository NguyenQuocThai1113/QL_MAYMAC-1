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
            public int MaKh { get; set; }
            public string TenKhachHang { get; set; }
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
            public T Data { get; set; }
        }

        private int _selectedId = 0;

        public NguoiDaiDienView()
        {
            InitializeComponent();
            this.Loaded += View_Loaded;
        }

        private async void View_Loaded(object sender, RoutedEventArgs e)
        {
            PhanQuyenGiaoDien(); // Áp dụng phân quyền ngay khi load
            await LoadKhachHangComboBox();
            await LoadDanhSach();
            LamMoiForm();
        }

        // =========================================================================
        // PHÂN QUYỀN GIAO DIỆN (CHỈ DISABLE, KHÔNG ẨN)
        // =========================================================================
        private void PhanQuyenGiaoDien()
        {
            // 1. Quyền Xem màn hình ($XEM_KHACHHANG = $ADMIN, $BAN_HANG, $GIAO_HANG_QL)
            bool coQuyenXem = PhienLamViec.VaiTro == "Admin - Admin" ||
                              PhienLamViec.VaiTro == "Bán hàng - Quản lý" ||
                              PhienLamViec.VaiTro == "Giao hàng - Quản lý";

            RootPanel.IsEnabled = coQuyenXem;

            // 2. Quyền Sửa/Thêm/Xóa ($SUA_KHACHHANG = $ADMIN, $BAN_HANG)
            bool coQuyenSua = PhienLamViec.VaiTro == "Admin - Admin" ||
                              PhienLamViec.VaiTro == "Bán hàng - Quản lý";

            // Khóa các ô nhập liệu form bên phải nếu không có quyền sửa
            CmbKhachHang.IsEnabled = coQuyenSua;
            txtTen.IsEnabled = coQuyenSua;

            // Thiết lập trạng thái ban đầu cho các nút thao tác
            btnThem.IsEnabled = coQuyenSua;
            btnSua.IsEnabled = false; // Đợi chọn dòng mới xét tiếp
            btnXoa.IsEnabled = false; // Đợi chọn dòng mới xét tiếp

            if (!coQuyenSua)
            {
                btnThem.ToolTip = "Bạn không có quyền thêm Người đại diện.";
                btnSua.ToolTip = "Bạn không có quyền sửa Người đại diện.";
                btnXoa.ToolTip = "Bạn không có quyền xóa Người đại diện.";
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
                string endpoint = "nguoidaidien";
                if (!string.IsNullOrWhiteSpace(tuKhoa))
                {
                    endpoint += $"?tuKhoa={Uri.EscapeDataString(tuKhoa)}";
                }

                var response = await ApiClient.Instance.GetAsync<ApiResponseDTO<List<NguoiDaiDienDTO>>>(endpoint);

                if (response != null && response.ThanhCong && response.Data != null)
                {
                    dgNguoiDaiDien.ItemsSource = response.Data;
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

                // Kiểm tra quyền sửa để quyết định bật nút Sửa/Xóa hay giữ nguyên disable
                bool coQuyenSua = PhienLamViec.VaiTro == "Admin - Admin" ||
                                  PhienLamViec.VaiTro == "Bán hàng - Quản lý";

                btnSua.IsEnabled = coQuyenSua;
                btnXoa.IsEnabled = coQuyenSua;
                btnThem.IsEnabled = false;

                ShowMessage($"Đang chọn: {item.TenNguoiDaiDien}", false);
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
            txtTen.Clear();
            CmbKhachHang.SelectedIndex = -1;
            dgNguoiDaiDien.SelectedItem = null;

            bool coQuyenSua = PhienLamViec.VaiTro == "Admin - Admin" ||
                              PhienLamViec.VaiTro == "Bán hàng - Quản lý";

            btnSua.IsEnabled = false;
            btnXoa.IsEnabled = false;
            btnThem.IsEnabled = coQuyenSua; // Chỉ mở nút Thêm nếu có quyền sửa

            ShowMessage("Sẵn sàng để thêm mới.", false);
        }

        private async void BtnThem_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput()) return;

            var request = new
            {
                TenNguoiDaiDien = txtTen.Text.Trim(),
                MaKh = (int)CmbKhachHang.SelectedValue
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
            if (_selectedId == 0 || !ValidateInput()) return;

            var request = new
            {
                TenNguoiDaiDien = txtTen.Text.Trim(),
                MaKh = (int)CmbKhachHang.SelectedValue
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
            if (_selectedId == 0) return;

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
                }
                catch (Exception ex)
                {
                    ShowMessage($"Lỗi: {ex.Message}", true);
                }
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtTen.Text))
            {
                ShowMessage("Tên người đại diện không được để trống.", true);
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