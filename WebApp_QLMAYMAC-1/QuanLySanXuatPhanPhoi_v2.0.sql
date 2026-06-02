/*==============================================================================
  HỆ THỐNG QUẢN LÝ SẢN XUẤT VÀ PHÂN PHỐI HÀNG MAY MẶC
  Database Design — Microsoft SQL Server
  Chuẩn 3NF | Version 2.0 | Ngày: 16/05/2026

  THAY ĐỔI SO VỚI v1.1:
    + Thêm bảng SanPhamChiTiet (lô sản xuất)
      — 3 FK nhân sự: NguoiSanXuatId, NguoiKiemDinhId, NguoiSuaLoiId
      — Cột tính TiLeDat (computed column)
    + Thêm bảng PhieuNhapXuatKho (3 loại phiếu)
    + Thêm bảng Kho (tồn kho theo SP+Màu+Size)
    + Thêm các Trigger bảo vệ nghiệp vụ mới (TR-08 → TR-13)
    + Thêm các Stored Procedure mới (SP-09 → SP-14)
    + Thêm View mới (V-05 → V-07)
    + Dữ liệu mẫu cho các bảng mới

  Quy trình:
    QL SX tạo lô → QL SX lập Phiếu Nhập SX → Kho tăng
    → QL KĐ nhập kết quả QC
    → (nếu có lỗi) QL SX lập Phiếu Xuất Sửa Lỗi → Kho giảm
    → QL SX lập Phiếu Nhập Sau Sửa → Kho tăng

  3NF: Mọi thuộc tính không khoá phụ thuộc trực tiếp vào khoá chính.
==============================================================================*/

USE master;
GO

IF EXISTS (SELECT name FROM sys.databases WHERE name = N'QuanLySanXuatPhanPhoi')
BEGIN
    ALTER DATABASE QuanLySanXuatPhanPhoi SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QuanLySanXuatPhanPhoi;
END
GO

CREATE DATABASE QuanLySanXuatPhanPhoi
    COLLATE Vietnamese_100_CI_AS_SC_UTF8;
GO

USE QuanLySanXuatPhanPhoi;
GO

/*==============================================================================
  PHẦN 1: TẠO BẢNG
  Thứ tự: bảng độc lập → bảng phụ thuộc (theo FK)
==============================================================================*/

-- --------------------------------------------------------------------------
-- 1.1  VaiTro
-- --------------------------------------------------------------------------
CREATE TABLE VaiTro (
    MaVaiTro  INT           NOT NULL IDENTITY(1,1),
    TenVaiTro NVARCHAR(80)  NOT NULL,
    MoTa      NVARCHAR(300) NULL,
    CONSTRAINT PK_VaiTro           PRIMARY KEY (MaVaiTro),
    CONSTRAINT UQ_VaiTro_TenVaiTro UNIQUE      (TenVaiTro)
);
GO

-- --------------------------------------------------------------------------
-- 1.2  BoPhan
-- --------------------------------------------------------------------------
CREATE TABLE BoPhan (
    MaBoPhan  INT           NOT NULL IDENTITY(1,1),
    TenBoPhan NVARCHAR(100) NOT NULL,
    MoTa      NVARCHAR(300) NULL,
    CONSTRAINT PK_BoPhan            PRIMARY KEY (MaBoPhan),
    CONSTRAINT UQ_BoPhan_TenBoPhan  UNIQUE      (TenBoPhan)
);
GO

-- --------------------------------------------------------------------------
-- 1.3  ChucVu
-- --------------------------------------------------------------------------
CREATE TABLE ChucVu (
    MaChucVu  INT           NOT NULL IDENTITY(1,1),
    TenChucVu NVARCHAR(100) NOT NULL,
    CONSTRAINT PK_ChucVu            PRIMARY KEY (MaChucVu),
    CONSTRAINT UQ_ChucVu_TenChucVu  UNIQUE      (TenChucVu)
);
GO

-- --------------------------------------------------------------------------
-- 1.4  NhanVien
-- --------------------------------------------------------------------------
CREATE TABLE NhanVien (
    MaNhanVien  INT           NOT NULL IDENTITY(1,1),
    HoTen       NVARCHAR(100) NOT NULL,
    NgaySinh    DATE          NULL,
    GioiTinh    NVARCHAR(10)  NULL,
    SoDienThoai VARCHAR(15)   NULL,
    Email       VARCHAR(150)  NULL,
    DiaChi      NVARCHAR(300) NULL,
    MaBoPhan    INT           NULL,
    MaChucVu    INT           NULL,
    TrangThai   BIT           NOT NULL DEFAULT 1,
    NgayTao     DATETIME      NOT NULL DEFAULT GETDATE(),
    NgayCapNhat DATETIME      NOT NULL DEFAULT GETDATE(),
    CONSTRAINT PK_NhanVien            PRIMARY KEY (MaNhanVien),
    CONSTRAINT FK_NhanVien_BoPhan     FOREIGN KEY (MaBoPhan) REFERENCES BoPhan(MaBoPhan),
    CONSTRAINT FK_NhanVien_ChucVu     FOREIGN KEY (MaChucVu) REFERENCES ChucVu(MaChucVu),
    CONSTRAINT CHK_NhanVien_GioiTinh  CHECK (GioiTinh IN (N'Nam', N'Nữ')),
    CONSTRAINT CHK_NhanVien_SoDT      CHECK (
        SoDienThoai IS NULL OR (
            LEN(SoDienThoai) = 10 AND
            SoDienThoai LIKE '0[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'
        )
    ),
    CONSTRAINT CHK_NhanVien_Email     CHECK (
        Email IS NULL OR (Email LIKE '%_@_%.__%' AND LEN(Email) <= 150)
    ),
    CONSTRAINT CHK_NhanVien_NgaySinh  CHECK (
        NgaySinh IS NULL OR (NgaySinh <= CAST(GETDATE() AS DATE) AND NgaySinh >= '1900-01-01')
    ),
    CONSTRAINT UQ_NhanVien_Email      UNIQUE (Email)
);
GO

-- --------------------------------------------------------------------------
-- 1.5  TaiKhoan
-- --------------------------------------------------------------------------
CREATE TABLE TaiKhoan (
    MaTaiKhoan  INT          NOT NULL IDENTITY(1,1),
    MaNhanVien  INT          NOT NULL,
    TenDangNhap VARCHAR(50)  NOT NULL,
    MatKhau     VARCHAR(256) NOT NULL,
    MaVaiTro    INT          NOT NULL,
    TrangThai   TINYINT      NOT NULL DEFAULT 1,
    NgayTao     DATETIME     NOT NULL DEFAULT GETDATE(),
    NgayCapNhat DATETIME     NOT NULL DEFAULT GETDATE(),
    CONSTRAINT PK_TaiKhoan              PRIMARY KEY (MaTaiKhoan),
    CONSTRAINT FK_TaiKhoan_NhanVien     FOREIGN KEY (MaNhanVien) REFERENCES NhanVien(MaNhanVien),
    CONSTRAINT FK_TaiKhoan_VaiTro       FOREIGN KEY (MaVaiTro)   REFERENCES VaiTro(MaVaiTro),
    CONSTRAINT UQ_TaiKhoan_NhanVien     UNIQUE (MaNhanVien),
    CONSTRAINT UQ_TaiKhoan_TenDangNhap  UNIQUE (TenDangNhap),
    CONSTRAINT CHK_TaiKhoan_TrangThai   CHECK (TrangThai IN (0, 1)),
    CONSTRAINT CHK_TaiKhoan_TenDangNhap CHECK (
        LEN(TenDangNhap) >= 4 AND TenDangNhap NOT LIKE '% %'
    ),
    CONSTRAINT CHK_TaiKhoan_MatKhau     CHECK (LEN(MatKhau) >= 32)
);
GO

-- --------------------------------------------------------------------------
-- 1.6  LoaiSanPham
-- --------------------------------------------------------------------------
CREATE TABLE LoaiSanPham (
    MaLoai    INT           NOT NULL IDENTITY(1,1),
    TenLoai   NVARCHAR(100) NOT NULL,
    MoTa      NVARCHAR(300) NULL,
    TrangThai BIT           NOT NULL DEFAULT 1,
    NgayTao   DATETIME      NOT NULL DEFAULT GETDATE(),
    CONSTRAINT PK_LoaiSanPham         PRIMARY KEY (MaLoai),
    CONSTRAINT UQ_LoaiSanPham_TenLoai UNIQUE      (TenLoai)
);
GO

-- --------------------------------------------------------------------------
-- 1.7  SanPham
-- --------------------------------------------------------------------------
CREATE TABLE SanPham (
    MaSanPham   INT           NOT NULL IDENTITY(1,1),
    TenSanPham  NVARCHAR(150) NOT NULL,
    MaLoai      INT           NOT NULL,
    MoTa        NVARCHAR(500) NULL,
    DonViTinh   NVARCHAR(30)  NOT NULL DEFAULT N'Cái',
    TrangThai   BIT           NOT NULL DEFAULT 1,
    NgayTao     DATETIME      NOT NULL DEFAULT GETDATE(),
    NgayCapNhat DATETIME      NOT NULL DEFAULT GETDATE(),
    CONSTRAINT PK_SanPham           PRIMARY KEY (MaSanPham),
    CONSTRAINT FK_SanPham_LoaiSP    FOREIGN KEY (MaLoai) REFERENCES LoaiSanPham(MaLoai),
    CONSTRAINT UQ_SanPham_TenMaLoai UNIQUE (TenSanPham, MaLoai)
);
GO

-- --------------------------------------------------------------------------
-- 1.8  MauSac
-- --------------------------------------------------------------------------
CREATE TABLE MauSac (
    MaMau  INT          NOT NULL IDENTITY(1,1),
    TenMau NVARCHAR(50) NOT NULL,
    MaHex  CHAR(7)      NULL,
    CONSTRAINT PK_MauSac        PRIMARY KEY (MaMau),
    CONSTRAINT UQ_MauSac_TenMau UNIQUE      (TenMau),
    CONSTRAINT CHK_MauSac_MaHex CHECK (
        MaHex IS NULL OR (
            LEN(MaHex) = 7 AND
            MaHex LIKE '#[0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f]'
        )
    )
);
GO

