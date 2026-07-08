using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using WpfApp_QLMAYMAC_1.Services;

namespace WpfApp_QLMAYMAC_1.Views.SanPham
{
    public partial class SanPhamView : UserControl
    {
        // --- CÁC CLASS DTO KHỚP API BACKEND ---
        public class LoaiSanPhamDTO
        {
            public int MaLoai { get; set; }
            public string TenLoai { get; set; } = "";
        }

        public class SanPhamDTO
        {
            public string MaSanPham { get; set; } = "";
            public string TenSanPham { get; set; } = "";
            public int MaLoai { get; set; }
            public string TenLoaiSanPham { get; set; } = "";
            public string DonVi { get; set; } = "";
            public byte TrangThai { get; set; }
            public string TenTrangThai { get; set; } = "";
        }

        public class ChiTietSanPhamDTO : SanPhamDTO
        {
            public string? MoTa { get; set; }
            public List<HinhAnhDTO>? HinhAnhs { get; set; }
            public List<ThietKeDTO>? ThietKes { get; set; }
        }

        public class HinhAnhDTO { public string DuongDan { get; set; } = ""; }
        public class ThietKeDTO { public string TenTaiLieu { get; set; } = ""; public string DuongDan { get; set; } = ""; }
        public class ApiResponseDTO { public bool ThanhCong { get; set; } public string ThongBao { get; set; } = ""; }

        private string _selectedMaSP = "";
        private List<string> _selectedHinhAnhs = new List<string>();
        private List<string> _selectedThietKes = new List<string>();

        public SanPhamView()
        {
            InitializeComponent();
            this.Loaded += async (s, e) => { await LoadLoaiSanPham(); LoadDanhSach(); };
        }

        private async Task LoadLoaiSanPham()
        {
            try
            {
                var list = await ApiClient.Instance.GetAsync<List<LoaiSanPhamDTO>>("loaisanpham");
                if (list != null)
                {
                    CmbLoaiSP.ItemsSource = list;
                    var locList = new List<LoaiSanPhamDTO> { new LoaiSanPhamDTO { MaLoai = 0, TenLoai = "-- Tất cả loại --" } };
                    locList.AddRange(list);
                    CmbLocLoaiSP.ItemsSource = locList;
                    CmbLocLoaiSP.SelectedIndex = 0;
                }
            }
            catch (Exception ex) { ShowMessage("Lỗi tải loại SP: " + ex.Message, true); }
        }

        private async void LoadDanhSach(string? tuKhoa = null, int? maLoai = null)
        {
            try
            {
                string endpoint = "sanpham?";
                if (!string.IsNullOrWhiteSpace(tuKhoa)) endpoint += $"tuKhoa={Uri.EscapeDataString(tuKhoa)}&";
                if (maLoai.HasValue && maLoai > 0) endpoint += $"maLoai={maLoai}&";

                var list = await ApiClient.Instance.GetAsync<List<SanPhamDTO>>(endpoint.TrimEnd('?', '&'));
                DgSanPham.ItemsSource = list;
            }
            catch (Exception ex) { ShowMessage("Lỗi tải danh sách: " + ex.Message, true); }
        }

        // --- TÌM KIẾM & LỌC ---
        private void BtnTimKiem_Click(object sender, RoutedEventArgs e) => ExecTimKiem();
        private void TxtTimKiem_KeyDown(object sender, KeyEventArgs e) { if (e.Key == Key.Enter) ExecTimKiem(); }
        private void CmbLocLoaiSP_SelectionChanged(object sender, SelectionChangedEventArgs e) => ExecTimKiem();
        private void ExecTimKiem()
        {
            int? maLoai = (CmbLocLoaiSP.SelectedValue is int id && id > 0) ? id : null;
            LoadDanhSach(TxtTimKiem.Text.Trim(), maLoai);
        }

        private void BtnLamMoi_Click(object sender, RoutedEventArgs e)
        {
            TxtTimKiem.Clear();
            CmbLocLoaiSP.SelectedIndex = 0;
            LoadDanhSach();
            LamTrongForm();
        }

