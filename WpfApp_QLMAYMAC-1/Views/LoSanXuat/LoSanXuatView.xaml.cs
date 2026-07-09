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

namespace WpfApp_QLMAYMAC_1.Views.LoSanXuat
{
    public partial class LoSanXuatView : UserControl
    {
        // =========================================================================
        // WRAPPER CHO CÁC API KHÁC NHAU
        // =========================================================================
        public class LoSanXuatListResponse
        {
            public bool ThanhCong { get; set; }
            public string ThongBao { get; set; } = "";
            public List<LoSanXuatDTO> Data { get; set; } = new List<LoSanXuatDTO>();
        }

        public class LoSanXuatDetailResponse
        {
            public bool ThanhCong { get; set; }
            public string ThongBao { get; set; } = "";
            public LoSanXuatDetailData Data { get; set; } = new LoSanXuatDetailData();
        }

        // Wrapper để bắt dữ liệu API Đơn Đặt Hàng (Của DonDatHangController)
        public class DonDatHangListResponse
        {
            public bool ThanhCong { get; set; }
            public List<DonDatHangComboDTO> Data { get; set; } = new List<DonDatHangComboDTO>();
        }

        public class ApiResponseDTO { public bool ThanhCong { get; set; } public string ThongBao { get; set; } = ""; }

        // =========================================================================
        // DATA MODELS
        // =========================================================================
        public class LoSanXuatDTO
        {
            public string MaLo { get; set; } = "";
            public string MaDonHang { get; set; } = "";
            public string NguoiTao { get; set; } = "";
            public byte TrangThaiSanXuat { get; set; }
            public byte TrangThaiKiemDinh { get; set; }

            public string TTSanXuatText => TrangThaiSanXuat == 1 ? "Đang sản xuất" : (TrangThaiSanXuat == 2 ? "Đã SX xong" : "Chưa SX");
            public string TTKiemDinhText => TrangThaiKiemDinh == 0 ? "Chưa QC" : (TrangThaiKiemDinh == 3 ? "Đạt chuẩn" : "Đang QC");
        }

        public class LoSanXuatDetailData
        {
            public string MaLo { get; set; } = "";
            public string MaDonHang { get; set; } = "";
            public byte TrangThaiSanXuat { get; set; }
            public byte TrangThaiKiemDinh { get; set; }
            public List<ChiTietLoDTO> ChiTietLos { get; set; } = new List<ChiTietLoDTO>();
        }

        public class ChiTietLoDTO
        {
            public string MaSpct { get; set; } = "";
            public string TenSpct { get; set; } = "";
            public int SoLuongSanXuat { get; set; }
            public string NgayBatDauMay { get; set; } = "";
        }

        public class ComboSanPhamChiTietDTO { public string MaSpct { get; set; } = ""; public string TenSpct { get; set; } = ""; }

        // Class hứng dữ liệu chi tiết từ API GET /api/DonDatHang/{id}
        public class DonHangDetailResponse
        {
            public bool ThanhCong { get; set; }
            public string ThongBao { get; set; } = "";
            public DonHangFullDTO Data { get; set; } = new DonHangFullDTO();
        }

        public class DonHangFullDTO
        {
            public string MaDonHang { get; set; } = "";
            public int MaKh { get; set; }
            public string TenKh { get; set; } = "";
            public List<ChiTietDonDTO>? ChiTiets { get; set; } // Khớp "chiTiets"
        }

        public class ChiTietDonDTO
        {
            public string MaSpct { get; set; } = "";                // Khớp "maSpct"
            public string TenSanPhamChiTiet { get; set; } = "";     // Khớp "tenSanPhamChiTiet"
            public string TenMau { get; set; } = "";                // Khớp "tenMau"
            public string TenKichThuoc { get; set; } = "";          // Khớp "tenKichThuoc"
            public int SoLuongDat { get; set; }                     // Khớp "soLuongDat"
            public int SoLuongDaGiao { get; set; }                  // Khớp "soLuongDaGiao"
            public int SoLuongConLai { get; set; }                  // Khớp "soLuongConLai"
        }

        // Class hiển thị trên DataGrid tạo Lô Sản Xuất
        /*
        public class ChiTietLoSanXuatDTO
        {
            public string MaSpct { get; set; } = "";
            public string TenSpct { get; set; } = "";
            public int SoLuongDonDat { get; set; }  // Số lượng khách đặt ban đầu (Tham chiếu)
            public int SoLuongSanXuat { get; set; } // Số lượng xưởng sẽ may (Mặc định = Số lượng đặt)
        }

        // Danh sách tạm hiển thị trên DataGrid chi tiết của form Tạo Lô
        private ObservableCollection<ChiTietLoSanXuatDTO> _tempLoSKUList = new ObservableCollection<ChiTietLoSanXuatDTO>();
        
        // DTO cho ComboBox Đơn Đặt Hàng
        */
        public class DonDatHangComboDTO
        {
            public string MaDonHang { get; set; } = "";
            public string TenKh { get; set; } = "";
            public string Display => $"{MaDonHang} - KH: {TenKh}";
        }

