using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows;

namespace WpfApp_QLMAYMAC_1.Views.SanXuatKho
{
    public partial class TaoLoSanXuatDialog : Window
    {
        private readonly HttpClient _http;
        private List<SanPhamItem> _dsSanPham = new();
        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            Converters = { new DateOnlyJsonConverter() }
        };

        public TaoLoSanXuatDialog(HttpClient http)
        {
            InitializeComponent();
            _http = http;
            DpNgaySanXuat.SelectedDate = DateTime.Today;
            Loaded += async (_, _) => await TaiDanhSachAsync();
        }

        private async Task TaiDanhSachAsync()
        {
            try
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", PhienLamViec.Token);
                var ds = await _http.GetFromJsonAsync<List<SanPhamItem>>("api/sanpham");
                _dsSanPham = ds?.Where(s => s.TrangThai == "Đang kinh doanh").ToList() ?? new();
                CboSanPham.ItemsSource = _dsSanPham;
            }
            catch (Exception ex) { HienThiLoi($"Không tải được danh sách: {ex.Message}"); }
        }

        private async void CboSanPham_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            CboMau.ItemsSource = null;
            CboSize.ItemsSource = null;
            if (CboSanPham.SelectedValue is not int maSP) return;
            try
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", PhienLamViec.Token);
                var sp = await _http.GetFromJsonAsync<JsonElement>($"api/sanpham/{maSP}");
                if (sp.TryGetProperty("danhSachMau", out var mauArr))
                    CboMau.ItemsSource = mauArr.EnumerateArray()
                        .Select(m => new MauItem { MaMau = m.GetProperty("maMau").GetInt32(), TenMau = GetStr(m, "tenMau") ?? "" })
                        .ToList();
                if (sp.TryGetProperty("danhSachSize", out var sizeArr))
                    CboSize.ItemsSource = sizeArr.EnumerateArray()
                        .Select(s => new SizeItem { MaSize = s.GetProperty("maSize").GetInt32(), TenSize = GetStr(s, "tenSize") ?? "" })
                        .ToList();
            }
            catch { }
        }

        private async void BtnLuu_Click(object sender, RoutedEventArgs e)
        {
            if (CboSanPham.SelectedValue is not int maSP) { HienThiLoi("Vui lòng chọn sản phẩm."); return; }
            if (CboMau.SelectedValue is not int maMau)    { HienThiLoi("Vui lòng chọn màu sắc."); return; }
            if (CboSize.SelectedValue is not int maSize)  { HienThiLoi("Vui lòng chọn kích thước."); return; }
            if (DpNgaySanXuat.SelectedDate is null)       { HienThiLoi("Vui lòng chọn ngày sản xuất."); return; }
            if (!int.TryParse(TxtSoLuong.Text.Trim(), out int soLuong) || soLuong <= 0)
            { HienThiLoi("Số lượng phải là số nguyên dương."); return; }

            PanelLoi.Visibility = System.Windows.Visibility.Collapsed;
            BtnLuu.IsEnabled = false; BtnLuu.Content = "Đang lưu...";
            try
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", PhienLamViec.Token);
                var req = new
                {
                    MaSanPham      = maSP,
                    MaMau          = maMau,
                    MaSize         = maSize,
                    NgaySanXuat    = DateOnly.FromDateTime(DpNgaySanXuat.SelectedDate!.Value),
                    SoLuongSanXuat = soLuong,
                    NguoiSanXuatId = PhienLamViec.MaNhanVien,
                    GhiChu         = string.IsNullOrWhiteSpace(TxtGhiChu.Text) ? null : TxtGhiChu.Text.Trim()
                };
                
                var json = JsonSerializer.Serialize(req, _jsonOptions);
                var resp = await _http.PostAsync("api/sanphamchitiet",
                    new StringContent(json, Encoding.UTF8, "application/json"));
                
                // Đọc response body trước
                var bodyText = await resp.Content.ReadAsStringAsync();
                
                // Kiểm tra nếu response không phải JSON
                if (string.IsNullOrWhiteSpace(bodyText) || bodyText.TrimStart()[0] != '{')
                {
                    HienThiLoi($"Lỗi server: {(resp.StatusCode == System.Net.HttpStatusCode.Forbidden ? "Bạn không có quyền thực hiện thao tác này." : bodyText.Length > 200 ? bodyText.Substring(0, 200) + "..." : bodyText)}");
                    return;
                }
                
                var body = JsonSerializer.Deserialize<ApiResponse>(bodyText, _jsonOptions);
                
                if (resp.IsSuccessStatusCode && (body?.ThanhCong ?? false))
                {
                    MessageBox.Show(body.ThongBao, "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                    DialogResult = true;
                }
                else 
                {
                    HienThiLoi(body?.ThongBao ?? $"Lỗi: {resp.StatusCode}");
                }
            }
            catch (HttpRequestException ex) 
            { 
                HienThiLoi($"Lỗi kết nối: {ex.Message}"); 
            }
            catch (JsonException ex) 
            { 
                HienThiLoi($"Lỗi phân tích dữ liệu: {ex.Message}"); 
            }
            catch (Exception ex) 
            { 
                HienThiLoi($"Lỗi không xác định: {ex.Message}"); 
            }
            finally { BtnLuu.IsEnabled = true; BtnLuu.Content = "Tạo Lô"; }
        }

        private void BtnHuy_Click(object sender, RoutedEventArgs e) => DialogResult = false;
        private void HienThiLoi(string msg) { TxtLoi.Text = msg; PanelLoi.Visibility = System.Windows.Visibility.Visible; }
        private static string? GetStr(JsonElement e, string key)
            => e.TryGetProperty(key, out var v) ? v.GetString() : null;

        private record SanPhamItem(int MaSanPham, string TenSanPham, string TrangThai);
        
        private class MauItem
        {
            public int MaMau { get; set; }
            public string TenMau { get; set; } = "";
        }
        
        private class SizeItem
        {
            public int MaSize { get; set; }
            public string TenSize { get; set; } = "";
        }
        
        private record ApiResponse(bool ThanhCong, string ThongBao);
    }
    
    // Custom JsonConverter for DateOnly
    public class DateOnlyJsonConverter : JsonConverter<DateOnly>
    {
        public override DateOnly Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            return DateOnly.Parse(reader.GetString()!);
        }

        public override void Write(Utf8JsonWriter writer, DateOnly value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToString("yyyy-MM-dd"));
        }
    }
}
