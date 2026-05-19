using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApp_QLMAYMAC_1.Models
{
    [Table("ChucVu")]
    public class ChucVu
    {
        [Key]
        public int MaChucVu { get; set; }

        [Required, MaxLength(100)]
        public string TenChucVu { get; set; } = string.Empty;

        public ICollection<NhanVien> NhanViens { get; set; } = new List<NhanVien>();
    }
}