        private string _selectedMaLo = "";
        private byte _oldTrangThaiSX = 1;
        private ObservableCollection<ChiTietLoDTO> _tempChiTietLos = new ObservableCollection<ChiTietLoDTO>();

        public LoSanXuatView()
        {
            InitializeComponent();
            DgChiTietLo.ItemsSource = _tempChiTietLos;
            this.Loaded += async (s, e) =>
            {
                await LoadComboboxes();
                LoadDanhSachLo();
            };
        }

        private async Task LoadComboboxes()
        {
            try
            {
                // Gọi API Sản phẩm chi tiết (Trả về Array trực tiếp)
                var resSpct = await ApiClient.Instance.GetAsync<List<ComboSanPhamChiTietDTO>>("SanPhamChiTiet");
                if (resSpct != null) CmbChonSPCT.ItemsSource = resSpct;

                // Gọi API Đơn hàng có TrangThai = 1 (Đã duyệt) để đổ vào ComboBox
                var resDh = await ApiClient.Instance.GetAsync<DonDatHangListResponse>("DonDatHang?trangThai=1");
                if (resDh != null && resDh.ThanhCong) CmbDonHang.ItemsSource = resDh.Data;
            }
            catch (Exception ex)
            {
                ShowMessage("Lỗi kết nối khi tải ComboBox: " + ex.Message, true);
            }
        }

        private async void LoadDanhSachLo()
        {
            try
            {
                string endpoint = "LoSanXuat?";
                string tuKhoa = TxtTimKiem.Text.Trim();

                if (!string.IsNullOrWhiteSpace(tuKhoa)) endpoint += $"tuKhoa={Uri.EscapeDataString(tuKhoa)}&";
                if (CmbLocTTSX.SelectedValue != null && CmbLocTTSX.SelectedValue.ToString() != "")
                    endpoint += $"trangThaiSanXuat={CmbLocTTSX.SelectedValue}&";
                if (CmbLocTTQC.SelectedValue != null && CmbLocTTQC.SelectedValue.ToString() != "")
                    endpoint += $"trangThaiKiemDinh={CmbLocTTQC.SelectedValue}&";

                var res = await ApiClient.Instance.GetAsync<LoSanXuatListResponse>(endpoint.TrimEnd('?', '&'));
                if (res != null && res.ThanhCong)
                {
                    DgLoSanXuat.ItemsSource = res.Data;
                }
            }
            catch (Exception ex) { ShowMessage("Lỗi tải danh sách Lô: " + ex.Message, true); }
        }

        private void BtnTimKiem_Click(object sender, RoutedEventArgs e) => LoadDanhSachLo();
        private void TxtTimKiem_KeyDown(object sender, KeyEventArgs e) { if (e.Key == Key.Enter) LoadDanhSachLo(); }
        private void BoLoc_SelectionChanged(object sender, SelectionChangedEventArgs e) => LoadDanhSachLo();

        private void BtnLamMoi_Click(object sender, RoutedEventArgs e)
        {
            TxtTimKiem.Clear(); CmbLocTTSX.SelectedIndex = 0; CmbLocTTQC.SelectedIndex = 0;
            LoadDanhSachLo(); LamTrongForm();
        }

