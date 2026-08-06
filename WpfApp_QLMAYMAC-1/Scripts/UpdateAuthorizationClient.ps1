# =============================================================================
# Script phân quyền chi tiết cho tầng GIAO DIỆN CLIENT (WPF Views)
# Chạy trong PowerShell từ thư mục gốc WpfApp_QLMAYMAC-1
#
# NGUYÊN TẮC:
#   1. Backend KHÔNG phân quyền - toàn bộ kiểm soát nằm ở Frontend (WPF).
#   2. CHỈ DISABLE (IsEnabled = false), TUYỆT ĐỐI KHÔNG ẨN (không dùng Visibility.Collapsed).
#      => Người dùng vẫn thấy đầy đủ chức năng của hệ thống, chỉ không thao tác được.
#   3. Phân quyền tới từng: Giao diện (View) -> Chức năng -> Nút bấm -> Ô nhập liệu.
#   4. Vai trò lấy từ WpfApp_QLMAYMAC_1.Services.PhienLamViec.VaiTro (dạng "Bộ phận - Chức vụ").
# =============================================================================

Write-Host "=== PHÂN QUYỀN CHI TIẾT TẦNG GIAO DIỆN CLIENT (CHỈ DISABLE, KHÔNG ẨN) ===" -ForegroundColor Green

# -----------------------------------------------------------------------------
# 1. ĐỊNH NGHĨA VAI TRÒ (khớp chuỗi PhienLamViec.VaiTro)
# -----------------------------------------------------------------------------
$ADMIN        = 'Admin - Admin'
$SAN_XUAT     = 'Sản xuất - Quản lý'
$KIEM_DINH    = 'Kiểm định Chất lượng - Quản lý'
$KHO          = 'Kho - Quản lý'
$BAN_HANG     = 'Bán hàng - Quản lý'
$GIAO_HANG_QL = 'Giao hàng - Quản lý'
$GIAO_HANG_NV = 'Giao hàng - Nhân viên'

# -----------------------------------------------------------------------------
# 2. TỔ HỢP QUYỀN (XEM_GRID = THẤY MENU)
# -----------------------------------------------------------------------------
$ADMIN_ONLY      = "$ADMIN"
$XEM_SANPHAM     = "$ADMIN, $SAN_XUAT, $KIEM_DINH, $BAN_HANG"
$XEM_LO_SANXUAT  = "$ADMIN, $SAN_XUAT, $KHO"
$XEM_KHO         = "$ADMIN, $KIEM_DINH, $KHO, $BAN_HANG"
$XEM_PHIEU       = "$ADMIN, $KHO, $GIAO_HANG_QL"
$XEM_KHACHHANG   = "$ADMIN, $BAN_HANG, $GIAO_HANG_QL"
$SUA_KHACHHANG   = "$ADMIN, $BAN_HANG"
$XEM_DONHANG     = "$ADMIN, $BAN_HANG, $KHO, $GIAO_HANG_QL"
$SUA_DONHANG     = "$ADMIN, $BAN_HANG"
$XEM_GIAOHANG    = "$ADMIN, $BAN_HANG, $GIAO_HANG_QL, $GIAO_HANG_NV"
$TATCA           = "$ADMIN, $SAN_XUAT, $KIEM_DINH, $KHO, $BAN_HANG, $GIAO_HANG_QL, $GIAO_HANG_NV"

Write-Host "`n[OK] Đã định nghĩa vai trò và tổ hợp quyền" -ForegroundColor Cyan

#DỰA VÀO 2.TỔ HỢP QUYỀN để ẩn/hiện item trên menu luôn

