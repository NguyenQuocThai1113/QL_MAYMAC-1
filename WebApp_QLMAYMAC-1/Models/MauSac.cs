using System;
using System.Collections.Generic;

namespace WebApp_QLMAYMAC_1.Models;

public partial class MauSac
{
    public int MaMau { get; set; }

    public string TenMau { get; set; } = null!;

    public byte TrangThai { get; set; }

    public virtual ICollection<SanPhamChiTiet> SanPhamChiTiets { get; set; } = new List<SanPhamChiTiet>();
}
