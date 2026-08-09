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

        // Cập nhật DTO khớp với API trả về từ DanhSach
        public class SanPhamDTO
        {
            public string MaSp { get; set; } = ""; // Khớp với API sp.MaSp
            public string TenSp { get; set; } = ""; // Khớp với API sp.TenSp
            public int MaLoai { get; set; }
            public string TenLoaiSanPham { get; set; } = "";
            public string DonVi { get; set; } = "";
            public byte TrangThai { get; set; }
            public string TenTrangThai { get; set; } = "";
        }

        // Cập nhật DTO khớp với API trả về từ ChiTiet
        public class ChiTietSanPhamDTO : SanPhamDTO
        {
            public string? MoTa { get; set; }
            public List<HinhAnhDTO>? HinhAnhs { get; set; }
            public List<ThietKeDTO>? ThietKes { get; set; }
        }

        public class HinhAnhDTO { public string DuongDan { get; set; } = ""; }
        public class ThietKeDTO { public string TenTaiLieu { get; set; } = ""; public string DuongDan { get; set; } = ""; }

        // Thêm Generic cho ApiResponseDTO
        public class ApiResponseDTO<T> { public bool ThanhCong { get; set; } public string ThongBao { get; set; } = ""; public T Data { get; set; } }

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
                // Trả về thẳng List<LoaiSanPhamDTO> vì API trả về mảng trực tiếp [ {..}, {..} ]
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
            catch (Exception ex)
            {
                ShowMessage("Lỗi tải loại SP: " + ex.Message, true);
            }
        }

        private async void LoadDanhSach(string? tuKhoa = null, int? maLoai = null)
        {
            try
            {
                string endpoint = "sanpham?"; // Sửa lại đường dẫn (thêm )
                if (!string.IsNullOrWhiteSpace(tuKhoa)) endpoint += $"tuKhoa={Uri.EscapeDataString(tuKhoa)}&";
                if (maLoai.HasValue && maLoai > 0) endpoint += $"maLoai={maLoai}&";

                // Backend của bạn trả về trực tiếp mảng (Ok(result)) thay vì bọc trong ApiResponse 
                // Xem SanPhamController.cs dòng 83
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
                _selectedMaSP = row.MaSp;

                // Backend API trả về trực tiếp Object (không bọc ApiResponse) -> xem dòng 120 trong SanPhamController.cs
                var chiTiet = await ApiClient.Instance.GetAsync<ChiTietSanPhamDTO>($"sanpham/{_selectedMaSP}");
                if (chiTiet != null)
                {
                    TxtMaSP.Text = chiTiet.MaSp;
                    TxtTenSP.Text = chiTiet.TenSp;
                    CmbLoaiSP.SelectedValue = chiTiet.MaLoai;
                    CmbDonVi.SelectedValue = chiTiet.DonVi;
                    TxtMoTa.Text = chiTiet.MoTa ?? "";

                    CmbTrangThai.SelectedIndex = chiTiet.TrangThai == 1 ? 0 : 1;

                    _selectedHinhAnhs.Clear();
                    _selectedThietKes.Clear();
                    LstFiles.Items.Clear();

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
                            LstFiles.Items.Add($"[File cũ]: {t.DuongDan}");
                            _selectedThietKes.Add(t.DuongDan);
                        }
                    }

                    ShowMessage($"Đang chọn SP: {chiTiet.TenSp}", false);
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
                    _selectedHinhAnhs.Add(path);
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
                    _selectedThietKes.Add(path);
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
            CmbDonVi.SelectedIndex = 0; TxtMoTa.Clear();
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

                byte trangThaiValue = (byte)(CmbTrangThai.SelectedIndex == 0 ? 1 : 0);
                int maLoaiValue = (int)CmbLoaiSP.SelectedValue;

                var req = new
                {
                    TenSanPham = TxtTenSP.Text.Trim(),
                    MaLoai = maLoaiValue,
                    //DonVi = string.IsNullOrWhiteSpace(TxtDonVi.Text) ? "Cái" : TxtDonVi.Text.Trim(),
                    DonVi = (CmbDonVi.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Cái",
                    MoTa = TxtMoTa.Text.Trim(),
                    TrangThai = trangThaiValue,
                    UrlHinhAnhs = _selectedHinhAnhs,
                    UrlThietKes = _selectedThietKes
                };

                if (string.IsNullOrEmpty(_selectedMaSP))
                {
                    // POST trả về ApiResponse 
                    // Xem SanPhamController.cs dòng 206
                    var res = await ApiClient.Instance.PostAsync<object, ApiResponseDTO<object>>("sanpham", req);
                    if (res != null && res.ThanhCong) { ShowMessage("✔ Tạo mới thành công!", false); LoadDanhSach(); LamTrongForm(); }
                    else ShowMessage(res?.ThongBao ?? "Lỗi tạo mới!", true);
                }
                else
                {
                    // PUT trả về ApiResponse
                    // Xem SanPhamController.cs dòng 286
                    var res = await ApiClient.Instance.PutAsync<object, ApiResponseDTO<object>>($"sanpham/{_selectedMaSP}", req);
                    if (res != null && res.ThanhCong) { ShowMessage("✔ Cập nhật thành công!", false); LoadDanhSach(); }
                    else ShowMessage(res?.ThongBao ?? "Lỗi cập nhật!", true);
                }
            }
            catch (Exception ex) { ShowMessage("Lỗi kết nối: " + ex.Message, true); }
            finally { BtnLuu.IsEnabled = true; BtnLuu.Content = "💾 Lưu Dữ Liệu"; }
        }

        private void LstFiles_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (LstFiles.SelectedItem == null) return;

            // Lấy tên item đang chọn (VD: "[Ảnh cũ]: FileSanPham/123/HinhAnh/abc.jpg")
            string selectedText = LstFiles.SelectedItem.ToString() ?? "";

            // Cắt bỏ cái chữ "[Ảnh cũ]: " để lấy đúng đường dẫn thực tế
            int colonIndex = selectedText.IndexOf(":");
            if (colonIndex == -1) return;

            string filePath = selectedText.Substring(colonIndex + 1).Trim();
            string fullUrl = filePath;

            // NẾU LÀ FILE CŨ TỪ SERVER: Nó sẽ có dạng đường dẫn tương đối (FileSanPham/...)
            // Ta cần cộng thêm địa chỉ gốc của Server API để thành link web hợp lệ
            if (!filePath.StartsWith("http") && !System.IO.Path.IsPathRooted(filePath))
            {
                // ⚠️ LƯU Ý QUAN TRỌNG: Hãy đổi cổng localhost này thành đúng cổng API Backend của bạn đang chạy!
                string baseUrl = "https://localhost:7016/";
                fullUrl = baseUrl + filePath.Replace("\\", "/");
            }

            string ext = System.IO.Path.GetExtension(filePath).ToLower();

            try
            {
                // 1. NẾU LÀ HÌNH ẢNH -> MỞ BẰNG CỬA SỔ TRONG WPF
                if (ext == ".jpg" || ext == ".jpeg" || ext == ".png" || ext == ".bmp")
                {
                    // Tự động tạo 1 Window tạm thời để làm trình xem ảnh
                    Window viewer = new Window
                    {
                        Title = "Xem Hình Ảnh",
                        Width = 800,
                        Height = 600,
                        WindowStartupLocation = WindowStartupLocation.CenterScreen,
                        Background = Brushes.Black // Nền đen cho giống trình xem ảnh
                    };

                    Image img = new Image { Margin = new Thickness(10) };
                    System.Windows.Media.Imaging.BitmapImage bitmap = new System.Windows.Media.Imaging.BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(fullUrl, UriKind.Absolute);
                    bitmap.EndInit();

                    img.Source = bitmap;
                    viewer.Content = img;
                    viewer.ShowDialog(); // Mở cửa sổ lên
                }
                // 2. NẾU LÀ FILE THIẾT KẾ (PDF, ZIP,...) -> MỞ BẰNG TRÌNH DUYỆT / PHẦN MỀM NGOÀI
                else
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = fullUrl,
                        UseShellExecute = true // Cho phép hệ điều hành tự chọn phần mềm phù hợp (vd Edge, Chrome, AutoCad)
                    });
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Không thể mở file: " + ex.Message, true);
            }
        }

        private void ShowMessage(string msg, bool isError)
        {
            TxtThongBao.Text = msg;
            TxtThongBao.Foreground = isError ? Brushes.Red : Brushes.Green;
        }
    }
}