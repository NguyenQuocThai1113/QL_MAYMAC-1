namespace WebApp_QLMAYMAC_1.DTOs
{
    // ---- Auth ----
    public class DangNhapRequest
    {
        public string TenDangNhap { get; set; } = string.Empty;
        public string MatKhau { get; set; } = string.Empty;
    }

    public class DangNhapResponse
    {
        public bool ThanhCong { get; set; }
        public string ThongBao { get; set; } = string.Empty;
        public string? Token { get; set; }
        public string? TenDangNhap { get; set; }
        public string? HoTen { get; set; }
        public string? VaiTro { get; set; }
        public string? BoPhan { get; set; }
        public int MaNhanVien { get; set; }
    }

    public class DoiMatKhauRequest
    {
        public string MatKhauCu { get; set; } = string.Empty;
        public string MatKhauMoi { get; set; } = string.Empty;
    }

    public class DatLaiMatKhauRequest
    {
        public int MaTaiKhoan { get; set; }
        public string MatKhauMoi { get; set; } = string.Empty;
    }

    // ---- NhanVien ----
    public class ThemNhanVienRequest
    {
        public string HoTen { get; set; } = string.Empty;
        public DateOnly? NgaySinh { get; set; }
        public string? GioiTinh { get; set; }
        public string? SoDienThoai { get; set; }
        public string? Email { get; set; }
        public string? DiaChi { get; set; }
        public int? MaBoPhan { get; set; }
        public int? MaChucVu { get; set; }
        public string TenDangNhap { get; set; } = string.Empty;
        public string MatKhauTamThoi { get; set; } = string.Empty;
        public int MaVaiTro { get; set; }
    }

    public class CapNhatThongTinRequest
    {
        public string? GioiTinh { get; set; }
        public DateOnly? NgaySinh { get; set; }
        public string? DiaChi { get; set; }
        public string? SoDienThoai { get; set; }
        public string? Email { get; set; }
    }

    public class CapNhatThongTinAdminRequest
    {
        public string HoTen { get; set; } = string.Empty;
        public string? GioiTinh { get; set; }
        public DateOnly? NgaySinh { get; set; }
        public string? DiaChi { get; set; }
        public string? SoDienThoai { get; set; }
        public string? Email { get; set; }
        public int? MaBoPhan { get; set; }
        public int? MaChucVu { get; set; }
        public bool TrangThai { get; set; } = true;
    }

    public class DoiTrangThaiTaiKhoanRequest
    {
        public byte TrangThaiMoi { get; set; }  // 0: Khoá, 1: Mở khoá
    }

    // ---- SanPham ----
    public class ThemSanPhamRequest
    {
        public string TenSanPham { get; set; } = string.Empty;
        public int MaLoai { get; set; }
        public string? MoTa { get; set; }
        public string DonViTinh { get; set; } = "Cái";
        public string? HinhAnh { get; set; }
        public List<int> DanhSachMaMau { get; set; } = new();
        public List<int> DanhSachMaSize { get; set; } = new();
    }

    public class CapNhatSanPhamRequest
    {
        public string TenSanPham { get; set; } = string.Empty;
        public int MaLoai { get; set; }
        public string? MoTa { get; set; }
        public string DonViTinh { get; set; } = "Cái";
        public string? HinhAnh { get; set; }
        public bool TrangThai { get; set; } = true;
        public List<int> DanhSachMaMau { get; set; } = new();
        public List<int> DanhSachMaSize { get; set; } = new();
    }

    // ---- LoaiSanPham ----
    public class ThemLoaiSanPhamRequest
    {
        public string TenLoai { get; set; } = string.Empty;
        public string? MoTa { get; set; }
    }

    public class CapNhatLoaiSanPhamRequest
    {
        public string TenLoai { get; set; } = string.Empty;
        public string? MoTa { get; set; }
        public bool TrangThai { get; set; } = true;
    }

    // ---- MauSac ----
    public class ThemMauSacRequest
    {
        public string TenMau { get; set; } = string.Empty;
        public string? MaHex { get; set; }
    }

    public class CapNhatMauSacRequest
    {
        public string TenMau { get; set; } = string.Empty;
        public string? MaHex { get; set; }
        public bool TrangThai { get; set; } = true;
    }

    // ---- KichThuoc ----
    public class ThemKichThuocRequest
    {
        public string TenSize { get; set; } = string.Empty;
    }

    public class CapNhatKichThuocRequest
    {
        public string TenSize { get; set; } = string.Empty;
        public bool TrangThai { get; set; } = true;
    }

    // ---- SanPhamChiTiet (Lô s?n xu�t) ----
    public class TaoLoSanXuatRequest
    {
        public int MaSanPham { get; set; }
        public int MaMau { get; set; }
        public int MaSize { get; set; }
        public DateOnly NgaySanXuat { get; set; }
        public int SoLuongSanXuat { get; set; }
        public int NguoiSanXuatId { get; set; }
        public string? GhiChu { get; set; }
    }

    public class SuaLoSanXuatRequest
    {
        public DateOnly NgaySanXuat { get; set; }
        public int SoLuongSanXuat { get; set; }
        public int? NguoiSuaLoiId { get; set; }
        public string? GhiChu { get; set; }
    }

    public class NhapKetQuaKiemDinhRequest
    {
        public int MaChiTiet { get; set; }
        public int SoLuongDat { get; set; }
        public int SoLuongKhongDat { get; set; }
        public int NguoiKiemDinhId { get; set; }
        public string? GhiChu { get; set; }
    }

    // ---- Kho / Phiếu ----
    public class LapPhieuNhapKhoRequest
    {
        public int MaChiTiet { get; set; }
        public string LoaiPhieu { get; set; } = string.Empty;
        // "Nhập sản xuất" | "Nhập sau sửa lỗi"
        public int SoLuong { get; set; }
        public int NguoiLapId { get; set; }
        public string? GhiChu { get; set; }
    }

    public class LapPhieuXuatKhoRequest
    {
        public int MaChiTiet { get; set; }
        // LoaiPhieu luôn là "Xuất sửa lỗi" với xuất kho
        public int SoLuong { get; set; }
        public int NguoiLapId { get; set; }
        public string? GhiChu { get; set; }
    }

    public class TimKiemPhieuRequest
    {
        public string? LoaiPhieu { get; set; }
        public DateOnly? TuNgay { get; set; }
        public DateOnly? DenNgay { get; set; }
        public int? MaSanPham { get; set; }
    }

    // ---- Chung ----
    public class ApiResponse
    {
        public bool ThanhCong { get; set; }
        public string ThongBao { get; set; } = string.Empty;
        public object? Data { get; set; }
    }
}
