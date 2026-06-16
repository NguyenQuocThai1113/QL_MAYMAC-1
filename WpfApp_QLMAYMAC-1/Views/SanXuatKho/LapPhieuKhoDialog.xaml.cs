using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Windows;

namespace WpfApp_QLMAYMAC_1.Views.SanXuatKho
{
    public partial class LapPhieuKhoDialog : Window
    {
        private readonly HttpClient _http;
        private readonly bool _laNhap; // true = nhập kho, false = xuất kho

        public LapPhieuKhoDialog(HttpClient http, bool laNhap)
        {
            InitializeComponent();
            _http   = http;
            _laNhap = laNhap;

            if (laNhap)
            {
                TxtTieuDe.Text = "📥  Lập Phiếu Nhập Kho";
                Title = "Lập Phiếu Nhập Kho";
                CboLoaiPhieu.Items.Add("Nhập sản xuất");
                CboLoaiPhieu.Items.Add("Nhập sau sửa lỗi");
                CboLoaiPhieu.SelectedIndex = 0;
            }
            else
            {
                TxtTieuDe.Text = "📤  Lập Phiếu Xuất Kho";
                Title = "Lập Phiếu Xuất Kho";
                CboLoaiPhieu.Items.Add("Xuất sửa lỗi");
                CboLoaiPhieu.SelectedIndex = 0;
                CboLoaiPhieu.IsEnabled = false;
            }

            Loaded += async (_, _) => await TaiDanhSachLoAsync();
        }

        private async Task TaiDanhSachLoAsync()
        {
            try
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", PhienLamViec.Token);
                var ds = await _http.GetFromJsonAsync<List<JsonElement>>("api/sanphamchitiet");
                var items = (ds ?? new()).Select(j => new LoHienThi
                {
                    MaChiTiet  = j.TryGetProperty("maChiTiet",  out var mc) ? mc.GetInt32()   : 0,
                    TenHienThi = $"#{(j.TryGetProperty("maChiTiet", out var mc2) ? mc2.GetInt32() : 0)}  {GetStr(j, "tenSanPham")}  [{GetStr(j, "tenMau")} / {GetStr(j, "tenSize")}]  ({GetStr(j, "trangThaiKiemDinh")})"
                }).ToList();
                CboLo.ItemsSource = items;
            }
            catch (Exception ex) { HienThiLoi($"Không tải được danh sách lô: {ex.Message}"); }
        }

        private async void BtnLuu_Click(object sender, RoutedEventArgs e)
        {
            if (CboLo.SelectedValue is not int maChiTiet) { HienThiLoi("Vui lòng chọn lô sản xuất."); return; }
            if (!int.TryParse(TxtSoLuong.Text.Trim(), out int soLuong) || soLuong <= 0)
            { HienThiLoi("Số lượng phải là số nguyên dương."); return; }

            PanelLoi.Visibility = Visibility.Collapsed;
            BtnLuu.IsEnabled = false; BtnLuu.Content = "Đang lưu...";
            try
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", PhienLamViec.Token);

                string endpoint;
                object req;

                if (_laNhap)
                {
                    endpoint = "api/kho/nhapkho";
                    req = new
                    {
                        MaChiTiet  = maChiTiet,
                        LoaiPhieu  = CboLoaiPhieu.SelectedItem?.ToString() ?? "Nhập sản xuất",
                        SoLuong    = soLuong,
                        NguoiLapId = PhienLamViec.MaNhanVien,
                        GhiChu     = string.IsNullOrWhiteSpace(TxtGhiChu.Text) ? null : TxtGhiChu.Text.Trim()
                    };
                }
                else
                {
                    endpoint = "api/kho/xuatkho";
                    req = new
                    {
                        MaChiTiet  = maChiTiet,
                        SoLuong    = soLuong,
                        NguoiLapId = PhienLamViec.MaNhanVien,
                        GhiChu     = string.IsNullOrWhiteSpace(TxtGhiChu.Text) ? null : TxtGhiChu.Text.Trim()
                    };
                }

                var resp = await _http.PostAsync(endpoint,
                    new StringContent(JsonSerializer.Serialize(req), Encoding.UTF8, "application/json"));
                var body = await resp.Content.ReadFromJsonAsync<ApiResponse>();
                if (resp.IsSuccessStatusCode && (body?.ThanhCong ?? false))
                {
                    MessageBox.Show(body.ThongBao, "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                    DialogResult = true;
                }
                else HienThiLoi(body?.ThongBao ?? "Lỗi không xác định.");
            }
            catch (Exception ex) { HienThiLoi($"Lỗi kết nối: {ex.Message}"); }
            finally { BtnLuu.IsEnabled = true; BtnLuu.Content = "Lập Phiếu"; }
        }

        private void BtnHuy_Click(object sender, RoutedEventArgs e) => DialogResult = false;
        private void HienThiLoi(string msg) { TxtLoi.Text = msg; PanelLoi.Visibility = Visibility.Visible; }
        private static string? GetStr(JsonElement e, string key)
            => e.TryGetProperty(key, out var v) && v.ValueKind != JsonValueKind.Null ? v.GetString() : null;

        private record ApiResponse(bool ThanhCong, string ThongBao);

        private class LoHienThi
        {
            public int    MaChiTiet  { get; set; }
            public string TenHienThi { get; set; } = "";
        }
    }
}
