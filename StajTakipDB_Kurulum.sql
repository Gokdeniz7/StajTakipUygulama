SET NOCOUNT ON;
GO

IF DB_ID(N'StajTakipDB') IS NULL
BEGIN
    CREATE DATABASE StajTakipDB;
END
GO

USE StajTakipDB;
GO

-- Temiz yeniden kurulum için bağımlılık sırasıyla düşür
IF OBJECT_ID(N'dbo.trg_Stajlar_DurumLog', N'TR') IS NOT NULL DROP TRIGGER dbo.trg_Stajlar_DurumLog;
IF OBJECT_ID(N'dbo.sp_StajListele', N'P') IS NOT NULL DROP PROCEDURE dbo.sp_StajListele;
IF OBJECT_ID(N'dbo.sp_StajDurumGuncelle', N'P') IS NOT NULL DROP PROCEDURE dbo.sp_StajDurumGuncelle;
IF OBJECT_ID(N'dbo.sp_StajBasvurusuOlustur', N'P') IS NOT NULL DROP PROCEDURE dbo.sp_StajBasvurusuOlustur;
IF OBJECT_ID(N'dbo.fn_OgrenciStajGecmisi', N'IF') IS NOT NULL DROP FUNCTION dbo.fn_OgrenciStajGecmisi;
IF OBJECT_ID(N'dbo.vw_AktifStajlar', N'V') IS NOT NULL DROP VIEW dbo.vw_AktifStajlar;
IF OBJECT_ID(N'dbo.StajLog', N'U') IS NOT NULL DROP TABLE dbo.StajLog;
IF OBJECT_ID(N'dbo.StajGunlukleri', N'U') IS NOT NULL DROP TABLE dbo.StajGunlukleri;
IF OBJECT_ID(N'dbo.Stajlar', N'U') IS NOT NULL DROP TABLE dbo.Stajlar;
IF OBJECT_ID(N'dbo.Firmalar', N'U') IS NOT NULL DROP TABLE dbo.Firmalar;
IF OBJECT_ID(N'dbo.Ogrenciler', N'U') IS NOT NULL DROP TABLE dbo.Ogrenciler;
IF OBJECT_ID(N'dbo.Danismanlar', N'U') IS NOT NULL DROP TABLE dbo.Danismanlar;
IF OBJECT_ID(N'dbo.Bolumler', N'U') IS NOT NULL DROP TABLE dbo.Bolumler;
GO

