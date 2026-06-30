using System;
using System.Collections.Generic;

namespace WebApp_QLMAYMAC_1.Models;

public partial class LoSanXuat
{
    public string MaLo { get; set; } = null!;

    public string MaDonHang { get; set; } = null!;

    public DateTime NgayTaoLo { get; set; }

    public string NguoiTaoLoId { get; set; } = null!;

    public byte TrangThaiSanXuat { get; set; }

    public byte TrangThaiKiemDinh { get; set; }

    public virtual ICollection<Kho> Khos { get; set; } = new List<Kho>();

    public virtual ICollection<LoSanXuatChiTiet> LoSanXuatChiTiets { get; set; } = new List<LoSanXuatChiTiet>();

    public virtual DonDatHang MaDonHangNavigation { get; set; } = null!;

    public virtual NhanVien NguoiTaoLo { get; set; } = null!;

    public virtual ICollection<PhieuGiaoHang> PhieuGiaoHangs { get; set; } = new List<PhieuGiaoHang>();

    public virtual ICollection<PhieuNhapKho> PhieuNhapKhos { get; set; } = new List<PhieuNhapKho>();

    public virtual ICollection<PhieuXuatKho> PhieuXuatKhos { get; set; } = new List<PhieuXuatKho>();
}
