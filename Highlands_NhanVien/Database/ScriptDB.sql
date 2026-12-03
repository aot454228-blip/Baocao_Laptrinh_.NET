-- Script cài đặt đầy đủ cho SSMS: chạy trên máy thử nghiệm, sao lưu DB cũ trước.
-- Tạo bảng nếu thiếu, giữ dữ liệu hiện có. Không DROP/TRUNCATE.
-- Các batch SSMS-ONLY không chạy tự động từ app.
-- Cài đặt CSDL cho ứng dụng Nhân viên bán hàng. Chạy lại nhiều lần vẫn an toàn.
-- Ứng dụng tự chạy file này (nhúng trong exe) khi thiếu bảng; bạn cũng có thể chạy tay trong SSMS.
-- Chỉ THÊM bảng/cột mới, không đổi hay xóa gì của phần Quản lý.

-- SSMS-ONLY
IF DB_ID('HighlandsDB') IS NULL CREATE DATABASE HighlandsDB;
GO
-- SSMS-ONLY
USE HighlandsDB;
GO

-- ===== Bảng gốc (giống bản Quản lý; đã có thì bỏ qua) =====
IF OBJECT_ID('danh_muc') IS NULL
CREATE TABLE danh_muc (
    id  BIGINT IDENTITY(1,1) PRIMARY KEY,
    ten NVARCHAR(100) NOT NULL
);
GO
IF OBJECT_ID('san_pham') IS NULL
CREATE TABLE san_pham (
    id          BIGINT IDENTITY(1,1) PRIMARY KEY,
    ten         NVARCHAR(100) NOT NULL,
    gia         BIGINT NOT NULL,
    danh_muc_id BIGINT NOT NULL REFERENCES danh_muc(id),
    hinh_anh    NVARCHAR(500) NULL
);
GO
IF OBJECT_ID('topping') IS NULL
CREATE TABLE topping (
    id       BIGINT IDENTITY(1,1) PRIMARY KEY,
    ten      NVARCHAR(100) NOT NULL,
    gia      BIGINT NOT NULL,
    hinh_anh NVARCHAR(500) NULL
);
GO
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
GO
IF OBJECT_ID('don_hang') IS NULL
CREATE TABLE don_hang (
    id        BIGINT IDENTITY(1,1) PRIMARY KEY,
    ngay_dat  DATE NOT NULL,
    tong_tien BIGINT NOT NULL
);
GO
IF OBJECT_ID('chi_tiet_don_hang') IS NULL
CREATE TABLE chi_tiet_don_hang (
    id          BIGINT IDENTITY(1,1) PRIMARY KEY,
    don_hang_id BIGINT NOT NULL REFERENCES don_hang(id),
    san_pham_id BIGINT NOT NULL REFERENCES san_pham(id),
    so_luong    INT NOT NULL,
    don_gia     BIGINT NOT NULL
);
GO
IF OBJECT_ID('phieu_nhap') IS NULL
CREATE TABLE phieu_nhap (
    id        BIGINT IDENTITY(1,1) PRIMARY KEY,
    ngay_nhap DATE NOT NULL,
    tong_tien BIGINT NOT NULL
);
GO

-- ===== Kích cỡ ly: giá gốc của sản phẩm tính cho cỡ có phụ thu 0; sửa phụ thu ngay trong bảng nếu cần =====
IF OBJECT_ID('kich_co') IS NULL
CREATE TABLE kich_co (
    id      BIGINT IDENTITY(1,1) PRIMARY KEY,
    ma      NVARCHAR(10) NOT NULL UNIQUE,
    ten     NVARCHAR(50) NOT NULL,
    phu_thu BIGINT NOT NULL CONSTRAINT DF_kich_co_phu_thu DEFAULT 0,
    thu_tu  INT NOT NULL CONSTRAINT DF_kich_co_thu_tu DEFAULT 0
);
GO
IF NOT EXISTS (SELECT 1 FROM kich_co)
    INSERT INTO kich_co (ma, ten, phu_thu, thu_tu) VALUES
        (N'S', N'Nhỏ', 0, 1), (N'M', N'Vừa', 10000, 2), (N'L', N'Lớn', 20000, 3);
GO

