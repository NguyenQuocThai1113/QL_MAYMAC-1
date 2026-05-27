using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp_QLMAYMAC_1.Views.SanPham
{
    public partial class SuaSanPhamDialog : Window
    {
        private readonly HttpClient _http;
        private readonly int        _maSanPham;

        // Dữ liệu ban đầu từ danh sách (truyền vào để điền form nhanh)
        public SuaSanPhamDialog(HttpClient http, int maSanPham,
                                 string tenSanPham, int maLoai, string? donViTinh,
                                 string? moTa, bool dangKinhDoanh)
        {
            InitializeComponent();
            _http      = http;
            _maSanPham = maSanPham;

            TxtTenSanPham.Text     = tenSanPham;
            TxtMoTa.Text           = moTa ?? "";
            ChkTrangThai.IsChecked = dangKinhDoanh;

            Loaded += async (_, _) => await TaiLoaiAsync(maLoai, donViTinh);
        }

        private async Task TaiLoaiAsync(int maLoaiHienTai, string? donViHienTai)
        {
            try
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", PhienLamViec.Token);

                var danhSach = await _http.GetFromJsonAsync<List<LoaiItem>>("api/loaisanpham");
                CboLoai.ItemsSource   = danhSach ?? new();
                CboLoai.SelectedValue = maLoaiHienTai;

                // Ch?n ?úng ??n v? hi?n t?i
                if (!string.IsNullOrWhiteSpace(donViHienTai))
                {
                    foreach (ComboBoxItem item in CboDonVi.Items)
                    {
                        if (item.Content?.ToString() == donViHienTai)
                        {
                            CboDonVi.SelectedItem = item;
                            break;
                        }
                    }
                }
                if (CboDonVi.SelectedItem == null)
                    CboDonVi.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                HienThiLoi($"Không tải được danh sách loại: {ex.Message}");
            }
        }

        private async void BtnLuu_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtTenSanPham.Text))
            { HienThiLoi("Tên sản phẩm không được để trống."); return; }
            if (CboLoai.SelectedValue == null)
            { HienThiLoi("Vui lòng chọn loại sản phẩm."); return; }

            PanelLoi.Visibility = Visibility.Collapsed;
            BtnLuu.IsEnabled    = false;
            BtnLuu.Content      = "Đang lưu...";

            try
            {
                var donViTinh = (CboDonVi.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Cái";
                var req = new
                {
                    TenSanPham = TxtTenSanPham.Text.Trim(),
                    MaLoai     = (int)CboLoai.SelectedValue!,
                    MoTa       = string.IsNullOrWhiteSpace(TxtMoTa.Text) ? null : TxtMoTa.Text.Trim(),
                    DonViTinh  = donViTinh,
                    TrangThai  = ChkTrangThai.IsChecked == true
                };

                var json    = JsonSerializer.Serialize(req);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", PhienLamViec.Token);

                var resp = await _http.PutAsync($"api/sanpham/{_maSanPham}", content);
                var body = await resp.Content.ReadFromJsonAsync<ApiResponse>();

                if (resp.IsSuccessStatusCode && (body?.ThanhCong ?? false))
                {
                    MessageBox.Show(body.ThongBao, "Thành công",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    DialogResult = true;
                }
                else
                {
                    HienThiLoi(body?.ThongBao ?? "Lỗi không xác định.");
                }
            }
            catch (Exception ex)
            {
                HienThiLoi($"Lỗi kết nối: {ex.Message}");
            }
            finally
            {
                BtnLuu.IsEnabled = true;
                BtnLuu.Content   = "Lưu Thay Đổi";
            }
        }

        private void BtnHuy_Click(object sender, RoutedEventArgs e) => DialogResult = false;

        private void HienThiLoi(string msg)
        {
            TxtLoi.Text = msg;
            PanelLoi.Visibility = Visibility.Visible;
        }

        private record LoaiItem(int MaLoai, string TenLoai);
        private record ApiResponse(bool ThanhCong, string ThongBao);
    }
}
