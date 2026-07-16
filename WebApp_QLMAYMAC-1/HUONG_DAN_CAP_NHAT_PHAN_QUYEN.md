# H??NG D?N C?P NH?T PHÂN QUY?N TOÀN B? CONTROLLERS

## ?? QUY ??C ROLE TRONG H? TH?NG

```csharp
// 7 Roles chính
const string ADMIN = "Admin - Admin";
const string SAN_XUAT = "S?n xu?t - Qu?n lý";
const string KIEM_DINH = "Ki?m ??nh Ch?t l??ng - Qu?n lý";
const string KHO = "Kho - Qu?n lý";
const string BAN_HANG = "Bán hàng - Qu?n lý";
const string GIAO_HANG_QL = "Giao hàng - Qu?n lý";
const string GIAO_HANG_NV = "Giao hàng - Nhân viên";

// Role combinations th??ng dùng
const string VIEW_SANPHAM = "Admin - Admin, S?n xu?t - Qu?n lý, Ki?m ??nh Ch?t l??ng - Qu?n lý, Bán hàng - Qu?n lý";
const string VIEW_LO_SANXUAT = "Admin - Admin, S?n xu?t - Qu?n lý, Kho - Qu?n lý";
const string VIEW_KHO = "Admin - Admin, S?n xu?t - Qu?n lý, Ki?m ??nh Ch?t l??ng - Qu?n lý, Kho - Qu?n lý, Bán hàng - Qu?n lý";
const string VIEW_PHIEU = "Admin - Admin, S?n xu?t - Qu?n lý, Ki?m ??nh Ch?t l??ng - Qu?n lý, Kho - Qu?n lý, Bán hàng - Qu?n lý, Giao hàng - Qu?n lý";
const string VIEW_KHACHHANG = "Admin - Admin, Bán hàng - Qu?n lý, Giao hàng - Qu?n lý";
const string EDIT_KHACHHANG = "Admin - Admin, Bán hàng - Qu?n lý";
const string VIEW_DONHANG = "Admin - Admin, Bán hàng - Qu?n lý, Kho - Qu?n lý, Giao hàng - Qu?n lý";
const string VIEW_GIAOHANG = "Admin - Admin, Bán hàng - Qu?n lý, Giao hàng - Qu?n lý";
```

---

## ? DANH SÁCH C?P NH?T (Copy-Paste t?ng ph?n)

### 1?? **MauSacController** & **KichThuocController** (Ch? Admin)
```csharp
[HttpGet]
[Authorize(Roles = "Admin - Admin")]
public async Task<IActionResult> DanhSach() { ... }

[HttpGet("{id}")]
[Authorize(Roles = "Admin - Admin")]
public async Task<IActionResult> ChiTiet(int id) { ... }

[HttpPost]
[Authorize(Roles = "Admin - Admin")]
public async Task<IActionResult> Them(...) { ... }

[HttpPut("{id}")]
[Authorize(Roles = "Admin - Admin")]
public async Task<IActionResult> CapNhat(...) { ... }
```

---

### 2?? **SanPhamController**
```csharp
[HttpGet]
[Authorize(Roles = "Admin - Admin, S?n xu?t - Qu?n lý, Ki?m ??nh Ch?t l??ng - Qu?n lý, Bán hàng - Qu?n lý")]
public async Task<IActionResult> DanhSach(...) { ... }

[HttpGet("{id}")]
[Authorize(Roles = "Admin - Admin, S?n xu?t - Qu?n lý, Ki?m ??nh Ch?t l??ng - Qu?n lý, Bán hàng - Qu?n lý")]
public async Task<IActionResult> ChiTiet(string id) { ... }

[HttpPost]
[Authorize(Roles = "Admin - Admin")]
public async Task<IActionResult> Them(...) { ... }

[HttpPut("{id}")]
[Authorize(Roles = "Admin - Admin")]
public async Task<IActionResult> CapNhat(...) { ... }
```

---

### 3?? **SanPhamChiTietController**
```csharp
[HttpGet]
[Authorize(Roles = "Admin - Admin, S?n xu?t - Qu?n lý, Ki?m ??nh Ch?t l??ng - Qu?n lý, Bán hàng - Qu?n lý")]
public async Task<IActionResult> DanhSach(...) { ... }

[HttpGet("{id}")]
[Authorize(Roles = "Admin - Admin, S?n xu?t - Qu?n lý, Ki?m ??nh Ch?t l??ng - Qu?n lý, Bán hàng - Qu?n lý")]
public async Task<IActionResult> ChiTiet(string id) { ... }

[HttpPost]
[Authorize(Roles = "Admin - Admin")]
public async Task<IActionResult> Them(...) { ... }

[HttpPut("{id}")]
[Authorize(Roles = "Admin - Admin")]
public async Task<IActionResult> CapNhat(...) { ... }

[HttpDelete("{id}")]
[Authorize(Roles = "Admin - Admin")]
public async Task<IActionResult> Xoa(string id) { ... }
```

