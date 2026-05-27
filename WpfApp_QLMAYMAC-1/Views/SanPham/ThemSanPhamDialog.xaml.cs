using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp_QLMAYMAC_1.Views.SanPham
{
    public partial class ThemSanPhamDialog : Window
    {
        private readonly HttpClient _http;

        public ThemSanPhamDialog(HttpClient http)
        {
            InitializeComponent();
            _http = http;
            Loaded += async (_, _) => await TaiDanhSachAsync();
        }

        private async Task TaiDanhSachAsync()
        {
            try
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", PhienLamViec.Token);

                var loaiTask     = _http.GetFromJsonAsync<List<LoaiItem>>("api/loaisanpham");
                var mauTask      = _http.GetFromJsonAsync<List<MauItem>>("api/mausac");
                var kichThuocTask = _http.GetFromJsonAsync<List<SizeItem>>("api/kichthuoc");

                await Task.WhenAll(loaiTask, mauTask, kichThuocTask);

                CboLoai.ItemsSource       = loaiTask.Result     ?? new();
                LstMauSac.ItemsSource     = mauTask.Result      ?? new();
                LstKichThuoc.ItemsSource  = kichThuocTask.Result ?? new();
            }
            catch (Exception ex)
            {
                HienThiLoi($"Không tải được danh sách: {ex.Message}");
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
                var danhSachMaMau  = LstMauSac.SelectedItems.Cast<MauItem>()
                                              .Select(m => m.MaMau).ToList();
                var danhSachMaSize = LstKichThuoc.SelectedItems.Cast<SizeItem>()
                                                 .Select(s => s.MaSize).ToList();
                var donViTinh = (CboDonVi.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Cái";

                var req = new
                {
                    TenSanPham      = TxtTenSanPham.Text.Trim(),
                    MaLoai          = (int)CboLoai.SelectedValue!,
                    MoTa            = string.IsNullOrWhiteSpace(TxtMoTa.Text) ? null : TxtMoTa.Text.Trim(),
                    DonViTinh       = donViTinh,
                    DanhSachMaMau   = danhSachMaMau,
                    DanhSachMaSize  = danhSachMaSize
                };

                var json    = JsonSerializer.Serialize(req);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", PhienLamViec.Token);

                var resp = await _http.PostAsync("api/sanpham", content);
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
                BtnLuu.Content   = "Thêm Sản Phẩm";
            }
        }

        private void BtnHuy_Click(object sender, RoutedEventArgs e) => DialogResult = false;

        private void HienThiLoi(string msg)
        {
            TxtLoi.Text = msg;
            PanelLoi.Visibility = Visibility.Visible;
        }

        // DTOs nội bộ
        private record LoaiItem(int MaLoai, string TenLoai);
        private record MauItem(int MaMau, string TenMau, string? MaHex);
        private record SizeItem(int MaSize, string TenSize);
        private record ApiResponse(bool ThanhCong, string ThongBao, JsonElement? Data);
    }
}
