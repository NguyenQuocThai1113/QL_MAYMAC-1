using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using WpfApp_QLMAYMAC_1.Services;

namespace WpfApp_QLMAYMAC_1.Views.PhieuNhap
{
    public partial class PhieuNhapView : UserControl
    {
        public class PhieuNhapDTO { public string MaPhieu { get; set; } = ""; public string LoaiNhanPhieuNhap { get; set; } = ""; public string MaLo { get; set; } = ""; public DateTime ThoiGianLap { get; set; } public string NguoiLap { get; set; } = ""; public string NgayLapText => ThoiGianLap.ToString("dd/MM/yyyy HH:mm"); public List<PhieuNhapChiTietDTO> ChiTiets { get; set; } = new(); }
        public class PhieuNhapChiTietDTO { public string MaSpct { get; set; } = ""; public int SoLuongNhap { get; set; } }
        public class LoKhaDungDTO { public string MaLo { get; set; } = ""; public byte TrangThaiSanXuat { get; set; } }
        public class ChiTietNhapTam { public string MaSpct { get; set; } = ""; public string TenSpct { get; set; } = ""; public int SoLuong { get; set; } }
        public class SkuTonKhoDTO { public string MaSpct { get; set; } = ""; public string TenSpct { get; set; } = ""; public string TenSanPham { get; set; } = ""; public string TenMau { get; set; } = ""; public string TenSize { get; set; } = ""; }
        public class PhieuGiaoThatBaiDTO { public string MaPhieuGiao { get; set; } = ""; public string MaDonDatHang { get; set; } = ""; public string TenKh { get; set; } = ""; public int TrangThaiGiaoHang { get; set; } }

        // DTO to match /sanphamchitiet/{id} response
        public class SpctDetailDTO { public string MaSpct { get; set; } = ""; public string MaSp { get; set; } = ""; public string TenSanPham { get; set; } = ""; public string TenSpct { get; set; } = ""; }

        private ObservableCollection<ChiTietNhapTam> _danhSachChiTiet = new();
        private List<SkuTonKhoDTO> _listSkuHienTai = new();

        public PhieuNhapView()
        {
            InitializeComponent();
            DgChiTietPhieu.ItemsSource = _danhSachChiTiet;
            this.Loaded += async (s, e) => { await LoadCombobox(); LoadDanhSach(); };
        }

        private async Task LoadCombobox()
        {
            try
            {
                var loList = await ApiClient.Instance.GetAsync<Models.ApiResponse<List<LoKhaDungDTO>>>("ChitietLoTonKho/lo?trangThaiSanXuat=2");
                if (loList != null && loList.ThanhCong && loList.Data != null) CmbMaLo.ItemsSource = loList.Data;
            }
            catch (Exception ex) { TxtThongBao.Text = "Lỗi tải danh sách lô: " + ex.Message; }

            await LoadPhieuGiaoThatBai();
        }

        // Tải danh sách phiếu giao bị "Giao thất bại / Hoàn" (trạng thái 4) để chọn khi Nhập kho hàng hoàn trả
        private async Task LoadPhieuGiaoThatBai()
        {
            try
            {
                var res = await ApiClient.Instance.GetAsync<Models.ApiResponse<List<PhieuGiaoThatBaiDTO>>>("GiaoHang?trangThai=4");
                if (res != null && res.ThanhCong && res.Data != null) CmbPhieuGiao.ItemsSource = res.Data;
            }
            catch (Exception ex) { TxtThongBao.Text = "Lỗi tải danh sách phiếu giao thất bại: " + ex.Message; }
        }

        private async void LoadDanhSach()
        {
            try
            {
                string endpoint = "PhieuNhapChitietLo?";
                if (DpTuNgay.SelectedDate.HasValue) endpoint += $"tuNgay={DpTuNgay.SelectedDate.Value:yyyy-MM-dd}&";
                if (DpDenNgay.SelectedDate.HasValue) endpoint += $"denNgay={DpDenNgay.SelectedDate.Value:yyyy-MM-dd}&";

                var res = await ApiClient.Instance.GetAsync<Models.ApiResponse<List<PhieuNhapDTO>>>(endpoint.TrimEnd('?', '&'));
                if (res != null && res.ThanhCong) DgPhieuNhap.ItemsSource = res.Data;
            }
            catch (Exception ex) { TxtThongBao.Text = "Lỗi tải danh sách phiếu nhập: " + ex.Message; }
        }

        private void BtnTimKiem_Click(object sender, RoutedEventArgs e) => LoadDanhSach();
        private void BtnLamMoi_Click(object sender, RoutedEventArgs e)
        {
            DpTuNgay.SelectedDate = null; DpDenNgay.SelectedDate = null;
            CmbLoaiNhan.SelectedIndex = -1; CmbMaLo.SelectedIndex = -1;
            CmbPhieuGiao.SelectedIndex = -1; TxtGhiChu.Clear();
            CmbChonSPCT.ItemsSource = null;
            _danhSachChiTiet.Clear(); TxtSoLuong.Clear();
            TxtThongBao.Text = "";
            LoadDanhSach();
        }

