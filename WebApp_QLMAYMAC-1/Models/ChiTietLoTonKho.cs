using System;
using System.Collections.Generic;

namespace WebApp_QLMAYMAC_1.Models;

public partial class ChiTietLoTonKho
{
    public string MaLo { get; set; } = null!;

    public string MaSpct { get; set; } = null!;

    public int SoLuongSanXuat { get; set; }

    public int SoLuongChuaKiemDinh { get; set; }

    public int SoLuongQcdat { get; set; }

    public int SoLuongQcLoi { get; set; }

    public int SoLuongNhapKho { get; set; }

    public int SoLuongXuatKho { get; set; }

    public int? SoLuongTonKhoThat { get; set; }

    public virtual LoSanXuat MaLoNavigation { get; set; } = null!;

    public virtual SanPhamChiTiet MaSpctNavigation { get; set; } = null!;
}
