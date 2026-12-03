-- Chạy trong SSMS. Chạy lại nhiều lần vẫn an toàn (bảng đã có thì bỏ qua).
-- Cuối file có phần thêm ràng buộc UNIQUE: nếu DB cũ đang có dữ liệu trùng thì nó chỉ báo, không thêm.
IF DB_ID('HighlandsDB') IS NULL CREATE DATABASE HighlandsDB;
GO
USE HighlandsDB;
GO
IF OBJECT_ID('danh_muc') IS NULL
CREATE TABLE danh_muc (
    id  BIGINT IDENTITY(1,1) PRIMARY KEY,
    ten NVARCHAR(100) NOT NULL
);
IF OBJECT_ID('san_pham') IS NULL
CREATE TABLE san_pham (
    id          BIGINT IDENTITY(1,1) PRIMARY KEY,
    ten         NVARCHAR(100) NOT NULL,
    gia         BIGINT NOT NULL,
    danh_muc_id BIGINT NOT NULL REFERENCES danh_muc(id),
    hinh_anh    NVARCHAR(500) NULL
);
IF OBJECT_ID('topping') IS NULL
CREATE TABLE topping (
    id       BIGINT IDENTITY(1,1) PRIMARY KEY,
    ten      NVARCHAR(100) NOT NULL,
    gia      BIGINT NOT NULL,
    hinh_anh NVARCHAR(500) NULL
);
IF OBJECT_ID('khuyen_mai') IS NULL
CREATE TABLE khuyen_mai (
    id             BIGINT IDENTITY(1,1) PRIMARY KEY,
    ten            NVARCHAR(100) NOT NULL,
    phan_tram_giam FLOAT NOT NULL,
    ngay_bat_dau   DATE NULL,
    ngay_ket_thuc  DATE NULL,
    hinh_anh       NVARCHAR(500) NULL,
    ma             NVARCHAR(50) NULL,
    loai           NVARCHAR(20) NULL,
    so_tien_giam   BIGINT NULL,
    don_toi_thieu  BIGINT NULL
);
IF OBJECT_ID('don_hang') IS NULL
CREATE TABLE don_hang (
    id       BIGINT IDENTITY(1,1) PRIMARY KEY,
    ngay_dat DATE NOT NULL,
    tong_tien BIGINT NOT NULL
);
IF OBJECT_ID('chi_tiet_don_hang') IS NULL
CREATE TABLE chi_tiet_don_hang (
    id          BIGINT IDENTITY(1,1) PRIMARY KEY,
    don_hang_id BIGINT NOT NULL REFERENCES don_hang(id),
    san_pham_id BIGINT NOT NULL REFERENCES san_pham(id),
    so_luong    INT NOT NULL,
    don_gia     BIGINT NOT NULL
);
GO

-- ===== Ràng buộc UNIQUE (chống trùng khi 2 người thêm cùng lúc) =====
-- Mỗi mục: nếu dữ liệu đang trùng thì chỉ in cảnh báo, hãy xóa/sửa dòng trùng rồi chạy lại.
SET QUOTED_IDENTIFIER ON;
GO

IF EXISTS (SELECT 1 FROM danh_muc GROUP BY ten HAVING COUNT(*) > 1)
    PRINT N'danh_muc.ten đang có dữ liệu trùng - chưa thêm UNIQUE';
ELSE IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_danh_muc_ten' AND object_id = OBJECT_ID('danh_muc'))
    CREATE UNIQUE INDEX UX_danh_muc_ten ON danh_muc(ten);
GO

IF EXISTS (SELECT 1 FROM topping GROUP BY ten HAVING COUNT(*) > 1)
    PRINT N'topping.ten đang có dữ liệu trùng - chưa thêm UNIQUE';
ELSE IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_topping_ten' AND object_id = OBJECT_ID('topping'))
    CREATE UNIQUE INDEX UX_topping_ten ON topping(ten);
GO

IF EXISTS (SELECT 1 FROM san_pham GROUP BY ten, danh_muc_id HAVING COUNT(*) > 1)
    PRINT N'san_pham (ten, danh_muc_id) đang có dữ liệu trùng - chưa thêm UNIQUE';
ELSE IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_san_pham_ten_dm' AND object_id = OBJECT_ID('san_pham'))
    CREATE UNIQUE INDEX UX_san_pham_ten_dm ON san_pham(ten, danh_muc_id);
GO

-- Mã khuyến mãi được phép để trống (NULL) nên dùng filtered index, chỉ bắt trùng khi có mã
IF EXISTS (SELECT 1 FROM khuyen_mai WHERE ma IS NOT NULL GROUP BY ma HAVING COUNT(*) > 1)
    PRINT N'khuyen_mai.ma đang có dữ liệu trùng - chưa thêm UNIQUE';
ELSE IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_khuyen_mai_ma' AND object_id = OBJECT_ID('khuyen_mai'))
    CREATE UNIQUE INDEX UX_khuyen_mai_ma ON khuyen_mai(ma) WHERE ma IS NOT NULL;
GO
