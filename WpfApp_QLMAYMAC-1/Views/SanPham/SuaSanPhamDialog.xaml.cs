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

        public SuaSanPhamDialog(HttpClient http, int maSanPham)
        {
            InitializeComponent();
            _http      = http;
            _maSanPham = maSanPham;
            Loaded += async (_, _) => await TaiDuLieuAsync();
        }

        // ── Tải đầy đủ thông tin sản phẩm + danh sách màu/size từ API ──
        private async Task TaiDuLieuAsync()
        {
            try
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", PhienLamViec.Token);

                // Gọi song song: chi tiết SP + danh sách màu + danh sách size + danh sách loại
                var spTask    = _http.GetFromJsonAsync<JsonElement>($"api/sanpham/{_maSanPham}");
                var mauTask   = _http.GetFromJsonAsync<List<MauItem>>("api/mausac");
                var sizeTask  = _http.GetFromJsonAsync<List<SizeItem>>("api/kichthuoc");
                var loaiTask  = _http.GetFromJsonAsync<List<LoaiItem>>("api/loaisanpham");

                await Task.WhenAll(spTask, mauTask, sizeTask, loaiTask);

                var sp       = spTask.Result;
                var dsMau    = mauTask.Result  ?? new();
                var dsSize   = sizeTask.Result ?? new();
                var dsLoai   = loaiTask.Result ?? new();

                // ── Điền thông tin cơ bản ──────────────────────────────
                TxtMaSanPham.Text      = sp.GetProperty("maSanPham").GetInt32().ToString();
                TxtTenSanPham.Text     = GetStr(sp, "tenSanPham") ?? "";
                TxtMoTa.Text           = GetStr(sp, "moTa")       ?? "";
                ChkTrangThai.IsChecked = GetStr(sp, "trangThai") == "Đang kinh doanh";

                // ── Loại sản phẩm ─────────────────────────────────────
                CboLoai.ItemsSource   = dsLoai;
                int maLoai = sp.GetProperty("maLoai").GetInt32();
                CboLoai.SelectedValue = maLoai;

                // ── Đơn vị tính ───────────────────────────────────────
                string donVi = GetStr(sp, "donViTinh") ?? "Cai";
                foreach (ComboBoxItem item in CboDonVi.Items)
                {
                    if (item.Content?.ToString() == donVi)
                    { CboDonVi.SelectedItem = item; break; }
                }
                if (CboDonVi.SelectedItem == null) CboDonVi.SelectedIndex = 0;

                // ── Màu sắc: bind toàn bộ, chọn những cái SP đang có ─
                LstMauSac.ItemsSource = dsMau;

                HashSet<int> maMauHienTai = new();
                if (sp.TryGetProperty("danhSachMau", out var dsMauJson))
                    foreach (var m in dsMauJson.EnumerateArray())
                        maMauHienTai.Add(m.GetProperty("maMau").GetInt32());

                foreach (MauItem mau in dsMau)
                    if (maMauHienTai.Contains(mau.MaMau))
                        LstMauSac.SelectedItems.Add(mau);

                // ── Kích thước: bind toàn bộ, chọn những cái SP đang có
                LstKichThuoc.ItemsSource = dsSize;

                HashSet<int> maSizeHienTai = new();
                if (sp.TryGetProperty("danhSachSize", out var dsSizeJson))
                    foreach (var s in dsSizeJson.EnumerateArray())
                        maSizeHienTai.Add(s.GetProperty("maSize").GetInt32());

                foreach (SizeItem size in dsSize)
                    if (maSizeHienTai.Contains(size.MaSize))
                        LstKichThuoc.SelectedItems.Add(size);
            }
            catch (Exception ex)
            {
                HienThiLoi($"Loi tai du lieu: {ex.Message}");
            }
        }

        // ── Lưu thay đổi ─────────────────────────────────────────────────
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
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", PhienLamViec.Token);

                var danhSachMaMau  = LstMauSac.SelectedItems.Cast<MauItem>()
                                               .Select(m => m.MaMau).ToList();
                var danhSachMaSize = LstKichThuoc.SelectedItems.Cast<SizeItem>()
                                                  .Select(s => s.MaSize).ToList();
                var donViTinh = (CboDonVi.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Cai";

                var req = new
                {
                    TenSanPham     = TxtTenSanPham.Text.Trim(),
                    MaLoai         = (int)CboLoai.SelectedValue!,
                    MoTa           = string.IsNullOrWhiteSpace(TxtMoTa.Text) ? null : TxtMoTa.Text.Trim(),
                    DonViTinh      = donViTinh,
                    TrangThai      = ChkTrangThai.IsChecked == true,
                    DanhSachMaMau  = danhSachMaMau,
                    DanhSachMaSize = danhSachMaSize
                };

                var json    = JsonSerializer.Serialize(req);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var resp    = await _http.PutAsync($"api/sanpham/{_maSanPham}", content);
                var body    = await resp.Content.ReadFromJsonAsync<ApiResponse>();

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

        private static string? GetStr(JsonElement el, string prop)
            => el.TryGetProperty(prop, out var v) && v.ValueKind == JsonValueKind.String
               ? v.GetString() : null;

        // ── DTOs nội bộ ───────────────────────────────────────────────────
        private class LoaiItem { public int MaLoai { get; set; } public string TenLoai { get; set; } = ""; }
        private class MauItem  { public int MaMau  { get; set; } public string TenMau  { get; set; } = ""; }
        private class SizeItem { public int MaSize { get; set; } public string TenSize { get; set; } = ""; }
        private record ApiResponse(bool ThanhCong, string ThongBao);
    }
}
