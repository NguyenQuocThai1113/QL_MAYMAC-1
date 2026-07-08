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
        // --- DTO LẤY DANH SÁCH LÔ ---
        public class LoSanXuatDTO
        {
            public string MaLo { get; set; } = "";
            public string MaDonHang { get; set; } = "";
            public DateTime NgayTaoLo { get; set; }
            public string NguoiTao { get; set; } = "";
            public byte TrangThaiSanXuat { get; set; }
            public byte TrangThaiKiemDinh { get; set; }

            public string TTSanXuatText => TrangThaiSanXuat == 1 ? "Đang sản xuất" : (TrangThaiSanXuat == 2 ? "Đã SX xong" : "Chưa SX");
            public string TTKiemDinhText => TrangThaiKiemDinh == 0 ? "Chưa QC" : (TrangThaiKiemDinh == 3 ? "Đạt chuẩn" : "Đang QC");
        }

        // --- DTO LẤY CHI TIẾT SKU TRONG LÔ ---
        public class ChiTietLoDTO
        {
            public string MaSpct { get; set; } = "";
            public string TenSpct { get; set; } = "";
            public int SoLuongSanXuat { get; set; }
            public string NgayBatDauMay { get; set; } = "";
        }

        // =========================================================================
        // ĐÃ SỬA: WRAPPER CLASS ĐỂ ĐỌC ĐÚNG ĐỊNH DẠNG "ApiResponse" TỪ BACKEND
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

        public class LoSanXuatDetailData
        {
            public List<ChiTietLoDTO> ChiTietLos { get; set; } = new List<ChiTietLoDTO>();
        }
        // =========================================================================

        public class ComboSanPhamChiTietDTO { public string MaSpct { get; set; } = ""; public string TenSpct { get; set; } = ""; }
        public class ApiResponseDTO { public bool ThanhCong { get; set; } public string ThongBao { get; set; } = ""; }

        private string _selectedMaLo = "";
        private ObservableCollection<ChiTietLoDTO> _tempChiTietLos = new ObservableCollection<ChiTietLoDTO>();

        public LoSanXuatView()
        {
            InitializeComponent();
            DgChiTietLo.ItemsSource = _tempChiTietLos;
            this.Loaded += async (s, e) =>
            {
                await LoadComboboxSPCT();
                LoadDanhSachLo();
            };
        }

        private async Task LoadComboboxSPCT()
        {
            try
            {
                var list = await ApiClient.Instance.GetAsync<List<ComboSanPhamChiTietDTO>>("sanphamchitiet");
                if (list != null) CmbChonSPCT.ItemsSource = list;
            }
            catch { }
        }

        private async void LoadDanhSachLo()
        {
            try
            {
                string endpoint = "losanxuat?";
                string tuKhoa = TxtTimKiem.Text.Trim();

                if (!string.IsNullOrWhiteSpace(tuKhoa)) endpoint += $"tuKhoa={Uri.EscapeDataString(tuKhoa)}&";
                if (CmbLocTTSX.SelectedValue != null && CmbLocTTSX.SelectedValue.ToString() != "")
                    endpoint += $"trangThaiSanXuat={CmbLocTTSX.SelectedValue}&";
                if (CmbLocTTQC.SelectedValue != null && CmbLocTTQC.SelectedValue.ToString() != "")
                    endpoint += $"trangThaiKiemDinh={CmbLocTTQC.SelectedValue}&";

                // ĐÃ SỬA: Gọi API và ép kiểu vào LoSanXuatListResponse thay vì List trực tiếp
                var res = await ApiClient.Instance.GetAsync<LoSanXuatListResponse>(endpoint.TrimEnd('?', '&'));
                if (res != null && res.ThanhCong)
                {
                    DgLoSanXuat.ItemsSource = res.Data; // Lấy danh sách từ thuộc tính Data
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

        // --- XEM CHI TIẾT LÔ ĐÃ TẠO ---
        private async void DgLoSanXuat_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DgLoSanXuat.SelectedItem is LoSanXuatDTO row)
            {
                _selectedMaLo = row.MaLo;
                PanelThaoTac.IsEnabled = true;

                // Tự động Ẩn phần thêm SKU và Khoá ô Mã Đơn Hàng vì Lô đã tạo không cho phép sửa SKU
                PanelThemSKU.Visibility = Visibility.Collapsed;
                TxtMaDonHang.IsReadOnly = true;
                TxtMaDonHang.Background = new SolidColorBrush(Color.FromRgb(241, 245, 249));

                TxtMaLo.Text = row.MaLo;
                TxtMaDonHang.Text = row.MaDonHang;
                TxtTrangThaiQC.Text = row.TTKiemDinhText;

                // Tránh lỗi null khi gán SelectedValue
                CmbTrangThaiSX.SelectedValue = row.TrangThaiSanXuat.ToString();

                // ĐÃ SỬA: Lấy chi tiết bằng Wrapper và chui vào trong .Data.ChiTietLos
                var resDetail = await ApiClient.Instance.GetAsync<LoSanXuatDetailResponse>($"losanxuat/{_selectedMaLo}");
                _tempChiTietLos.Clear();

                if (resDetail != null && resDetail.ThanhCong && resDetail.Data != null && resDetail.Data.ChiTietLos != null)
                {
                    foreach (var item in resDetail.Data.ChiTietLos)
                    {
                        _tempChiTietLos.Add(item);
                    }
                }

                ShowMessage($"Đang xem chi tiết Lô: {_selectedMaLo}", false);
            }
        }

        // --- CHUẨN BỊ TẠO LÔ MỚI ---
        private void BtnThemMoi_Click(object sender, RoutedEventArgs e) => LamTrongForm();

        private void LamTrongForm()
        {
            DgLoSanXuat.SelectedItem = null;
            _selectedMaLo = "";
            TxtMaLo.Text = "--- Tự động tạo ---";
            TxtMaDonHang.Clear();
            TxtMaDonHang.IsReadOnly = false;
            TxtMaDonHang.Background = Brushes.White;
            CmbTrangThaiSX.SelectedIndex = 0; // Đang SX
            TxtTrangThaiQC.Text = "Chưa kiểm định";

            // Hiển thị lại Panel thêm SKU và làm rỗng bảng tạm
            PanelThemSKU.Visibility = Visibility.Visible;
            _tempChiTietLos.Clear();

            TxtSoLuong.Clear();
            DpNgayMay.SelectedDate = DateTime.Now;
            PanelThaoTac.IsEnabled = false;

            ShowMessage("Nhập Mã đơn hàng và thêm các SKU vào danh sách trước khi Lưu.", false);
        }

        // --- THÊM TẠM SKU VÀO LIST TRƯỚC KHI TẠO LÔ ---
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

        // --- LƯU (TẠO MỚI HOẶC CẬP NHẬT TRẠNG THÁI) ---
        private async void BtnLuu_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                BtnLuu.IsEnabled = false; BtnLuu.Content = "⏳ Đang xử lý...";

                if (string.IsNullOrEmpty(_selectedMaLo))
                {
                    // TẠO MỚI (POST)
                    if (string.IsNullOrWhiteSpace(TxtMaDonHang.Text)) { ShowMessage("Vui lòng nhập Mã Đơn Hàng!", true); return; }
                    if (_tempChiTietLos.Count == 0) { ShowMessage("Lô sản xuất phải có ít nhất 1 SKU!", true); return; }

                    var reqCreate = new
                    {
                        MaDonHang = TxtMaDonHang.Text.Trim(),
                        NguoiTaoLoId = PhienLamViec.TenDangNhap,
                        ChiTietLos = _tempChiTietLos.Select(x => new
                        {
                            MaSPCT = x.MaSpct,
                            SoLuongSanXuat = x.SoLuongSanXuat,
                            NgayBatDauMay = x.NgayBatDauMay
                        }).ToList()
                    };

                    var res = await ApiClient.Instance.PostAsync<object, ApiResponseDTO>("losanxuat", reqCreate);
                    if (res != null && res.ThanhCong)
                    {
                        ShowMessage("✔ " + res.ThongBao, false);
                        LoadDanhSachLo(); LamTrongForm();
                    }
                    else ShowMessage(res?.ThongBao ?? "Lỗi tạo Lô!", true);
                }
                else
                {
                    // CẬP NHẬT TRẠNG THÁI (PUT)
                    byte ttSX = 1;
                    if (CmbTrangThaiSX.SelectedValue != null && byte.TryParse(CmbTrangThaiSX.SelectedValue.ToString(), out byte t)) ttSX = t;

                    var reqUpdate = new { TrangThaiSanXuat = ttSX };
                    var res = await ApiClient.Instance.PutAsync<object, ApiResponseDTO>($"losanxuat/{_selectedMaLo}/trang-thai-san-xuat", reqUpdate);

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

        // --- XÓA LÔ ---
        private async void BtnXoaLo_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_selectedMaLo)) return;
            if (MessageBox.Show($"Xóa vĩnh viễn Lô {_selectedMaLo} khỏi hệ thống?", "Cảnh báo", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                var success = await ApiClient.Instance.DeleteAsync($"losanxuat/{_selectedMaLo}");
                if (success) { ShowMessage("✔ Đã xóa lô thành công!", false); LoadDanhSachLo(); LamTrongForm(); }
            }
        }

        private void ShowMessage(string msg, bool isError)
        {
            TxtThongBao.Text = msg;
            TxtThongBao.Foreground = isError ? Brushes.Red : Brushes.Green;
        }
    }
}