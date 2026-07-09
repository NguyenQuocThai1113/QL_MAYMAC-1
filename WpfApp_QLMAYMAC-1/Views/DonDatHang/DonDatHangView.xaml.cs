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

namespace WpfApp_QLMAYMAC_1.Views.DonDatHang
{
    public partial class DonDatHangView : UserControl
    {
        // =========================================================================
        // 1. CÁC CLASS WRAPPER ĐỂ ĐỌC DỮ LIỆU TỪ BACKEND
        // =========================================================================
        public class DonDatHangListResponse { public bool ThanhCong { get; set; } public string ThongBao { get; set; } = ""; public List<DonDatHangDTO> Data { get; set; } = new List<DonDatHangDTO>(); }
        public class DonDatHangDetailResponse { public bool ThanhCong { get; set; } public string ThongBao { get; set; } = ""; public DonDatHangDetailData Data { get; set; } = new DonDatHangDetailData(); }
        public class KhachHangComboResponse { public bool ThanhCong { get; set; } public List<KhachHangComboDTO> Data { get; set; } = new List<KhachHangComboDTO>(); }
        public class ApiResponseDTO { public bool ThanhCong { get; set; } public string ThongBao { get; set; } = ""; }

        // =========================================================================
        // 2. DTO GỬI LÊN SERVER (ĐÃ LỌC BỎ CÁC BIẾN TRÙNG, KHỚP 100% CURL)
        // =========================================================================
        public class DonDatHangCreateRequest
        {
            public int MaKh { get; set; } // Khớp "maKh"
            public string DiaChiGiaoHang { get; set; } = ""; // Khớp "diaChiGiaoHang"
            public string NguoiLapDonId { get; set; } = ""; // Khớp "nguoiLapDonId"
            public string NgayHenGiao { get; set; } = ""; // Khớp "ngayHenGiao"
            public List<ChiTietDonDatHangRequest> ChiTiets { get; set; } = new List<ChiTietDonDatHangRequest>(); // Khớp "chiTiets"
        }

        public class DonDatHangUpdateRequest
        {
            public string DiaChiGiaoHang { get; set; } = "";
            public string NgayHenGiao { get; set; } = "";
            public List<ChiTietDonDatHangRequest> ChiTiets { get; set; } = new List<ChiTietDonDatHangRequest>();
        }

        public class ChiTietDonDatHangRequest
        {
            public string MaSpct { get; set; } = ""; // Khớp "maSpct"
            public int SoLuongDat { get; set; } // Khớp "soLuongDat"
        }

        // =========================================================================
        // 3. DATA MODELS HIỂN THỊ GIAO DIỆN
        // =========================================================================
        public class DonDatHangDTO
        {
            public string MaDonHang { get; set; } = ""; public int MaKH { get; set; }
            public string TenKH { get; set; } = "";
            public DateTime NgayHenGiao { get; set; }
            public int TongSoLuongDat { get; set; }
            public int TongSoLuongDaGiao { get; set; }
            public byte TrangThai { get; set; }
            public string NgayHenGiaoDisplay => NgayHenGiao.ToString("dd/MM/yyyy");
            public string TenTrangThai
            {
                get
                {
                    switch (TrangThai)
                    {
                        case 0: return "Chưa duyệt";
                        case 1: return "Đã duyệt - Chờ SX";
                        case 2: return "Đang sản xuất";
                        case 3: return "Đã chốt lô";
                        case 4: return "Đang giao";
                        case 5: return "Hoàn tất";
                        case 6: return "Đã hủy";
                        default: return "Không xác định";
                    }
                }
            }
        }

        public class DonDatHangDetailData
        {
            public string MaDonHang { get; set; } = ""; public int MaKH { get; set; }
            public string TenKH { get; set; } = "";
            public string DiaChiGiaoHang { get; set; } = ""; public DateTime NgayHenGiao { get; set; }
            public byte TrangThai { get; set; }
            public List<ChiTietDonDTO>? ChiTiets { get; set; }
            public List<ChiTietDonDTO>? ChiTietDons { get; set; }
        }

