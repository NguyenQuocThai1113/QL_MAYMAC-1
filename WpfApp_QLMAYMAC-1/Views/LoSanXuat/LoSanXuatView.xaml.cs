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
            public string NguoiTaoLo { get; set; } = ""; // Đã sửa từ NguoiTao -> NguoiTaoLo theo JSON Backend
            public byte TrangThaiSanXuat { get; set; }
            public byte TrangThaiKiemDinh { get; set; }

            public string TTSanXuatText => TrangThaiSanXuat == 1 ? "Đang sản xuất" : (TrangThaiSanXuat == 2 ? "Đã SX xong" : "Chưa SX");
            public string TTKiemDinhText => TrangThaiKiemDinh == 0 ? "Chưa QC" : (TrangThaiKiemDinh == 3 ? "Đạt chuẩn" : "Đang QC");
            public string NguoiTao => NguoiTaoLo;
        }

        public class LoSanXuatDetailData
        {
            public string MaLo { get; set; } = "";
            public string MaDonHang { get; set; } = "";
            public byte TrangThaiSanXuat { get; set; }
            public byte TrangThaiKiemDinh { get; set; }
            public List<ChiTietLoDTO> ChiTiets { get; set; } = new List<ChiTietLoDTO>(); // Khớp "ChiTiets" từ Backend
        }

        public class ChiTietLoDTO
        {
            public string MaSpct { get; set; } = "";

            // Giữ lại đúng 1 biến TenSPCT (Khớp với JSON API và Binding ở XAML)
            public string TenSPCT { get; set; } = "";

            public int SoLuongSanXuat { get; set; }
            public int SoLuongCanSua { get; set; }
            public string NgayBatDauMay { get; set; } = "";
        }
        public class ComboSanPhamChiTietDTO { public string MaSpct { get; set; } = ""; public string TenSpct { get; set; } = ""; }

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
            public List<ChiTietDonDTO>? ChiTiets { get; set; }
        }

        public class ChiTietDonDTO
        {
            public string MaSpct { get; set; } = "";
            public string TenSPCT { get; set; } = "";               // ĐÃ SỬA: Khớp JSON "TenSPCT" từ DonDatHangController     
            public int TongSoLuongDat { get; set; }                 // ĐÃ SỬA: Khớp JSON "TongSoLuongDat"     
        }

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
                PhanQuyenGiaoDien();
                await LoadComboboxes();
                LoadDanhSachLo();
            };
        }

        // Theo nghiệp vụ:
        // - Admin: Tạo/Sửa/Xóa Lô, đổi trạng thái sản xuất.
        // - QL Sản xuất: CHỈ được đổi trạng thái sản xuất (không được Tạo/Xóa Lô).
        // - QL Kho: CHỈ Xem + Tìm kiếm.
        private bool _laAdmin, _laQuanLySanXuat, _laQuanLyKho;
        private void PhanQuyenGiaoDien()
        {
            string vaiTro = PhienLamViec.VaiTro?.Trim() ?? "";
            _laAdmin = vaiTro == "Admin - Admin" || PhienLamViec.MaNhanVien == "NV001";
            _laQuanLySanXuat = vaiTro == "Sản xuất - Quản lý" || _laAdmin;
            _laQuanLyKho = vaiTro == "Kho - Quản lý" || _laAdmin;

            // Chỉ Admin được Tạo lô mới / Xóa lô
            BtnThemMoi.Visibility = _laAdmin ? Visibility.Visible : Visibility.Collapsed;
            PanelThaoTac.Visibility = _laAdmin ? Visibility.Visible : Visibility.Collapsed;

            // Admin + QL Sản xuất được phép Lưu (tạo lô hoặc đổi trạng thái SX); QL Kho chỉ xem
            BtnLuu.Visibility = (_laAdmin || _laQuanLySanXuat) ? Visibility.Visible : Visibility.Collapsed;
            CmbTrangThaiSX.IsEnabled = (_laAdmin || _laQuanLySanXuat);
        }

        private async Task LoadComboboxes()
        {
            try
            {
                var resSpct = await ApiClient.Instance.GetAsync<List<ComboSanPhamChiTietDTO>>("SanPhamChiTiet");
                if (resSpct != null) CmbChonSPCT.ItemsSource = resSpct;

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

                if (!string.IsNullOrWhiteSpace(tuKhoa)) endpoint += $"keyword={Uri.EscapeDataString(tuKhoa)}&"; // Khớp tham số "keyword" Backend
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
                    if (data.ChiTiets != null) foreach (var item in data.ChiTiets) _tempChiTietLos.Add(item);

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
                TenSPCT = tenSpct,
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
                        NguoiTaoLoId = PhienLamViec.MaNhanVien ?? "NV001",
                        ChiTietLos = _tempChiTietLos.Select(x => new
                        {
                            MaSPCT = x.MaSpct, // ĐÃ SỬA: Đổi MapSPCT chữ hoa theo cấu trúc Backend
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

        private async void CmbDonHang_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!(CmbDonHang.SelectedItem is DonDatHangComboDTO donChon) || string.IsNullOrEmpty(donChon.MaDonHang))
                return;

            string maDonChon = donChon.MaDonHang;

            try
            {
                ShowMessage($"⏳ Đang tải danh sách sản phẩm của đơn hàng '{maDonChon}'...", false);

                var res = await ApiClient.Instance.GetAsync<DonHangDetailResponse>($"DonDatHang/{maDonChon}");

                if (res != null && res.ThanhCong && res.Data != null && res.Data.ChiTiets != null)
                {
                    _tempChiTietLos.Clear();

                    foreach (var item in res.Data.ChiTiets)
                    {
                        _tempChiTietLos.Add(new ChiTietLoDTO
                        {
                            MaSpct = item.MaSpct,
                            TenSPCT = item.TenSPCT, // Khớp TenSPCT từ JSON Đơn Đặt Hàng
                            SoLuongSanXuat = item.TongSoLuongDat, // Khớp TongSoLuongDat
                            NgayBatDauMay = DateTime.Now.ToString("yyyy-MM-dd")
                        });
                    }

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