/*==============================================================================
  HỆ THỐNG QUẢN LÝ SẢN XUẤT VÀ PHÂN PHỐI HÀNG MAY MẶC
  Database Design - Microsoft SQL Server
  Chuẩn 3NF | Version 1.1 | Ngày: 16/05/2026
  (Đã sửa: FIX-1 V_ChiTietSanPham, FIX-2 UQ Email, FIX-3 TR-03 NULL guard, FIX-4 SP-05 transaction)
==============================================================================
  Quy trình: Sản xuất → Kiểm định Chất lượng → Kho → Nhà bán lẻ

  Module 1: Quản lý Tài khoản  — Tất cả người dùng
  Module 2: Quản lý Sản phẩm   — Admin
  Module 3: Quản lý Nhân viên  — Admin

  3NF: Mọi thuộc tính không khoá phụ thuộc trực tiếp vào khoá chính,
       không có phụ thuộc bắc cầu giữa các thuộc tính không khoá.
==============================================================================*/

USE master;
GO

-- Xoá và tạo lại database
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
-- 1.1  VaiTro  (Vai trò / Role)
--      Lý do tách bảng (3NF): TenVaiTro không phụ thuộc vào NhanVien hay
--      TaiKhoan — tách để tránh dị thường cập nhật và vi phạm 3NF.
-- --------------------------------------------------------------------------
CREATE TABLE VaiTro (
    MaVaiTro  INT           NOT NULL IDENTITY(1,1),
    TenVaiTro NVARCHAR(80)  NOT NULL,
    MoTa      NVARCHAR(300) NULL,
    CONSTRAINT PK_VaiTro        PRIMARY KEY (MaVaiTro),
    CONSTRAINT UQ_VaiTro_TenVaiTro UNIQUE (TenVaiTro)
);
GO

-- --------------------------------------------------------------------------
-- 1.2  BoPhan  (Bộ phận / Department)
--      Lý do tách: TenBoPhan không phụ thuộc vào cá nhân nhân viên.
-- --------------------------------------------------------------------------
CREATE TABLE BoPhan (
    MaBoPhan  INT           NOT NULL IDENTITY(1,1),
    TenBoPhan NVARCHAR(100) NOT NULL,
    MoTa      NVARCHAR(300) NULL,
    CONSTRAINT PK_BoPhan          PRIMARY KEY (MaBoPhan),
    CONSTRAINT UQ_BoPhan_TenBoPhan UNIQUE (TenBoPhan)
);
GO

-- --------------------------------------------------------------------------
-- 1.3  ChucVu  (Chức vụ / Position)
--      Lý do tách: TenChucVu là thực thể độc lập, không phụ thuộc vào NV.
-- --------------------------------------------------------------------------
CREATE TABLE ChucVu (
    MaChucVu  INT           NOT NULL IDENTITY(1,1),
    TenChucVu NVARCHAR(100) NOT NULL,
    CONSTRAINT PK_ChucVu          PRIMARY KEY (MaChucVu),
    CONSTRAINT UQ_ChucVu_TenChucVu UNIQUE (TenChucVu)
);
GO

-- --------------------------------------------------------------------------
-- 1.4  NhanVien  (Nhân viên)
--      Phụ thuộc: BoPhan, ChucVu
--      Ràng buộc: SoDienThoai định dạng 10 chữ số bắt đầu 0,
--                 Email phải chứa @ và dấu chấm,
--                 GioiTinh chỉ nhận 'Nam' hoặc 'Nữ'.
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
    TrangThai   BIT           NOT NULL DEFAULT 1,  -- 1: đang làm, 0: đã nghỉ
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
        Email IS NULL OR (
            Email LIKE '%_@_%.__%' AND
            LEN(Email) <= 150
        )
    ),
    CONSTRAINT CHK_NhanVien_NgaySinh  CHECK (
        NgaySinh IS NULL OR (
            NgaySinh <= CAST(GETDATE() AS DATE) AND
            NgaySinh >= '1900-01-01'
        )
    ),
    CONSTRAINT UQ_NhanVien_Email      UNIQUE (Email)   -- [FIX-2] Ràng buộc DB-level, tránh race condition
);
GO

-- --------------------------------------------------------------------------
-- 1.5  TaiKhoan  (Tài khoản đăng nhập)
--      Phụ thuộc: NhanVien (1-1), VaiTro
--      Ràng buộc: 1 NhanVien ↔ 1 TaiKhoan (UNIQUE MaNhanVien),
--                 TenDangNhap độc nhất, tối thiểu 4 ký tự,
--                 MatKhau lưu dạng hash (không lưu plaintext).
--                 TrangThai: 1 = Hoạt động, 0 = Bị khoá.
-- --------------------------------------------------------------------------
CREATE TABLE TaiKhoan (
    MaTaiKhoan  INT          NOT NULL IDENTITY(1,1),
    MaNhanVien  INT          NOT NULL,
    TenDangNhap VARCHAR(50)  NOT NULL,
    MatKhau     VARCHAR(256) NOT NULL,   -- Lưu dạng hash (SHA-256 / bcrypt)
    MaVaiTro    INT          NOT NULL,
    TrangThai   TINYINT      NOT NULL DEFAULT 1,
    NgayTao     DATETIME     NOT NULL DEFAULT GETDATE(),
    NgayCapNhat DATETIME     NOT NULL DEFAULT GETDATE(),
    CONSTRAINT PK_TaiKhoan               PRIMARY KEY (MaTaiKhoan),
    CONSTRAINT FK_TaiKhoan_NhanVien      FOREIGN KEY (MaNhanVien) REFERENCES NhanVien(MaNhanVien),
    CONSTRAINT FK_TaiKhoan_VaiTro        FOREIGN KEY (MaVaiTro)   REFERENCES VaiTro(MaVaiTro),
    CONSTRAINT UQ_TaiKhoan_NhanVien      UNIQUE (MaNhanVien),         -- Quan hệ 1-1
    CONSTRAINT UQ_TaiKhoan_TenDangNhap   UNIQUE (TenDangNhap),
    CONSTRAINT CHK_TaiKhoan_TrangThai    CHECK (TrangThai IN (0, 1)),
    CONSTRAINT CHK_TaiKhoan_TenDangNhap  CHECK (
        LEN(TenDangNhap) >= 4 AND
        TenDangNhap NOT LIKE '% %'          -- Không chứa khoảng trắng
    ),
    CONSTRAINT CHK_TaiKhoan_MatKhau      CHECK (LEN(MatKhau) >= 32)  -- Tối thiểu hash 32 chars
);
GO

