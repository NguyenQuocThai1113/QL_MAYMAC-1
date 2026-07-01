using System;
using System.Collections.Generic;

namespace WebApp_QLMAYMAC_1.Models;

public partial class NhanVien
{
    public string MaNhanVien { get; set; } = null!;

    public string HoTen { get; set; } = null!;

    public DateOnly? NgaySinh { get; set; }

    public string? SoDienThoai { get; set; }

    public string? Email { get; set; }

    public string? DiaChi { get; set; }

    public byte GioiTinh { get; set; }

    public int MaBoPhan { get; set; }

    public int MaChucVu { get; set; }

    public byte TrangThaiLamViec { get; set; }

    public DateTime NgayTao { get; set; }

    public DateTime NgayCapNhat { get; set; }

    public virtual ICollection<DonDatHang> DonDatHangs { get; set; } = new List<DonDatHang>();

    public virtual ICollection<LoSanXuat> LoSanXuats { get; set; } = new List<LoSanXuat>();

    public virtual BoPhan MaBoPhanNavigation { get; set; } = null!;

    public virtual ChucVu MaChucVuNavigation { get; set; } = null!;

    public virtual ICollection<PhieuGiaoHang> PhieuGiaoHangs { get; set; } = new List<PhieuGiaoHang>();

    public virtual ICollection<PhieuNhapKho> PhieuNhapKhos { get; set; } = new List<PhieuNhapKho>();

    public virtual ICollection<PhieuXuatKho> PhieuXuatKhos { get; set; } = new List<PhieuXuatKho>();

    public virtual TaiKhoan? TaiKhoan { get; set; }
}