-- --------------------------------------------------------------------------
-- 1.9  KichThuoc
-- --------------------------------------------------------------------------
CREATE TABLE KichThuoc (
    MaSize  INT          NOT NULL IDENTITY(1,1),
    TenSize NVARCHAR(20) NOT NULL,
    CONSTRAINT PK_KichThuoc         PRIMARY KEY (MaSize),
    CONSTRAINT UQ_KichThuoc_TenSize UNIQUE      (TenSize)
);
GO

-- --------------------------------------------------------------------------
-- 1.10  SanPham_MauSac  (N-N: Sản phẩm — Màu sắc)
-- --------------------------------------------------------------------------
CREATE TABLE SanPham_MauSac (
    MaSanPham INT NOT NULL,
    MaMau     INT NOT NULL,
    CONSTRAINT PK_SanPham_MauSac PRIMARY KEY (MaSanPham, MaMau),
    CONSTRAINT FK_SPMau_SanPham  FOREIGN KEY (MaSanPham) REFERENCES SanPham(MaSanPham),
    CONSTRAINT FK_SPMau_MauSac   FOREIGN KEY (MaMau)     REFERENCES MauSac(MaMau)
);
GO

-- --------------------------------------------------------------------------
-- 1.11  SanPham_KichThuoc  (N-N: Sản phẩm — Kích thước)
-- --------------------------------------------------------------------------
CREATE TABLE SanPham_KichThuoc (
    MaSanPham INT NOT NULL,
    MaSize    INT NOT NULL,
    CONSTRAINT PK_SanPham_KichThuoc PRIMARY KEY (MaSanPham, MaSize),
    CONSTRAINT FK_SPSize_SanPham    FOREIGN KEY (MaSanPham) REFERENCES SanPham(MaSanPham),
    CONSTRAINT FK_SPSize_KichThuoc  FOREIGN KEY (MaSize)    REFERENCES KichThuoc(MaSize)
);
GO

-- --------------------------------------------------------------------------
-- 1.12  SanPhamChiTiet  (Lô sản xuất)
--
--  Thiết kế:
--    - Mỗi dòng = 1 lô sản xuất theo (SanPham + Màu + Size + NgaySanXuat).
--    - 3 FK nhân sự: NguoiSanXuatId (bắt buộc), NguoiKiemDinhId (nullable),
--                   NguoiSuaLoiId (nullable).
--    - TiLeDat là computed column (persisted) — không lưu thủ công.
--    - SoLuongDat / SoLuongKhongDat mặc định NULL (chưa QC).
--      NULL ≠ 0: NULL = chưa QC; 0 = đã QC nhưng không có đạt / không lỗi.
--    - Ràng buộc Màu & Size phải nằm trong danh sách đã gán cho SanPham
--      được thực thi bằng TR-08 (trigger AFTER INSERT, UPDATE).
--
--  3NF: TiLeDat phụ thuộc hoàn toàn vào SoLuongDat và SoLuongSanXuat
--       → dùng computed column, không lưu thủ công, không vi phạm 3NF.
-- --------------------------------------------------------------------------
CREATE TABLE SanPhamChiTiet (
    MaChiTiet          INT           NOT NULL IDENTITY(1,1),
    MaSanPham          INT           NOT NULL,
    MaMau              INT           NOT NULL,
    MaSize             INT           NOT NULL,
    NgaySanXuat        DATE          NOT NULL,
    SoLuongSanXuat     INT           NOT NULL,
    SoLuongDat         INT           NULL,   -- NULL = chưa QC
    SoLuongKhongDat    INT           NULL,   -- NULL = chưa QC
    TiLeDat AS (
        CASE
            WHEN SoLuongDat IS NOT NULL AND SoLuongSanXuat > 0
            THEN CAST(SoLuongDat * 100.0 / SoLuongSanXuat AS DECIMAL(5,2))
            ELSE NULL
        END
    ) PERSISTED,
    TrangThaiKiemDinh  NVARCHAR(30)  NOT NULL DEFAULT N'Chờ kiểm định',
    NguoiSanXuatId     INT           NOT NULL,   -- FK → NhanVien (bắt buộc)
    NguoiKiemDinhId    INT           NULL,        -- FK → NhanVien (gán khi QC)
    NguoiSuaLoiId      INT           NULL,        -- FK → NhanVien (gán khi xuất sửa)
    GhiChu             NVARCHAR(500) NULL,
    NgayTao            DATETIME      NOT NULL DEFAULT GETDATE(),
    NgayCapNhat        DATETIME      NOT NULL DEFAULT GETDATE(),

    CONSTRAINT PK_SanPhamChiTiet               PRIMARY KEY (MaChiTiet),
    CONSTRAINT FK_SPCT_SanPham                 FOREIGN KEY (MaSanPham)       REFERENCES SanPham(MaSanPham),
    CONSTRAINT FK_SPCT_MauSac                  FOREIGN KEY (MaMau)           REFERENCES MauSac(MaMau),
    CONSTRAINT FK_SPCT_KichThuoc               FOREIGN KEY (MaSize)          REFERENCES KichThuoc(MaSize),
    CONSTRAINT FK_SPCT_NguoiSanXuat            FOREIGN KEY (NguoiSanXuatId)  REFERENCES NhanVien(MaNhanVien),
    CONSTRAINT FK_SPCT_NguoiKiemDinh           FOREIGN KEY (NguoiKiemDinhId) REFERENCES NhanVien(MaNhanVien),
    CONSTRAINT FK_SPCT_NguoiSuaLoi             FOREIGN KEY (NguoiSuaLoiId)   REFERENCES NhanVien(MaNhanVien),

    CONSTRAINT CHK_SPCT_SoLuongSanXuat         CHECK (SoLuongSanXuat > 0),
    CONSTRAINT CHK_SPCT_SoLuongDat             CHECK (SoLuongDat IS NULL OR SoLuongDat >= 0),
    CONSTRAINT CHK_SPCT_SoLuongKhongDat        CHECK (SoLuongKhongDat IS NULL OR SoLuongKhongDat >= 0),
    CONSTRAINT CHK_SPCT_SoLuongTong            CHECK (
        SoLuongDat IS NULL OR SoLuongKhongDat IS NULL OR
        (SoLuongDat + SoLuongKhongDat <= SoLuongSanXuat)
    ),
    CONSTRAINT CHK_SPCT_TrangThaiKiemDinh      CHECK (
        TrangThaiKiemDinh IN (N'Chờ kiểm định', N'Đã kiểm định')
    )
);
GO

-- --------------------------------------------------------------------------
-- 1.13  Kho  (Tồn kho theo SP + Màu + Size)
--
--  Thiết kế:
--    - Mỗi dòng = 1 cấu hình (SanPham + Màu + Size), UNIQUE constraint.
--    - SoLuongTon được cập nhật tự động bởi TR-12 (trigger trên PhieuNhapXuatKho).
--    - SoLuongTon không được âm — bảo vệ bởi CHK và TR-12.
-- --------------------------------------------------------------------------
CREATE TABLE Kho (
    MaKho       INT NOT NULL IDENTITY(1,1),
    MaSanPham   INT NOT NULL,
    MaMau       INT NOT NULL,
    MaSize      INT NOT NULL,
    SoLuongTon  INT NOT NULL DEFAULT 0,

    CONSTRAINT PK_Kho              PRIMARY KEY (MaKho),
    CONSTRAINT FK_Kho_SanPham      FOREIGN KEY (MaSanPham) REFERENCES SanPham(MaSanPham),
    CONSTRAINT FK_Kho_MauSac       FOREIGN KEY (MaMau)     REFERENCES MauSac(MaMau),
    CONSTRAINT FK_Kho_KichThuoc    FOREIGN KEY (MaSize)    REFERENCES KichThuoc(MaSize),
    CONSTRAINT UQ_Kho_CauHinh      UNIQUE (MaSanPham, MaMau, MaSize),
    CONSTRAINT CHK_Kho_SoLuongTon  CHECK (SoLuongTon >= 0)
);
GO

-- --------------------------------------------------------------------------
-- 1.14  PhieuNhapXuatKho  (Phiếu giao dịch kho)
--
--  Thiết kế:
--    - Mỗi dòng = 1 phiếu giao dịch kho của 1 lô (SanPhamChiTiet).
--    - LoaiPhieu: 3 giá trị cố định, kiểm soát bằng CHECK.
--    - NguoiLapId gán tự động từ ứng dụng (không nhập tay).
--    - Trigger TR-12 tự cập nhật bảng Kho sau mỗi INSERT phiếu.
--    - Trigger TR-09 → TR-11 kiểm tra điều kiện nghiệp vụ trước khi lập phiếu.
-- --------------------------------------------------------------------------
CREATE TABLE PhieuNhapXuatKho (
    MaPhieu           INT           NOT NULL IDENTITY(1,1),
    MaChiTiet         INT           NOT NULL,   -- FK → SanPhamChiTiet
    LoaiPhieu         NVARCHAR(30)  NOT NULL,
    SoLuong           INT           NOT NULL,
    NgayLap           DATE          NOT NULL DEFAULT CAST(GETDATE() AS DATE),
    NguoiLapId        INT           NOT NULL,   -- FK → NhanVien
    GhiChu            NVARCHAR(500) NULL,

    CONSTRAINT PK_PhieuNhapXuatKho        PRIMARY KEY (MaPhieu),
    CONSTRAINT FK_Phieu_SanPhamChiTiet    FOREIGN KEY (MaChiTiet)  REFERENCES SanPhamChiTiet(MaChiTiet),
    CONSTRAINT FK_Phieu_NguoiLap          FOREIGN KEY (NguoiLapId) REFERENCES NhanVien(MaNhanVien),
    CONSTRAINT CHK_Phieu_LoaiPhieu        CHECK (
        LoaiPhieu IN (N'Nhập sản xuất', N'Xuất sửa lỗi', N'Nhập sau sửa lỗi')
    ),
    CONSTRAINT CHK_Phieu_SoLuong          CHECK (SoLuong > 0)
);
GO

/*==============================================================================
  PHẦN 2: INDEX
==============================================================================*/

-- Index từ v1.1 (giữ nguyên)
CREATE NONCLUSTERED INDEX IX_NhanVien_HoTen       ON NhanVien  (HoTen);
CREATE NONCLUSTERED INDEX IX_NhanVien_BoPhan      ON NhanVien  (MaBoPhan);
CREATE NONCLUSTERED INDEX IX_NhanVien_ChucVu      ON NhanVien  (MaChucVu);
CREATE NONCLUSTERED INDEX IX_TaiKhoan_TenDangNhap ON TaiKhoan  (TenDangNhap);
CREATE NONCLUSTERED INDEX IX_SanPham_MaLoai       ON SanPham   (MaLoai);
CREATE NONCLUSTERED INDEX IX_SanPham_TenSanPham   ON SanPham   (TenSanPham);

