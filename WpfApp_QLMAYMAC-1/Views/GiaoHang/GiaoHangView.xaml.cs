using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using WpfApp_QLMAYMAC_1.Services;

namespace WpfApp_QLMAYMAC_1.Views.GiaoHang
{
    public partial class GiaoHangView : UserControl
    {
        // =========================================================================
        // 1. WRAPPER CÁC CLASS ĐỌC JSON TỪ BACKEND
        // =========================================================================
        public class GiaoHangListResponse { public bool ThanhCong { get; set; } public string ThongBao { get; set; } = ""; public List<GiaoHangDTO> Data { get; set; } = new List<GiaoHangDTO>(); }
        public class GiaoHangDetailResponse { public bool ThanhCong { get; set; } public string ThongBao { get; set; } = ""; public GiaoHangDTO Data { get; set; } = new GiaoHangDTO(); }
        public class TaiXeListResponse { public bool ThanhCong { get; set; } public List<TaiXeDTO> Data { get; set; } = new List<TaiXeDTO>(); }
        public class PhieuXuatKhaDungResponse { public bool ThanhCong { get; set; } public List<PhieuXuatKhaDungDTO> Data { get; set; } = new List<PhieuXuatKhaDungDTO>(); }
        public class ApiResponseDTO { public bool ThanhCong { get; set; } public string ThongBao { get; set; } = ""; }

        // =========================================================================
        // 2. DATA MODELS HIỂN THỊ GIAO DIỆN (KHỚP CHUẨN JSON GET CỦA BẠN)
        // =========================================================================
        public class GiaoHangDTO
        {
            public string MaPhieuGiao { get; set; } = "";       // Khớp "maPhieuGiao"
            public string MaDonHang { get; set; } = "";         // Khớp "maDonHang"
            public string MaPhieuXuat { get; set; } = "";       // Khớp "maPhieuXuat"
            public string MaLo { get; set; } = "";              // Khớp "maLo"
            public string TenKh { get; set; } = "";             // Khớp "tenKh"
            public string DiaChiGiaoHang { get; set; } = "";    // Khớp "diaChiGiaoHang"
            public string MaNv { get; set; } = "";              // Khớp "maNv"
            public string TenNguoiGiao { get; set; } = "";      // Khớp "tenNguoiGiao"
            public int TrangThai { get; set; }                  // Khớp "trangThai"
            public string? GhiChu { get; set; }                 // Khớp "ghiChu"
            public DateTime NgayLap { get; set; }               // Khớp "ngayLap"

            // --- THUỘC TÍNH PHỤ TRỢ HIỂN THỊ LÊN DATAGRID ---
            public string NgayLapText => NgayLap.ToString("dd/MM/yyyy HH:mm");
            public string TrangThaiText => TrangThai switch
            {
                0 => "0: ⏳ Chờ giao hàng",         // Thêm case 0 cho phiếu vừa tạo
                1 => "1: 🚚 Đang giao trên đường",  // Đổi từ 0/1 sang Đang giao
                2 => "2: 📦 Đã giao một phần",      // Khách nhận thiếu hàng
                3 => "3: ✔ Giao thành công 100%",   // Hoàn tất
                4 => "4: ⚠️ Giao thất bại / Hoàn",   // Trả về kho
                _ => "---"
            };
        }

        public class TaiXeDTO
        {
            public string MaNhanVien { get; set; } = "";
            public string HoTen { get; set; } = "";
            public string? ChucVu { get; set; }
            public string Display => $"{HoTen} ({MaNhanVien}) - {ChucVu}";
        }

        public class PhieuXuatKhaDungDTO
        {
            public string MaPhieuXuat { get; set; } = "";
            public string MaDonHang { get; set; } = "";
            public string MaLo { get; set; } = "";
            public string? DiaChiGiaoHang { get; set; }
            public string Display => $"PX: {MaPhieuXuat} | Đơn: {MaDonHang}";
        }

        // =========================================================================
        // 3. DTO GỬI LÊN SERVER TẠO PHIẾU & CẬP NHẬT TIẾN ĐỘ
        // =========================================================================
        public class TaoPhieuGiaoRequest
        {
            public string MaDonHang { get; set; } = "";
            public string MaPhieuXuat { get; set; } = "";
            public string DiaChiGiaoHang { get; set; } = "";
            public string MaNv { get; set; } = "";
        }

        public class CapNhatTienDoRequest
        {
            public int TrangThai { get; set; }
            public string GhiChu { get; set; } = "";
            public List<ChiTietTienDo> CapNhatChiTiets { get; set; } = new List<ChiTietTienDo>();
        }