-- ===== Cột mới cho đơn hàng (đều cho phép NULL / có mặc định nên không ảnh hưởng chức năng Quản lý và bản Java) =====
IF COL_LENGTH('don_hang', 'thoi_gian') IS NULL ALTER TABLE don_hang ADD thoi_gian DATETIME2 NULL;
IF COL_LENGTH('don_hang', 'giam_gia') IS NULL ALTER TABLE don_hang ADD giam_gia BIGINT NOT NULL CONSTRAINT DF_don_hang_giam_gia DEFAULT 0;
IF COL_LENGTH('don_hang', 'ma_khuyen_mai') IS NULL ALTER TABLE don_hang ADD ma_khuyen_mai NVARCHAR(50) NULL;
IF COL_LENGTH('don_hang', 'ten_khuyen_mai') IS NULL ALTER TABLE don_hang ADD ten_khuyen_mai NVARCHAR(100) NULL;
IF COL_LENGTH('don_hang', 'phuong_thuc') IS NULL ALTER TABLE don_hang ADD phuong_thuc NVARCHAR(20) NULL;
IF COL_LENGTH('don_hang', 'tien_khach_dua') IS NULL ALTER TABLE don_hang ADD tien_khach_dua BIGINT NULL;
IF COL_LENGTH('don_hang', 'tien_thoi') IS NULL ALTER TABLE don_hang ADD tien_thoi BIGINT NULL;
IF COL_LENGTH('don_hang', 'nhan_vien') IS NULL ALTER TABLE don_hang ADD nhan_vien NVARCHAR(100) NULL;
GO
IF COL_LENGTH('chi_tiet_don_hang', 'kich_co') IS NULL ALTER TABLE chi_tiet_don_hang ADD kich_co NVARCHAR(10) NULL;
IF COL_LENGTH('chi_tiet_don_hang', 'ghi_chu') IS NULL ALTER TABLE chi_tiet_don_hang ADD ghi_chu NVARCHAR(200) NULL;
GO

-- ===== Topping của từng dòng trong đơn =====
-- chi_tiet_don_hang.don_gia = đơn giá 1 ly ĐÃ gồm phụ thu size + topping,
-- nên các báo cáo cũ (SUM(so_luong * don_gia)) vẫn đúng.
IF OBJECT_ID('chi_tiet_topping') IS NULL
CREATE TABLE chi_tiet_topping (
    id         BIGINT IDENTITY(1,1) PRIMARY KEY,
    chi_tiet_id BIGINT NOT NULL REFERENCES chi_tiet_don_hang(id),
    topping_id BIGINT NOT NULL REFERENCES topping(id),
    ten        NVARCHAR(100) NOT NULL,
    so_luong   INT NOT NULL CONSTRAINT DF_ctt_so_luong DEFAULT 1,
    don_gia    BIGINT NOT NULL
);
GO

-- =====================================================================================
-- PHÂN HỆ NHÂN VIÊN: tài khoản, sổ đơn hàng (tại quầy + online), nhật ký trạng thái
-- =====================================================================================
-- NGUYÊN TẮC TƯƠNG THÍCH VỚI QUẢN LÝ: trang Thống kê của Quản lý tính doanh thu bằng
-- SUM(don_hang.tong_tien) và SUM(chi_tiet_don_hang.so_luong * don_gia) mà KHÔNG lọc trạng thái.
-- Vì vậy don_hang / chi_tiet_don_hang CHỈ được ghi khi đơn đã THU TIỀN (đúng một lần).
-- Đơn chưa thanh toán, đơn online chưa hoàn thành, đơn đã hủy chỉ nằm trong các bảng don_ban* bên dưới.
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID('tai_khoan_nv') IS NULL
CREATE TABLE tai_khoan_nv (
    id                 BIGINT IDENTITY(1,1) PRIMARY KEY,
    ten_dang_nhap      NVARCHAR(50)  NOT NULL,
    ho_ten             NVARCHAR(100) NOT NULL,
    vai_tro            NVARCHAR(20)  NOT NULL CONSTRAINT DF_tai_khoan_nv_vai_tro DEFAULT N'NHAN_VIEN',
    mat_khau_hash      NVARCHAR(300) NOT NULL,   -- PBKDF2 (muối riêng từng người); KHÔNG lưu mật khẩu gốc
    hoat_dong          BIT NOT NULL CONSTRAINT DF_tai_khoan_nv_hoat_dong DEFAULT 1,
    so_lan_sai         INT NOT NULL CONSTRAINT DF_tai_khoan_nv_so_lan_sai DEFAULT 0,
    khoa_den           DATETIME2 NULL,
    lan_dang_nhap_cuoi DATETIME2 NULL,
    ngay_tao           DATETIME2 NOT NULL CONSTRAINT DF_tai_khoan_nv_ngay_tao DEFAULT SYSDATETIME(),
    CONSTRAINT CK_tai_khoan_nv_vai_tro CHECK (vai_tro IN (N'NHAN_VIEN', N'QUAN_LY'))
);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_tai_khoan_nv_ten_dang_nhap' AND object_id = OBJECT_ID('tai_khoan_nv'))
    CREATE UNIQUE INDEX UX_tai_khoan_nv_ten_dang_nhap ON tai_khoan_nv(ten_dang_nhap);
