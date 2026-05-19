using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApp_QLMAYMAC_1.Models
{
    [Table("BoPhan")]
    public class BoPhan
    {
        [Key]
        public int MaBoPhan { get; set; }

        [Required, MaxLength(100)]
        public string TenBoPhan { get; set; } = string.Empty;

        [MaxLength(300)]
        public string? MoTa { get; set; }

        public ICollection<NhanVien> NhanViens { get; set; } = new List<NhanVien>();
    }
}
