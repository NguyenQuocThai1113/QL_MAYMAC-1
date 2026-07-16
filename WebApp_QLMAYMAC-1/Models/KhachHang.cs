using System;
using System.Collections.Generic;

namespace WebApp_QLMAYMAC_1.Models;

public partial class KhachHang
{
    public int MaKh { get; set; }

    public string TenKh { get; set; } = null!;

    public int TongSoDonDaDat { get; set; }

    public virtual ICollection<DiaChiDoanhNghiep> DiaChiDoanhNghieps { get; set; } = new List<DiaChiDoanhNghiep>();

    public virtual ICollection<DonDatHang> DonDatHangs { get; set; } = new List<DonDatHang>();

    public virtual ICollection<NguoiDaiDien> NguoiDaiDiens { get; set; } = new List<NguoiDaiDien>();

    public virtual ICollection<SoDienThoaiDoanhNghiep> SoDienThoaiDoanhNghieps { get; set; } = new List<SoDienThoaiDoanhNghiep>();
}
