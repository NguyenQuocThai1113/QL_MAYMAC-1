using System;
using System.Collections.Generic;

namespace WebApp_QLMAYMAC_1.Models;

public partial class LoSanXuat
{
    public string MaLo { get; set; } = null!;

    public string MaDonDatHang { get; set; } = null!;

    public DateTime ThoiGianTao { get; set; }

    public string NguoiTaoLoId { get; set; } = null!;

    public string NguoiTaoLo { get; set; } = null!;

    public int SoSpct { get; set; }

    public int TongSoLuongSanXuat { get; set; }

    public byte TrangThaiSanXuat { get; set; }

    public byte TrangThaiKiemDinh { get; set; }

    public byte TrangThaiKho { get; set; }

    public int TongSoLuongTonKho { get; set; }

    public virtual ICollection<ChiTietLoSanXuat> ChiTietLoSanXuats { get; set; } = new List<ChiTietLoSanXuat>();

    public virtual ICollection<ChiTietLoTonKho> ChiTietLoTonKhos { get; set; } = new List<ChiTietLoTonKho>();

    public virtual DonDatHang MaDonDatHangNavigation { get; set; } = null!;

    public virtual NhanVien NguoiTaoLoNavigation { get; set; } = null!;

    public virtual ICollection<PhieuGiaoHang> PhieuGiaoHangs { get; set; } = new List<PhieuGiaoHang>();

    public virtual ICollection<PhieuNhapKho> PhieuNhapKhos { get; set; } = new List<PhieuNhapKho>();

    public virtual ICollection<PhieuXuatKho> PhieuXuatKhos { get; set; } = new List<PhieuXuatKho>();
}
