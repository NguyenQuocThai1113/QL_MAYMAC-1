using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using WpfApp_QLMAYMAC_1.Services;

namespace WpfApp_QLMAYMAC_1.Views.KichThuoc
{
    public partial class KichThuocView : UserControl
    {
        public class KichThuocDTO
        {
            public int MaSize { get; set; }
            public string TenSize { get; set; } = "";
            public byte TrangThai { get; set; }
            public string TrangThaiText => TrangThai == 1 ? "✔ Đang sử dụng" : "🛑 Ngừng sử dụng";
        }

        public class ApiResponseDTO { public bool ThanhCong { get; set; } public string ThongBao { get; set; } = ""; }

        private int _selectedMaSize = 0;

        public KichThuocView()
        {
            InitializeComponent();
            this.Loaded += (s, e) => LoadDanhSach();
        }

        //private async void LoadDanhSach()
        //{
        //    try
        //    {
        //        var list = await ApiClient.Instance.GetAsync<List<KichThuocDTO>>("kichthuoc");
        //        DgKichThuoc.ItemsSource = list;
        //    }
        //    catch (Exception ex) { ShowMessage("Lỗi tải danh sách: " + ex.Message, true); }
        //}

        // 1. SỬA HÀM LoadDanhSach THÊM THAM SỐ
        private async void LoadDanhSach(string? tuKhoa = null)
        {
            try
            {
                string endpoint = "kichthuoc";
                // Nếu có từ khóa thì nối thêm vào URL
                if (!string.IsNullOrWhiteSpace(tuKhoa))
                {
                    endpoint += $"?tuKhoa={Uri.EscapeDataString(tuKhoa)}";
                }

                var list = await ApiClient.Instance.GetAsync<List<KichThuocDTO>>(endpoint);
                DgKichThuoc.ItemsSource = list;
            }
            catch (Exception ex) { ShowMessage("Lỗi tải danh sách: " + ex.Message, true); }
        }

        // 2. THÊM 2 SỰ KIỆN NÀY ĐỂ XỬ LÝ TÌM KIẾM
        private void BtnTimKiem_Click(object sender, RoutedEventArgs e) => LoadDanhSach(TxtTimKiem.Text.Trim());
        private void TxtTimKiem_KeyDown(object sender, KeyEventArgs e) { if (e.Key == Key.Enter) BtnTimKiem_Click(sender, e); }

        private void DgKichThuoc_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DgKichThuoc.SelectedItem is KichThuocDTO row)
            {
                _selectedMaSize = row.MaSize;
                TxtMaKichThuoc.Text = row.MaSize.ToString();
                TxtTenKichThuoc.Text = row.TenSize;
                CmbTrangThai.SelectedIndex = row.TrangThai == 1 ? 0 : 1;
                PanelThaoTac.IsEnabled = true;
                ShowMessage($"Đang chọn kích thước: {row.TenSize}", false);
            }
        }

        private void BtnThemMoi_Click(object sender, RoutedEventArgs e) => LamTrongForm();
        private void BtnLamMoi_Click(object sender, RoutedEventArgs e) { TxtTimKiem.Clear(); LoadDanhSach(); LamTrongForm(); }

        private void LamTrongForm()
        {
            DgKichThuoc.SelectedItem = null;
            _selectedMaSize = 0;
            TxtMaKichThuoc.Text = "--- Thêm mới sẽ tự tạo ---";
            TxtTenKichThuoc.Clear();
            CmbTrangThai.SelectedIndex = 0;
            PanelThaoTac.IsEnabled = false;
            ShowMessage("Hãy nhập tên kích thước (Size) và nhấn Lưu Dữ Liệu.", false);
        }

        private async void BtnLuu_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtTenKichThuoc.Text)) { ShowMessage("Tên kích thước không được để trống!", true); return; }

            try
            {
                BtnLuu.IsEnabled = false; BtnLuu.Content = "⏳ Đang xử lý...";
                if (_selectedMaSize == 0)
                {
                    var res = await ApiClient.Instance.PostAsync<object, ApiResponseDTO>("kichthuoc", new { TenSize = TxtTenKichThuoc.Text.Trim() });
                    if (res != null && res.ThanhCong) { ShowMessage("✔ Thêm size mới thành công!", false); LoadDanhSach(); LamTrongForm(); }
                    else ShowMessage(res?.ThongBao ?? "Thêm thất bại!", true);
                }
                else
                {
                    bool isWorking = CmbTrangThai.SelectedIndex == 0;
                    var res = await ApiClient.Instance.PutAsync<object, ApiResponseDTO>($"kichthuoc/{_selectedMaSize}", new { TenSize = TxtTenKichThuoc.Text.Trim(), TrangThai = isWorking });
                    if (res != null && res.ThanhCong) { ShowMessage("✔ Cập nhật thành công!", false); LoadDanhSach(); }
                    else ShowMessage(res?.ThongBao ?? "Cập nhật thất bại!", true);
                }
            }
            catch (Exception ex) { ShowMessage("Lỗi: " + ex.Message, true); }
            finally { BtnLuu.IsEnabled = true; BtnLuu.Content = "💾 Lưu Dữ Liệu"; }
        }

        private async void BtnNgungSuDung_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedMaSize == 0) return;
            if (MessageBox.Show($"Chuyển size '{TxtTenKichThuoc.Text}' sang trạng thái Ngừng Sử Dụng?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                var success = await ApiClient.Instance.DeleteAsync($"kichthuoc/{_selectedMaSize}");
                if (success) { ShowMessage("✔ Đã ngừng sử dụng size này!", false); LoadDanhSach(); LamTrongForm(); }
            }
        }

        private void ShowMessage(string msg, bool isError) { TxtThongBao.Text = msg; TxtThongBao.Foreground = isError ? Brushes.Red : Brushes.Green; }
    }
}