GO

-- Sổ đơn hàng của phân hệ nhân viên. Nguồn: TAI_QUAY (bán trực tiếp) hoặc ONLINE (từ phân hệ khách hàng).
--   TAI_QUAY: CHUA_THANH_TOAN -> DA_THANH_TOAN | DA_HUY
--   ONLINE  : CHO_XAC_NHAN -> DA_XAC_NHAN -> HOAN_THANH ; CHO_XAC_NHAN/DA_XAC_NHAN -> DA_HUY   (không có "Đang pha chế")
-- don_hang_id chỉ có giá trị khi đơn đã thu tiền; mỗi don_hang chỉ gắn với tối đa một don_ban (index UNIQUE bên dưới).
IF OBJECT_ID('don_ban') IS NULL
CREATE TABLE don_ban (
    id               BIGINT IDENTITY(1,1) PRIMARY KEY,
    nguon            NVARCHAR(10)  NOT NULL CONSTRAINT DF_don_ban_nguon DEFAULT N'TAI_QUAY',
    trang_thai       NVARCHAR(20)  NOT NULL,
    ma_ngoai         NVARCHAR(50)  NULL,          -- mã đơn bên phân hệ khách hàng (chống nhận trùng)
    khach_hang_id    BIGINT        NULL,          -- tham chiếu mềm tới phân hệ khách hàng (chưa có khóa ngoại)
    ten_khach        NVARCHAR(100) NULL,
    so_dien_thoai    NVARCHAR(20)  NULL,
    dia_chi          NVARCHAR(300) NULL,
    ghi_chu          NVARCHAR(500) NULL,
    nhan_vien_id     BIGINT        NULL REFERENCES tai_khoan_nv(id),   -- người tạo / tiếp nhận
    ten_nhan_vien    NVARCHAR(100) NULL,                            -- họ tên lúc tạo (cũng dùng cho đơn cũ)
    nhan_vien_thu_id BIGINT        NULL REFERENCES tai_khoan_nv(id),   -- người thu tiền
    ngay_tao         DATETIME2 NOT NULL CONSTRAINT DF_don_ban_ngay_tao DEFAULT SYSDATETIME(),
    ngay_cap_nhat    DATETIME2 NOT NULL CONSTRAINT DF_don_ban_ngay_cap_nhat DEFAULT SYSDATETIME(),
    ngay_thanh_toan  DATETIME2 NULL,
    tam_tinh         BIGINT NOT NULL CONSTRAINT DF_don_ban_tam_tinh DEFAULT 0,
    giam_gia         BIGINT NOT NULL CONSTRAINT DF_don_ban_giam_gia DEFAULT 0,
    tong_tien        BIGINT NOT NULL CONSTRAINT DF_don_ban_tong_tien DEFAULT 0,
    ma_khuyen_mai    NVARCHAR(50)  NULL,
    ten_khuyen_mai   NVARCHAR(100) NULL,
    phuong_thuc      NVARCHAR(20)  NULL,          -- TIEN_MAT | CHUYEN_KHOAN (đơn cũ có thể là THE)
    tien_khach_dua   BIGINT NULL,
    tien_thoi        BIGINT NULL,                 -- tiền thừa trả khách
    don_hang_id      BIGINT NULL REFERENCES don_hang(id),
    ly_do_huy        NVARCHAR(200) NULL,
    CONSTRAINT CK_don_ban_trang_thai CHECK (
        (nguon = N'TAI_QUAY' AND trang_thai IN (N'CHUA_THANH_TOAN', N'DA_THANH_TOAN', N'DA_HUY'))
     OR (nguon = N'ONLINE'   AND trang_thai IN (N'CHO_XAC_NHAN', N'DA_XAC_NHAN', N'HOAN_THANH', N'DA_HUY')))
);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_don_ban_don_hang' AND object_id = OBJECT_ID('don_ban'))
    CREATE UNIQUE INDEX UX_don_ban_don_hang ON don_ban(don_hang_id) WHERE don_hang_id IS NOT NULL;
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_don_ban_ma_ngoai' AND object_id = OBJECT_ID('don_ban'))
    CREATE UNIQUE INDEX UX_don_ban_ma_ngoai ON don_ban(nguon, ma_ngoai) WHERE ma_ngoai IS NOT NULL;
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_don_ban_trang_thai' AND object_id = OBJECT_ID('don_ban'))
    CREATE INDEX IX_don_ban_trang_thai ON don_ban(trang_thai, ngay_tao);
