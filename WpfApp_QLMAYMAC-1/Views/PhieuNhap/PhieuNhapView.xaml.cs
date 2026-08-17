using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using WpfApp_QLMAYMAC_1.Services;

namespace WpfApp_QLMAYMAC_1.Views.PhieuNhap
{
    public partial class PhieuNhapView : UserControl
    {
        public class PhieuNhapDTO { public string MaPhieu { get; set; } = ""; public string LoaiNhanPhieuNhap { get; set; } = ""; public string MaLo { get; set; } = ""; public DateTime ThoiGianLap { get; set; } public string NguoiLap { get; set; } = ""; public string NgayLapText => ThoiGianLap.ToString("dd/MM/yyyy HH:mm"); public List<PhieuNhapChiTietDTO> ChiTiets { get; set; } = new(); }
        public class PhieuNhapChiTietDTO { public string MaSpct { get; set; } = ""; public int SoLuongNhap { get; set; } }
        public class LoKhaDungDTO
        {
            public string MaLo { get; set; } = "";
            public byte TrangThaiSanXuat { get; set; }

            public string TenTrangThaiSanXuat => TrangThaiSanXuat switch
            {
                0 => "Chưa SX",
                1 => "Đang SX",
                2 => "Đang sửa hàng lỗi",
                3 => "Đã sửa xong",
                4 => "Đã SX xong",
                _ => $"Trạng thái {TrangThaiSanXuat}"
            };

            // Hiển thị trong ComboBox: kèm trạng thái để người dùng biết lô nào hợp lệ
            public string HienThi => $"{MaLo} — {TenTrangThaiSanXuat}";
        }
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
            this.Loaded += async (s, e) =>
            {
                PhanQuyenGiaoDien(); // <--- Áp dụng phân quyền khi vừa mở view
                await LoadCombobox();
                LoadDanhSach();
            };
        }

        private void PhanQuyenGiaoDien()
        {
            // 1. Quyền xem màn hình ($XEM_PHIEU = $ADMIN, $KHO, $GIAO_HANG_QL)
            bool coQuyenXem = PhienLamViec.VaiTro == "Admin - Admin" ||
                              PhienLamViec.VaiTro == "Kho - Quản lý" ||
                              PhienLamViec.VaiTro == "Giao hàng - Quản lý";

            RootPanel.IsEnabled = coQuyenXem;

            // 2. Quyền tạo/thao tác phiếu nhập ($ADMIN, $KHO)
            bool coQuyenThaoTac = PhienLamViec.VaiTro == "Admin - Admin" ||
                                  PhienLamViec.VaiTro == "Kho - Quản lý";

            // Khóa/Mở các control form lập phiếu bên phải
            CmbLoaiNhan.IsEnabled = coQuyenThaoTac;
            CmbPhieuGiao.IsEnabled = coQuyenThaoTac;
            CmbMaLo.IsEnabled = coQuyenThaoTac;
            TxtGhiChu.IsEnabled = coQuyenThaoTac;
            CmbChonSPCT.IsEnabled = coQuyenThaoTac;
            TxtSoLuong.IsEnabled = coQuyenThaoTac;
            BtnLuu.IsEnabled = coQuyenThaoTac;

            if (!coQuyenThaoTac)
            {
                BtnLuu.ToolTip = "Chỉ Admin và Quản lý Kho mới có quyền lập phiếu nhập.";
            }
        }

        private async Task LoadCombobox()
        {
            await LoadDanhSachLo();
            await LoadPhieuGiaoThatBai();
        }

        // Lấy trạng thái sản xuất hợp lệ tương ứng với loại nhãn phiếu nhập.
        // 4: Đã sản xuất xong -> Nhập kho thành phẩm
        // 3: Đã sửa xong      -> Nhập kho sau sửa
        // null                -> Nhập kho hàng bị hoàn trả (không ràng buộc)
        private static byte[] TrangThaiSanXuatHopLe(string? loaiNhan) => loaiNhan switch
        {
            "Nhập kho thành phẩm" => new byte[] { 4 },
            "Nhập kho sau sửa" => new byte[] { 3 },
            _ => Array.Empty<byte>()
        };

        private string? LoaiNhanDangChon =>
            (CmbLoaiNhan.SelectedItem as ComboBoxItem)?.Content?.ToString();