        public class ChiTietDonDTO
        {
            public string MaSpct { get; set; } = ""; public string TenSanPhamChiTiet { get; set; } = "";
            public int SoLuongDat { get; set; }
            public int SoLuongDaGiao { get; set; }
            public string TenSpct => string.IsNullOrEmpty(TenSanPhamChiTiet) ? "Sản phẩm SKU" : TenSanPhamChiTiet;
        }

        // COMBOBOX DTO
        public class KhachHangComboDTO { public int MaKH { get; set; } public string TenKH { get; set; } = ""; }
        public class LoaiSanPhamComboDTO { public int MaLoai { get; set; } public string TenLoai { get; set; } = ""; }
        public class SanPhamComboDTO { public string MaSanPham { get; set; } = ""; public string TenSanPham { get; set; } = ""; public int MaLoai { get; set; } }
        public class SanPhamChiTietComboDTO { public string MaSpct { get; set; } = ""; public string TenSpct { get; set; } = ""; public string MaSanPham { get; set; } = ""; }

        // =========================================================================
        // 4. KHAI BÁO BIẾN & KHỞI TẠO
        // =========================================================================
        private string _selectedMaDonHang = "";
        private byte _currentTrangThai = 0;
        private ObservableCollection<ChiTietDonDTO> _tempChiTiets = new ObservableCollection<ChiTietDonDTO>();

        private List<SanPhamComboDTO> _allSanPhams = new List<SanPhamComboDTO>();
        private List<SanPhamChiTietComboDTO> _allSpcts = new List<SanPhamChiTietComboDTO>();

        public DonDatHangView()
        {
            InitializeComponent();
            DgChiTietDon.ItemsSource = _tempChiTiets;
            this.Loaded += async (s, e) =>
            {
                await LoadComboboxes();
                LoadDanhSachDonHang();
            };
        }

        private async Task LoadComboboxes()
        {
            try
            {
                var tKH = ApiClient.Instance.GetAsync<KhachHangComboResponse>("KhachHang");
                var tLoai = ApiClient.Instance.GetAsync<List<LoaiSanPhamComboDTO>>("LoaiSanPham");
                var tSP = ApiClient.Instance.GetAsync<List<SanPhamComboDTO>>("SanPham");
                var tSPCT = ApiClient.Instance.GetAsync<List<SanPhamChiTietComboDTO>>("SanPhamChiTiet");

                await Task.WhenAll(tKH, tLoai, tSP, tSPCT);

                if (tKH.Result != null && tKH.Result.ThanhCong) CmbKhachHang.ItemsSource = tKH.Result.Data;
                if (tLoai.Result != null) CmbChonLoaiSP.ItemsSource = tLoai.Result;
                if (tSP.Result != null) _allSanPhams = tSP.Result;
                if (tSPCT.Result != null) _allSpcts = tSPCT.Result;
            }
            catch (Exception ex) { ShowMessage("Lỗi tải dữ liệu mẫu: " + GetDeepErrorMessage(ex), true); }
        }

