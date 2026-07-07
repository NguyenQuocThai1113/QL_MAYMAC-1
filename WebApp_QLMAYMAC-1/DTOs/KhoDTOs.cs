using System.ComponentModel.DataAnnotations;

namespace WebApp_QLMAYMAC_1.DTOs
{
    public class KiemDinhKhoDTO
    {
        [Required(ErrorMessage = "Vui lòng cung cấp mã Lô.")]
        public string MaLo { get; set; } = null!;

        [Required(ErrorMessage = "Vui lòng cung cấp mã Sản phẩm chi tiết.")]
        public string MaSpct { get; set; } = null!;

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Số lượng đạt không hợp lệ.")]
        public int SoLuongQcDat { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Số lượng lỗi không hợp lệ.")]
        public int SoLuongQcLoi { get; set; }
    }
}