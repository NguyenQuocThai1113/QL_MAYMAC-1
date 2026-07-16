using System;
using System.Collections.Generic;

namespace WebApp_QLMAYMAC_1.Models;

public partial class VSanPhamChiTiet
{
    public string MaSpct { get; set; } = null!;

    public string TenLoai { get; set; } = null!;

    public string TenSp { get; set; } = null!;

    public string TenSpct { get; set; } = null!;

    public string DonVi { get; set; } = null!;

    public string TenMau { get; set; } = null!;

    public string TenKichThuoc { get; set; } = null!;

    public byte TrangThai { get; set; }
}