-- --------------------------------------------------------------------------
-- 1.6  LoaiSanPham  (Loại sản phẩm)
-- --------------------------------------------------------------------------
CREATE TABLE LoaiSanPham (
    MaLoai    INT           NOT NULL IDENTITY(1,1),
    TenLoai   NVARCHAR(100) NOT NULL,
    MoTa      NVARCHAR(300) NULL,
    TrangThai BIT           NOT NULL DEFAULT 1,
    NgayTao   DATETIME      NOT NULL DEFAULT GETDATE(),
    CONSTRAINT PK_LoaiSanPham          PRIMARY KEY (MaLoai),
    CONSTRAINT UQ_LoaiSanPham_TenLoai  UNIQUE (TenLoai)
);
GO

-- --------------------------------------------------------------------------
-- 1.7  SanPham  (Sản phẩm)
--      Phụ thuộc: LoaiSanPham
--      3NF: TenLoai được lưu riêng ở LoaiSanPham → SanPham chỉ giữ FK.
-- --------------------------------------------------------------------------
CREATE TABLE SanPham (
    MaSanPham  INT           NOT NULL IDENTITY(1,1),
    TenSanPham NVARCHAR(150) NOT NULL,
    MaLoai     INT           NOT NULL,
    MoTa       NVARCHAR(500) NULL,
    DonViTinh  NVARCHAR(30)  NOT NULL DEFAULT N'Cái',
    TrangThai  BIT           NOT NULL DEFAULT 1,
    NgayTao    DATETIME      NOT NULL DEFAULT GETDATE(),
    NgayCapNhat DATETIME     NOT NULL DEFAULT GETDATE(),
    CONSTRAINT PK_SanPham          PRIMARY KEY (MaSanPham),
    CONSTRAINT FK_SanPham_LoaiSP   FOREIGN KEY (MaLoai) REFERENCES LoaiSanPham(MaLoai),
    CONSTRAINT UQ_SanPham_TenMaLoai UNIQUE (TenSanPham, MaLoai)
);
GO

-- --------------------------------------------------------------------------
-- 1.8  MauSac  (Màu sắc)
--      Bảng danh mục dùng chung, gán cho sản phẩm qua bảng trung gian.
-- --------------------------------------------------------------------------
CREATE TABLE MauSac (
    MaMau  INT          NOT NULL IDENTITY(1,1),
    TenMau NVARCHAR(50) NOT NULL,
    MaHex  CHAR(7)      NULL,    -- Định dạng #RRGGBB, ví dụ: #FFFFFF
    CONSTRAINT PK_MauSac         PRIMARY KEY (MaMau),
    CONSTRAINT UQ_MauSac_TenMau  UNIQUE (TenMau),
    CONSTRAINT CHK_MauSac_MaHex  CHECK (
        MaHex IS NULL OR (
            LEN(MaHex) = 7 AND
            MaHex LIKE '#[0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f]'
        )
    )
);
GO

-- --------------------------------------------------------------------------
-- 1.9  KichThuoc  (Kích thước / Size)
--      Bảng danh mục dùng chung cho cả áo (S/M/L/XL) và quần (28/29/30).
-- --------------------------------------------------------------------------
CREATE TABLE KichThuoc (
    MaSize  INT          NOT NULL IDENTITY(1,1),
    TenSize NVARCHAR(20) NOT NULL,
    CONSTRAINT PK_KichThuoc         PRIMARY KEY (MaSize),
    CONSTRAINT UQ_KichThuoc_TenSize UNIQUE (TenSize)
);
GO

-- --------------------------------------------------------------------------
-- 1.10  SanPham_MauSac  (Bảng trung gian: Sản phẩm — Màu sắc, quan hệ N-N)
--       3NF: Tách bảng trung gian để tránh dư thừa dữ liệu.
-- --------------------------------------------------------------------------
CREATE TABLE SanPham_MauSac (
    MaSanPham INT NOT NULL,
    MaMau     INT NOT NULL,
    CONSTRAINT PK_SanPham_MauSac     PRIMARY KEY (MaSanPham, MaMau),
    CONSTRAINT FK_SPMau_SanPham      FOREIGN KEY (MaSanPham) REFERENCES SanPham(MaSanPham),
    CONSTRAINT FK_SPMau_MauSac       FOREIGN KEY (MaMau)     REFERENCES MauSac(MaMau)
);
GO