# -----------------------------------------------------------------------------
# 3. BẢNG PHÂN QUYỀN CHI TIẾT: VIEW -> CONTROL -> VAI TRÒ ĐƯỢC PHÉP
#    Loai: 'View'   = màn hình (không có quyền -> disable RootPanel, KHÔNG ẩn)
#          'Nut'    = Button
#          'Input'  = TextBox / ComboBox / DatePicker
#          'Panel'  = Border / StackPanel / Grid chứa nhóm control
#          'Grid'   = DataGrid (dữ liệu chỉ đọc)
# -----------------------------------------------------------------------------
$phanQuyen = @(

    # ------------------------- DANH MỤC MÀU SẮC -------------------------
    @{View="MauSacView";  Control="RootPanel";   Loai="View";  Quyen=$ADMIN_ONLY; MoTa="Mở màn hình Màu sắc"},
    @{View="MauSacView";  Control="TxtTimKiem";  Loai="Input"; Quyen=$ADMIN_ONLY; MoTa="Ô tìm kiếm"},
    @{View="MauSacView";  Control="TxtTenMau";   Loai="Input"; Quyen=$ADMIN_ONLY; MoTa="Nhập tên màu"},
    @{View="MauSacView";  Control="BtnThemMoi";  Loai="Nut";   Quyen=$ADMIN_ONLY; MoTa="Thêm màu mới"},
    @{View="MauSacView";  Control="BtnLuu";      Loai="Nut";   Quyen=$ADMIN_ONLY; MoTa="Lưu màu"},

    # ------------------------- DANH MỤC KÍCH THƯỚC -------------------------
    @{View="KichThuocView"; Control="RootPanel";       Loai="View";  Quyen=$ADMIN_ONLY; MoTa="Mở màn hình Kích thước"},
    @{View="KichThuocView"; Control="TxtTimKiem";      Loai="Input"; Quyen=$ADMIN_ONLY; MoTa="Ô tìm kiếm"},
    @{View="KichThuocView"; Control="TxtTenKichThuoc"; Loai="Input"; Quyen=$ADMIN_ONLY; MoTa="Nhập tên kích thước"},
    @{View="KichThuocView"; Control="BtnThemMoi";      Loai="Nut";   Quyen=$ADMIN_ONLY; MoTa="Thêm kích thước"},
    @{View="KichThuocView"; Control="BtnLuu";          Loai="Nut";   Quyen=$ADMIN_ONLY; MoTa="Lưu kích thước"},

    # ------------------------- DANH MỤC LOẠI SẢN PHẨM -------------------------
    @{View="LoaiSanPhamView"; Control="RootPanel";  Loai="View";  Quyen=$ADMIN_ONLY; MoTa="Mở màn hình Loại sản phẩm"},
    @{View="LoaiSanPhamView"; Control="TxtTenLoai"; Loai="Input"; Quyen=$ADMIN_ONLY; MoTa="Nhập tên loại"},
    @{View="LoaiSanPhamView"; Control="BtnThemMoi"; Loai="Nut";   Quyen=$ADMIN_ONLY; MoTa="Thêm loại sản phẩm"},
    @{View="LoaiSanPhamView"; Control="BtnLuu";     Loai="Nut";   Quyen=$ADMIN_ONLY; MoTa="Lưu loại sản phẩm"},

    # ------------------------- SẢN PHẨM -------------------------
    @{View="SanPhamView"; Control="RootPanel";  Loai="View";  Quyen=$XEM_SANPHAM; MoTa="Mở màn hình Sản phẩm"},
    @{View="SanPhamView"; Control="DgSanPham";  Loai="Grid";  Quyen=$XEM_SANPHAM; MoTa="Xem danh sách sản phẩm"},
    @{View="SanPhamView"; Control="TxtTimKiem"; Loai="Input"; Quyen=$XEM_SANPHAM; MoTa="Ô tìm kiếm"},
    @{View="SanPhamView"; Control="BtnTimKiem"; Loai="Nut";   Quyen=$XEM_SANPHAM; MoTa="Nút tìm"},
    @{View="SanPhamView"; Control="BtnLamMoi";  Loai="Nut";   Quyen=$XEM_SANPHAM; MoTa="Nút làm mới"},
    @{View="SanPhamView"; Control="PanelForm";  Loai="Panel"; Quyen=$ADMIN_ONLY;  MoTa="Toàn bộ form nhập sản phẩm"},
    @{View="SanPhamView"; Control="TxtTenSp";   Loai="Input"; Quyen=$ADMIN_ONLY;  MoTa="Nhập tên sản phẩm"},
    @{View="SanPhamView"; Control="CmbLoaiSp";  Loai="Input"; Quyen=$ADMIN_ONLY;  MoTa="Chọn loại sản phẩm"},
    @{View="SanPhamView"; Control="BtnThemMoi"; Loai="Nut";   Quyen=$ADMIN_ONLY;  MoTa="Thêm sản phẩm"},
    @{View="SanPhamView"; Control="BtnLuu";     Loai="Nut";   Quyen=$ADMIN_ONLY;  MoTa="Lưu sản phẩm"},

    # ------------------------- SẢN PHẨM CHI TIẾT (SKU) -------------------------
    @{View="SanPhamChiTietView"; Control="RootPanel";   Loai="View";  Quyen=$XEM_SANPHAM; MoTa="Mở màn hình SKU"},
    @{View="SanPhamChiTietView"; Control="DgSpct";      Loai="Grid";  Quyen=$XEM_SANPHAM; MoTa="Xem danh sách SKU"},
    @{View="SanPhamChiTietView"; Control="PanelForm";   Loai="Panel"; Quyen=$ADMIN_ONLY;  MoTa="Toàn bộ form nhập SKU"},
    @{View="SanPhamChiTietView"; Control="CmbSanPham";  Loai="Input"; Quyen=$ADMIN_ONLY;  MoTa="Chọn sản phẩm gốc"},
    @{View="SanPhamChiTietView"; Control="CmbMauSac";   Loai="Input"; Quyen=$ADMIN_ONLY;  MoTa="Chọn màu"},
    @{View="SanPhamChiTietView"; Control="CmbKichThuoc";Loai="Input"; Quyen=$ADMIN_ONLY;  MoTa="Chọn kích thước"},
    @{View="SanPhamChiTietView"; Control="BtnThemMoi";  Loai="Nut";   Quyen=$ADMIN_ONLY;  MoTa="Thêm SKU"},
    @{View="SanPhamChiTietView"; Control="BtnLuu";      Loai="Nut";   Quyen=$ADMIN_ONLY;  MoTa="Lưu SKU"},
    @{View="SanPhamChiTietView"; Control="BtnXoa";      Loai="Nut";   Quyen=$ADMIN_ONLY;  MoTa="Xóa SKU"},

    # ------------------------- LÔ SẢN XUẤT -------------------------
    @{View="LoSanXuatView"; Control="RootPanel";      Loai="View";  Quyen=$XEM_LO_SANXUAT;     MoTa="Mở màn hình Lô sản xuất"},
    @{View="LoSanXuatView"; Control="DgLoSanXuat";    Loai="Grid";  Quyen=$XEM_LO_SANXUAT;     MoTa="Xem danh sách lô"},
    @{View="LoSanXuatView"; Control="DgChiTietLo";    Loai="Grid";  Quyen=$XEM_LO_SANXUAT;     MoTa="Xem SKU trong lô"},
    @{View="LoSanXuatView"; Control="TxtTimKiem";     Loai="Input"; Quyen=$XEM_LO_SANXUAT;     MoTa="Tìm kiếm lô"},
    @{View="LoSanXuatView"; Control="CmbLocTTSX";     Loai="Input"; Quyen=$XEM_LO_SANXUAT;     MoTa="Lọc theo tiến độ SX"},
    @{View="LoSanXuatView"; Control="CmbLocTTQC";     Loai="Input"; Quyen=$XEM_LO_SANXUAT;     MoTa="Lọc theo kiểm định"},
    @{View="LoSanXuatView"; Control="CmbDonHang";     Loai="Input"; Quyen=$ADMIN_ONLY;         MoTa="Chọn đơn hàng để tạo lô"},
    @{View="LoSanXuatView"; Control="CmbTrangThaiSX"; Loai="Input"; Quyen="$ADMIN, $SAN_XUAT"; MoTa="Cập nhật Tiến độ sản xuất"},
    @{View="LoSanXuatView"; Control="BtnThemMoi";     Loai="Nut";   Quyen=$ADMIN_ONLY;         MoTa="Tạo lô mới"},
    @{View="LoSanXuatView"; Control="BtnLuu";         Loai="Nut";   Quyen="$ADMIN, $SAN_XUAT"; MoTa="Lưu lô / tiến độ SX"},
    @{View="LoSanXuatView"; Control="PanelThaoTac";   Loai="Panel"; Quyen=$ADMIN_ONLY;         MoTa="Khu thao tác Admin (luôn hiện)"},
    @{View="LoSanXuatView"; Control="BtnXoaLo";       Loai="Nut";   Quyen=$ADMIN_ONLY;         MoTa="Xóa lô sản xuất"},

    # ------------------------- KHO / KIỂM ĐỊNH -------------------------
    @{View="KhoView"; Control="RootPanel";       Loai="View";  Quyen=$XEM_KHO;             MoTa="Mở màn hình Kho"},
    @{View="KhoView"; Control="DgDanhSachLo";    Loai="Grid";  Quyen=$XEM_KHO;             MoTa="Xem danh sách lô trong kho"},
    @{View="KhoView"; Control="DgChiTietKho";    Loai="Grid";  Quyen=$XEM_KHO;             MoTa="Xem chi tiết SKU trên kệ"},
    @{View="KhoView"; Control="TxtTimKiem";      Loai="Input"; Quyen=$XEM_KHO;             MoTa="Tìm kiếm kho"},
    @{View="KhoView"; Control="TxtNhapQcDat";    Loai="Input"; Quyen="$ADMIN, $KIEM_DINH"; MoTa="Nhập SL QC đạt"},
    @{View="KhoView"; Control="TxtNhapQcLoi";    Loai="Input"; Quyen="$ADMIN, $KIEM_DINH"; MoTa="Nhập SL QC lỗi"},
    @{View="KhoView"; Control="CmbTrangThaiQC";  Loai="Input"; Quyen="$ADMIN, $KIEM_DINH"; MoTa="Trạng thái kiểm định (hệ thống tự tính)"},
    @{View="KhoView"; Control="BtnLuuQC";        Loai="Nut";   Quyen="$ADMIN, $KIEM_DINH"; MoTa="Lưu đánh giá QC"},
    @{View="KhoView"; Control="PanelChotLo";     Loai="Panel"; Quyen=$ADMIN_ONLY;          MoTa="Khu chốt lô (luôn hiện, disable nếu không phải Admin)"},
    @{View="KhoView"; Control="BtnChotLo";       Loai="Nut";   Quyen=$ADMIN_ONLY;          MoTa="Chốt lô sản xuất"},
    @{View="KhoView"; Control="CmbTrangThaiKho"; Loai="Input"; Quyen="$ADMIN, $KHO";       MoTa="Đổi trạng thái kho của lô"},

    # ------------------------- PHIẾU NHẬP KHO -------------------------
    @{View="PhieuNhapView"; Control="RootPanel";      Loai="View";  Quyen=$XEM_PHIEU;     MoTa="Mở màn hình Phiếu nhập"},
    @{View="PhieuNhapView"; Control="DgPhieuNhap";    Loai="Grid";  Quyen=$XEM_PHIEU;     MoTa="Xem danh sách phiếu nhập"},
    @{View="PhieuNhapView"; Control="DgChiTietPhieu"; Loai="Grid";  Quyen=$XEM_PHIEU;     MoTa="Xem chi tiết phiếu"},
    @{View="PhieuNhapView"; Control="DpTuNgay";       Loai="Input"; Quyen=$XEM_PHIEU;     MoTa="Lọc từ ngày"},
    @{View="PhieuNhapView"; Control="DpDenNgay";      Loai="Input"; Quyen=$XEM_PHIEU;     MoTa="Lọc đến ngày"},
    @{View="PhieuNhapView"; Control="CmbLoaiNhan";    Loai="Input"; Quyen="$ADMIN, $KHO"; MoTa="Chọn loại nhãn nhập"},
    @{View="PhieuNhapView"; Control="CmbMaLo";        Loai="Input"; Quyen="$ADMIN, $KHO"; MoTa="Chọn lô nhập"},
    @{View="PhieuNhapView"; Control="CmbPhieuGiao";   Loai="Input"; Quyen="$ADMIN, $KHO"; MoTa="Chọn phiếu giao hoàn trả"},
    @{View="PhieuNhapView"; Control="CmbChonSPCT";    Loai="Input"; Quyen="$ADMIN, $KHO"; MoTa="Chọn SKU nhập"},
    @{View="PhieuNhapView"; Control="TxtSoLuong";     Loai="Input"; Quyen="$ADMIN, $KHO"; MoTa="Nhập số lượng"},
    @{View="PhieuNhapView"; Control="TxtGhiChu";      Loai="Input"; Quyen="$ADMIN, $KHO"; MoTa="Nhập ghi chú"},
    @{View="PhieuNhapView"; Control="BtnThemChiTiet"; Loai="Nut";   Quyen="$ADMIN, $KHO"; MoTa="Thêm chi tiết vào phiếu"},
    @{View="PhieuNhapView"; Control="BtnXoaChiTiet";  Loai="Nut";   Quyen="$ADMIN, $KHO"; MoTa="Xóa SKU khỏi phiếu (nút trên dòng)"},
    @{View="PhieuNhapView"; Control="BtnLuu";         Loai="Nut";   Quyen="$ADMIN, $KHO"; MoTa="Tạo phiếu nhập kho"},

    # ------------------------- PHIẾU XUẤT KHO -------------------------
    @{View="PhieuXuatView"; Control="RootPanel";      Loai="View";  Quyen=$XEM_PHIEU;     MoTa="Mở màn hình Phiếu xuất"},
    @{View="PhieuXuatView"; Control="DgPhieuXuat";    Loai="Grid";  Quyen=$XEM_PHIEU;     MoTa="Xem danh sách phiếu xuất"},
    @{View="PhieuXuatView"; Control="DgChiTietPhieu"; Loai="Grid";  Quyen=$XEM_PHIEU;     MoTa="Xem chi tiết phiếu"},
    @{View="PhieuXuatView"; Control="DpTuNgay";       Loai="Input"; Quyen=$XEM_PHIEU;     MoTa="Lọc từ ngày"},
    @{View="PhieuXuatView"; Control="DpDenNgay";      Loai="Input"; Quyen=$XEM_PHIEU;     MoTa="Lọc đến ngày"},
    @{View="PhieuXuatView"; Control="CmbLoaiNhan";    Loai="Input"; Quyen="$ADMIN, $KHO"; MoTa="Chọn loại nhãn xuất"},
    @{View="PhieuXuatView"; Control="CmbMaLo";        Loai="Input"; Quyen="$ADMIN, $KHO"; MoTa="Chọn lô xuất"},
    @{View="PhieuXuatView"; Control="CmbChonSPCT";    Loai="Input"; Quyen="$ADMIN, $KHO"; MoTa="Chọn SKU xuất"},
    @{View="PhieuXuatView"; Control="TxtSoLuong";     Loai="Input"; Quyen="$ADMIN, $KHO"; MoTa="Nhập số lượng xuất"},
    @{View="PhieuXuatView"; Control="TxtGhiChu";      Loai="Input"; Quyen="$ADMIN, $KHO"; MoTa="Nhập ghi chú"},
    @{View="PhieuXuatView"; Control="BtnThemChiTiet"; Loai="Nut";   Quyen="$ADMIN, $KHO"; MoTa="Thêm chi tiết vào phiếu"},
    @{View="PhieuXuatView"; Control="BtnXoaChiTiet";  Loai="Nut";   Quyen="$ADMIN, $KHO"; MoTa="Xóa SKU khỏi phiếu"},
    @{View="PhieuXuatView"; Control="BtnLuu";         Loai="Nut";   Quyen="$ADMIN, $KHO"; MoTa="Tạo phiếu xuất kho"},
    @{View="PhieuXuatView"; Control="PanelThaoTac";   Loai="Panel"; Quyen="$ADMIN, $KHO"; MoTa="Khu thao tác quản lý (luôn hiện)"},
    @{View="PhieuXuatView"; Control="BtnHuyPhieu";    Loai="Nut";   Quyen="$ADMIN, $KHO"; MoTa="Hủy phiếu xuất (hoàn tồn kho)"},

    # ------------------------- KHÁCH HÀNG -------------------------
    @{View="KhachHangView"; Control="RootPanel";   Loai="View";  Quyen=$XEM_KHACHHANG; MoTa="Mở màn hình Khách hàng"},
    @{View="KhachHangView"; Control="DgKhachHang"; Loai="Grid";  Quyen=$XEM_KHACHHANG; MoTa="Xem danh sách khách hàng"},
    @{View="KhachHangView"; Control="TxtTimKiem";  Loai="Input"; Quyen=$XEM_KHACHHANG; MoTa="Tìm kiếm khách hàng"},
    @{View="KhachHangView"; Control="PanelForm";   Loai="Panel"; Quyen=$SUA_KHACHHANG; MoTa="Toàn bộ form khách hàng"},
    @{View="KhachHangView"; Control="TxtTenKh";    Loai="Input"; Quyen=$SUA_KHACHHANG; MoTa="Nhập tên khách hàng"},
    @{View="KhachHangView"; Control="TxtMaSoThue"; Loai="Input"; Quyen=$SUA_KHACHHANG; MoTa="Nhập mã số thuế"},
    @{View="KhachHangView"; Control="BtnThemMoi";  Loai="Nut";   Quyen=$SUA_KHACHHANG; MoTa="Thêm khách hàng"},
    @{View="KhachHangView"; Control="BtnLuu";      Loai="Nut";   Quyen=$SUA_KHACHHANG; MoTa="Lưu khách hàng"},
    @{View="KhachHangView"; Control="BtnXoa";      Loai="Nut";   Quyen=$SUA_KHACHHANG; MoTa="Xóa khách hàng"},

    # ------------------------- NGƯỜI ĐẠI DIỆN -------------------------
    @{View="NguoiDaiDienView"; Control="RootPanel";      Loai="View";  Quyen=$XEM_KHACHHANG; MoTa="Mở màn hình Người đại diện"},
    @{View="NguoiDaiDienView"; Control="DgNguoiDaiDien"; Loai="Grid";  Quyen=$XEM_KHACHHANG; MoTa="Xem danh sách"},
    @{View="NguoiDaiDienView"; Control="PanelForm";      Loai="Panel"; Quyen=$SUA_KHACHHANG; MoTa="Toàn bộ form"},
    @{View="NguoiDaiDienView"; Control="BtnThemMoi";     Loai="Nut";   Quyen=$SUA_KHACHHANG; MoTa="Thêm người đại diện"},
    @{View="NguoiDaiDienView"; Control="BtnLuu";         Loai="Nut";   Quyen=$SUA_KHACHHANG; MoTa="Lưu"},
    @{View="NguoiDaiDienView"; Control="BtnXoa";         Loai="Nut";   Quyen=$SUA_KHACHHANG; MoTa="Xóa"},

    # ------------------------- SỐ ĐIỆN THOẠI DOANH NGHIỆP -------------------------
    @{View="SDTcuaDoanhNghiepView"; Control="RootPanel";     Loai="View";  Quyen=$XEM_KHACHHANG; MoTa="Mở màn hình SĐT"},
    @{View="SDTcuaDoanhNghiepView"; Control="DgSoDienThoai"; Loai="Grid";  Quyen=$XEM_KHACHHANG; MoTa="Xem danh sách SĐT"},
    @{View="SDTcuaDoanhNghiepView"; Control="PanelForm";     Loai="Panel"; Quyen=$SUA_KHACHHANG; MoTa="Toàn bộ form"},
    @{View="SDTcuaDoanhNghiepView"; Control="BtnThemMoi";    Loai="Nut";   Quyen=$SUA_KHACHHANG; MoTa="Thêm SĐT"},
    @{View="SDTcuaDoanhNghiepView"; Control="BtnLuu";        Loai="Nut";   Quyen=$SUA_KHACHHANG; MoTa="Lưu"},
    @{View="SDTcuaDoanhNghiepView"; Control="BtnXoa";        Loai="Nut";   Quyen=$SUA_KHACHHANG; MoTa="Xóa"},

    # ------------------------- ĐỊA CHỈ DOANH NGHIỆP -------------------------
    @{View="DiaChicuaDoanhNghiepView"; Control="RootPanel";  Loai="View";  Quyen=$XEM_KHACHHANG; MoTa="Mở màn hình Địa chỉ"},
    @{View="DiaChicuaDoanhNghiepView"; Control="DgDiaChi";   Loai="Grid";  Quyen=$XEM_KHACHHANG; MoTa="Xem danh sách địa chỉ"},
    @{View="DiaChicuaDoanhNghiepView"; Control="PanelForm";  Loai="Panel"; Quyen=$SUA_KHACHHANG; MoTa="Toàn bộ form"},
    @{View="DiaChicuaDoanhNghiepView"; Control="BtnThemMoi"; Loai="Nut";   Quyen=$SUA_KHACHHANG; MoTa="Thêm địa chỉ"},
    @{View="DiaChicuaDoanhNghiepView"; Control="BtnLuu";     Loai="Nut";   Quyen=$SUA_KHACHHANG; MoTa="Lưu"},
    @{View="DiaChicuaDoanhNghiepView"; Control="BtnXoa";     Loai="Nut";   Quyen=$SUA_KHACHHANG; MoTa="Xóa"},

    # ------------------------- ĐƠN ĐẶT HÀNG -------------------------
    @{View="DonDatHangView"; Control="RootPanel";        Loai="View";  Quyen=$XEM_DONHANG; MoTa="Mở màn hình Đơn đặt hàng"},
    @{View="DonDatHangView"; Control="DgDonHang";        Loai="Grid";  Quyen=$XEM_DONHANG; MoTa="Xem danh sách đơn"},
    @{View="DonDatHangView"; Control="DgChiTietDon";     Loai="Grid";  Quyen=$XEM_DONHANG; MoTa="Xem chi tiết đơn"},
    @{View="DonDatHangView"; Control="TxtTimKiem";       Loai="Input"; Quyen=$XEM_DONHANG; MoTa="Tìm kiếm đơn"},
    @{View="DonDatHangView"; Control="CmbLocTrangThai";  Loai="Input"; Quyen=$XEM_DONHANG; MoTa="Lọc theo trạng thái"},
    @{View="DonDatHangView"; Control="CmbKhachHang";     Loai="Input"; Quyen=$SUA_DONHANG; MoTa="Chọn khách hàng"},
    @{View="DonDatHangView"; Control="DpNgayHenGiao";    Loai="Input"; Quyen=$SUA_DONHANG; MoTa="Chọn ngày hẹn giao"},
    @{View="DonDatHangView"; Control="CmbNguoiDaiDien";  Loai="Input"; Quyen=$SUA_DONHANG; MoTa="Chọn người nhận hàng"},
    @{View="DonDatHangView"; Control="CmbSoDienThoai";   Loai="Input"; Quyen=$SUA_DONHANG; MoTa="Chọn số điện thoại"},
    @{View="DonDatHangView"; Control="PanelThemSanPham"; Loai="Panel"; Quyen=$SUA_DONHANG; MoTa="Khu chọn sản phẩm đặt hàng"},
    @{View="DonDatHangView"; Control="CmbChonLoaiSP";    Loai="Input"; Quyen=$SUA_DONHANG; MoTa="Chọn loại sản phẩm"},
    @{View="DonDatHangView"; Control="CmbChonSanPham";   Loai="Input"; Quyen=$SUA_DONHANG; MoTa="Chọn sản phẩm gốc"},
    @{View="DonDatHangView"; Control="CmbChonSPCT";      Loai="Input"; Quyen=$SUA_DONHANG; MoTa="Chọn biến thể SKU"},
    @{View="DonDatHangView"; Control="TxtSoLuongDat";    Loai="Input"; Quyen=$SUA_DONHANG; MoTa="Nhập số lượng đặt"},
    @{View="DonDatHangView"; Control="BtnThemSPVaoDon";  Loai="Nut";   Quyen=$SUA_DONHANG; MoTa="Thêm SKU vào đơn"},
    @{View="DonDatHangView"; Control="BtnXoaChiTiet";    Loai="Nut";   Quyen=$SUA_DONHANG; MoTa="Xóa SKU khỏi đơn"},
    @{View="DonDatHangView"; Control="BtnThemMoi";       Loai="Nut";   Quyen=$SUA_DONHANG; MoTa="Tạo đơn mới"},
    @{View="DonDatHangView"; Control="BtnLuu";           Loai="Nut";   Quyen=$SUA_DONHANG; MoTa="Lưu đơn hàng"},
    @{View="DonDatHangView"; Control="PanelThaoTac";     Loai="Panel"; Quyen=$SUA_DONHANG; MoTa="Khu thao tác quản lý (luôn hiện)"},
    @{View="DonDatHangView"; Control="BtnDuyetDon";      Loai="Nut";   Quyen=$ADMIN_ONLY; MoTa="Duyệt đơn hàng"},
    @{View="DonDatHangView"; Control="BtnHuyDon";        Loai="Nut";   Quyen=$SUA_DONHANG; MoTa="Hủy đơn hàng"},

    # ------------------------- GIAO HÀNG -------------------------
    @{View="GiaoHangView"; Control="RootPanel";           Loai="View";  Quyen=$XEM_GIAOHANG;           MoTa="Mở màn hình Giao hàng"},
    @{View="GiaoHangView"; Control="DgGiaoHang";          Loai="Grid";  Quyen=$XEM_GIAOHANG;           MoTa="Xem danh sách phiếu giao"},
    @{View="GiaoHangView"; Control="DgChiTietPhieu";      Loai="Grid";  Quyen=$XEM_GIAOHANG;           MoTa="Xem chi tiết SKU phiếu giao"},
    @{View="GiaoHangView"; Control="TxtTimKiem";          Loai="Input"; Quyen=$XEM_GIAOHANG;           MoTa="Tìm kiếm phiếu giao"},
    @{View="GiaoHangView"; Control="CmbLocTrangThai";     Loai="Input"; Quyen=$XEM_GIAOHANG;           MoTa="Lọc theo trạng thái giao"},
    @{View="GiaoHangView"; Control="CmbPhieuXuat";        Loai="Input"; Quyen="$ADMIN, $GIAO_HANG_QL"; MoTa="Chọn phiếu xuất kho khả dụng"},
    @{View="GiaoHangView"; Control="CmbTaiXe";            Loai="Input"; Quyen="$ADMIN, $GIAO_HANG_QL"; MoTa="Phân công tài xế"},
    @{View="GiaoHangView"; Control="CmbNguoiDaiDien";     Loai="Input"; Quyen="$ADMIN, $GIAO_HANG_QL"; MoTa="Chọn người nhận hàng"},
    @{View="GiaoHangView"; Control="CmbSoDienThoai";      Loai="Input"; Quyen="$ADMIN, $GIAO_HANG_QL"; MoTa="Chọn số điện thoại"},
    @{View="GiaoHangView"; Control="CmbDiaChiGiao";       Loai="Input"; Quyen="$ADMIN, $GIAO_HANG_QL"; MoTa="Chọn địa chỉ giao"},
    @{View="GiaoHangView"; Control="BtnLuuPhieuGiao";     Loai="Nut";   Quyen="$ADMIN, $GIAO_HANG_QL"; MoTa="Lưu phiếu giao hàng"},
    @{View="GiaoHangView"; Control="PanelTienDo";         Loai="Panel"; Quyen="$ADMIN, $GIAO_HANG_QL, $GIAO_HANG_NV"; MoTa="Khu cập nhật tiến độ (luôn hiện)"},
    @{View="GiaoHangView"; Control="CmbCapNhatTrangThai"; Loai="Input"; Quyen="$ADMIN, $GIAO_HANG_QL, $GIAO_HANG_NV"; MoTa="Chọn trạng thái giao mới"},
    @{View="GiaoHangView"; Control="TxtGhiChuTienDo";     Loai="Input"; Quyen="$ADMIN, $GIAO_HANG_QL, $GIAO_HANG_NV"; MoTa="Ghi chú tiến độ"},
    @{View="GiaoHangView"; Control="BtnCapNhatTienDo";    Loai="Nut";   Quyen="$ADMIN, $GIAO_HANG_QL, $GIAO_HANG_NV"; MoTa="Xác nhận cập nhật tiến độ"},

    # ------------------------- NHÂN VIÊN -------------------------
    @{View="NhanVienView"; Control="RootPanel";  Loai="View";  Quyen=$ADMIN_ONLY; MoTa="Mở màn hình Nhân viên"},
    @{View="NhanVienView"; Control="DgNhanVien"; Loai="Grid";  Quyen=$ADMIN_ONLY; MoTa="Xem danh sách nhân viên"},
    @{View="NhanVienView"; Control="PanelForm";  Loai="Panel"; Quyen=$ADMIN_ONLY; MoTa="Toàn bộ form nhân viên"},
    @{View="NhanVienView"; Control="BtnThemMoi"; Loai="Nut";   Quyen=$ADMIN_ONLY; MoTa="Thêm nhân viên"},
    @{View="NhanVienView"; Control="BtnLuu";     Loai="Nut";   Quyen=$ADMIN_ONLY; MoTa="Lưu nhân viên"},
    @{View="NhanVienView"; Control="BtnXoa";     Loai="Nut";   Quyen=$ADMIN_ONLY; MoTa="Xóa nhân viên"},

    # ------------------------- TÀI KHOẢN CÁ NHÂN (mọi vai trò) -------------------------
    @{View="ThongTinCaNhanView"; Control="RootPanel";     Loai="View"; Quyen=$TATCA; MoTa="Xem thông tin cá nhân"},
    @{View="DoiMatKhauView";     Control="RootPanel";     Loai="View"; Quyen=$TATCA; MoTa="Đổi mật khẩu"},
    @{View="DoiMatKhauView";     Control="BtnDoiMatKhau"; Loai="Nut";  Quyen=$TATCA; MoTa="Xác nhận đổi mật khẩu"}
)

