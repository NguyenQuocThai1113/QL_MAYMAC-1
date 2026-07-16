using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using WpfApp_QLMAYMAC_1.Services;

namespace WpfApp_QLMAYMAC_1.Views.Kho
{
    public partial class KhoView : UserControl
    {
        // =========================================================================
        // 1. DTO CÁC LÔ TRONG KHO (MASTER) - KHỚP API: GET /Kho/lo
        // =========================================================================
        public class LoTrongKhoDTO
        {
            public string MaLo { get; set; } = "";
            public string MaDonHang { get; set; } = ""; // Khớp "MaDonDatHang" từ Backend
            public DateTime NgayTaoLo { get; set; }
            public string NguoiTaoLoId { get; set; } = "";
            public string NguoiTaoLo { get; set; } = "";

            [System.Text.Json.Serialization.JsonIgnore]
            public string NgayTaoLoText => NgayTaoLo.ToString("dd/MM/yyyy HH:mm");

            [System.Text.Json.Serialization.JsonIgnore]
            public string NguoiTao => NguoiTaoLo;
        }

        // =========================================================================
        // 2. DTO CHI TIẾT SKU TRONG KHO (DETAIL) - KHỚP API: GET /Kho/tonkho
        // =========================================================================
        public class ChiTietKhoDTO
        {
            public string MaLo { get; set; } = "";
            public string MaSpct { get; set; } = "";
            public string TenSanPham { get; set; } = "";
            public string TenMau { get; set; } = "";
            public string TenSize { get; set; } = "";

            // Thuộc tính hiển thị lên Grid
            [System.Text.Json.Serialization.JsonIgnore]
            public string TenSpct => !string.IsNullOrEmpty(TenSanPham) ? $"{TenSanPham} ({TenMau} - {TenSize})" : MaSpct;

            public int SoLuongSanXuat { get; set; }
            public int SoLuongChuaKiemDinh { get; set; }

            // SỬA: Đổi tên trường khớp chuẩn JSON (chữ hoa chữ thường) của Entity Framework[cite: 46]
            [System.Text.Json.Serialization.JsonPropertyName("soLuongQcdat")]
            public int SoLuongQcDat { get; set; }

            [System.Text.Json.Serialization.JsonPropertyName("soLuongQcLoi")]
            public int SoLuongQcLoi { get; set; }

            public int SoLuongNhapKho { get; set; }
            public int SoLuongXuatKho { get; set; }

            // Thuộc tính từ backend tính toán trả về[cite: 46]
            public int SoLuongTonKhoThat { get; set; }
            public byte TrangThaiKho { get; set; }
            public byte TrangThaiKiemDinh { get; set; }

            [System.Text.Json.Serialization.JsonIgnore]
            public int TonKhoThat => SoLuongTonKhoThat;

            [System.Text.Json.Serialization.JsonIgnore]
            public string TTKiemDinhText => TrangThaiKiemDinh switch
            {
                0 => "0: Chưa QC",
                1 => "1: Đang QC",
                2 => "2: ⚠️ Lỗi - Sửa",
                3 => "3: ✔ Đạt chuẩn",
                _ => "---"
            };
        }

        // =========================================================================
        // 3. CÁC CLASS WRAPPER & REQUEST DTO CHUẨN API
        // =========================================================================
        public class LoListResponse { public bool ThanhCong { get; set; } public List<LoTrongKhoDTO> Data { get; set; } = new List<LoTrongKhoDTO>(); }
        public class ChiTietKhoResponse { public bool ThanhCong { get; set; } public List<ChiTietKhoDTO> Data { get; set; } = new List<ChiTietKhoDTO>(); }
        public class ApiResponseDTO { public bool ThanhCong { get; set; } public string ThongBao { get; set; } = ""; }

        private string _selectedMaLo = "";
        private string _selectedMaSPCT = "";
        private List<ChiTietKhoDTO> _currentListSKU = new List<ChiTietKhoDTO>();
        private bool _laAdmin = false;
        private bool _laQuanLyQC = false;

        public KhoView()
        {
            InitializeComponent();
            this.Loaded += (s, e) => {
                PhanQuyenGiaoDien();
                LoadDanhSachLoTrongKho();
            };
        }

        // Theo nghiệp vụ:
        // - Admin: Xem + Đổi trạng thái kho + Chốt lô (duy nhất Admin).
        // - QL Kho: Xem + Đổi trạng thái kho của chi tiết lô (không Kiểm định, không Chốt lô).
        // - QL Kiểm định Chất lượng: Xem + Kiểm định chi tiết lô (nút Lưu QC).
        // - QL Sản xuất, QL Bán hàng: chỉ Xem (ẩn hết nút QC và Chốt lô).
        private void PhanQuyenGiaoDien()
        {
            _laAdmin = PhienLamViec.VaiTro == "Admin - Admin" || PhienLamViec.MaNhanVien == "NV001";
            _laQuanLyQC = PhienLamViec.VaiTro == "Kiểm định Chất lượng - Quản lý" || _laAdmin;

            PanelChotLo.Visibility = _laAdmin ? Visibility.Visible : Visibility.Collapsed;
            PanelDanhGiaQC.Visibility = _laQuanLyQC ? Visibility.Visible : Visibility.Collapsed;
        }

