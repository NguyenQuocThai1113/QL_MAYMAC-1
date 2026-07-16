# PHÂN QUY?N CHI TI?T CHO CÁC CONTROLLERS

## Danh sách 7 Roles trong h? th?ng
```
1. Admin - Admin
2. S?n xu?t - Qu?n lý
3. Ki?m ??nh Ch?t l??ng - Qu?n lý
4. Kho - Qu?n lý
5. Bán hàng - Qu?n lý
6. Giao hàng - Qu?n lý
7. Giao hàng - Nhân viên
```

---

## MODULE 1: Qu?n lý Tài kho?n (AuthController)
| API Endpoint | Phân quy?n | Ghi chú |
|--------------|------------|---------|
| POST /dangnhap | [AllowAnonymous] | Công khai |
| POST /doimatkhau | [Authorize] | T?t c? user ?ã ??ng nh?p |
| POST /datlaimatkhau | [Authorize(Roles = "Admin - Admin")] | Ch? Admin |
| GET /me | [Authorize] | T?t c? user ?ã ??ng nh?p |
| PUT /capnhatthongtin | [Authorize] | T?t c? user ?ã ??ng nh?p |

---

## MODULE 2: Qu?n lý Nhân viên (NhanVienController)
| API Endpoint | Phân quy?n | Ghi chú |
|--------------|------------|---------|
| GET / | [Authorize(Roles = "Admin - Admin")] | Ch? Admin |
| GET /{id} | [Authorize(Roles = "Admin - Admin")] | Ch? Admin |
| POST / | [Authorize(Roles = "Admin - Admin")] | Ch? Admin |
| PUT /{id} | [Authorize(Roles = "Admin - Admin")] | Ch? Admin |
| DELETE /{id} | [Authorize(Roles = "Admin - Admin")] | Ch? Admin |
| PUT /{id}/trangthai-taikhoan | [Authorize(Roles = "Admin - Admin")] | Ch? Admin |
| POST /{id}/reset-password | [Authorize(Roles = "Admin - Admin")] | Ch? Admin |

---

## MODULE 3: Qu?n lý S?n ph?m

### 3.1. Lo?i S?n ph?m (LoaiSanPhamController)
| API Endpoint | Phân quy?n | Ghi chú |
|--------------|------------|---------|
| GET / | [Authorize(Roles = "Admin - Admin, S?n xu?t - Qu?n lý, Ki?m ??nh Ch?t l??ng - Qu?n lý, Bán hàng - Qu?n lý")] | Admin + 3 QL |
| GET /{id} | [Authorize(Roles = "Admin - Admin, S?n xu?t - Qu?n lý, Ki?m ??nh Ch?t l??ng - Qu?n lý, Bán hàng - Qu?n lý")] | Admin + 3 QL |
| POST / | [Authorize(Roles = "Admin - Admin")] | Ch? Admin |
| PUT /{id} | [Authorize(Roles = "Admin - Admin")] | Ch? Admin |

### 3.2. S?n ph?m (SanPhamController)
| API Endpoint | Phân quy?n | Ghi chú |
|--------------|------------|---------|
| GET / | [Authorize(Roles = "Admin - Admin, S?n xu?t - Qu?n lý, Ki?m ??nh Ch?t l??ng - Qu?n lý, Bán hàng - Qu?n lý")] | Admin + 3 QL |
| GET /{id} | [Authorize(Roles = "Admin - Admin, S?n xu?t - Qu?n lý, Ki?m ??nh Ch?t l??ng - Qu?n lý, Bán hàng - Qu?n lý")] | Admin + 3 QL |
| POST / | [Authorize(Roles = "Admin - Admin")] | Ch? Admin |
| PUT /{id} | [Authorize(Roles = "Admin - Admin")] | Ch? Admin |

### 3.3. S?n ph?m Chi ti?t (SanPhamChiTietController)
| API Endpoint | Phân quy?n | Ghi chú |
|--------------|------------|---------|
| GET / | [Authorize(Roles = "Admin - Admin, S?n xu?t - Qu?n lý, Ki?m ??nh Ch?t l??ng - Qu?n lý, Bán hàng - Qu?n lý")] | Admin + 3 QL |
| GET /{id} | [Authorize(Roles = "Admin - Admin, S?n xu?t - Qu?n lý, Ki?m ??nh Ch?t l??ng - Qu?n lý, Bán hàng - Qu?n lý")] | Admin + 3 QL |
| POST / | [Authorize(Roles = "Admin - Admin")] | Ch? Admin |
| PUT /{id} | [Authorize(Roles = "Admin - Admin")] | Ch? Admin |
| DELETE /{id} | [Authorize(Roles = "Admin - Admin")] | Ch? Admin |