---

### 4?? **LoSanXuatController** ? (?Ã ?ÚNG - Gi? nguyên)
```csharp
[HttpGet]
[Authorize] // ?ã ???c ki?m soát trong code logic
public async Task<IActionResult> GetDanhSach(...) { ... }

[HttpGet("{id}")]
[Authorize]
public async Task<IActionResult> GetChiTiet(string id) { ... }

[HttpPost]
[Authorize(Roles = "Admin - Admin")]
public async Task<IActionResult> TaoLo(...) { ... }

[HttpPut("{id}")]
[Authorize(Roles = "Admin - Admin")]
public async Task<IActionResult> SuaLo(...) { ... }

[HttpPut("{id}/trang-thai-san-xuat")]
[Authorize(Roles = "Admin - Admin, S?n xu?t - Qu?n lý")]
public async Task<IActionResult> CapNhatTrangThaiSanXuat(...) { ... }

[HttpDelete("{id}")]
[Authorize(Roles = "Admin - Admin")]
public async Task<IActionResult> XoaLo(string id) { ... }
```

---

### 5?? **ChitietLoTonKhoController** ?? (QUAN TR?NG - Có API Ch?t Lô)
```csharp
[HttpGet]
[Authorize(Roles = "Admin - Admin, S?n xu?t - Qu?n lý, Ki?m ??nh Ch?t l??ng - Qu?n lý, Kho - Qu?n lý, Bán hàng - Qu?n lý")]
public async Task<IActionResult> DanhSachLoTrongKho(...) { ... }

[HttpGet("{maLo}")]
[Authorize(Roles = "Admin - Admin, S?n xu?t - Qu?n lý, Ki?m ??nh Ch?t l??ng - Qu?n lý, Kho - Qu?n lý, Bán hàng - Qu?n lý")]
public async Task<IActionResult> ChiTietLoTrongKho(string maLo) { ... }

[HttpPut("{maLo}/kiem-dinh")]
[Authorize(Roles = "Admin - Admin, Ki?m ??nh Ch?t l??ng - Qu?n lý")]
public async Task<IActionResult> KiemDinhSanPham(...) { ... }

[HttpPut("{maLo}/trang-thai-kho")]
[Authorize(Roles = "Admin - Admin, Kho - Qu?n lý")]
public async Task<IActionResult> DoiTrangThaiKho(...) { ... }

// ?? API CH?T LÔ - CH? ADMIN ??
[HttpPost("{maLo}/chot-lo")]
[Authorize(Roles = "Admin - Admin")]
public async Task<IActionResult> ChotLo(string maLo) { ... }
```

---

### 6?? **PhieuNhapChitietLoController**
```csharp
[HttpGet]
[Authorize(Roles = "Admin - Admin, S?n xu?t - Qu?n lý, Ki?m ??nh Ch?t l??ng - Qu?n lý, Kho - Qu?n lý, Bán hàng - Qu?n lý, Giao hàng - Qu?n lý")]
public async Task<IActionResult> DanhSach(...) { ... }

[HttpGet("{id}")]
[Authorize(Roles = "Admin - Admin, S?n xu?t - Qu?n lý, Ki?m ??nh Ch?t l??ng - Qu?n lý, Kho - Qu?n lý, Bán hàng - Qu?n lý, Giao hàng - Qu?n lý")]
public async Task<IActionResult> ChiTiet(string id) { ... }

// ?? CH? QU?N LÝ KHO M?I L?P PHI?U NH?P ??
[HttpPost]
[Authorize(Roles = "Kho - Qu?n lý")]
public async Task<IActionResult> LapPhieuNhapKho(...) { ... }
```

---

