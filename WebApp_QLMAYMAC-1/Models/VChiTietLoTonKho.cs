using System;
using System.Collections.Generic;

namespace WebApp_QLMAYMAC_1.Models;

public partial class VChiTietLoTonKho
{
    public string MaLo { get; set; } = null!;

    public string MaSpct { get; set; } = null!;

    public string TenSpct { get; set; } = null!;

    public string DonVi { get; set; } = null!;

    public int SoLuongSanXuat { get; set; }

    public int SoLuongChuaKiemDinh { get; set; }

    public int SoLuongQcdat { get; set; }

    public int SoLuongQcLoi { get; set; }

    public int SoLuongNhapKho { get; set; }

    public int SoLuongXuatKho { get; set; }

    public int? SoLuongTonKhoThat { get; set; }
}