-- Index mới cho v2.0
CREATE NONCLUSTERED INDEX IX_SPCT_SanPham         ON SanPhamChiTiet (MaSanPham);
CREATE NONCLUSTERED INDEX IX_SPCT_TrangThai       ON SanPhamChiTiet (TrangThaiKiemDinh);
CREATE NONCLUSTERED INDEX IX_SPCT_NgaySanXuat     ON SanPhamChiTiet (NgaySanXuat);
CREATE NONCLUSTERED INDEX IX_SPCT_NguoiSanXuat    ON SanPhamChiTiet (NguoiSanXuatId);
CREATE NONCLUSTERED INDEX IX_Phieu_MaChiTiet      ON PhieuNhapXuatKho (MaChiTiet);
CREATE NONCLUSTERED INDEX IX_Phieu_LoaiPhieu      ON PhieuNhapXuatKho (LoaiPhieu);
CREATE NONCLUSTERED INDEX IX_Phieu_NgayLap        ON PhieuNhapXuatKho (NgayLap);
CREATE NONCLUSTERED INDEX IX_Kho_CauHinh          ON Kho (MaSanPham, MaMau, MaSize);
GO

/*==============================================================================
  PHẦN 3: TRIGGER
==============================================================================*/

-- --------------------------------------------------------------------------
-- TR-01: Ngăn xoá LoaiSanPham khi còn SanPham thuộc loại đó.
-- --------------------------------------------------------------------------
CREATE TRIGGER TR_LoaiSanPham_KiemTraTruocKhiXoa
ON LoaiSanPham
INSTEAD OF DELETE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1 FROM SanPham sp INNER JOIN deleted d ON sp.MaLoai = d.MaLoai
    )
    BEGIN
        RAISERROR(N'[TR-01] Không thể xoá loại sản phẩm vì vẫn còn sản phẩm thuộc loại này.', 16, 1);
        RETURN;
    END
    DELETE FROM LoaiSanPham WHERE MaLoai IN (SELECT MaLoai FROM deleted);
END;
GO

-- --------------------------------------------------------------------------
-- TR-02: Ngăn xoá NhanVien khi tài khoản vẫn đang hoạt động.
-- --------------------------------------------------------------------------
CREATE TRIGGER TR_NhanVien_KiemTraTruocKhiXoa
ON NhanVien
INSTEAD OF DELETE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1 FROM TaiKhoan tk INNER JOIN deleted d ON tk.MaNhanVien = d.MaNhanVien
        WHERE tk.TrangThai = 1
    )
    BEGIN
        RAISERROR(N'[TR-02] Không thể xoá nhân viên khi tài khoản vẫn đang hoạt động.', 16, 1);
        RETURN;
    END
    DELETE FROM TaiKhoan WHERE MaNhanVien IN (SELECT MaNhanVien FROM deleted);
    DELETE FROM NhanVien WHERE MaNhanVien IN (SELECT MaNhanVien FROM deleted);
END;
GO

-- --------------------------------------------------------------------------
-- TR-03: Bảo vệ Admin cuối cùng — không cho khoá.
-- --------------------------------------------------------------------------
CREATE TRIGGER TR_TaiKhoan_BaoVeAdminCuoi
ON TaiKhoan
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT UPDATE(TrangThai) RETURN;

    DECLARE @MaVaiTroAdmin INT;
    SELECT @MaVaiTroAdmin = MaVaiTro FROM VaiTro WHERE TenVaiTro = N'Admin';
    IF @MaVaiTroAdmin IS NULL RETURN;

    IF NOT EXISTS (
        SELECT 1 FROM TaiKhoan WHERE MaVaiTro = @MaVaiTroAdmin AND TrangThai = 1
    )
    BEGIN
        RAISERROR(N'[TR-03] Không thể khoá tài khoản Admin cuối cùng.', 16, 1);
        ROLLBACK TRANSACTION;
    END
END;
GO

-- --------------------------------------------------------------------------
-- TR-04: Tự động cập nhật NgayCapNhat — NhanVien.
-- --------------------------------------------------------------------------
CREATE TRIGGER TR_NhanVien_CapNhatThoiGian
ON NhanVien
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT UPDATE(HoTen) AND NOT UPDATE(NgaySinh) AND NOT UPDATE(GioiTinh)
    AND NOT UPDATE(SoDienThoai) AND NOT UPDATE(Email) AND NOT UPDATE(DiaChi)
    AND NOT UPDATE(MaBoPhan) AND NOT UPDATE(MaChucVu) AND NOT UPDATE(TrangThai)
        RETURN;
    UPDATE NhanVien SET NgayCapNhat = GETDATE()
    WHERE MaNhanVien IN (SELECT MaNhanVien FROM inserted);
END;
GO

-- --------------------------------------------------------------------------
-- TR-05: Tự động cập nhật NgayCapNhat — TaiKhoan.
-- --------------------------------------------------------------------------
CREATE TRIGGER TR_TaiKhoan_CapNhatThoiGian
ON TaiKhoan
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT UPDATE(MatKhau) AND NOT UPDATE(MaVaiTro)
    AND NOT UPDATE(TrangThai) AND NOT UPDATE(TenDangNhap)
        RETURN;
    UPDATE TaiKhoan SET NgayCapNhat = GETDATE()
    WHERE MaTaiKhoan IN (SELECT MaTaiKhoan FROM inserted);
END;
GO

-- --------------------------------------------------------------------------
-- TR-06: Tự động cập nhật NgayCapNhat — SanPham.
-- --------------------------------------------------------------------------
CREATE TRIGGER TR_SanPham_CapNhatThoiGian
ON SanPham
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT UPDATE(TenSanPham) AND NOT UPDATE(MaLoai) AND NOT UPDATE(MoTa)
    AND NOT UPDATE(DonViTinh) AND NOT UPDATE(TrangThai)
        RETURN;
    UPDATE SanPham SET NgayCapNhat = GETDATE()
    WHERE MaSanPham IN (SELECT MaSanPham FROM inserted);
END;
GO

-- --------------------------------------------------------------------------
-- TR-07: Ngăn tạo tài khoản cho nhân viên đã nghỉ (TrangThai = 0).
-- --------------------------------------------------------------------------
CREATE TRIGGER TR_TaiKhoan_KiemTraNhanVienConLam
ON TaiKhoan
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1 FROM NhanVien nv INNER JOIN inserted i ON nv.MaNhanVien = i.MaNhanVien
        WHERE nv.TrangThai = 0
    )
    BEGIN
        RAISERROR(N'[TR-07] Không thể tạo tài khoản cho nhân viên đã nghỉ việc.', 16, 1);
        ROLLBACK TRANSACTION;
    END
END;
GO

