using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApp_QLMAYMAC_1.Models
{
    [Table("SanPham")]
    public class SanPham
    {
        [Key]
        public int MaSanPham { get; set; }

        [Required, MaxLength(150)]
        public string TenSanPham { get; set; } = string.Empty;

        public int MaLoai { get; set; }

        [MaxLength(500)]
        public string? MoTa { get; set; }

        [MaxLength(30)]
        public string DonViTinh { get; set; } = "Cái";

        [MaxLength(500)]
        public string? HinhAnh { get; set; }

        public bool TrangThai { get; set; } = true;
        public DateTime NgayTao { get; set; } = DateTime.Now;
        public DateTime NgayCapNhat { get; set; } = DateTime.Now;

        [ForeignKey("MaLoai")]
        public LoaiSanPham? LoaiSanPham { get; set; }

        public ICollection<SanPham_MauSac> SanPham_MauSacs { get; set; } = new List<SanPham_MauSac>();
        public ICollection<SanPham_KichThuoc> SanPham_KichThuocs { get; set; } = new List<SanPham_KichThuoc>();
    }
}