# -----------------------------------------------------------------------------
# 4. IN BẢNG PHÂN QUYỀN THEO TỪNG VIEW
# -----------------------------------------------------------------------------
Write-Host "`n>>> BẢNG PHÂN QUYỀN CHI TIẾT (View / Control / Loại / Vai trò)" -ForegroundColor Magenta

$nhomTheoView = $phanQuyen | Group-Object -Property { $_.View }
foreach ($nhom in $nhomTheoView) {
    Write-Host "`n=== $($nhom.Name) ===" -ForegroundColor White
    foreach ($item in $nhom.Group) {
        $mau = switch ($item.Loai) {
            'View'  { 'Yellow' }
            'Nut'   { 'Cyan' }
            'Input' { 'Gray' }
            'Panel' { 'DarkCyan' }
            default { 'DarkGray' }
        }
        Write-Host ("   [{0,-5}] {1,-22} -> {2}" -f $item.Loai, $item.Control, $item.Quyen) -ForegroundColor $mau
        Write-Host ("            // {0}" -f $item.MoTa) -ForegroundColor DarkGray
    }
}

# -----------------------------------------------------------------------------
# 5. THỐNG KÊ
# -----------------------------------------------------------------------------
Write-Host "`n>>> THỐNG KÊ" -ForegroundColor Magenta
Write-Host ("   Tổng số View      : {0}" -f $nhomTheoView.Count) -ForegroundColor Gray
Write-Host ("   Tổng số Control   : {0}" -f $phanQuyen.Count) -ForegroundColor Gray
Write-Host ("   Số nút (Nut)      : {0}" -f @($phanQuyen | Where-Object { $_.Loai -eq 'Nut' }).Count) -ForegroundColor Gray
Write-Host ("   Số ô nhập (Input) : {0}" -f @($phanQuyen | Where-Object { $_.Loai -eq 'Input' }).Count) -ForegroundColor Gray
Write-Host ("   Số panel (Panel)  : {0}" -f @($phanQuyen | Where-Object { $_.Loai -eq 'Panel' }).Count) -ForegroundColor Gray

