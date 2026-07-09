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
        // WRAPPER DTO KHỚP API BACKEND
        // =========================================================================
        public class DonDatHangListResponse
        {
            public bool ThanhCong { get; set; }
            public string ThongBao { get; set; } = "";
            public List<DonDatHangDTO> Data { get; set; } = new List<DonDatHangDTO>();
        }

        public class DonDatHangDetailResponse
        {
            public bool ThanhCong { get; set; }
            public string ThongBao { get; set; } = "";
            public DonDatHangDetailData Data { get; set; } = new DonDatHangDetailData();
        }

        // ĐÃ FIX: Tạo Wrapper để lấy dữ liệu Khách Hàng vì API trả về ApiResponse
        public class KhachHangComboResponse
        {
            public bool ThanhCong { get; set; }
            public List<KhachHangComboDTO> Data { get; set; } = new List<KhachHangComboDTO>();
        }

        public class ApiResponseDTO
        {
            public bool ThanhCong { get; set; }
            public string ThongBao { get; set; } = "";
        }

        // =========================================================================
        // DATA MODELS
        // =========================================================================
        public class DonDatHangDTO
        {
            public string MaDonHang { get; set; } = "";
            public int MaKH { get; set; }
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
            public string MaDonHang { get; set; } = "";
            public int MaKH { get; set; }
            public string TenKH { get; set; } = "";
            public string DiaChiGiaoHang { get; set; } = "";
            public DateTime NgayHenGiao { get; set; }
            public byte TrangThai { get; set; }
            // ĐÃ FIX: Khớp với thuộc tính "ChiTiets" của API GET api/DonDatHang/{id}
            public List<ChiTietDonDTO> ChiTiets { get; set; } = new List<ChiTietDonDTO>();
        }

        public class ChiTietDonDTO
        {
            public string MaSpct { get; set; } = "";
            // ĐÃ FIX: Khớp với API trả về "TenSanPhamChiTiet" thay vì "TenSpct"
            public string TenSanPhamChiTiet { get; set; } = "";
            public int SoLuongDat { get; set; }
            public int SoLuongDaGiao { get; set; }

            // Giữ lại thuộc tính này để XAML (DataGrid) Binding TenSpct không bị lỗi
            public string TenSpct => string.IsNullOrEmpty(TenSanPhamChiTiet) ? "Sản phẩm mới thêm" : TenSanPhamChiTiet;
        }

        public class KhachHangComboDTO { public int MaKH { get; set; } public string TenKH { get; set; } = ""; }
        public class SanPhamChiTietComboDTO { public string MaSpct { get; set; } = ""; public string TenSpct { get; set; } = ""; }

        // =========================================================================

        private string _selectedMaDonHang = "";
        private byte _currentTrangThai = 0;
        private ObservableCollection<ChiTietDonDTO> _tempChiTiets = new ObservableCollection<ChiTietDonDTO>();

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
                // 1. API Khách Hàng (Trả về bọc trong ApiResponse)
                var resKH = await ApiClient.Instance.GetAsync<KhachHangComboResponse>("KhachHang");
                if (resKH != null && resKH.ThanhCong)
                {
                    CmbKhachHang.ItemsSource = resKH.Data;
                }

                // 2. API Sản Phẩm Chi Tiết (Trả về List trực tiếp)
                var resSPCT = await ApiClient.Instance.GetAsync<List<SanPhamChiTietComboDTO>>("SanPhamChiTiet");
                if (resSPCT != null)
                {
                    CmbChonSPCT.ItemsSource = resSPCT;
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Lỗi tải ComboBox: " + ex.Message, true);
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
                if (res != null && res.ThanhCong)
                {
                    DgDonHang.ItemsSource = res.Data;
                }
            }
            catch (Exception ex) { ShowMessage("Lỗi tải danh sách Đơn: " + ex.Message, true); }
        }

        private void BtnTimKiem_Click(object sender, RoutedEventArgs e) => LoadDanhSachDonHang();
        private void TxtTimKiem_KeyDown(object sender, KeyEventArgs e) { if (e.Key == Key.Enter) LoadDanhSachDonHang(); }
        private void BoLoc_SelectionChanged(object sender, SelectionChangedEventArgs e) => LoadDanhSachDonHang();

        private void BtnLamMoi_Click(object sender, RoutedEventArgs e)
        {
            TxtTimKiem.Clear(); CmbLocTrangThai.SelectedIndex = 0;
            LoadDanhSachDonHang(); LamTrongForm();
        }

        // --- XEM CHI TIẾT ĐƠN ĐÃ TẠO ---
        private async void DgDonHang_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DgDonHang.SelectedItem is DonDatHangDTO row)
            {
                _selectedMaDonHang = row.MaDonHang;
                _currentTrangThai = row.TrangThai;
                TxtTrangThai.Text = row.TenTrangThai;

                var resDetail = await ApiClient.Instance.GetAsync<DonDatHangDetailResponse>($"DonDatHang/{_selectedMaDonHang}");
                if (resDetail != null && resDetail.ThanhCong && resDetail.Data != null)
                {
                    var data = resDetail.Data;
                    TxtMaDonHang.Text = data.MaDonHang;
                    CmbKhachHang.SelectedValue = data.MaKH;
                    TxtDiaChiGiao.Text = data.DiaChiGiaoHang;

                    // Xử lý chuyển đổi Date từ JSON
                    DpNgayHenGiao.SelectedDate = data.NgayHenGiao;

                    _tempChiTiets.Clear();
                    // ĐÃ FIX: Đọc biến ChiTiets từ Data thay vì ChiTietDons
                    if (data.ChiTiets != null)
                    {
                        foreach (var item in data.ChiTiets) _tempChiTiets.Add(item);
                    }

                    KiemTraTrangThaiKhoaForm();
                    ShowMessage($"Đang xem chi tiết Đơn: {_selectedMaDonHang}", false);
                }
            }
        }

        private void KiemTraTrangThaiKhoaForm()
        {
            if (_currentTrangThai > 0)
            {
                BannerKhoaDon.Visibility = Visibility.Visible;
                CmbKhachHang.IsEnabled = false;
                TxtDiaChiGiao.IsReadOnly = true;
                DpNgayHenGiao.IsEnabled = false;
                PanelThemSanPham.Visibility = Visibility.Collapsed;
                BtnLuu.IsEnabled = false;
                BtnLuu.Background = Brushes.Gray;
                PanelThaoTac.Visibility = Visibility.Collapsed;
            }
            else
            {
                BannerKhoaDon.Visibility = Visibility.Collapsed;
                CmbKhachHang.IsEnabled = true;
                TxtDiaChiGiao.IsReadOnly = false;
                DpNgayHenGiao.IsEnabled = true;
                PanelThemSanPham.Visibility = Visibility.Visible;
                BtnLuu.IsEnabled = true;
                BtnLuu.Background = new SolidColorBrush(Color.FromRgb(37, 99, 235));

                PanelThaoTac.IsEnabled = true;
                PanelThaoTac.Visibility = Visibility.Visible;
            }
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

            _tempChiTiets.Clear();
            TxtSoLuongDat.Clear();

            KiemTraTrangThaiKhoaForm();
            PanelThaoTac.Visibility = Visibility.Collapsed;

            ShowMessage("Nhập thông tin Đơn hàng và thêm SP vào danh sách trước khi Lưu.", false);
        }

        // --- THÊM TẠM SẢN PHẨM VÀO LIST TRƯỚC KHI LƯU ---
        private void BtnThemSPVaoDon_Click(object sender, RoutedEventArgs e)
        {
            if (CmbChonSPCT.SelectedValue == null) { ShowMessage("Vui lòng chọn Sản phẩm chi tiết (SKU)!", true); return; }
            if (!int.TryParse(TxtSoLuongDat.Text, out int sl) || sl <= 0) { ShowMessage("Số lượng đặt phải là số nguyên > 0!", true); return; }

            string maSpct = CmbChonSPCT.SelectedValue.ToString() ?? "";
            string tenSpct = ((SanPhamChiTietComboDTO)CmbChonSPCT.SelectedItem).TenSpct;

            var existingItem = _tempChiTiets.FirstOrDefault(x => x.MaSpct == maSpct);
            if (existingItem != null)
            {
                existingItem.SoLuongDat += sl;
                DgChiTietDon.Items.Refresh();
                ShowMessage($"Đã cộng dồn thêm số lượng cho {tenSpct}.", false);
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

        // --- LƯU (TẠO MỚI HOẶC CẬP NHẬT) ---
        private async void BtnLuu_Click(object sender, RoutedEventArgs e)
        {
            if (CmbKhachHang.SelectedValue == null) { ShowMessage("Vui lòng chọn Khách Hàng!", true); return; }
            if (string.IsNullOrWhiteSpace(TxtDiaChiGiao.Text)) { ShowMessage("Vui lòng nhập địa chỉ giao hàng!", true); return; }
            if (DpNgayHenGiao.SelectedDate == null) { ShowMessage("Vui lòng chọn ngày hẹn giao!", true); return; }
            if (_tempChiTiets.Count == 0) { ShowMessage("Đơn đặt hàng phải có ít nhất 1 sản phẩm!", true); return; }

            try
            {
                BtnLuu.IsEnabled = false; BtnLuu.Content = "⏳ Đang xử lý...";

                // ĐÃ FIX: Dùng biến "ChiTiets" để khớp với DTO của Backend
                var reqData = new
                {
                    MaKH = (int)CmbKhachHang.SelectedValue,
                    DiaChiGiaoHang = TxtDiaChiGiao.Text.Trim(),
                    NgayHenGiao = DpNgayHenGiao.SelectedDate.Value.ToString("yyyy-MM-dd"),
                    NguoiLapDonId = PhienLamViec.TenDangNhap ?? "NV001",
                    ChiTiets = _tempChiTiets.Select(x => new
                    {
                        MaSpct = x.MaSpct,
                        SoLuongDat = x.SoLuongDat
                    }).ToList()
                };

                if (string.IsNullOrEmpty(_selectedMaDonHang))
                {
                    var res = await ApiClient.Instance.PostAsync<object, ApiResponseDTO>("DonDatHang", reqData);
                    if (res != null && res.ThanhCong)
                    {
                        ShowMessage("✔ " + res.ThongBao, false);
                        LoadDanhSachDonHang(); LamTrongForm();
                    }
                    else ShowMessage(res?.ThongBao ?? "Lỗi tạo Đơn hàng!", true);
                }
                else
                {
                    var res = await ApiClient.Instance.PutAsync<object, ApiResponseDTO>($"DonDatHang/{_selectedMaDonHang}", reqData);
                    if (res != null && res.ThanhCong)
                    {
                        ShowMessage("✔ " + res.ThongBao, false);
                        LoadDanhSachDonHang();
                    }
                    else ShowMessage(res?.ThongBao ?? "Lỗi cập nhật Đơn hàng!", true);
                }
            }
            catch (Exception ex) { ShowMessage("Lỗi kết nối: " + ex.Message, true); }
            finally { BtnLuu.IsEnabled = true; BtnLuu.Content = "💾 Lưu Đơn Hàng"; }
        }

        // --- DUYỆT ĐƠN HÀNG (TrangThai = 1) ---
        private async void BtnDuyetDon_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_selectedMaDonHang) || _currentTrangThai != 0) return;

            if (MessageBox.Show($"Duyệt đơn đặt hàng {_selectedMaDonHang} để chuyển xuống Xưởng sản xuất?", "Xác nhận duyệt", MessageBoxButton.YesNo, MessageBoxImage.Information) == MessageBoxResult.Yes)
            {
                await ThayDoiTrangThaiDon("duyet");
            }
        }

        // --- HỦY ĐƠN HÀNG (TrangThai = 6) ---
        private async void BtnHuyDon_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_selectedMaDonHang) || _currentTrangThai != 0) return;

            if (MessageBox.Show($"Xác nhận HỦY đơn đặt hàng {_selectedMaDonHang}?", "Xác nhận hủy", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                await ThayDoiTrangThaiDon("huy");
            }
        }

        // Hàm phụ trợ duyệt/hủy
        private async Task ThayDoiTrangThaiDon(string hanhDong)
        {
            try
            {
                var res = await ApiClient.Instance.PutAsync<object, ApiResponseDTO>($"DonDatHang/{_selectedMaDonHang}/{hanhDong}", new { });
                if (res != null && res.ThanhCong)
                {
                    ShowMessage("✔ " + res.ThongBao, false);
                    LoadDanhSachDonHang();
                    LamTrongForm();
                }
                else ShowMessage(res?.ThongBao ?? "Thao tác thất bại!", true);
            }
            catch (Exception ex) { ShowMessage("Lỗi kết nối: " + ex.Message, true); }
        }

        private void ShowMessage(string msg, bool isError)
        {
            TxtThongBao.Text = msg;
            TxtThongBao.Foreground = isError ? Brushes.Red : Brushes.Green;
        }
    }
}