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
        // 1. WRAPPERS
        public class DonDatHangListResponse { public bool ThanhCong { get; set; } public string ThongBao { get; set; } = ""; public List<DonDatHangDTO> Data { get; set; } = new List<DonDatHangDTO>(); }
        public class DonDatHangDetailResponse { public bool ThanhCong { get; set; } public string ThongBao { get; set; } = ""; public DonDatHangDetailData Data { get; set; } = new DonDatHangDetailData(); }
        public class KhachHangComboResponse { public bool ThanhCong { get; set; } public List<KhachHangComboDTO> Data { get; set; } = new List<KhachHangComboDTO>(); }
        public class ApiResponseDTO { public bool ThanhCong { get; set; } public string ThongBao { get; set; } = ""; }

        // 2. REQUEST DTOs
        public class DonDatHangCreateRequest
        {
            public int MaKh { get; set; }
            public string NguoiLapDonId { get; set; } = "";
            public string TenNguoiDaiDien { get; set; } = "";
            public string SoDienThoai { get; set; } = "";
            public DateTime NgayHenGiao { get; set; }
            public List<ChiTietDonDatHangRequest> ChiTiets { get; set; } = new List<ChiTietDonDatHangRequest>();
        }

        public class DonDatHangUpdateRequest
        {
            public int MaKh { get; set; }
            public string NguoiLapDonId { get; set; } = "";
            public string TenNguoiDaiDien { get; set; } = "";
            public string SoDienThoai { get; set; } = "";
            public DateTime NgayHenGiao { get; set; }
            public List<ChiTietDonDatHangRequest> ChiTiets { get; set; } = new List<ChiTietDonDatHangRequest>();
        }

        public class ChiTietDonDatHangRequest
        {
            public string MaSpct { get; set; } = "";
            public int SoLuong { get; set; }
        }

        // 3. DATA MODELS
        public class DonDatHangDTO
        {
            public string MaDonHang { get; set; } = "";
            public int MaKh { get; set; }
            public string TenKh { get; set; } = "";
            public DateTime NgayHenGiao { get; set; }
            public int TongSoLuongDat { get; set; }
            public int TongSoLuongDaGiao { get; set; }
            public byte TrangThai { get; set; }
            public string NgayHenGiaoDisplay => NgayHenGiao.ToString("dd/MM/yyyy");
            public string TenTrangThai => TrangThai switch
            {
                0 => "Chưa duyệt",
                1 => "Đã duyệt - Chờ SX",
                2 => "Đang sản xuất",
                3 => "Đã chốt lô",
                4 => "Đang giao",
                5 => "Hoàn tất",
                6 => "Đã hủy",
                _ => "Không xác định"
            };
        }

        public class DonDatHangDetailData
        {
            public string MaDonHang { get; set; } = "";
            public int MaKh { get; set; }
            public string TenKh { get; set; } = "";
            public string TenNguoiDaiDien { get; set; } = "";
            public string SoDienThoai { get; set; } = "";
            public DateTime NgayHenGiao { get; set; }
            public byte TrangThai { get; set; }
            public List<ChiTietDonDTO>? ChiTiets { get; set; }
        }

        public class ChiTietDonDTO
        {
            public string MaSpct { get; set; } = "";
            public string TenSPCT { get; set; } = "";
            public int TongSoLuongDat { get; set; }
            public int SoLuongDaGiao { get; set; }
        }

        public class KhachHangComboDTO
        {
            public int MaKh { get; set; }
            public string TenKh { get; set; } = "";
            public List<NguoiDaiDienDTO> NguoiDaiDien { get; set; } = new List<NguoiDaiDienDTO>();
            public List<SoDienThoaiDTO> SoDienThoai { get; set; } = new List<SoDienThoaiDTO>();
            public List<DiaChiDTO> DiaChi { get; set; } = new List<DiaChiDTO>();
        }
        public class NguoiDaiDienDTO { public int MaNguoiDaiDien { get; set; } public string TenNguoiDaiDien { get; set; } = ""; }
        public class SoDienThoaiDTO { public int MaSoDienThoai { get; set; } public string SoDienThoai { get; set; } = ""; }
        public class DiaChiDTO { public int MaDiaChi { get; set; } public string DiaChi { get; set; } = ""; }

        public class LoaiSanPhamComboDTO { public int MaLoai { get; set; } public string TenLoai { get; set; } = ""; }
        public class SanPhamComboDTO { public string MaSp { get; set; } = ""; public string TenSp { get; set; } = ""; public int MaLoai { get; set; } }
        public class SanPhamChiTietComboDTO { public string MaSpct { get; set; } = ""; public string TenSpct { get; set; } = ""; public string MaSp { get; set; } = ""; }

        // 4. BIẾN
        private string _selectedMaDonHang = "";
        private byte _currentTrangThai = 0;
        private ObservableCollection<ChiTietDonDTO> _tempChiTiets = new ObservableCollection<ChiTietDonDTO>();
        private List<SanPhamComboDTO> _allSanPhams = new List<SanPhamComboDTO>();
        private List<SanPhamChiTietComboDTO> _allSpcts = new List<SanPhamChiTietComboDTO>();

        public DonDatHangView()
        {
            InitializeComponent();
            DgChiTietDon.ItemsSource = _tempChiTiets;
            DpNgayHenGiao.BlackoutDates.Add(new CalendarDateRange(DateTime.MinValue, DateTime.Today.AddDays(-1)));

            this.Loaded += async (s, e) =>
            {
                // Gọi ngay khi load để chặn từ đầu
                DanhGiaQuyenVaTrangThai();

                await LoadComboboxes();
                LoadDanhSachDonHang();
            };
        }

        // =========================================================================
        // HÀM XỬ LÝ PHÂN QUYỀN VÀ TRẠNG THÁI (GỘP CHUNG)
        // =========================================================================
        private void DanhGiaQuyenVaTrangThai()
        {
            // 1. Đánh giá Quyền người dùng (từ Script)
            bool coQuyenXem = PhienLamViec.VaiTro == "Admin - Admin" ||
                              PhienLamViec.VaiTro == "Bán hàng - Quản lý" ||
                              PhienLamViec.VaiTro == "Kho - Quản lý" ||
                              PhienLamViec.VaiTro == "Giao hàng - Quản lý";

            bool coQuyenSua = PhienLamViec.VaiTro == "Admin - Admin" ||
                              PhienLamViec.VaiTro == "Bán hàng - Quản lý";

            bool laAdmin = PhienLamViec.VaiTro == "Admin - Admin";

            // Khóa RootPanel nếu không có quyền Xem
            RootPanel.IsEnabled = coQuyenXem;

            // 2. Đánh giá Trạng thái Đơn hàng
            bool laChuaDuyet = (_currentTrangThai == 0);
            bool laTaoMoi = string.IsNullOrEmpty(_selectedMaDonHang);

            // LOGIC KẾT HỢP: Để được sửa form (Input + Nút Lưu), phải: Có quyền sửa AND (Đang tạo mới OR Đơn chưa duyệt)
            bool choPhepSua = coQuyenSua && laChuaDuyet;

            // 3. Khóa Form Nhập Liệu
            CmbKhachHang.IsEnabled = coQuyenSua && laTaoMoi; // Khách hàng chỉ chọn lúc tạo mới
            CmbNguoiDaiDien.IsEnabled = choPhepSua;
            CmbSoDienThoai.IsEnabled = choPhepSua;
            DpNgayHenGiao.IsEnabled = choPhepSua;

            // 4. Khóa khu vực thêm sản phẩm
            PanelThemSanPham.IsEnabled = choPhepSua;
            BtnThemSPVaoDon.IsEnabled = choPhepSua;

            // Vô hiệu hóa cái DataGrid để cấm nhấn nút xóa thùng rác bên trong nếu không cho phép sửa
            DgChiTietDon.IsEnabled = choPhepSua;

            // 5. Nút Thao Tác Cơ Bản
            BtnThemMoi.IsEnabled = coQuyenSua;
            BtnLuu.IsEnabled = choPhepSua;

            // 6. Nút Thao Tác Quản Lý (Duyệt / Hủy)
            // Không được duyệt/hủy khi đang ở chế độ Tạo Mới form rỗng
            BtnDuyetDon.IsEnabled = laAdmin && laChuaDuyet && !laTaoMoi;
            BtnHuyDon.IsEnabled = coQuyenSua && laChuaDuyet && !laTaoMoi;
        }

        // =========================================================================
        // LOAD DỮ LIỆU
        // =========================================================================
        private async Task LoadComboboxes()
        {
            try
            {
                var tKH = ApiClient.Instance.GetAsync<KhachHangComboResponse>("DonDatHang/khach-hang");
                var tLoai = ApiClient.Instance.GetAsync<List<LoaiSanPhamComboDTO>>("loaisanpham");
                var tSP = ApiClient.Instance.GetAsync<List<SanPhamComboDTO>>("sanpham");
                var tSPCT = ApiClient.Instance.GetAsync<List<SanPhamChiTietComboDTO>>("sanphamchitiet");

                await Task.WhenAll(tKH, tLoai, tSP, tSPCT);

                if (tKH.Result != null && tKH.Result.ThanhCong) CmbKhachHang.ItemsSource = tKH.Result.Data;
                if (tLoai.Result != null) CmbChonLoaiSP.ItemsSource = tLoai.Result;
                if (tSP.Result != null) _allSanPhams = tSP.Result;
                if (tSPCT.Result != null) _allSpcts = tSPCT.Result;
            }
            catch (Exception ex) { ShowMessage("Lỗi tải dữ liệu mẫu: " + GetDeepErrorMessage(ex), true); }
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

        // =========================================================================
        // SỰ KIỆN GIAO DIỆN
        // =========================================================================
        private void CmbKhachHang_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CmbKhachHang.SelectedItem is KhachHangComboDTO kh)
            {
                CmbNguoiDaiDien.ItemsSource = kh.NguoiDaiDien;
                CmbSoDienThoai.ItemsSource = kh.SoDienThoai;
                if (kh.NguoiDaiDien.Count > 0) CmbNguoiDaiDien.SelectedIndex = 0;
                if (kh.SoDienThoai.Count > 0) CmbSoDienThoai.SelectedIndex = 0;
            }
            else
            {
                CmbNguoiDaiDien.ItemsSource = null;
                CmbSoDienThoai.ItemsSource = null;
            }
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
                var filteredSPCT = _allSpcts.Where(x => x.MaSp == maSP).ToList();
                CmbChonSPCT.ItemsSource = filteredSPCT;
                CmbChonSPCT.SelectedIndex = filteredSPCT.Count > 0 ? 0 : -1;
            }
            else
            {
                CmbChonSPCT.ItemsSource = null;
            }
        }

        private void BtnTimKiem_Click(object sender, RoutedEventArgs e) => LoadDanhSachDonHang();
        private void TxtTimKiem_KeyDown(object sender, KeyEventArgs e) { if (e.Key == Key.Enter) LoadDanhSachDonHang(); }
        private void BoLoc_SelectionChanged(object sender, SelectionChangedEventArgs e) => LoadDanhSachDonHang();

        private void BtnLamMoi_Click(object sender, RoutedEventArgs e)
        {
            TxtTimKiem.Clear(); CmbLocTrangThai.SelectedIndex = 0;
            LoadDanhSachDonHang();
            LamTrongForm();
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
                        CmbKhachHang.SelectedValue = data.MaKh;

                        CmbNguoiDaiDien.SelectedValue = data.TenNguoiDaiDien;
                        CmbSoDienThoai.SelectedValue = data.SoDienThoai;
                        DpNgayHenGiao.SelectedDate = data.NgayHenGiao;

                        _tempChiTiets.Clear();
                        if (data.ChiTiets != null)
                        {
                            foreach (var item in data.ChiTiets) _tempChiTiets.Add(item);
                        }

                        // Đánh giá lại form sau khi click
                        DanhGiaQuyenVaTrangThai();
                        ShowMessage($"Đang xem chi tiết Đơn: {_selectedMaDonHang}", false);
                    }
                }
                catch (Exception ex) { ShowMessage("Lỗi xem chi tiết: " + GetDeepErrorMessage(ex), true); }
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
            CmbNguoiDaiDien.SelectedIndex = -1;
            CmbSoDienThoai.SelectedIndex = -1;
            DpNgayHenGiao.SelectedDate = DateTime.Now.AddDays(7);

            CmbChonLoaiSP.SelectedIndex = -1;
            CmbChonSanPham.ItemsSource = null;
            CmbChonSPCT.ItemsSource = null;

            _tempChiTiets.Clear();
            TxtSoLuongDat.Clear();

            // Đánh giá lại quyền lúc xóa trắng form
            DanhGiaQuyenVaTrangThai();

            ShowMessage("Sẵn sàng tạo Đơn hàng mới.", false);
        }

        // =========================================================================
        // THAO TÁC DATA
        // =========================================================================
        private void BtnThemSPVaoDon_Click(object sender, RoutedEventArgs e)
        {
            if (CmbChonSPCT.SelectedValue == null) { ShowMessage("Vui lòng chọn Biến thể (Màu & Size)!", true); return; }
            string input = TxtSoLuongDat.Text.Trim();

            if (!int.TryParse(input, out int sl) || sl <= 0 || sl >= 100000)
            {
                ShowMessage("Số lượng đặt không hợp lệ (Phải là số nguyên > 0 và < 100.000)!", true);
                return;
            }

            string maSpct = CmbChonSPCT.SelectedValue.ToString() ?? "";
            string tenSpct = ((SanPhamChiTietComboDTO)CmbChonSPCT.SelectedItem).TenSpct;

            var existingItem = _tempChiTiets.FirstOrDefault(x => x.MaSpct == maSpct);
            if (existingItem != null)
            {
                existingItem.TongSoLuongDat += sl;
                DgChiTietDon.Items.Refresh();
                ShowMessage($"Đã cộng dồn thêm số lượng cho SKU: {tenSpct}.", false);
            }
            else
            {
                _tempChiTiets.Add(new ChiTietDonDTO
                {
                    MaSpct = maSpct,
                    TenSPCT = tenSpct,
                    TongSoLuongDat = sl,
                    SoLuongDaGiao = 0
                });
                ShowMessage($"Đã thêm {tenSpct} vào danh sách đơn.", false);
            }
            TxtSoLuongDat.Clear();
        }

        private void BtnXoaChiTiet_Click(object sender, RoutedEventArgs e)
        {
            // Do Grid bị disable nếu không có quyền sửa, nên sự kiện này chỉ chạy được khi hợp lệ
            if (sender is Button btn && btn.Tag is ChiTietDonDTO item)
            {
                if (item.SoLuongDaGiao > 0)
                {
                    ShowMessage($"Không thể xóa SKU '{item.TenSPCT}' vì đã có số lượng được giao!", true);
                    return;
                }

                if (MessageBox.Show($"Xác nhận xóa SKU '{item.TenSPCT}' khỏi danh sách đơn hàng?", "Xác nhận xóa",
                    MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    _tempChiTiets.Remove(item);
                    ShowMessage($"Đã xóa '{item.TenSPCT}' khỏi danh sách đơn.", false);
                }
            }
        }

        private async void BtnLuu_Click(object sender, RoutedEventArgs e)
        {
            if (CmbKhachHang.SelectedValue == null) { ShowMessage("Vui lòng chọn Khách Hàng!", true); return; }
            if (CmbNguoiDaiDien.SelectedValue == null) { ShowMessage("Vui lòng chọn người nhận hàng!", true); return; }
            if (CmbSoDienThoai.SelectedValue == null) { ShowMessage("Vui lòng chọn số điện thoại!", true); return; }
            if (DpNgayHenGiao.SelectedDate == null || DpNgayHenGiao.SelectedDate.Value.Date < DateTime.Today)
            {
                ShowMessage("Ngày hẹn giao không hợp lệ!", true); return;
            }

            if (_tempChiTiets.Count == 0 && CmbChonSPCT.SelectedValue != null && int.TryParse(TxtSoLuongDat.Text, out int slTam) && slTam > 0)
            {
                BtnThemSPVaoDon_Click(null!, null!);
            }

            if (_tempChiTiets.Count == 0) { ShowMessage("Đơn đặt hàng phải có ít nhất 1 sản phẩm!", true); return; }

            try
            {
                BtnLuu.IsEnabled = false; BtnLuu.Content = "⏳ Đang gửi dữ liệu...";

                string maNV = PhienLamViec.MaNhanVien ?? PhienLamViec.TenDangNhap ?? "";
                if (string.IsNullOrEmpty(maNV))
                {
                    ShowMessage("Không tìm thấy thông tin phiên đăng nhập của nhân viên!", true);
                    return;
                }

                int maKh = (int)CmbKhachHang.SelectedValue;
                var listChiTietsMapped = _tempChiTiets.Select(x => new ChiTietDonDatHangRequest
                {
                    MaSpct = x.MaSpct,
                    SoLuong = x.TongSoLuongDat
                }).ToList();

                if (string.IsNullOrEmpty(_selectedMaDonHang))
                {
                    // POST - TẠO MỚI 
                    var reqCreate = new DonDatHangCreateRequest
                    {
                        MaKh = maKh,
                        TenNguoiDaiDien = CmbNguoiDaiDien.SelectedValue.ToString() ?? "",
                        SoDienThoai = CmbSoDienThoai.SelectedValue.ToString() ?? "",
                        NgayHenGiao = DpNgayHenGiao.SelectedDate.Value,
                        NguoiLapDonId = maNV,
                        ChiTiets = listChiTietsMapped
                    };

                    var res = await ApiClient.Instance.PostAsync<object, ApiResponseDTO>("DonDatHang", reqCreate);
                    if (res != null && res.ThanhCong)
                    {
                        ShowMessage("✔ Đơn hàng mới đã được tạo. Vui lòng chọn lại đơn hàng trên lưới danh sách để Duyệt/Hủy.", false);
                        LoadDanhSachDonHang();

                        // Đưa về trạng thái rỗng để khóa nút Duyệt/Hủy, chờ người dùng click chọn lại.
                        LamTrongForm();
                    }
                    else ShowMessage(res?.ThongBao ?? "Lỗi tạo Đơn hàng!", true);
                }
                else
                {
                    // PUT - CẬP NHẬT 
                    var reqUpdate = new DonDatHangUpdateRequest
                    {
                        MaKh = maKh,
                        TenNguoiDaiDien = CmbNguoiDaiDien.SelectedValue.ToString() ?? "",
                        SoDienThoai = CmbSoDienThoai.SelectedValue.ToString() ?? "",
                        NgayHenGiao = DpNgayHenGiao.SelectedDate.Value,
                        NguoiLapDonId = maNV,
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
                ShowMessage("Lỗi kết nối: " + GetDeepErrorMessage(ex), true);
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
                    LoadDanhSachDonHang();

                    if (hanhDong == "huy")
                    {
                        _currentTrangThai = 6;
                        TxtTrangThai.Text = "Đã hủy";
                    }
                    else if (hanhDong == "duyet")
                    {
                        _currentTrangThai = 1;
                        TxtTrangThai.Text = "Đã duyệt - Chờ SX";
                    }

                    DanhGiaQuyenVaTrangThai();
                }
                else ShowMessage(res?.ThongBao ?? "Thao tác thất bại (Có thể do bạn không có quyền)!", true);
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