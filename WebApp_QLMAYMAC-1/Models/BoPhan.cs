using System;
using System.Collections.Generic;

namespace WebApp_QLMAYMAC_1.Models;

public partial class BoPhan
{
    public int MaBoPhan { get; set; }

    public string TenBoPhan { get; set; } = null!;

    public virtual ICollection<NhanVien> NhanViens { get; set; } = new List<NhanVien>();
}