### 3.4. Lô S?n xu?t (LoSanXuatController)
| API Endpoint | Phân quy?n | Ghi chú |
|--------------|------------|---------|
| GET / | [Authorize(Roles = "Admin - Admin, S?n xu?t - Qu?n lý, Kho - Qu?n lý")] | Admin + 2 QL |
| GET /{id} | [Authorize(Roles = "Admin - Admin, S?n xu?t - Qu?n lý, Kho - Qu?n lý")] | Admin + 2 QL |
| POST / | [Authorize(Roles = "Admin - Admin")] | Ch? Admin |
| PUT /{id} | [Authorize(Roles = "Admin - Admin")] | Ch? Admin |
| DELETE /{id} | [Authorize(Roles = "Admin - Admin")] | Ch? Admin |
| PUT /{id}/trang-thai-san-xuat | [Authorize(Roles = "Admin - Admin, S?n xu?t - Qu?n lý")] | Admin + QL S?n xu?t |

### 3.5. Màu s?c (MauSacController)
| API Endpoint | Phân quy?n | Ghi chú |
|--------------|------------|---------|
| GET / | [Authorize(Roles = "Admin - Admin")] | Ch? Admin |
| GET /{id} | [Authorize(Roles = "Admin - Admin")] | Ch? Admin |
| POST / | [Authorize(Roles = "Admin - Admin")] | Ch? Admin |
| PUT /{id} | [Authorize(Roles = "Admin - Admin")] | Ch? Admin |

### 3.6. Kích th??c (KichThuocController)
| API Endpoint | Phân quy?n | Ghi chú |
|--------------|------------|---------|
| GET / | [Authorize(Roles = "Admin - Admin")] | Ch? Admin |
| GET /{id} | [Authorize(Roles = "Admin - Admin")] | Ch? Admin |
| POST / | [Authorize(Roles = "Admin - Admin")] | Ch? Admin |
| PUT /{id} | [Authorize(Roles = "Admin - Admin")] | Ch? Admin |

---

## MODULE 4: Qu?n lý Chi ti?t Lô t?n Kho

### 4.0. Chi ti?t Lô T?n Kho (ChitietLoTonKhoController)
| API Endpoint | Phân quy?n | Ghi chú |
|--------------|------------|---------|
| GET / | [Authorize(Roles = "Admin - Admin, S?n xu?t - Qu?n lý, Ki?m ??nh Ch?t l??ng - Qu?n lý, Kho - Qu?n lý, Bán hàng - Qu?n lý")] | Admin + 4 QL |
| GET /{id} | [Authorize(Roles = "Admin - Admin, S?n xu?t - Qu?n lý, Ki?m ??nh Ch?t l??ng - Qu?n lý, Kho - Qu?n lý, Bán hàng - Qu?n lý")] | Admin + 4 QL |
| PUT /{maLo}/kiem-dinh | [Authorize(Roles = "Admin - Admin, Ki?m ??nh Ch?t l??ng - Qu?n lý")] | Admin + QL Ki?m ??nh |
| PUT /{maLo}/trang-thai-kho | [Authorize(Roles = "Admin - Admin, Kho - Qu?n lý")] | Admin + QL Kho |
| POST /{maLo}/chot-lo | [Authorize(Roles = "Admin - Admin")] | **CH? ADMIN** |

### 4.1. Phi?u Nh?p Kho (PhieuNhapChitietLoController)
| API Endpoint | Phân quy?n | Ghi chú |
|--------------|------------|---------|
| GET / | [Authorize(Roles = "Admin - Admin, S?n xu?t - Qu?n lý, Ki?m ??nh Ch?t l??ng - Qu?n lý, Kho - Qu?n lý, Bán hàng - Qu?n lý, Giao hàng - Qu?n lý")] | Admin + 5 QL |
| GET /{id} | [Authorize(Roles = "Admin - Admin, S?n xu?t - Qu?n lý, Ki?m ??nh Ch?t l??ng - Qu?n lý, Kho - Qu?n lý, Bán hàng - Qu?n lý, Giao hàng - Qu?n lý")] | Admin + 5 QL |
| POST / | [Authorize(Roles = "Kho - Qu?n lý")] | **CH? QL Kho** |

