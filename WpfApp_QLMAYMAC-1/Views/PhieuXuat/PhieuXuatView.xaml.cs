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

namespace WpfApp_QLMAYMAC_1.Views.PhieuXuat
{
    public partial class PhieuXuatView : UserControl
    {
        public class PhieuXuatDTO
        {
            public string MaPhieu { get; set; } = "";
            public string LoaiNhanPhieuXuat { get; set; } = "";
            public string MaLo { get; set; } = "";
            public DateTime ThoiGianLap { get; set; }
            public string NguoiLap { get; set; } = "";
            public string NgayLapText => ThoiGianLap.ToString("dd/MM/yyyy HH:mm");
            public List<PhieuXuatChiTietDTO> ChiTiets { get; set; } = new();
        }
        public class PhieuXuatChiTietDTO { public string MaSpct { get; set; } = ""; public int SoLuongXuat { get; set; } }
        // DTO khớp response /sanphamchitiet/{id}
        public class SpctDetailDTO { public string MaSpct { get; set; } = ""; public string TenSanPham { get; set; } = ""; public string TenSpct { get; set; } = ""; }

        public class LoKhaDungDTO { public string MaLo { get; set; } = ""; }
        public class ChiTietXuatTam { public string MaSpct { get; set; } = ""; public string TenSpct { get; set; } = ""; public int SoLuong { get; set; } }
        public class SkuTonKhoDTO { public string MaSpct { get; set; } = ""; public string TenSpct { get; set; } = ""; public string TenSanPham { get; set; } = ""; public string TenMau { get; set; } = ""; public string TenSize { get; set; } = ""; public int SoLuongTonKhoThat { get; set; } }

        private ObservableCollection<ChiTietXuatTam> _danhSachChiTiet = new();
        private List<SkuTonKhoDTO> _listSkuHienTai = new();
        private string _selectedMaPhieu = "";

        //public PhieuXuatView()
        //{
        //    InitializeComponent();
        //    DgChiTietPhieu.ItemsSource = _danhSachChiTiet;
        //    this.Loaded += async (s, e) => { await LoadCombobox(); LoadDanhSach(); };
        //}

        public PhieuXuatView()
        {
            InitializeComponent();
            DgChiTietPhieu.ItemsSource = _danhSachChiTiet;
            this.Loaded += async (s, e) =>
            {
                PhanQuyenGiaoDien(); // <--- Áp dụng phân quyền khi vừa mở view
                await LoadCombobox();
                LoadDanhSach();
            };
        }

        private void PhanQuyenGiaoDien()
        {
            // 1. Quyền xem màn hình ($XEM_PHIEU = $ADMIN, $KHO, $GIAO_HANG_QL)
            bool coQuyenXem = PhienLamViec.VaiTro == "Admin - Admin" ||
                              PhienLamViec.VaiTro == "Kho - Quản lý" ||
                              PhienLamViec.VaiTro == "Giao hàng - Quản lý";

            RootPanel.IsEnabled = coQuyenXem;

            // 2. Quyền thao tác/tạo phiếu xuất ($ADMIN, $KHO)
            bool coQuyenThaoTac = PhienLamViec.VaiTro == "Admin - Admin" ||
                                  PhienLamViec.VaiTro == "Kho - Quản lý";

            // Khóa/Mở các control form lập phiếu bên phải
            CmbLoaiNhan.IsEnabled = coQuyenThaoTac;
            CmbMaLo.IsEnabled = coQuyenThaoTac;
            TxtGhiChu.IsEnabled = coQuyenThaoTac;
            CmbChonSPCT.IsEnabled = coQuyenThaoTac;
            TxtSoLuong.IsEnabled = coQuyenThaoTac;
            BtnLuu.IsEnabled = coQuyenThaoTac;

            // Khu vực thao tác quản lý bên trái (Hủy phiếu xuất)
            PanelThaoTac.IsEnabled = coQuyenThaoTac;

            if (!coQuyenThaoTac)
            {
                BtnLuu.ToolTip = "Chỉ Admin và Quản lý Kho mới có quyền tạo phiếu xuất kho.";
                BtnHuyPhieu.ToolTip = "Chỉ Admin và Quản lý Kho mới có quyền hủy phiếu xuất.";
            }
        }