        // --- BƯỚC 1: TẢI DANH SÁCH LÔ TRONG KHO (GET /ChitietLoTonKho/lo) ---
        private async void LoadDanhSachLoTrongKho()
        {
            try
            {
                string tuKhoa = TxtTimKiem.Text.Trim();
                string endpoint = "ChitietLoTonKho/lo" + (!string.IsNullOrEmpty(tuKhoa) ? $"?tuKhoa={Uri.EscapeDataString(tuKhoa)}" : "");

                var res = await ApiClient.Instance.GetAsync<LoListResponse>(endpoint);
                if (res != null && res.ThanhCong)
                {
                    DgDanhSachLo.ItemsSource = res.Data;
                }
            }
            catch (Exception ex) { ShowMessage("Lỗi tải danh sách Lô trong kho: " + ex.Message, true); }
        }

        private void BtnTimKiem_Click(object sender, RoutedEventArgs e) => LoadDanhSachLoTrongKho();
        private void TxtTimKiem_KeyDown(object sender, KeyEventArgs e) { if (e.Key == Key.Enter) LoadDanhSachLoTrongKho(); }

        private void BtnLamMoi_Click(object sender, RoutedEventArgs e)
        {
            TxtTimKiem.Clear();
            DgDanhSachLo.SelectedItem = null;
            DgChiTietKho.ItemsSource = null;
            LamTrongFormQC();
            LoadDanhSachLoTrongKho();
        }