### 4.2. Phi?u Xu?t Kho (PhieuXuatChitietLoController)
| API Endpoint | Phân quy?n | Ghi chú |
|--------------|------------|---------|
| GET / | [Authorize(Roles = "Admin - Admin, S?n xu?t - Qu?n lý, Ki?m ??nh Ch?t l??ng - Qu?n lý, Kho - Qu?n lý, Bán hàng - Qu?n lý, Giao hàng - Qu?n lý")] | Admin + 5 QL |
| GET /{id} | [Authorize(Roles = "Admin - Admin, S?n xu?t - Qu?n lý, Ki?m ??nh Ch?t l??ng - Qu?n lý, Kho - Qu?n lý, Bán hàng - Qu?n lý, Giao hàng - Qu?n lý")] | Admin + 5 QL |
| POST / | [Authorize(Roles = "Kho - Qu?n lý")] | **CH? QL Kho** |
| DELETE /{id} | [Authorize(Roles = "Kho - Qu?n lý")] | **CH? QL Kho** - H?y phi?u xu?t |

---

## MODULE 5: Qu?n lý Khách hàng

### 5.0. Khách hàng (KhachHangController)
| API Endpoint | Phân quy?n | Ghi chú |
|--------------|------------|---------|
| GET / | [Authorize(Roles = "Admin - Admin, Bán hàng - Qu?n lý, Giao hàng - Qu?n lý")] | Admin + 2 QL |
| GET /{id} | [Authorize(Roles = "Admin - Admin, Bán hàng - Qu?n lý, Giao hàng - Qu?n lý")] | Admin + 2 QL |
| POST / | [Authorize(Roles = "Admin - Admin, Bán hàng - Qu?n lý")] | Admin + QL Bán hàng |
| PUT /{id} | [Authorize(Roles = "Admin - Admin, Bán hàng - Qu?n lý")] | Admin + QL Bán hàng |
| DELETE /{id} | [Authorize(Roles = "Admin - Admin, Bán hàng - Qu?n lý")] | Admin + QL Bán hàng |

### 5.1. Ng??i ??i di?n (NguoiDaiDienController)
| API Endpoint | Phân quy?n | Ghi chú |
|--------------|------------|---------|
| GET / | [Authorize(Roles = "Admin - Admin, Bán hàng - Qu?n lý, Giao hàng - Qu?n lý")] | Admin + 2 QL |
| GET /{id} | [Authorize(Roles = "Admin - Admin, Bán hàng - Qu?n lý, Giao hàng - Qu?n lý")] | Admin + 2 QL |
| POST / | [Authorize(Roles = "Admin - Admin, Bán hàng - Qu?n lý")] | Admin + QL Bán hàng |
| PUT /{id} | [Authorize(Roles = "Admin - Admin, Bán hàng - Qu?n lý")] | Admin + QL Bán hàng |
| DELETE /{id} | [Authorize(Roles = "Admin - Admin, Bán hàng - Qu?n lý")] | Admin + QL Bán hàng |

### 5.2. S? ?i?n tho?i (SoDienThoaiController)
| API Endpoint | Phân quy?n | Ghi chú |
|--------------|------------|---------|
| GET / | [Authorize(Roles = "Admin - Admin, Bán hàng - Qu?n lý, Giao hàng - Qu?n lý")] | Admin + 2 QL |
| GET /{id} | [Authorize(Roles = "Admin - Admin, Bán hàng - Qu?n lý, Giao hàng - Qu?n lý")] | Admin + 2 QL |
| POST / | [Authorize(Roles = "Admin - Admin, Bán hàng - Qu?n lý")] | Admin + QL Bán hàng |
| PUT /{id} | [Authorize(Roles = "Admin - Admin, Bán hàng - Qu?n lý")] | Admin + QL Bán hàng |
| DELETE /{id} | [Authorize(Roles = "Admin - Admin, Bán hàng - Qu?n lý")] | Admin + QL Bán hàng |

### 5.3. ??a ch? (DiaChiController)
| API Endpoint | Phân quy?n | Ghi chú |
|--------------|------------|---------|
| GET / | [Authorize(Roles = "Admin - Admin, Bán hàng - Qu?n lý, Giao hàng - Qu?n lý")] | Admin + 2 QL |
| GET /{id} | [Authorize(Roles = "Admin - Admin, Bán hàng - Qu?n lý, Giao hàng - Qu?n lý")] | Admin + 2 QL |
| POST / | [Authorize(Roles = "Admin - Admin, Bán hàng - Qu?n lý")] | Admin + QL Bán hàng |
| PUT /{id} | [Authorize(Roles = "Admin - Admin, Bán hàng - Qu?n lý")] | Admin + QL Bán hàng |
| DELETE /{id} | [Authorize(Roles = "Admin - Admin, Bán hàng - Qu?n lý")] | Admin + QL Bán hàng |

