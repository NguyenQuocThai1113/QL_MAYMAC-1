using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
            public string MaSp { get; set; } = "";
            public string TenSp { get; set; } = "";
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
        public class ApiResponseDTO<T> { public bool ThanhCong { get; set; } public string ThongBao { get; set; } = ""; public T Data { get; set; } }

        public class FileDinhKemTam
        {
            public string LoaiText { get; set; } = "";
            public string DuongDan { get; set; } = "";
        }

        private string _selectedMaSP = "";
        private List<string> _selectedHinhAnhs = new List<string>();
        private List<string> _selectedThietKes = new List<string>();
        private ObservableCollection<FileDinhKemTam> _danhSachFiles = new ObservableCollection<FileDinhKemTam>();

        //public SanPhamView()
        //{
        //    InitializeComponent();
        //    DgFiles.ItemsSource = _danhSachFiles;
        //    this.Loaded += async (s, e) => { await LoadLoaiSanPham(); LoadDanhSach(); };
        //}
        public SanPhamView()
        {
            InitializeComponent();
            DgFiles.ItemsSource = _danhSachFiles;
            this.Loaded += async (s, e) =>
            {
                PhanQuyenGiaoDien(); // <--- Áp dụng phân quyền khi vừa mở màn hình
                await LoadLoaiSanPham();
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

            // 2. Quyền thao tác form sản phẩm ($ADMIN_ONLY)
            bool laAdmin = PhienLamViec.VaiTro == "Admin - Admin";

            // Khóa/Mở toàn bộ các control nhập liệu bên cột phải (PanelForm tương ứng)
            TxtTenSP.IsEnabled = laAdmin;
            CmbLoaiSP.IsEnabled = laAdmin;
            CmbDonVi.IsEnabled = laAdmin;
            TxtMoTa.IsEnabled = laAdmin;
            CmbTrangThai.IsEnabled = laAdmin;

            // Khóa các nút chọn file, xóa file và nút lưu/tạo mới
            // (Tìm các Button tương ứng trong XAML bằng tên hoặc gán trực tiếp nếu đã có name)
            BtnThemMoi.IsEnabled = laAdmin;
            BtnLuu.IsEnabled = laAdmin;

            if (!laAdmin)
            {
                BtnLuu.ToolTip = "Chỉ Giám đốc/Admin mới có quyền thêm/sửa sản phẩm.";
                BtnThemMoi.ToolTip = "Chỉ Giám đốc/Admin mới có quyền tạo form mới.";
            }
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

        //private void BtnLamMoi_Click(object sender, RoutedEventArgs e)
        //{
        //    TxtTimKiem.Clear(); CmbLocLoaiSP.SelectedIndex = 0;
        //    LoadDanhSach(); LamTrongForm();
        //}

        private void BtnLamMoi_Click(object sender, RoutedEventArgs e)
        {
            TxtTimKiem.Clear(); CmbLocLoaiSP.SelectedIndex = 0;
            LoadDanhSach();

            // Đưa form về trống nhưng vẫn tuân thủ khóa theo phân quyền
            LamTrongForm();
            PhanQuyenGiaoDien();
        }

        private async void DgSanPham_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DgSanPham.SelectedItem is SanPhamDTO row)
            {
                _selectedMaSP = row.MaSp;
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
                    _danhSachFiles.Clear();

                    if (chiTiet.HinhAnhs != null)
                    {
                        foreach (var h in chiTiet.HinhAnhs)
                        {
                            _selectedHinhAnhs.Add(h.DuongDan);
                            _danhSachFiles.Add(new FileDinhKemTam { LoaiText = "Ảnh", DuongDan = h.DuongDan });
                        }
                    }
                    if (chiTiet.ThietKes != null)
                    {
                        foreach (var t in chiTiet.ThietKes)
                        {
                            _selectedThietKes.Add(t.DuongDan);
                            _danhSachFiles.Add(new FileDinhKemTam { LoaiText = "Thiết kế", DuongDan = t.DuongDan });
                        }
                    }

                    ShowMessage($"Đang chọn SP: {chiTiet.TenSp}", false);
                }
            }
        }

        private void BtnChonAnh_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog { Multiselect = true, Filter = "Images|*.jpg;*.jpeg;*.png;*.bmp" };
            if (dlg.ShowDialog() == true)
            {
                string[] chonFiles = dlg.FileNames;
                for (int i = 0; i < chonFiles.Length; i++)
                {
                    string path = chonFiles[i];
                    if (!_selectedHinhAnhs.Contains(path))
                    {
                        _selectedHinhAnhs.Add(path);
                        _danhSachFiles.Add(new FileDinhKemTam { LoaiText = "Ảnh", DuongDan = path });
                    }
                }
            }
        }

        private void BtnChonFile_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog { Multiselect = true, Filter = "Designs|*.pdf;*.dxf;*.ai;*.cdr;*.zip" };
            if (dlg.ShowDialog() == true)
            {
                string[] chonFiles = dlg.FileNames;
                for (int i = 0; i < chonFiles.Length; i++)
                {
                    string path = chonFiles[i];
                    if (!_selectedThietKes.Contains(path))
                    {
                        _selectedThietKes.Add(path);
                        _danhSachFiles.Add(new FileDinhKemTam { LoaiText = "Thiết kế", DuongDan = path });
                    }
                }
            }
        }

        // HÀM XÓA FILE TRÊN GRID
        private void BtnXoaFile_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is FileDinhKemTam item)
            {
                if (MessageBox.Show($"Xác nhận xóa {item.LoaiText} này khỏi danh sách?", "Xóa file", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    _danhSachFiles.Remove(item);
                    if (item.LoaiText == "Ảnh") _selectedHinhAnhs.Remove(item.DuongDan);
                    else _selectedThietKes.Remove(item.DuongDan);
                }
            }
        }

        private void DgFiles_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (DgFiles.SelectedItem is FileDinhKemTam item)
            {
                string filePath = item.DuongDan;
                string fullUrl = filePath;

                if (!filePath.StartsWith("http") && !System.IO.Path.IsPathRooted(filePath))
                {
                    string baseUrl = "https://localhost:7016/";
                    fullUrl = baseUrl + filePath.Replace("\\", "/");
                }

                string ext = System.IO.Path.GetExtension(filePath).ToLower();

                try
                {
                    if (ext == ".jpg" || ext == ".jpeg" || ext == ".png" || ext == ".bmp")
                    {
                        Window viewer = new Window
                        {
                            Title = "Xem Hình Ảnh",
                            Width = 800,
                            Height = 600,
                            WindowStartupLocation = WindowStartupLocation.CenterScreen,
                            Background = Brushes.Black
                        };
                        Image img = new Image { Margin = new Thickness(10) };
                        System.Windows.Media.Imaging.BitmapImage bitmap = new System.Windows.Media.Imaging.BitmapImage();
                        bitmap.BeginInit();
                        bitmap.UriSource = new Uri(fullUrl, UriKind.Absolute);
                        bitmap.EndInit();

                        img.Source = bitmap;
                        viewer.Content = img;
                        viewer.ShowDialog();
                    }
                    else
                    {
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                        {
                            FileName = fullUrl,
                            UseShellExecute = true
                        });
                    }
                }
                catch (Exception ex) { ShowMessage("Không thể mở file: " + ex.Message, true); }
            }
        }

        private void BtnThemMoi_Click(object sender, RoutedEventArgs e) => LamTrongForm();

        private void LamTrongForm()
        {
            DgSanPham.SelectedItem = null;
            _selectedMaSP = "";
            _selectedHinhAnhs.Clear(); _selectedThietKes.Clear(); _danhSachFiles.Clear();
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
                    DonVi = (CmbDonVi.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Cái",
                    MoTa = TxtMoTa.Text.Trim(),
                    TrangThai = trangThaiValue,
                    UrlHinhAnhs = _selectedHinhAnhs,
                    UrlThietKes = _selectedThietKes
                };

                if (string.IsNullOrEmpty(_selectedMaSP))
                {
                    var res = await ApiClient.Instance.PostAsync<object, ApiResponseDTO<object>>("sanpham", req);
                    if (res != null && res.ThanhCong) { ShowMessage("✔ Tạo mới thành công!", false); LoadDanhSach(); LamTrongForm(); }
                    else ShowMessage(res?.ThongBao ?? "Lỗi tạo mới!", true);
                }
                else
                {
                    var res = await ApiClient.Instance.PutAsync<object, ApiResponseDTO<object>>($"sanpham/{_selectedMaSP}", req);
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