        private async void DgLoSanXuat_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DgLoSanXuat.SelectedItem is LoSanXuatDTO row)
            {
                _selectedMaLo = row.MaLo;
                PanelThaoTac.IsEnabled = true;

                // Ẩn Form thêm SKU và Ẩn ComboBox chọn Đơn (Bật TextBox ReadOnly lên)
                PanelThemSKU.Visibility = Visibility.Collapsed;
                CmbDonHang.Visibility = Visibility.Collapsed;
                TxtMaDonHangReadOnly.Visibility = Visibility.Visible;

                var resDetail = await ApiClient.Instance.GetAsync<LoSanXuatDetailResponse>($"LoSanXuat/{_selectedMaLo}");
                if (resDetail != null && resDetail.ThanhCong && resDetail.Data != null)
                {
                    var data = resDetail.Data;
                    TxtMaLo.Text = data.MaLo;
                    TxtMaDonHangReadOnly.Text = data.MaDonHang;
                    TxtTrangThaiQC.Text = data.TrangThaiKiemDinh == 0 ? "Chưa QC" : (data.TrangThaiKiemDinh == 3 ? "Đạt chuẩn" : "Đang QC");

                    _oldTrangThaiSX = data.TrangThaiSanXuat;
                    CmbTrangThaiSX.SelectedValue = data.TrangThaiSanXuat.ToString();

                    if (data.TrangThaiKiemDinh == 3)
                    {
                        BannerKhoaLo.Visibility = Visibility.Visible;
                        CmbTrangThaiSX.IsEnabled = false;
                        BtnLuu.IsEnabled = false;
                        BtnLuu.Background = Brushes.Gray;
                    }
                    else
                    {
                        BannerKhoaLo.Visibility = Visibility.Collapsed;
                        CmbTrangThaiSX.IsEnabled = true;
                        BtnLuu.IsEnabled = true;
                        BtnLuu.Background = new SolidColorBrush(Color.FromRgb(37, 99, 235));
                    }

                    _tempChiTietLos.Clear();
                    if (data.ChiTietLos != null) foreach (var item in data.ChiTietLos) _tempChiTietLos.Add(item);

                    ShowMessage($"Đang xem chi tiết Lô: {_selectedMaLo}", false);
                }
            }
        }

        private void BtnThemMoi_Click(object sender, RoutedEventArgs e) => LamTrongForm();

        private async void LamTrongForm()
        {
            DgLoSanXuat.SelectedItem = null;
            _selectedMaLo = "";
            TxtMaLo.Text = "--- Tự động tạo ---";

            // Hiện ComboBox chọn đơn hàng, ẩn TextBox ReadOnly
            CmbDonHang.Visibility = Visibility.Visible;
            TxtMaDonHangReadOnly.Visibility = Visibility.Collapsed;
            CmbDonHang.SelectedIndex = -1;

            CmbTrangThaiSX.SelectedIndex = 0;
            TxtTrangThaiQC.Text = "Chưa kiểm định";

            BannerKhoaLo.Visibility = Visibility.Collapsed;
            CmbTrangThaiSX.IsEnabled = true;
            BtnLuu.IsEnabled = true;
            BtnLuu.Background = new SolidColorBrush(Color.FromRgb(37, 99, 235));

            PanelThemSKU.Visibility = Visibility.Visible;
            _tempChiTietLos.Clear();

            TxtSoLuong.Clear();
            DpNgayMay.SelectedDate = DateTime.Now;
            PanelThaoTac.IsEnabled = false;

            ShowMessage("Chọn Đơn hàng và thêm các SKU vào danh sách trước khi Lưu.", false);

            // Tải lại list Đơn Hàng để đảm bảo có đơn mới nhất vừa được duyệt
            var resDh = await ApiClient.Instance.GetAsync<DonDatHangListResponse>("DonDatHang?trangThai=1");
            if (resDh != null && resDh.ThanhCong) CmbDonHang.ItemsSource = resDh.Data;
        }

        private void BtnThemSKUVaoList_Click(object sender, RoutedEventArgs e)
        {
            if (CmbChonSPCT.SelectedValue == null) { ShowMessage("Vui lòng chọn SKU!", true); return; }
            if (!int.TryParse(TxtSoLuong.Text, out int sl) || sl <= 0) { ShowMessage("Số lượng phải là số nguyên > 0!", true); return; }

            string maSpct = CmbChonSPCT.SelectedValue.ToString() ?? "";
            string tenSpct = ((ComboSanPhamChiTietDTO)CmbChonSPCT.SelectedItem).TenSpct;

            if (_tempChiTietLos.Any(x => x.MaSpct == maSpct))
            {
                ShowMessage("SKU này đã được thêm vào danh sách bên dưới!", true); return;
            }

            _tempChiTietLos.Add(new ChiTietLoDTO
            {
                MaSpct = maSpct,
                TenSpct = tenSpct,
                SoLuongSanXuat = sl,
                NgayBatDauMay = DpNgayMay.SelectedDate?.ToString("yyyy-MM-dd") ?? DateTime.Now.ToString("yyyy-MM-dd")
            });

            TxtSoLuong.Clear();
            ShowMessage($"Đã thêm {tenSpct} vào danh sách chờ.", false);
        }

        private async void BtnLuu_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                BtnLuu.IsEnabled = false; BtnLuu.Content = "⏳ Đang xử lý...";

                if (string.IsNullOrEmpty(_selectedMaLo))
                {
                    if (CmbDonHang.SelectedValue == null) { ShowMessage("Vui lòng chọn một Đơn hàng!", true); return; }
                    if (_tempChiTietLos.Count == 0) { ShowMessage("Lô sản xuất phải có ít nhất 1 SKU!", true); return; }

                    var reqCreate = new
                    {
                        MaDonHang = CmbDonHang.SelectedValue.ToString(),
                        NguoiTaoLoId = PhienLamViec.TenDangNhap ?? "NV001",
                        ChiTietLos = _tempChiTietLos.Select(x => new
                        {
                            MaSpct = x.MaSpct,
                            SoLuongSanXuat = x.SoLuongSanXuat,
                            NgayBatDauMay = x.NgayBatDauMay
                        }).ToList()
                    };

                    var res = await ApiClient.Instance.PostAsync<object, ApiResponseDTO>("LoSanXuat", reqCreate);
                    if (res != null && res.ThanhCong)
                    {
                        ShowMessage("✔ " + res.ThongBao, false);
                        LoadDanhSachLo(); LamTrongForm();
                    }
                    else ShowMessage(res?.ThongBao ?? "Lỗi tạo Lô!", true);
                }
                else
                {
                    byte ttSX = 1;
                    if (CmbTrangThaiSX.SelectedValue != null && byte.TryParse(CmbTrangThaiSX.SelectedValue.ToString(), out byte t)) ttSX = t;

                    if (_oldTrangThaiSX == 2 && ttSX == 1)
                    {
                        ShowMessage("Lỗi nghiệp vụ: Không thể lùi trạng thái từ 'Đã SX xong' về 'Đang sản xuất'!", true);
                        return;
                    }

                    var reqUpdate = new { TrangThaiSanXuat = ttSX };
                    var res = await ApiClient.Instance.PutAsync<object, ApiResponseDTO>($"LoSanXuat/{_selectedMaLo}/trang-thai-san-xuat", reqUpdate);

                    if (res != null && res.ThanhCong)
                    {
                        ShowMessage("✔ " + res.ThongBao, false);
                        LoadDanhSachLo();
                    }
                    else ShowMessage(res?.ThongBao ?? "Lỗi cập nhật trạng thái!", true);
                }
            }
            catch (Exception ex) { ShowMessage("Lỗi kết nối: " + ex.Message, true); }
            finally { BtnLuu.IsEnabled = true; BtnLuu.Content = "💾 Lưu Dữ Liệu"; }
        }

        private async void BtnXoaLo_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_selectedMaLo)) return;
            if (MessageBox.Show($"Xóa vĩnh viễn Lô {_selectedMaLo} khỏi hệ thống?", "Cảnh báo", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                var success = await ApiClient.Instance.DeleteAsync($"LoSanXuat/{_selectedMaLo}");
                if (success) { ShowMessage("✔ Đã xóa lô thành công!", false); LoadDanhSachLo(); LamTrongForm(); }
            }
        }

        // Sự kiện: Khi chọn Đơn đặt hàng đã duyệt từ ComboBox
        // Sự kiện: Khi chọn Đơn đặt hàng đã duyệt từ ComboBox
        private async void CmbDonHang_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!(CmbDonHang.SelectedItem is DonDatHangComboDTO donChon) || string.IsNullOrEmpty(donChon.MaDonHang))
                return;

            string maDonChon = donChon.MaDonHang;

            try
            {
                ShowMessage($"⏳ Đang tải danh sách sản phẩm của đơn hàng '{maDonChon}'...", false);

                // 1. Gọi API Backend lấy chi tiết của Đơn Đặt Hàng được chọn
                var res = await ApiClient.Instance.GetAsync<DonHangDetailResponse>($"DonDatHang/{maDonChon}");

                if (res != null && res.ThanhCong && res.Data != null && res.Data.ChiTiets != null)
                {
                    // 2. Xóa sạch danh sách SKU cũ trên bảng chi tiết Lô (_tempChiTietLos)
                    _tempChiTietLos.Clear();

                    // 3. TỰ ĐỘNG MAP CHUẨN XÁC: Lấy đúng Tên và Số lượng từ JSON Đơn hàng
                    foreach (var item in res.Data.ChiTiets)
                    {
                        _tempChiTietLos.Add(new ChiTietLoDTO
                        {
                            MaSpct = item.MaSpct,
                            TenSpct = item.TenSanPhamChiTiet, // 👈 ĐÃ SỬA: Khớp biến TenSanPhamChiTiet từ JSON
                            SoLuongSanXuat = item.SoLuongDat, // 👈 ĐÃ SỬA: Khớp biến SoLuongDat từ JSON (vd: 600, 400)
                            NgayBatDauMay = DateTime.Now.ToString("yyyy-MM-dd")
                        });
                    }

                    // 4. Cập nhật giao diện DataGrid
                    DgChiTietLo.Items.Refresh();

                    ShowMessage($"✔ Đã tự động nạp {_tempChiTietLos.Count} dòng sản phẩm từ Đơn hàng '{maDonChon}' vào Lô!", false);
                }
                else
                {
                    ShowMessage($"⚠️ Đơn hàng '{maDonChon}' chưa có danh sách sản phẩm chi tiết!", true);
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Lỗi tải chi tiết đơn hàng: " + ex.Message, true);
            }
        }

        private void ShowMessage(string msg, bool isError)
        {
            TxtThongBao.Text = msg;
            TxtThongBao.Foreground = isError ? Brushes.Red : Brushes.Green;
        }
    }
}