### 7?? **PhieuXuatChitietLoController**
```csharp
[HttpGet]
[Authorize(Roles = "Admin - Admin, S?n xu?t - Qu?n lý, Ki?m ??nh Ch?t l??ng - Qu?n lý, Kho - Qu?n lý, Bán hàng - Qu?n lý, Giao hàng - Qu?n lý")]
public async Task<IActionResult> DanhSach(...) { ... }

[HttpGet("{id}")]
[Authorize(Roles = "Admin - Admin, S?n xu?t - Qu?n lý, Ki?m ??nh Ch?t l??ng - Qu?n lý, Kho - Qu?n lý, Bán hàng - Qu?n lý, Giao hàng - Qu?n lý")]
public async Task<IActionResult> ChiTiet(string id) { ... }

// ?? CH? QU?N LÝ KHO M?I L?P & H?Y PHI?U XU?T ??
[HttpPost]
[Authorize(Roles = "Kho - Qu?n lý")]
public async Task<IActionResult> LapPhieuXuatKho(...) { ... }

[HttpDelete("{id}")]
[Authorize(Roles = "Kho - Qu?n lý")]
public async Task<IActionResult> HuyPhieuXuat(string id) { ... }
```

---

### 8?? **KhachHangController, NguoiDaiDienController, SoDienThoaiController, DiaChiController** (Gi?ng nhau)
```csharp
[HttpGet]
[Authorize(Roles = "Admin - Admin, Bán hàng - Qu?n lý, Giao hàng - Qu?n lý")]
public async Task<IActionResult> DanhSach(...) { ... }

[HttpGet("{id}")]
[Authorize(Roles = "Admin - Admin, Bán hàng - Qu?n lý, Giao hàng - Qu?n lý")]
public async Task<IActionResult> ChiTiet(...) { ... }

[HttpPost]
[Authorize(Roles = "Admin - Admin, Bán hàng - Qu?n lý")]
public async Task<IActionResult> Them(...) { ... }

[HttpPut("{id}")]
[Authorize(Roles = "Admin - Admin, Bán hàng - Qu?n lý")]
public async Task<IActionResult> CapNhat(...) { ... }

[HttpDelete("{id}")]
[Authorize(Roles = "Admin - Admin, Bán hàng - Qu?n lý")]
public async Task<IActionResult> Xoa(...) { ... }
```

---

### 9?? **DonDatHangController**
```csharp
[HttpGet]
[Authorize(Roles = "Admin - Admin, Bán hàng - Qu?n lý, Kho - Qu?n lý, Giao hàng - Qu?n lý")]
public async Task<IActionResult> DanhSach(...) { ... }

[HttpGet("{id}")]
[Authorize(Roles = "Admin - Admin, Bán hàng - Qu?n lý, Kho - Qu?n lý, Giao hàng - Qu?n lý")]
public async Task<IActionResult> ChiTiet(string id) { ... }

[HttpPost]
[Authorize(Roles = "Admin - Admin, Bán hàng - Qu?n lý")]
public async Task<IActionResult> TaoDon(...) { ... }

[HttpPut("{id}")]
[Authorize(Roles = "Admin - Admin, Bán hàng - Qu?n lý")]
public async Task<IActionResult> CapNhatDon(...) { ... }

[HttpPut("{id}/duyet")]
[Authorize(Roles = "Admin - Admin, Bán hàng - Qu?n lý")]
public async Task<IActionResult> DuyetDon(string id) { ... }

[HttpPut("{id}/huy")]
[Authorize(Roles = "Admin - Admin, Bán hàng - Qu?n lý")]
public async Task<IActionResult> HuyDon(string id) { ... }

[HttpPut("{id}/trang-thai")]
[Authorize(Roles = "Admin - Admin, Bán hàng - Qu?n lý")]
public async Task<IActionResult> DoiTrangThai(...) { ... }
```

---

### ?? **GiaoHangController**
```csharp
[HttpGet]
[Authorize(Roles = "Admin - Admin, Bán hàng - Qu?n lý, Giao hàng - Qu?n lý")]
public async Task<IActionResult> DanhSach(...) { ... }

[HttpGet("{id}")]
[Authorize(Roles = "Admin - Admin, Bán hàng - Qu?n lý, Giao hàng - Qu?n lý")]
public async Task<IActionResult> ChiTiet(string id) { ... }

// ?? CH? QU?N LÝ GIAO HÀNG M?I L?P PHI?U ??
[HttpPost]
[Authorize(Roles = "Giao hàng - Qu?n lý")]
public async Task<IActionResult> LapPhieuGiao(...) { ... }

// ?? CH? QU?N LÝ GIAO HÀNG M?I ??I TR?NG THÁI ??
[HttpPut("{id}/trang-thai")]
[Authorize(Roles = "Giao hàng - Qu?n lý")]
public async Task<IActionResult> DoiTrangThaiGiao(...) { ... }
```

---

### 1??1?? **BoPhanController & ChucVuController** (Ch? Admin)
```csharp
[HttpGet]
[Authorize(Roles = "Admin - Admin")]
public async Task<IActionResult> DanhSach() { ... }

[HttpGet("{id}")]
[Authorize(Roles = "Admin - Admin")]
public async Task<IActionResult> ChiTiet(int id) { ... }
```