        public class ChiTietTienDo
        {
            public string MaSpct { get; set; } = "";
            public int SoLuongThucTe { get; set; }
        }

        // =========================================================================
        // 4. BIẾN TOÀN CỤC & KHỞI TẠO
        // =========================================================================
        private string _selectedMaPhieuGiao = "";
        private List<PhieuXuatKhaDungDTO> _allPhieuXuatKhaDung = new List<PhieuXuatKhaDungDTO>();

        public GiaoHangView()
        {
            InitializeComponent();
            this.Loaded += async (s, e) =>
            {
                await LoadComboboxChung();
                LoadDanhSachGiaoHang();
            };
        }

        // --- TẢI DANH SÁCH TÀI XẾ & PHIẾU XUẤT KHẢ DỤNG ---
        private async Task LoadComboboxChung()
        {
            try
            {
                var tTaiXe = ApiClient.Instance.GetAsync<TaiXeListResponse>("GiaoHang/tai-xe-kha-dung");

                // ĐÃ SỬA: Thêm "?maDonHang=" ở cuối để ASP.NET Core nhận giá trị rỗng thay vì Null (Hết lỗi 400 Bad Request)
                var tPhieuXuat = ApiClient.Instance.GetAsync<PhieuXuatKhaDungResponse>("GiaoHang/phieu-xuat-kha-dung");

                await Task.WhenAll(tTaiXe, tPhieuXuat);

                if (tTaiXe.Result != null && tTaiXe.Result.ThanhCong) CmbTaiXe.ItemsSource = tTaiXe.Result.Data;
                else if (tTaiXe.Result == null)
                {
                    var rawTaiXe = await ApiClient.Instance.GetAsync<List<TaiXeDTO>>("GiaoHang/tai-xe-kha-dung");
                    if (rawTaiXe != null) CmbTaiXe.ItemsSource = rawTaiXe;
                }

                if (tPhieuXuat.Result != null && tPhieuXuat.Result.ThanhCong)
                {
                    _allPhieuXuatKhaDung = tPhieuXuat.Result.Data;
                    CmbPhieuXuat.ItemsSource = _allPhieuXuatKhaDung;
                }
                else if (tPhieuXuat.Result == null)
                {
                    // ĐÃ SỬA: Thêm "?maDonHang=" ở đây nữa cho đồng bộ
                    var rawPX = await ApiClient.Instance.GetAsync<List<PhieuXuatKhaDungDTO>>("GiaoHang/phieu-xuat-kha-dung");
                    if (rawPX != null)
                    {
                        _allPhieuXuatKhaDung = rawPX;
                        CmbPhieuXuat.ItemsSource = _allPhieuXuatKhaDung;
                    }
                }
            }
            catch (Exception ex) { ShowMsg("Lỗi tải danh sách khả dụng: " + ex.Message, true); }
        }

        // =========================================================================
        // 5. NGHIỆP VỤ DANH SÁCH PHIẾU GIAO HÀNG (GET /api/GiaoHang)
        // =========================================================================
        private async void LoadDanhSachGiaoHang()
        {
            try
            {
                string endpoint = "GiaoHang?";
                string kw = TxtTimKiem.Text.Trim();
                if (!string.IsNullOrEmpty(kw)) endpoint += $"tuKhoa={Uri.EscapeDataString(kw)}&";

                if (CmbLocTrangThai.SelectedValue != null && CmbLocTrangThai.SelectedValue.ToString() != "")
                {
                    endpoint += $"trangThai={CmbLocTrangThai.SelectedValue}&";
                }

                var res = await ApiClient.Instance.GetAsync<GiaoHangListResponse>(endpoint.TrimEnd('?', '&'));
                if (res != null && res.ThanhCong) DgGiaoHang.ItemsSource = res.Data;
                else if (res == null)
                {
                    var raw = await ApiClient.Instance.GetAsync<List<GiaoHangDTO>>(endpoint.TrimEnd('?', '&'));
                    if (raw != null) DgGiaoHang.ItemsSource = raw;
                }
            }
            catch (Exception ex) { ShowMsg("Lỗi tải danh sách giao hàng: " + GetDeepError(ex), true); }
        }