        private async Task LoadCombobox()
        {
            try
            {
                var loList = await ApiClient.Instance.GetAsync<Models.ApiResponse<List<LoKhaDungDTO>>>("ChitietLoTonKho/lo");
                if (loList != null && loList.ThanhCong && loList.Data != null) CmbMaLo.ItemsSource = loList.Data;
            }
            catch (Exception ex) { TxtThongBao.Text = "Lỗi tải danh sách lô: " + ex.Message; }
        }

        //private async void LoadDanhSach()
        //{
        //    try
        //    {
        //        string endpoint = "PhieuXuatChitietLo?";
        //        if (DpTuNgay.SelectedDate.HasValue) endpoint += $"tuNgay={DpTuNgay.SelectedDate.Value:yyyy-MM-dd}&";
        //        if (DpDenNgay.SelectedDate.HasValue) endpoint += $"denNgay={DpDenNgay.SelectedDate.Value:yyyy-MM-dd}&";

        //        var res = await ApiClient.Instance.GetAsync<Models.ApiResponse<List<PhieuXuatDTO>>>(endpoint.TrimEnd('?', '&'));
        //        if (res != null && res.ThanhCong) DgPhieuXuat.ItemsSource = res.Data;
        //    }
        //    catch (Exception ex) { TxtThongBao.Text = "Lỗi tải danh sách phiếu xuất: " + ex.Message; }
        //}
        private async void LoadDanhSach()
        {
            try
            {
                string endpoint = "PhieuXuatChitietLo?";
                string tuKhoa = TxtTimKiem.Text.Trim();

                // Nối từ khóa vào URL nếu người dùng có nhập
                if (!string.IsNullOrWhiteSpace(tuKhoa))
                    endpoint += $"tuKhoa={Uri.EscapeDataString(tuKhoa)}&";

                if (DpTuNgay.SelectedDate.HasValue) endpoint += $"tuNgay={DpTuNgay.SelectedDate.Value:yyyy-MM-dd}&";
                if (DpDenNgay.SelectedDate.HasValue) endpoint += $"denNgay={DpDenNgay.SelectedDate.Value:yyyy-MM-dd}&";

                var res = await ApiClient.Instance.GetAsync<Models.ApiResponse<List<PhieuXuatDTO>>>(endpoint.TrimEnd('?', '&'));
                if (res != null && res.ThanhCong) DgPhieuXuat.ItemsSource = res.Data;
            }
            catch (Exception ex) { TxtThongBao.Text = "Lỗi tải danh sách phiếu xuất: " + ex.Message; }
        }

        private void BtnTimKiem_Click(object sender, RoutedEventArgs e) => LoadDanhSach();
        private void TxtTimKiem_KeyDown(object sender, KeyEventArgs e) { if (e.Key == Key.Enter) LoadDanhSach(); }

        private void BtnLamMoi_Click(object sender, RoutedEventArgs e)
        {
            TxtTimKiem.Clear();

            // Gọi lại hàm phân quyền để đồng bộ trạng thái IsEnabled thay vì bật cứng true
            PhanQuyenGiaoDien();
            DgChiTietPhieu.IsEnabled = true;

            DpTuNgay.SelectedDate = null; DpDenNgay.SelectedDate = null;
            DgPhieuXuat.SelectedItem = null;
            CmbLoaiNhan.SelectedIndex = -1; CmbMaLo.SelectedIndex = -1;
            CmbChonSPCT.ItemsSource = null;
            TxtGhiChu.Clear(); _danhSachChiTiet.Clear(); TxtSoLuong.Clear();
            _selectedMaPhieu = "";

            // PanelThaoTac sẽ được bật/tắt đúng chuẩn khi chọn dòng thay vì tự gán false
            PanelThaoTac.IsEnabled = PhienLamViec.VaiTro == "Admin - Admin" || PhienLamViec.VaiTro == "Kho - Quản lý";

            TxtThongBao.Text = "";
            LoadDanhSach();
        }

        private async void DgPhieuXuat_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            CmbLoaiNhan.IsEnabled = false;
            CmbMaLo.IsEnabled = false;
            TxtGhiChu.IsEnabled = false;
            CmbChonSPCT.IsEnabled = false;
            TxtSoLuong.IsEnabled = false;
            DgChiTietPhieu.IsEnabled = false;
            TxtThongBao.IsEnabled = false;
            BtnLuu.IsEnabled = false;

            if (DgPhieuXuat.SelectedItem is not PhieuXuatDTO row) return;

