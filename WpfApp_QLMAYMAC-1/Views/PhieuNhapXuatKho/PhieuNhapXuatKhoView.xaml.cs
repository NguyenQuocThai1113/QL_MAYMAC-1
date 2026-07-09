using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using WpfApp_QLMAYMAC_1.Services;

namespace WpfApp_QLMAYMAC_1.Views.NhapXuatKho
{
    public partial class NhapXuatKhoView : UserControl
    {
        // =========================================================================
        // 1. CÁC WRAPPER DTO KHỚP CHUẨN JSON BACKEND
        // =========================================================================
        public class PhieuNhapListResponse { public bool ThanhCong { get; set; } public List<PhieuNhapDTO> Data { get; set; } = new List<PhieuNhapDTO>(); }
        public class PhieuXuatListResponse { public bool ThanhCong { get; set; } public List<PhieuXuatDTO> Data { get; set; } = new List<PhieuXuatDTO>(); }
        public class LoListResponse { public bool ThanhCong { get; set; } public List<LoComboDTO> Data { get; set; } = new List<LoComboDTO>(); }
        public class ApiResponseDTO { public bool ThanhCong { get; set; } public string ThongBao { get; set; } = ""; }

        // =========================================================================
        // 2. DATA MODELS HIỂN THỊ TRÊN DATA GRID (KHỚP 100% JSON GET CỦA BẠN)
        // =========================================================================
        public class PhieuNhapDTO
        {
            public string MaPhieu { get; set; } = "";         // Khớp "maPhieu"
            public string LoaiPhieuNhap { get; set; } = "";   // Khớp "loaiPhieuNhap"
            public string MaLo { get; set; } = "";            // Khớp "maLo"
            public DateTime NgayLap { get; set; }             // Khớp "ngayLap"
            public string NguoiLap { get; set; } = "";        // Khớp "nguoiLap"
            public List<ChiTietPhieuDTO>? ChiTiets { get; set; } // Khớp "chiTiets"

            // --- THUỘC TÍNH PHỤ TRỢ ĐỂ BINDING LÊN GIAO DIỆN XAML CŨ ---
            public string MaPhieuNhap => MaPhieu;
            public string NgayNhapText => NgayLap.ToString("dd/MM/yyyy HH:mm");
            public string NguoiNhap => NguoiLap;
            public int TongSoLuong => ChiTiets?.Sum(x => x.SoLuong) ?? 0; // Tự động cộng dồn
        }

        public class PhieuXuatDTO
        {
            public string MaPhieu { get; set; } = "";         // Khớp "maPhieu"
            public string LoaiPhieuXuat { get; set; } = "";   // Khớp "loaiPhieuXuat"
            public string MaLo { get; set; } = "";            // Khớp "maLo"
            public DateTime NgayLap { get; set; }             // Khớp "ngayLap"
            public string NguoiLap { get; set; } = "";        // Khớp "nguoiLap"
            public List<ChiTietPhieuDTO>? ChiTiets { get; set; } // Khớp "chiTiets"

            // --- THUỘC TÍNH PHỤ TRỢ ĐỂ BINDING LÊN GIAO DIỆN XAML CŨ ---
            public string MaPhieuXuat => MaPhieu;
            public string NgayXuatText => NgayLap.ToString("dd/MM/yyyy HH:mm");
            public string NguoiXuat => NguoiLap;
            public string MaThamChieu => MaLo;
            public int TongSoLuong => ChiTiets?.Sum(x => x.SoLuong) ?? 0; // Tự động cộng dồn
        }

        public class ChiTietPhieuDTO
        {
            public string MaSpct { get; set; } = "";
            public int SoLuong { get; set; }

            // Biến này được Frontend tự điền bằng cách tra cứu trong danh sách SKU
            public string TenSpct { get; set; } = "";
        }

        public class LoComboDTO { public string MaLo { get; set; } = ""; public string MaDonHang { get; set; } = ""; public string Display => $"{MaLo} (Đơn: {MaDonHang})"; }
        public class SanPhamChiTietComboDTO { public string MaSpct { get; set; } = ""; public string TenSpct { get; set; } = ""; }

