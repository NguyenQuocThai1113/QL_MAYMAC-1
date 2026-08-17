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
            public string NguoiTaoLo { get; set; } = "";
            public byte TrangThaiSanXuat { get; set; }
            public byte TrangThaiKiemDinh { get; set; }

            public string TTSanXuatText => TrangThaiSanXuat switch
            {
                1 => "Đang sản xuất",
                2 => "Đang sửa hàng lỗi",
                3 => "Đã sửa xong",
                4 => "Đã SX xong",
                _ => "Chưa SX"
            };
            public string TTKiemDinhText => TrangThaiKiemDinh switch
            {
                0 => "Chưa QC",
                1 => "Đang QC",
                2 => "Có lỗi cần sửa",
                3 => "Đạt chuẩn",
                _ => "Không xác định"
            };
            public string NguoiTao => NguoiTaoLo;

            // Biến lưu trạng thái hiển thị động 3 mức theo yêu cầu
            private string _hienThiTrangThai = "⏳ Chưa chốt lô";

            [System.Text.Json.Serialization.JsonIgnore]
            public string TrangThaiChotLoText
            {
                get => _hienThiTrangThai;
                set => _hienThiTrangThai = value;
            }
        }

        public class LoSanXuatDetailData
        {
            public string MaLo { get; set; } = "";
            public string MaDonHang { get; set; } = "";
            public byte TrangThaiSanXuat { get; set; }
            public byte TrangThaiKiemDinh { get; set; }
            public List<ChiTietLoDTO> ChiTiets { get; set; } = new List<ChiTietLoDTO>();
        }

        public class ChiTietLoDTO
        {
            public string MaSpct { get; set; } = "";
            public string TenSPCT { get; set; } = "";
            public int SoLuongSanXuat { get; set; }
            public int SoLuongCanSua { get; set; }
            public string NgayBatDauMay { get; set; } = "";
        }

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
            public byte TrangThai { get; set; } // Hứng trạng thái đơn hàng (5 là hoàn tất)
            public List<ChiTietDonDTO>? ChiTiets { get; set; }
        }

        public class ChiTietDonDTO
        {
            public string MaSpct { get; set; } = "";
            public string TenSPCT { get; set; } = "";
            public int TongSoLuongDat { get; set; }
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

        private void PhanQuyenGiaoDien()
        {
            bool coQuyenXem = PhienLamViec.VaiTro == "Admin - Admin" ||
                              PhienLamViec.VaiTro == "Sản xuất - Quản lý" ||
                              PhienLamViec.VaiTro == "Kho - Quản lý";
            RootPanel.IsEnabled = coQuyenXem;

            bool laAdmin = PhienLamViec.VaiTro == "Admin - Admin";
            CmbDonHang.IsEnabled = laAdmin;
            BtnThemMoi.IsEnabled = laAdmin;
            BtnXoaLo.IsEnabled = laAdmin;

            bool coQuyenSuaTienDo = PhienLamViec.VaiTro == "Admin - Admin" ||
                                    PhienLamViec.VaiTro == "Sản xuất - Quản lý";
            CmbTrangThaiSX.IsEnabled = coQuyenSuaTienDo;
        }

        private async Task LoadComboboxes()
        {
            try
            {
                var resDh = await ApiClient.Instance.GetAsync<DonDatHangListResponse>("DonDatHang?trangThai=1");
                if (resDh != null && resDh.ThanhCong) CmbDonHang.ItemsSource = resDh.Data;
            }
            catch (Exception ex)
            {
                ShowMessage("Lỗi kết nối khi tải ComboBox: " + ex.Message, true);
            }
        }

        //private async void LoadDanhSachLo()
        //{
        //    try
        //    {
        //        string endpoint = "LoSanXuat?";
        //        string tuKhoa = TxtTimKiem.Text.Trim();

        //        if (!string.IsNullOrWhiteSpace(tuKhoa)) endpoint += $"keyword={Uri.EscapeDataString(tuKhoa)}&";
        //        if (CmbLocTTSX.SelectedItem is ComboBoxItem selectedTTSX && selectedTTSX.Tag != null && !string.IsNullOrWhiteSpace(selectedTTSX.Tag.ToString()))
        //        {
        //            endpoint += $"trangThaiSanXuat={selectedTTSX.Tag}&";
        //        }

        //        if (CmbLocTTQC.SelectedValue != null && CmbLocTTQC.SelectedValue.ToString() != "")
        //            endpoint += $"trangThaiKiemDinh={CmbLocTTQC.SelectedValue}&";

        //        var res = await ApiClient.Instance.GetAsync<LoSanXuatListResponse>(endpoint.TrimEnd('?', '&'));
        //        if (res != null && res.ThanhCong)
        //        {
        //            DgLoSanXuat.ItemsSource = res.Data;
        //        }
        //    }
        //    catch (Exception ex) { ShowMessage("Lỗi tải danh sách Lô: " + ex.Message, true); }
        //}
        private async void LoadDanhSachLo()
        {
            try
            {
                string endpoint = "LoSanXuat?";
                string tuKhoa = TxtTimKiem.Text.Trim();

                if (!string.IsNullOrWhiteSpace(tuKhoa)) endpoint += $"keyword={Uri.EscapeDataString(tuKhoa)}&";
                if (CmbLocTTSX.SelectedItem is ComboBoxItem selectedTTSX && selectedTTSX.Tag != null && !string.IsNullOrWhiteSpace(selectedTTSX.Tag.ToString()))
                {
                    endpoint += $"trangThaiSanXuat={selectedTTSX.Tag}&";
                }

                if (CmbLocTTQC.SelectedValue != null && CmbLocTTQC.SelectedValue.ToString() != "")
                    endpoint += $"trangThaiKiemDinh={CmbLocTTQC.SelectedValue}&";

                var res = await ApiClient.Instance.GetAsync<LoSanXuatListResponse>(endpoint.TrimEnd('?', '&'));
                if (res != null && res.ThanhCong && res.Data != null)
                {
                    var danhSachLo = res.Data;

                    // --- BỔ SUNG: DUYỆT QUA TỪNG LÔ ĐỂ GÁN TRẠNG THÁI CHUẨN NGAY KHI LOAD ---
                    foreach (var lo in danhSachLo)
                    {
                        // 1. Mặc định theo kiểm định trước
                        if (lo.TrangThaiKiemDinh == 3)
                        {
                            lo.TrangThaiChotLoText = "🔒 Đã chốt lô";
                        }
                        else
                        {
                            lo.TrangThaiChotLoText = "⏳ Chưa chốt lô";
                        }

                        // 2. Kiểm tra nếu có mã đơn hàng thì gọi ngầm để check xem đơn đã hoàn thành chưa (Trạng thái == 5)
                        if (!string.IsNullOrEmpty(lo.MaDonHang))
                        {
                            try
                            {
                                var resDonHang = await ApiClient.Instance.GetAsync<DonHangDetailResponse>($"DonDatHang/{lo.MaDonHang}");
                                if (resDonHang != null && resDonHang.ThanhCong && resDonHang.Data != null)
                                {
                                    if (resDonHang.Data.TrangThai == 5)
                                    {
                                        lo.TrangThaiChotLoText = "🏁 Đơn đã hoàn thành";
                                    }
                                }
                            }
                            catch { /* Bỏ qua lỗi nhỏ từng dòng để không làm gián đoạn việc hiển thị */ }
                        }
                    }

                    DgLoSanXuat.ItemsSource = danhSachLo;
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

                // Kiểm tra trạng thái đơn hàng để gán chuẩn 3 trạng thái lên dòng lô
                try
                {
                    if (!string.IsNullOrEmpty(row.MaDonHang))
                    {
                        var resDonHang = await ApiClient.Instance.GetAsync<DonHangDetailResponse>($"DonDatHang/{row.MaDonHang}");
                        if (resDonHang != null && resDonHang.ThanhCong && resDonHang.Data != null)
                        {
                            if (resDonHang.Data.TrangThai == 5)
                            {
                                row.TrangThaiChotLoText = "🏁 Đơn đã hoàn thành";
                            }
                            else if (row.TrangThaiKiemDinh == 3)
                            {
                                row.TrangThaiChotLoText = "🔒 Đã chốt lô";
                            }
                            else
                            {
                                row.TrangThaiChotLoText = "⏳ Chưa chốt lô";
                            }
                            DgLoSanXuat.Items.Refresh();
                        }
                    }
                }
                catch { /* Bỏ qua nếu lỗi mạng nhỏ */ }

                bool laAdmin = PhienLamViec.VaiTro == "Admin - Admin";
                PanelThaoTac.IsEnabled = laAdmin;

                CmbDonHang.Visibility = Visibility.Collapsed;
                TxtMaDonHangReadOnly.Visibility = Visibility.Visible;

                var resDetail = await ApiClient.Instance.GetAsync<LoSanXuatDetailResponse>($"LoSanXuat/{_selectedMaLo}");
                if (resDetail != null && resDetail.ThanhCong && resDetail.Data != null)
                {
                    var data = resDetail.Data;
                    TxtMaLo.Text = data.MaLo;
                    TxtMaDonHangReadOnly.Text = data.MaDonHang;
                    TxtTrangThaiQC.Text = data.TrangThaiKiemDinh switch { 0 => "Chưa QC", 1 => "Đang QC", 2 => "Có lỗi cần sửa", 3 => "Đạt chuẩn", _ => "Không xác định" };
                    _oldTrangThaiSX = data.TrangThaiSanXuat;
                    CmbTrangThaiSX.SelectedValue = data.TrangThaiSanXuat.ToString();

                    bool coQuyenSuaTienDo = PhienLamViec.VaiTro == "Admin - Admin" || PhienLamViec.VaiTro == "Sản xuất - Quản lý";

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
                        CmbTrangThaiSX.IsEnabled = coQuyenSuaTienDo;
                        BtnLuu.IsEnabled = coQuyenSuaTienDo;
                        BtnLuu.Background = coQuyenSuaTienDo ? new SolidColorBrush(Color.FromRgb(37, 99, 235)) : Brushes.Gray;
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
            CmbTrangThaiSX.IsEnabled = false;

            bool laAdmin = PhienLamViec.VaiTro == "Admin - Admin";
            BtnLuu.IsEnabled = laAdmin;
            BtnLuu.Background = laAdmin ? new SolidColorBrush(Color.FromRgb(37, 99, 235)) : Brushes.Gray;

            _tempChiTietLos.Clear();
            PanelThaoTac.IsEnabled = false;

            ShowMessage("Chọn Đơn hàng để tự động nạp danh sách Sản phẩm chi tiết trước khi Lưu.", false);

            var resDh = await ApiClient.Instance.GetAsync<DonDatHangListResponse>("DonDatHang?trangThai=1");
            if (resDh != null && resDh.ThanhCong) CmbDonHang.ItemsSource = resDh.Data;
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
                        NguoiTaoLoId = PhienLamViec.MaNhanVien,
                        ChiTietLos = _tempChiTietLos.Select(x => new
                        {
                            MaSPCT = x.MaSpct,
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

                    if (_oldTrangThaiSX == 4 && ttSX < 4)
                    {
                        ShowMessage("Lỗi nghiệp vụ: Không thể lùi trạng thái từ 'Đã SX xong' về trạng thái trước đó!", true);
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
                            TenSPCT = item.TenSPCT,
                            SoLuongSanXuat = item.TongSoLuongDat,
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