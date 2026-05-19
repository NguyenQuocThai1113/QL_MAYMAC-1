using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApp_QLMAYMAC_1.Models
{
    [Table("TaiKhoan")]
    public class TaiKhoan
    {
        [Key]
        public int MaTaiKhoan { get; set; }

        public int MaNhanVien { get; set; }

        [Required, MaxLength(50)]
        public string TenDangNhap { get; set; } = string.Empty;

        [Required, MaxLength(256)]
        public string MatKhau { get; set; } = string.Empty;   // L?u bcrypt hash

        public int MaVaiTro { get; set; }

        public byte TrangThai { get; set; } = 1;   // 1: Ho?t ??ng, 0: B? khoá
        public DateTime NgayTao { get; set; } = DateTime.Now;
        public DateTime NgayCapNhat { get; set; } = DateTime.Now;

        [ForeignKey("MaNhanVien")]
        public NhanVien? NhanVien { get; set; }

        [ForeignKey("MaVaiTro")]
        public VaiTro? VaiTro { get; set; }
    }
}