-- --------------------------------------------------------------------------
-- 1.11  SanPham_KichThuoc  (Bảng trung gian: Sản phẩm — Kích thước, N-N)
-- --------------------------------------------------------------------------
CREATE TABLE SanPham_KichThuoc (
    MaSanPham INT NOT NULL,
    MaSize    INT NOT NULL,
    CONSTRAINT PK_SanPham_KichThuoc  PRIMARY KEY (MaSanPham, MaSize),
    CONSTRAINT FK_SPSize_SanPham     FOREIGN KEY (MaSanPham) REFERENCES SanPham(MaSanPham),
    CONSTRAINT FK_SPSize_KichThuoc   FOREIGN KEY (MaSize)    REFERENCES KichThuoc(MaSize)
);
GO

/*==============================================================================
  PHẦN 2: INDEX PHỤ TRỢ TÌM KIẾM NHANH
==============================================================================*/

CREATE NONCLUSTERED INDEX IX_NhanVien_HoTen     ON NhanVien   (HoTen);
CREATE NONCLUSTERED INDEX IX_NhanVien_BoPhan    ON NhanVien   (MaBoPhan);
CREATE NONCLUSTERED INDEX IX_NhanVien_ChucVu    ON NhanVien   (MaChucVu);
CREATE NONCLUSTERED INDEX IX_TaiKhoan_TenDangNhap ON TaiKhoan (TenDangNhap);
CREATE NONCLUSTERED INDEX IX_SanPham_MaLoai     ON SanPham    (MaLoai);
CREATE NONCLUSTERED INDEX IX_SanPham_TenSanPham ON SanPham    (TenSanPham);
GO

/*==============================================================================
  PHẦN 3: TRIGGER
==============================================================================*/

-- --------------------------------------------------------------------------
-- TR-01: Ngăn xoá LoaiSanPham khi vẫn còn SanPham thuộc loại đó.
--        Nghiệp vụ: Ràng buộc #5 — "Không thể xóa Loại sản phẩm nếu vẫn
--        còn sản phẩm thuộc loại đó."
--        Dùng INSTEAD OF DELETE để cung cấp thông báo tiếng Việt rõ ràng.
--        (INSTEAD OF trigger trong SQL Server không đệ quy — an toàn.)
-- --------------------------------------------------------------------------
CREATE TRIGGER TR_LoaiSanPham_KiemTraTruocKhiXoa
ON LoaiSanPham
INSTEAD OF DELETE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM   SanPham sp
               INNER JOIN deleted d ON sp.MaLoai = d.MaLoai
    )
    BEGIN
        RAISERROR(
            N'[TR-01] Không thể xoá loại sản phẩm vì vẫn còn sản phẩm thuộc loại này. Hãy xoá hoặc chuyển sản phẩm trước.',
            16, 1
        );
        RETURN;
    END

    -- Thực hiện xoá thực sự (INSTEAD OF trigger không đệ quy trong SQL Server)
    DELETE FROM LoaiSanPham
    WHERE  MaLoai IN (SELECT MaLoai FROM deleted);
END;
GO

-- --------------------------------------------------------------------------
-- TR-02: Ngăn xoá NhanVien khi tài khoản vẫn đang hoạt động.
--        Bắt buộc Admin phải khoá tài khoản trước khi xoá nhân viên.
--        Nếu tài khoản đã khoá (TrangThai=0), xoá luôn TaiKhoan kèm theo.
-- --------------------------------------------------------------------------
CREATE TRIGGER TR_NhanVien_KiemTraTruocKhiXoa
ON NhanVien
INSTEAD OF DELETE
AS
BEGIN
    SET NOCOUNT ON;

    -- Kiểm tra tài khoản còn đang hoạt động
    IF EXISTS (
        SELECT 1
        FROM   TaiKhoan tk
               INNER JOIN deleted d ON tk.MaNhanVien = d.MaNhanVien
        WHERE  tk.TrangThai = 1
    )
    BEGIN
        RAISERROR(
            N'[TR-02] Không thể xoá nhân viên khi tài khoản vẫn đang hoạt động. Hãy khoá tài khoản trước.',
            16, 1
        );
        RETURN;
    END

    -- Xoá TaiKhoan liên quan trước (nếu có), sau đó xoá NhanVien
    DELETE FROM TaiKhoan WHERE MaNhanVien IN (SELECT MaNhanVien FROM deleted);
    DELETE FROM NhanVien WHERE MaNhanVien IN (SELECT MaNhanVien FROM deleted);
END;
GO

-- --------------------------------------------------------------------------
-- TR-03: Bảo vệ tài khoản Admin cuối cùng — không cho khoá.
--        Đảm bảo hệ thống luôn có ít nhất 1 Admin đang hoạt động.
-- --------------------------------------------------------------------------
CREATE TRIGGER TR_TaiKhoan_BaoVeAdminCuoi
ON TaiKhoan
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- Chỉ xử lý khi cột TrangThai bị thay đổi
    IF NOT UPDATE(TrangThai) RETURN;

    DECLARE @MaVaiTroAdmin INT;
    SELECT @MaVaiTroAdmin = MaVaiTro
    FROM   VaiTro
    WHERE  TenVaiTro = N'Admin';

    -- [FIX-3] Nếu chưa có vai trò Admin (ví dụ chạy trước seed data), bỏ qua
    IF @MaVaiTroAdmin IS NULL RETURN;

    -- Sau khi update, nếu không còn Admin nào hoạt động → từ chối
    IF NOT EXISTS (
        SELECT 1
        FROM   TaiKhoan
        WHERE  MaVaiTro  = @MaVaiTroAdmin
           AND TrangThai = 1
    )
    BEGIN
        RAISERROR(
            N'[TR-03] Không thể khoá tài khoản Admin cuối cùng trong hệ thống.',
            16, 1
        );
        ROLLBACK TRANSACTION;
        RETURN;
    END
END;
GO

