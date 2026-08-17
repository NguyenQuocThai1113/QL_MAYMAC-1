using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using WpfApp_QLMAYMAC_1.Services;

namespace WpfApp_QLMAYMAC_1.Views.SanPhamChiTiet
{
    public partial class SanPhamChiTietView : UserControl
    {
        // --- DTO LẤY DANH SÁCH DATA GRID (Khớp với API /sanphamchitiet) ---
        public class SanPhamChiTietDTO
        {
            public string MaSpct { get; set; } = "";
            public string MaSp { get; set; } = ""; // Sửa từ MaSanPham thành MaSp cho khớp với API trả về
            public int MaLoai { get; set; }
            public string TenSanPham { get; set; } = "";
            public string TenSpct { get; set; } = "";
            public int MaMau { get; set; }
            public string TenMau { get; set; } = "";
            public int MaKichThuoc { get; set; }
            public string TenKichThuoc { get; set; } = "";
            public byte TrangThai { get; set; }
            public string TenTrangThai { get; set; } = "";
        }

        // --- DTO ĐỂ ĐỔ VÀO COMBOBOX ---
        public class ComboLoaiSanPhamDTO { public int MaLoai { get; set; } public string TenLoai { get; set; } = ""; }

        public class ComboSanPhamDTO { public string MaSp { get; set; } = ""; public string TenSp { get; set; } = ""; public int MaLoai { get; set; } } // Cập nhật tên trường cho API SanPham
        public class ComboMauSacDTO { public int MaMau { get; set; } public string TenMau { get; set; } = ""; }
        // Nhớ dùng MaKichThuoc thay cho MaSize vì API /kichthuoc trả về biến này!
        // 1. Sửa DTO khớp chuẩn 100% với Select() trong KichThuocController.cs
        public class ComboKichThuocDTO
        {
            public int MaSize { get; set; }
            public string TenSize { get; set; } = "";
        }
        public class ApiResponseDTO<T> { public bool ThanhCong { get; set; } public string ThongBao { get; set; } = ""; public T Data { get; set; } }

        private string _selectedMaSpct = "";

        // Lưu toàn bộ danh sách sản phẩm để lọc Local (rất mượt, không cần call API nhiều lần)
        private List<ComboSanPhamDTO> _allSanPhams = new List<ComboSanPhamDTO>();

        //public SanPhamChiTietView()
        //{
        //    InitializeComponent();
        //    this.Loaded += async (s, e) =>
        //    {
        //        await LoadAllComboBoxes();
        //        LoadDanhSach();
        //    };
        //}
        public SanPhamChiTietView()
        {
            InitializeComponent();
            this.Loaded += async (s, e) =>
            {
                PhanQuyenGiaoDien(); // <--- Áp dụng phân quyền khi vừa mở màn hình
                await LoadAllComboBoxes();
                LoadDanhSach();
            };
        }

        private void PhanQuyenGiaoDien()
        {
            // 1. Quyền xem màn hình ($XEM_SANPHAM = $ADMIN, $SAN_XUAT, $KIEM_DINH, $BAN_HANG)
            bool coQuyenXem = PhienLamViec.VaiTro == "Admin - Admin" ||
                              PhienLamViec.VaiTro == "Sản xuất - Quản lý" ||
                              PhienLamViec.VaiTro == "Kiểm định Chất lượng - Quản lý" ||
                              PhienLamViec.VaiTro == "Bán hàng - Quản lý";

            RootPanel.IsEnabled = coQuyenXem;

            // 2. Quyền thao tác form SKU ($ADMIN_ONLY)
            bool laAdmin = PhienLamViec.VaiTro == "Admin - Admin";

            // Khóa/Mở toàn bộ các ô nhập liệu của form (PanelForm tương ứng)
            CmbLoaiSPForm.IsEnabled = laAdmin;
            CmbSanPham.IsEnabled = laAdmin;
            CmbMauSac.IsEnabled = laAdmin;
            CmbKichThuoc.IsEnabled = laAdmin;
            CmbTrangThai.IsEnabled = laAdmin;

            // Khóa/Mở các nút thao tác tạo mới, lưu và panel quản trị bên dưới
            BtnThemMoi.IsEnabled = laAdmin;
            BtnLuu.IsEnabled = laAdmin;
            PanelThaoTac.IsEnabled = laAdmin; // Khóa panel chứa nút Ngừng kinh doanh/Xóa SKU

            if (!laAdmin)
            {
                BtnLuu.ToolTip = "Chỉ Giám đốc/Admin mới có quyền thêm/sửa SKU.";
                BtnThemMoi.ToolTip = "Chỉ Giám đốc/Admin mới có quyền tạo form mới.";
                BtnNgungKinhDoanh.ToolTip = "Chỉ Giám đốc/Admin mới có quyền thay đổi trạng thái SKU.";
            }
        }

