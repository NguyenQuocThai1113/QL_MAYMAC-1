using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApp_QLMAYMAC_1.Models
{
    [Table("NhanVien")]
    public class NhanVien
    {
        [Key]
        public int MaNhanVien { get; set; }

        [Required, MaxLength(100)]
        public string HoTen { get; set; } = string.Empty;

        public DateOnly? NgaySinh { get; set; }

        [MaxLength(10)]
        public string? GioiTinh { get; set; }

        [MaxLength(15)]
        public string? SoDienThoai { get; set; }

        [MaxLength(150)]
        public string? Email { get; set; }

        [MaxLength(300)]
        public string? DiaChi { get; set; }

        public int? MaBoPhan { get; set; }
        public int? MaChucVu { get; set; }

        public bool TrangThai { get; set; } = true;
        public DateTime NgayTao { get; set; } = DateTime.Now;
        public DateTime NgayCapNhat { get; set; } = DateTime.Now;

        [ForeignKey("MaBoPhan")]
        public BoPhan? BoPhan { get; set; }

        [ForeignKey("MaChucVu")]
        public ChucVu? ChucVu { get; set; }

        public TaiKhoan? TaiKhoan { get; set; }
    }
}