-- --------------------------------------------------------------------------
-- TR-04: Tự động cập nhật NgayCapNhat khi NhanVien được cập nhật.
-- --------------------------------------------------------------------------
CREATE TRIGGER TR_NhanVien_CapNhatThoiGian
ON NhanVien
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- Tránh vòng lặp khi chính trigger này cập nhật NgayCapNhat
    -- Lưu ý: an toàn vì SQL Server mặc định RECURSIVE_TRIGGERS = OFF
    IF NOT UPDATE(HoTen)    AND NOT UPDATE(NgaySinh)  AND NOT UPDATE(GioiTinh)
    AND NOT UPDATE(SoDienThoai) AND NOT UPDATE(Email) AND NOT UPDATE(DiaChi)
    AND NOT UPDATE(MaBoPhan) AND NOT UPDATE(MaChucVu) AND NOT UPDATE(TrangThai)
        RETURN;

    UPDATE NhanVien
    SET    NgayCapNhat = GETDATE()
    WHERE  MaNhanVien IN (SELECT MaNhanVien FROM inserted);
END;
GO

-- --------------------------------------------------------------------------
-- TR-05: Tự động cập nhật NgayCapNhat khi TaiKhoan được cập nhật.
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

    UPDATE TaiKhoan
    SET    NgayCapNhat = GETDATE()
    WHERE  MaTaiKhoan IN (SELECT MaTaiKhoan FROM inserted);
END;
GO

-- --------------------------------------------------------------------------
-- TR-06: Tự động cập nhật NgayCapNhat khi SanPham được cập nhật.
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

    UPDATE SanPham
    SET    NgayCapNhat = GETDATE()
    WHERE  MaSanPham IN (SELECT MaSanPham FROM inserted);
END;
GO

-- --------------------------------------------------------------------------
-- TR-07: Ngăn thêm tài khoản cho nhân viên đã nghỉ việc (TrangThai = 0).
-- --------------------------------------------------------------------------
CREATE TRIGGER TR_TaiKhoan_KiemTraNhanVienConLam
ON TaiKhoan
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM   NhanVien nv
               INNER JOIN inserted i ON nv.MaNhanVien = i.MaNhanVien
        WHERE  nv.TrangThai = 0
    )
    BEGIN
        RAISERROR(
            N'[TR-07] Không thể tạo tài khoản cho nhân viên đã nghỉ việc.',
            16, 1
        );
        ROLLBACK TRANSACTION;
        RETURN;
    END
END;
GO

/*==============================================================================
  PHẦN 4: STORED PROCEDURES
==============================================================================*/

-- --------------------------------------------------------------------------
-- SP-01: Đăng nhập
--        Trả về thông tin người dùng nếu tài khoản hợp lệ và đang hoạt động.
--        Lưu ý: MatKhau truyền vào phải là chuỗi đã hash (ứng dụng tự hash).
-- --------------------------------------------------------------------------
CREATE PROCEDURE SP_DangNhap
    @TenDangNhap VARCHAR(50),
    @MatKhauHash VARCHAR(256)      -- Hash của mật khẩu (SHA-256 hoặc bcrypt)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @TrangThai TINYINT;

    SELECT @TrangThai = TrangThai
    FROM   TaiKhoan
    WHERE  TenDangNhap = @TenDangNhap
       AND MatKhau     = @MatKhauHash;

    IF @TrangThai IS NULL
    BEGIN
        SELECT 0 AS KetQua, N'Tên đăng nhập hoặc mật khẩu không đúng.' AS ThongBao;
        RETURN;
    END

    IF @TrangThai = 0
    BEGIN
        SELECT 0 AS KetQua, N'Tài khoản đã bị khoá. Vui lòng liên hệ Admin.' AS ThongBao;
        RETURN;
    END

    SELECT
        1              AS KetQua,
        N'Đăng nhập thành công.' AS ThongBao,
        tk.MaTaiKhoan,
        tk.TenDangNhap,
        nv.MaNhanVien,
        nv.HoTen,
        bp.TenBoPhan,
        cv.TenChucVu,
        vt.TenVaiTro
    FROM   TaiKhoan  tk
           INNER JOIN NhanVien nv ON tk.MaNhanVien = nv.MaNhanVien
           INNER JOIN VaiTro   vt ON tk.MaVaiTro   = vt.MaVaiTro
           LEFT  JOIN BoPhan   bp ON nv.MaBoPhan   = bp.MaBoPhan
           LEFT  JOIN ChucVu   cv ON nv.MaChucVu   = cv.MaChucVu
    WHERE  tk.TenDangNhap = @TenDangNhap
       AND tk.MatKhau     = @MatKhauHash;
END;
GO

-- --------------------------------------------------------------------------
-- SP-02: Đổi mật khẩu (người dùng tự đổi)
-- --------------------------------------------------------------------------
CREATE PROCEDURE SP_DoiMatKhau
    @MaTaiKhoan      INT,
    @MatKhauCuHash   VARCHAR(256),   -- Hash mật khẩu hiện tại để xác minh
    @MatKhauMoiHash  VARCHAR(256)    -- Hash mật khẩu mới
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1 FROM TaiKhoan
        WHERE  MaTaiKhoan = @MaTaiKhoan
           AND MatKhau    = @MatKhauCuHash
    )
    BEGIN
        SELECT 0 AS KetQua, N'Mật khẩu hiện tại không đúng.' AS ThongBao;
        RETURN;
    END

    IF @MatKhauMoiHash = @MatKhauCuHash
    BEGIN
        SELECT 0 AS KetQua, N'Mật khẩu mới phải khác mật khẩu hiện tại.' AS ThongBao;
        RETURN;
    END

    UPDATE TaiKhoan
    SET    MatKhau = @MatKhauMoiHash
    WHERE  MaTaiKhoan = @MaTaiKhoan;

    SELECT 1 AS KetQua, N'Đổi mật khẩu thành công.' AS ThongBao;
