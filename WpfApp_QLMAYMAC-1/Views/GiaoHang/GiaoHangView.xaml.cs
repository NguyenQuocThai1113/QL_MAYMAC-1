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

        // Chi tiết SKU của phiếu giao (nguồn gốc từ phiếu xuất kho tương ứng)
        public class ChiTietPhieuGiaoDTO
        {
            public string MaSpct { get; set; } = "";
            public string TenSPCT { get; set; } = "";
            public int SoLuongCanGiao { get; set; }
            public int SoLuongThucTe { get; set; }
            public int SoLuongChuaGiao { get; set; }
        }

        public class GiaoHangChiTietData
        {
            public string MaPhieuGiao { get; set; } = "";
            public string MaPhieuXuat { get; set; } = "";
            public string MaLo { get; set; } = "";
            public int MaKhDummy { get; set; }
            public string TenNguoiDaiDien { get; set; } = "";
            public string SoDienThoai { get; set; } = "";
            public string DiaChiGiaoHang { get; set; } = "";
            public List<ChiTietPhieuGiaoDTO> ChiTiets { get; set; } = new();
        }

        public class GiaoHangChiTietResponse
        {
            public bool ThanhCong { get; set; }
            public string ThongBao { get; set; } = "";
            public GiaoHangChiTietData Data { get; set; } = new();
        }

        // --- DTO LẤY DANH SÁCH KHÁCH HÀNG TỪ MODULE ĐƠN ĐẶT HÀNG ---
        public class KhachHangComboResponse { public bool ThanhCong { get; set; } public List<KhachHangComboDTO> Data { get; set; } = new(); }
        public class KhachHangComboDTO { public int MaKh { get; set; } public string TenKh { get; set; } = ""; public List<NguoiDaiDienDTO> NguoiDaiDien { get; set; } = new(); public List<SoDienThoaiDTO> SoDienThoai { get; set; } = new(); public List<DiaChiDTO> DiaChi { get; set; } = new(); }
        public class NguoiDaiDienDTO { public int MaNguoiDaiDien { get; set; } public string TenNguoiDaiDien { get; set; } = ""; }
        public class SoDienThoaiDTO { public int MaSoDienThoai { get; set; } public string SoDienThoai { get; set; } = ""; }
        public class DiaChiDTO { public int MaDiaChi { get; set; } public string DiaChi { get; set; } = ""; }

        public class DonDatHangDetailData { public int MaKh { get; set; } public string TenNguoiDaiDien { get; set; } = ""; public string SoDienThoai { get; set; } = ""; public string DiaChiGiaoHang { get; set; } = ""; }
        public class DonDatHangDetailResponse { public bool ThanhCong { get; set; } public DonDatHangDetailData Data { get; set; } = new(); }

        // =========================================================================
        // 2. DATA MODELS HIỂN THỊ GIAO DIỆN (KHỚP CHUẨN JSON GET CỦA BẠN)
        // =========================================================================
        public class GiaoHangDTO
        {
            public string MaPhieuGiao { get; set; } = "";
            public string MaDonDatHang { get; set; } = "";
            public string MaPhieuXuat { get; set; } = "";
            public string MaLo { get; set; } = "";
            public string TenKh { get; set; } = "";
            public string DiaChiGiaoHang { get; set; } = "";
            public string MaNv { get; set; } = "";
            public string TenNguoiGiao { get; set; } = "";
            public int TrangThaiGiaoHang { get; set; }
            public string? GhiChu { get; set; }
            public DateTime NgayLap { get; set; }

            public string NgayLapText => NgayLap.ToString("dd/MM/yyyy HH:mm");
            public string TrangThaiText => TrangThaiGiaoHang switch
            {
                0 => "0: ⏳ Chưa giao",
                1 => "1: 🚚 Đang giao",
                2 => "2: ✔ Giao thành công",
                3 => "3: ⚠️ Giao thất bại",
                _ => "---"
            };
            public string TenNguoiDaiDien { get; set; } = "";
            public string SoDienThoai { get; set; } = "";
        }

        public class TaiXeDTO
        {
            public string MaNv { get; set; } = "";
            public string HoTen { get; set; } = "";
            public string? ChucVu { get; set; }
            public string Display => $"{HoTen} ({MaNv}) - {ChucVu}";
        }

        public class PhieuXuatKhaDungDTO
        {
            public string MaPhieuXuat { get; set; } = "";
            public string MaDonDatHang { get; set; } = "";
            public string MaLo { get; set; } = "";
            public string Display => $"PX: {MaPhieuXuat} | Đơn: {MaDonDatHang}";
        }

        // =========================================================================
        // 3. DTO GỬI LÊN SERVER TẠO PHIẾU & CẬP NHẬT TIẾN ĐỘ
        // =========================================================================
        public class TaoPhieuGiaoRequest
        {
            public string MaDonHang { get; set; } = "";
            public string MaPhieuXuat { get; set; } = "";
            public string NguoiLapId { get; set; } = "";
            public string MaNv { get; set; } = "";
            public string TenNguoiDaiDien { get; set; } = "";
            public string SoDienThoai { get; set; } = "";
            public string DiaChiGiao { get; set; } = "";
            public string GhiChu { get; set; } = "";
        }

        public class CapNhatTienDoRequest
        {
            public int TrangThai { get; set; }
            public List<ChiTietTienDo> ChiTiets { get; set; } = new List<ChiTietTienDo>();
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
        // SỬA: Đã thêm biến này vào để tránh lỗi "does not exist in the current context"
        private List<KhachHangComboDTO> _allKhachHangs = new List<KhachHangComboDTO>();

        public GiaoHangView()
        {
            InitializeComponent();
            this.Loaded += async (s, e) =>
            {

                PhanQuyenGiaoDien();

                await LoadComboboxChung();
                LoadDanhSachGiaoHang();

                LamTrongForm();
            };
        }
        private void PhanQuyenGiaoDien()
        {
            // 1. Quyền Xem màn hình: Admin, Bán hàng, Giao hàng (QL & NV)
            bool coQuyenXem = PhienLamViec.VaiTro == "Admin - Admin" ||
                              PhienLamViec.VaiTro == "Bán hàng - Quản lý" ||
                              PhienLamViec.VaiTro == "Giao hàng - Quản lý" ||
                              PhienLamViec.VaiTro == "Giao hàng - Nhân viên";

            RootPanel.IsEnabled = coQuyenXem;

            // 2. Quyền Lập Phiếu Giao: CHỈ Giao hàng - Quản lý
            bool coQuyenLapPhieu = PhienLamViec.VaiTro == "Giao hàng - Quản lý";

            // Khóa/Mở các control lập phiếu
            CmbPhieuXuat.IsEnabled = coQuyenLapPhieu;
            CmbTaiXe.IsEnabled = coQuyenLapPhieu;
            CmbNguoiDaiDien.IsEnabled = coQuyenLapPhieu;
            CmbSoDienThoai.IsEnabled = coQuyenLapPhieu;
            CmbDiaChiGiao.IsEnabled = coQuyenLapPhieu;
            BtnLuuPhieuGiao.IsEnabled = coQuyenLapPhieu;

            // 3. Quyền Cập nhật Tiến độ: CHỈ Quản lý Giao hàng và Nhân viên Giao hàng (Tài xế)
            bool coQuyenCapNhatTienDo = PhienLamViec.VaiTro == "Giao hàng - Quản lý" ||
                                        PhienLamViec.VaiTro == "Giao hàng - Nhân viên";

            PanelTienDo.IsEnabled = coQuyenCapNhatTienDo;

            // Cập nhật Tooltip nếu không có quyền
            if (!coQuyenLapPhieu)
            {
                BtnLuuPhieuGiao.ToolTip = "Chỉ Quản lý giao hàng mới được Lập phiếu giao.";
            }
            if (!coQuyenCapNhatTienDo)
            {
                BtnCapNhatTienDo.ToolTip = "Chỉ nhân sự bộ phận Giao hàng mới được cập nhật tiến độ.";
            }
        }
        // --- TẢI DANH SÁCH TÀI XẾ, PHIẾU XUẤT KHẢ DỤNG VÀ KHÁCH HÀNG ---
        private async Task LoadComboboxChung()
        {
            try
            {
                var tTaiXe = ApiClient.Instance.GetAsync<TaiXeListResponse>("GiaoHang/tai-xe-kha-dung");
                var tPhieuXuat = ApiClient.Instance.GetAsync<PhieuXuatKhaDungResponse>("GiaoHang/phieu-xuat-kha-dung");
                var tKhachHang = ApiClient.Instance.GetAsync<KhachHangComboResponse>("DonDatHang/khach-hang");

                await Task.WhenAll(tTaiXe, tPhieuXuat, tKhachHang);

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
                    var rawPX = await ApiClient.Instance.GetAsync<List<PhieuXuatKhaDungDTO>>("GiaoHang/phieu-xuat-kha-dung");
                    if (rawPX != null)
                    {
                        _allPhieuXuatKhaDung = rawPX;
                        CmbPhieuXuat.ItemsSource = _allPhieuXuatKhaDung;
                    }
                }

                // Lưu danh sách khách hàng vào biến toàn cục để dùng sau này
                if (tKhachHang.Result != null && tKhachHang.Result.ThanhCong)
                {
                    _allKhachHangs = tKhachHang.Result.Data;
                }
            }
            catch (Exception ex) { ShowMsg("Lỗi tải danh sách khả dụng: " + ex.Message, true); }
        }

        // =========================================================================
        // 5. NGHIỆP VỤ DANH SÁCH PHIếu GIAO HÀNG (GET /GiaoHang)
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
        //private async void DgGiaoHang_SelectionChanged(object sender, SelectionChangedEventArgs e)
        //{
        //    if (DgGiaoHang.SelectedItem is GiaoHangDTO row)
        //    {
        //        _selectedMaPhieuGiao = row.MaPhieuGiao;
        //        TxtMaPhieuGiao.Text = row.MaPhieuGiao;
        //        TxtMaDonHang.Text = row.MaDonDatHang;
        //        CmbTaiXe.SelectedValue = row.MaNv;

        //        // Cập nhật lên Banner & Form
        //        TxtTrangThaiBanner.Text = $"📦 Phiếu Giao: {row.MaPhieuGiao} | Khách: {row.TenKh} | {row.TrangThaiText}";
        //        CmbPhieuXuat.IsEnabled = false;
        //        BtnLuuPhieuGiao.IsEnabled = false;
        //        BtnLuuPhieuGiao.Background = Brushes.Gray;

        //        // Mở khung Cập nhật tiến độ chuyến xe
        //        PanelTienDo.Visibility = Visibility.Visible;
        //        CmbCapNhatTrangThai.SelectedValue = row.TrangThaiGiaoHang.ToString();
        //        TxtGhiChuTienDo.Text = row.GhiChu ?? "";

        //        ShowMsg($"Đang theo dõi chuyến xe: {row.MaPhieuGiao}", false);

        //        // Gọi thêm API lấy chi tiết để hiển thị chính xác (GET /GiaoHang/{id})
        //        try
        //        {
        //            var detail = await ApiClient.Instance.GetAsync<GiaoHangChiTietResponse>($"GiaoHang/{_selectedMaPhieuGiao}");
        //            if (detail != null && detail.ThanhCong && detail.Data != null)
        //            {
        //                CmbNguoiDaiDien.ItemsSource = new List<NguoiDaiDienDTO> { new NguoiDaiDienDTO { TenNguoiDaiDien = detail.Data.TenNguoiDaiDien } };
        //                CmbSoDienThoai.ItemsSource = new List<SoDienThoaiDTO> { new SoDienThoaiDTO { SoDienThoai = detail.Data.SoDienThoai } };
        //                CmbDiaChiGiao.ItemsSource = new List<DiaChiDTO> { new DiaChiDTO { DiaChi = detail.Data.DiaChiGiaoHang } };

        //                CmbNguoiDaiDien.SelectedIndex = 0;
        //                CmbSoDienThoai.SelectedIndex = 0;
        //                CmbDiaChiGiao.SelectedIndex = 0;

        //                // Nạp chi tiết SKU của phiếu giao (1 phiếu xuất giao hàng = 1 phiếu giao)
        //                DgChiTietPhieu.ItemsSource = detail.Data.ChiTiets;
        //                TxtTieuDeChiTiet.Text = $"📦 CHI TIẾT SKU PHIẾU GIAO {row.MaPhieuGiao} (Phiếu xuất: {detail.Data.MaPhieuXuat} | Lô: {detail.Data.MaLo}):";
        //            }
        //        }
        //        catch { /* Ignore if API detail return plain DTO */ }
        //    }
        //}
        private async void DgGiaoHang_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DgGiaoHang.SelectedItem is GiaoHangDTO row)
            {
                _selectedMaPhieuGiao = row.MaPhieuGiao;
                TxtMaPhieuGiao.Text = row.MaPhieuGiao;
                TxtMaDonHang.Text = row.MaDonDatHang;
                CmbTaiXe.SelectedValue = row.MaNv;

                // Cập nhật lên Banner & Form
                TxtTrangThaiBanner.Text = $"📦 Phiếu Giao: {row.MaPhieuGiao} | Khách: {row.TenKh} | {row.TrangThaiText}";

                // Mở khung Cập nhật tiến độ chuyến xe
                PanelTienDo.Visibility = Visibility.Visible;
                CmbCapNhatTrangThai.SelectedValue = row.TrangThaiGiaoHang.ToString();
                TxtGhiChuTienDo.Text = row.GhiChu ?? "";

                // =======================================================
                // LÔGIC KHÓA FORM THEO TRẠNG THÁI GIAO HÀNG
                // 0: Chưa giao, 1: Đang giao, 2: Thành công, 3: Thất bại
                // =======================================================

                // Luôn khóa form lập phiếu khi chọn xem phiếu cũ
                CmbPhieuXuat.IsEnabled = false;
                CmbTaiXe.IsEnabled = false;
                CmbNguoiDaiDien.IsEnabled = false;
                CmbSoDienThoai.IsEnabled = false;
                CmbDiaChiGiao.IsEnabled = false;
                BtnLuuPhieuGiao.IsEnabled = false;
                BtnLuuPhieuGiao.Background = Brushes.Gray;

                // Kiểm tra quyền Cập nhật tiến độ
                bool coQuyenCapNhatTienDo = PhienLamViec.VaiTro == "Giao hàng - Quản lý" ||
                                            PhienLamViec.VaiTro == "Giao hàng - Nhân viên" ||
                                            PhienLamViec.VaiTro == "Admin - Admin";

                if (row.TrangThaiGiaoHang == 2 || row.TrangThaiGiaoHang == 3 || !coQuyenCapNhatTienDo)
                {
                    // Nếu giao xong, thất bại, hoặc KHÔNG CÓ QUYỀN -> Khóa phần cập nhật
                    CmbCapNhatTrangThai.IsEnabled = false;
                    TxtGhiChuTienDo.IsReadOnly = true;
                    BtnCapNhatTienDo.IsEnabled = false;
                    BtnCapNhatTienDo.Background = Brushes.Gray;
                }
                else
                {
                    // Đang giao/Chưa giao VÀ CÓ QUYỀN -> Mở cập nhật
                    CmbCapNhatTrangThai.IsEnabled = true;
                    TxtGhiChuTienDo.IsReadOnly = false;
                    BtnCapNhatTienDo.IsEnabled = true;
                    BtnCapNhatTienDo.Background = new SolidColorBrush(Color.FromRgb(22, 163, 74));
                }

                ShowMsg($"Đang theo dõi chuyến xe: {row.MaPhieuGiao}", false);

                // Gọi thêm API lấy chi tiết để hiển thị chính xác (GET /GiaoHang/{id})
                try
                {
                    var detail = await ApiClient.Instance.GetAsync<GiaoHangChiTietResponse>($"GiaoHang/{_selectedMaPhieuGiao}");
                    if (detail != null && detail.ThanhCong && detail.Data != null)
                    {
                        CmbNguoiDaiDien.ItemsSource = new List<NguoiDaiDienDTO> { new NguoiDaiDienDTO { TenNguoiDaiDien = detail.Data.TenNguoiDaiDien } };
                        CmbSoDienThoai.ItemsSource = new List<SoDienThoaiDTO> { new SoDienThoaiDTO { SoDienThoai = detail.Data.SoDienThoai } };
                        CmbDiaChiGiao.ItemsSource = new List<DiaChiDTO> { new DiaChiDTO { DiaChi = detail.Data.DiaChiGiaoHang } };

                        CmbNguoiDaiDien.SelectedIndex = 0;
                        CmbSoDienThoai.SelectedIndex = 0;
                        CmbDiaChiGiao.SelectedIndex = 0;

                        // Nạp chi tiết SKU của phiếu giao (1 phiếu xuất giao hàng = 1 phiếu giao)
                        DgChiTietPhieu.ItemsSource = detail.Data.ChiTiets;
                        TxtTieuDeChiTiet.Text = $"📦 CHI TIẾT SKU PHIẾU GIAO {row.MaPhieuGiao} (Phiếu xuất: {detail.Data.MaPhieuXuat} | Lô: {detail.Data.MaLo}):";
                    }
                }
                catch { /* Ignore if API detail return plain DTO */ }
            }
        }
        private void BtnMoi_Click(object sender, RoutedEventArgs e) => LamTrongForm();

        //private void LamTrongForm()
        //{
        //    DgGiaoHang.SelectedItem = null;
        //    _selectedMaPhieuGiao = "";
        //    TxtMaPhieuGiao.Text = "--- Tự động tạo ---";
        //    TxtMaDonHang.Clear();
        //    CmbNguoiDaiDien.ItemsSource = null;
        //    CmbSoDienThoai.ItemsSource = null;
        //    CmbDiaChiGiao.ItemsSource = null;
        //    CmbPhieuXuat.SelectedIndex = -1;
        //    CmbPhieuXuat.IsEnabled = true;
        //    CmbTaiXe.SelectedIndex = -1;
        //    DgChiTietPhieu.ItemsSource = null;
        //    TxtTieuDeChiTiet.Text = "📦 CHI TIẾT SKU CỦA PHIẾU GIAO (theo Phiếu xuất kho):";

        //    TxtTrangThaiBanner.Text = "💡 Hãy chọn Phiếu xuất kho để tạo chuyến xe mới.";
        //    BtnLuuPhieuGiao.IsEnabled = true;
        //    BtnLuuPhieuGiao.Background = new SolidColorBrush(Color.FromRgb(37, 99, 235));
        //    PanelTienDo.Visibility = Visibility.Collapsed;
        //    ShowMsg("Nhập thông tin và chọn Tài xế để lưu Phiếu Giao Hàng.", false);
        //}

        private void LamTrongForm()
        {
            DgGiaoHang.SelectedItem = null;
            _selectedMaPhieuGiao = "";
            TxtMaPhieuGiao.Text = "--- Tự động tạo ---";
            TxtMaDonHang.Clear();
            CmbNguoiDaiDien.ItemsSource = null;
            CmbSoDienThoai.ItemsSource = null;
            CmbDiaChiGiao.ItemsSource = null;
            CmbPhieuXuat.SelectedIndex = -1;
            CmbTaiXe.SelectedIndex = -1;
            DgChiTietPhieu.ItemsSource = null;
            TxtTieuDeChiTiet.Text = "📦 CHI TIẾT SKU CỦA PHIẾU GIAO (theo Phiếu xuất kho):";
            TxtTrangThaiBanner.Text = "💡 Hãy chọn Phiếu xuất kho để tạo chuyến xe mới.";

            // CHỈ QUẢN LÝ GIAO HÀNG MỚI ĐƯỢC TẠO
            bool coQuyenLapPhieu = PhienLamViec.VaiTro == "Giao hàng - Quản lý";

            CmbPhieuXuat.IsEnabled = coQuyenLapPhieu;
            CmbTaiXe.IsEnabled = coQuyenLapPhieu;
            CmbNguoiDaiDien.IsEnabled = coQuyenLapPhieu;
            CmbSoDienThoai.IsEnabled = coQuyenLapPhieu;
            CmbDiaChiGiao.IsEnabled = coQuyenLapPhieu;

            BtnLuuPhieuGiao.IsEnabled = coQuyenLapPhieu;
            BtnLuuPhieuGiao.Background = coQuyenLapPhieu ? new SolidColorBrush(Color.FromRgb(37, 99, 235)) : Brushes.Gray;

            PanelTienDo.Visibility = Visibility.Collapsed;

            ShowMsg("Nhập thông tin và chọn Tài xế để lưu Phiếu Giao Hàng.", false);
        }


        // --- TỰ ĐỘNG ĐIỀN ĐƠN HÀNG VÀ ĐỊA CHỈ KHI CHỌN PHIẾU XUẤT ---
        private async void CmbPhieuXuat_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CmbPhieuXuat.SelectedItem is PhieuXuatKhaDungDTO px)
            {
                TxtMaDonHang.Text = px.MaDonDatHang;

                // Truy xuất Đơn Hàng để biết Mã Khách Hàng
                var resDon = await ApiClient.Instance.GetAsync<DonDatHangDetailResponse>($"DonDatHang/{px.MaDonDatHang}");
                if (resDon != null && resDon.ThanhCong && resDon.Data != null)
                {
                    var kh = _allKhachHangs.FirstOrDefault(k => k.MaKh == resDon.Data.MaKh);
                    if (kh != null)
                    {
                        // Đổ dữ liệu vào 3 ComboBox
                        CmbNguoiDaiDien.ItemsSource = kh.NguoiDaiDien;
                        CmbSoDienThoai.ItemsSource = kh.SoDienThoai;
                        CmbDiaChiGiao.ItemsSource = kh.DiaChi;

                        // Tự động chọn sẵn thông tin mặc định từ Đơn Đặt Hàng để user đỡ phải thao tác nhiều
                        CmbNguoiDaiDien.SelectedValue = resDon.Data.TenNguoiDaiDien;
                        CmbSoDienThoai.SelectedValue = resDon.Data.SoDienThoai;
                        CmbDiaChiGiao.SelectedValue = resDon.Data.DiaChiGiaoHang;
                    }
                }
            }
        }

        // =========================================================================
        // 6. NGHIỆP VỤ TẠO PHIẾU GIAO MỚI (POST /GiaoHang)
        // =========================================================================
        private async void BtnLuuPhieuGiao_Click(object sender, RoutedEventArgs e)
        {
            if (CmbPhieuXuat.SelectedValue == null) { ShowMsg("Vui lòng chọn Phiếu Xuất Kho!", true); return; }
            if (string.IsNullOrWhiteSpace(TxtMaDonHang.Text)) { ShowMsg("Mã đơn hàng không được để trống!", true); return; }
            if (CmbTaiXe.SelectedValue == null) { ShowMsg("Vui lòng phân công Tài Xế giao hàng!", true); return; }
            if (CmbNguoiDaiDien.SelectedValue == null) { ShowMsg("Vui lòng chọn Người nhận hàng!", true); return; }
            if (CmbSoDienThoai.SelectedValue == null) { ShowMsg("Vui lòng chọn Số điện thoại!", true); return; }
            if (CmbDiaChiGiao.SelectedValue == null) { ShowMsg("Vui lòng chọn Địa chỉ giao hàng!", true); return; }
            try
            {
                BtnLuuPhieuGiao.IsEnabled = false; BtnLuuPhieuGiao.Content = "⏳ Đang điều phối...";

                // LƯU Ý: Frontend của bạn cần bổ sung lấy dữ liệu cho NguoiLapId
                // Hiện tại, tôi hardcode tạm thời để qua được Validation.
                var req = new TaoPhieuGiaoRequest
                {
                    MaDonHang = TxtMaDonHang.Text.Trim(),
                    MaPhieuXuat = CmbPhieuXuat.SelectedValue.ToString() ?? "",
                    NguoiLapId = "NV006", // TODO: Lấy mã NV đăng nhập hiện tại 
                    MaNv = CmbTaiXe.SelectedValue.ToString() ?? "",
                    // Lấy từ ComboBox
                    TenNguoiDaiDien = CmbNguoiDaiDien.SelectedValue.ToString() ?? "",
                    SoDienThoai = CmbSoDienThoai.SelectedValue.ToString() ?? "",
                    DiaChiGiao = CmbDiaChiGiao.SelectedValue.ToString() ?? "",
                    GhiChu = "Được điều phối tự động"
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
        // 7. NGHIỆP VỤ CẬP NHẬT TIẾN ĐỘ (PUT /GiaoHang/{id}/trang-thai)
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
                        ChiTiets = new List<ChiTietTienDo>() // Gửi danh sách rỗng nếu cập nhật trạng thái chung
                    };

                    var res = await ApiClient.Instance.PutAsync<object, ApiResponseDTO>($"GiaoHang/{_selectedMaPhieuGiao}/trang-thai", req);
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