-- --------------------------------------------------------------------------
-- TR-08: Kiểm tra Màu + Size trong lô phải thuộc danh sách đã gán cho SP.
--        Nghiệp vụ: Không được tạo lô với màu/size chưa gán cho sản phẩm.
--        Ví dụ: Không tạo lô "Áo Polo Nam - Size 28" nếu SP chưa có size 28.
-- --------------------------------------------------------------------------
CREATE TRIGGER TR_SPCT_KiemTraMauVaSize
ON SanPhamChiTiet
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- Kiểm tra Màu sắc
    IF EXISTS (
        SELECT 1 FROM inserted i
        WHERE NOT EXISTS (
            SELECT 1 FROM SanPham_MauSac
            WHERE MaSanPham = i.MaSanPham AND MaMau = i.MaMau
        )
    )
    BEGIN
        RAISERROR(N'[TR-08] Màu sắc này chưa được gán cho sản phẩm. Vui lòng gán màu trước khi tạo lô.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END

    -- Kiểm tra Kích thước
    IF EXISTS (
        SELECT 1 FROM inserted i
        WHERE NOT EXISTS (
            SELECT 1 FROM SanPham_KichThuoc
            WHERE MaSanPham = i.MaSanPham AND MaSize = i.MaSize
        )
    )
    BEGIN
        RAISERROR(N'[TR-08] Kích thước này chưa được gán cho sản phẩm. Vui lòng gán size trước khi tạo lô.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END
END;
GO

-- --------------------------------------------------------------------------
-- TR-09: Kiểm tra điều kiện phiếu "Nhập sản xuất":
--        Mỗi lô chỉ được lập 1 phiếu loại này.
-- --------------------------------------------------------------------------
CREATE TRIGGER TR_Phieu_KiemTraNhapSanXuat
ON PhieuNhapXuatKho
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1 FROM inserted i
        WHERE i.LoaiPhieu = N'Nhập sản xuất'
          AND (
              SELECT COUNT(*) FROM PhieuNhapXuatKho
              WHERE MaChiTiet = i.MaChiTiet AND LoaiPhieu = N'Nhập sản xuất'
          ) > 1
    )
    BEGIN
        RAISERROR(N'[TR-09] Mỗi lô sản xuất chỉ được lập 1 phiếu "Nhập sản xuất".', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END
END;
GO

-- --------------------------------------------------------------------------
-- TR-10: Kiểm tra điều kiện phiếu "Xuất sửa lỗi":
--        Lô phải "Đã kiểm định" + SoLuongKhongDat > 0 +
--        Tổng xuất không vượt SoLuongKhongDat.
-- --------------------------------------------------------------------------
CREATE TRIGGER TR_Phieu_KiemTraXuatSuaLoi
ON PhieuNhapXuatKho
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM inserted WHERE LoaiPhieu = N'Xuất sửa lỗi') RETURN;

    -- Lô phải "Đã kiểm định" và có hàng lỗi
    IF EXISTS (
        SELECT 1 FROM inserted i
        INNER JOIN SanPhamChiTiet spct ON spct.MaChiTiet = i.MaChiTiet
        WHERE i.LoaiPhieu = N'Xuất sửa lỗi'
          AND (
              spct.TrangThaiKiemDinh <> N'Đã kiểm định'
              OR ISNULL(spct.SoLuongKhongDat, 0) = 0
          )
    )
    BEGIN
        RAISERROR(N'[TR-10] Phiếu "Xuất sửa lỗi" chỉ lập được khi lô đã kiểm định và có hàng lỗi (SoLuongKhongDat > 0).', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END

    -- Tổng xuất không vượt SoLuongKhongDat
    IF EXISTS (
        SELECT 1
        FROM inserted i
        INNER JOIN SanPhamChiTiet spct ON spct.MaChiTiet = i.MaChiTiet
        WHERE i.LoaiPhieu = N'Xuất sửa lỗi'
          AND (
              SELECT ISNULL(SUM(SoLuong), 0)
              FROM PhieuNhapXuatKho
              WHERE MaChiTiet = i.MaChiTiet AND LoaiPhieu = N'Xuất sửa lỗi'
          ) > spct.SoLuongKhongDat
    )
    BEGIN
        RAISERROR(N'[TR-10] Tổng số lượng xuất sửa lỗi vượt quá SoLuongKhongDat của lô.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END
END;
GO

-- --------------------------------------------------------------------------
-- TR-11: Kiểm tra điều kiện phiếu "Nhập sau sửa lỗi":
--        Phải có phiếu "Xuất sửa lỗi" + tổng nhập <= tổng đã xuất sửa.
-- --------------------------------------------------------------------------
CREATE TRIGGER TR_Phieu_KiemTraNhapSauSua
ON PhieuNhapXuatKho
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM inserted WHERE LoaiPhieu = N'Nhập sau sửa lỗi') RETURN;

    -- Phải có phiếu xuất sửa lỗi trước
    IF EXISTS (
        SELECT 1 FROM inserted i
        WHERE i.LoaiPhieu = N'Nhập sau sửa lỗi'
          AND NOT EXISTS (
              SELECT 1 FROM PhieuNhapXuatKho
              WHERE MaChiTiet = i.MaChiTiet AND LoaiPhieu = N'Xuất sửa lỗi'
          )
    )
    BEGIN
        RAISERROR(N'[TR-11] Phiếu "Nhập sau sửa lỗi" chỉ lập được sau khi có phiếu "Xuất sửa lỗi".', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END

    -- Tổng nhập sau sửa không vượt tổng đã xuất sửa
    IF EXISTS (
        SELECT 1 FROM inserted i
        WHERE i.LoaiPhieu = N'Nhập sau sửa lỗi'
          AND (
              SELECT ISNULL(SUM(SoLuong), 0)
              FROM PhieuNhapXuatKho
              WHERE MaChiTiet = i.MaChiTiet AND LoaiPhieu = N'Nhập sau sửa lỗi'
          ) > (
              SELECT ISNULL(SUM(SoLuong), 0)
              FROM PhieuNhapXuatKho
              WHERE MaChiTiet = i.MaChiTiet AND LoaiPhieu = N'Xuất sửa lỗi'
          )
    )
    BEGIN
        RAISERROR(N'[TR-11] Tổng số lượng nhập sau sửa vượt quá tổng đã xuất để sửa.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END
END;
GO

-- --------------------------------------------------------------------------
-- TR-12: Tự động cập nhật bảng Kho sau mỗi phiếu nhập/xuất.
--        - Phiếu Nhập (Nhập sản xuất / Nhập sau sửa lỗi): SoLuongTon += SoLuong
--        - Phiếu Xuất (Xuất sửa lỗi):                     SoLuongTon -= SoLuong
--        - Tạo dòng Kho mới nếu cấu hình (SP+Màu+Size) chưa tồn tại.
--        - Chặn nếu SoLuongTon xuống âm.
-- --------------------------------------------------------------------------
CREATE TRIGGER TR_Phieu_CapNhatKho
ON PhieuNhapXuatKho
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @MaChiTiet  INT,
            @LoaiPhieu  NVARCHAR(30),
            @SoLuong    INT,
            @MaSanPham  INT,
            @MaMau      INT,
            @MaSize     INT,
            @MaKho      INT,
            @TonHienTai INT;

    -- Xử lý từng phiếu (trường hợp batch insert nhiều dòng)
    DECLARE cur CURSOR LOCAL FAST_FORWARD FOR
        SELECT i.MaChiTiet, i.LoaiPhieu, i.SoLuong,
               spct.MaSanPham, spct.MaMau, spct.MaSize
        FROM   inserted i
               INNER JOIN SanPhamChiTiet spct ON spct.MaChiTiet = i.MaChiTiet;

    OPEN cur;
    FETCH NEXT FROM cur INTO @MaChiTiet, @LoaiPhieu, @SoLuong, @MaSanPham, @MaMau, @MaSize;

    WHILE @@FETCH_STATUS = 0
    BEGIN
        -- Kiểm tra dòng Kho đã tồn tại chưa
        SELECT @MaKho = MaKho, @TonHienTai = SoLuongTon
        FROM   Kho
        WHERE  MaSanPham = @MaSanPham AND MaMau = @MaMau AND MaSize = @MaSize;

        IF @MaKho IS NULL
        BEGIN
            -- Tạo dòng Kho mới (chỉ với phiếu Nhập)
            IF @LoaiPhieu IN (N'Nhập sản xuất', N'Nhập sau sửa lỗi')
            BEGIN
                INSERT INTO Kho (MaSanPham, MaMau, MaSize, SoLuongTon)
                VALUES (@MaSanPham, @MaMau, @MaSize, @SoLuong);
            END
            ELSE
            BEGIN
                RAISERROR(N'[TR-12] Không thể xuất kho vì chưa có tồn kho cho cấu hình này.', 16, 1);
                CLOSE cur; DEALLOCATE cur;
                ROLLBACK TRANSACTION;
                RETURN;
            END
        END
        ELSE
        BEGIN
            -- Cập nhật tồn kho
            IF @LoaiPhieu IN (N'Nhập sản xuất', N'Nhập sau sửa lỗi')
            BEGIN
                UPDATE Kho SET SoLuongTon = SoLuongTon + @SoLuong
                WHERE  MaKho = @MaKho;
            END
            ELSE IF @LoaiPhieu = N'Xuất sửa lỗi'
            BEGIN
                -- Kiểm tra tồn kho không âm
                IF @TonHienTai - @SoLuong < 0
                BEGIN
                    RAISERROR(N'[TR-12] Xuất kho vượt quá tồn kho hiện tại (SoLuongTon sẽ âm).', 16, 1);
                    CLOSE cur; DEALLOCATE cur;
                    ROLLBACK TRANSACTION;
                    RETURN;
                END
                UPDATE Kho SET SoLuongTon = SoLuongTon - @SoLuong
                WHERE  MaKho = @MaKho;
            END
        END

        -- Reset biến cho vòng lặp tiếp theo
        SET @MaKho = NULL; SET @TonHienTai = NULL;

        FETCH NEXT FROM cur INTO @MaChiTiet, @LoaiPhieu, @SoLuong, @MaSanPham, @MaMau, @MaSize;
    END

    CLOSE cur; DEALLOCATE cur;
END;
GO

-- --------------------------------------------------------------------------
-- TR-13: Ngăn cập nhật SoLuongDat/SoLuongKhongDat sau khi đã "Đã kiểm định".
--        Và tự cập nhật NgayCapNhat khi SanPhamChiTiet được cập nhật.
-- --------------------------------------------------------------------------
CREATE TRIGGER TR_SPCT_BaoVeKetQuaQC
ON SanPhamChiTiet
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- Ngăn sửa kết quả QC sau khi đã kiểm định
    IF (UPDATE(SoLuongDat) OR UPDATE(SoLuongKhongDat) OR UPDATE(TrangThaiKiemDinh))
    BEGIN
        IF EXISTS (
            SELECT 1 FROM deleted d
            WHERE d.TrangThaiKiemDinh = N'Đã kiểm định'
              AND (
                  UPDATE(SoLuongDat) OR UPDATE(SoLuongKhongDat)
              )
        )
        BEGIN
            RAISERROR(N'[TR-13] Không thể sửa kết quả QC (SoLuongDat/SoLuongKhongDat) khi lô đã "Đã kiểm định".', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END
    END

    -- Cập nhật NgayCapNhat
    UPDATE SanPhamChiTiet SET NgayCapNhat = GETDATE()
    WHERE  MaChiTiet IN (SELECT MaChiTiet FROM inserted);
END;
GO

/*==============================================================================
  PHẦN 4: STORED PROCEDURES
==============================================================================*/

-- ---- Giữ nguyên từ v1.1 ----

CREATE PROCEDURE SP_DangNhap
    @TenDangNhap VARCHAR(50),
    @MatKhauHash VARCHAR(256)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @TrangThai TINYINT;
    SELECT @TrangThai = TrangThai FROM TaiKhoan
    WHERE TenDangNhap = @TenDangNhap AND MatKhau = @MatKhauHash;

    IF @TrangThai IS NULL
    BEGIN SELECT 0 AS KetQua, N'Tên đăng nhập hoặc mật khẩu không đúng.' AS ThongBao; RETURN; END
    IF @TrangThai = 0
    BEGIN SELECT 0 AS KetQua, N'Tài khoản đã bị khoá. Vui lòng liên hệ Admin.' AS ThongBao; RETURN; END

    SELECT 1 AS KetQua, N'Đăng nhập thành công.' AS ThongBao,
        tk.MaTaiKhoan, tk.TenDangNhap,
        nv.MaNhanVien, nv.HoTen,
        bp.TenBoPhan, cv.TenChucVu, vt.TenVaiTro
    FROM   TaiKhoan tk
           INNER JOIN NhanVien nv ON tk.MaNhanVien = nv.MaNhanVien
           INNER JOIN VaiTro   vt ON tk.MaVaiTro   = vt.MaVaiTro
           LEFT  JOIN BoPhan   bp ON nv.MaBoPhan   = bp.MaBoPhan
           LEFT  JOIN ChucVu   cv ON nv.MaChucVu   = cv.MaChucVu
    WHERE  tk.TenDangNhap = @TenDangNhap AND tk.MatKhau = @MatKhauHash;
END;
GO

CREATE PROCEDURE SP_DoiMatKhau
    @MaTaiKhoan INT, @MatKhauCuHash VARCHAR(256), @MatKhauMoiHash VARCHAR(256)
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM TaiKhoan WHERE MaTaiKhoan = @MaTaiKhoan AND MatKhau = @MatKhauCuHash)
    BEGIN SELECT 0 AS KetQua, N'Mật khẩu hiện tại không đúng.' AS ThongBao; RETURN; END
    IF @MatKhauMoiHash = @MatKhauCuHash
    BEGIN SELECT 0 AS KetQua, N'Mật khẩu mới phải khác mật khẩu hiện tại.' AS ThongBao; RETURN; END
    UPDATE TaiKhoan SET MatKhau = @MatKhauMoiHash WHERE MaTaiKhoan = @MaTaiKhoan;
    SELECT 1 AS KetQua, N'Đổi mật khẩu thành công.' AS ThongBao;
END;
GO

CREATE PROCEDURE SP_DoiTrangThaiTaiKhoan
    @MaTaiKhoan INT, @TrangThaiMoi TINYINT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM TaiKhoan WHERE MaTaiKhoan = @MaTaiKhoan)
    BEGIN SELECT 0 AS KetQua, N'Tài khoản không tồn tại.' AS ThongBao; RETURN; END
    UPDATE TaiKhoan SET TrangThai = @TrangThaiMoi WHERE MaTaiKhoan = @MaTaiKhoan;
    SELECT 1 AS KetQua,
        CASE @TrangThaiMoi WHEN 0 THEN N'Tài khoản đã bị khoá.' ELSE N'Tài khoản đã được mở khoá.' END AS ThongBao;
END;
GO

CREATE PROCEDURE SP_DatLaiMatKhau
    @MaTaiKhoan INT, @MatKhauTamThoiHash VARCHAR(256)
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM TaiKhoan WHERE MaTaiKhoan = @MaTaiKhoan)
    BEGIN SELECT 0 AS KetQua, N'Tài khoản không tồn tại.' AS ThongBao; RETURN; END
    UPDATE TaiKhoan SET MatKhau = @MatKhauTamThoiHash WHERE MaTaiKhoan = @MaTaiKhoan;
    SELECT 1 AS KetQua, N'Mật khẩu đã được đặt lại.' AS ThongBao;
END;
GO

CREATE PROCEDURE SP_ThemNhanVienVaTaiKhoan
    @HoTen NVARCHAR(100), @NgaySinh DATE = NULL, @GioiTinh NVARCHAR(10) = NULL,
    @SoDienThoai VARCHAR(15) = NULL, @Email VARCHAR(150) = NULL, @DiaChi NVARCHAR(300) = NULL,
    @MaBoPhan INT = NULL, @MaChucVu INT = NULL,
    @TenDangNhap VARCHAR(50), @MatKhauTamThoiHash VARCHAR(256), @MaVaiTro INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @IsNewTransaction BIT = 0;
    IF @@TRANCOUNT = 0 BEGIN BEGIN TRANSACTION; SET @IsNewTransaction = 1; END
    ELSE SAVE TRANSACTION SP_ThemNhanVienVaTaiKhoan;

    BEGIN TRY
        IF EXISTS (SELECT 1 FROM TaiKhoan WHERE TenDangNhap = @TenDangNhap)
        BEGIN
            SELECT 0 AS KetQua, N'Tên đăng nhập đã tồn tại.' AS ThongBao;
            IF @IsNewTransaction = 1 ROLLBACK TRANSACTION; RETURN;
        END
        IF @Email IS NOT NULL AND EXISTS (SELECT 1 FROM NhanVien WHERE Email = @Email)
        BEGIN
            SELECT 0 AS KetQua, N'Email đã được đăng ký.' AS ThongBao;
            IF @IsNewTransaction = 1 ROLLBACK TRANSACTION; RETURN;
        END

        DECLARE @MaNhanVienMoi INT;
        INSERT INTO NhanVien (HoTen, NgaySinh, GioiTinh, SoDienThoai, Email, DiaChi, MaBoPhan, MaChucVu)
        VALUES (@HoTen, @NgaySinh, @GioiTinh, @SoDienThoai, @Email, @DiaChi, @MaBoPhan, @MaChucVu);
        SET @MaNhanVienMoi = SCOPE_IDENTITY();

        INSERT INTO TaiKhoan (MaNhanVien, TenDangNhap, MatKhau, MaVaiTro)
        VALUES (@MaNhanVienMoi, @TenDangNhap, @MatKhauTamThoiHash, @MaVaiTro);

        IF @IsNewTransaction = 1 COMMIT TRANSACTION;
        SELECT 1 AS KetQua, N'Thêm nhân viên và tài khoản thành công.' AS ThongBao,
               @MaNhanVienMoi AS MaNhanVienMoi;
    END TRY
    BEGIN CATCH
        IF @IsNewTransaction = 1 ROLLBACK TRANSACTION;
        ELSE ROLLBACK TRANSACTION SP_ThemNhanVienVaTaiKhoan;
        SELECT 0 AS KetQua, N'Lỗi: ' + ERROR_MESSAGE() AS ThongBao;
    END CATCH
END;
GO

CREATE PROCEDURE SP_TimKiemNhanVien
    @TuKhoa NVARCHAR(100) = NULL, @MaBoPhan INT = NULL, @MaChucVu INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT nv.MaNhanVien, nv.HoTen, nv.GioiTinh, nv.SoDienThoai, nv.Email,
           bp.TenBoPhan, cv.TenChucVu,
           CASE nv.TrangThai WHEN 1 THEN N'Đang làm việc' ELSE N'Đã nghỉ' END AS TrangThaiNV,
           tk.TenDangNhap, vt.TenVaiTro,
           CASE tk.TrangThai WHEN 1 THEN N'Hoạt động' ELSE N'Bị khoá' END AS TrangThaiTK
    FROM   NhanVien nv
           LEFT JOIN BoPhan   bp ON nv.MaBoPhan  = bp.MaBoPhan
           LEFT JOIN ChucVu   cv ON nv.MaChucVu  = cv.MaChucVu
           LEFT JOIN TaiKhoan tk ON nv.MaNhanVien = tk.MaNhanVien
           LEFT JOIN VaiTro   vt ON tk.MaVaiTro   = vt.MaVaiTro
    WHERE  (@TuKhoa   IS NULL OR nv.HoTen    LIKE N'%' + @TuKhoa + N'%')
      AND  (@MaBoPhan IS NULL OR nv.MaBoPhan = @MaBoPhan)
      AND  (@MaChucVu IS NULL OR nv.MaChucVu = @MaChucVu)
    ORDER BY nv.HoTen;
END;
GO

CREATE PROCEDURE SP_TimKiemSanPham
    @TuKhoa NVARCHAR(150) = NULL, @MaLoai INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT sp.MaSanPham, sp.TenSanPham, lsp.MaLoai, lsp.TenLoai, sp.MoTa, sp.DonViTinh,
           CASE sp.TrangThai WHEN 1 THEN N'Đang kinh doanh' ELSE N'Ngừng kinh doanh' END AS TrangThai,
           sp.NgayTao, sp.NgayCapNhat
    FROM   SanPham sp INNER JOIN LoaiSanPham lsp ON sp.MaLoai = lsp.MaLoai
    WHERE  (@TuKhoa IS NULL OR sp.TenSanPham LIKE N'%' + @TuKhoa + N'%')
      AND  (@MaLoai IS NULL OR sp.MaLoai = @MaLoai)
    ORDER BY lsp.TenLoai, sp.TenSanPham;
END;
GO

CREATE PROCEDURE SP_CapNhatThongTinCaNhan
    @MaNhanVien INT, @SoDienThoai VARCHAR(15) = NULL, @Email VARCHAR(150) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM NhanVien WHERE MaNhanVien = @MaNhanVien)
    BEGIN SELECT 0 AS KetQua, N'Nhân viên không tồn tại.' AS ThongBao; RETURN; END
    IF @Email IS NOT NULL AND EXISTS (
        SELECT 1 FROM NhanVien WHERE Email = @Email AND MaNhanVien <> @MaNhanVien
    )
    BEGIN SELECT 0 AS KetQua, N'Email đã được sử dụng bởi nhân viên khác.' AS ThongBao; RETURN; END
    UPDATE NhanVien
    SET SoDienThoai = ISNULL(@SoDienThoai, SoDienThoai),
        Email       = ISNULL(@Email, Email)
    WHERE MaNhanVien = @MaNhanVien;
    SELECT 1 AS KetQua, N'Cập nhật thông tin cá nhân thành công.' AS ThongBao;
END;
GO

-- ---- Stored Procedures mới (v2.0) ----

-- --------------------------------------------------------------------------
-- SP-09: Tạo lô sản xuất mới (QL SX / Admin)
--        NguoiSanXuatId truyền từ ứng dụng (lấy từ session đăng nhập).
-- --------------------------------------------------------------------------
CREATE PROCEDURE SP_TaoLoSanXuat
    @MaSanPham      INT,
    @MaMau          INT,
    @MaSize         INT,
    @NgaySanXuat    DATE,
    @SoLuongSanXuat INT,
    @NguoiSanXuatId INT,
    @GhiChu         NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- Kiểm tra sản phẩm tồn tại và đang kinh doanh
    IF NOT EXISTS (SELECT 1 FROM SanPham WHERE MaSanPham = @MaSanPham AND TrangThai = 1)
    BEGIN
        SELECT 0 AS KetQua, N'Sản phẩm không tồn tại hoặc đã ngưng kinh doanh.' AS ThongBao;
        RETURN;
    END

    -- Kiểm tra người tạo lô tồn tại
    IF NOT EXISTS (SELECT 1 FROM NhanVien WHERE MaNhanVien = @NguoiSanXuatId AND TrangThai = 1)
    BEGIN
        SELECT 0 AS KetQua, N'Nhân viên không tồn tại hoặc đã nghỉ việc.' AS ThongBao;
        RETURN;
    END

    -- Trigger TR-08 sẽ kiểm tra Màu + Size thuộc SP
    INSERT INTO SanPhamChiTiet
        (MaSanPham, MaMau, MaSize, NgaySanXuat, SoLuongSanXuat, NguoiSanXuatId, GhiChu)
    VALUES
        (@MaSanPham, @MaMau, @MaSize, @NgaySanXuat, @SoLuongSanXuat, @NguoiSanXuatId, @GhiChu);

    SELECT 1 AS KetQua, N'Tạo lô sản xuất thành công.' AS ThongBao,
           SCOPE_IDENTITY() AS MaChiTietMoi;
END;
GO

-- --------------------------------------------------------------------------
-- SP-10: Lập Phiếu Nhập Kho "Nhập sản xuất" (QL SX / Admin)
--        Tự động SoLuong = SoLuongSanXuat của lô.
--        Trigger TR-09 bảo vệ "chỉ 1 phiếu / lô".
--        Trigger TR-12 cập nhật Kho.
-- --------------------------------------------------------------------------
CREATE PROCEDURE SP_LapPhieuNhapSanXuat
    @MaChiTiet  INT,
    @NguoiLapId INT,
    @GhiChu     NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @SoLuongSanXuat INT;
    SELECT @SoLuongSanXuat = SoLuongSanXuat
    FROM   SanPhamChiTiet
    WHERE  MaChiTiet = @MaChiTiet;

    IF @SoLuongSanXuat IS NULL
    BEGIN
        SELECT 0 AS KetQua, N'Lô sản xuất không tồn tại.' AS ThongBao;
        RETURN;
    END

    -- Trigger TR-09 sẽ kiểm tra chỉ 1 phiếu / lô
    -- Trigger TR-12 sẽ cập nhật Kho
    INSERT INTO PhieuNhapXuatKho (MaChiTiet, LoaiPhieu, SoLuong, NguoiLapId, GhiChu)
    VALUES (@MaChiTiet, N'Nhập sản xuất', @SoLuongSanXuat, @NguoiLapId, @GhiChu);

    SELECT 1 AS KetQua, N'Lập phiếu nhập sản xuất thành công.' AS ThongBao,
           SCOPE_IDENTITY() AS MaPhieuMoi;
END;
GO

-- --------------------------------------------------------------------------
-- SP-11: Nhập kết quả kiểm định (QL KĐ / Admin)
--        Gán NguoiKiemDinhId tự động từ tham số (ứng dụng truyền từ session).
-- --------------------------------------------------------------------------
CREATE PROCEDURE SP_NhapKetQuaKiemDinh
    @MaChiTiet          INT,
    @SoLuongDat         INT,
    @SoLuongKhongDat    INT,
    @NguoiKiemDinhId    INT,
    @GhiChu             NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- Kiểm tra lô tồn tại và đang chờ kiểm định
    IF NOT EXISTS (
        SELECT 1 FROM SanPhamChiTiet
        WHERE MaChiTiet = @MaChiTiet AND TrangThaiKiemDinh = N'Chờ kiểm định'
    )
    BEGIN
        SELECT 0 AS KetQua, N'Lô không tồn tại hoặc đã được kiểm định.' AS ThongBao;
        RETURN;
    END

    -- Kiểm tra số lượng hợp lệ
    DECLARE @SoLuongSanXuat INT;
    SELECT @SoLuongSanXuat = SoLuongSanXuat FROM SanPhamChiTiet WHERE MaChiTiet = @MaChiTiet;

    IF @SoLuongDat + @SoLuongKhongDat > @SoLuongSanXuat
    BEGIN
        SELECT 0 AS KetQua, N'Tổng SoLuongDat + SoLuongKhongDat vượt quá SoLuongSanXuat.' AS ThongBao;
        RETURN;
    END

    -- Trigger TR-13 bảo vệ chống sửa lại sau "Đã kiểm định"
    UPDATE SanPhamChiTiet
    SET    SoLuongDat       = @SoLuongDat,
           SoLuongKhongDat  = @SoLuongKhongDat,
           TrangThaiKiemDinh = N'Đã kiểm định',
           NguoiKiemDinhId  = @NguoiKiemDinhId,
           GhiChu           = ISNULL(@GhiChu, GhiChu)
    WHERE  MaChiTiet = @MaChiTiet;

    SELECT 1 AS KetQua, N'Nhập kết quả kiểm định thành công.' AS ThongBao;
END;
GO

-- --------------------------------------------------------------------------
-- SP-12: Lập Phiếu Xuất Kho "Xuất sửa lỗi" (QL SX / Admin)
--        Gán NguoiSuaLoiId vào lô (lần đầu tiên).
--        Trigger TR-10 kiểm tra điều kiện nghiệp vụ.
--        Trigger TR-12 cập nhật Kho.
-- --------------------------------------------------------------------------
CREATE PROCEDURE SP_LapPhieuXuatSuaLoi
    @MaChiTiet  INT,
    @SoLuong    INT,
    @NguoiLapId INT,
    @GhiChu     NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM SanPhamChiTiet WHERE MaChiTiet = @MaChiTiet)
    BEGIN
        SELECT 0 AS KetQua, N'Lô sản xuất không tồn tại.' AS ThongBao;
        RETURN;
    END

    -- Trigger TR-10 kiểm tra "Đã kiểm định" + SoLuongKhongDat > 0 + giới hạn xuất
    -- Trigger TR-12 cập nhật Kho
    INSERT INTO PhieuNhapXuatKho (MaChiTiet, LoaiPhieu, SoLuong, NguoiLapId, GhiChu)
    VALUES (@MaChiTiet, N'Xuất sửa lỗi', @SoLuong, @NguoiLapId, @GhiChu);

    -- Gán NguoiSuaLoiId vào lô (chỉ lần đầu — khi chưa có)
    UPDATE SanPhamChiTiet
    SET    NguoiSuaLoiId = @NguoiLapId
    WHERE  MaChiTiet     = @MaChiTiet
      AND  NguoiSuaLoiId IS NULL;

    SELECT 1 AS KetQua, N'Lập phiếu xuất sửa lỗi thành công.' AS ThongBao,
           SCOPE_IDENTITY() AS MaPhieuMoi;
