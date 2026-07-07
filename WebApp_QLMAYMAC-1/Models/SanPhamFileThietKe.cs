using System;
using System.Collections.Generic;

namespace WebApp_QLMAYMAC_1.Models;

public partial class SanPhamFileThietKe
{
    public int MaThietKe { get; set; }

    public string MaSanPham { get; set; } = null!;

    public string TenTaiLieu { get; set; } = null!;

    public string DuongDan { get; set; } = null!;

    public string LoaiFile { get; set; } = null!;

    public DateTime NgayTao { get; set; }

    public virtual SanPham MaSanPhamNavigation { get; set; } = null!;
}
