using System.ComponentModel.DataAnnotations;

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
        public string? MaNhanVien { get; set; }
    }

    public class DoiMatKhauRequest
    {
        public string MatKhauCu { get; set; } = string.Empty;
        public string MatKhauMoi { get; set; } = string.Empty;
    }

    public class DatLaiMatKhauRequest
    {
        public string MaNhanVien { get; set; } = string.Empty;
        //public string MatKhauMoi { get; set; } = string.Empty;
    }

    // ---- NhanVien ----
    public class ThemNhanVienRequest
    {
        public string HoTen { get; set; } = string.Empty;
        public DateOnly? NgaySinh { get; set; }
        public byte GioiTinh { get; set; }
        public string? SoDienThoai { get; set; }
        public string? Email { get; set; }
        public string? DiaChi { get; set; }
        public int? MaBoPhan { get; set; }
        public int? MaChucVu { get; set; }
        public string? MatKhauTamThoi { get; set; } // Có thể rỗng, hệ thống sẽ tự động gán là "123456"
    }

    public class CapNhatThongTinRequest
    {
        public string? HoTen { get; set; }
        public byte? GioiTinh { get; set; }
        public DateOnly? NgaySinh { get; set; }
        public string? SoDienThoai { get; set; }
        public string? Email { get; set; }
        public string? DiaChi { get; set; }
    }

    public class CapNhatThongTinAdminRequest
    {
        public string HoTen { get; set; } = string.Empty;
        public byte? GioiTinh { get; set; }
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
        public bool TrangThai { get; set; } = true;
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
    }

    public class CapNhatMauSacRequest
    {
        public string TenMau { get; set; } = string.Empty;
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

    //---- LoSanXuat ----
    public class TaoLoSanXuatDTO
    {


        [Required(ErrorMessage = "Mã đơn hàng không được để trống")]
        public string MaDonHang { get; set; }

        [Required(ErrorMessage = "Người tạo lô không được để trống")]
        public string NguoiTaoLoId { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "Phải có ít nhất 1 chi tiết sản phẩm trong lô")]
        public List<TaoLoSanXuatChiTietDTO> ChiTietLos { get; set; }
    }

    public class TaoLoSanXuatChiTietDTO
    {
        [Required]
        public string MaSPCT { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Số lượng sản xuất phải lớn hơn 0")]
        public int SoLuongSanXuat { get; set; }

        [Required]
        public DateOnly NgayBatDauMay { get; set; }
    }

    // Cập nhật riêng TIẾN ĐỘ SẢN XUẤT của Lô (không liên quan tới kiểm định/QC)
    // Bảng mã theo DB (trigger TR_PHIEU_NHAP_KHO_VALIDATION):
    // 0: Chưa sản xuất, 1: Đang sản xuất, 2: Đang sửa hàng lỗi,
    // 3: Đã sửa xong,   4: Đã sản xuất xong
    public class CapNhatTrangThaiSanXuatDTO
    {
        [Required]
        [Range(0, 4, ErrorMessage = "Trạng thái sản xuất chỉ nhận 0 (Chưa SX), 1 (Đang SX), 2 (Đang sửa), 3 (Đã sửa xong) hoặc 4 (Đã sản xuất xong).")]
        public byte TrangThaiSanXuat { get; set; }
    }

    // DTO để sửa thông tin lô sản xuất (chỉ sửa ngày bắt đầu may)
    public class SuaLoSanXuatDTO
    {
        // DTO này chỉ nhận list chi tiết để sửa ngày, không nhận MaDonHang vì không được phép đổi đơn
        [Required]
        [MinLength(1, ErrorMessage = "Phải có ít nhất 1 chi tiết sản phẩm trong lô")]
        public List<TaoLoSanXuatChiTietDTO> ChiTietLos { get; set; } = new List<TaoLoSanXuatChiTietDTO>();
    }

    // ---- Kho ----
    public class LapPhieuNhapKhoRequest
    {
        [Required] public string MaLo { get; set; } = null!;
        [Required] public string LoaiPhieuNhap { get; set; } = null!;
        [Required] public string NguoiLapId { get; set; } = null!;
        [Required] public List<ChiTietPhieuRequest> ChiTiets { get; set; } = new();
        public string? GhiChu { get; set; } // Added optional GhiChu field
        // Bắt buộc khi LoaiPhieuNhap = "Nhập kho hàng bị hoàn trả"
        public string? MaPhieuGiaoHoanTra { get; set; }
    }

    public class LapPhieuXuatKhoRequest
    {
        [Required] public string MaLo { get; set; } = null!;
        [Required] public string LoaiPhieuXuat { get; set; } = null!;
        [Required] public string NguoiLapId { get; set; } = null!;
        [Required] public List<ChiTietPhieuRequest> ChiTiets { get; set; } = new();
    }

    public class ChiTietPhieuRequest
    {
        [Required] public string MaSpct { get; set; } = null!;
        [Required][Range(1, int.MaxValue)] public int SoLuong { get; set; }
    }

    public class KiemDinhKhoDTO
    {
        [Required] public string MaLo { get; set; } = null!;
        [Required] public string MaSpct { get; set; } = null!;
        [Required][Range(0, int.MaxValue)] public int SoLuongQcDat { get; set; }
        [Required][Range(0, int.MaxValue)] public int SoLuongQcLoi { get; set; }
    }

    // ---- Chung ----
    public class ApiResponse
    {
        public bool ThanhCong { get; set; }
        public string ThongBao { get; set; } = string.Empty;
        public object? Data { get; set; }
    }
}