            _selectedMaPhieu = row.MaPhieu;

            // Chỉ mở Panel thao tác (Hủy phiếu) nếu có đúng quyền
            bool coQuyenThaoTac = PhienLamViec.VaiTro == "Admin - Admin" ||
                                  PhienLamViec.VaiTro == "Kho - Quản lý";
            PanelThaoTac.IsEnabled = coQuyenThaoTac;
            BtnHuyPhieu.IsEnabled = coQuyenThaoTac;

            TxtMaPhieu.Text = row.MaPhieu;


            // 1. Loại nhãn phiếu xuất
            int idx = -1;
            for (int i = 0; i < CmbLoaiNhan.Items.Count; i++)
            {
                if (CmbLoaiNhan.Items[i] is ComboBoxItem cb && cb.Content?.ToString() == row.LoaiNhanPhieuXuat)
                {
                    idx = i; break;
                }
            }
            CmbLoaiNhan.SelectedIndex = idx;

            // 2. Lô sản xuất — gán trước để CmbMaLo_SelectionChanged nạp danh sách SKU của lô
            CmbMaLo.SelectedValue = row.MaLo;
            await NapTonKhoTheoLo(row.MaLo);

            // 3. Chi tiết phiếu xuất
            _danhSachChiTiet.Clear();
            foreach (var ct in row.ChiTiets)
            {
                string ten = await LayTenSpctAsync(ct.MaSpct);
                _danhSachChiTiet.Add(new ChiTietXuatTam
                {
                    MaSpct = ct.MaSpct,
                    TenSpct = ten,
                    SoLuong = ct.SoLuongXuat
                });
            }
            DgChiTietPhieu.Items.Refresh();

            TxtThongBao.Text = $"Đang xem phiếu: {row.MaPhieu} — Lô {row.MaLo} — Người lập: {row.NguoiLap}";
        }