        private void CmbChonLoaiSP_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CmbChonLoaiSP.SelectedValue is int maLoai)
            {
                var filteredSP = _allSanPhams.Where(x => x.MaLoai == maLoai).ToList();
                CmbChonSanPham.ItemsSource = filteredSP;
                CmbChonSanPham.SelectedIndex = filteredSP.Count > 0 ? 0 : -1;
            }
            else
            {
                CmbChonSanPham.ItemsSource = null;
                CmbChonSPCT.ItemsSource = null;
            }
        }

        private void CmbChonSanPham_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CmbChonSanPham.SelectedValue is string maSP && !string.IsNullOrEmpty(maSP))
            {
                var filteredSPCT = _allSpcts.Where(x => x.MaSanPham == maSP).ToList();
                CmbChonSPCT.ItemsSource = filteredSPCT;
                CmbChonSPCT.SelectedIndex = filteredSPCT.Count > 0 ? 0 : -1;
            }
            else
            {
                CmbChonSPCT.ItemsSource = null;
            }
        }

        private async void LoadDanhSachDonHang()
        {
            try
            {
                string endpoint = "DonDatHang?";
                string tuKhoa = TxtTimKiem.Text.Trim();

                if (!string.IsNullOrWhiteSpace(tuKhoa)) endpoint += $"tuKhoa={Uri.EscapeDataString(tuKhoa)}&";
                if (CmbLocTrangThai.SelectedValue != null && CmbLocTrangThai.SelectedValue.ToString() != "")
                    endpoint += $"trangThai={CmbLocTrangThai.SelectedValue}&";

                var res = await ApiClient.Instance.GetAsync<DonDatHangListResponse>(endpoint.TrimEnd('?', '&'));
                if (res != null && res.ThanhCong) DgDonHang.ItemsSource = res.Data;
            }
            catch (Exception ex) { ShowMessage("Lỗi tải danh sách Đơn: " + GetDeepErrorMessage(ex), true); }
        }

        private void BtnTimKiem_Click(object sender, RoutedEventArgs e) => LoadDanhSachDonHang();
        private void TxtTimKiem_KeyDown(object sender, KeyEventArgs e) { if (e.Key == Key.Enter) LoadDanhSachDonHang(); }
        private void BoLoc_SelectionChanged(object sender, SelectionChangedEventArgs e) => LoadDanhSachDonHang();

        private void BtnLamMoi_Click(object sender, RoutedEventArgs e)
        {
            TxtTimKiem.Clear(); CmbLocTrangThai.SelectedIndex = 0;
            LoadDanhSachDonHang(); LamTrongForm();
        }

        private async void DgDonHang_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DgDonHang.SelectedItem is DonDatHangDTO row)
            {
                _selectedMaDonHang = row.MaDonHang;
                _currentTrangThai = row.TrangThai;
                TxtTrangThai.Text = row.TenTrangThai;

                try
                {
                    var resDetail = await ApiClient.Instance.GetAsync<DonDatHangDetailResponse>($"DonDatHang/{_selectedMaDonHang}");
                    if (resDetail != null && resDetail.ThanhCong && resDetail.Data != null)
                    {
                        var data = resDetail.Data;
                        TxtMaDonHang.Text = data.MaDonHang;
                        CmbKhachHang.SelectedValue = data.MaKH;
                        TxtDiaChiGiao.Text = data.DiaChiGiaoHang;
                        DpNgayHenGiao.SelectedDate = data.NgayHenGiao;

                        _tempChiTiets.Clear();
                        var listChiTiet = data.ChiTiets ?? data.ChiTietDons;
                        if (listChiTiet != null)
                        {
                            foreach (var item in listChiTiet) _tempChiTiets.Add(item);
                        }

                        KiemTraTrangThaiKhoaForm();
                        ShowMessage($"Đang xem chi tiết Đơn: {_selectedMaDonHang}", false);
                    }
                }
                catch (Exception ex) { ShowMessage("Lỗi xem chi tiết: " + GetDeepErrorMessage(ex), true); }
            }
        }

        private void KiemTraTrangThaiKhoaForm()
        {
            bool laChuaDuyet = (_currentTrangThai == 0);
            BannerKhoaDon.Visibility = laChuaDuyet ? Visibility.Collapsed : Visibility.Visible;
            CmbKhachHang.IsEnabled = laChuaDuyet;
            TxtDiaChiGiao.IsReadOnly = !laChuaDuyet;
            DpNgayHenGiao.IsEnabled = laChuaDuyet;
            PanelThemSanPham.Visibility = laChuaDuyet ? Visibility.Visible : Visibility.Collapsed;
            BtnLuu.IsEnabled = laChuaDuyet;
            BtnLuu.Background = laChuaDuyet ? new SolidColorBrush(Color.FromRgb(37, 99, 235)) : Brushes.Gray;

            PanelThaoTac.IsEnabled = laChuaDuyet;
            PanelThaoTac.Visibility = laChuaDuyet ? Visibility.Visible : Visibility.Collapsed;
        }

        private void BtnThemMoi_Click(object sender, RoutedEventArgs e) => LamTrongForm();

        private void LamTrongForm()
        {
            DgDonHang.SelectedItem = null;
            _selectedMaDonHang = "";
            _currentTrangThai = 0;

            TxtMaDonHang.Text = "--- Tự động tạo ---";
            TxtTrangThai.Text = "Chưa duyệt";
            CmbKhachHang.SelectedIndex = -1;
            TxtDiaChiGiao.Clear();
            DpNgayHenGiao.SelectedDate = DateTime.Now.AddDays(7);

            CmbChonLoaiSP.SelectedIndex = -1;
            CmbChonSanPham.ItemsSource = null;
            CmbChonSPCT.ItemsSource = null;

            _tempChiTiets.Clear();
            TxtSoLuongDat.Clear();

            KiemTraTrangThaiKhoaForm();
            PanelThaoTac.Visibility = Visibility.Collapsed;

            ShowMessage("Nhập thông tin Đơn hàng và chọn SP để Thêm vào danh sách trước khi Lưu.", false);
        }

        private void BtnThemSPVaoDon_Click(object sender, RoutedEventArgs e)
        {
            if (CmbChonSPCT.SelectedValue == null) { ShowMessage("Vui lòng chọn Biến thể (SKU - Màu & Size)!", true); return; }
            if (!int.TryParse(TxtSoLuongDat.Text, out int sl) || sl <= 0) { ShowMessage("Số lượng đặt phải là số nguyên > 0!", true); return; }

            string maSpct = CmbChonSPCT.SelectedValue.ToString() ?? "";
            string tenSpct = ((SanPhamChiTietComboDTO)CmbChonSPCT.SelectedItem).TenSpct;

            var existingItem = _tempChiTiets.FirstOrDefault(x => x.MaSpct == maSpct);
            if (existingItem != null)
            {
                existingItem.SoLuongDat += sl;
                DgChiTietDon.Items.Refresh();
                ShowMessage($"Đã cộng dồn thêm số lượng cho SKU: {tenSpct}.", false);
            }
            else
            {
                _tempChiTiets.Add(new ChiTietDonDTO
                {
                    MaSpct = maSpct,
                    TenSanPhamChiTiet = tenSpct,
                    SoLuongDat = sl,
                    SoLuongDaGiao = 0
                });
                ShowMessage($"Đã thêm {tenSpct} vào danh sách đơn.", false);
            }

            TxtSoLuongDat.Clear();
        }

        private async void BtnLuu_Click(object sender, RoutedEventArgs e)
        {
            if (CmbKhachHang.SelectedValue == null) { ShowMessage("Vui lòng chọn Khách Hàng!", true); return; }
            if (string.IsNullOrWhiteSpace(TxtDiaChiGiao.Text)) { ShowMessage("Vui lòng nhập địa chỉ giao hàng!", true); return; }
            if (DpNgayHenGiao.SelectedDate == null) { ShowMessage("Vui lòng chọn ngày hẹn giao!", true); return; }

            if (_tempChiTiets.Count == 0 && CmbChonSPCT.SelectedValue != null && int.TryParse(TxtSoLuongDat.Text, out int slTam) && slTam > 0)
            {
                BtnThemSPVaoDon_Click(null!, null!);
            }

            if (_tempChiTiets.Count == 0) { ShowMessage("Đơn đặt hàng phải có ít nhất 1 sản phẩm! Hãy bấm nút '⬇️ Thêm vào đơn'.", true); return; }

            try
            {
                BtnLuu.IsEnabled = false; BtnLuu.Content = "⏳ Đang gửi dữ liệu...";

                string ngayGiaoStr = DpNgayHenGiao.SelectedDate.Value.ToString("yyyy-MM-dd");
                string maNV = PhienLamViec.MaNhanVien ?? "NV001";
                int maKh = (int)CmbKhachHang.SelectedValue;

                var listChiTietsMapped = _tempChiTiets.Select(x => new ChiTietDonDatHangRequest
                {
                    MaSpct = x.MaSpct,
                    SoLuongDat = x.SoLuongDat
                }).ToList();

                if (string.IsNullOrEmpty(_selectedMaDonHang))
                {
                    // POST - TẠO MỚI (KHỚP 100% JSON TỪ CURL)
                    var reqCreate = new DonDatHangCreateRequest
                    {
                        MaKh = maKh,
                        DiaChiGiaoHang = TxtDiaChiGiao.Text.Trim(),
                        NgayHenGiao = ngayGiaoStr,
                        NguoiLapDonId = maNV,
                        ChiTiets = listChiTietsMapped
                    };

                    var res = await ApiClient.Instance.PostAsync<object, ApiResponseDTO>("DonDatHang", reqCreate);
                    if (res != null && res.ThanhCong)
                    {
                        ShowMessage("✔ " + res.ThongBao, false);
                        LoadDanhSachDonHang(); LamTrongForm();
                    }
                    else ShowMessage(res?.ThongBao ?? "Lỗi tạo Đơn hàng!", true);
                }
                else
                {
                    // PUT - CẬP NHẬT
                    var reqUpdate = new DonDatHangUpdateRequest
                    {
                        DiaChiGiaoHang = TxtDiaChiGiao.Text.Trim(),
                        NgayHenGiao = ngayGiaoStr,
                        ChiTiets = listChiTietsMapped
                    };

                    var res = await ApiClient.Instance.PutAsync<object, ApiResponseDTO>($"DonDatHang/{_selectedMaDonHang}", reqUpdate);
                    if (res != null && res.ThanhCong)
                    {
                        ShowMessage("✔ " + res.ThongBao, false);
                        LoadDanhSachDonHang();
                    }
                    else ShowMessage(res?.ThongBao ?? "Lỗi cập nhật Đơn hàng!", true);
                }
            }
            catch (Exception ex)
            {
                string deepError = GetDeepErrorMessage(ex);
                ShowMessage("Lỗi kết nối: " + deepError, true);
                MessageBox.Show($"Chi tiết lỗi từ hệ thống:\n\n{deepError}", "Chẩn đoán Lỗi API", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally { BtnLuu.IsEnabled = true; BtnLuu.Content = "💾 Lưu Đơn Hàng"; }
        }

        private async void BtnDuyetDon_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_selectedMaDonHang) || _currentTrangThai != 0) return;
            if (MessageBox.Show($"Duyệt đơn đặt hàng {_selectedMaDonHang} để chuyển xuống Xưởng sản xuất?", "Xác nhận duyệt", MessageBoxButton.YesNo, MessageBoxImage.Information) == MessageBoxResult.Yes)
            {
                await ThayDoiTrangThaiDon("duyet");
            }
        }

        private async void BtnHuyDon_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_selectedMaDonHang) || _currentTrangThai != 0) return;
            if (MessageBox.Show($"Xác nhận HỦY đơn đặt hàng {_selectedMaDonHang}?", "Xác nhận hủy", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                await ThayDoiTrangThaiDon("huy");
            }
        }

        private async Task ThayDoiTrangThaiDon(string hanhDong)
        {
            try
            {
                var res = await ApiClient.Instance.PutAsync<object, ApiResponseDTO>($"DonDatHang/{_selectedMaDonHang}/{hanhDong}", new { });
                if (res != null && res.ThanhCong)
                {
                    ShowMessage("✔ " + res.ThongBao, false);
                    LoadDanhSachDonHang(); LamTrongForm();
                }
                else ShowMessage(res?.ThongBao ?? "Thao tác thất bại!", true);
            }
            catch (Exception ex) { ShowMessage("Lỗi kết nối: " + GetDeepErrorMessage(ex), true); }
        }

        private void ShowMessage(string msg, bool isError)
        {
            TxtThongBao.Text = msg;
            TxtThongBao.Foreground = isError ? Brushes.Red : Brushes.Green;
        }

        private string GetDeepErrorMessage(Exception ex)
        {
            string msg = ex.Message;
            if (ex.InnerException != null)
            {
                msg += $" | Nguyên nhân sâu (Inner): {ex.InnerException.Message}";
            }
            return msg;
        }
    }
}