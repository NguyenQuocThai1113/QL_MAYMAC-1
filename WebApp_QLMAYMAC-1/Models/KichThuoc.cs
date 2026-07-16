using System;
using System.Collections.Generic;

namespace WebApp_QLMAYMAC_1.Models;

public partial class KichThuoc
{
    public int MaKichThuoc { get; set; }

    public string TenKichThuoc { get; set; } = null!;

    public byte TrangThai { get; set; }

    public virtual ICollection<SanPhamChiTiet> SanPhamChiTiets { get; set; } = new List<SanPhamChiTiet>();
}
