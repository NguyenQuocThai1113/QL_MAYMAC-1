using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApp_QLMAYMAC_1.Models
{
    [Table("MauSac")]
    public class MauSac
    {
        [Key]
        public int MaMau { get; set; }

        [Required, MaxLength(50)]
        public string TenMau { get; set; } = string.Empty;

        [MaxLength(7)]
        public string? MaHex { get; set; }

        public bool TrangThai { get; set; } = true;

        public ICollection<SanPham_MauSac> SanPham_MauSacs { get; set; } = new List<SanPham_MauSac>();
    }

    [Table("KichThuoc")]
    public class KichThuoc
    {
        [Key]
        public int MaSize { get; set; }

        [Required, MaxLength(20)]
        public string TenSize { get; set; } = string.Empty;

        public bool TrangThai { get; set; } = true;

        public ICollection<SanPham_KichThuoc> SanPham_KichThuocs { get; set; } = new List<SanPham_KichThuoc>();
    }

    [Table("SanPham_MauSac")]
    public class SanPham_MauSac
    {
        public int MaSanPham { get; set; }
        public int MaMau { get; set; }

        [ForeignKey("MaSanPham")]
        public SanPham? SanPham { get; set; }

        [ForeignKey("MaMau")]
        public MauSac? MauSac { get; set; }
    }

    [Table("SanPham_KichThuoc")]
    public class SanPham_KichThuoc
    {
        public int MaSanPham { get; set; }
        public int MaSize { get; set; }

        [ForeignKey("MaSanPham")]
        public SanPham? SanPham { get; set; }

        [ForeignKey("MaSize")]
        public KichThuoc? KichThuoc { get; set; }
    }
}
