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

        // D? li?u ban ??u t? danh sách (truy?n vào ?? ?i?n form nhanh)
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
                HienThiLoi($"Khong tai duoc danh sach loai: {ex.Message}");
            }
        }

        private async void BtnLuu_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtTenSanPham.Text))
            { HienThiLoi("Ten san pham khong duoc de trong."); return; }
            if (CboLoai.SelectedValue == null)
            { HienThiLoi("Vui long chon loai san pham."); return; }

            PanelLoi.Visibility = Visibility.Collapsed;
            BtnLuu.IsEnabled    = false;
            BtnLuu.Content      = "Dang luu...";

            try
            {
                var donViTinh = (CboDonVi.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Cai";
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
                    MessageBox.Show(body.ThongBao, "Thanh cong",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    DialogResult = true;
                }
                else
                {
                    HienThiLoi(body?.ThongBao ?? "Loi khong xac dinh.");
                }
            }
            catch (Exception ex)
            {
                HienThiLoi($"Loi ket noi: {ex.Message}");
            }
            finally
            {
                BtnLuu.IsEnabled = true;
                BtnLuu.Content   = "Luu Thay Doi";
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
