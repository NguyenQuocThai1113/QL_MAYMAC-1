using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApp_QLMAYMAC_1.Models
{
    // --------------------------------------------------------------------------
    // SanPhamChiTiet — Lô s?n xu?t
    // --------------------------------------------------------------------------
    [Table("SanPhamChiTiet")]
    public class SanPhamChiTiet
    {
        [Key]
        public int MaChiTiet { get; set; }

        public int MaSanPham { get; set; }
        public int MaMau { get; set; }
        public int MaSize { get; set; }

        public DateOnly NgaySanXuat { get; set; }

        public int SoLuongSanXuat { get; set; }
        public int? SoLuongDat { get; set; }
        public int? SoLuongKhongDat { get; set; }

        // TiLeDat là computed column PERSISTED trong SQL — EF ch? ??c, không ghi
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public decimal? TiLeDat { get; set; }

        [Required, MaxLength(30)]
        public string TrangThaiKiemDinh { get; set; } = "Ch? ki?m ??nh";
        // Các giá tr? h?p l?: "Ch? ki?m ??nh" | "?ang s?a l?i" | "?ã ki?m ??nh"

        public int NguoiSanXuatId { get; set; }
        public int? NguoiKiemDinhId { get; set; }
        public int? NguoiSuaLoiId { get; set; }

        [MaxLength(500)]
        public string? GhiChu { get; set; }

        public DateTime NgayTao { get; set; } = DateTime.Now;
        public DateTime NgayCapNhat { get; set; } = DateTime.Now;

        // Navigation
        [ForeignKey("MaSanPham")]
        public SanPham? SanPham { get; set; }

        [ForeignKey("MaMau")]
        public MauSac? MauSac { get; set; }

        [ForeignKey("MaSize")]
        public KichThuoc? KichThuoc { get; set; }

        [ForeignKey("NguoiSanXuatId")]
        public NhanVien? NguoiSanXuat { get; set; }

        [ForeignKey("NguoiKiemDinhId")]
        public NhanVien? NguoiKiemDinh { get; set; }

        [ForeignKey("NguoiSuaLoiId")]
        public NhanVien? NguoiSuaLoi { get; set; }

        public ICollection<LichSuKiemDinh> LichSuKiemDinhs { get; set; } = new List<LichSuKiemDinh>();
        public ICollection<PhieuNhapXuatKho> PhieuNhapXuatKhos { get; set; } = new List<PhieuNhapXuatKho>();
    }

    // --------------------------------------------------------------------------
    // LichSuKiemDinh — L?ch s? m?i l??t ki?m ??nh QC
    // --------------------------------------------------------------------------
    [Table("LichSuKiemDinh")]
    public class LichSuKiemDinh
    {
        [Key]
        public int MaLichSu { get; set; }

        public int MaChiTiet { get; set; }
        public int LanKiemDinh { get; set; }
        public int SoLuongDat { get; set; }
        public int SoLuongKhongDat { get; set; }
        public int NguoiKiemDinhId { get; set; }
        public DateTime NgayKiemDinh { get; set; } = DateTime.Now;

        [MaxLength(500)]
        public string? GhiChu { get; set; }

        // Navigation
        [ForeignKey("MaChiTiet")]
        public SanPhamChiTiet? SanPhamChiTiet { get; set; }

        [ForeignKey("NguoiKiemDinhId")]
        public NhanVien? NguoiKiemDinh { get; set; }
    }

    // --------------------------------------------------------------------------
    // Kho — T?n kho theo (SanPham, Mau, Size)
    // --------------------------------------------------------------------------
    [Table("Kho")]
    public class Kho
    {
        [Key]
        public int MaKho { get; set; }

        public int MaSanPham { get; set; }
        public int MaMau { get; set; }
        public int MaSize { get; set; }
        public int SoLuongTon { get; set; } = 0;

        // Navigation
        [ForeignKey("MaSanPham")]
        public SanPham? SanPham { get; set; }

        [ForeignKey("MaMau")]
        public MauSac? MauSac { get; set; }

        [ForeignKey("MaSize")]
        public KichThuoc? KichThuoc { get; set; }
    }

    // --------------------------------------------------------------------------
    // PhieuNhapXuatKho — Phi?u nh?p/xu?t kho
    // Lo?i phi?u: "Nh?p s?n xu?t" | "Xu?t s?a l?i" | "Nh?p sau s?a l?i"
    // --------------------------------------------------------------------------
    [Table("PhieuNhapXuatKho")]
    public class PhieuNhapXuatKho
    {
        [Key]
        public int MaPhieu { get; set; }

        public int MaChiTiet { get; set; }

        [Required, MaxLength(30)]
        public string LoaiPhieu { get; set; } = string.Empty;

        public int SoLuong { get; set; }
        public DateOnly NgayLap { get; set; } = DateOnly.FromDateTime(DateTime.Now);
        public int NguoiLapId { get; set; }

        [MaxLength(500)]
        public string? GhiChu { get; set; }

        // Navigation
        [ForeignKey("MaChiTiet")]
        public SanPhamChiTiet? SanPhamChiTiet { get; set; }

        [ForeignKey("NguoiLapId")]
        public NhanVien? NguoiLap { get; set; }
    }
}