GO

-- Tham chiếu sản phẩm/topping là "mềm" (không khóa ngoại) để đơn tạm/đơn online không chặn Quản lý xóa món;
-- tên và giá được lưu lại nên đơn vẫn hiển thị đúng.
IF OBJECT_ID('don_ban_ct') IS NULL
CREATE TABLE don_ban_ct (
    id              BIGINT IDENTITY(1,1) PRIMARY KEY,
    don_ban_id      BIGINT NOT NULL REFERENCES don_ban(id),
    san_pham_id     BIGINT NOT NULL,
    ten_san_pham    NVARCHAR(100) NOT NULL,
    kich_co         NVARCHAR(10) NULL,
    so_luong        INT NOT NULL,
    don_gia         BIGINT NOT NULL,              -- đơn giá 1 ly đã gồm phụ thu size + topping
    ghi_chu         NVARCHAR(200) NULL,
    chi_tiet_goc_id BIGINT NULL                   -- chi_tiet_don_hang.id tương ứng (chỉ dùng khi đồng bộ đơn cũ)
);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_don_ban_ct_don' AND object_id = OBJECT_ID('don_ban_ct'))
    CREATE INDEX IX_don_ban_ct_don ON don_ban_ct(don_ban_id);
GO
IF OBJECT_ID('don_ban_topping') IS NULL
CREATE TABLE don_ban_topping (
    id         BIGINT IDENTITY(1,1) PRIMARY KEY,
    ct_id      BIGINT NOT NULL REFERENCES don_ban_ct(id),
    topping_id BIGINT NOT NULL,
    ten        NVARCHAR(100) NOT NULL,
    don_gia    BIGINT NOT NULL
);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_don_ban_topping_ct' AND object_id = OBJECT_ID('don_ban_topping'))
    CREATE INDEX IX_don_ban_topping_ct ON don_ban_topping(ct_id);
GO

-- Nhật ký đổi trạng thái (phân hệ khách hàng có thể đọc để đồng bộ/hiển thị lịch sử đơn)
IF OBJECT_ID('don_ban_nhat_ky') IS NULL
CREATE TABLE don_ban_nhat_ky (
    id           BIGINT IDENTITY(1,1) PRIMARY KEY,
    don_ban_id   BIGINT NOT NULL REFERENCES don_ban(id),
    thoi_gian    DATETIME2 NOT NULL CONSTRAINT DF_don_ban_nk_tg DEFAULT SYSDATETIME(),
    nhan_vien_id BIGINT NULL,
    tu_trang_thai  NVARCHAR(20) NULL,
    den_trang_thai NVARCHAR(20) NOT NULL,
    ghi_chu      NVARCHAR(200) NULL
);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_don_ban_nk_don' AND object_id = OBJECT_ID('don_ban_nhat_ky'))
    CREATE INDEX IX_don_ban_nk_don ON don_ban_nhat_ky(don_ban_id, thoi_gian);
GO

-- CSDL khách hàng (bản cài đặt thủ công).
-- SSMS-ONLY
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
GO

-- Các chỉ mục chống trùng (chỉ thêm nếu dữ liệu phù hợp).
-- SSMS-ONLY
-- ===== Ràng buộc UNIQUE (chống trùng khi 2 người thêm cùng lúc) =====
-- Mỗi mục: nếu dữ liệu đang trùng thì chỉ in cảnh báo, hãy xóa/sửa dòng trùng rồi chạy lại.
SET QUOTED_IDENTIFIER ON;
GO

-- SSMS-ONLY
IF EXISTS (SELECT 1 FROM danh_muc GROUP BY ten HAVING COUNT(*) > 1)
    PRINT N'danh_muc.ten đang có dữ liệu trùng - chưa thêm UNIQUE';