-- 1. Tablolar (Görev 1)
CREATE TABLE dbo.Bolumler (
    BolumID INT IDENTITY(1,1) PRIMARY KEY,
    BolumAdi NVARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE dbo.Danismanlar (
    DanismanID INT IDENTITY(1,1) PRIMARY KEY,
    Ad NVARCHAR(50) NOT NULL,
    Soyad NVARCHAR(50) NOT NULL,
    BolumID INT NOT NULL FOREIGN KEY REFERENCES dbo.Bolumler(BolumID),
    Eposta NVARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE dbo.Ogrenciler (
    OgrenciID INT IDENTITY(1,1) PRIMARY KEY,
    OgrenciNo CHAR(10) NOT NULL UNIQUE,
    Ad NVARCHAR(50) NOT NULL,
    Soyad NVARCHAR(50) NOT NULL,
    BolumID INT NOT NULL FOREIGN KEY REFERENCES dbo.Bolumler(BolumID),
    KayitTarihi DATE NOT NULL DEFAULT GETDATE()
);

CREATE TABLE dbo.Firmalar (
    FirmaID INT IDENTITY(1,1) PRIMARY KEY,
    FirmaAdi NVARCHAR(100) NOT NULL,
    Sehir NVARCHAR(50) NOT NULL,
    Kontenjan INT NOT NULL DEFAULT 0 CHECK (Kontenjan >= 0),
    AktifMi BIT NOT NULL DEFAULT 1
);

CREATE TABLE dbo.Stajlar (
    StajID INT IDENTITY(1,1) PRIMARY KEY,
    OgrenciID INT NOT NULL FOREIGN KEY REFERENCES dbo.Ogrenciler(OgrenciID),
    FirmaID INT NOT NULL FOREIGN KEY REFERENCES dbo.Firmalar(FirmaID),
    DanismanID INT NOT NULL FOREIGN KEY REFERENCES dbo.Danismanlar(DanismanID),
    BaslangicTarihi DATE NOT NULL,
    BitisTarihi DATE NOT NULL,
    Durum NVARCHAR(20) NOT NULL DEFAULT N'Başvuruldu',
    BasvuruTarihi DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT CK_Stajlar_Sure CHECK (DATEDIFF(DAY, BaslangicTarihi, BitisTarihi) >= 28),
    CONSTRAINT CK_Stajlar_Durum CHECK (Durum IN (N'Başvuruldu', N'Onaylandı', N'Reddedildi', N'Tamamlandı'))
);

-- Aynı öğrencinin aynı anda birden fazla aktif stajı olamaz
CREATE UNIQUE INDEX UX_Stajlar_AktifOgrenci
ON dbo.Stajlar(OgrenciID)
WHERE Durum IN (N'Başvuruldu', N'Onaylandı');

CREATE TABLE dbo.StajGunlukleri (
    GunlukID INT IDENTITY(1,1) PRIMARY KEY,
    StajID INT NOT NULL FOREIGN KEY REFERENCES dbo.Stajlar(StajID),
    Tarih DATE NOT NULL,
    Aciklama NVARCHAR(500) NOT NULL,
    DanismanOnayi BIT NOT NULL DEFAULT 0,
    CONSTRAINT UQ_StajGunlukleri_StajTarih UNIQUE (StajID, Tarih)
);

CREATE TABLE dbo.StajLog (
    LogID INT IDENTITY(1,1) PRIMARY KEY,
    StajID INT NOT NULL,
    EskiDurum NVARCHAR(20) NULL,
    YeniDurum NVARCHAR(20) NOT NULL,
    DegisimZamani DATETIME NOT NULL DEFAULT GETDATE(),
    Kullanici SYSNAME NOT NULL DEFAULT SUSER_SNAME()
);
GO

-- 2. Örnek veriler (Görev 2)
INSERT INTO dbo.Bolumler (BolumAdi) VALUES
(N'Bilgisayar Programcılığı'),
(N'Elektrik'),
(N'Muhasebe'),
(N'Makine');

INSERT INTO dbo.Danismanlar (Ad, Soyad, BolumID, Eposta) VALUES
(N'Ahmet', N'Yılmaz', 1, N'ahmet.yilmaz@okul.edu.tr'),
(N'Ayşe', N'Demir', 2, N'ayse.demir@okul.edu.tr'),
(N'Mehmet', N'Kaya', 3, N'mehmet.kaya@okul.edu.tr'),
(N'Zeynep', N'Çelik', 4, N'zeynep.celik@okul.edu.tr');

-- Makine (4) bölümünde danışman yok (kural gereği)
INSERT INTO dbo.Ogrenciler (OgrenciNo, Ad, Soyad, BolumID) VALUES
(N'2024001001', N'Ali', N'Can', 1),
(N'2024001002', N'Ece', N'Aydın', 1),
(N'2024001003', N'Burak', N'Koç', 2),
(N'2024001004', N'Selin', N'Arslan', 3),
(N'2024001005', N'Mert', N'Şahin', 4),
(N'2024001006', N'Deniz', N'Yıldız', 1);

INSERT INTO dbo.Firmalar (FirmaAdi, Sehir, Kontenjan, AktifMi) VALUES
(N'Anadolu Yazılım', N'Mersin', 2, 1),
(N'Akdeniz Enerji', N'Adana', 1, 1),
(N'Tarsus Muhasebe', N'Mersin', 2, 1),
(N'Kapalı Firma AŞ', N'İstanbul', 2, 0),
(N'Dolu Kontenjan Ltd', N'Ankara', 0, 1);

-- 4 durumdan da en az 1 kayıt; Deniz (6) hiç staj yapmamış
INSERT INTO dbo.Stajlar (OgrenciID, FirmaID, DanismanID, BaslangicTarihi, BitisTarihi, Durum) VALUES
(1, 1, 1, '2026-06-01', '2026-07-15', N'Başvuruldu'),
(2, 1, 1, '2026-06-01', '2026-07-15', N'Onaylandı'),
(3, 2, 2, '2026-05-01', '2026-06-10', N'Reddedildi'),
(4, 3, 3, '2026-01-10', '2026-02-25', N'Tamamlandı'),
(5, 4, 4, '2026-06-01', '2026-07-15', N'Reddedildi');

INSERT INTO dbo.StajGunlukleri (StajID, Tarih, Aciklama, DanismanOnayi) VALUES
(2, '2026-06-02', N'Veritabanı şeması incelendi.', 1),
(2, '2026-06-03', N'API uçları test edildi.', 0),
(4, '2026-01-12', N'Fatura kayıtları kontrol edildi.', 1),
(4, '2026-01-13', N'Mizan raporu hazırlandı.', 0);
GO

-- 3. Trigger (Görev 6)
CREATE TRIGGER dbo.trg_Stajlar_DurumLog
ON dbo.Stajlar
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT UPDATE(Durum) RETURN;

    INSERT INTO dbo.StajLog (StajID, EskiDurum, YeniDurum)
    SELECT i.StajID, d.Durum, i.Durum
    FROM inserted i
    INNER JOIN deleted d ON i.StajID = d.StajID
    WHERE ISNULL(i.Durum, N'') <> ISNULL(d.Durum, N'');
END;
GO

-- 4. View ve Fonksiyon (Görev 4)
CREATE VIEW dbo.vw_AktifStajlar
AS
SELECT
    s.StajID,
    o.OgrenciNo,
    o.Ad + N' ' + o.Soyad AS OgrenciAdSoyad,
    b.BolumAdi,
    f.FirmaAdi,
    f.Sehir,
    d.Ad + N' ' + d.Soyad AS DanismanAdSoyad,
    s.BaslangicTarihi,
    s.BitisTarihi,
    s.Durum
FROM dbo.Stajlar s
INNER JOIN dbo.Ogrenciler o ON s.OgrenciID = o.OgrenciID
INNER JOIN dbo.Bolumler b ON o.BolumID = b.BolumID
INNER JOIN dbo.Firmalar f ON s.FirmaID = f.FirmaID
INNER JOIN dbo.Danismanlar d ON s.DanismanID = d.DanismanID
WHERE s.Durum IN (N'Başvuruldu', N'Onaylandı');
GO

CREATE FUNCTION dbo.fn_OgrenciStajGecmisi (@OgrenciID INT)
RETURNS TABLE
AS
RETURN
(
    SELECT
        s.StajID,
        f.FirmaAdi,
        s.BaslangicTarihi,
        s.BitisTarihi,
        s.Durum
    FROM dbo.Stajlar s
    INNER JOIN dbo.Firmalar f ON s.FirmaID = f.FirmaID
    WHERE s.OgrenciID = @OgrenciID
);
GO

-- 5. Stored Procedure'ler (Görev 5)
CREATE PROCEDURE dbo.sp_StajBasvurusuOlustur
    @OgrenciID INT,
    @FirmaID INT,
    @DanismanID INT,
    @BaslangicTarihi DATE,
    @BitisTarihi DATE,
    @YeniStajID INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF DATEDIFF(DAY, @BaslangicTarihi, @BitisTarihi) < 28
            THROW 50015, N'Hata: Staj süresi en az 28 gün olmalıdır!', 1;

        IF NOT EXISTS (
            SELECT 1
            FROM dbo.Ogrenciler o
            INNER JOIN dbo.Danismanlar d ON o.BolumID = d.BolumID
            WHERE o.OgrenciID = @OgrenciID AND d.DanismanID = @DanismanID
        )
            THROW 50010, N'Hata: Öğrenci veya danışman geçersiz ya da bölümleri uyuşmuyor!', 1;

        DECLARE @Kontenjan INT, @AktifMi BIT;
        SELECT @Kontenjan = Kontenjan, @AktifMi = AktifMi
        FROM dbo.Firmalar WITH (UPDLOCK, ROWLOCK)
        WHERE FirmaID = @FirmaID;

        IF @@ROWCOUNT = 0
            THROW 50011, N'Hata: Firma bulunamadı!', 1;

        IF @AktifMi = 0
            THROW 50012, N'Hata: Firma yeni başvuru kabul etmiyor!', 1;

        IF @Kontenjan <= 0
            THROW 50013, N'Hata: Firmanın kontenjanı dolmuştur!', 1;

        IF EXISTS (
            SELECT 1
            FROM dbo.Stajlar WITH (UPDLOCK, HOLDLOCK)
            WHERE OgrenciID = @OgrenciID AND Durum IN (N'Başvuruldu', N'Onaylandı')
        )
            THROW 50014, N'Hata: Öğrencinin zaten aktif bir stajı var!', 1;

        INSERT INTO dbo.Stajlar (OgrenciID, FirmaID, DanismanID, BaslangicTarihi, BitisTarihi, Durum)
        VALUES (@OgrenciID, @FirmaID, @DanismanID, @BaslangicTarihi, @BitisTarihi, N'Başvuruldu');

        SET @YeniStajID = SCOPE_IDENTITY();

        UPDATE dbo.Firmalar
        SET Kontenjan = Kontenjan - 1
        WHERE FirmaID = @FirmaID;

        COMMIT TRANSACTION;
        PRINT N'Staj başvurusu başarıyla oluşturuldu.';
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

CREATE PROCEDURE dbo.sp_StajDurumGuncelle
    @StajID INT,
    @YeniDurum NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @EskiDurum NVARCHAR(20), @FirmaID INT;
        SELECT @EskiDurum = Durum, @FirmaID = FirmaID
        FROM dbo.Stajlar WITH (UPDLOCK, ROWLOCK)
        WHERE StajID = @StajID;

        IF @@ROWCOUNT = 0
            THROW 50020, N'Hata: Staj kaydı bulunamadı!', 1;

        IF NOT (
            (@EskiDurum = N'Başvuruldu' AND @YeniDurum IN (N'Onaylandı', N'Reddedildi'))
            OR (@EskiDurum = N'Onaylandı' AND @YeniDurum = N'Tamamlandı')
        )
            THROW 50021, N'Hata: Bu durum geçişine izin verilmiyor!', 1;

        UPDATE dbo.Stajlar
        SET Durum = @YeniDurum
        WHERE StajID = @StajID;

        IF @YeniDurum IN (N'Reddedildi', N'Tamamlandı')
        BEGIN
            UPDATE dbo.Firmalar
            SET Kontenjan = Kontenjan + 1
            WHERE FirmaID = @FirmaID;
        END

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

CREATE PROCEDURE dbo.sp_StajListele
    @Durum NVARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        s.StajID,
        o.OgrenciNo,
        o.Ad + N' ' + o.Soyad AS OgrenciAdSoyad,
        f.FirmaAdi,
        d.Ad + N' ' + d.Soyad AS DanismanAdSoyad,
        s.BaslangicTarihi,
        s.BitisTarihi,
        s.Durum
    FROM dbo.Stajlar s
    INNER JOIN dbo.Ogrenciler o ON s.OgrenciID = o.OgrenciID
    INNER JOIN dbo.Firmalar f ON s.FirmaID = f.FirmaID
    INNER JOIN dbo.Danismanlar d ON s.DanismanID = d.DanismanID
    WHERE @Durum IS NULL OR @Durum = N'' OR @Durum = N'Tümü' OR s.Durum = @Durum
    ORDER BY s.BaslangicTarihi;
END;
GO

-- 6. Görev 3 Rapor Sorguları (3.1 - 3.5)
-- 3.1 Tüm stajların ayrıntısı
SELECT o.OgrenciNo, o.Ad + N' ' + o.Soyad AS OgrenciAdSoyad, f.FirmaAdi,
       d.Ad + N' ' + d.Soyad AS DanismanAdSoyad, s.BaslangicTarihi, s.BitisTarihi,
       DATEDIFF(DAY, s.BaslangicTarihi, s.BitisTarihi) AS SureGun, s.Durum
FROM dbo.Stajlar s
INNER JOIN dbo.Ogrenciler o ON s.OgrenciID = o.OgrenciID
INNER JOIN dbo.Firmalar f ON s.FirmaID = f.FirmaID
INNER JOIN dbo.Danismanlar d ON s.DanismanID = d.DanismanID
ORDER BY s.BaslangicTarihi;

-- 3.2 Bölümlere göre toplam ve onaylı staj sayısı
SELECT b.BolumAdi,
       COUNT(s.StajID) AS ToplamStaj,
       SUM(CASE WHEN s.Durum = N'Onaylandı' THEN 1 ELSE 0 END) AS OnayliStaj
FROM dbo.Bolumler b
LEFT JOIN dbo.Ogrenciler o ON b.BolumID = o.BolumID
LEFT JOIN dbo.Stajlar s ON o.OgrenciID = s.OgrenciID
GROUP BY b.BolumAdi;

-- 3.3 En az 2 aktif stajyeri olan firmalar
SELECT f.FirmaAdi, f.Sehir, f.Kontenjan AS KalanKontenjan, COUNT(s.StajID) AS AktifStajyer
FROM dbo.Firmalar f
INNER JOIN dbo.Stajlar s ON f.FirmaID = s.FirmaID
WHERE s.Durum IN (N'Başvuruldu', N'Onaylandı')
GROUP BY f.FirmaAdi, f.Sehir, f.Kontenjan
HAVING COUNT(s.StajID) >= 2;

-- 3.4 Hiç staj kaydı olmayan öğrenciler
SELECT o.OgrenciNo, o.Ad, o.Soyad
FROM dbo.Ogrenciler o
WHERE NOT EXISTS (SELECT 1 FROM dbo.Stajlar s WHERE s.OgrenciID = o.OgrenciID);

-- 3.5 Onaylı stajlar ve bitişine kalan gün
SELECT o.Ad + N' ' + o.Soyad AS OgrenciAdSoyad,
       DATEDIFF(DAY, CAST(GETDATE() AS DATE), s.BitisTarihi) AS KalanGun
FROM dbo.Stajlar s
INNER JOIN dbo.Ogrenciler o ON s.OgrenciID = o.OgrenciID
WHERE s.Durum = N'Onaylandı';
GO