END;
GO

-- --------------------------------------------------------------------------
-- SP-13: Lập Phiếu Nhập Kho "Nhập sau sửa lỗi" (QL SX / Admin)
--        Trigger TR-11 kiểm tra điều kiện nghiệp vụ.
--        Trigger TR-12 cập nhật Kho.
-- --------------------------------------------------------------------------
CREATE PROCEDURE SP_LapPhieuNhapSauSua
    @MaChiTiet  INT,
    @SoLuong    INT,
    @NguoiLapId INT,
    @GhiChu     NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM SanPhamChiTiet WHERE MaChiTiet = @MaChiTiet)
    BEGIN
        SELECT 0 AS KetQua, N'Lô sản xuất không tồn tại.' AS ThongBao;
        RETURN;
    END

    -- Trigger TR-11 kiểm tra có phiếu xuất sửa + giới hạn nhập
    -- Trigger TR-12 cập nhật Kho
    INSERT INTO PhieuNhapXuatKho (MaChiTiet, LoaiPhieu, SoLuong, NguoiLapId, GhiChu)
    VALUES (@MaChiTiet, N'Nhập sau sửa lỗi', @SoLuong, @NguoiLapId, @GhiChu);

    SELECT 1 AS KetQua, N'Lập phiếu nhập sau sửa lỗi thành công.' AS ThongBao,
           SCOPE_IDENTITY() AS MaPhieuMoi;
