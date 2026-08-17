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

            [System.Text.Json.Serialization.JsonPropertyName("maDonDatHang")]
            public string MaDonHang { get; set; } = "";

            [System.Text.Json.Serialization.JsonPropertyName("thoiGianTao")]
            public DateTime NgayTaoLo { get; set; }

            public string NguoiTaoLoId { get; set; } = "";
            public string NguoiTaoLo { get; set; } = "";

            public byte TrangThaiKiemDinh { get; set; }

            [System.Text.Json.Serialization.JsonIgnore]
            public string NgayTaoLoText => NgayTaoLo.ToString("dd/MM/yyyy HH:mm");

            [System.Text.Json.Serialization.JsonIgnore]
            public string NguoiTao => NguoiTaoLo;

            // Biến lưu trạng thái hiển thị động được gán từ bên ngoài vào
            private string _hienThiTrangThai = "⏳ Chưa chốt lô";

            [System.Text.Json.Serialization.JsonIgnore]
            public string TrangThaiChotLoText
            {
                get => _hienThiTrangThai;
                set => _hienThiTrangThai = value;
            }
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
            public string TTKiemDinhText
            {
                get
                {
                    // 1. Nếu chưa đụng gì tới (Chưa nhập số lượng Đạt/Lỗi) -> Chưa QC
                    if (SoLuongQcDat == 0 && SoLuongQcLoi == 0)
                        return "0: Chưa QC";

                    // 2. Nếu có hàng Lỗi -> Lỗi - Sửa
                    if (SoLuongQcLoi > 0)
                        return "2: ⚠️ Lỗi - Sửa";

                    // 3. Nếu không có lỗi, và đã QC hết (Số lượng chưa QC = 0) -> Đạt chuẩn
                    if (SoLuongQcLoi == 0 && SoLuongChuaKiemDinh == 0)
                        return "3: ✔ Đạt chuẩn";

                    // 4. Đang QC dở dang (Có nhập hàng đạt nhưng vẫn còn hàng chưa kiểm)
                    return "1: Đang QC";
                }
            }
        }

        public class DonHangTrangThaiResponse
        {
            public bool ThanhCong { get; set; }
            public DonHangTrangThaiData Data { get; set; } = new();
        }

        public class DonHangTrangThaiData
        {
            public byte TrangThai { get; set; } // Trạng thái đơn hàng (5 là hoàn tất)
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

        public KhoView()
        {
            InitializeComponent();
            this.Loaded += (s, e) => {
                PhanQuyenGiaoDien();
                LoadDanhSachLoTrongKho();
            };
        }

        // CHỈ ADMIN (GIÁM ĐỐC) MỚI ĐƯỢC THẤY VÀ BẤM NÚT CHỐT LÔ
        //private void PhanQuyenGiaoDien()
        //{
        //    bool laAdmin = PhienLamViec.VaiTro == "Ban Giám đốc - Giám đốc" ||
        //                   PhienLamViec.MaNhanVien == "NV001";

        //    PanelChotLo.Visibility = laAdmin ? Visibility.Visible : Visibility.Collapsed;
        //}

        // --- HÀM PHÂN QUYỀN MỚI ---
        private void PhanQuyenGiaoDien()
        {
            // 1. Quyền Xem màn hình ($XEM_KHO = $ADMIN, $KIEM_DINH, $KHO)
            bool coQuyenXem = PhienLamViec.VaiTro == "Admin - Admin" ||
                              PhienLamViec.VaiTro == "Kiểm định Chất lượng - Quản lý" ||
                              PhienLamViec.VaiTro == "Kho - Quản lý"||
                                PhienLamViec.VaiTro == "Bán hàng - Quản lý";

            RootPanel.IsEnabled = coQuyenXem;

            // 2. Quyền Kiểm định ($ADMIN, $KIEM_DINH)
            bool coQuyenKiemDinh = PhienLamViec.VaiTro == "Admin - Admin" ||
                                   PhienLamViec.VaiTro == "Kiểm định Chất lượng - Quản lý";

            // Khóa/Mở ô nhập liệu và nút lưu QC
            TxtNhapQcDat.IsEnabled = coQuyenKiemDinh;
            TxtNhapQcLoi.IsEnabled = coQuyenKiemDinh;
            CmbTrangThaiQC.IsEnabled = false; // Trạng thái này hệ thống tự tính, luôn khóa
            BtnLuuQC.IsEnabled = coQuyenKiemDinh;

            // 3. Quyền Chốt Lô ($ADMIN_ONLY)
            bool laAdmin = PhienLamViec.VaiTro == "Admin - Admin";

            // LUÔN MỞ PANEL CHỐT LÔ ĐỂ USER NHÌN THẤY, CHỈ KHÓA NÚT CHỐT BÊN TRONG
            //PanelChotLo.Visibility = Visibility.Visible;
            //PanelChotLo.IsEnabled = true;
            //BtnChotLo.IsEnabled = laAdmin;

            // TẠM THỜI ẨN CHỨC NĂNG CHỐT LÔ THỦ CÔNG (Đã có Trigger SQL lo)
            PanelChotLo.Visibility = Visibility.Collapsed;
            BtnChotLo.IsEnabled = false;


            // 4. Tooltip giải thích
            if (!coQuyenKiemDinh)
            {
                BtnLuuQC.ToolTip = "Chỉ bộ phận Kiểm định chất lượng mới được đánh giá QC.";
            }
            if (!laAdmin)
            {
                BtnChotLo.ToolTip = "Chỉ Giám đốc/Admin mới có quyền chốt Lô sản xuất.";
            }
        }

        // --- BƯỚC 1: TẢI DANH SÁCH LÔ TRONG KHO (GET /ChitietLoTonKho/lo) ---
        //private async void LoadDanhSachLoTrongKho()
        //{
        //    try
        //    {
        //        string tuKhoa = TxtTimKiem.Text.Trim();
        //        string endpoint = "ChitietLoTonKho/lo" + (!string.IsNullOrEmpty(tuKhoa) ? $"?tuKhoa={Uri.EscapeDataString(tuKhoa)}" : "");

        //        var res = await ApiClient.Instance.GetAsync<LoListResponse>(endpoint);
        //        if (res != null && res.ThanhCong)
        //        {
        //            DgDanhSachLo.ItemsSource = res.Data;
        //        }
        //    }
        //    catch (Exception ex) { ShowMessage("Lỗi tải danh sách Lô trong kho: " + ex.Message, true); }
        //}
        private async void LoadDanhSachLoTrongKho()
        {
            try
            {
                string tuKhoa = TxtTimKiem.Text.Trim();
                string endpoint = "ChitietLoTonKho/lo" + (!string.IsNullOrEmpty(tuKhoa) ? $"?tuKhoa={Uri.EscapeDataString(tuKhoa)}" : "");

                var res = await ApiClient.Instance.GetAsync<LoListResponse>(endpoint);
                if (res != null && res.ThanhCong && res.Data != null)
                {
                    var danhSachLo = res.Data;

                    // --- BỔ SUNG: DUYỆT QUA TỪNG LÔ ĐỂ GÁN TRẠNG THÁI CHUẨN NGAY KHI LOAD ---
                    foreach (var lo in danhSachLo)
                    {
                        // 1. Mặc định gán theo trạng thái kiểm định
                        if (lo.TrangThaiKiemDinh == 3)
                        {
                            lo.TrangThaiChotLoText = "🔒 Đã chốt lô";
                        }
                        else
                        {
                            lo.TrangThaiChotLoText = "⏳ Chưa chốt lô";
                        }

                        // 2. Gọi API để check xem đơn hàng đã hoàn thành (Trạng thái == 5) chưa
                        if (!string.IsNullOrEmpty(lo.MaDonHang))
                        {
                            try
                            {
                                // Sử dụng DonHangTrangThaiResponse đã khai báo sẵn trong KhoView.xaml.cs
                                var resDonHang = await ApiClient.Instance.GetAsync<DonHangTrangThaiResponse>($"DonDatHang/{lo.MaDonHang}");
                                if (resDonHang != null && resDonHang.ThanhCong && resDonHang.Data != null)
                                {
                                    if (resDonHang.Data.TrangThai == 5)
                                    {
                                        lo.TrangThaiChotLoText = "🏁 Đơn đã hoàn thành";
                                    }
                                }
                            }
                            catch { /* Bỏ qua lỗi kết nối nhỏ ở từng dòng để không làm đứt gãy luồng load danh sách */ }
                        }
                    }

                    DgDanhSachLo.ItemsSource = danhSachLo;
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

        //private async void DgDanhSachLo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        //{
        //    if (DgDanhSachLo.SelectedItem is LoTrongKhoDTO lo)
        //    {
        //        _selectedMaLo = lo.MaLo;
        //        LamTrongFormQC();
        //        await LoadChiTietSKUCuaLo(_selectedMaLo);
        //    }
        //}
        private async void DgDanhSachLo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DgDanhSachLo.SelectedItem is LoTrongKhoDTO lo)
            {
                _selectedMaLo = lo.MaLo;
                LamTrongFormQC();

                // KIỂM TRA TRẠNG THÁI ĐƠN HÀNG VÀ CẬP NHẬT TRỰC TIẾP LÊN DÒNG LÔ
                try
                {
                    if (!string.IsNullOrEmpty(lo.MaDonHang))
                    {
                        var resDonHang = await ApiClient.Instance.GetAsync<DonHangTrangThaiResponse>($"DonDatHang/{lo.MaDonHang}");
                        if (resDonHang != null && resDonHang.ThanhCong)
                        {
                            if (resDonHang.Data.TrangThai == 5)
                            {
                                lo.TrangThaiChotLoText = "🏁 Đơn đã hoàn thành";
                            }
                            else if (lo.TrangThaiKiemDinh == 3)
                            {
                                lo.TrangThaiChotLoText = "🔒 Đã chốt lô";
                            }
                            else
                            {
                                lo.TrangThaiChotLoText = "⏳ Chưa chốt lô";
                            }
                            // Refresh lại giao diện DataGrid để cập nhật chữ ngay lập tức
                            DgDanhSachLo.Items.Refresh();
                        }
                    }
                }
                catch { /* Bỏ qua nếu lỗi mạng nhỏ, giữ nguyên logic gốc */ }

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

                // Lấy quyền kiểm định
                bool coQuyenKiemDinh = PhienLamViec.VaiTro == "Admin - Admin" ||
                                       PhienLamViec.VaiTro == "Kiểm định Chất lượng - Quản lý";

                // Nút chỉ sáng khi: SKU chưa chốt AND User có quyền kiểm định
                BtnLuuQC.IsEnabled = !isDaChot && coQuyenKiemDinh;

                // Khóa input nếu đã chốt QC HOẶC không có quyền
                TxtNhapQcDat.IsReadOnly = isDaChot || !coQuyenKiemDinh;
                TxtNhapQcLoi.IsReadOnly = isDaChot || !coQuyenKiemDinh;

                if (isDaChot) ShowMessage("🔒 SKU này đã Đạt chuẩn QC (Đã chốt). Khóa thao tác đánh giá!", true);
                else if (!coQuyenKiemDinh) ShowMessage($"Đang xem SKU: {sku.MaSpct}. Bạn không có quyền đánh giá QC.", false);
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

            // Khóa nút mặc định, hàm SelectionChanged sẽ lo việc bật
            BtnLuuQC.IsEnabled = false;
        }

        // --- BƯỚC 4: LƯU ĐÁNH GIÁ QC CHO TỪNG SKU (PUT /ChitietLoTonKho/kiem-dinh) ---
        private async void BtnLuuQC_Click(object sender, RoutedEventArgs e)
        {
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