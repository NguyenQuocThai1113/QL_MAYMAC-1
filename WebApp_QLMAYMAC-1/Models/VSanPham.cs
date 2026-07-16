using System;
using System.Collections.Generic;

namespace WebApp_QLMAYMAC_1.Models;

public partial class VSanPham
{
    public string MaSp { get; set; } = null!;

    public string TenSp { get; set; } = null!;

    public string TenLoai { get; set; } = null!;

    public string DonVi { get; set; } = null!;

    public string? MoTa { get; set; }

    public byte TrangThai { get; set; }

    public string? AnhChinh { get; set; }

    public string? DanhSachFile { get; set; }
}
