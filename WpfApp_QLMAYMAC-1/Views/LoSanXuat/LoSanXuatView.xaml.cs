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

namespace WpfApp_QLMAYMAC_1.Views.LoSanXuat
{
    public partial class LoSanXuatView : UserControl
    {
        // --- DTO LẤY DANH SÁCH LÔ ---
        public class LoSanXuatDTO
        {
            public string MaLo { get; set; } = "";
            public string MaDonHang { get; set; } = "";
            public DateTime NgayTaoLo { get; set; }
            public string NguoiTao { get; set; } = "";
            public byte TrangThaiSanXuat { get; set; }
            public byte TrangThaiKiemDinh { get; set; }

            public string TTSanXuatText => TrangThaiSanXuat switch
            {
                0 => "Chưa sản xuất",
                1 => "Đang sản xuất",
                2 => "Đã SX xong",
                _ => "---"
            };

            // Chuẩn hóa 4 trạng thái QC theo đúng DB
            public string TTKiemDinhText => TrangThaiKiemDinh switch
            {
                0 => "Chưa kiểm định",
                1 => "Đang kiểm định",
                2 => "⚠️ Lỗi - Cần sửa",
                3 => "✔ Đạt chuẩn (Chốt)",
                _ => "---"
            };
        }

        // --- DTO LẤY CHI TIẾT SKU TRONG LÔ ---
        public class ChiTietLoDTO
        {
            public string MaSpct { get; set; } = "";
            public string TenSpct { get; set; } = "";
            public int SoLuongSanXuat { get; set; }
            public string NgayBatDauMay { get; set; } = "";
        }

        // --- CÁC CLASS DTO & WRAPPER CHUẨN API ---
        public class DonHangChoDTO { public string MaDonHang { get; set; } = ""; public string TenKH { get; set; } = ""; }
        public class DonDatHangDetailResponse { public bool ThanhCong { get; set; } public DonDatHangDetailData Data { get; set; } = new DonDatHangDetailData(); }
        public class DonDatHangDetailData { public List<DonHangChiTietDTO> ChiTiets { get; set; } = new List<DonHangChiTietDTO>(); }
        public class DonHangChiTietDTO { public string MaSPCT { get; set; } = ""; public string TenSPCT { get; set; } = ""; public int SoLuongDat { get; set; } }

        public class LoSanXuatListResponse { public bool ThanhCong { get; set; } public string ThongBao { get; set; } = ""; public List<LoSanXuatDTO> Data { get; set; } = new List<LoSanXuatDTO>(); }
        public class LoSanXuatDetailResponse { public bool ThanhCong { get; set; } public string ThongBao { get; set; } = ""; public LoSanXuatDetailData Data { get; set; } = new LoSanXuatDetailData(); }
        public class LoSanXuatDetailData { public List<ChiTietLoDTO> ChiTietLos { get; set; } = new List<ChiTietLoDTO>(); }
        public class ApiResponseDTO { public bool ThanhCong { get; set; } public string ThongBao { get; set; } = ""; }

        private string _selectedMaLo = "";
        private ObservableCollection<ChiTietLoDTO> _tempChiTietLos = new ObservableCollection<ChiTietLoDTO>();

        public LoSanXuatView()
        {
            InitializeComponent();
            DgChiTietLo.ItemsSource = _tempChiTietLos;
            DpNgayMay.SelectedDate = DateTime.Now;

            this.Loaded += async (s, e) =>
            {
                await LoadDonHangChoSanXuat();
                LoadDanhSachLo();
            };
        }

        // 1. GỌI API LẤY CÁC ĐƠN HÀNG "1: ĐÃ DUYỆT" CHƯA CÓ LÔ
        private async Task LoadDonHangChoSanXuat()
        {
            try
            {
                var res = await ApiClient.Instance.GetAsync<List<DonHangChoDTO>>("dondathang-cho-san-xuat");
                if (res != null) 
                    CmbDonHangChoSX.ItemsSource = res;
            }
            catch(Exception ex) 
            {
                System.Diagnostics.Debug.WriteLine("Lỗi tải đơn chờ sản xuất: " + ex.Message);
            }
        }

        private async void LoadDanhSachLo()
        {
            try
            {
                string endpoint = "losanxuat?";
                string tuKhoa = TxtTimKiem.Text.Trim();

                if (!string.IsNullOrWhiteSpace(tuKhoa)) endpoint += $"tuKhoa={Uri.EscapeDataString(tuKhoa)}&";
                if (CmbLocTTSX.SelectedValue != null && CmbLocTTSX.SelectedValue.ToString() != "")
                    endpoint += $"trangThaiSanXuat={CmbLocTTSX.SelectedValue}&";
                if (CmbLocTTQC.SelectedValue != null && CmbLocTTQC.SelectedValue.ToString() != "")
                    endpoint += $"trangThaiKiemDinh={CmbLocTTQC.SelectedValue}&";

                var res = await ApiClient.Instance.GetAsync<LoSanXuatListResponse>(endpoint.TrimEnd('?', '&'));
                if (res != null && res.ThanhCong)
                {
                    DgLoSanXuat.ItemsSource = res.Data;
                }
            }
            catch (Exception ex) { ShowMessage("Lỗi tải danh sách Lô: " + ex.Message, true); }
        }