        // --- BỔ SUNG DTO HỨNG DANH SÁCH SKU CỦA LÔ SẢN XUẤT ---
        public class LoDetailResponse
        {
            public bool ThanhCong { get; set; }
            public LoDetailData Data { get; set; } = new LoDetailData();
        }

        public class LoDetailData
        {
            public string MaLo { get; set; } = "";
            public List<ChiTietLoSKUDTO> ChiTietLos { get; set; } = new List<ChiTietLoSKUDTO>();
        }

        public class ChiTietLoSKUDTO
        {
            public string MaSpct { get; set; } = "";
            public string TenSpct { get; set; } = "";
        }

        // =========================================================================
        // 3. DTO GỬI LÊN SERVER TẠO PHIẾU (KHỚP 100% JSON POST CỦA BẠN)
        // =========================================================================
        public class TaoPhieuNhapRequest
        {
            public string MaLo { get; set; } = "";
            public string LoaiPhieuNhap { get; set; } = "Nhập kho thành phẩm";
            public string NguoiLapId { get; set; } = "";
            public List<ChiTietReq> ChiTiets { get; set; } = new List<ChiTietReq>();
        }

        public class TaoPhieuXuatRequest
        {
            public string MaLo { get; set; } = "";
            public string LoaiPhieuXuat { get; set; } = "Xuất kho giao hàng";
            public string NguoiLapId { get; set; } = "";
            public List<ChiTietReq> ChiTiets { get; set; } = new List<ChiTietReq>();
        }

        public class ChiTietReq
        {
            public string MaSpct { get; set; } = "";
            public int SoLuong { get; set; }
        }

        // =========================================================================
        // 4. BIẾN TOÀN CỤC & KHỞI TẠO
        // =========================================================================
        private ObservableCollection<ChiTietPhieuDTO> _tempNhapList = new ObservableCollection<ChiTietPhieuDTO>();
        private ObservableCollection<ChiTietPhieuDTO> _tempXuatList = new ObservableCollection<ChiTietPhieuDTO>();
        private List<SanPhamChiTietComboDTO> _allSPCT = new List<SanPhamChiTietComboDTO>();
        private string _selectedMaPhieuXuat = "";

        public NhapXuatKhoView()
        {
            InitializeComponent();
            DgChiTietNhap.ItemsSource = _tempNhapList;
            DgChiTietXuat.ItemsSource = _tempXuatList;

            this.Loaded += async (s, e) =>
            {
                await LoadComboboxChung();
                LoadDanhSachPhieuNhap();
                LoadDanhSachPhieuXuat();
            };
        }

        private async Task LoadComboboxChung()
        {
            try
            {
                var tLo = ApiClient.Instance.GetAsync<LoListResponse>("loSanXuat");
                var tSPCT = ApiClient.Instance.GetAsync<List<SanPhamChiTietComboDTO>>("SanPhamChiTiet");

                await Task.WhenAll(tLo, tSPCT);

                if (tLo.Result != null && tLo.Result.ThanhCong)
                {
                    CmbLoSXNhap.ItemsSource = tLo.Result.Data;
                    CmbLoSXXuat.ItemsSource = tLo.Result.Data;
                }
                if (tSPCT.Result != null)
                {
                    _allSPCT = tSPCT.Result;
                    CmbSKUNhap.ItemsSource = _allSPCT;
                    CmbSKUXuat.ItemsSource = _allSPCT;
                }
            }
            catch (Exception ex) { ShowMsg(TxtThongBaoNhap, "Lỗi tải dữ liệu mẫu: " + ex.Message, true); }
        }

