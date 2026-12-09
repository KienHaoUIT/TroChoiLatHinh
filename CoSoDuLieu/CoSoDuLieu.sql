-- Tạo cơ sở dữ liệu cho trò chơi Animal Memory.
IF DB_ID(N'AnimalMemoryDB') IS NULL
BEGIN
    CREATE DATABASE AnimalMemoryDB;
END
GO

USE AnimalMemoryDB;
GO

-- Tạo bảng lưu kết quả nếu bảng chưa tồn tại.
IF OBJECT_ID(N'dbo.KetQuaChoi', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.KetQuaChoi
    (
        MaKetQua INT IDENTITY(1,1) PRIMARY KEY,
        TenNguoiChoi NVARCHAR(50) NOT NULL,
        KichThuocBan INT NOT NULL,
        SoLuotLat INT NOT NULL,
        ThoiGianChoi INT NOT NULL,
        SoCapTimDuoc INT NOT NULL,
        DiemSo INT NOT NULL,
        NgayChoi DATETIME2 NOT NULL
    );
END
ELSE
BEGIN
    -- Nếu bảng cũ chưa có cột KichThuocBan thì tự bổ sung.
    IF COL_LENGTH(N'dbo.KetQuaChoi', N'KichThuocBan') IS NULL
    BEGIN
        ALTER TABLE dbo.KetQuaChoi
        ADD KichThuocBan INT NOT NULL
            CONSTRAINT DF_KetQuaChoi_KichThuocBan DEFAULT (2);
    END
END
GO

-- Kiểm tra dữ liệu trong bảng.
SELECT TOP (50) *
FROM dbo.KetQuaChoi
ORDER BY NgayChoi DESC;
GO