        private void BtnTimKiem_Click(object sender, RoutedEventArgs e) => LoadDanhSachLo();
        private void TxtTimKiem_KeyDown(object sender, KeyEventArgs e) { if (e.Key == Key.Enter) LoadDanhSachLo(); }
        private void BoLoc_SelectionChanged(object sender, SelectionChangedEventArgs e) => LoadDanhSachLo();
        private void BtnLamMoi_Click(object sender, RoutedEventArgs e)
        {
            TxtTimKiem.Clear(); CmbLocTTSX.SelectedIndex = 0; CmbLocTTQC.SelectedIndex = 0;
            LoadDanhSachLo(); LamTrongForm();
        }

        // 2. NGHIỆP VỤ CHUẨN: TỰ ĐỘNG ĐỔ SKU TỪ ĐƠN HÀNG SANG LÔ KHI CHỌN COMBOBOX
        private async void CmbDonHangChoSX_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CmbDonHangChoSX.SelectedValue is string maDonHang && string.IsNullOrEmpty(_selectedMaLo))
            {
                try
                {
                    ShowMessage("⏳ Đang tự động nạp danh sách sản phẩm từ Đơn đặt hàng...", false);
                    var resDonHang = await ApiClient.Instance.GetAsync<DonDatHangDetailResponse>($"dondathang/{maDonHang}");
                    _tempChiTietLos.Clear();

                    if (resDonHang != null && resDonHang.ThanhCong && resDonHang.Data?.ChiTiets != null)
                    {
                        string ngayMay = DpNgayMay.SelectedDate?.ToString("yyyy-MM-dd") ?? DateTime.Now.ToString("yyyy-MM-dd");
                        foreach (var item in resDonHang.Data.ChiTiets)
                        {
                            _tempChiTietLos.Add(new ChiTietLoDTO
                            {
                                MaSpct = item.MaSPCT,
                                TenSpct = item.TenSPCT,
                                SoLuongSanXuat = item.SoLuongDat, // Tự động gán SL may = SL đặt
                                NgayBatDauMay = ngayMay
                            });
                        }
                        ShowMessage($"✔ Đã tự động nạp {_tempChiTietLos.Count} SKU từ Đơn hàng {maDonHang}!", false);
                    }
                }
                catch { ShowMessage("Lỗi tải chi tiết đơn đặt hàng!", true); }
            }
        }

        // Cập nhật ngày bắt đầu may đồng loạt cho các SKU
        private void DpNgayMay_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_tempChiTietLos.Count > 0 && DpNgayMay.SelectedDate != null)
            {
                string strNgay = DpNgayMay.SelectedDate.Value.ToString("yyyy-MM-dd");
                foreach (var item in _tempChiTietLos) item.NgayBatDauMay = strNgay;
                DgChiTietLo.Items.Refresh();
            }
        }

        // 3. XEM CHI TIẾT LÔ & KHÓA NÚT THAO TÁC KHI ĐÃ CHỐT QC (3)
        private async void DgLoSanXuat_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DgLoSanXuat.SelectedItem is LoSanXuatDTO row)
            {
                _selectedMaLo = row.MaLo;
                PanelThaoTac.IsEnabled = true;

                // NGHIỆP VỤ BẢO VỆ: Nếu lô đã đạt chuẩn QC (3), KHÓA NÚT LƯU VÀ XÓA
                bool isDaChotQC = (row.TrangThaiKiemDinh == 3);
                BtnLuu.IsEnabled = !isDaChotQC;
                BtnXoaLo.IsEnabled = !isDaChotQC;
                CmbTrangThaiSX.IsEnabled = !isDaChotQC;

                if (isDaChotQC)
                    ShowMessage("🔒 Lô này đã ĐẠT CHUẨN QC (Đã chốt). Hệ thống khóa thao tác sửa/xóa để bảo vệ dữ liệu!", true);
                else if (row.TrangThaiKiemDinh == 2)
                    ShowMessage("⚠️ Lô hàng đang bị bộ phận QC đánh LỖI - CẦN SỬA LẠI!", true);
                else
                    ShowMessage($"Đang xem chi tiết Lô: {_selectedMaLo}", false);

                TxtMaLo.Text = row.MaLo;
                CmbDonHangChoSX.IsEnabled = false; // Lô đã tạo không cho phép đổi Đơn Hàng
                CmbDonHangChoSX.Text = row.MaDonHang;
                TxtTrangThaiQC.Text = row.TTKiemDinhText;
                CmbTrangThaiSX.SelectedValue = row.TrangThaiSanXuat.ToString();

                var resDetail = await ApiClient.Instance.GetAsync<LoSanXuatDetailResponse>($"losanxuat/{_selectedMaLo}");
                _tempChiTietLos.Clear();

                if (resDetail != null && resDetail.ThanhCong && resDetail.Data?.ChiTietLos != null)
                {
                    foreach (var item in resDetail.Data.ChiTietLos) _tempChiTietLos.Add(item);
                }
            }
        }

        private async void BtnThemMoi_Click(object sender, RoutedEventArgs e)
        {
            LamTrongForm();
            await LoadDonHangChoSanXuat(); // Tải lại danh sách đơn chờ sản xuất mới nhất
        }

        private void LamTrongForm()
        {
            DgLoSanXuat.SelectedItem = null;
            _selectedMaLo = "";
            TxtMaLo.Text = "--- Tự động tạo ---";
            CmbDonHangChoSX.IsEnabled = true;
            CmbDonHangChoSX.SelectedIndex = -1;
            CmbTrangThaiSX.IsEnabled = true;
            CmbTrangThaiSX.SelectedIndex = 1; // Mặc định khi tạo lô mới là: Đang sản xuất (Tag=1)
            TxtTrangThaiQC.Text = "Chưa kiểm định";

            _tempChiTietLos.Clear();
            BtnLuu.IsEnabled = true;
            PanelThaoTac.IsEnabled = false;
            ShowMessage("Hãy chọn một Đơn đặt hàng từ danh sách trên để hệ thống tự động nạp SKU.", false);
        }

        // 4. LƯU DỮ LIỆU (TẠO LÔ MỚI HOẶC CẬP NHẬT TIẾN ĐỘ)
        private async void BtnLuu_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                BtnLuu.IsEnabled = false; BtnLuu.Content = "⏳ Đang xử lý...";

                if (string.IsNullOrEmpty(_selectedMaLo))
                {
                    // TẠO MỚI (POST)
                    if (CmbDonHangChoSX.SelectedValue == null) { ShowMessage("Vui lòng chọn Đơn Hàng!", true); return; }
                    if (_tempChiTietLos.Count == 0) { ShowMessage("Đơn hàng này chưa có SKU hoặc lỗi tải chi tiết!", true); return; }

                    var reqCreate = new
                    {
                        MaDonHang = CmbDonHangChoSX.SelectedValue.ToString(),
                        NguoiTaoLoId = PhienLamViec.TenDangNhap,
                        TrangThaiSanXuat = 1, // Mặc định là Đang sản xuất
                        ChiTietLos = _tempChiTietLos.Select(x => new
                        {
                            MaSPCT = x.MaSpct,
                            SoLuongSanXuat = x.SoLuongSanXuat,
                            NgayBatDauMay = x.NgayBatDauMay
                        }).ToList()
                    };

                    var res = await ApiClient.Instance.PostAsync<object, ApiResponseDTO>("losanxuat", reqCreate);
                    if (res != null && res.ThanhCong)
                    {
                        ShowMessage("✔ " + res.ThongBao, false);
                        LoadDanhSachLo(); LamTrongForm();
                    }
                    else ShowMessage(res?.ThongBao ?? "Lỗi tạo Lô sản xuất!", true);
                }
                else
                {
                    // CẬP NHẬT TRẠNG THÁI SẢN XUẤT (PUT)
                    byte ttSX = 1;
                    if (CmbTrangThaiSX.SelectedValue != null && byte.TryParse(CmbTrangThaiSX.SelectedValue.ToString(), out byte t)) ttSX = t;

                    var reqUpdate = new { TrangThaiSanXuat = ttSX };
                    var res = await ApiClient.Instance.PutAsync<object, ApiResponseDTO>($"losanxuat/{_selectedMaLo}/trang-thai-san-xuat", reqUpdate);

                    if (res != null && res.ThanhCong)
                    {
                        ShowMessage("✔ " + res.ThongBao, false);
                        LoadDanhSachLo();
                    }
                    else ShowMessage(res?.ThongBao ?? "Lỗi cập nhật tiến độ sản xuất!", true);
                }
            }
            catch (Exception ex) { ShowMessage("Lỗi kết nối: " + ex.Message, true); }
            finally { BtnLuu.IsEnabled = true; BtnLuu.Content = "💾 Lưu Dữ Liệu"; }
        }

        // 5. XÓA LÔ SẢN XUẤT
        private async void BtnXoaLo_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_selectedMaLo)) return;
            if (MessageBox.Show($"Xóa vĩnh viễn Lô {_selectedMaLo}? Lưu ý: Đơn đặt hàng tương ứng sẽ được trả về trạng thái Đã duyệt!", "Cảnh báo", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                var success = await ApiClient.Instance.DeleteAsync($"losanxuat/{_selectedMaLo}");
                if (success) { ShowMessage("✔ Đã xóa lô thành công!", false); LoadDanhSachLo(); LamTrongForm(); }
            }
        }

        private void ShowMessage(string msg, bool isError)
        {
            TxtThongBao.Text = msg;
            TxtThongBao.Foreground = isError ? Brushes.Red : Brushes.Green;
        }
    }
}