        private void TabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.Source is TabControl)
            {
                if (DgPhieuNhap != null && DgPhieuXuat != null)
                {
                    LoadDanhSachPhieuNhap();
                    LoadDanhSachPhieuXuat();
                }
            }
        }

        // =========================================================================
        // 5. NGHIỆP VỤ TAB 1: PHIẾU NHẬP KHO (GET, POST /api/PhieuNhapKho)
        // =========================================================================
        private async void LoadDanhSachPhieuNhap()
        {
            try
            {
                string kw = TxtTimKiemNhap.Text.Trim();
                string endpoint = "PhieuNhapKho" + (!string.IsNullOrEmpty(kw) ? $"?tuKhoa={Uri.EscapeDataString(kw)}" : "");

                var res = await ApiClient.Instance.GetAsync<PhieuNhapListResponse>(endpoint);
                if (res != null && res.ThanhCong) DgPhieuNhap.ItemsSource = res.Data;
                else if (res == null)
                {
                    var raw = await ApiClient.Instance.GetAsync<List<PhieuNhapDTO>>(endpoint);
                    if (raw != null) DgPhieuNhap.ItemsSource = raw;
                }
            }
            catch (Exception ex) { ShowMsg(TxtThongBaoNhap, "Lỗi tải phiếu nhập: " + GetDeepError(ex), true); }
        }

        private void BtnTimKiemNhap_Click(object sender, RoutedEventArgs e) => LoadDanhSachPhieuNhap();
        private void TxtTimKiemNhap_KeyDown(object sender, KeyEventArgs e) { if (e.Key == Key.Enter) LoadDanhSachPhieuNhap(); }
        private void BtnLamMoiNhap_Click(object sender, RoutedEventArgs e) { TxtTimKiemNhap.Clear(); LoadDanhSachPhieuNhap(); LamTrongFormNhap(); }

        private void DgPhieuNhap_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DgPhieuNhap.SelectedItem is PhieuNhapDTO row)
            {
                TxtMaPhieuNhap.Text = row.MaPhieu;
                DpNgayNhap.SelectedDate = row.NgayLap;
                CmbLoSXNhap.SelectedValue = row.MaLo;

                _tempNhapList.Clear();
                if (row.ChiTiets != null)
                {
                    foreach (var item in row.ChiTiets)
                    {
                        // Tra cứu Tên SKU từ danh sách tổng đã tải
                        var found = _allSPCT.FirstOrDefault(x => x.MaSpct == item.MaSpct);
                        item.TenSpct = found != null ? found.TenSpct : $"SKU: {item.MaSpct}";
                        _tempNhapList.Add(item);
                    }
                }

                PanelThemSKUNhap.Visibility = Visibility.Collapsed;
                BtnLuuPhieuNhap.IsEnabled = false;
                BtnLuuPhieuNhap.Background = Brushes.Gray;
                ShowMsg(TxtThongBaoNhap, $"Đang xem chi tiết phiếu nhập: {row.MaPhieu}", false);
            }
        }

        private void BtnMoiNhap_Click(object sender, RoutedEventArgs e) => LamTrongFormNhap();

        private void LamTrongFormNhap()
        {
            CmbSKUNhap.ItemsSource = null; // Khóa không cho chọn SKU khi chưa chọn Lô Sản Xuất
            DgPhieuNhap.SelectedItem = null;
            TxtMaPhieuNhap.Text = "--- Tự động tạo ---";
            DpNgayNhap.SelectedDate = DateTime.Now;
            CmbLoSXNhap.SelectedIndex = -1;
            TxtGhiChuNhap.Clear();
            _tempNhapList.Clear();
            TxtSoLuongNhap.Clear();

            PanelThemSKUNhap.Visibility = Visibility.Visible;
            BtnLuuPhieuNhap.IsEnabled = true;
            BtnLuuPhieuNhap.Background = new SolidColorBrush(Color.FromRgb(22, 163, 74));
            ShowMsg(TxtThongBaoNhap, "Chọn Lô và thêm SKU để lập phiếu nhập mới.", false);
        }

        // =========================================================================
        // SỰ KIỆN: CHỌN LÔ SẢN XUẤT -> TỰ ĐỘNG LỌC SKU THUỘC LÔ ĐÓ VÀO COMBOBOX
        // =========================================================================
        private async void CmbLoSXNhap_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CmbLoSXNhap.SelectedValue == null) return;

            string maLoChon = CmbLoSXNhap.SelectedValue.ToString() ?? "";
            if (string.IsNullOrEmpty(maLoChon)) return;

            try
            {
                ShowMsg(TxtThongBaoNhap, $"⏳ Đang lọc danh sách SKU thuộc Lô '{maLoChon}'...", false);

                // 1. Gọi API lấy chi tiết của Lô Sản Xuất được chọn
                var res = await ApiClient.Instance.GetAsync<LoDetailResponse>($"LoSanXuat/{maLoChon}");

                if (res != null && res.ThanhCong && res.Data != null && res.Data.ChiTietLos != null)
                {
                    // 2. Chuyển đổi sang định dạng của ComboBox SKU
                    var skuInLo = res.Data.ChiTietLos.Select(x => new SanPhamChiTietComboDTO
                    {
                        MaSpct = x.MaSpct,
                        TenSpct = !string.IsNullOrWhiteSpace(x.TenSpct) && x.TenSpct != "N/A"
                                  ? x.TenSpct
                                  : (_allSPCT.FirstOrDefault(s => s.MaSpct == x.MaSpct)?.TenSpct ?? $"SKU: {x.MaSpct}")
                    }).ToList();

                    // 3. Gán danh sách SKU đã lọc vào ComboBox
                    CmbSKUNhap.ItemsSource = skuInLo;

                    if (skuInLo.Count > 0)
                    {
                        CmbSKUNhap.SelectedIndex = 0; // Tự động chọn sẵn dòng SKU đầu tiên cho tiện
                        ShowMsg(TxtThongBaoNhap, $"✔ Đã lọc ra {skuInLo.Count} SKU đang thi công trong Lô '{maLoChon}'.", false);
                    }
                    else
                    {
                        ShowMsg(TxtThongBaoNhap, $"⚠️ Lô '{maLoChon}' chưa có sản phẩm chi tiết nào!", true);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMsg(TxtThongBaoNhap, "Lỗi tải SKU của Lô: " + ex.Message, true);
            }
        }

        private void BtnThemSKUNhap_Click(object sender, RoutedEventArgs e)
        {
            if (CmbSKUNhap.SelectedValue == null) { ShowMsg(TxtThongBaoNhap, "Vui lòng chọn SKU!", true); return; }
            if (!int.TryParse(TxtSoLuongNhap.Text, out int sl) || sl <= 0) { ShowMsg(TxtThongBaoNhap, "Số lượng nhập phải là số nguyên > 0!", true); return; }

            string maSpct = CmbSKUNhap.SelectedValue.ToString() ?? "";
            string tenSpct = ((SanPhamChiTietComboDTO)CmbSKUNhap.SelectedItem).TenSpct;

            var exist = _tempNhapList.FirstOrDefault(x => x.MaSpct == maSpct);
            if (exist != null) { exist.SoLuong += sl; DgChiTietNhap.Items.Refresh(); }
            else _tempNhapList.Add(new ChiTietPhieuDTO { MaSpct = maSpct, TenSpct = tenSpct, SoLuong = sl });

            TxtSoLuongNhap.Clear();
            ShowMsg(TxtThongBaoNhap, $"Đã thêm {tenSpct} vào danh sách nhập.", false);
        }

        private async void BtnLuuPhieuNhap_Click(object sender, RoutedEventArgs e)
        {
            if (CmbLoSXNhap.SelectedValue == null) { ShowMsg(TxtThongBaoNhap, "Vui lòng chọn Lô sản xuất!", true); return; }

            if (_tempNhapList.Count == 0 && CmbSKUNhap.SelectedValue != null && int.TryParse(TxtSoLuongNhap.Text, out int slTam) && slTam > 0)
            {
                BtnThemSKUNhap_Click(null!, null!);
            }
            if (_tempNhapList.Count == 0) { ShowMsg(TxtThongBaoNhap, "Phiếu nhập phải có ít nhất 1 dòng SKU!", true); return; }

            try
            {
                BtnLuuPhieuNhap.IsEnabled = false; BtnLuuPhieuNhap.Content = "⏳ Đang lưu...";

                string maNV = PhienLamViec.TenDangNhap;
                if (string.IsNullOrWhiteSpace(maNV) || maNV.ToLower() == "admin" || maNV.ToLower() == "giamdoc") maNV = "NV001";

                // Tạo object khớp 100% JSON POST của bạn
                var req = new TaoPhieuNhapRequest
                {
                    MaLo = CmbLoSXNhap.SelectedValue.ToString() ?? "",
                    LoaiPhieuNhap = "Nhập kho thành phẩm",
                    NguoiLapId = maNV,
                    ChiTiets = _tempNhapList.Select(x => new ChiTietReq { MaSpct = x.MaSpct, SoLuong = x.SoLuong }).ToList()
                };

                var res = await ApiClient.Instance.PostAsync<object, ApiResponseDTO>("PhieuNhapKho", req);
                if (res != null && res.ThanhCong)
                {
                    ShowMsg(TxtThongBaoNhap, "✔ " + res.ThongBao, false);
                    LoadDanhSachPhieuNhap(); LamTrongFormNhap();
                }
                else ShowMsg(TxtThongBaoNhap, res?.ThongBao ?? "Lập phiếu nhập thất bại!", true);
            }
            catch (Exception ex) { ShowMsg(TxtThongBaoNhap, "Lỗi kết nối: " + GetDeepError(ex), true); }
            finally { BtnLuuPhieuNhap.IsEnabled = true; BtnLuuPhieuNhap.Content = "💾 LƯU PHIẾU NHẬP KHO"; }
        }

        // =========================================================================
        // 6. NGHIỆP VỤ TAB 2: PHIẾU XUẤT KHO (GET, POST, DELETE /api/PhieuXuatKho)
        // =========================================================================

        private async void LoadDanhSachPhieuXuat()
        {
            try
            {
                string kw = TxtTimKiemXuat.Text.Trim();
                string endpoint = "PhieuXuatKho" + (!string.IsNullOrEmpty(kw) ? $"?tuKhoa={Uri.EscapeDataString(kw)}" : "");

                var res = await ApiClient.Instance.GetAsync<PhieuXuatListResponse>(endpoint);
                if (res != null && res.ThanhCong) DgPhieuXuat.ItemsSource = res.Data;
                else if (res == null)
                {
                    var raw = await ApiClient.Instance.GetAsync<List<PhieuXuatDTO>>(endpoint);
                    if (raw != null) DgPhieuXuat.ItemsSource = raw;
                }
            }
            catch (Exception ex) { ShowMsg(TxtThongBaoXuat, "Lỗi tải phiếu xuất: " + GetDeepError(ex), true); }
        }

        private void BtnTimKiemXuat_Click(object sender, RoutedEventArgs e) => LoadDanhSachPhieuXuat();
        private void TxtTimKiemXuat_KeyDown(object sender, KeyEventArgs e) { if (e.Key == Key.Enter) LoadDanhSachPhieuXuat(); }
        private void BtnLamMoiXuat_Click(object sender, RoutedEventArgs e) { TxtTimKiemXuat.Clear(); LoadDanhSachPhieuXuat(); LamTrongFormXuat(); }

        // =========================================================================
        // SỰ KIỆN TAB 2: CHỌN LÔ SẢN XUẤT -> TỰ ĐỘNG LỌC SKU THUỘC LÔ VÀO COMBOBOX XUẤT
        // =========================================================================
        private async void CmbLoSXXuat_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CmbLoSXXuat.SelectedValue == null) return;

            string maLoChon = CmbLoSXXuat.SelectedValue.ToString() ?? "";
            if (string.IsNullOrEmpty(maLoChon)) return;

            try
            {
                ShowMsg(TxtThongBaoXuat, $"⏳ Đang lọc danh sách SKU thành phẩm thuộc Lô '{maLoChon}'...", false);

                // Gọi API lấy chi tiết của Lô Sản Xuất (Hệt như Tab Nhập)
                var res = await ApiClient.Instance.GetAsync<LoDetailResponse>($"LoSanXuat/{maLoChon}");

                if (res != null && res.ThanhCong && res.Data != null && res.Data.ChiTietLos != null)
                {
                    var skuInLo = res.Data.ChiTietLos.Select(x => new SanPhamChiTietComboDTO
                    {
                        MaSpct = x.MaSpct,
                        TenSpct = !string.IsNullOrWhiteSpace(x.TenSpct) && x.TenSpct != "N/A"
                                  ? x.TenSpct
                                  : (_allSPCT.FirstOrDefault(s => s.MaSpct == x.MaSpct)?.TenSpct ?? $"SKU: {x.MaSpct}")
                    }).ToList();

                    CmbSKUXuat.ItemsSource = skuInLo;

                    if (skuInLo.Count > 0)
                    {
                        CmbSKUXuat.SelectedIndex = 0;
                        ShowMsg(TxtThongBaoXuat, $"✔ Đã lọc ra {skuInLo.Count} SKU thành phẩm trong Lô '{maLoChon}'.", false);
                    }
                    else
                    {
                        ShowMsg(TxtThongBaoXuat, $"⚠️ Lô '{maLoChon}' chưa có danh sách sản phẩm chi tiết!", true);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMsg(TxtThongBaoXuat, "Lỗi tải SKU của Lô xuất: " + ex.Message, true);
            }
        }

        private void DgPhieuXuat_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DgPhieuXuat.SelectedItem is PhieuXuatDTO row)
            {
                _selectedMaPhieuXuat = row.MaPhieu;
                TxtMaPhieuXuat.Text = row.MaPhieu;
                DpNgayXuat.SelectedDate = row.NgayLap;
                // CŨ: TxtMaLoXuat.Text = row.MaLo;
                // ĐÃ SỬA:
                CmbLoSXXuat.SelectedValue = row.MaLo;

                _tempXuatList.Clear();
                if (row.ChiTiets != null)
                {
                    foreach (var item in row.ChiTiets)
                    {
                        // Tra cứu Tên SKU từ danh sách tổng đã tải
                        var found = _allSPCT.FirstOrDefault(x => x.MaSpct == item.MaSpct);
                        item.TenSpct = found != null ? found.TenSpct : $"SKU: {item.MaSpct}";
                        _tempXuatList.Add(item);
                    }
                }

                PanelThemSKUXuat.Visibility = Visibility.Collapsed;
                BtnLuuPhieuXuat.IsEnabled = false;
                BtnLuuPhieuXuat.Background = Brushes.Gray;

                bool laAdmin = PhienLamViec.VaiTro == "Ban Giám đốc - Giám đốc" || PhienLamViec.MaNhanVien == "NV001";
                PanelXoaXuat.Visibility = laAdmin ? Visibility.Visible : Visibility.Collapsed;

                ShowMsg(TxtThongBaoXuat, $"Đang xem chi tiết phiếu xuất: {row.MaPhieu}", false);
            }
        }

        private void BtnMoiXuat_Click(object sender, RoutedEventArgs e) => LamTrongFormXuat();

        private void LamTrongFormXuat()
        {
            DgPhieuXuat.SelectedItem = null;
            _selectedMaPhieuXuat = "";
            TxtMaPhieuXuat.Text = "--- Tự động tạo ---";
            DpNgayXuat.SelectedDate = DateTime.Now;
            // CŨ: TxtMaLoXuat.Clear();
            // ĐÃ SỬA:
            CmbLoSXXuat.SelectedIndex = -1;
            CmbSKUXuat.ItemsSource = null; // Khóa không cho chọn SKU khi chưa chọn Lô
            if (TxtMaDonHangXuat != null) TxtMaDonHangXuat.Clear();
            if (TxtGhiChuXuat != null) TxtGhiChuXuat.Clear();
            _tempXuatList.Clear();
            TxtSoLuongXuat.Clear();

            PanelThemSKUXuat.Visibility = Visibility.Visible;
            BtnLuuPhieuXuat.IsEnabled = true;
            BtnLuuPhieuXuat.Background = new SolidColorBrush(Color.FromRgb(37, 99, 235));
            PanelXoaXuat.Visibility = Visibility.Collapsed;
            ShowMsg(TxtThongBaoXuat, "Nhập Mã Lô và thêm SKU để lập phiếu xuất mới.", false);
        }

        private void BtnThemSKUXuat_Click(object sender, RoutedEventArgs e)
        {
            if (CmbSKUXuat.SelectedValue == null) { ShowMsg(TxtThongBaoXuat, "Vui lòng chọn SKU cần xuất!", true); return; }
            if (!int.TryParse(TxtSoLuongXuat.Text, out int sl) || sl <= 0) { ShowMsg(TxtThongBaoXuat, "Số lượng xuất phải là số nguyên > 0!", true); return; }

            string maSpct = CmbSKUXuat.SelectedValue.ToString() ?? "";
            string tenSpct = ((SanPhamChiTietComboDTO)CmbSKUXuat.SelectedItem).TenSpct;

            var exist = _tempXuatList.FirstOrDefault(x => x.MaSpct == maSpct);
            if (exist != null) { exist.SoLuong += sl; DgChiTietXuat.Items.Refresh(); }
            else _tempXuatList.Add(new ChiTietPhieuDTO { MaSpct = maSpct, TenSpct = tenSpct, SoLuong = sl });

            TxtSoLuongXuat.Clear();
            ShowMsg(TxtThongBaoXuat, $"Đã thêm {tenSpct} vào danh sách xuất.", false);
        }

        private async void BtnLuuPhieuXuat_Click(object sender, RoutedEventArgs e)
        {
            if (CmbLoSXXuat.SelectedValue == null)
            {
                ShowMsg(TxtThongBaoXuat, "Vui lòng chọn Mã Lô Sản Xuất để xuất kho!", true); return;
            }

            if (_tempXuatList.Count == 0 && CmbSKUXuat.SelectedValue != null && int.TryParse(TxtSoLuongXuat.Text, out int slTam) && slTam > 0)
            {
                BtnThemSKUXuat_Click(null!, null!);
            }
            if (_tempXuatList.Count == 0) { ShowMsg(TxtThongBaoXuat, "Phiếu xuất phải có ít nhất 1 dòng SKU!", true); return; }

            try
            {
                BtnLuuPhieuXuat.IsEnabled = false; BtnLuuPhieuXuat.Content = "⏳ Đang lưu...";

                string maNV = PhienLamViec.TenDangNhap;
                if (string.IsNullOrWhiteSpace(maNV) || maNV.ToLower() == "admin" || maNV.ToLower() == "giamdoc") maNV = "NV001";

                // Tạo object khớp 100% JSON POST của bạn
                var req = new TaoPhieuXuatRequest
                {
                    MaLo = CmbLoSXXuat.SelectedValue.ToString() ?? "",
                    LoaiPhieuXuat = "Xuất kho giao hàng",
                    NguoiLapId = maNV,
                    ChiTiets = _tempXuatList.Select(x => new ChiTietReq { MaSpct = x.MaSpct, SoLuong = x.SoLuong }).ToList()
                };

                var res = await ApiClient.Instance.PostAsync<object, ApiResponseDTO>("PhieuXuatKho", req);
                if (res != null && res.ThanhCong)
                {
                    ShowMsg(TxtThongBaoXuat, "✔ " + res.ThongBao, false);
                    LoadDanhSachPhieuXuat(); LamTrongFormXuat();
                }
                else ShowMsg(TxtThongBaoXuat, res?.ThongBao ?? "Lập phiếu xuất thất bại!", true);
            }
            catch (Exception ex) { ShowMsg(TxtThongBaoXuat, "Lỗi kết nối: " + GetDeepError(ex), true); }
            finally { BtnLuuPhieuXuat.IsEnabled = true; BtnLuuPhieuXuat.Content = "💾 LƯU PHIẾU XUẤT KHO"; }
        }

        private async void BtnXoaPhieuXuat_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_selectedMaPhieuXuat)) return;

            if (MessageBox.Show($"Xác nhận XÓA vĩnh viễn Phiếu xuất kho '{_selectedMaPhieuXuat}'?\n\nLưu ý: Số lượng hàng hóa đã xuất sẽ được hoàn trả lại vào Tồn kho thực tế!", "Cảnh báo Xóa chứng từ", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                try
                {
                    var success = await ApiClient.Instance.DeleteAsync($"PhieuXuatKho/{_selectedMaPhieuXuat}");
                    if (success)
                    {
                        ShowMsg(TxtThongBaoXuat, "✔ Đã xóa phiếu xuất kho thành công!", false);
                        LoadDanhSachPhieuXuat();
                        LamTrongFormXuat();
                    }
                }
                catch (Exception ex) { ShowMsg(TxtThongBaoXuat, "Lỗi xóa phiếu xuất: " + GetDeepError(ex), true); }
            }
        }

        // =========================================================================
        // 7. HÀM PHỤ TRỢ (HELPER)
        // =========================================================================
        private void ShowMsg(TextBlock txtBox, string msg, bool isError)
        {
            if (txtBox == null) return;
            txtBox.Text = msg;
            txtBox.Foreground = isError ? Brushes.Red : Brushes.Green;
        }

        private string GetDeepError(Exception ex)
        {
            string msg = ex.Message;
            if (ex.InnerException != null) msg += $" | Inner: {ex.InnerException.Message}";
            return msg;
        }
    }
}