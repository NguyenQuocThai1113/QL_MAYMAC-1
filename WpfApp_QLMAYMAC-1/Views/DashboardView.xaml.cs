using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp_QLMAYMAC_1.Views
{
    public partial class DashboardView : UserControl
    {
        private static readonly HttpClient _http = new HttpClient(
            new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (_, _, _, _) => true
            })
        {
            BaseAddress = new Uri("https://localhost:7016/"),
            Timeout = TimeSpan.FromSeconds(15)
        };

        public DashboardView()
        {
            InitializeComponent();
            TxtThoiGianDangNhap.Text = DateTime.Now.ToString("HH:mm  dd/MM/yyyy");
            TxtNguoiDung.Text = $"{PhienLamViec.HoTen} ({PhienLamViec.VaiTro})";
            Loaded += async (_, _) => await TaiThongKeAsync();
        }

        private async Task TaiThongKeAsync()
        {
            try
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", PhienLamViec.Token);

                // G?i song song t?t c? API ?? l?y th?ng kê
                var sanPhamTask = _http.GetFromJsonAsync<List<object>>("api/sanpham");
                var loaiTask = _http.GetFromJsonAsync<List<object>>("api/loaisanpham");
                var nhanVienTask = _http.GetFromJsonAsync<List<object>>("api/nhanvien");
                var loSanXuatTask = _http.GetFromJsonAsync<List<object>>("api/sanphamchitiet");
                var mauSacTask = _http.GetFromJsonAsync<List<object>>("api/mausac");
                var kichThuocTask = _http.GetFromJsonAsync<List<object>>("api/kichthuoc");

                await Task.WhenAll(sanPhamTask, loaiTask, nhanVienTask, loSanXuatTask, mauSacTask, kichThuocTask);

                // C?p nh?t UI
                var dsSanPham = sanPhamTask.Result ?? new List<object>();
                var dsLoai = loaiTask.Result ?? new List<object>();
                var dsNhanVien = nhanVienTask.Result ?? new List<object>();
                var dsLoSanXuat = loSanXuatTask.Result ?? new List<object>();
                var dsMauSac = mauSacTask.Result ?? new List<object>();
                var dsKichThuoc = kichThuocTask.Result ?? new List<object>();

                TxtTongSanPham.Text = dsSanPham.Count.ToString();
                TxtTongLoai.Text = dsLoai.Count.ToString();
                TxtTongNhanVien.Text = dsNhanVien.Count.ToString();
                TxtTongLoSanXuat.Text = dsLoSanXuat.Count.ToString();
                TxtTongMauSac.Text = dsMauSac.Count.ToString();
                TxtTongKichThuoc.Text = dsKichThuoc.Count.ToString();
            }
            catch (HttpRequestException)
            {
                // L?i k?t n?i - hi?n th? 0
                TxtTongSanPham.Text = "0";
                TxtTongLoai.Text = "0";
                TxtTongNhanVien.Text = "0";
                TxtTongLoSanXuat.Text = "0";
                TxtTongMauSac.Text = "0";
                TxtTongKichThuoc.Text = "0";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"L?i t?i th?ng kê: {ex.Message}", "L?i",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                TxtTongSanPham.Text = "—";
                TxtTongLoai.Text = "—";
                TxtTongNhanVien.Text = "—";
                TxtTongLoSanXuat.Text = "—";
                TxtTongMauSac.Text = "—";
                TxtTongKichThuoc.Text = "—";
            }
        }
    }
}