---

## ? CHECKLIST C?P NH?T

- [ ] LoaiSanPhamController ? (?ã c?p nh?t)
- [ ] MauSacController
- [ ] KichThuocController
- [ ] SanPhamController
- [ ] SanPhamChiTietController
- [ ] LoSanXuatController ? (?ã ?úng)
- [ ] ChitietLoTonKhoController ?? (C?n thêm API Ch?t Lô)
- [ ] PhieuNhapChitietLoController
- [ ] PhieuXuatChitietLoController ?? (C?n thêm API H?y Phi?u)
- [ ] KhachHangController
- [ ] NguoiDaiDienController
- [ ] SoDienThoaiController
- [ ] DiaChiController
- [ ] DonDatHangController
- [ ] GiaoHangController
- [ ] BoPhanController
- [ ] ChucVuController
- [ ] NhanVienController ? (?ã ?úng - Ch? Admin)
- [ ] AuthController ? (?ã ?úng)

---

## ?? CÁC API QUAN TR?NG C?N ??C BI?T CHÚ Ý

### 1. API **CH?T LÔ** - CH? ADMIN
```csharp
[HttpPost("{maLo}/chot-lo")]
[Authorize(Roles = "Admin - Admin")]
public async Task<IActionResult> ChotLo(string maLo)
{
    // Logic ch?t lô:
    // - Ki?m tra TrangThaiKho = "?ã ?? s? l??ng"
    // - Ki?m tra TrangThaiKiemDinh = "?ã ??t ch?t l??ng"
    // - T? ??ng ??i TrangThaiDon sang "3: ?ã Ch?t lô (Ch? giao hàng)"
}
```

### 2. API **H?Y PHI?U XU?T** - CH? QU?N LÝ KHO
```csharp
[HttpDelete("{id}")]
[Authorize(Roles = "Kho - Qu?n lý")]
public async Task<IActionResult> HuyPhieuXuat(string id)
{
    // Logic h?y phi?u:
    // - Ch? h?y khi ch?a tham chi?u vào Phi?u giao
    // - HO?C Phi?u giao ?ang ? tr?ng thái "0: Ch?a giao"
    // - T? ??ng xóa Phi?u giao t??ng ?ng
    // - Hoàn l?i t?n kho
}
```

### 3. API **L?P PHI?U NH?P/XU?T** - CH? QU?N LÝ KHO
```csharp
[HttpPost]
[Authorize(Roles = "Kho - Qu?n lý")]
public async Task<IActionResult> LapPhieu(...) { ... }
```

### 4. API **L?P PHI?U GIAO & ??I TR?NG THÁI** - CH? QU?N LÝ GIAO HÀNG
```csharp
[HttpPost]
[Authorize(Roles = "Giao hàng - Qu?n lý")]
public async Task<IActionResult> LapPhieuGiao(...) { ... }

[HttpPut("{id}/trang-thai")]
[Authorize(Roles = "Giao hàng - Qu?n lý")]
public async Task<IActionResult> DoiTrangThaiGiao(...) { ... }
```

---

## ?? GHI CHÚ QUAN TR?NG

1. **T?t c? Controllers** ??u c?n có `[Authorize]` ? c?p class
2. **AuthController** các endpoint `dangnhap` c?n `[AllowAnonymous]`
3. **Role cách nhau b?i d?u ph?y**: `"Admin - Admin, Bán hàng - Qu?n lý"`
4. **Không có kho?ng tr?ng th?a** trong chu?i Roles
5. **?úng format**: `"B? ph?n - Ch?c v?"` (VD: `"Giao hàng - Qu?n lý"`)

---

## ?? L?U Ý V? DATABASE

Ki?m tra d? li?u trong b?ng `BO_PHAN` và `CHUC_VU` ph?i kh?p chính xác v?i Role strings:

```sql
-- Ki?m tra Roles trong Database
SELECT 
    bp.TenBoPhan, 
    cv.TenChucVu,
    CONCAT(bp.TenBoPhan, ' - ', cv.TenChucVu) AS VaiTro
FROM BO_PHAN bp
CROSS JOIN CHUC_VU cv
ORDER BY bp.TenBoPhan, cv.TenChucVu;
```

Expected output:
```
Admin - Admin
S?n xu?t - Qu?n lý
Ki?m ??nh Ch?t l??ng - Qu?n lý
Kho - Qu?n lý
Bán hàng - Qu?n lý
Giao hàng - Qu?n lý
Giao hàng - Nhân viên
```