# -----------------------------------------------------------------------------
# 6. HƯỚNG DẪN ÁP DỤNG TRONG CODE-BEHIND
# -----------------------------------------------------------------------------
Write-Host "`n>>> CÁCH ÁP DỤNG TRONG CODE-BEHIND (CHỈ DISABLE, KHÔNG ẨN)" -ForegroundColor Cyan
Write-Host @'
   // Trong sự kiện Loaded của mỗi View:
   private void PhanQuyenGiaoDien()
   {
       // 1. Quyền mở màn hình -> disable toàn bộ nội dung, KHÔNG ẩn
       RootPanel.IsEnabled = QuyenTruyCap.CoQuyen("Admin - Admin", "Kho - Quản lý");

       // 2. Quyền theo từng nút
       BtnLuu.IsEnabled = QuyenTruyCap.CoQuyen("Admin - Admin", "Kho - Quản lý");
       BtnXoa.IsEnabled = QuyenTruyCap.CoQuyen("Admin - Admin");

       // 3. Quyền theo từng ô nhập liệu
       TxtSoLuong.IsEnabled = QuyenTruyCap.CoQuyen("Admin - Admin", "Kho - Quản lý");
       CmbMaLo.IsEnabled    = QuyenTruyCap.CoQuyen("Admin - Admin", "Kho - Quản lý");

       // 4. Panel: LUÔN Visible, chỉ khóa thao tác
       PanelChotLo.Visibility = Visibility.Visible;   // KHÔNG dùng Collapsed
       PanelChotLo.IsEnabled  = QuyenTruyCap.CoQuyen("Admin - Admin");

       // 5. Tooltip giải thích lý do bị khóa
       if (!BtnLuu.IsEnabled) BtnLuu.ToolTip = "Bạn không có quyền thực hiện chức năng này.";
   }
'@ -ForegroundColor Gray

Write-Host "`n=== HOÀN THÀNH ===" -ForegroundColor Green
Write-Host "LƯU Ý: Không dùng Visibility.Collapsed/Hidden để phân quyền. Chỉ dùng IsEnabled = false." -ForegroundColor Yellow