        // Lấy tên biến thể: ưu tiên danh sách tồn kho đã nạp, sau đó gọi API sản phẩm chi tiết
        private async Task<string> LayTenSpctAsync(string maSpct)
        {
            var sku = _listSkuHienTai.FirstOrDefault(s => s.MaSpct == maSpct);
            if (sku != null && !string.IsNullOrWhiteSpace(sku.TenSpct)) return sku.TenSpct;

            try
            {
                var spct = await ApiClient.Instance.GetAsync<SpctDetailDTO>($"sanphamchitiet/{maSpct}");
                if (spct != null)
                {
                    if (!string.IsNullOrWhiteSpace(spct.TenSpct)) return spct.TenSpct;
                    if (!string.IsNullOrWhiteSpace(spct.TenSanPham)) return spct.TenSanPham;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Không lấy được tên SKU {maSpct}: {ex.Message}");
            }
            return maSpct;
        }

        private async void CmbMaLo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CmbMaLo.SelectedValue is string maLo)
            {
                _danhSachChiTiet.Clear();
                await NapTonKhoTheoLo(maLo);
            }
        }

        // Nạp danh sách SKU còn tồn kho của lô vào CmbChonSPCT
        private async Task NapTonKhoTheoLo(string maLo)
        {
            if (string.IsNullOrWhiteSpace(maLo)) return;

            CmbChonSPCT.ItemsSource = null;
            try
            {
                var res = await ApiClient.Instance.GetAsync<Models.ApiResponse<List<SkuTonKhoDTO>>>($"ChitietLoTonKho/tonkho?tuKhoa={maLo}");
                if (res != null && res.ThanhCong && res.Data != null)
                {
                    // Chỉ cho phép chọn xuất những SKU còn tồn kho thật > 0
                    _listSkuHienTai = res.Data.Where(x => x.SoLuongTonKhoThat > 0).ToList();
                    foreach (var sku in _listSkuHienTai)
                    {
                        if (string.IsNullOrWhiteSpace(sku.TenSpct))
                            sku.TenSpct = !string.IsNullOrEmpty(sku.TenSanPham) ? $"{sku.TenSanPham} ({sku.TenMau} - {sku.TenSize})" : sku.MaSpct;
                    }
                    CmbChonSPCT.ItemsSource = _listSkuHienTai;
                }
            }
            catch (Exception ex) { TxtThongBao.Text = "Lỗi tải tồn kho theo lô: " + ex.Message; }
        }

        private void BtnThemChiTiet_Click(object sender, RoutedEventArgs e)
        {
            if (CmbChonSPCT.SelectedValue == null) { TxtThongBao.Text = "Vui lòng chọn SKU cần xuất!"; return; }
            if (!int.TryParse(TxtSoLuong.Text, out int sl) || sl <= 0) { TxtThongBao.Text = "Số lượng xuất không hợp lệ!"; return; }

            var sku = (SkuTonKhoDTO)CmbChonSPCT.SelectedItem;

            var existing = _danhSachChiTiet.FirstOrDefault(x => x.MaSpct == sku.MaSpct);
            int daChon = existing?.SoLuong ?? 0;

            if (daChon + sl > sku.SoLuongTonKhoThat)
            {
                TxtThongBao.Text = $"❌ Tồn kho không đủ! SKU {sku.MaSpct} chỉ còn {sku.SoLuongTonKhoThat} (đã chọn {daChon}).";
                return;
            }

            if (existing != null) existing.SoLuong += sl;
            else _danhSachChiTiet.Add(new ChiTietXuatTam { MaSpct = sku.MaSpct, TenSpct = sku.TenSpct, SoLuong = sl });

            DgChiTietPhieu.Items.Refresh();
            TxtSoLuong.Clear();
            TxtThongBao.Text = "";
        }

        // Xóa 1 SKU khỏi danh sách tạm bằng nút trên từng dòng (icon thùng rác)
        private void BtnXoaChiTiet_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is ChiTietXuatTam item)
            {
                XoaChiTietKhoiDanhSach(item);
            }
        }



        private void XoaChiTietKhoiDanhSach(ChiTietXuatTam item)
        {
            if (MessageBox.Show($"Xác nhận xóa SKU '{item.TenSpct}' khỏi danh sách phiếu xuất?", "Xác nhận xóa",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                _danhSachChiTiet.Remove(item);
                TxtThongBao.Text = $"Đã xóa '{item.TenSpct}' khỏi danh sách phiếu xuất.";
            }
        }

        private async void BtnLuu_Click(object sender, RoutedEventArgs e)
        {
            if (CmbLoaiNhan.SelectedItem == null || CmbMaLo.SelectedValue == null || !_danhSachChiTiet.Any())
            {
                TxtThongBao.Text = "Vui lòng điền đủ loại nhãn, chọn lô và thêm chi tiết!"; return;
            }

            try
            {
                BtnLuu.IsEnabled = false;
                string loaiNhan = ((ComboBoxItem)CmbLoaiNhan.SelectedItem).Content.ToString() ?? "";

                var req = new
                {
                    LoaiPhieuXuat = loaiNhan,
                    MaLo = CmbMaLo.SelectedValue.ToString(),
                    NguoiLapId = PhienLamViec.MaNhanVien ?? "NV001",
                    GhiChu = TxtGhiChu.Text,
                    ChiTiets = _danhSachChiTiet.Select(x => new { MaSpct = x.MaSpct, SoLuong = x.SoLuong }).ToList()
                };

                var res = await ApiClient.Instance.PostAsync<object, Models.ApiResponse<object>>("PhieuXuatChitietLo", req);
                if (res != null && res.ThanhCong) { BtnLamMoi_Click(null!, null!); TxtThongBao.Text = "✔ " + res.ThongBao; }
                else TxtThongBao.Text = "❌ " + (res?.ThongBao ?? "Lỗi tạo phiếu!");
            }
            catch (Exception ex) { TxtThongBao.Text = "Lỗi: " + ex.Message; }
            finally { BtnLuu.IsEnabled = true; }
        }

        private async void BtnHuyPhieu_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_selectedMaPhieu)) return;
            if (MessageBox.Show($"Hủy phiếu xuất {_selectedMaPhieu} và hoàn tồn kho?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                try
                {
                    var res = await ApiClient.Instance.DeleteAsync($"PhieuXuatChitietLo/{_selectedMaPhieu}");
                    if (res) { LoadDanhSach(); TxtThongBao.Text = "✔ Hủy phiếu thành công!"; PanelThaoTac.IsEnabled = false; _selectedMaPhieu = ""; }
                    else TxtThongBao.Text = "❌ Hủy thất bại do phiếu đã được giao hàng!";
                }
                catch (Exception ex) { TxtThongBao.Text = "Lỗi: " + ex.Message; }
            }
        }
    }
}