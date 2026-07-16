using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using WpfApp_QLMAYMAC_1.Services;

namespace WpfApp_QLMAYMAC_1.Views.LoaiSanPham
{
    public partial class LoaiSanPhamView : UserControl
    {
        // --- CÁC CLASS DTO KHỚP VỚI API BACKEND ---
        public class LoaiSanPhamDTO
        {
            public int MaLoai { get; set; }
            public string TenLoai { get; set; } = "";
            public string? MoTa { get; set; }
            public byte TrangThai { get; set; }
            public DateTime NgayTao { get; set; }

            // Thuộc tính phụ hiển thị lên DataGrid cho đẹp mắt
            public string TrangThaiText => TrangThai == 1 ? "✔ Đang kinh doanh" : "🛑 Ngừng kinh doanh";
        }

        public class ApiResponseDTO
        {
            public bool ThanhCong { get; set; }
            public string ThongBao { get; set; } = "";
        }

        private int _selectedMaLoai = 0; // 0: Chế độ tạo mới, >0: Chế độ cập nhật

        public LoaiSanPhamView()
        {
            InitializeComponent();
            this.Loaded += (s, e) => { PhanQuyenGiaoDien(); LoadDanhSach(); };
        }

        // Theo nghiệp vụ: CHỈ ADMIN được Thêm/Sửa/Ngừng kinh doanh Loại sản phẩm.
        // Các role khác (Sản xuất-QL, QC-QL, Bán hàng-QL) chỉ được Xem + Tìm kiếm.
        private void PhanQuyenGiaoDien()
        {
            bool laAdmin = PhienLamViec.VaiTro == "Admin - Admin" || PhienLamViec.MaNhanVien == "NV001";

            BtnThemMoi.Visibility = laAdmin ? Visibility.Visible : Visibility.Collapsed;
            BtnLuu.Visibility = laAdmin ? Visibility.Visible : Visibility.Collapsed;
            PanelThaoTac.Visibility = laAdmin ? Visibility.Visible : Visibility.Collapsed;

            TxtTenLoai.IsReadOnly = !laAdmin;
            TxtMoTa.IsReadOnly = !laAdmin;
            CmbTrangThai.IsEnabled = laAdmin;
        }

        private async void LoadDanhSach()
        {
            try
            {
                var list = await ApiClient.Instance.GetAsync<List<LoaiSanPhamDTO>>("loaisanpham");
                DgLoaiSanPham.ItemsSource = list;
            }
            catch (Exception ex)
            {
                ShowMessage("Lỗi tải danh sách: " + ex.Message, isError: true);
            }
        }

        // --- CHỌN 1 DÒNG TRÊN BẢNG HIỆN LÊN FORM ---
        private void DgLoaiSanPham_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DgLoaiSanPham.SelectedItem is LoaiSanPhamDTO row)
            {
                _selectedMaLoai = row.MaLoai;
                TxtMaLoai.Text = row.MaLoai.ToString();
                TxtTenLoai.Text = row.TenLoai;
                TxtMoTa.Text = row.MoTa ?? "";
                CmbTrangThai.SelectedIndex = row.TrangThai == 1 ? 0 : 1;

                bool laAdmin = PhienLamViec.VaiTro == "Admin - Admin" || PhienLamViec.MaNhanVien == "NV001";
                PanelThaoTac.IsEnabled = laAdmin;
                ShowMessage($"Đang chọn loại: {row.TenLoai}", isError: false);
            }
        }

        // --- LÀM TRỐNG FORM ĐỂ THÊM MỚI ---
        private void BtnThemMoi_Click(object sender, RoutedEventArgs e) => LamTrongForm();

        private void BtnLamMoi_Click(object sender, RoutedEventArgs e)
        {
            LoadDanhSach();
            LamTrongForm();
        }

        private void LamTrongForm()
        {
            DgLoaiSanPham.SelectedItem = null;
            _selectedMaLoai = 0;
            TxtMaLoai.Text = "--- Thêm mới sẽ tự tạo ---";
            TxtTenLoai.Clear();
            TxtMoTa.Clear();
            CmbTrangThai.SelectedIndex = 0; // Mặc định Đang kinh doanh
            PanelThaoTac.IsEnabled = false;
            ShowMessage("Hãy nhập tên loại và nhấn Lưu Dữ Liệu để tạo mới.", isError: false);
        }

        // --- LƯU (THÊM MỚI HOẶC CẬP NHẬT) ---
        private async void BtnLuu_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtTenLoai.Text))
            {
                ShowMessage("Tên loại sản phẩm không được để trống!", isError: true);
                return;
            }

            try
            {
                BtnLuu.IsEnabled = false;
                BtnLuu.Content = "⏳ Đang xử lý...";

                if (_selectedMaLoai == 0)
                {
                    // THÊM MỚI (POST /api/loaisanpham)
                    var req = new
                    {
                        TenLoai = TxtTenLoai.Text.Trim(),
                        MoTa = TxtMoTa.Text.Trim()
                    };

                    var res = await ApiClient.Instance.PostAsync<object, ApiResponseDTO>("loaisanpham", req);
                    if (res != null && res.ThanhCong)
                    {
                        ShowMessage("✔ Thêm loại sản phẩm mới thành công!", isError: false);
                        LoadDanhSach();
                        LamTrongForm();
                    }
                    else ShowMessage(res?.ThongBao ?? "Thêm thất bại (Có thể bạn không có quyền Admin)!", isError: true);
                }
                else
                {
                    // CẬP NHẬT (PUT /api/loaisanpham/{id})
                    bool isWorking = CmbTrangThai.SelectedIndex == 0;
                    var req = new
                    {
                        TenLoai = TxtTenLoai.Text.Trim(),
                        MoTa = TxtMoTa.Text.Trim(),
                        TrangThai = isWorking
                    };

                    var res = await ApiClient.Instance.PutAsync<object, ApiResponseDTO>($"loaisanpham/{_selectedMaLoai}", req);
                    if (res != null && res.ThanhCong)
                    {
                        ShowMessage("✔ Cập nhật loại sản phẩm thành công!", isError: false);
                        LoadDanhSach();
                    }
                    else ShowMessage(res?.ThongBao ?? "Cập nhật thất bại!", isError: true);
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Lỗi kết nối: " + ex.Message, isError: true);
            }
            finally
            {
                BtnLuu.IsEnabled = true;
                BtnLuu.Content = "💾 Lưu Dữ Liệu";
            }
        }

        // --- NGỪNG KINH DOANH (SOFT DELETE) ---
        private async void BtnNgungKinhDoanh_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedMaLoai == 0) return;

            var confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn ngừng kinh doanh loại sản phẩm (Mã: {_selectedMaLoai})?\n\nLưu ý: Dữ liệu sẽ không bị xóa khỏi hệ thống mà chỉ chuyển sang trạng thái 'Ngừng kinh doanh'.",
                "Xác nhận ngừng kinh doanh",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirm == MessageBoxResult.Yes)
            {
                // Gọi API DELETE /api/loaisanpham/{id} (Server sẽ thực hiện soft delete gán TrangThai = 0)
                var success = await ApiClient.Instance.DeleteAsync($"loaisanpham/{_selectedMaLoai}");
                if (success)
                {
                    ShowMessage("✔ Đã chuyển loại sản phẩm sang trạng thái Ngừng Kinh Doanh!", isError: false);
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