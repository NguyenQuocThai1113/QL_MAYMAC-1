# Script t? ??ng c?p nh?t phân quy?n cho t?t c? Controllers
# Ch?y trong PowerShell t? th? m?c g?c WebApp_QLMAYMAC-1

Write-Host "=== B?T ??U C?P NH?T PHÂN QUY?N CHO CÁC CONTROLLERS ===" -ForegroundColor Green

# ??nh ngh?a các role pattern
$ADMIN = 'Admin - Admin'
$SAN_XUAT = 'S?n xu?t - Qu?n lý'
$KIEM_DINH = 'Ki?m ??nh Ch?t l??ng - Qu?n lý'
$KHO = 'Kho - Qu?n lý'
$BAN_HANG = 'Bán hàng - Qu?n lý'
$GIAO_HANG_QL = 'Giao hàng - Qu?n lý'
$GIAO_HANG_NV = 'Giao hàng - Nhân viên'

# Role combinations
$ADMIN_ONLY = "$ADMIN"
$VIEW_SANPHAM = "$ADMIN, $SAN_XUAT, $KIEM_DINH, $BAN_HANG"
$VIEW_LO_SANXUAT = "$ADMIN, $SAN_XUAT, $KHO"
$VIEW_KHO = "$ADMIN, $SAN_XUAT, $KIEM_DINH, $KHO, $BAN_HANG"
$VIEW_PHIEU = "$ADMIN, $SAN_XUAT, $KIEM_DINH, $KHO, $BAN_HANG, $GIAO_HANG_QL"
$VIEW_KHACHHANG = "$ADMIN, $BAN_HANG, $GIAO_HANG_QL"
$EDIT_KHACHHANG = "$ADMIN, $BAN_HANG"
$VIEW_DONHANG = "$ADMIN, $BAN_HANG, $KHO, $GIAO_HANG_QL"
$EDIT_DONHANG = "$ADMIN, $BAN_HANG"
$VIEW_GIAOHANG = "$ADMIN, $BAN_HANG, $GIAO_HANG_QL"

Write-Host "`n? ?ã ??nh ngh?a t?t c? role patterns" -ForegroundColor Cyan
Write-Host "?? Vui lòng áp d?ng th? công các role sau vào t?ng Controller:" -ForegroundColor Yellow

# H??ng d?n cho t?ng controller
$controllers = @(
    @{Name="MauSacController"; GET=$ADMIN_ONLY; POST=$ADMIN_ONLY; PUT=$ADMIN_ONLY},
    @{Name="KichThuocController"; GET=$ADMIN_ONLY; POST=$ADMIN_ONLY; PUT=$ADMIN_ONLY},
    @{Name="SanPhamController"; GET=$VIEW_SANPHAM; POST=$ADMIN_ONLY; PUT=$ADMIN_ONLY},
    @{Name="SanPhamChiTietController"; GET=$VIEW_SANPHAM; POST=$ADMIN_ONLY; PUT=$ADMIN_ONLY; DELETE=$ADMIN_ONLY},
    @{Name="LoSanXuatController"; GET=$VIEW_LO_SANXUAT; POST=$ADMIN_ONLY; PUT=$ADMIN_ONLY; DELETE=$ADMIN_ONLY; TRANGTHAI="$ADMIN, $SAN_XUAT"},
    @{Name="ChitietLoTonKhoController"; GET=$VIEW_KHO; KIEMDINH="$ADMIN, $KIEM_DINH"; TRANGTHAIKHO="$ADMIN, $KHO"; CHOTLO=$ADMIN_ONLY},
    @{Name="PhieuNhapChitietLoController"; GET=$VIEW_PHIEU; POST=$KHO},
    @{Name="PhieuXuatChitietLoController"; GET=$VIEW_PHIEU; POST=$KHO; DELETE=$KHO},
    @{Name="KhachHangController"; GET=$VIEW_KHACHHANG; POST=$EDIT_KHACHHANG; PUT=$EDIT_KHACHHANG; DELETE=$EDIT_KHACHHANG},
    @{Name="NguoiDaiDienController"; GET=$VIEW_KHACHHANG; POST=$EDIT_KHACHHANG; PUT=$EDIT_KHACHHANG; DELETE=$EDIT_KHACHHANG},
    @{Name="SoDienThoaiController"; GET=$VIEW_KHACHHANG; POST=$EDIT_KHACHHANG; PUT=$EDIT_KHACHHANG; DELETE=$EDIT_KHACHHANG},
    @{Name="DiaChiController"; GET=$VIEW_KHACHHANG; POST=$EDIT_KHACHHANG; PUT=$EDIT_KHACHHANG; DELETE=$EDIT_KHACHHANG},
    @{Name="DonDatHangController"; GET=$VIEW_DONHANG; POST=$EDIT_DONHANG; PUT=$EDIT_DONHANG; DUYET=$EDIT_DONHANG; HUY=$EDIT_DONHANG},
    @{Name="GiaoHangController"; GET=$VIEW_GIAOHANG; POST=$GIAO_HANG_QL; TRANGTHAI=$GIAO_HANG_QL}
)

Write-Host "`n?? DANH SÁCH C?P NH?T:" -ForegroundColor Magenta
foreach ($ctrl in $controllers) {
    Write-Host "`n?? $($ctrl.Name)" -ForegroundColor White
    foreach ($key in $ctrl.Keys) {
        if ($key -ne "Name") {
            Write-Host "   $key => $($ctrl[$key])" -ForegroundColor Gray
        }
    }
}

Write-Host "`n=== HOÀN THÀNH ===" -ForegroundColor Green
Write-Host "??  C?n c?p nh?t th? công t?ng Controller theo b?ng PHAN_QUYEN_CONTROLLERS.md" -ForegroundColor Yellow
