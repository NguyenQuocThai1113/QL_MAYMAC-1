using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApp_QLMAYMAC_1.Models
{
    [Table("LoaiSanPham")]
    public class LoaiSanPham
    {
        [Key]
        public int MaLoai { get; set; }

        [Required, MaxLength(100)]
        public string TenLoai { get; set; } = string.Empty;

        [MaxLength(300)]
        public string? MoTa { get; set; }

        public bool TrangThai { get; set; } = true;
        public DateTime NgayTao { get; set; } = DateTime.Now;

        public ICollection<SanPham> SanPhams { get; set; } = new List<SanPham>();
    }
}