        // --- CHỌN 1 DÒNG TRÊN BẢNG HIỆN CHI TIẾT ---
        private async void DgSanPham_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DgSanPham.SelectedItem is SanPhamDTO row)
            {
                _selectedMaSP = row.MaSanPham;
                PanelThaoTac.IsEnabled = true;

                var chiTiet = await ApiClient.Instance.GetAsync<ChiTietSanPhamDTO>($"sanpham/{_selectedMaSP}");
                if (chiTiet != null)
                {
                    TxtMaSP.Text = chiTiet.MaSanPham;
                    TxtTenSP.Text = chiTiet.TenSanPham;
                    CmbLoaiSP.SelectedValue = chiTiet.MaLoai;
                    TxtDonVi.Text = chiTiet.DonVi;
                    TxtMoTa.Text = chiTiet.MoTa ?? "";

                    // QUAN TRỌNG: Gán bằng SelectedValue để khớp Tag="1" hoặc Tag="0"
                    CmbTrangThai.SelectedValue = chiTiet.TrangThai.ToString();

                    _selectedHinhAnhs.Clear();
                    _selectedThietKes.Clear();
                    LstFiles.Items.Clear();

                    if (chiTiet.HinhAnhs != null)
                        foreach (var h in chiTiet.HinhAnhs) LstFiles.Items.Add($"[Ảnh hiện có]: {h.DuongDan}");
                    if (chiTiet.ThietKes != null)
                        foreach (var t in chiTiet.ThietKes) LstFiles.Items.Add($"[Thiết kế hiện có]: {t.TenTaiLieu}");

                    ShowMessage($"Đang chọn SP: {chiTiet.TenSanPham} ({chiTiet.MaSanPham})", false);
                }
            }
        }

        // --- CHỌN FILE TỪ MÁY TÍNH ---
        private void BtnChonAnh_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog { Multiselect = true, Filter = "Image Files|*.jpg;*.jpeg;*.png;*.webp;*.avif" };
            if (dlg.ShowDialog() == true)
            {
                foreach (string path in dlg.FileNames)
                {
                    _selectedHinhAnhs.Add(path);
                    LstFiles.Items.Add($"[Ảnh mới chọn]: {path}");
                }
            }
        }

        private void BtnChonFile_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog { Multiselect = true, Filter = "Design Files|*.pdf;*.dxf;*.ai;*.cdr;*.zip" };
            if (dlg.ShowDialog() == true)
            {
                foreach (string path in dlg.FileNames)
                {
                    _selectedThietKes.Add(path);
                    LstFiles.Items.Add($"[File mới chọn]: {path}");
                }
            }
        }

        // --- LÀM TRỐNG FORM ĐỂ THÊM MỚI ---
        private void BtnThemMoi_Click(object sender, RoutedEventArgs e) => LamTrongForm();

        private void LamTrongForm()
        {
            DgSanPham.SelectedItem = null;
            _selectedMaSP = "";
            _selectedHinhAnhs.Clear();
            _selectedThietKes.Clear();
            LstFiles.Items.Clear();
            TxtMaSP.Text = "--- Thêm mới sẽ tự tạo ---";
            TxtTenSP.Clear();
            CmbLoaiSP.SelectedIndex = 0;
            TxtDonVi.Text = "Cái";
            TxtMoTa.Clear();
            CmbTrangThai.SelectedIndex = 0; // Đang kinh doanh
            PanelThaoTac.IsEnabled = false;
            ShowMessage("Hãy nhập tên, chọn loại SP và nhấn Lưu Dữ Liệu để tạo mới.", false);
        }

        // --- LƯU (THÊM MỚI HOẶC CẬP NHẬT) ---
        private async void BtnLuu_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtTenSP.Text)) { ShowMessage("Tên sản phẩm không được để trống!", true); return; }
            if (CmbLoaiSP.SelectedValue == null) { ShowMessage("Vui lòng chọn Loại sản phẩm!", true); return; }

            try
            {
                BtnLuu.IsEnabled = false; BtnLuu.Content = "⏳ Đang xử lý...";

                // QUAN TRỌNG: Đọc chính xác trạng thái từ SelectedValue (Tag) hoặc fallback về Index
                byte trangThaiValue = 1;
                if (CmbTrangThai.SelectedValue != null && byte.TryParse(CmbTrangThai.SelectedValue.ToString(), out byte tt))
                {
                    trangThaiValue = tt;
                }
                else
                {
                    trangThaiValue = (byte)(CmbTrangThai.SelectedIndex == 1 ? 0 : 1);
                }

                int maLoaiValue = (int)CmbLoaiSP.SelectedValue;

                if (string.IsNullOrEmpty(_selectedMaSP))
                {
                    // THÊM MỚI (POST /api/sanpham)
                    var req = new
                    {
                        TenSanPham = TxtTenSP.Text.Trim(),
                        MaLoai = maLoaiValue,
                        DonVi = string.IsNullOrWhiteSpace(TxtDonVi.Text) ? "Cái" : TxtDonVi.Text.Trim(),
                        MoTa = TxtMoTa.Text.Trim(),
                        TrangThai = trangThaiValue,
                        UrlHinhAnhs = _selectedHinhAnhs,
                        UrlThietKes = _selectedThietKes
                    };

                    var res = await ApiClient.Instance.PostAsync<object, ApiResponseDTO>("sanpham", req);
                    if (res != null && res.ThanhCong)
                    {
                        ShowMessage("✔ Thêm sản phẩm mới thành công!", false);
                        LoadDanhSach();
                        LamTrongForm();
                    }
                    else ShowMessage(res?.ThongBao ?? "Thêm thất bại (Cần quyền Admin/Giám đốc)!", true);
                }
                else
                {
                    // CẬP NHẬT (PUT /api/sanpham/{id})
                    var req = new
                    {
                        TenSanPham = TxtTenSP.Text.Trim(),
                        MaLoai = maLoaiValue,
                        DonVi = string.IsNullOrWhiteSpace(TxtDonVi.Text) ? "Cái" : TxtDonVi.Text.Trim(),
                        MoTa = TxtMoTa.Text.Trim(),
                        TrangThai = trangThaiValue,
                        UrlHinhAnhs = _selectedHinhAnhs.Any() ? _selectedHinhAnhs : null,
                        UrlThietKes = _selectedThietKes.Any() ? _selectedThietKes : null
                    };

                    var res = await ApiClient.Instance.PutAsync<object, ApiResponseDTO>($"sanpham/{_selectedMaSP}", req);
                    if (res != null && res.ThanhCong)
                    {
                        ShowMessage("✔ Cập nhật sản phẩm thành công!", false);
                        // ĐÃ BỔ SUNG LamTrongForm() ĐỂ GIAO DIỆN CẬP NHẬT NGAY LẬP TỨC
                        LoadDanhSach();
                        LamTrongForm();
                    }
                    else ShowMessage(res?.ThongBao ?? "Cập nhật thất bại!", true);
                }
            }
            catch (Exception ex) { ShowMessage("Lỗi kết nối: " + ex.Message, true); }
            finally { BtnLuu.IsEnabled = true; BtnLuu.Content = "💾 Lưu Dữ Liệu"; }
        }

        // --- NGỪNG KINH DOANH (SOFT DELETE) ---
        private async void BtnNgungKinhDoanh_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_selectedMaSP)) return;
            if (MessageBox.Show($"Chuyển sản phẩm '{TxtTenSP.Text}' sang trạng thái Ngừng Kinh Doanh?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                var success = await ApiClient.Instance.DeleteAsync($"sanpham/{_selectedMaSP}");
                if (success) { ShowMessage("✔ Đã ngừng kinh doanh sản phẩm này!", false); LoadDanhSach(); LamTrongForm(); }
            }
        }

        private void ShowMessage(string msg, bool isError) { TxtThongBao.Text = msg; TxtThongBao.Foreground = isError ? Brushes.Red : Brushes.Green; }
    }
}