END;
GO

-- --------------------------------------------------------------------------
-- SP-14: Tìm kiếm lô sản xuất (tất cả vai trò có quyền xem)
-- --------------------------------------------------------------------------
CREATE PROCEDURE SP_TimKiemLoSanXuat
    @MaSanPham          INT           = NULL,
    @TrangThaiKiemDinh  NVARCHAR(30)  = NULL,
    @NguoiSanXuatId     INT           = NULL,
    @TuNgay             DATE          = NULL,
    @DenNgay            DATE          = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        spct.MaChiTiet,
        sp.TenSanPham,
        lsp.TenLoai,
        ms.TenMau,
        kt.TenSize,
        spct.NgaySanXuat,
        spct.SoLuongSanXuat,
        spct.SoLuongDat,
        spct.SoLuongKhongDat,
        spct.TiLeDat,
        spct.TrangThaiKiemDinh,
        nv_sx.HoTen  AS NguoiSanXuat,
        nv_kd.HoTen  AS NguoiKiemDinh,
        nv_sl.HoTen  AS NguoiSuaLoi,
        spct.GhiChu,
        spct.NgayTao,
        spct.NgayCapNhat
    FROM   SanPhamChiTiet spct
           INNER JOIN SanPham     sp    ON spct.MaSanPham       = sp.MaSanPham
           INNER JOIN LoaiSanPham lsp   ON sp.MaLoai            = lsp.MaLoai
           INNER JOIN MauSac      ms    ON spct.MaMau            = ms.MaMau
           INNER JOIN KichThuoc   kt    ON spct.MaSize           = kt.MaSize
           INNER JOIN NhanVien    nv_sx ON spct.NguoiSanXuatId   = nv_sx.MaNhanVien
           LEFT  JOIN NhanVien    nv_kd ON spct.NguoiKiemDinhId  = nv_kd.MaNhanVien
           LEFT  JOIN NhanVien    nv_sl ON spct.NguoiSuaLoiId    = nv_sl.MaNhanVien
    WHERE  (@MaSanPham         IS NULL OR spct.MaSanPham        = @MaSanPham)
      AND  (@TrangThaiKiemDinh IS NULL OR spct.TrangThaiKiemDinh = @TrangThaiKiemDinh)
      AND  (@NguoiSanXuatId    IS NULL OR spct.NguoiSanXuatId   = @NguoiSanXuatId)
      AND  (@TuNgay            IS NULL OR spct.NgaySanXuat       >= @TuNgay)
      AND  (@DenNgay           IS NULL OR spct.NgaySanXuat       <= @DenNgay)
    ORDER BY spct.NgaySanXuat DESC, sp.TenSanPham;
END;
GO

/*==============================================================================
  PHẦN 5: VIEW
==============================================================================*/

-- ---- Giữ nguyên từ v1.1 ----

CREATE VIEW V_DanhSachNhanVien AS
SELECT nv.MaNhanVien, nv.HoTen, nv.NgaySinh, nv.GioiTinh, nv.SoDienThoai, nv.Email, nv.DiaChi,
       ISNULL(bp.TenBoPhan, N'(Chưa phân công)') AS TenBoPhan,
       ISNULL(cv.TenChucVu, N'(Chưa phân công)') AS TenChucVu,
       CASE nv.TrangThai WHEN 1 THEN N'Đang làm việc' ELSE N'Đã nghỉ' END AS TrangThaiNV,
       ISNULL(tk.TenDangNhap, N'(Chưa có tài khoản)') AS TenDangNhap,
       ISNULL(vt.TenVaiTro, N'') AS VaiTro,
       CASE tk.TrangThai WHEN 1 THEN N'Hoạt động' WHEN 0 THEN N'Bị khoá' ELSE N'(Chưa có tài khoản)' END AS TrangThaiTK,
       nv.NgayTao, nv.NgayCapNhat
FROM   NhanVien nv
       LEFT JOIN BoPhan   bp ON nv.MaBoPhan  = bp.MaBoPhan
       LEFT JOIN ChucVu   cv ON nv.MaChucVu  = cv.MaChucVu
       LEFT JOIN TaiKhoan tk ON nv.MaNhanVien = tk.MaNhanVien
       LEFT JOIN VaiTro   vt ON tk.MaVaiTro   = vt.MaVaiTro;
