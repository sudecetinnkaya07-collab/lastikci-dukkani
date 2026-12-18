-- Lastikçi Dükkanı: 3 index + 3 trigger
-- Tekrar çalıştırılsa da hata vermez.
USE LastikciDukkaniDB;
GO

/* ================= INDEXLER ================= */

-- 1) Müşteri plakadan aranır
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Musteriler_Plaka')
    CREATE NONCLUSTERED INDEX IX_Musteriler_Plaka ON Musteriler(Plaka);
GO

-- 2) Lastik ebattan aranır
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Urunler_Ebat')
    CREATE NONCLUSTERED INDEX IX_Urunler_Ebat ON Urunler(Ebat);
GO

-- 3) Satışlar tarihe göre listelenir
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Satislar_SatisTarihi')
    CREATE NONCLUSTERED INDEX IX_Satislar_SatisTarihi ON Satislar(SatisTarihi);
GO

/* ========= TRIGGER 1: fiyat geçmişi ========= */
-- Satış fiyatı değişince eski ve yeni fiyat kaydedilir

IF OBJECT_ID('FiyatGecmisi') IS NULL
    CREATE TABLE FiyatGecmisi
    (
        KayitID   INT IDENTITY(1,1) PRIMARY KEY,
        UrunID    INT NOT NULL,
        EskiFiyat DECIMAL(10,2) NOT NULL,
        YeniFiyat DECIMAL(10,2) NOT NULL,
        Tarih     DATETIME NOT NULL DEFAULT GETDATE()
    );
GO

CREATE OR ALTER TRIGGER trg_Urunler_FiyatDegisimi
ON Urunler
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- deleted: eski satır, inserted: yeni satır
    INSERT INTO FiyatGecmisi (UrunID, EskiFiyat, YeniFiyat)
    SELECT i.UrunID, d.SatisFiyati, i.SatisFiyati
    FROM inserted i
    INNER JOIN deleted d ON d.UrunID = i.UrunID
    WHERE i.SatisFiyati <> d.SatisFiyati;
END;
GO

/* ======= TRIGGER 2: silinen müşteriler ====== */
-- Silinen müşterinin bilgisi yedek tabloya yazılır

IF OBJECT_ID('SilinenMusteriler') IS NULL
    CREATE TABLE SilinenMusteriler
    (
        KayitID       INT IDENTITY(1,1) PRIMARY KEY,
        MusteriID     INT NOT NULL,
        Ad            NVARCHAR(50) NOT NULL,
        Soyad         NVARCHAR(50) NOT NULL,
        Telefon       VARCHAR(15) NOT NULL,
        Plaka         NVARCHAR(15) NULL,
        SilinmeTarihi DATETIME NOT NULL DEFAULT GETDATE()
    );
GO

CREATE OR ALTER TRIGGER trg_Musteriler_Silinen
ON Musteriler
AFTER DELETE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO SilinenMusteriler (MusteriID, Ad, Soyad, Telefon, Plaka)
    SELECT MusteriID, Ad, Soyad, Telefon, Plaka
    FROM deleted;
END;
GO

/* ======== TRIGGER 3: maaş geçmişi ======== */
-- Maaş değişince (güncelleme ya da zam) eski ve yeni maaş kaydedilir

IF OBJECT_ID('MaasGecmisi') IS NULL
    CREATE TABLE MaasGecmisi
    (
        KayitID    INT IDENTITY(1,1) PRIMARY KEY,
        PersonelID INT NOT NULL,
        EskiMaas   DECIMAL(10,2) NOT NULL,
        YeniMaas   DECIMAL(10,2) NOT NULL,
        Tarih      DATETIME NOT NULL DEFAULT GETDATE()
    );
GO

CREATE OR ALTER TRIGGER trg_Personel_MaasDegisimi
ON Personel
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO MaasGecmisi (PersonelID, EskiMaas, YeniMaas)
    SELECT i.PersonelID, d.Maas, i.Maas
    FROM inserted i
    INNER JOIN deleted d ON d.PersonelID = i.PersonelID
    WHERE i.Maas <> d.Maas;
END;
GO

/* ================= KONTROL ================== */
SELECT 'TRIGGER' AS Tur, name AS Adi, OBJECT_NAME(parent_id) AS Tablo
FROM sys.triggers
WHERE name IN ('trg_Urunler_FiyatDegisimi', 'trg_Musteriler_Silinen', 'trg_Personel_MaasDegisimi')
UNION ALL
SELECT 'INDEX', name, OBJECT_NAME(object_id)
FROM sys.indexes
WHERE name IN ('IX_Musteriler_Plaka', 'IX_Urunler_Ebat', 'IX_Satislar_SatisTarihi');
GO