END;
GO

-- --------------------------------------------------------------------------
-- SP-03: Khoá / Mở khoá tài khoản (Admin thực hiện)
-- --------------------------------------------------------------------------
CREATE PROCEDURE SP_DoiTrangThaiTaiKhoan
    @MaTaiKhoan  INT,
    @TrangThaiMoi TINYINT   -- 0: Khoá, 1: Mở khoá
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM TaiKhoan WHERE MaTaiKhoan = @MaTaiKhoan)
    BEGIN
        SELECT 0 AS KetQua, N'Tài khoản không tồn tại.' AS ThongBao;
        RETURN;
    END

    UPDATE TaiKhoan
    SET    TrangThai = @TrangThaiMoi
    WHERE  MaTaiKhoan = @MaTaiKhoan;

    SELECT
        1 AS KetQua,
        CASE @TrangThaiMoi
            WHEN 0 THEN N'Tài khoản đã bị khoá thành công.'
            WHEN 1 THEN N'Tài khoản đã được mở khoá thành công.'
        END AS ThongBao;
END;
GO

-- --------------------------------------------------------------------------
-- SP-04: Đặt lại mật khẩu tạm thời (Admin)
-- --------------------------------------------------------------------------
CREATE PROCEDURE SP_DatLaiMatKhau
    @MaTaiKhoan         INT,
    @MatKhauTamThoiHash VARCHAR(256)   -- Hash của mật khẩu tạm thời
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM TaiKhoan WHERE MaTaiKhoan = @MaTaiKhoan)
    BEGIN
        SELECT 0 AS KetQua, N'Tài khoản không tồn tại.' AS ThongBao;
        RETURN;
    END

    UPDATE TaiKhoan
    SET    MatKhau = @MatKhauTamThoiHash
    WHERE  MaTaiKhoan = @MaTaiKhoan;

    SELECT 1 AS KetQua, N'Mật khẩu đã được đặt lại. Nhân viên cần đổi mật khẩu sau khi đăng nhập.' AS ThongBao;
END;
GO

-- --------------------------------------------------------------------------
-- SP-05: Thêm nhân viên mới kèm tạo tài khoản
-- --------------------------------------------------------------------------
CREATE PROCEDURE SP_ThemNhanVienVaTaiKhoan
    @HoTen            NVARCHAR(100),
    @NgaySinh         DATE          = NULL,
    @GioiTinh         NVARCHAR(10)  = NULL,
    @SoDienThoai      VARCHAR(15)   = NULL,
    @Email            VARCHAR(150)  = NULL,
    @DiaChi           NVARCHAR(300) = NULL,
    @MaBoPhan         INT           = NULL,
    @MaChucVu         INT           = NULL,
    @TenDangNhap      VARCHAR(50),
    @MatKhauTamThoiHash VARCHAR(256),
    @MaVaiTro         INT
AS
BEGIN
    SET NOCOUNT ON;

    -- [FIX-4] Dùng SAVE TRANSACTION để an toàn khi được gọi từ transaction bên ngoài
    DECLARE @IsNewTransaction BIT = 0;
    IF @@TRANCOUNT = 0
    BEGIN
        BEGIN TRANSACTION;
        SET @IsNewTransaction = 1;
    END
    ELSE
        SAVE TRANSACTION SP_ThemNhanVienVaTaiKhoan;

    BEGIN TRY
        -- Kiểm tra trùng tên đăng nhập
        IF EXISTS (SELECT 1 FROM TaiKhoan WHERE TenDangNhap = @TenDangNhap)
        BEGIN
            SELECT 0 AS KetQua, N'Tên đăng nhập đã tồn tại.' AS ThongBao;
            IF @IsNewTransaction = 1 ROLLBACK TRANSACTION;
            RETURN;
        END

        -- Kiểm tra email trùng (nếu có)
        IF @Email IS NOT NULL AND EXISTS (SELECT 1 FROM NhanVien WHERE Email = @Email)
        BEGIN
            SELECT 0 AS KetQua, N'Email này đã được đăng ký cho nhân viên khác.' AS ThongBao;
            IF @IsNewTransaction = 1 ROLLBACK TRANSACTION;
            RETURN;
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
        IF @IsNewTransaction = 1
            ROLLBACK TRANSACTION;
        ELSE
            ROLLBACK TRANSACTION SP_ThemNhanVienVaTaiKhoan;
        SELECT 0 AS KetQua,
               N'Lỗi: ' + ERROR_MESSAGE() AS ThongBao;
    END CATCH
END;
GO

