using System;
using System.Collections.Generic;

namespace WebApp_QLMAYMAC_1.Models;

public partial class VNhanVien
{
    public string MaNv { get; set; } = null!;

    public string HoTen { get; set; } = null!;

    public byte GioiTinh { get; set; }

    public string TenBoPhan { get; set; } = null!;

    public string TenChucVu { get; set; } = null!;

    public byte TrangThaiLamViec { get; set; }

    public byte? TrangThaiTk { get; set; }
}
