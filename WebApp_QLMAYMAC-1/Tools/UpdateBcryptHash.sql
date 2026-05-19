-- C?p nh?t m?t kh?u t?t c? tài kho?n m?u sang BCrypt hash
-- M?t kh?u g?c: Password@123
-- BCrypt hash (workFactor=12): $2a$12$ALJS0HXIMdPJ6n8yddukUuDqL4g6MQHaSRIR1M4fo8GyNCk7./udu

USE QuanLySanXuatPhanPhoi;
GO

DECLARE @BcryptHash VARCHAR(256) = '$2a$12$ALJS0HXIMdPJ6n8yddukUuDqL4g6MQHaSRIR1M4fo8GyNCk7./udu';

UPDATE TaiKhoan SET MatKhau = @BcryptHash;
GO

-- Ki?m tra k?t qu?
SELECT
    MaTaiKhoan,
    TenDangNhap,
    LEN(MatKhau) AS DooDaiHash,
    LEFT(MatKhau, 7) AS KieuHash,   -- Ph?i là '$2a$12$'
    TrangThai
FROM TaiKhoan;
GO