GO

CREATE VIEW V_DanhSachSanPham AS
SELECT sp.MaSanPham, sp.TenSanPham, lsp.MaLoai, lsp.TenLoai, sp.MoTa, sp.DonViTinh,
       CASE sp.TrangThai WHEN 1 THEN N'Đang kinh doanh' ELSE N'Ngừng kinh doanh' END AS TrangThai,
       sp.NgayTao, sp.NgayCapNhat
FROM   SanPham sp INNER JOIN LoaiSanPham lsp ON sp.MaLoai = lsp.MaLoai;
GO

CREATE VIEW V_ChiTietSanPham AS
SELECT sp.MaSanPham, sp.TenSanPham, lsp.TenLoai,
       STUFF((SELECT N', ' + ms.TenMau FROM SanPham_MauSac spm
              INNER JOIN MauSac ms ON spm.MaMau = ms.MaMau
              WHERE spm.MaSanPham = sp.MaSanPham
              FOR XML PATH(''), TYPE).value('.','NVARCHAR(MAX)'), 1, 2, '') AS DanhSachMau,
       STUFF((SELECT N', ' + kt.TenSize FROM SanPham_KichThuoc spk
              INNER JOIN KichThuoc kt ON spk.MaSize = kt.MaSize
              WHERE spk.MaSanPham = sp.MaSanPham
              FOR XML PATH(''), TYPE).value('.','NVARCHAR(MAX)'), 1, 2, '') AS DanhSachSize
FROM   SanPham sp INNER JOIN LoaiSanPham lsp ON sp.MaLoai = lsp.MaLoai;
GO

CREATE VIEW V_TongQuanTaiKhoan AS
SELECT tk.MaTaiKhoan, tk.TenDangNhap, nv.HoTen, vt.TenVaiTro, bp.TenBoPhan,
       CASE tk.TrangThai WHEN 1 THEN N'Hoạt động' ELSE N'Bị khoá' END AS TrangThai,
       tk.NgayTao, tk.NgayCapNhat
FROM   TaiKhoan tk
       INNER JOIN NhanVien nv ON tk.MaNhanVien = nv.MaNhanVien
       INNER JOIN VaiTro   vt ON tk.MaVaiTro   = vt.MaVaiTro
       LEFT  JOIN BoPhan   bp ON nv.MaBoPhan   = bp.MaBoPhan;
GO

-- ---- View mới (v2.0) ----

-- --------------------------------------------------------------------------
-- V-05: Danh sách lô sản xuất đầy đủ thông tin (kèm nhân sự + tồn kho)
-- --------------------------------------------------------------------------
CREATE VIEW V_DanhSachLoSanXuat
AS
SELECT
    spct.MaChiTiet,
    sp.TenSanPham,
    lsp.TenLoai,
    ms.TenMau,
    ms.MaHex,
    kt.TenSize,
    spct.NgaySanXuat,
    spct.SoLuongSanXuat,
    spct.SoLuongDat,
    spct.SoLuongKhongDat,
    spct.TiLeDat,
    spct.TrangThaiKiemDinh,
    nv_sx.HoTen  AS NguoiSanXuat,
    nv_kd.HoTen  AS NguoiKiemDinh,
    nv_sl.HoTen  AS NguoiSuaLoi,
    ISNULL(kho.SoLuongTon, 0) AS SoLuongTonKho,
    spct.GhiChu,
    spct.NgayTao,
    spct.NgayCapNhat
FROM   SanPhamChiTiet spct
       INNER JOIN SanPham     sp    ON spct.MaSanPham       = sp.MaSanPham
       INNER JOIN LoaiSanPham lsp   ON sp.MaLoai            = lsp.MaLoai
       INNER JOIN MauSac      ms    ON spct.MaMau            = ms.MaMau
       INNER JOIN KichThuoc   kt    ON spct.MaSize           = kt.MaSize
       INNER JOIN NhanVien    nv_sx ON spct.NguoiSanXuatId   = nv_sx.MaNhanVien
       LEFT  JOIN NhanVien    nv_kd ON spct.NguoiKiemDinhId  = nv_kd.MaNhanVien
       LEFT  JOIN NhanVien    nv_sl ON spct.NguoiSuaLoiId    = nv_sl.MaNhanVien
       LEFT  JOIN Kho         kho   ON kho.MaSanPham = sp.MaSanPham
                                   AND kho.MaMau     = spct.MaMau
                                   AND kho.MaSize    = spct.MaSize;
GO

-- --------------------------------------------------------------------------
-- V-06: Tồn kho đầy đủ thông tin
-- --------------------------------------------------------------------------
CREATE VIEW V_TonKho
AS
SELECT
    kho.MaKho,
    sp.MaSanPham,
    sp.TenSanPham,
    lsp.TenLoai,
    ms.TenMau,
    ms.MaHex,
    kt.TenSize,
    kho.SoLuongTon,
    -- Tổng nhập / xuất từ phiếu (thông tin tham khảo)
    ISNULL((SELECT SUM(p.SoLuong) FROM PhieuNhapXuatKho p
            INNER JOIN SanPhamChiTiet s ON p.MaChiTiet = s.MaChiTiet
            WHERE s.MaSanPham = kho.MaSanPham AND s.MaMau = kho.MaMau AND s.MaSize = kho.MaSize
              AND p.LoaiPhieu IN (N'Nhập sản xuất', N'Nhập sau sửa lỗi')), 0) AS TongNhap,
    ISNULL((SELECT SUM(p.SoLuong) FROM PhieuNhapXuatKho p
            INNER JOIN SanPhamChiTiet s ON p.MaChiTiet = s.MaChiTiet
            WHERE s.MaSanPham = kho.MaSanPham AND s.MaMau = kho.MaMau AND s.MaSize = kho.MaSize
              AND p.LoaiPhieu = N'Xuất sửa lỗi'), 0) AS TongXuat
FROM   Kho kho
       INNER JOIN SanPham     sp  ON kho.MaSanPham = sp.MaSanPham
       INNER JOIN LoaiSanPham lsp ON sp.MaLoai     = lsp.MaLoai
       INNER JOIN MauSac      ms  ON kho.MaMau     = ms.MaMau
       INNER JOIN KichThuoc   kt  ON kho.MaSize    = kt.MaSize;
GO

-- --------------------------------------------------------------------------
-- V-07: Lịch sử phiếu nhập/xuất kho
-- --------------------------------------------------------------------------
CREATE VIEW V_LichSuPhieuKho
AS
SELECT
    p.MaPhieu,
    p.LoaiPhieu,
    p.SoLuong,
    p.NgayLap,
    nv_lap.HoTen    AS NguoiLap,
    sp.TenSanPham,
    lsp.TenLoai,
    ms.TenMau,
    kt.TenSize,
    spct.NgaySanXuat,
    spct.TrangThaiKiemDinh,
    p.GhiChu,
    p.MaChiTiet
FROM   PhieuNhapXuatKho p
       INNER JOIN SanPhamChiTiet spct ON p.MaChiTiet   = spct.MaChiTiet
       INNER JOIN NhanVien  nv_lap    ON p.NguoiLapId  = nv_lap.MaNhanVien
       INNER JOIN SanPham   sp        ON spct.MaSanPham = sp.MaSanPham
       INNER JOIN LoaiSanPham lsp     ON sp.MaLoai      = lsp.MaLoai
       INNER JOIN MauSac    ms        ON spct.MaMau     = ms.MaMau
       INNER JOIN KichThuoc kt        ON spct.MaSize    = kt.MaSize;
GO

/*==============================================================================
  PHẦN 6: DỮ LIỆU MẪU (Seed Data)
==============================================================================*/

-- ---- Seed từ v1.1 (giữ nguyên) ----

INSERT INTO VaiTro (TenVaiTro, MoTa) VALUES
    (N'Admin',                   N'Quản trị toàn bộ hệ thống'),
    (N'QuanLySanXuat',           N'Quản lý bộ phận sản xuất'),
    (N'QuanLyKiemDinhChatLuong', N'Quản lý kiểm định chất lượng'),
    (N'QuanLyKho',               N'Quản lý kho hàng');
GO

INSERT INTO BoPhan (TenBoPhan, MoTa) VALUES
    (N'Ban Giám Đốc',         N'Lãnh đạo doanh nghiệp'),
    (N'Sản Xuất',             N'Bộ phận sản xuất hàng may mặc'),
    (N'Kiểm Định Chất Lượng', N'Bộ phận kiểm tra chất lượng sản phẩm'),
    (N'Kho',                  N'Bộ phận quản lý kho hàng');
GO

INSERT INTO ChucVu (TenChucVu) VALUES
    (N'Giám Đốc'), (N'Quản Lý'), (N'Nhân Viên');
GO

INSERT INTO NhanVien (HoTen, NgaySinh, GioiTinh, SoDienThoai, Email, DiaChi, MaBoPhan, MaChucVu)
VALUES
    (N'Nguyễn Văn An',  '1985-01-15', N'Nam', '0901234567', 'an.nv@company.com',    N'TP. Hồ Chí Minh', 1, 1),
    (N'Trần Thị Bình',  '1990-03-20', N'Nữ',  '0912345678', 'binh.tt@company.com',  N'TP. Hồ Chí Minh', 2, 2),
    (N'Lê Văn Cường',   '1988-07-10', N'Nam', '0923456789', 'cuong.lv@company.com', N'Bình Dương',       3, 2),
    (N'Phạm Thị Dung',  '1992-11-05', N'Nữ',  '0934567890', 'dung.pt@company.com',  N'Đồng Nai',         4, 2);
GO

DECLARE @HashMauTam VARCHAR(256) = '0a041b9462caa4a31bac3567e0b6e6fd9100787db2ab433d96f6d178cabfce90';
INSERT INTO TaiKhoan (MaNhanVien, TenDangNhap, MatKhau, MaVaiTro, TrangThai)
VALUES
    (1, 'admin',      @HashMauTam, 1, 1),
    (2, 'sanxuat01',  @HashMauTam, 2, 1),
    (3, 'kiemdinh01', @HashMauTam, 3, 1),
    (4, 'kho01',      @HashMauTam, 4, 1);
GO

INSERT INTO LoaiSanPham (TenLoai, MoTa) VALUES
    (N'Áo',   N'Các loại áo (polo, sơ mi, thun, khoác...)'),
    (N'Quần', N'Các loại quần (kaki, jeans, short, tây...)');
