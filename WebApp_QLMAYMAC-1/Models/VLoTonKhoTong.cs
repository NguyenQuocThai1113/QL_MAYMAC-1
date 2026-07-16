using System;
using System.Collections.Generic;

namespace WebApp_QLMAYMAC_1.Models;

public partial class VLoTonKhoTong
{
    public string MaLo { get; set; } = null!;

    public string MaDonDatHang { get; set; } = null!;

    public DateTime ThoiGianTao { get; set; }

    public int SoSpct { get; set; }

    public int TongSoLuongSanXuat { get; set; }

    public int TongSoLuongTonKho { get; set; }

    public byte TrangThaiKho { get; set; }

    public byte TrangThaiKiemDinh { get; set; }
}