        private void CmbLoaiNhan_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CmbLoaiNhan.SelectedItem is ComboBoxItem item && item.Content.ToString() == "Nhập kho hàng bị hoàn trả")
                PanelPhieuGiaoHoanTra.Visibility = Visibility.Visible;
            else
                PanelPhieuGiaoHoanTra.Visibility = Visibility.Collapsed;
        }

        private async void CmbMaLo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CmbMaLo.SelectedValue is string maLo)
            {
                _danhSachChiTiet.Clear();
                CmbChonSPCT.ItemsSource = null;
                try
                {
                    var res = await ApiClient.Instance.GetAsync<Models.ApiResponse<List<SkuTonKhoDTO>>>($"ChitietLoTonKho/tonkho?tuKhoa={maLo}");
                    if (res != null && res.ThanhCong && res.Data != null)
                    {
                        _listSkuHienTai = res.Data;
                        foreach (var sku in _listSkuHienTai)
                        {
                            if (string.IsNullOrWhiteSpace(sku.TenSpct))
                                sku.TenSpct = !string.IsNullOrEmpty(sku.TenSanPham) ? $"{sku.TenSanPham} ({sku.TenMau} - {sku.TenSize})" : sku.MaSpct;
                        }
                        CmbChonSPCT.ItemsSource = _listSkuHienTai;
                    }
                }
                catch (Exception ex) { TxtThongBao.Text = "Lỗi tải tồn kho theo lô: " + ex.Message; }
            }
        }

        private void BtnThemChiTiet_Click(object sender, RoutedEventArgs e)
        {
            if (CmbChonSPCT.SelectedValue == null) { TxtThongBao.Text = "Vui lòng chọn SKU cần nhập!"; return; }
            if (!int.TryParse(TxtSoLuong.Text, out int sl) || sl <= 0) { TxtThongBao.Text = "Số lượng nhập không hợp lệ!"; return; }

            string maSpct = CmbChonSPCT.SelectedValue.ToString() ?? "";

            var existing = _danhSachChiTiet.FirstOrDefault(x => x.MaSpct == maSpct);
            if (existing != null) existing.SoLuong += sl;
            else _danhSachChiTiet.Add(new ChiTietNhapTam { MaSpct = maSpct, TenSpct = ((SkuTonKhoDTO)CmbChonSPCT.SelectedItem).TenSpct, SoLuong = sl });

            DgChiTietPhieu.Items.Refresh();
            TxtSoLuong.Clear();
            TxtThongBao.Text = "";
        }

        // Xóa 1 SKU khỏi danh sách tạm bằng nút trên từng dòng (icon thùng rác)
        private void BtnXoaChiTiet_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is ChiTietNhapTam item)
            {
                XoaChiTietKhoiDanhSach(item);
            }
        }

 

        private void XoaChiTietKhoiDanhSach(ChiTietNhapTam item)
        {
            if (MessageBox.Show($"Xác nhận xóa SKU '{item.TenSpct}' khỏi danh sách phiếu nhập?", "Xác nhận xóa",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                _danhSachChiTiet.Remove(item);
                TxtThongBao.Text = $"Đã xóa '{item.TenSpct}' khỏi danh sách phiếu nhập.";
            }
        }

        private async void BtnLuu_Click(object sender, RoutedEventArgs e)
        {
            if (CmbLoaiNhan.SelectedItem == null || CmbMaLo.SelectedValue == null || !_danhSachChiTiet.Any())
            {
                TxtThongBao.Text = "Vui lòng điền đủ loại nhãn, chọn lô và thêm chi tiết!"; return;
            }

            string loaiNhan = ((ComboBoxItem)CmbLoaiNhan.SelectedItem).Content.ToString() ?? "";

            if (loaiNhan == "Nhập kho hàng bị hoàn trả" && CmbPhieuGiao.SelectedValue == null)
            {
                TxtThongBao.Text = "Vui lòng chọn Mã Phiếu Giao (Thất bại) tương ứng!"; return;
            }

            try
            {
                BtnLuu.IsEnabled = false;
                TxtThongBao.Text = "⏳ Đang xử lý...";

                var req = new
                {
                    LoaiPhieuNhap = loaiNhan,
                    MaLo = CmbMaLo.SelectedValue.ToString(),
                    NguoiLapId = PhienLamViec.MaNhanVien ?? "NV001",
                    GhiChu = TxtGhiChu.Text,
                    ChiTiets = _danhSachChiTiet.Select(x => new { MaSpct = x.MaSpct, SoLuong = x.SoLuong }).ToList()
                };

                var res = await ApiClient.Instance.PostAsync<object, Models.ApiResponse<object>>("PhieuNhapChitietLo", req);
                if (res != null && res.ThanhCong) 
                { 
                    BtnLamMoi_Click(null!, null!); 
                    TxtThongBao.Text = "✔ " + res.ThongBao; 
                }
                else 
                {
                    // Hiện thị thông báo lỗi chi tiết từ server
                    string errorMsg = res?.ThongBao ?? "Lỗi không xác định từ server!";
                    TxtThongBao.Text = "❌ " + errorMsg;
                    
                    // Log lỗi để debug
                    System.Diagnostics.Debug.WriteLine($"[API Error] {errorMsg}");
                }
            }
            catch (HttpRequestException httpEx)
            {
                // Lỗi kết nối HTTP
                string errorMsg = $"Lỗi kết nối: {httpEx.Message}";
                if (httpEx.InnerException != null)
                    errorMsg += $"\n{httpEx.InnerException.Message}";
                TxtThongBao.Text = "❌ " + errorMsg;
                System.Diagnostics.Debug.WriteLine($"[HTTP Error] {errorMsg}");
            }
            catch (TaskCanceledException timeoutEx)
            {
                // Timeout
                TxtThongBao.Text = "❌ Yêu cầu vượt quá thời gian chờ. Server không phản hồi.";
                System.Diagnostics.Debug.WriteLine($"[Timeout Error] {timeoutEx.Message}");
            }
            catch (Exception ex)
            {
                // Lỗi chung
                string errorMsg = $"Lỗi: {ex.GetType().Name} - {ex.Message}";
                if (ex.InnerException != null)
                    errorMsg += $"\nChi tiết: {ex.InnerException.Message}";
                TxtThongBao.Text = "❌ " + errorMsg;
                System.Diagnostics.Debug.WriteLine($"[Exception] {errorMsg}");
            }
            finally 
            { 
                BtnLuu.IsEnabled = true; 
            }
        }

        // --- UPDATED: Use product-detail API to get TenSpct when not available locally ---
        private void DgPhieuNhap_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DgPhieuNhap.SelectedItem is PhieuNhapDTO row)
            {
                // Set Loại phiếu
                bool found = false;
                for (int i = 0; i < CmbLoaiNhan.Items.Count; i++)
                {
                    if (CmbLoaiNhan.Items[i] is ComboBoxItem cb && cb.Content.ToString() == row.LoaiNhanPhieuNhap)
                    {
                        CmbLoaiNhan.SelectedIndex = i; found = true; break;
                    }
                }
                if (!found) CmbLoaiNhan.SelectedIndex = -1;

                PanelPhieuGiaoHoanTra.Visibility = row.LoaiNhanPhieuNhap == "Nhập kho hàng bị hoàn trả" ? Visibility.Visible : Visibility.Collapsed;

                // Select MaLo (this will trigger loading of SKUs)
                CmbMaLo.SelectedValue = row.MaLo;

                // Populate chi tiết phiếu after allowing SKU load to complete
                System.Windows.Threading.Dispatcher.CurrentDispatcher.BeginInvoke(new Action(async () =>
                {
                    try { await Task.Delay(250); } catch { }

                    _danhSachChiTiet.Clear();
                    if (row.ChiTiets != null)
                    {
                        foreach (var ct in row.ChiTiets)
                        {
                            string ten = ct.MaSpct;

                            // Try local SKU list first
                            var sku = _listSkuHienTai.FirstOrDefault(s => s.MaSpct == ct.MaSpct);
                            if (sku != null)
                            {
                                ten = !string.IsNullOrWhiteSpace(sku.TenSpct) ? sku.TenSpct : sku.MaSpct;
                            }
                            else
                            {
                                // Fallback: call API to fetch SanPhamChiTiet detail for TenSpct
                                try
                                {
                                    var spct = await ApiClient.Instance.GetAsync<SpctDetailDTO>($"sanphamchitiet/{ct.MaSpct}");
                                    if (spct != null)
                                    {
                                        if (!string.IsNullOrWhiteSpace(spct.TenSpct)) ten = spct.TenSpct;
                                        else if (!string.IsNullOrWhiteSpace(spct.TenSanPham)) ten = spct.TenSanPham;
                                    }
                                }
                                catch (Exception ex)
                                {
                                    System.Diagnostics.Debug.WriteLine($"Không lấy được tên sản phẩm chi tiết cho {ct.MaSpct}: {ex.Message}");
                                }
                            }

                            _danhSachChiTiet.Add(new ChiTietNhapTam { MaSpct = ct.MaSpct, TenSpct = ten, SoLuong = ct.SoLuongNhap });
                        }
                    }
                    DgChiTietPhieu.Items.Refresh();
                    TxtThongBao.Text = $"Đang xem phiếu: {row.MaPhieu}";
                }));
            }
        }
    }
}