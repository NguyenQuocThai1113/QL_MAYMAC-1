using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using WpfApp_QLMAYMAC_1.Services;

namespace WpfApp_QLMAYMAC_1.Views.MauSac
{
    public partial class MauSacView : UserControl
    {
        public class MauSacDTO
        {
            public int MaMau { get; set; }
            public string TenMau { get; set; } = "";
            public byte TrangThai { get; set; }
            public string TrangThaiText => TrangThai == 1 ? "✔ Đang sử dụng" : "🛑 Ngừng sử dụng";
        }

        public class ApiResponseDTO { public bool ThanhCong { get; set; } public string ThongBao { get; set; } = ""; }

        private int _selectedMaMau = 0;

        public MauSacView()
        {
            InitializeComponent();
            this.Loaded += (s, e) => LoadDanhSach();
        }

        //private async void LoadDanhSach()
        //{
        //    try
        //    {
        //        var list = await ApiClient.Instance.GetAsync<List<MauSacDTO>>("mausac");
        //        DgMauSac.ItemsSource = list;
        //    }
        //    catch (Exception ex) { ShowMessage("Lỗi tải danh sách: " + ex.Message, true); }
        //}
        // 1. SỬA HÀM LoadDanhSach THÊM THAM SỐ
        private async void LoadDanhSach(string? tuKhoa = null)
        {
            try
            {
                string endpoint = "mausac";
                // Nếu có từ khóa thì nối thêm vào URL
                if (!string.IsNullOrWhiteSpace(tuKhoa))
                {
                    endpoint += $"?tuKhoa={Uri.EscapeDataString(tuKhoa)}";
                }

                var list = await ApiClient.Instance.GetAsync<List<MauSacDTO>>(endpoint);
                DgMauSac.ItemsSource = list;
            }
            catch (Exception ex) { ShowMessage("Lỗi tải danh sách: " + ex.Message, true); }
        }

        // 2. THÊM 2 SỰ KIỆN TÌM KIẾM
        private void BtnTimKiem_Click(object sender, RoutedEventArgs e) => LoadDanhSach(TxtTimKiem.Text.Trim());
        private void TxtTimKiem_KeyDown(object sender, KeyEventArgs e) { if (e.Key == Key.Enter) BtnTimKiem_Click(sender, e); }
        private void DgMauSac_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DgMauSac.SelectedItem is MauSacDTO row)
            {
                _selectedMaMau = row.MaMau;
                TxtMaMau.Text = row.MaMau.ToString();
                TxtTenMau.Text = row.TenMau;
                CmbTrangThai.SelectedIndex = row.TrangThai == 1 ? 0 : 1;
                PanelThaoTac.IsEnabled = true;
                ShowMessage($"Đang chọn màu: {row.TenMau}", false);
            }
        }

        private void BtnThemMoi_Click(object sender, RoutedEventArgs e) => LamTrongForm();
        private void BtnLamMoi_Click(object sender, RoutedEventArgs e) { TxtTimKiem.Clear(); LoadDanhSach(); LamTrongForm(); }

        private void LamTrongForm()
        {
            DgMauSac.SelectedItem = null;
            _selectedMaMau = 0;
            TxtMaMau.Text = "--- Thêm mới sẽ tự tạo ---";
            TxtTenMau.Clear();
            CmbTrangThai.SelectedIndex = 0;
            PanelThaoTac.IsEnabled = false;
            ShowMessage("Hãy nhập tên màu sắc và nhấn Lưu Dữ Liệu.", false);
        }

        private async void BtnLuu_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtTenMau.Text)) { ShowMessage("Tên màu không được để trống!", true); return; }

            try
            {
                BtnLuu.IsEnabled = false; BtnLuu.Content = "⏳ Đang xử lý...";
                if (_selectedMaMau == 0)
                {
                    var res = await ApiClient.Instance.PostAsync<object, ApiResponseDTO>("mausac", new { TenMau = TxtTenMau.Text.Trim() });
                    if (res != null && res.ThanhCong) { ShowMessage("✔ Thêm màu mới thành công!", false); LoadDanhSach(); LamTrongForm(); }
                    else ShowMessage(res?.ThongBao ?? "Thêm thất bại!", true);
                }
                else
                {
                    bool isWorking = CmbTrangThai.SelectedIndex == 0;
                    var res = await ApiClient.Instance.PutAsync<object, ApiResponseDTO>($"mausac/{_selectedMaMau}", new { TenMau = TxtTenMau.Text.Trim(), TrangThai = isWorking });
                    if (res != null && res.ThanhCong) { ShowMessage("✔ Cập nhật thành công!", false); LoadDanhSach(); }
                    else ShowMessage(res?.ThongBao ?? "Cập nhật thất bại!", true);
                }
            }
            catch (Exception ex) { ShowMessage("Lỗi: " + ex.Message, true); }
            finally { BtnLuu.IsEnabled = true; BtnLuu.Content = "💾 Lưu Dữ Liệu"; }
        }

        private async void BtnNgungSuDung_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedMaMau == 0) return;
            if (MessageBox.Show($"Chuyển màu '{TxtTenMau.Text}' sang trạng thái Ngừng Sử Dụng?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                var success = await ApiClient.Instance.DeleteAsync($"mausac/{_selectedMaMau}");
                if (success) { ShowMessage("✔ Đã ngừng sử dụng màu này!", false); LoadDanhSach(); LamTrongForm(); }
            }
        }

        private void ShowMessage(string msg, bool isError) { TxtThongBao.Text = msg; TxtThongBao.Foreground = isError ? Brushes.Red : Brushes.Green; }
    }
}