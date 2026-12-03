-- Chạy trong HighlandsDB sau sql/cai-dat.sql của Nhân viên.
IF OBJECT_ID('dbo.tai_khoan_kh','U') IS NULL
CREATE TABLE dbo.tai_khoan_kh (
 id BIGINT IDENTITY PRIMARY KEY, ten_dang_nhap NVARCHAR(50) NOT NULL UNIQUE,
 mat_khau_hash NVARCHAR(250) NOT NULL, ho_ten NVARCHAR(100) NOT NULL,
 so_dien_thoai NVARCHAR(20) NOT NULL, dia_chi NVARCHAR(300) NOT NULL,
 sai INT NOT NULL DEFAULT 0, khoa_den DATETIME2 NULL
);
-- Nâng cấp bảng tài khoản khách đã tồn tại; giữ nguyên dữ liệu.
IF COL_LENGTH(N'dbo.tai_khoan_kh', N'sai') IS NULL
    ALTER TABLE dbo.tai_khoan_kh ADD sai INT NOT NULL DEFAULT (0) WITH VALUES;
IF COL_LENGTH(N'dbo.tai_khoan_kh', N'khoa_den') IS NULL
    ALTER TABLE dbo.tai_khoan_kh ADD khoa_den DATETIME2 NULL;
IF OBJECT_ID('dbo.danh_gia_kh','U') IS NULL
CREATE TABLE dbo.danh_gia_kh (
 id BIGINT IDENTITY PRIMARY KEY, khach_hang_id BIGINT NOT NULL REFERENCES dbo.tai_khoan_kh(id),
 don_ban_ct_id BIGINT NOT NULL REFERENCES dbo.don_ban_ct(id),
 sao INT NOT NULL CHECK(sao BETWEEN 1 AND 5), noi_dung NVARCHAR(500) NOT NULL,
 ngay_tao DATETIME2 NOT NULL DEFAULT SYSDATETIME(), UNIQUE(khach_hang_id,don_ban_ct_id)
);
IF OBJECT_ID('dbo.phan_hoi_kh','U') IS NULL
CREATE TABLE dbo.phan_hoi_kh (
 id BIGINT IDENTITY PRIMARY KEY, khach_hang_id BIGINT NOT NULL REFERENCES dbo.tai_khoan_kh(id),
 noi_dung NVARCHAR(1000) NOT NULL, ngay_tao DATETIME2 NOT NULL DEFAULT SYSDATETIME()
);