---

## MODULE 6: Qu?n lý ??n ??t hàng (DonDatHangController)
| API Endpoint | Phân quy?n | Ghi chú |
|--------------|------------|---------|
| GET / | [Authorize(Roles = "Admin - Admin, Bán hàng - Qu?n lý, Kho - Qu?n lý, Giao hàng - Qu?n lý")] | Admin + 3 QL |
| GET /{id} | [Authorize(Roles = "Admin - Admin, Bán hàng - Qu?n lý, Kho - Qu?n lý, Giao hàng - Qu?n lý")] | Admin + 3 QL |
| POST / | [Authorize(Roles = "Admin - Admin, Bán hàng - Qu?n lý")] | Admin + QL Bán hàng |
| PUT /{id} | [Authorize(Roles = "Admin - Admin, Bán hàng - Qu?n lý")] | Admin + QL Bán hàng |
| PUT /{id}/duyet | [Authorize(Roles = "Admin - Admin, Bán hàng - Qu?n lý")] | Admin + QL Bán hàng |
| PUT /{id}/huy | [Authorize(Roles = "Admin - Admin, Bán hàng - Qu?n lý")] | Admin + QL Bán hàng |
| PUT /{id}/trang-thai | [Authorize(Roles = "Admin - Admin, Bán hàng - Qu?n lý")] | Admin + QL Bán hàng |

---

## MODULE 7: Qu?n lý Giao hàng (GiaoHangController)
| API Endpoint | Phân quy?n | Ghi chú |
|--------------|------------|---------|
| GET / | [Authorize(Roles = "Admin - Admin, Bán hàng - Qu?n lý, Giao hàng - Qu?n lý")] | Admin + 2 QL |
| GET /{id} | [Authorize(Roles = "Admin - Admin, Bán hàng - Qu?n lý, Giao hàng - Qu?n lý")] | Admin + 2 QL |
| POST / | [Authorize(Roles = "Giao hàng - Qu?n lý")] | **CH? QL Giao hàng** |
| PUT /{id}/trang-thai | [Authorize(Roles = "Giao hàng - Qu?n lý")] | **CH? QL Giao hàng** |

---

## MODULE PH? TR?

### B? ph?n (BoPhanController)
| API Endpoint | Phân quy?n | Ghi chú |
|--------------|------------|---------|
| GET / | [Authorize(Roles = "Admin - Admin")] | Ch? Admin |
| GET /{id} | [Authorize(Roles = "Admin - Admin")] | Ch? Admin |

### Ch?c v? (ChucVuController)
| API Endpoint | Phân quy?n | Ghi chú |
|--------------|------------|---------|
| GET / | [Authorize(Roles = "Admin - Admin")] | Ch? Admin |
| GET /{id} | [Authorize(Roles = "Admin - Admin")] | Ch? Admin |

---

## TÓM T?T PHÂN QUY?N

### Các API ch? Admin ???c truy c?p:
- Toàn b? NhanVienController
- Thêm/S?a: LoaiSanPham, SanPham, SanPhamChiTiet, MauSac, KichThuoc
- Thêm/S?a/Xóa: LoSanXuat
- **CH?T LÔ** (POST /api/chitietlotonkho/{maLo}/chot-lo)
- BoPhanController, ChucVuController

### Các API nhi?u Role cùng xem:
- **Lo?i SP, SP, SP Chi ti?t**: Admin + SX-QL + QC-QL + BH-QL
- **Lô S?n xu?t**: Admin + SX-QL + Kho-QL
- **Chi ti?t Lô T?n Kho**: Admin + SX-QL + QC-QL + Kho-QL + BH-QL
- **Phi?u Nh?p/Xu?t**: Admin + SX-QL + QC-QL + Kho-QL + BH-QL + GH-QL
- **Khách hàng, Ng??i ??i di?n, S?T, ??a ch?**: Admin + BH-QL (Xem + Giao hàng-QL)
- **??n ??t hàng**: Admin + BH-QL + Kho-QL + GH-QL
- **Giao hàng**: Admin + BH-QL + GH-QL

### Các API ch? 1 Role ??c quy?n (ngoài Admin):
- **L?p Phi?u Nh?p Kho**: Kho - Qu?n lý
- **L?p/H?y Phi?u Xu?t Kho**: Kho - Qu?n lý
- **L?p Phi?u Giao Hàng**: Giao hàng - Qu?n lý
- **??i tr?ng thái Giao hàng**: Giao hàng - Qu?n lý