GO

INSERT INTO SanPham (TenSanPham, MaLoai, MoTa, DonViTinh) VALUES
    (N'Áo Polo Nam',   1, N'Áo polo nam vải cotton pique', N'Cái'),
    (N'Áo Sơ Mi Nữ',  1, N'Áo sơ mi nữ vải lụa cao cấp', N'Cái'),
    (N'Áo Thun Nam',   1, N'Áo thun nam vải cotton 100%',  N'Cái'),
    (N'Quần Kaki Nam', 2, N'Quần kaki nam lịch sự',        N'Cái'),
    (N'Quần Jeans Nữ', 2, N'Quần jeans nữ slim fit',       N'Cái'),
    (N'Quần Short Nam',2, N'Quần short nam thể thao',       N'Cái');
GO

INSERT INTO MauSac (TenMau, MaHex) VALUES
    (N'Trắng',    '#FFFFFF'), (N'Đen',      '#000000'),
    (N'Xanh Navy','#1B2A4A'), (N'Be',       '#F5F0DC'),
    (N'Xám',      '#808080'), (N'Đỏ Đô',   '#8B0000'),
    (N'Xanh Lá', '#228B22');
GO

INSERT INTO KichThuoc (TenSize) VALUES
    (N'S'),(N'M'),(N'L'),(N'XL'),(N'XXL'),
    (N'28'),(N'29'),(N'30'),(N'31'),(N'32');
GO

INSERT INTO SanPham_MauSac (MaSanPham, MaMau) VALUES
    (1,1),(1,2),(1,3),(1,5),  -- Áo Polo Nam: Trắng Đen Navy Xám
    (2,1),(2,4),(2,3),        -- Áo Sơ Mi Nữ: Trắng Be Navy
    (3,1),(3,2),(3,6),(3,7),  -- Áo Thun Nam: Trắng Đen Đỏ Xanh Lá
    (4,4),(4,5),(4,2),        -- Quần Kaki Nam: Be Xám Đen
    (5,2),(5,5),(5,3),        -- Quần Jeans Nữ: Đen Xám Navy
    (6,2),(6,5),(6,3),(6,7);  -- Quần Short Nam: Đen Xám Navy Xanh Lá
GO

INSERT INTO SanPham_KichThuoc (MaSanPham, MaSize) VALUES
    (1,1),(1,2),(1,3),(1,4),(1,5),  -- Áo Polo Nam: S M L XL XXL
    (2,1),(2,2),(2,3),(2,4),        -- Áo Sơ Mi Nữ: S M L XL
    (3,1),(3,2),(3,3),(3,4),(3,5),  -- Áo Thun Nam: S M L XL XXL
    (4,6),(4,7),(4,8),(4,9),(4,10), -- Quần Kaki Nam: 28-32
    (5,6),(5,7),(5,8),(5,9),        -- Quần Jeans Nữ: 28-31
    (6,1),(6,2),(6,3),(6,4);        -- Quần Short Nam: S M L XL
GO

-- ---- Seed mới (v2.0): Lô sản xuất + Phiếu kho mẫu ----

-- Lô 1: Áo Polo Nam - Trắng - M (MaSanPham=1, MaMau=1, MaSize=2)
-- Lô 2: Áo Polo Nam - Đen   - L (MaSanPham=1, MaMau=2, MaSize=3)
-- Lô 3: Quần Kaki Nam - Be  - 30 (MaSanPham=4, MaMau=4, MaSize=8)

-- Lô 1 — đã kiểm định, có lỗi
INSERT INTO SanPhamChiTiet
    (MaSanPham, MaMau, MaSize, NgaySanXuat, SoLuongSanXuat, NguoiSanXuatId, GhiChu)
VALUES (1, 1, 2, '2026-05-10', 200, 2, N'Lô Áo Polo Trắng M tháng 5');

-- Lô 2 — chờ kiểm định
INSERT INTO SanPhamChiTiet
    (MaSanPham, MaMau, MaSize, NgaySanXuat, SoLuongSanXuat, NguoiSanXuatId)
VALUES (1, 2, 3, '2026-05-12', 150, 2);

-- Lô 3 — chờ kiểm định
INSERT INTO SanPhamChiTiet
    (MaSanPham, MaMau, MaSize, NgaySanXuat, SoLuongSanXuat, NguoiSanXuatId)
VALUES (4, 4, 8, '2026-05-14', 180, 2);
GO

-- Phiếu Nhập Sản Xuất cho Lô 1 (MaChiTiet=1)
-- SP-10 gọi trong thực tế; đây là seed trực tiếp
INSERT INTO PhieuNhapXuatKho (MaChiTiet, LoaiPhieu, SoLuong, NguoiLapId, GhiChu)
VALUES (1, N'Nhập sản xuất', 200, 2, N'Nhập kho lô Áo Polo Trắng M');

-- Phiếu Nhập Sản Xuất cho Lô 2 (MaChiTiet=2)
INSERT INTO PhieuNhapXuatKho (MaChiTiet, LoaiPhieu, SoLuong, NguoiLapId)
VALUES (2, N'Nhập sản xuất', 150, 2);

-- Phiếu Nhập Sản Xuất cho Lô 3 (MaChiTiet=3)
INSERT INTO PhieuNhapXuatKho (MaChiTiet, LoaiPhieu, SoLuong, NguoiLapId)
VALUES (3, N'Nhập sản xuất', 180, 2);
GO

-- Nhập kết quả QC cho Lô 1 (MaChiTiet=1)
UPDATE SanPhamChiTiet
SET    SoLuongDat       = 185,
       SoLuongKhongDat  = 15,
       TrangThaiKiemDinh = N'Đã kiểm định',
       NguoiKiemDinhId  = 3,
       GhiChu           = N' lỗi đường may ở vai áo'
WHERE  MaChiTiet = 1;
GO

-- Xuất sửa lỗi cho Lô 1: xuất 15 cái lỗi
INSERT INTO PhieuNhapXuatKho (MaChiTiet, LoaiPhieu, SoLuong, NguoiLapId, GhiChu)
VALUES (1, N'Xuất sửa lỗi', 15, 2, N'Xuất 15 cái lỗi đường may để sửa lại');

-- Gán NguoiSuaLoiId cho Lô 1
UPDATE SanPhamChiTiet SET NguoiSuaLoiId = 2 WHERE MaChiTiet = 1 AND NguoiSuaLoiId IS NULL;
GO

-- Nhập lại sau sửa: 12/15 cái sửa được (3 cái bỏ)
INSERT INTO PhieuNhapXuatKho (MaChiTiet, LoaiPhieu, SoLuong, NguoiLapId, GhiChu)
VALUES (1, N'Nhập sau sửa lỗi', 12, 2, N'Nhập 12 cái đã sửa xong đường may');
GO

-- ============================================================
-- Lô 4: Áo Thun Nam - Trắng - L
--        Trạng thái: Vừa tạo, CHƯA lập phiếu nhập kho
--        (MaSanPham=3, MaMau=1 Trắng, MaSize=3 L, NguoiSanXuatId=2)
-- ============================================================
INSERT INTO SanPhamChiTiet
    (MaSanPham, MaMau, MaSize, NgaySanXuat, SoLuongSanXuat, NguoiSanXuatId, GhiChu)
VALUES (3, 1, 3, '2026-05-20', 120, 2, N'Lô Áo Thun Nam Trắng L — vừa tạo, chưa lập phiếu nhập kho');
GO
-- → Không có INSERT vào PhieuNhapXuatKho → Bảng Kho chưa có dòng cho cấu hình này

-- ============================================================
-- Lô 5: Quần Jeans Nữ - Đen - 29
-- ============================================================
INSERT INTO SanPhamChiTiet
    (MaSanPham, MaMau, MaSize, NgaySanXuat, SoLuongSanXuat, NguoiSanXuatId, GhiChu)
VALUES (5, 2, 7, '2026-05-16', 100, 2, N'Lô Quần Jeans Nữ Đen 29');

-- Phiếu Nhập Sản Xuất cho Lô 5 (MaChiTiet=5)
INSERT INTO PhieuNhapXuatKho (MaChiTiet, LoaiPhieu, SoLuong, NguoiLapId, GhiChu)
VALUES (5, N'Nhập sản xuất', 100, 2, N'Nhập kho lô Quần Jeans Nữ Đen 29');

-- Nhập kết quả QC cho Lô 5: không có lỗi (SoLuongKhongDat = 0)
UPDATE SanPhamChiTiet
SET    SoLuongDat        = 100,
       SoLuongKhongDat   = 0,
       TrangThaiKiemDinh = N'Đã kiểm định',
       NguoiKiemDinhId   = 3,
       GhiChu            = N'Kiểm định đạt 100%, không có sản phẩm lỗi'
WHERE  MaChiTiet = 5;
GO

-- ============================================================
-- Lô 6: Quần Short Nam - Xám - M
-- ============================================================
INSERT INTO SanPhamChiTiet
    (MaSanPham, MaMau, MaSize, NgaySanXuat, SoLuongSanXuat, NguoiSanXuatId, GhiChu)
VALUES (6, 5, 2, '2026-05-18', 160, 2, N'Lô Quần Short Nam Xám M tháng 5');

-- Phiếu Nhập Sản Xuất cho Lô 6 (MaChiTiet=6)
INSERT INTO PhieuNhapXuatKho (MaChiTiet, LoaiPhieu, SoLuong, NguoiLapId, GhiChu)
VALUES (6, N'Nhập sản xuất', 160, 2, N'Nhập kho lô Quần Short Nam Xám M');

-- Nhập kết quả QC cho Lô 6: có lỗi
UPDATE SanPhamChiTiet
SET    SoLuongDat        = 148,
       SoLuongKhongDat   = 12,
       TrangThaiKiemDinh = N'Đã kiểm định',
       NguoiKiemDinhId   = 3,
       GhiChu            = N'Lỗi đường chỉ viền ống quần'
WHERE  MaChiTiet = 6;

-- Phiếu Xuất Sửa Lỗi cho Lô 6: xuất 12 cái lỗi
INSERT INTO PhieuNhapXuatKho (MaChiTiet, LoaiPhieu, SoLuong, NguoiLapId, GhiChu)
VALUES (6, N'Xuất sửa lỗi', 12, 2, N'Xuất 12 cái lỗi đường chỉ viền để sửa lại');
GO
