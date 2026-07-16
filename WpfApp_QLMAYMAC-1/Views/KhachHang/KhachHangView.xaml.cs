using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using WpfApp_QLMAYMAC_1.Services;

namespace WpfApp_QLMAYMAC_1.Views.KhachHang
{
    public partial class KhachHangView : UserControl
    {
        // =========================================================================
        // DATA MODELS & WRAPPERS
        // =========================================================================
        public class KhachHangDTO
        {
            public int MaKH { get; set; }
            public string TenKH { get; set; } = "";
            public int TongSoDonDaDat { get; set; }
        }

        // ĐÃ THÊM WRAPPER ĐỂ ĐỌC ĐÚNG ĐỊNH DẠNG TỪ BACKEND
        public class KhachHangListResponse
        {
            public bool ThanhCong { get; set; }
            public string ThongBao { get; set; } = "";
            public List<KhachHangDTO> Data { get; set; } = new List<KhachHangDTO>();
        }

        public class ApiResponseDTO
        {
            public bool ThanhCong { get; set; }
            public string ThongBao { get; set; } = "";
        }

        private int _selectedMaKH = 0;
        private bool _coQuyenThaoTac = false;

        public KhachHangView()
        {
            InitializeComponent();
            this.Loaded += (s, e) => { PhanQuyenGiaoDien(); LoadDanhSach(); };
        }

        // Theo nghiệp vụ: Admin + "Bán hàng - Quản lý" được Thêm/Sửa/Xóa.
        // "Giao hàng - Quản lý" chỉ Xem + Tìm (ẩn form nhập liệu, nút Lưu, nút Xóa).
        private void PhanQuyenGiaoDien()
        {
            bool laAdmin = PhienLamViec.VaiTro == "Admin - Admin" || PhienLamViec.MaNhanVien == "NV001";
            bool laQuanLyBanHang = PhienLamViec.VaiTro == "Bán hàng - Quản lý" || laAdmin;
            _coQuyenThaoTac = laQuanLyBanHang;

            PanelNhapLieu.Visibility = _coQuyenThaoTac ? Visibility.Visible : Visibility.Collapsed;
        }

        private async void LoadDanhSach(string? tuKhoa = null)
        {
            try
            {
                string endpoint = "khachhang";
                if (!string.IsNullOrWhiteSpace(tuKhoa))
                {
                    endpoint += $"?tuKhoa={Uri.EscapeDataString(tuKhoa)}";
                }

                // ĐÃ SỬA: Dùng KhachHangListResponse để hứng dữ liệu
                var res = await ApiClient.Instance.GetAsync<KhachHangListResponse>(endpoint);
                if (res != null && res.ThanhCong)
                {
                    DgKhachHang.ItemsSource = res.Data; // Trỏ đúng vào mảng Data
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Lỗi tải danh sách Khách hàng: " + ex.Message, true);
            }
        }

        // --- TÌM KIẾM & LÀM MỚI ---
        private void BtnTimKiem_Click(object sender, RoutedEventArgs e) => LoadDanhSach(TxtTimKiem.Text.Trim());
        private void TxtTimKiem_KeyDown(object sender, KeyEventArgs e) { if (e.Key == Key.Enter) LoadDanhSach(TxtTimKiem.Text.Trim()); }
        private void BtnLamMoi_Click(object sender, RoutedEventArgs e)
        {
            TxtTimKiem.Clear();
            LoadDanhSach();
            LamTrongForm();
        }

        // --- CHỌN KHÁCH HÀNG TỪ BẢNG ---
        private void DgKhachHang_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DgKhachHang.SelectedItem is KhachHangDTO row)
            {
                _selectedMaKH = row.MaKH;
                TxtMaKH.Text = row.MaKH.ToString();
                TxtTenKH.Text = row.TenKH;
                TxtTongSoDon.Text = row.TongSoDonDaDat.ToString();

                PanelThaoTac.IsEnabled = _coQuyenThaoTac;
                ShowMessage($"Đang chọn khách hàng: {row.TenKH}", false);
            }
        }

        // --- CHUẨN BỊ TẠO MỚI ---
        private void BtnThemMoi_Click(object sender, RoutedEventArgs e) => LamTrongForm();

        private void LamTrongForm()
        {
            DgKhachHang.SelectedItem = null;
            _selectedMaKH = 0;
            TxtMaKH.Text = "--- Thêm mới sẽ tự tạo ---";
            TxtTenKH.Clear();
            TxtTongSoDon.Text = "0";

            PanelThaoTac.IsEnabled = false;
            ShowMessage("Hãy nhập tên Khách hàng/Doanh nghiệp và nhấn Lưu Dữ Liệu.", false);
        }

        // --- LƯU (TẠO MỚI HOẶC CẬP NHẬT) ---
        private async void BtnLuu_Click(object sender, RoutedEventArgs e)
        {
            if (!_coQuyenThaoTac) { ShowMessage("Bạn không có quyền thực hiện thao tác này!", true); return; }
            if (string.IsNullOrWhiteSpace(TxtTenKH.Text))
            {
                ShowMessage("Tên Khách hàng không được để trống!", true);
                return;
            }

            try
            {
                BtnLuu.IsEnabled = false;
                BtnLuu.Content = "⏳ Đang xử lý...";

                var req = new
                {
                    TenKH = TxtTenKH.Text.Trim()
                };

                if (_selectedMaKH == 0)
                {
                    // TẠO MỚI (POST /api/khachhang)
                    var res = await ApiClient.Instance.PostAsync<object, ApiResponseDTO>("khachhang", req);
                    if (res != null && res.ThanhCong)
                    {
                        ShowMessage("✔ " + res.ThongBao, false);
                        LoadDanhSach();
                        LamTrongForm();
                    }
                    else ShowMessage(res?.ThongBao ?? "Thêm khách hàng thất bại!", true);
                }
                else
                {
                    // CẬP NHẬT (PUT /api/khachhang/{id})
                    var res = await ApiClient.Instance.PutAsync<object, ApiResponseDTO>($"khachhang/{_selectedMaKH}", req);
                    if (res != null && res.ThanhCong)
                    {
                        ShowMessage("✔ " + res.ThongBao, false);
                        LoadDanhSach();
                    }
                    else ShowMessage(res?.ThongBao ?? "Cập nhật khách hàng thất bại!", true);
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Lỗi kết nối: " + ex.Message, true);
            }
            finally
            {
                BtnLuu.IsEnabled = true;
                BtnLuu.Content = "💾 Lưu Dữ Liệu";
            }
        }

        // --- XÓA KHÁCH HÀNG ---
        private async void BtnXoaKhachHang_Click(object sender, RoutedEventArgs e)
        {
            if (!_coQuyenThaoTac || _selectedMaKH == 0) return;

            // Cảnh báo nghiệp vụ xóa
            var confirm = MessageBox.Show(
                $"Xóa vĩnh viễn khách hàng '{TxtTenKH.Text}'?\n\nLưu ý: Hệ thống chỉ cho phép xóa khi khách hàng chưa từng phát sinh đơn đặt hàng nào.",
                "Cảnh báo",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirm == MessageBoxResult.Yes)
            {
                var success = await ApiClient.Instance.DeleteAsync($"khachhang/{_selectedMaKH}");
                if (success)
                {
                    ShowMessage("✔ Đã xóa khách hàng thành công!", false);
                    LoadDanhSach();
                    LamTrongForm();
                }
                else
                {
                    ShowMessage("Xóa thất bại! Khách hàng có thể đã tồn tại đơn đặt hàng.", true);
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