ELSE IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_danh_muc_ten' AND object_id = OBJECT_ID('danh_muc'))
    CREATE UNIQUE INDEX UX_danh_muc_ten ON danh_muc(ten);
GO

-- SSMS-ONLY
IF EXISTS (SELECT 1 FROM topping GROUP BY ten HAVING COUNT(*) > 1)
    PRINT N'topping.ten đang có dữ liệu trùng - chưa thêm UNIQUE';
ELSE IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_topping_ten' AND object_id = OBJECT_ID('topping'))
    CREATE UNIQUE INDEX UX_topping_ten ON topping(ten);
GO

-- SSMS-ONLY
IF EXISTS (SELECT 1 FROM san_pham GROUP BY ten, danh_muc_id HAVING COUNT(*) > 1)
    PRINT N'san_pham (ten, danh_muc_id) đang có dữ liệu trùng - chưa thêm UNIQUE';
ELSE IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_san_pham_ten_dm' AND object_id = OBJECT_ID('san_pham'))
    CREATE UNIQUE INDEX UX_san_pham_ten_dm ON san_pham(ten, danh_muc_id);
GO

-- SSMS-ONLY
-- Mã khuyến mãi được phép để trống (NULL) nên dùng filtered index, chỉ bắt trùng khi có mã
IF EXISTS (SELECT 1 FROM khuyen_mai WHERE ma IS NOT NULL GROUP BY ma HAVING COUNT(*) > 1)
    PRINT N'khuyen_mai.ma đang có dữ liệu trùng - chưa thêm UNIQUE';
ELSE IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_khuyen_mai_ma' AND object_id = OBJECT_ID('khuyen_mai'))
    CREATE UNIQUE INDEX UX_khuyen_mai_ma ON khuyen_mai(ma) WHERE ma IS NOT NULL;
GO

-- Dữ liệu mẫu: chỉ thêm khi chưa có sản phẩm.
-- SSMS-ONLY
IF NOT EXISTS (SELECT 1 FROM dbo.san_pham)
BEGIN
INSERT INTO danh_muc (ten)
SELECT v.ten FROM (VALUES (N'Cà phê'), (N'Trà'), (N'Freeze'), (N'Bánh')) v(ten)
WHERE NOT EXISTS (SELECT 1 FROM danh_muc d WHERE d.ten = v.ten);
INSERT INTO san_pham (ten, gia, danh_muc_id)
SELECT v.ten, v.gia, d.id
FROM (VALUES
    (N'Phin Sữa Đá', 29000, N'Cà phê'),
    (N'Phin Đen Đá', 29000, N'Cà phê'),
    (N'Bạc Xỉu', 29000, N'Cà phê'),
    (N'Cà phê Espresso', 35000, N'Cà phê'),
    (N'Latte', 45000, N'Cà phê'),
    (N'Cappuccino', 45000, N'Cà phê'),
    (N'Trà Sen Vàng', 45000, N'Trà'),
    (N'Trà Thạch Đào', 45000, N'Trà'),
    (N'Trà Xanh Đậu Đỏ', 45000, N'Trà'),
    (N'Trà Vải', 45000, N'Trà'),
    (N'Freeze Trà Xanh', 59000, N'Freeze'),
    (N'Cookies & Cream', 59000, N'Freeze'),
    (N'Classic Phin Freeze', 55000, N'Freeze'),
    (N'Bánh Mì Que', 19000, N'Bánh'),
    (N'Bánh Tiramisu', 35000, N'Bánh'),
    (N'Bánh Phô Mai Chanh Dây', 35000, N'Bánh')
) v(ten, gia, dm)
JOIN danh_muc d ON d.ten = v.dm
WHERE NOT EXISTS (SELECT 1 FROM san_pham s WHERE s.ten = v.ten AND s.danh_muc_id = d.id);
INSERT INTO topping (ten, gia)
SELECT v.ten, v.gia FROM (VALUES
    (N'Shot Espresso', 10000), (N'Trân châu trắng', 10000), (N'Thạch cà phê', 10000),
    (N'Thạch đào', 10000), (N'Pudding trứng', 10000), (N'Kem Macchiato', 12000)
) v(ten, gia)
WHERE NOT EXISTS (SELECT 1 FROM topping t WHERE t.ten = v.ten);
END;
GO