        // Nạp danh sách lô khả dụng theo loại nhãn đang chọn
        private async Task LoadDanhSachLo()
        {
            try
            {
                string loaiNhan = LoaiNhanDangChon ?? "";
                var trangThaiHopLe = TrangThaiSanXuatHopLe(loaiNhan);

                var loList = await ApiClient.Instance.GetAsync<Models.ApiResponse<List<LoKhaDungDTO>>>("ChitietLoTonKho/lo");
                if (loList == null || !loList.ThanhCong || loList.Data == null)
                {
                    CmbMaLo.ItemsSource = null;
                    return;
                }

                // KHÔNG ẩn lô nữa: hiển thị tất cả, nhưng đưa các lô hợp lệ lên đầu danh sách.
                // Việc chặn sai trạng thái được thực hiện khi bấm Lưu (và bởi trigger DB).
                var data = loList.Data
                    .OrderByDescending(l => trangThaiHopLe.Contains(l.TrangThaiSanXuat))
                    .ThenBy(l => l.MaLo)
                    .ToList();

                CmbMaLo.ItemsSource = data;

                if (data.Count == 0)
                {
                    TxtThongBao.Text = "⚠ Chưa có lô nào phát sinh trong kho.";
                }
                else if (trangThaiHopLe.Length > 0
                         && !data.Any(l => trangThaiHopLe.Contains(l.TrangThaiSanXuat)))
                {
                    TxtThongBao.Text = $"⚠ Chưa có lô nào ở trạng thái hợp lệ cho '{loaiNhan}'. " +
                                       "Hãy cập nhật Tiến độ Sản xuất của lô ở màn hình 'Lô sản xuất' trước.";
                }
                else
                {
                    TxtThongBao.Text = "";
                }
            }
            catch (Exception ex) { TxtThongBao.Text = "Lỗi tải danh sách lô: " + ex.Message; }
        }

        // Tải danh sách phiếu giao bị "Giao thất bại / Hoàn" (trạng thái 3) để chọn khi Nhập kho hàng hoàn trả
        private async Task LoadPhieuGiaoThatBai()
        {
            try
            {
                var res = await ApiClient.Instance.GetAsync<Models.ApiResponse<List<PhieuGiaoThatBaiDTO>>>("GiaoHang?trangThai=3");
                if (res != null && res.ThanhCong && res.Data != null) CmbPhieuGiao.ItemsSource = res.Data;
            }
            catch (Exception ex) { TxtThongBao.Text = "Lỗi tải danh sách phiếu giao thất bại: " + ex.Message; }
        }

        //private async void LoadDanhSach()
        //{
        //    try
        //    {
        //        string endpoint = "PhieuNhapChitietLo?";
        //        if (DpTuNgay.SelectedDate.HasValue) endpoint += $"tuNgay={DpTuNgay.SelectedDate.Value:yyyy-MM-dd}&";
        //        if (DpDenNgay.SelectedDate.HasValue) endpoint += $"denNgay={DpDenNgay.SelectedDate.Value:yyyy-MM-dd}&";

        //        var res = await ApiClient.Instance.GetAsync<Models.ApiResponse<List<PhieuNhapDTO>>>(endpoint.TrimEnd('?', '&'));
        //        if (res != null && res.ThanhCong) DgPhieuNhap.ItemsSource = res.Data;
        //    }
        //    catch (Exception ex) { TxtThongBao.Text = "Lỗi tải danh sách phiếu nhập: " + ex.Message; }
        //}

        private async void LoadDanhSach()
        {
            try
            {
                string endpoint = "PhieuNhapChitietLo?";
                string tuKhoa = TxtTimKiem.Text.Trim();

                // Nối từ khóa vào URL nếu người dùng có nhập
                if (!string.IsNullOrWhiteSpace(tuKhoa))
                    endpoint += $"tuKhoa={Uri.EscapeDataString(tuKhoa)}&";

                if (DpTuNgay.SelectedDate.HasValue) endpoint += $"tuNgay={DpTuNgay.SelectedDate.Value:yyyy-MM-dd}&";
                if (DpDenNgay.SelectedDate.HasValue) endpoint += $"denNgay={DpDenNgay.SelectedDate.Value:yyyy-MM-dd}&";

                var res = await ApiClient.Instance.GetAsync<Models.ApiResponse<List<PhieuNhapDTO>>>(endpoint.TrimEnd('?', '&'));
                if (res != null && res.ThanhCong) DgPhieuNhap.ItemsSource = res.Data;
            }
            catch (Exception ex) { TxtThongBao.Text = "Lỗi tải danh sách phiếu nhập: " + ex.Message; }
        }


        private void BtnTimKiem_Click(object sender, RoutedEventArgs e) => LoadDanhSach();

        private void TxtTimKiem_KeyDown(object sender, KeyEventArgs e) { if (e.Key == Key.Enter) LoadDanhSach(); }