-- --------------------------------------------------------------------------
-- SP-06: Tìm kiếm nhân viên (Admin)
-- --------------------------------------------------------------------------
CREATE PROCEDURE SP_TimKiemNhanVien
    @TuKhoa   NVARCHAR(100) = NULL,
    @MaBoPhan INT            = NULL,
    @MaChucVu INT            = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        nv.MaNhanVien,
        nv.HoTen,
        nv.GioiTinh,
        nv.SoDienThoai,
        nv.Email,
        bp.TenBoPhan,
        cv.TenChucVu,
        CASE nv.TrangThai WHEN 1 THEN N'Đang làm việc' ELSE N'Đã nghỉ' END AS TrangThaiNV,
        tk.TenDangNhap,
        vt.TenVaiTro,
        CASE tk.TrangThai WHEN 1 THEN N'Hoạt động' ELSE N'Bị khoá' END AS TrangThaiTK
    FROM   NhanVien nv
           LEFT JOIN BoPhan   bp ON nv.MaBoPhan   = bp.MaBoPhan
           LEFT JOIN ChucVu   cv ON nv.MaChucVu   = cv.MaChucVu
           LEFT JOIN TaiKhoan tk ON nv.MaNhanVien  = tk.MaNhanVien
           LEFT JOIN VaiTro   vt ON tk.MaVaiTro    = vt.MaVaiTro
    WHERE  (@TuKhoa   IS NULL OR nv.HoTen    LIKE N'%' + @TuKhoa + N'%')
      AND  (@MaBoPhan IS NULL OR nv.MaBoPhan = @MaBoPhan)
      AND  (@MaChucVu IS NULL OR nv.MaChucVu = @MaChucVu)
    ORDER BY nv.HoTen;
END;
GO