        // --- BƯỚC 2: CHỌN LÔ -> GỌI API GET /ChitietLoTonKho/tonkho ĐỂ LẤY CHI TIẾT SKU TRONG KHO ---
        private async void DgDanhSachLo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DgDanhSachLo.SelectedItem is LoTrongKhoDTO lo)
            {
                _selectedMaLo = lo.MaLo;
                LamTrongFormQC();
                await LoadChiTietSKUCuaLo(_selectedMaLo);
            }
        }

        private async Task LoadChiTietSKUCuaLo(string maLo)
        {
            try
            {
                // SỬA ĐƯỜNG DẪN API TRỎ ĐÚNG TÊN CONTROLLER[cite: 46]
                var res = await ApiClient.Instance.GetAsync<ChiTietKhoResponse>($"ChitietLoTonKho/tonkho?tuKhoa={Uri.EscapeDataString(maLo)}");
                if (res != null && res.ThanhCong && res.Data != null)
                {
                    // Lọc mảng trả về theo đúng Mã Lô đang chọn
                    _currentListSKU = res.Data.Where(x => x.MaLo == maLo).ToList();
                    DgChiTietKho.ItemsSource = _currentListSKU;
                }
            }
            catch (Exception ex) { ShowMessage("Lỗi tải chi tiết SKU kho: " + ex.Message, true); }
        }

        // --- BƯỚC 3: CHỌN SKU TRÊN KỆ -> HIỆN THÔNG TIN ĐỂ ĐÁNH GIÁ QC ---
        private void DgChiTietKho_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DgChiTietKho.SelectedItem is ChiTietKhoDTO sku)
            {
                _selectedMaSPCT = sku.MaSpct;
                TxtLabelSKU.Text = sku.TenSpct;
                TxtViewMaLo.Text = sku.MaLo;
                TxtViewMaSPCT.Text = sku.MaSpct;

                // Nạp số lượng hiện tại lên ô nhập
                TxtNhapQcDat.Text = sku.SoLuongQcDat.ToString();
                TxtNhapQcLoi.Text = sku.SoLuongQcLoi.ToString();
                CmbTrangThaiQC.SelectedValue = sku.TrangThaiKiemDinh.ToString();

                bool isDaChot = (sku.TrangThaiKiemDinh == 3);
                BtnLuuQC.IsEnabled = !isDaChot && _laQuanLyQC;

                // Khóa input nếu đã chốt QC
                TxtNhapQcDat.IsReadOnly = isDaChot;
                TxtNhapQcLoi.IsReadOnly = isDaChot;

                if (isDaChot) ShowMessage("🔒 SKU này đã Đạt chuẩn QC (Đã chốt). Khóa thao tác đánh giá!", true);
                else ShowMessage($"Đang đánh giá chất lượng cho SKU: {sku.MaSpct}", false);
            }
        }

        private void LamTrongFormQC()
        {
            _selectedMaSPCT = "";
            TxtLabelSKU.Text = "Chưa chọn SKU nào từ bảng bên trái";
            TxtViewMaLo.Text = "---";
            TxtViewMaSPCT.Text = "---";
            TxtNhapQcDat.Clear();
            TxtNhapQcLoi.Clear();
            CmbTrangThaiQC.SelectedIndex = 0;
            BtnLuuQC.IsEnabled = false;
        }

        // --- BƯỚC 4: LƯU ĐÁNH GIÁ QC CHO TỪNG SKU (PUT /ChitietLoTonKho/kiem-dinh) ---
        private async void BtnLuuQC_Click(object sender, RoutedEventArgs e)
        {
            if (!_laQuanLyQC)
            {
                ShowMessage("Bạn không có quyền thực hiện Kiểm định chất lượng!", true); return;
            }
            if (string.IsNullOrEmpty(_selectedMaLo) || string.IsNullOrEmpty(_selectedMaSPCT))
            {
                ShowMessage("Vui lòng chọn 1 SKU từ danh sách kệ kho bên trên!", true); return;
            }

            if (!int.TryParse(TxtNhapQcDat.Text, out int slDat) || slDat < 0 ||
                !int.TryParse(TxtNhapQcLoi.Text, out int slLoi) || slLoi < 0)
            {
                ShowMessage("Số lượng QC Đạt và Lỗi phải là số nguyên >= 0!", true); return;
            }

            try
            {
                BtnLuuQC.IsEnabled = false; BtnLuuQC.Content = "⏳ Đang lưu...";

                var req = new
                {
                    MaLo = _selectedMaLo,
                    MaSpct = _selectedMaSPCT,
                    SoLuongQcDat = slDat,
                    SoLuongQcLoi = slLoi
                };

                // Gọi Endpoint kiểm định[cite: 46]
                var res = await ApiClient.Instance.PutAsync<object, ApiResponseDTO>("ChitietLoTonKho/kiem-dinh", req);

                if (res != null && res.ThanhCong)
                {
                    ShowMessage("✔ " + res.ThongBao, false);
                    await LoadChiTietSKUCuaLo(_selectedMaLo);
                }
                else ShowMessage(res?.ThongBao ?? "Lưu đánh giá QC thất bại! Số lượng QC đã vượt quá tổng sản xuất.", true);
            }
            catch (Exception ex) { ShowMessage("Lỗi kết nối: " + ex.Message, true); }
            finally { BtnLuuQC.IsEnabled = true; BtnLuuQC.Content = "💾 LƯU ĐÁNH GIÁ QC SẢN PHẨM NÀY"; }
        }

        // --- BƯỚC 5: ADMIN CHỐT LÔ SẢN XUẤT (PUT /ChitietLoTonKho/chot-lo/{maLo}) ---
        private async void BtnChotLo_Click(object sender, RoutedEventArgs e)
        {
            if (!_laAdmin)
            {
                ShowMessage("Chỉ Admin mới có quyền Chốt Lô!", true); return;
            }
            if (string.IsNullOrEmpty(_selectedMaLo))
            {
                ShowMessage("Vui lòng chọn Lô cần chốt từ bảng số 1!", true); return;
            }

            if (_currentListSKU.Any(k => k.TrangThaiKho != 1 || k.TrangThaiKiemDinh != 1))
            {
                // Note: Logic này phụ thuộc DB của bạn, tôi để message cảnh báo hiển thị theo Backend
            }

            if (MessageBox.Show($"Xác nhận CHỐT LÔ {_selectedMaLo}?\n\nLưu ý: Sau khi chốt, Lô hàng sẽ sẵn sàng xuất kho giao bán và chuyển trạng thái Đơn hàng sang '3: Đã chốt lô'!", "Xác nhận quyền Giám đốc", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    BtnChotLo.IsEnabled = false;

                    // Gọi API Endpoint chốt lô[cite: 46]
                    var res = await ApiClient.Instance.PutAsync<object, ApiResponseDTO>($"ChitietLoTonKho/chot-lo/{_selectedMaLo}", new { });
                    if (res != null && res.ThanhCong)
                    {
                        ShowMessage("👑 " + res.ThongBao, false);
                        LoadDanhSachLoTrongKho();
                        LamTrongFormQC();
                    }
                    else ShowMessage(res?.ThongBao ?? "Chốt lô thất bại! Kiểm tra lại điều kiện kho dưới DB.", true);
                }
                catch (Exception ex) { ShowMessage("Lỗi hệ thống: " + ex.Message, true); }
                finally { BtnChotLo.IsEnabled = true; }
            }
        }

        private void ShowMessage(string msg, bool isError)
        {
            TxtThongBao.Text = msg;
            TxtThongBao.Foreground = isError ? Brushes.Red : Brushes.Green;
        }
    }
}