        private void BtnLamMoi_Click(object sender, RoutedEventArgs e)
        {
            TxtTimKiem.Clear();
            DpTuNgay.SelectedDate = null; DpDenNgay.SelectedDate = null;
            CmbLoaiNhan.SelectedIndex = -1; CmbMaLo.SelectedIndex = -1;
            CmbPhieuGiao.SelectedIndex = -1; TxtGhiChu.Clear();
            CmbChonSPCT.ItemsSource = null;

            // Áp dụng lại quy tắc phân quyền thay vì mở khóa hoàn toàn
            PhanQuyenGiaoDien();
            PanelPhieuGiaoHoanTra.IsEnabled = true;
            DgChiTietPhieu.IsEnabled = true;

            _danhSachChiTiet.Clear(); TxtSoLuong.Clear();
            TxtMaPhieu.Text = "--- PN-ddmmyy-XXX ---";
            TxtThongBao.Text = "";
            LoadDanhSach();
        }

        private async void CmbLoaiNhan_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string loaiNhan = LoaiNhanDangChon ?? "";
            PanelPhieuGiaoHoanTra.Visibility = loaiNhan == "Nhập kho hàng bị hoàn trả"
                ? Visibility.Visible : Visibility.Collapsed;

            // Đổi loại nhãn -> danh sách lô hợp lệ cũng thay đổi
            CmbMaLo.SelectedIndex = -1;
            CmbChonSPCT.ItemsSource = null;
            _danhSachChiTiet.Clear();
            await LoadDanhSachLo();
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

            // Kiểm tra trước xung đột trạng thái sản xuất để tránh lỗi từ trigger DB
            var ttHopLe = TrangThaiSanXuatHopLe(loaiNhan);
            if (ttHopLe.Length > 0 && CmbMaLo.SelectedItem is LoKhaDungDTO loChon && !ttHopLe.Contains(loChon.TrangThaiSanXuat))
            {
                TxtThongBao.Text = $"❌ Xung đột trạng thái: Lô '{loChon.MaLo}' đang ở trạng thái sản xuất {loChon.TrangThaiSanXuat}, " +
                                   $"yêu cầu phải là {string.Join(" hoặc ", ttHopLe)} để lập phiếu '{loaiNhan}'.";
                return;
            }

            // Người lập phiếu phải là nhân viên đang đăng nhập (server yêu cầu NguoiLapId hợp lệ)
            string nguoiLapId = PhienLamViec.MaNhanVien ?? "";
            if (string.IsNullOrWhiteSpace(nguoiLapId))
            {
                TxtThongBao.Text = "❌ Không xác định được mã nhân viên đăng nhập. Vui lòng đăng nhập lại.";
                return;
            }

            try
            {
                BtnLuu.IsEnabled = false;
                TxtThongBao.Text = "⏳ Đang xử lý...";

                var req = new
                {
                    LoaiPhieuNhap = loaiNhan,
                    MaLo = CmbMaLo.SelectedValue.ToString(),
                    NguoiLapId = nguoiLapId,
                    GhiChu = TxtGhiChu.Text,
                    MaPhieuGiaoHoanTra = loaiNhan == "Nhập kho hàng bị hoàn trả" ? CmbPhieuGiao.SelectedValue?.ToString() : null,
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
        private async void DgPhieuNhap_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            CmbLoaiNhan.IsEnabled = false;
            PanelPhieuGiaoHoanTra.IsEnabled = false;
            CmbPhieuGiao.IsEnabled = false;
            CmbMaLo.IsEnabled = false;
            TxtGhiChu.IsEnabled = false;
            CmbChonSPCT.IsEnabled = false;
            TxtSoLuong.IsEnabled = false;
            DgChiTietPhieu.IsEnabled = false;
            TxtThongBao.IsEnabled = false;
            BtnLuu.IsEnabled = false;

            if (DgPhieuNhap.SelectedItem is PhieuNhapDTO row)
            {
                TxtMaPhieu.Text = row.MaPhieu;

                CmbLoaiNhan.SelectionChanged -= CmbLoaiNhan_SelectionChanged;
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

                // 3. TỰ GỌI HÀM TẢI DANH SÁCH LÔ VÀ BẮT BUỘC CHỜ (AWAIT) NÓ TẢI XONG
                await LoadDanhSachLo();

                // 4. BẬT LẠI SỰ KIỆN CHO CmbLoaiNhan
                CmbLoaiNhan.SelectionChanged += CmbLoaiNhan_SelectionChanged;

                // 5. BÂY GIỜ GÁN MÃ LÔ SẼ CHUẨN 100%, KHÔNG BỊ XÓA NỮA
                CmbMaLo.SelectedValue = row.MaLo;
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