        private void BtnTimKiem_Click(object sender, RoutedEventArgs e) => LoadDanhSachGiaoHang();
        private void TxtTimKiem_KeyDown(object sender, KeyEventArgs e) { if (e.Key == Key.Enter) LoadDanhSachGiaoHang(); }
        private void CmbLocTrangThai_SelectionChanged(object sender, SelectionChangedEventArgs e) => LoadDanhSachGiaoHang();
        private async void BtnLamMoi_Click(object sender, RoutedEventArgs e) { TxtTimKiem.Clear(); CmbLocTrangThai.SelectedIndex = 0; await LoadComboboxChung(); LoadDanhSachGiaoHang(); LamTrongForm(); }

        // --- CHỌN 1 PHIẾU GIAO ĐỂ XEM HOẶC CẬP NHẬT TIẾN ĐỘ ---
        private async void DgGiaoHang_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DgGiaoHang.SelectedItem is GiaoHangDTO row)
            {
                _selectedMaPhieuGiao = row.MaPhieuGiao;
                TxtMaPhieuGiao.Text = row.MaPhieuGiao;
                TxtMaDonHang.Text = row.MaDonHang;
                TxtDiaChiGiao.Text = row.DiaChiGiaoHang;
                CmbTaiXe.SelectedValue = row.MaNv;

                // Cập nhật lên Banner & Form
                TxtTrangThaiBanner.Text = $"📦 Phiếu Giao: {row.MaPhieuGiao} | Khách: {row.TenKh} | {row.TrangThaiText}";
                CmbPhieuXuat.IsEnabled = false;
                BtnLuuPhieuGiao.IsEnabled = false;
                BtnLuuPhieuGiao.Background = Brushes.Gray;

                // Mở khung Cập nhật tiến độ chuyến xe
                PanelTienDo.Visibility = Visibility.Visible;
                CmbCapNhatTrangThai.SelectedValue = row.TrangThai.ToString();
                TxtGhiChuTienDo.Text = row.GhiChu ?? "";

                ShowMsg($"Đang theo dõi chuyến xe: {row.MaPhieuGiao}", false);

                // Gọi thêm API lấy chi tiết để hiển thị chính xác (GET /api/GiaoHang/{id})
                try
                {
                    var detail = await ApiClient.Instance.GetAsync<GiaoHangDetailResponse>($"GiaoHang/{_selectedMaPhieuGiao}");
                    if (detail != null && detail.ThanhCong && detail.Data != null)
                    {
                        TxtDiaChiGiao.Text = detail.Data.DiaChiGiaoHang;
                    }
                }
                catch { /* Ignore if API detail return plain DTO */ }
            }
        }

        private void BtnMoi_Click(object sender, RoutedEventArgs e) => LamTrongForm();

        private void LamTrongForm()
        {
            DgGiaoHang.SelectedItem = null;
            _selectedMaPhieuGiao = "";
            TxtMaPhieuGiao.Text = "--- Tự động tạo ---";
            TxtMaDonHang.Clear();
            TxtDiaChiGiao.Clear();
            CmbPhieuXuat.SelectedIndex = -1;
            CmbPhieuXuat.IsEnabled = true;
            CmbTaiXe.SelectedIndex = -1;

            TxtTrangThaiBanner.Text = "💡 Hãy chọn Phiếu xuất kho để tạo chuyến xe mới.";
            BtnLuuPhieuGiao.IsEnabled = true;
            BtnLuuPhieuGiao.Background = new SolidColorBrush(Color.FromRgb(37, 99, 235));
            PanelTienDo.Visibility = Visibility.Collapsed;
            ShowMsg("Nhập thông tin và chọn Tài xế để lưu Phiếu Giao Hàng.", false);
        }

        // --- TỰ ĐỘNG ĐIỀN ĐƠN HÀNG VÀ ĐỊA CHỈ KHI CHỌN PHIẾU XUẤT ---
        private void CmbPhieuXuat_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CmbPhieuXuat.SelectedItem is PhieuXuatKhaDungDTO px)
            {
                TxtMaDonHang.Text = px.MaDonHang;
                if (!string.IsNullOrEmpty(px.DiaChiGiaoHang))
                {
                    TxtDiaChiGiao.Text = px.DiaChiGiaoHang;
                }
            }
        }

        // =========================================================================
        // 6. NGHIỆP VỤ TẠO PHIẾU GIAO MỚI (POST /api/GiaoHang)
        // =========================================================================
        private async void BtnLuuPhieuGiao_Click(object sender, RoutedEventArgs e)
        {
            if (CmbPhieuXuat.SelectedValue == null) { ShowMsg("Vui lòng chọn Phiếu Xuất Kho!", true); return; }
            if (string.IsNullOrWhiteSpace(TxtMaDonHang.Text)) { ShowMsg("Mã đơn hàng không được để trống!", true); return; }
            if (CmbTaiXe.SelectedValue == null) { ShowMsg("Vui lòng phân công Tài Xế giao hàng!", true); return; }
            if (string.IsNullOrWhiteSpace(TxtDiaChiGiao.Text)) { ShowMsg("Vui lòng nhập địa chỉ giao hàng!", true); return; }

            try
            {
                BtnLuuPhieuGiao.IsEnabled = false; BtnLuuPhieuGiao.Content = "⏳ Đang điều phối...";

                var req = new TaoPhieuGiaoRequest
                {
                    MaDonHang = TxtMaDonHang.Text.Trim(),
                    MaPhieuXuat = CmbPhieuXuat.SelectedValue.ToString() ?? "",
                    DiaChiGiaoHang = TxtDiaChiGiao.Text.Trim(),
                    MaNv = CmbTaiXe.SelectedValue.ToString() ?? ""
                };

                var res = await ApiClient.Instance.PostAsync<object, ApiResponseDTO>("GiaoHang", req);
                if (res != null && res.ThanhCong)
                {
                    ShowMsg("✔ " + res.ThongBao, false);
                    await LoadComboboxChung(); // Refresh lại danh sách khả dụng
                    LoadDanhSachGiaoHang();
                    LamTrongForm();
                }
                else ShowMsg(res?.ThongBao ?? "Lập phiếu giao hàng thất bại!", true);
            }
            catch (Exception ex) { ShowMsg("Lỗi kết nối: " + GetDeepError(ex), true); }
            finally { BtnLuuPhieuGiao.IsEnabled = true; BtnLuuPhieuGiao.Content = "💾 LƯU PHIẾU GIAO HÀNG"; }
        }

        // =========================================================================
        // 7. NGHIỆP VỤ CẬP NHẬT TIẾN ĐỘ (PUT /api/GiaoHang/{id}/tien-do)
        // =========================================================================
        private async void BtnCapNhatTienDo_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_selectedMaPhieuGiao)) { ShowMsg("Vui lòng chọn Phiếu Giao từ bảng bên trái!", true); return; }
            if (CmbCapNhatTrangThai.SelectedValue == null) { ShowMsg("Vui lòng chọn trạng thái mới!", true); return; }

            int trangThaiMoi = int.Parse(CmbCapNhatTrangThai.SelectedValue.ToString() ?? "1");

            if (MessageBox.Show($"Xác nhận cập nhật tiến độ cho chuyến xe '{_selectedMaPhieuGiao}' sang Trạng thái: {trangThaiMoi}?", "Xác nhận tiến độ", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    BtnCapNhatTienDo.IsEnabled = false; BtnCapNhatTienDo.Content = "⏳ Đang cập nhật...";

                    var req = new CapNhatTienDoRequest
                    {
                        TrangThai = trangThaiMoi,
                        GhiChu = TxtGhiChuTienDo.Text.Trim(),
                        CapNhatChiTiets = new List<ChiTietTienDo>() // Gửi danh sách rỗng hoặc bổ sung theo nhu cầu
                    };

                    var res = await ApiClient.Instance.PutAsync<object, ApiResponseDTO>($"GiaoHang/{_selectedMaPhieuGiao}/tien-do", req);
                    if (res != null && res.ThanhCong)
                    {
                        ShowMsg("🚀 " + res.ThongBao, false);
                        LoadDanhSachGiaoHang();
                    }
                    else ShowMsg(res?.ThongBao ?? "Cập nhật tiến độ thất bại!", true);
                }
                catch (Exception ex) { ShowMsg("Lỗi tiến độ: " + GetDeepError(ex), true); }
                finally { BtnCapNhatTienDo.IsEnabled = true; BtnCapNhatTienDo.Content = "⚡ XÁC NHẬN CẬP NHẬT TIẾN ĐỘ"; }
            }
        }

        // =========================================================================
        // 8. HÀM PHỤ TRỢ (HELPER)
        // =========================================================================
        private void ShowMsg(string msg, bool isError)
        {
            TxtThongBao.Text = msg;
            TxtThongBao.Foreground = isError ? Brushes.Red : Brushes.Green;
        }

        private string GetDeepError(Exception ex)
        {
            string msg = ex.Message;
            if (ex.InnerException != null) msg += $" | Inner: {ex.InnerException.Message}";
            return msg;
        }
    }
}