        // Nạp song song các ComboBox để giao diện load siêu mượt
        private async Task LoadAllComboBoxes()
        {
            try
            {
                // Giả định API trả về trực tiếp mảng
                var tLoai = ApiClient.Instance.GetAsync<List<ComboLoaiSanPhamDTO>>("loaisanpham");
                var tSp = ApiClient.Instance.GetAsync<List<ComboSanPhamDTO>>("sanpham");
                var tMau = ApiClient.Instance.GetAsync<List<ComboMauSacDTO>>("mausac");
                var tSize = ApiClient.Instance.GetAsync<List<ComboKichThuocDTO>>("kichthuoc");


                await Task.WhenAll(tLoai, tSp, tMau, tSize);

                if (tLoai.Result != null)
                {
                    CmbLoaiSPForm.ItemsSource = tLoai.Result; // Combo trong Form
                }

                if (tSp.Result != null)
                {
                    _allSanPhams = tSp.Result;
                    // Combo lọc trên thanh tìm kiếm
                    var locSp = new List<ComboSanPhamDTO> { new ComboSanPhamDTO { MaSp = "", TenSp = "-- Chọn SP gốc --" } };
                    locSp.AddRange(_allSanPhams);
                    CmbLocSanPham.ItemsSource = locSp;
                    CmbLocSanPham.SelectedIndex = 0;
                }

                if (tMau.Result != null)
                {
                    CmbMauSac.ItemsSource = tMau.Result;
                    var locMau = new List<ComboMauSacDTO> { new ComboMauSacDTO { MaMau = 0, TenMau = "-- Chọn màu --" } };
                    locMau.AddRange(tMau.Result);
                    CmbLocMauSac.ItemsSource = locMau;
                    CmbLocMauSac.SelectedIndex = 0;
                }

                if (tSize.Result != null)
                {
                    CmbKichThuoc.ItemsSource = tSize.Result;
                    // Dùng MaSize và TenSize cho item mặc định
                    var locSize = new List<ComboKichThuocDTO> { new ComboKichThuocDTO { MaSize = 0, TenSize = "-- Chọn size --" } };
                    locSize.AddRange(tSize.Result);

                    CmbLocKichThuoc.ItemsSource = locSize;
                    CmbLocKichThuoc.SelectedIndex = 0;
                }
            }
            catch (Exception ex) { ShowMessage("Lỗi tải dữ liệu ComboBox: " + ex.Message, true); }
        }

