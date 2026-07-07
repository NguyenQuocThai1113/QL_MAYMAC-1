using System;
using System.Collections.Generic;

namespace WebApp_QLMAYMAC_1.Models;

public partial class SanPhamFileHinhAnh
{
    public int MaHinhAnh { get; set; }

    public string MaSanPham { get; set; } = null!;

    public string DuongDan { get; set; } = null!;

    public bool LaAnhChinh { get; set; }

    public DateTime NgayTao { get; set; }

    public virtual SanPham MaSanPhamNavigation { get; set; } = null!;
}