-- --------------------------------------------------------------------------
-- SP-07: Tìm kiếm sản phẩm (Admin, QL Sản xuất, QL Kiểm định, QL Kho)
-- --------------------------------------------------------------------------
CREATE PROCEDURE SP_TimKiemSanPham
    @TuKhoa NVARCHAR(150) = NULL,
    @MaLoai INT           = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        sp.MaSanPham,
        sp.TenSanPham,
        lsp.TenLoai,
        sp.MoTa,
        sp.DonViTinh,
        CASE sp.TrangThai WHEN 1 THEN N'Đang kinh doanh' ELSE N'Ngừng kinh doanh' END AS TrangThai,
        -- Màu sắc (ghép chuỗi)
        STUFF((
            SELECT N', ' + ms.TenMau
            FROM   SanPham_MauSac spm
                   INNER JOIN MauSac ms ON spm.MaMau = ms.MaMau
            WHERE  spm.MaSanPham = sp.MaSanPham
            FOR XML PATH(''), TYPE
        ).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS DanhSachMau,
        -- Kích thước (ghép chuỗi)
        STUFF((
            SELECT N', ' + kt.TenSize
            FROM   SanPham_KichThuoc spk
                   INNER JOIN KichThuoc kt ON spk.MaSize = kt.MaSize
            WHERE  spk.MaSanPham = sp.MaSanPham
            FOR XML PATH(''), TYPE
        ).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS DanhSachSize
    FROM   SanPham     sp
           INNER JOIN LoaiSanPham lsp ON sp.MaLoai = lsp.MaLoai
    WHERE  (@TuKhoa IS NULL OR sp.TenSanPham LIKE N'%' + @TuKhoa + N'%')
      AND  (@MaLoai IS NULL OR sp.MaLoai = @MaLoai)
    ORDER BY lsp.TenLoai, sp.TenSanPham;
END;
GO

-- --------------------------------------------------------------------------
-- SP-08: Cập nhật thông tin cá nhân (người dùng tự cập nhật)
--        Chỉ cho phép sửa SoDienThoai và Email cá nhân.
-- --------------------------------------------------------------------------
CREATE PROCEDURE SP_CapNhatThongTinCaNhan
    @MaNhanVien  INT,
    @SoDienThoai VARCHAR(15)  = NULL,
    @Email       VARCHAR(150) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM NhanVien WHERE MaNhanVien = @MaNhanVien)
    BEGIN
        SELECT 0 AS KetQua, N'Nhân viên không tồn tại.' AS ThongBao;
        RETURN;
    END

    -- Kiểm tra email không trùng với người khác
    IF @Email IS NOT NULL AND EXISTS (
        SELECT 1 FROM NhanVien
        WHERE  Email = @Email AND MaNhanVien <> @MaNhanVien
    )
    BEGIN
        SELECT 0 AS KetQua, N'Email đã được sử dụng bởi nhân viên khác.' AS ThongBao;
        RETURN;
    END

    UPDATE NhanVien
    SET    SoDienThoai = ISNULL(@SoDienThoai, SoDienThoai),
           Email       = ISNULL(@Email,       Email)
    WHERE  MaNhanVien  = @MaNhanVien;

    SELECT 1 AS KetQua, N'Cập nhật thông tin cá nhân thành công.' AS ThongBao;
END;
GO

/*==============================================================================
  PHẦN 5: VIEW
==============================================================================*/

-- --------------------------------------------------------------------------
-- V-01: Danh sách nhân viên đầy đủ thông tin
-- --------------------------------------------------------------------------
CREATE VIEW V_DanhSachNhanVien
AS
SELECT
    nv.MaNhanVien,
    nv.HoTen,
    nv.NgaySinh,
    nv.GioiTinh,
    nv.SoDienThoai,
    nv.Email,
    nv.DiaChi,
    ISNULL(bp.TenBoPhan, N'(Chưa phân công)') AS TenBoPhan,
    ISNULL(cv.TenChucVu, N'(Chưa phân công)') AS TenChucVu,
    CASE nv.TrangThai WHEN 1 THEN N'Đang làm việc' ELSE N'Đã nghỉ' END AS TrangThaiNV,
    ISNULL(tk.TenDangNhap, N'(Chưa có tài khoản)') AS TenDangNhap,
    ISNULL(vt.TenVaiTro, N'')                       AS VaiTro,
    CASE tk.TrangThai WHEN 1 THEN N'Hoạt động' WHEN 0 THEN N'Bị khoá' ELSE N'(Chưa có tài khoản)' END AS TrangThaiTK,
    nv.NgayTao,
    nv.NgayCapNhat
FROM   NhanVien  nv
       LEFT JOIN BoPhan   bp ON nv.MaBoPhan  = bp.MaBoPhan
       LEFT JOIN ChucVu   cv ON nv.MaChucVu  = cv.MaChucVu
       LEFT JOIN TaiKhoan tk ON nv.MaNhanVien = tk.MaNhanVien
       LEFT JOIN VaiTro   vt ON tk.MaVaiTro   = vt.MaVaiTro;
GO

-- --------------------------------------------------------------------------
-- V-02: Danh sách sản phẩm kèm loại
-- --------------------------------------------------------------------------
CREATE VIEW V_DanhSachSanPham
AS
SELECT
    sp.MaSanPham,
    sp.TenSanPham,
    lsp.MaLoai,
    lsp.TenLoai,
    sp.MoTa,
    sp.DonViTinh,
    CASE sp.TrangThai WHEN 1 THEN N'Đang kinh doanh' ELSE N'Ngừng kinh doanh' END AS TrangThai,
    sp.NgayTao,
    sp.NgayCapNhat
FROM   SanPham     sp
       INNER JOIN LoaiSanPham lsp ON sp.MaLoai = lsp.MaLoai;
GO

-- --------------------------------------------------------------------------
-- V-03: Chi tiết sản phẩm theo từng cặp (Màu, Size)
--       [FIX-1] Dùng STUFF/FOR XML thay vì JOIN chéo để tránh tích Descartes
-- --------------------------------------------------------------------------
CREATE VIEW V_ChiTietSanPham
AS
SELECT
    sp.MaSanPham,
    sp.TenSanPham,
    lsp.TenLoai,
    STUFF((
        SELECT N', ' + ms.TenMau
        FROM   SanPham_MauSac spm
               INNER JOIN MauSac ms ON spm.MaMau = ms.MaMau
        WHERE  spm.MaSanPham = sp.MaSanPham
        FOR XML PATH(''), TYPE
    ).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS DanhSachMau,
    STUFF((
        SELECT N', ' + kt.TenSize
        FROM   SanPham_KichThuoc spk
               INNER JOIN KichThuoc kt ON spk.MaSize = kt.MaSize
        WHERE  spk.MaSanPham = sp.MaSanPham
        FOR XML PATH(''), TYPE
    ).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS DanhSachSize
FROM   SanPham     sp
       INNER JOIN LoaiSanPham lsp ON sp.MaLoai = lsp.MaLoai;
GO

-- --------------------------------------------------------------------------
-- V-04: Tổng quan tài khoản (Admin dùng để kiểm soát)
-- --------------------------------------------------------------------------
CREATE VIEW V_TongQuanTaiKhoan
AS
SELECT
    tk.MaTaiKhoan,
    tk.TenDangNhap,
    nv.HoTen,
    vt.TenVaiTro,
    bp.TenBoPhan,
    CASE tk.TrangThai WHEN 1 THEN N'Hoạt động' ELSE N'Bị khoá' END AS TrangThai,
    tk.NgayTao,
    tk.NgayCapNhat
FROM   TaiKhoan  tk
       INNER JOIN NhanVien nv ON tk.MaNhanVien = nv.MaNhanVien
       INNER JOIN VaiTro   vt ON tk.MaVaiTro   = vt.MaVaiTro
       LEFT  JOIN BoPhan   bp ON nv.MaBoPhan   = bp.MaBoPhan;
GO

/*==============================================================================
  PHẦN 6: DỮ LIỆU MẪU (Seed Data)
==============================================================================*/

-- Vai trò
INSERT INTO VaiTro (TenVaiTro, MoTa) VALUES
    (N'Admin',                    N'Quản trị toàn bộ hệ thống'),
    (N'QuanLySanXuat',            N'Quản lý bộ phận sản xuất'),
    (N'QuanLyKiemDinhChatLuong',  N'Quản lý kiểm định chất lượng'),
    (N'QuanLyKho',                N'Quản lý kho hàng');
GO

-- Bộ phận
INSERT INTO BoPhan (TenBoPhan, MoTa) VALUES
    (N'Ban Giám Đốc',         N'Lãnh đạo doanh nghiệp'),
    (N'Sản Xuất',             N'Bộ phận sản xuất hàng may mặc'),
    (N'Kiểm Định Chất Lượng', N'Bộ phận kiểm tra chất lượng sản phẩm'),
    (N'Kho',                  N'Bộ phận quản lý kho hàng');
GO

-- Chức vụ
INSERT INTO ChucVu (TenChucVu) VALUES
    (N'Giám Đốc'),
    (N'Quản Lý'),
    (N'Nhân Viên');
GO

-- Nhân viên mẫu
INSERT INTO NhanVien (HoTen, NgaySinh, GioiTinh, SoDienThoai, Email, DiaChi, MaBoPhan, MaChucVu)
VALUES
    (N'Nguyễn Văn An',    '1985-01-15', N'Nam', '0901234567', 'an.nv@company.com',    N'TP. Hồ Chí Minh', 1, 1),
    (N'Trần Thị Bình',    '1990-03-20', N'Nữ',  '0912345678', 'binh.tt@company.com',  N'TP. Hồ Chí Minh', 2, 2),
    (N'Lê Văn Cường',     '1988-07-10', N'Nam', '0923456789', 'cuong.lv@company.com', N'Bình Dương',       3, 2),
    (N'Phạm Thị Dung',    '1992-11-05', N'Nữ',  '0934567890', 'dung.pt@company.com',  N'Đồng Nai',         4, 2);
GO

-- Tài khoản
-- Mật khẩu mẫu: "Password@123"
-- Hash SHA-256: 0a041b9462caa4a31bac3567e0b6e6fd9100787db2ab433d96f6d178cabfce90
-- QUAN TRỌNG: Trong ứng dụng thực, dùng bcrypt/Argon2 và thêm salt!
DECLARE @HashMauTam VARCHAR(256) = '0a041b9462caa4a31bac3567e0b6e6fd9100787db2ab433d96f6d178cabfce90';

INSERT INTO TaiKhoan (MaNhanVien, TenDangNhap, MatKhau, MaVaiTro, TrangThai)
VALUES
    (1, 'admin',     @HashMauTam, 1, 1),
    (2, 'sanxuat01', @HashMauTam, 2, 1),
    (3, 'kiemdinh01',@HashMauTam, 3, 1),
    (4, 'kho01',     @HashMauTam, 4, 1);
GO

-- Loại sản phẩm
INSERT INTO LoaiSanPham (TenLoai, MoTa) VALUES
    (N'Áo',   N'Các loại áo (polo, sơ mi, thun, khoác...)'),
    (N'Quần', N'Các loại quần (kaki, jeans, short, tây...)');
GO

-- Sản phẩm
INSERT INTO SanPham (TenSanPham, MaLoai, MoTa, DonViTinh) VALUES
    (N'Áo Polo Nam',      1, N'Áo polo nam vải cotton pique thoáng mát', N'Cái'),
    (N'Áo Sơ Mi Nữ',      1, N'Áo sơ mi nữ vải lụa cao cấp, form chuẩn', N'Cái'),
    (N'Áo Thun Nam',       1, N'Áo thun nam vải cotton 100%', N'Cái'),
    (N'Quần Kaki Nam',     2, N'Quần kaki nam phong cách lịch sự', N'Cái'),
    (N'Quần Jeans Nữ',    2, N'Quần jeans nữ dáng slim fit co giãn 4 chiều', N'Cái'),
    (N'Quần Short Nam',    2, N'Quần short nam vải thun thể thao', N'Cái');
GO

-- Màu sắc
INSERT INTO MauSac (TenMau, MaHex) VALUES
    (N'Trắng',     '#FFFFFF'),
    (N'Đen',       '#000000'),
    (N'Xanh Navy', '#1B2A4A'),
    (N'Be',        '#F5F0DC'),
    (N'Xám',       '#808080'),
    (N'Đỏ Đô',    '#8B0000'),
    (N'Xanh Lá',  '#228B22');
GO

-- Kích thước
INSERT INTO KichThuoc (TenSize) VALUES
    (N'S'), (N'M'), (N'L'), (N'XL'), (N'XXL'),
    (N'28'), (N'29'), (N'30'), (N'31'), (N'32');
GO

-- Gán màu sắc cho sản phẩm
INSERT INTO SanPham_MauSac (MaSanPham, MaMau) VALUES
    -- Áo Polo Nam: Trắng, Đen, Xanh Navy, Xám
    (1,1),(1,2),(1,3),(1,5),
    -- Áo Sơ Mi Nữ: Trắng, Be, Xanh Navy
    (2,1),(2,4),(2,3),
    -- Áo Thun Nam: Trắng, Đen, Đỏ Đô, Xanh Lá
    (3,1),(3,2),(3,6),(3,7),
    -- Quần Kaki Nam: Be, Xám, Đen
    (4,4),(4,5),(4,2),
    -- Quần Jeans Nữ: Đen, Xám, Xanh Navy
    (5,2),(5,5),(5,3),
    -- Quần Short Nam: Đen, Xám, Xanh Navy, Xanh Lá
    (6,2),(6,5),(6,3),(6,7);
GO

-- Gán kích thước cho sản phẩm
INSERT INTO SanPham_KichThuoc (MaSanPham, MaSize) VALUES
    -- Áo Polo Nam: S, M, L, XL, XXL
    (1,1),(1,2),(1,3),(1,4),(1,5),
    -- Áo Sơ Mi Nữ: S, M, L, XL
    (2,1),(2,2),(2,3),(2,4),
    -- Áo Thun Nam: S, M, L, XL, XXL
    (3,1),(3,2),(3,3),(3,4),(3,5),
    -- Quần Kaki Nam: 28, 29, 30, 31, 32
    (4,6),(4,7),(4,8),(4,9),(4,10),
    -- Quần Jeans Nữ: 28, 29, 30, 31
    (5,6),(5,7),(5,8),(5,9),
    -- Quần Short Nam: S, M, L, XL
    (6,1),(6,2),(6,3),(6,4);
GO

/*==============================================================================
  PHẦN 7: KIỂM TRA NHANH (Có thể chạy để xác nhận)
==============================================================================*/

PRINT N'';
PRINT N'============================================================';
PRINT N'  KIỂM TRA DỮ LIỆU SAU KHI KHỞI TẠO';
PRINT N'============================================================';

PRINT N'';
PRINT N'--- Danh sách nhân viên ---';
SELECT * FROM V_DanhSachNhanVien;

PRINT N'';
PRINT N'--- Danh sách sản phẩm ---';
SELECT * FROM V_DanhSachSanPham;

PRINT N'';
PRINT N'--- Chi tiết sản phẩm (mẫu: Áo Polo Nam) ---';
SELECT * FROM V_ChiTietSanPham WHERE TenSanPham = N'Áo Polo Nam';

PRINT N'';
PRINT N'--- Tổng quan tài khoản ---';
SELECT * FROM V_TongQuanTaiKhoan;

PRINT N'';
PRINT N'============================================================';
PRINT N'  CSDL QuanLySanXuatPhanPhoi đã được tạo thành công!';
PRINT N'  Phiên bản: 1.0 | Ngày: 16/05/2026';
PRINT N'============================================================';
GO