        // --- CƠ CHẾ LỌC COMBOBOX LỒNG NHAU (CASCADING DROPDOWN) ---
        private void CmbLoaiSPForm_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CmbLoaiSPForm.SelectedValue is int maLoai)
            {
                // Lọc danh sách Sản Phẩm theo Mã Loại
                var filteredSP = _allSanPhams.Where(sp => sp.MaLoai == maLoai).ToList();
                CmbSanPham.ItemsSource = filteredSP;

                // Tự động chọn item đầu tiên nếu có để người dùng không bị hụt hẫng
                if (filteredSP.Count > 0) CmbSanPham.SelectedIndex = 0;
                else CmbSanPham.SelectedIndex = -1;
            }
        }

        private async void LoadDanhSach()
        {
            try
            {
                string endpoint = "sanphamchitiet?";
                string tuKhoa = TxtTimKiem.Text.Trim();

                if (!string.IsNullOrWhiteSpace(tuKhoa)) endpoint += $"tuKhoa={Uri.EscapeDataString(tuKhoa)}&";

                if (CmbLocSanPham.SelectedValue is string maSP && !string.IsNullOrEmpty(maSP))
                    endpoint += $"maSanPham={Uri.EscapeDataString(maSP)}&";

                if (CmbLocMauSac.SelectedValue is int maMau && maMau > 0)
                    endpoint += $"maMau={maMau}&";

                if (CmbLocKichThuoc.SelectedValue is int maSize && maSize > 0)
                    endpoint += $"maKichThuoc={maSize}&";

                var list = await ApiClient.Instance.GetAsync<List<SanPhamChiTietDTO>>(endpoint.TrimEnd('?', '&'));
                DgSanPhamChiTiet.ItemsSource = list;
            }
            catch (Exception ex) { ShowMessage("Lỗi tải danh sách: " + ex.Message, true); }
        }

        // --- TÌM KIẾM & LỌC ---
        private void BtnTimKiem_Click(object sender, RoutedEventArgs e) => LoadDanhSach();
        private void TxtTimKiem_KeyDown(object sender, KeyEventArgs e) { if (e.Key == Key.Enter) LoadDanhSach(); }
        private void BoLoc_SelectionChanged(object sender, SelectionChangedEventArgs e) => LoadDanhSach();

        //private void BtnLamMoi_Click(object sender, RoutedEventArgs e)
        //{
        //    TxtTimKiem.Clear();
        //    CmbLocSanPham.SelectedIndex = 0;
        //    CmbLocMauSac.SelectedIndex = 0;
        //    CmbLocKichThuoc.SelectedIndex = 0;
        //    CmbLoaiSPForm.IsEnabled = true;
        //    CmbSanPham.IsEnabled = true;
        //    LoadDanhSach();
        //    LamTrongForm();
        //}

        private void BtnLamMoi_Click(object sender, RoutedEventArgs e)
        {
            TxtTimKiem.Clear();
            CmbLocSanPham.SelectedIndex = 0;
            CmbLocMauSac.SelectedIndex = 0;
            CmbLocKichThuoc.SelectedIndex = 0;

            LoadDanhSach();
            LamTrongForm();

            // Đảm bảo sau khi làm mới, trạng thái quyền được áp dụng lại thay vì mở khóa cứng
            PhanQuyenGiaoDien();
        }

        // --- CHỌN 1 DÒNG ĐỂ SỬA ---
        private async void DgSanPhamChiTiet_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DgSanPhamChiTiet.SelectedItem is SanPhamChiTietDTO row)
            {
                _selectedMaSpct = row.MaSpct;

                // Chỉ bật PanelThaoTac (Ngừng kinh doanh) nếu là Admin
                bool laAdmin = PhienLamViec.VaiTro == "Admin - Admin";
                PanelThaoTac.IsEnabled = laAdmin;
                BtnNgungKinhDoanh.IsEnabled = laAdmin;

                var chiTiet = await ApiClient.Instance.GetAsync<SanPhamChiTietDTO>($"sanphamchitiet/{_selectedMaSpct}");
                if (chiTiet != null)
                {
                    TxtMaSpct.Text = chiTiet.MaSpct;
                    TxtTenSpct.Text = chiTiet.TenSpct;
                    CmbLoaiSPForm.SelectedValue = chiTiet.MaLoai;
                    CmbSanPham.SelectedValue = chiTiet.MaSp;
                    CmbMauSac.SelectedValue = chiTiet.MaMau;
                    CmbKichThuoc.SelectedValue = chiTiet.MaKichThuoc;
                    CmbTrangThai.SelectedValue = chiTiet.TrangThai.ToString();

                    // Nếu là Admin thì khi sửa sẽ khóa chống đổi SP gốc, còn nhân sự khác thì toàn bộ form đã bị disable từ đầu
                    if (laAdmin)
                    {
                        CmbLoaiSPForm.IsEnabled = false;
                        CmbSanPham.IsEnabled = false;
                    }

                    ShowMessage($"Đang chọn SKU: {chiTiet.TenSpct}", false);
                }
            }
        }

        // --- LÀM TRỐNG FORM ĐỂ TẠO MỚI ---
        private void BtnThemMoi_Click(object sender, RoutedEventArgs e) => LamTrongForm();

        private void LamTrongForm()
        {
            DgSanPhamChiTiet.SelectedItem = null;
            _selectedMaSpct = "";
            TxtMaSpct.Text = "--- Thêm mới sẽ tự tạo ---";
            TxtTenSpct.Clear();

            CmbSanPham.SelectedIndex = -1;
            CmbSanPham.IsEnabled = true; // Mở khóa cho phép chọn SP khi tạo mới

            CmbMauSac.SelectedIndex = -1;
            CmbKichThuoc.SelectedIndex = -1;
            CmbTrangThai.SelectedIndex = 0;
            CmbLoaiSPForm.IsEnabled = true;
            CmbSanPham.IsEnabled = true;

            PanelThaoTac.IsEnabled = false;
            ShowMessage("Hãy nhập dữ liệu và nhấn Lưu Dữ Liệu.", false);
        }

        // --- LƯU (TẠO MỚI / SỬA) ---
        private async void BtnLuu_Click(object sender, RoutedEventArgs e)
        {
            if (CmbSanPham.SelectedValue == null) { ShowMessage("Vui lòng chọn Sản phẩm gốc!", true); return; }
            if (CmbMauSac.SelectedValue == null) { ShowMessage("Vui lòng chọn Màu sắc!", true); return; }
            if (CmbKichThuoc.SelectedValue == null) { ShowMessage("Vui lòng chọn Kích thước!", true); return; }

            try
            {
                BtnLuu.IsEnabled = false; BtnLuu.Content = "⏳ Đang xử lý...";

                byte trangThaiValue = 1;
                if (CmbTrangThai.SelectedValue != null && byte.TryParse(((ComboBoxItem)CmbTrangThai.SelectedItem).Tag.ToString(), out byte tt))
                    trangThaiValue = tt;
                else
                    trangThaiValue = (byte)(CmbTrangThai.SelectedIndex == 1 ? 0 : 1);

                if (string.IsNullOrEmpty(_selectedMaSpct))
                {
                    // POST (Thêm mới)
                    var req = new
                    {
                        MaSanPham = CmbSanPham.SelectedValue.ToString(),
                        MaMau = (int)CmbMauSac.SelectedValue,
                        MaKichThuoc = (int)CmbKichThuoc.SelectedValue,
                        TenSpct = string.IsNullOrWhiteSpace(TxtTenSpct.Text) ? null : TxtTenSpct.Text.Trim(),
                        TrangThai = trangThaiValue
                    };

                    var res = await ApiClient.Instance.PostAsync<object, ApiResponseDTO<object>>("sanphamchitiet", req);
                    if (res != null && res.ThanhCong)
                    {
                        ShowMessage("✔ Tạo SKU thành công!", false);
                        LoadDanhSach(); LamTrongForm();
                    }
                    else ShowMessage(res?.ThongBao ?? "Lỗi tạo mới SKU!", true);
                }
                else
                {
                    // PUT (Cập nhật)
                    var req = new
                    {
                        MaMau = (int)CmbMauSac.SelectedValue,
                        MaKichThuoc = (int)CmbKichThuoc.SelectedValue,

                        //TenSpct = string.IsNullOrWhiteSpace(TxtTenSpct.Text) ? null : TxtTenSpct.Text.Trim(),
                        TenSpct = (string?)null,
                        TrangThai = trangThaiValue
                    };

                    var res = await ApiClient.Instance.PutAsync<object, ApiResponseDTO<object>>($"sanphamchitiet/{_selectedMaSpct}", req);
                    if (res != null && res.ThanhCong)
                    {
                        ShowMessage("✔ Cập nhật SKU thành công!", false);
                        LoadDanhSach();
                    }
                    else ShowMessage(res?.ThongBao ?? "Lỗi cập nhật SKU!", true);
                }
            }
            catch (Exception ex) { ShowMessage("Lỗi kết nối: " + ex.Message, true); }
            finally { BtnLuu.IsEnabled = true; BtnLuu.Content = "💾 Lưu Dữ Liệu"; }
        }

        // --- XÓA MỀM ---
        private async void BtnNgungKinhDoanh_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_selectedMaSpct)) return;
            if (MessageBox.Show($"Chuyển SKU '{TxtTenSpct.Text}' sang trạng thái Ngừng Kinh Doanh?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                var res = await ApiClient.Instance.DeleteAsync($"sanphamchitiet/{_selectedMaSpct}");
                if (res) { ShowMessage("✔ Đã ngừng kinh doanh SKU này!", false); LoadDanhSach(); LamTrongForm(); }
            }
        }

        private void ShowMessage(string msg, bool isError)
        {
            TxtThongBao.Text = msg;
            TxtThongBao.Foreground = isError ? Brushes.Red : Brushes.Green;
        }
    }
}