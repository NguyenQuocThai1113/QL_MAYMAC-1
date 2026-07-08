using Microsoft.Win32;
using System;
using System.Collections.Generic;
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
        public class LoaiSanPhamDTO { public int MaLoai { get; set; } public string TenLoai { get; set; } = ""; }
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
            TxtTimKiem.Clear(); CmbLocLoaiSP.SelectedIndex = 0;
            LoadDanhSach(); LamTrongForm();
        }

        private async void DgSanPham_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DgSanPham.SelectedItem is SanPhamDTO row)
            {
                _selectedMaSP = row.MaSanPham;

                var chiTiet = await ApiClient.Instance.GetAsync<ChiTietSanPhamDTO>($"sanpham/{_selectedMaSP}");
                if (chiTiet != null)
                {
                    TxtMaSP.Text = chiTiet.MaSanPham;
                    TxtTenSP.Text = chiTiet.TenSanPham;
                    CmbLoaiSP.SelectedValue = chiTiet.MaLoai;
                    TxtDonVi.Text = chiTiet.DonVi;
                    TxtMoTa.Text = chiTiet.MoTa ?? "";

                    // XỬ LÝ COMBOBOX TRẠNG THÁI (0 = Đang kinh doanh, 1 = Ngừng kinh doanh)
                    CmbTrangThai.SelectedIndex = chiTiet.TrangThai == 1 ? 0 : 1;

                    _selectedHinhAnhs.Clear();
                    _selectedThietKes.Clear();
                    LstFiles.Items.Clear();

                    // FIX LỖI: Phải đưa đường dẫn cũ vào lại List để gửi về Server, tránh bị xóa mất!
                    if (chiTiet.HinhAnhs != null)
                    {
                        foreach (var h in chiTiet.HinhAnhs)
                        {
                            LstFiles.Items.Add($"[Ảnh cũ]: {h.DuongDan}");
                            _selectedHinhAnhs.Add(h.DuongDan);
                        }
                    }
                    if (chiTiet.ThietKes != null)
                    {
                        foreach (var t in chiTiet.ThietKes)
                        {
                            LstFiles.Items.Add($"[File cũ]: {t.TenTaiLieu}");
                            _selectedThietKes.Add(t.DuongDan);
                        }
                    }

                    ShowMessage($"Đang chọn SP: {chiTiet.TenSanPham}", false);
                }
            }
        }

        private void BtnChonAnh_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog { Multiselect = true, Filter = "Images|*.jpg;*.jpeg;*.png;*.webp;*.avif" };
            if (dlg.ShowDialog() == true)
            {
                foreach (string path in dlg.FileNames)
                {
                    _selectedHinhAnhs.Add(path); // Thêm nối tiếp file mới vào file cũ
                    LstFiles.Items.Add($"[Ảnh mới]: {path}");
                }
            }
        }

        private void BtnChonFile_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog { Multiselect = true, Filter = "Designs|*.pdf;*.dxf;*.ai;*.cdr;*.zip" };
            if (dlg.ShowDialog() == true)
            {
                foreach (string path in dlg.FileNames)
                {
                    _selectedThietKes.Add(path); // Thêm nối tiếp file thiết kế mới
                    LstFiles.Items.Add($"[File mới]: {path}");
                }
            }
        }

        private void BtnThemMoi_Click(object sender, RoutedEventArgs e) => LamTrongForm();

        private void LamTrongForm()
        {
            DgSanPham.SelectedItem = null;
            _selectedMaSP = "";
            _selectedHinhAnhs.Clear(); _selectedThietKes.Clear(); LstFiles.Items.Clear();
            TxtMaSP.Text = "--- Thêm mới sẽ tự tạo ---";
            TxtTenSP.Clear(); CmbLoaiSP.SelectedIndex = 0;
            TxtDonVi.Text = "Cái"; TxtMoTa.Clear();
            CmbTrangThai.SelectedIndex = 0;
            ShowMessage("Hãy nhập dữ liệu và nhấn Lưu.", false);
        }

        private async void BtnLuu_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtTenSP.Text)) { ShowMessage("Tên SP không được trống!", true); return; }
            if (CmbLoaiSP.SelectedValue == null) { ShowMessage("Vui lòng chọn Loại SP!", true); return; }

            try
            {
                BtnLuu.IsEnabled = false; BtnLuu.Content = "⏳ Đang xử lý...";

                // Đọc chính xác trạng thái từ SelectedIndex (0 = Đang kinh doanh -> byte 1)
                byte trangThaiValue = (byte)(CmbTrangThai.SelectedIndex == 0 ? 1 : 0);
                int maLoaiValue = (int)CmbLoaiSP.SelectedValue;

                // Chuẩn bị Request DTO: Luôn truyền _selectedHinhAnhs, không bao giờ truyền null để tránh lỗi Validation 400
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

                if (string.IsNullOrEmpty(_selectedMaSP))
                {
                    // POST
                    var res = await ApiClient.Instance.PostAsync<object, ApiResponseDTO>("sanpham", req);
                    if (res != null && res.ThanhCong) { ShowMessage("✔ Tạo mới thành công!", false); LoadDanhSach(); LamTrongForm(); }
                    else ShowMessage(res?.ThongBao ?? "Lỗi tạo mới!", true);
                }
                else
                {
                    // PUT
                    var res = await ApiClient.Instance.PutAsync<object, ApiResponseDTO>($"sanpham/{_selectedMaSP}", req);
                    if (res != null && res.ThanhCong) { ShowMessage("✔ Cập nhật thành công!", false); LoadDanhSach(); }
                    else ShowMessage(res?.ThongBao ?? "Lỗi cập nhật!", true);
                }
            }
            catch (Exception ex) { ShowMessage("Lỗi kết nối: " + ex.Message, true); }
            finally { BtnLuu.IsEnabled = true; BtnLuu.Content = "💾 Lưu Dữ Liệu"; }
        }
        private void ShowMessage(string msg, bool isError)
        {
            TxtThongBao.Text = msg;
            TxtThongBao.Foreground = isError ? Brushes.Red : Brushes.Green;
        }
    }
}