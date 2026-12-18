/*
  Lastikci Dukkani - veritabani kurulum scripti
  SQL Server Express (.\SQLEXPRESS) uzerinde SSMS'te tamamini calistirin (F5).
  Veritabani varsa silinip bastan kurulur: tablolar, veriler, view'lar,
  stored procedure'ler, index'ler ve trigger'lar.
*/
USE [master]
GO
IF DB_ID(N'LastikciDukkaniDB') IS NOT NULL
BEGIN
    ALTER DATABASE [LastikciDukkaniDB] SET SINGLE_USER WITH ROLLBACK IMMEDIATE
    DROP DATABASE [LastikciDukkaniDB]
END
GO
CREATE DATABASE [LastikciDukkaniDB]
GO
USE [LastikciDukkaniDB]
GO
/****** Object:  Table [dbo].[Kategoriler]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Kategoriler](
	[KategoriID] [int] IDENTITY(1,1) NOT NULL,
	[KategoriAdi] [nvarchar](50) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[KategoriID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Urunler]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Urunler](
	[UrunID] [int] IDENTITY(1,1) NOT NULL,
	[UrunAdi] [nvarchar](100) NOT NULL,
	[Marka] [nvarchar](50) NOT NULL,
	[Ebat] [nvarchar](20) NULL,
	[KategoriID] [int] NOT NULL,
	[TedarikciID] [int] NOT NULL,
	[AlisFiyati] [decimal](10, 2) NOT NULL,
	[SatisFiyati] [decimal](10, 2) NOT NULL,
	[StokMiktari] [int] NOT NULL,
	[KritikStok] [int] NOT NULL,
	[Aktif] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[UrunID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  View [dbo].[vw_UrunStokDurumu]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/* ===================== 4) VIEW (4) ===================== */
CREATE VIEW [dbo].[vw_UrunStokDurumu]
AS
SELECT u.UrunID, u.UrunAdi, u.Marka, u.Ebat, k.KategoriAdi, u.StokMiktari, u.KritikStok,
       CASE WHEN u.StokMiktari <= u.KritikStok THEN N'KRITIK' ELSE N'NORMAL' END AS StokDurumu
FROM Urunler AS u
INNER JOIN Kategoriler AS k ON u.KategoriID = k.KategoriID
WHERE u.Aktif = 1
GO
/****** Object:  Table [dbo].[Musteriler]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Musteriler](
	[MusteriID] [int] IDENTITY(1,1) NOT NULL,
	[Ad] [nvarchar](50) NOT NULL,
	[Soyad] [nvarchar](50) NOT NULL,
	[Telefon] [varchar](15) NOT NULL,
	[Plaka] [nvarchar](15) NULL,
	[Adres] [nvarchar](200) NULL,
	[KayitTarihi] [date] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[MusteriID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Personel]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Personel](
	[PersonelID] [int] IDENTITY(1,1) NOT NULL,
	[Ad] [nvarchar](50) NOT NULL,
	[Soyad] [nvarchar](50) NOT NULL,
	[Gorev] [nvarchar](50) NOT NULL,
	[Maas] [decimal](10, 2) NOT NULL,
	[IseGirisTarihi] [date] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[PersonelID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Satislar]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Satislar](
	[SatisID] [int] IDENTITY(1,1) NOT NULL,
	[MusteriID] [int] NOT NULL,
	[PersonelID] [int] NOT NULL,
	[SatisTarihi] [datetime] NOT NULL,
	[ToplamTutar] [decimal](12, 2) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[SatisID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  View [dbo].[vw_SatisOzet]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE VIEW [dbo].[vw_SatisOzet]
AS
SELECT s.SatisID, s.SatisTarihi, m.Ad + N' ' + m.Soyad AS Musteri, m.Plaka,
       p.Ad + N' ' + p.Soyad AS Personel, s.ToplamTutar
FROM Satislar AS s
INNER JOIN Musteriler AS m ON s.MusteriID = m.MusteriID
INNER JOIN Personel AS p ON s.PersonelID = p.PersonelID
GO
/****** Object:  Table [dbo].[Hizmetler]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Hizmetler](
	[HizmetID] [int] IDENTITY(1,1) NOT NULL,
	[HizmetAdi] [nvarchar](100) NOT NULL,
	[Fiyat] [decimal](10, 2) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[HizmetID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[SatisDetaylari]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[SatisDetaylari](
	[DetayID] [int] IDENTITY(1,1) NOT NULL,
	[SatisID] [int] NOT NULL,
	[UrunID] [int] NULL,
	[HizmetID] [int] NULL,
	[Adet] [int] NOT NULL,
	[BirimFiyat] [decimal](10, 2) NOT NULL,
	[SatirToplami]  AS ([Adet]*[BirimFiyat]) PERSISTED,
PRIMARY KEY CLUSTERED 
(
	[DetayID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  View [dbo].[vw_SatisDetay]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE VIEW [dbo].[vw_SatisDetay]
AS
SELECT sd.SatisID, sd.DetayID, COALESCE(u.UrunAdi, h.HizmetAdi) AS Kalem,
       CASE WHEN sd.UrunID IS NOT NULL THEN N'Urun' ELSE N'Hizmet' END AS Tur,
       sd.Adet, sd.BirimFiyat, sd.SatirToplami
FROM SatisDetaylari AS sd
LEFT JOIN Urunler AS u ON sd.UrunID = u.UrunID
LEFT JOIN Hizmetler AS h ON sd.HizmetID = h.HizmetID
GO
/****** Object:  View [dbo].[vw_AylikSatisRaporu]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE VIEW [dbo].[vw_AylikSatisRaporu]
AS
SELECT YEAR(SatisTarihi) AS Yil, MONTH(SatisTarihi) AS Ay,
       COUNT(*) AS SatisSayisi, SUM(ToplamTutar) AS ToplamCiro
FROM Satislar
GROUP BY YEAR(SatisTarihi), MONTH(SatisTarihi)
GO
/****** Object:  Table [dbo].[FiyatGecmisi]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[FiyatGecmisi](
	[KayitID] [int] IDENTITY(1,1) NOT NULL,
	[UrunID] [int] NOT NULL,
	[EskiFiyat] [decimal](10, 2) NOT NULL,
	[YeniFiyat] [decimal](10, 2) NOT NULL,
	[Tarih] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[KayitID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[MaasGecmisi]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[MaasGecmisi](
	[KayitID] [int] IDENTITY(1,1) NOT NULL,
	[PersonelID] [int] NOT NULL,
	[EskiMaas] [decimal](10, 2) NOT NULL,
	[YeniMaas] [decimal](10, 2) NOT NULL,
	[Tarih] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[KayitID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[SilinenMusteriler]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[SilinenMusteriler](
	[KayitID] [int] IDENTITY(1,1) NOT NULL,
	[MusteriID] [int] NOT NULL,
	[Ad] [nvarchar](50) NOT NULL,
	[Soyad] [nvarchar](50) NOT NULL,
	[Telefon] [varchar](15) NOT NULL,
	[Plaka] [nvarchar](15) NULL,
	[SilinmeTarihi] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[KayitID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[StokHareketleri]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[StokHareketleri](
	[HareketID] [int] IDENTITY(1,1) NOT NULL,
	[UrunID] [int] NOT NULL,
	[HareketTipi] [varchar](5) NOT NULL,
	[Miktar] [int] NOT NULL,
	[Tarih] [datetime] NOT NULL,
	[Aciklama] [nvarchar](200) NULL,
PRIMARY KEY CLUSTERED 
(
	[HareketID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Tedarikciler]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Tedarikciler](
	[TedarikciID] [int] IDENTITY(1,1) NOT NULL,
	[FirmaAdi] [nvarchar](100) NOT NULL,
	[Telefon] [varchar](15) NOT NULL,
	[Sehir] [nvarchar](50) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[TedarikciID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET IDENTITY_INSERT [dbo].[FiyatGecmisi] ON 

INSERT [dbo].[FiyatGecmisi] ([KayitID], [UrunID], [EskiFiyat], [YeniFiyat], [Tarih]) VALUES (1, 1, CAST(3600.00 AS Decimal(10, 2)), CAST(3610.00 AS Decimal(10, 2)), CAST(N'2026-12-17T20:50:49.217' AS DateTime))
INSERT [dbo].[FiyatGecmisi] ([KayitID], [UrunID], [EskiFiyat], [YeniFiyat], [Tarih]) VALUES (2, 1, CAST(3610.00 AS Decimal(10, 2)), CAST(3620.00 AS Decimal(10, 2)), CAST(N'2026-12-17T21:04:22.690' AS DateTime))
INSERT [dbo].[FiyatGecmisi] ([KayitID], [UrunID], [EskiFiyat], [YeniFiyat], [Tarih]) VALUES (3, 1, CAST(3620.00 AS Decimal(10, 2)), CAST(3610.00 AS Decimal(10, 2)), CAST(N'2026-12-17T21:04:22.690' AS DateTime))
SET IDENTITY_INSERT [dbo].[FiyatGecmisi] OFF
GO
SET IDENTITY_INSERT [dbo].[Hizmetler] ON 

INSERT [dbo].[Hizmetler] ([HizmetID], [HizmetAdi], [Fiyat]) VALUES (1, N'Lastik Değişimi (4 adet)', CAST(600.00 AS Decimal(10, 2)))
INSERT [dbo].[Hizmetler] ([HizmetID], [HizmetAdi], [Fiyat]) VALUES (2, N'Balans Ayarı', CAST(100.00 AS Decimal(10, 2)))
INSERT [dbo].[Hizmetler] ([HizmetID], [HizmetAdi], [Fiyat]) VALUES (3, N'Rot Ayarı', CAST(250.00 AS Decimal(10, 2)))
INSERT [dbo].[Hizmetler] ([HizmetID], [HizmetAdi], [Fiyat]) VALUES (4, N'Lastik Tamiri', CAST(80.00 AS Decimal(10, 2)))
INSERT [dbo].[Hizmetler] ([HizmetID], [HizmetAdi], [Fiyat]) VALUES (5, N'Jant Onarımı', CAST(400.00 AS Decimal(10, 2)))
INSERT [dbo].[Hizmetler] ([HizmetID], [HizmetAdi], [Fiyat]) VALUES (7, N'Rot Ayarı', CAST(250.00 AS Decimal(10, 2)))
SET IDENTITY_INSERT [dbo].[Hizmetler] OFF
GO
SET IDENTITY_INSERT [dbo].[Kategoriler] ON 

INSERT [dbo].[Kategoriler] ([KategoriID], [KategoriAdi]) VALUES (5, N'Aksesuar')
INSERT [dbo].[Kategoriler] ([KategoriID], [KategoriAdi]) VALUES (3, N'Dört Mevsim Lastik')
INSERT [dbo].[Kategoriler] ([KategoriID], [KategoriAdi]) VALUES (4, N'Jant')
INSERT [dbo].[Kategoriler] ([KategoriID], [KategoriAdi]) VALUES (2, N'Kış Lastiği')
INSERT [dbo].[Kategoriler] ([KategoriID], [KategoriAdi]) VALUES (1, N'Yaz Lastiği')
SET IDENTITY_INSERT [dbo].[Kategoriler] OFF
GO
SET IDENTITY_INSERT [dbo].[MaasGecmisi] ON 

INSERT [dbo].[MaasGecmisi] ([KayitID], [PersonelID], [EskiMaas], [YeniMaas], [Tarih]) VALUES (1, 7, CAST(7670.96 AS Decimal(10, 2)), CAST(8438.06 AS Decimal(10, 2)), CAST(N'2026-12-17T21:23:06.190' AS DateTime))
INSERT [dbo].[MaasGecmisi] ([KayitID], [PersonelID], [EskiMaas], [YeniMaas], [Tarih]) VALUES (2, 6, CAST(113.91 AS Decimal(10, 2)), CAST(125.30 AS Decimal(10, 2)), CAST(N'2026-12-17T21:23:06.190' AS DateTime))
INSERT [dbo].[MaasGecmisi] ([KayitID], [PersonelID], [EskiMaas], [YeniMaas], [Tarih]) VALUES (3, 5, CAST(82854.50 AS Decimal(10, 2)), CAST(91139.95 AS Decimal(10, 2)), CAST(N'2026-12-17T21:23:06.190' AS DateTime))
INSERT [dbo].[MaasGecmisi] ([KayitID], [PersonelID], [EskiMaas], [YeniMaas], [Tarih]) VALUES (4, 4, CAST(86306.78 AS Decimal(10, 2)), CAST(94937.46 AS Decimal(10, 2)), CAST(N'2026-12-17T21:23:06.190' AS DateTime))
INSERT [dbo].[MaasGecmisi] ([KayitID], [PersonelID], [EskiMaas], [YeniMaas], [Tarih]) VALUES (5, 3, CAST(93211.35 AS Decimal(10, 2)), CAST(102532.49 AS Decimal(10, 2)), CAST(N'2026-12-17T21:23:06.190' AS DateTime))
INSERT [dbo].[MaasGecmisi] ([KayitID], [PersonelID], [EskiMaas], [YeniMaas], [Tarih]) VALUES (6, 2, CAST(75949.97 AS Decimal(10, 2)), CAST(83544.97 AS Decimal(10, 2)), CAST(N'2026-12-17T21:23:06.190' AS DateTime))
INSERT [dbo].[MaasGecmisi] ([KayitID], [PersonelID], [EskiMaas], [YeniMaas], [Tarih]) VALUES (7, 1, CAST(25.93 AS Decimal(10, 2)), CAST(28.52 AS Decimal(10, 2)), CAST(N'2026-12-17T21:23:06.190' AS DateTime))
INSERT [dbo].[MaasGecmisi] ([KayitID], [PersonelID], [EskiMaas], [YeniMaas], [Tarih]) VALUES (8, 7, CAST(8438.06 AS Decimal(10, 2)), CAST(9281.87 AS Decimal(10, 2)), CAST(N'2026-12-17T21:23:07.840' AS DateTime))
INSERT [dbo].[MaasGecmisi] ([KayitID], [PersonelID], [EskiMaas], [YeniMaas], [Tarih]) VALUES (9, 6, CAST(125.30 AS Decimal(10, 2)), CAST(137.83 AS Decimal(10, 2)), CAST(N'2026-12-17T21:23:07.840' AS DateTime))
INSERT [dbo].[MaasGecmisi] ([KayitID], [PersonelID], [EskiMaas], [YeniMaas], [Tarih]) VALUES (10, 5, CAST(91139.95 AS Decimal(10, 2)), CAST(100253.95 AS Decimal(10, 2)), CAST(N'2026-12-17T21:23:07.840' AS DateTime))
INSERT [dbo].[MaasGecmisi] ([KayitID], [PersonelID], [EskiMaas], [YeniMaas], [Tarih]) VALUES (11, 4, CAST(94937.46 AS Decimal(10, 2)), CAST(104431.21 AS Decimal(10, 2)), CAST(N'2026-12-17T21:23:07.840' AS DateTime))
INSERT [dbo].[MaasGecmisi] ([KayitID], [PersonelID], [EskiMaas], [YeniMaas], [Tarih]) VALUES (12, 3, CAST(102532.49 AS Decimal(10, 2)), CAST(112785.74 AS Decimal(10, 2)), CAST(N'2026-12-17T21:23:07.840' AS DateTime))
INSERT [dbo].[MaasGecmisi] ([KayitID], [PersonelID], [EskiMaas], [YeniMaas], [Tarih]) VALUES (13, 2, CAST(83544.97 AS Decimal(10, 2)), CAST(91899.47 AS Decimal(10, 2)), CAST(N'2026-12-17T21:23:07.840' AS DateTime))
INSERT [dbo].[MaasGecmisi] ([KayitID], [PersonelID], [EskiMaas], [YeniMaas], [Tarih]) VALUES (14, 1, CAST(28.52 AS Decimal(10, 2)), CAST(31.37 AS Decimal(10, 2)), CAST(N'2026-12-17T21:23:07.840' AS DateTime))
SET IDENTITY_INSERT [dbo].[MaasGecmisi] OFF
GO
SET IDENTITY_INSERT [dbo].[Musteriler] ON 

INSERT [dbo].[Musteriler] ([MusteriID], [Ad], [Soyad], [Telefon], [Plaka], [Adres], [KayitTarihi]) VALUES (1, N'Ali', N'Veli', N'5551112233', N'02 ABC 123', N'Adıyaman', CAST(N'2026-12-16' AS Date))
INSERT [dbo].[Musteriler] ([MusteriID], [Ad], [Soyad], [Telefon], [Plaka], [Adres], [KayitTarihi]) VALUES (2, N'Fatma', N'Şahin', N'5552223344', N'15 DE 456', N'Burdur', CAST(N'2026-12-16' AS Date))
INSERT [dbo].[Musteriler] ([MusteriID], [Ad], [Soyad], [Telefon], [Plaka], [Adres], [KayitTarihi]) VALUES (3, N'BASAN', N'Koç', N'5553334455', N'34 FG 789', N'İstanbul', CAST(N'2026-12-16' AS Date))
INSERT [dbo].[Musteriler] ([MusteriID], [Ad], [Soyad], [Telefon], [Plaka], [Adres], [KayitTarihi]) VALUES (4, N'Elif', N'Yılmaz', N'5554445566', N'06 HI 321', N'Ankara', CAST(N'2026-12-16' AS Date))
INSERT [dbo].[Musteriler] ([MusteriID], [Ad], [Soyad], [Telefon], [Plaka], [Adres], [KayitTarihi]) VALUES (5, N'Murat', N'Öztürk', N'5555556677', N'35 JK 654', N'İzmir', CAST(N'2026-12-16' AS Date))
SET IDENTITY_INSERT [dbo].[Musteriler] OFF
GO
SET IDENTITY_INSERT [dbo].[Personel] ON 

INSERT [dbo].[Personel] ([PersonelID], [Ad], [Soyad], [Gorev], [Maas], [IseGirisTarihi]) VALUES (1, N'Ahmet', N'Yıldız', N'Usta', CAST(31.37 AS Decimal(10, 2)), CAST(N'2021-03-15' AS Date))
INSERT [dbo].[Personel] ([PersonelID], [Ad], [Soyad], [Gorev], [Maas], [IseGirisTarihi]) VALUES (2, N'sudee', N'Kaya', N'Kasiyer', CAST(91899.47 AS Decimal(10, 2)), CAST(N'2022-06-01' AS Date))
INSERT [dbo].[Personel] ([PersonelID], [Ad], [Soyad], [Gorev], [Maas], [IseGirisTarihi]) VALUES (3, N'Mehmet', N'Demir', N'Usta', CAST(112785.74 AS Decimal(10, 2)), CAST(N'2020-09-12' AS Date))
INSERT [dbo].[Personel] ([PersonelID], [Ad], [Soyad], [Gorev], [Maas], [IseGirisTarihi]) VALUES (4, N'Zeynep', N'Çelik', N'Satış Danışmanı', CAST(104431.21 AS Decimal(10, 2)), CAST(N'2023-01-20' AS Date))
INSERT [dbo].[Personel] ([PersonelID], [Ad], [Soyad], [Gorev], [Maas], [IseGirisTarihi]) VALUES (5, N'Can', N'Aydın', N'Depo Sorumlusu', CAST(100253.95 AS Decimal(10, 2)), CAST(N'2023-02-10' AS Date))
INSERT [dbo].[Personel] ([PersonelID], [Ad], [Soyad], [Gorev], [Maas], [IseGirisTarihi]) VALUES (6, N'sd', N'sdgsdg', N'sdf', CAST(137.83 AS Decimal(10, 2)), CAST(N'2026-12-26' AS Date))
INSERT [dbo].[Personel] ([PersonelID], [Ad], [Soyad], [Gorev], [Maas], [IseGirisTarihi]) VALUES (7, N'klhasrgklja', N'kafdjgşlkm', N'kalhgjkşj', CAST(9281.87 AS Decimal(10, 2)), CAST(N'2027-01-09' AS Date))
SET IDENTITY_INSERT [dbo].[Personel] OFF
GO
SET IDENTITY_INSERT [dbo].[SatisDetaylari] ON 

INSERT [dbo].[SatisDetaylari] ([DetayID], [SatisID], [UrunID], [HizmetID], [Adet], [BirimFiyat]) VALUES (1, 1, 1, NULL, 4, CAST(3600.00 AS Decimal(10, 2)))
INSERT [dbo].[SatisDetaylari] ([DetayID], [SatisID], [UrunID], [HizmetID], [Adet], [BirimFiyat]) VALUES (2, 1, NULL, 1, 1, CAST(600.00 AS Decimal(10, 2)))
INSERT [dbo].[SatisDetaylari] ([DetayID], [SatisID], [UrunID], [HizmetID], [Adet], [BirimFiyat]) VALUES (3, 2, 2, NULL, 4, CAST(3100.00 AS Decimal(10, 2)))
INSERT [dbo].[SatisDetaylari] ([DetayID], [SatisID], [UrunID], [HizmetID], [Adet], [BirimFiyat]) VALUES (4, 2, NULL, 3, 1, CAST(250.00 AS Decimal(10, 2)))
INSERT [dbo].[SatisDetaylari] ([DetayID], [SatisID], [UrunID], [HizmetID], [Adet], [BirimFiyat]) VALUES (5, 3, 5, NULL, 4, CAST(90.00 AS Decimal(10, 2)))
SET IDENTITY_INSERT [dbo].[SatisDetaylari] OFF
GO
SET IDENTITY_INSERT [dbo].[Satislar] ON 

INSERT [dbo].[Satislar] ([SatisID], [MusteriID], [PersonelID], [SatisTarihi], [ToplamTutar]) VALUES (1, 1, 1, CAST(N'2026-12-16T16:26:09.990' AS DateTime), CAST(15000.00 AS Decimal(12, 2)))
INSERT [dbo].[Satislar] ([SatisID], [MusteriID], [PersonelID], [SatisTarihi], [ToplamTutar]) VALUES (2, 2, 4, CAST(N'2026-12-16T16:26:09.990' AS DateTime), CAST(12650.00 AS Decimal(12, 2)))
INSERT [dbo].[Satislar] ([SatisID], [MusteriID], [PersonelID], [SatisTarihi], [ToplamTutar]) VALUES (3, 3, 2, CAST(N'2026-12-16T16:26:09.993' AS DateTime), CAST(360.00 AS Decimal(12, 2)))
INSERT [dbo].[Satislar] ([SatisID], [MusteriID], [PersonelID], [SatisTarihi], [ToplamTutar]) VALUES (4, 3, 2, CAST(N'2026-12-17T20:05:59.663' AS DateTime), CAST(0.00 AS Decimal(12, 2)))
SET IDENTITY_INSERT [dbo].[Satislar] OFF
GO
SET IDENTITY_INSERT [dbo].[SilinenMusteriler] ON 

INSERT [dbo].[SilinenMusteriler] ([KayitID], [MusteriID], [Ad], [Soyad], [Telefon], [Plaka], [SilinmeTarihi]) VALUES (1, 6, N'Deneme', N'Müşteri', N'00000000000', N'00 TEST 00', CAST(N'2026-12-17T21:04:22.867' AS DateTime))
SET IDENTITY_INSERT [dbo].[SilinenMusteriler] OFF
GO
SET IDENTITY_INSERT [dbo].[StokHareketleri] ON 

INSERT [dbo].[StokHareketleri] ([HareketID], [UrunID], [HareketTipi], [Miktar], [Tarih], [Aciklama]) VALUES (1, 1, N'GIRIS', 20, CAST(N'2026-12-16T16:26:09.980' AS DateTime), N'İlk stok')
INSERT [dbo].[StokHareketleri] ([HareketID], [UrunID], [HareketTipi], [Miktar], [Tarih], [Aciklama]) VALUES (2, 2, N'GIRIS', 15, CAST(N'2026-12-16T16:26:09.980' AS DateTime), N'İlk stok')
INSERT [dbo].[StokHareketleri] ([HareketID], [UrunID], [HareketTipi], [Miktar], [Tarih], [Aciklama]) VALUES (3, 3, N'GIRIS', 12, CAST(N'2026-12-16T16:26:09.980' AS DateTime), N'İlk stok')
INSERT [dbo].[StokHareketleri] ([HareketID], [UrunID], [HareketTipi], [Miktar], [Tarih], [Aciklama]) VALUES (4, 4, N'GIRIS', 8, CAST(N'2026-12-16T16:26:09.980' AS DateTime), N'İlk stok')
INSERT [dbo].[StokHareketleri] ([HareketID], [UrunID], [HareketTipi], [Miktar], [Tarih], [Aciklama]) VALUES (5, 5, N'GIRIS', 100, CAST(N'2026-12-16T16:26:09.980' AS DateTime), N'İlk stok')
INSERT [dbo].[StokHareketleri] ([HareketID], [UrunID], [HareketTipi], [Miktar], [Tarih], [Aciklama]) VALUES (6, 1, N'CIKIS', 4, CAST(N'2026-12-16T16:26:10.050' AS DateTime), N'Satis #1')
INSERT [dbo].[StokHareketleri] ([HareketID], [UrunID], [HareketTipi], [Miktar], [Tarih], [Aciklama]) VALUES (7, 2, N'CIKIS', 4, CAST(N'2026-12-16T16:26:10.060' AS DateTime), N'Satis #2')
INSERT [dbo].[StokHareketleri] ([HareketID], [UrunID], [HareketTipi], [Miktar], [Tarih], [Aciklama]) VALUES (8, 5, N'CIKIS', 4, CAST(N'2026-12-16T16:26:10.063' AS DateTime), N'Satis #3')
SET IDENTITY_INSERT [dbo].[StokHareketleri] OFF
GO
SET IDENTITY_INSERT [dbo].[Tedarikciler] ON 

INSERT [dbo].[Tedarikciler] ([TedarikciID], [FirmaAdi], [Telefon], [Sehir]) VALUES (1, N'Anadolu Lastik A.Ş.', N'2121110001', N'İstanbul')
INSERT [dbo].[Tedarikciler] ([TedarikciID], [FirmaAdi], [Telefon], [Sehir]) VALUES (2, N'Ege Oto Ticaret', N'2322220002', N'İzmir')
INSERT [dbo].[Tedarikciler] ([TedarikciID], [FirmaAdi], [Telefon], [Sehir]) VALUES (3, N'Marmara Lastik Dağıtım', N'2243330003', N'Bursa')
INSERT [dbo].[Tedarikciler] ([TedarikciID], [FirmaAdi], [Telefon], [Sehir]) VALUES (4, N'Akdeniz Jant', N'2424440004', N'Antalya')
INSERT [dbo].[Tedarikciler] ([TedarikciID], [FirmaAdi], [Telefon], [Sehir]) VALUES (5, N'Başkent Oto Yedek', N'3125550005', N'Ankara')
SET IDENTITY_INSERT [dbo].[Tedarikciler] OFF
GO
SET IDENTITY_INSERT [dbo].[Urunler] ON 

INSERT [dbo].[Urunler] ([UrunID], [UrunAdi], [Marka], [Ebat], [KategoriID], [TedarikciID], [AlisFiyati], [SatisFiyati], [StokMiktari], [KritikStok], [Aktif]) VALUES (1, N'Primacy 4', N'Michelin', N'205/55 R16', 1, 1, CAST(2800.00 AS Decimal(10, 2)), CAST(3610.00 AS Decimal(10, 2)), 16, 5, 1)
INSERT [dbo].[Urunler] ([UrunID], [UrunAdi], [Marka], [Ebat], [KategoriID], [TedarikciID], [AlisFiyati], [SatisFiyati], [StokMiktari], [KritikStok], [Aktif]) VALUES (2, N'Cinturato Winter', N'Pirelli', N'195/65 R15', 2, 2, CAST(2300.00 AS Decimal(10, 2)), CAST(3100.00 AS Decimal(10, 2)), 11, 5, 1)
INSERT [dbo].[Urunler] ([UrunID], [UrunAdi], [Marka], [Ebat], [KategoriID], [TedarikciID], [AlisFiyati], [SatisFiyati], [StokMiktari], [KritikStok], [Aktif]) VALUES (3, N'Vector 4Seasons', N'Goodyear', N'225/45 R17', 3, 3, CAST(3000.00 AS Decimal(10, 2)), CAST(3900.00 AS Decimal(10, 2)), 12, 5, 1)
INSERT [dbo].[Urunler] ([UrunID], [UrunAdi], [Marka], [Ebat], [KategoriID], [TedarikciID], [AlisFiyati], [SatisFiyati], [StokMiktari], [KritikStok], [Aktif]) VALUES (4, N'Çelik Jant 16"', N'OEM', N'16"', 4, 4, CAST(900.00 AS Decimal(10, 2)), CAST(1400.00 AS Decimal(10, 2)), 8, 10, 1)
INSERT [dbo].[Urunler] ([UrunID], [UrunAdi], [Marka], [Ebat], [KategoriID], [TedarikciID], [AlisFiyati], [SatisFiyati], [StokMiktari], [KritikStok], [Aktif]) VALUES (5, N'Sibop Takımı', N'Genel', NULL, 5, 5, CAST(40.00 AS Decimal(10, 2)), CAST(90.00 AS Decimal(10, 2)), 96, 20, 1)
SET IDENTITY_INSERT [dbo].[Urunler] OFF
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__Kategori__110FF79E3CD654FD]    Script Date: 17.12.2026 22:05:04 ******/
ALTER TABLE [dbo].[Kategoriler] ADD UNIQUE NONCLUSTERED 
(
	[KategoriAdi] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_Musteriler_Plaka]    Script Date: 17.12.2026 22:05:04 ******/
CREATE NONCLUSTERED INDEX [IX_Musteriler_Plaka] ON [dbo].[Musteriler]
(
	[Plaka] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_Musteriler_Telefon]    Script Date: 17.12.2026 22:05:04 ******/
CREATE NONCLUSTERED INDEX [IX_Musteriler_Telefon] ON [dbo].[Musteriler]
(
	[Telefon] ASC
)
INCLUDE([Ad],[Soyad]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_SatisDetaylari_SatisID]    Script Date: 17.12.2026 22:05:04 ******/
CREATE NONCLUSTERED INDEX [IX_SatisDetaylari_SatisID] ON [dbo].[SatisDetaylari]
(
	[SatisID] ASC
)
INCLUDE([UrunID],[HizmetID],[Adet],[BirimFiyat]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_Satislar_SatisTarihi]    Script Date: 17.12.2026 22:05:04 ******/
CREATE NONCLUSTERED INDEX [IX_Satislar_SatisTarihi] ON [dbo].[Satislar]
(
	[SatisTarihi] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_Satislar_Tarih_Musteri]    Script Date: 17.12.2026 22:05:04 ******/
CREATE NONCLUSTERED INDEX [IX_Satislar_Tarih_Musteri] ON [dbo].[Satislar]
(
	[SatisTarihi] ASC,
	[MusteriID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_StokHareketleri_Urun_Tarih]    Script Date: 17.12.2026 22:05:04 ******/
CREATE NONCLUSTERED INDEX [IX_StokHareketleri_Urun_Tarih] ON [dbo].[StokHareketleri]
(
	[UrunID] ASC,
	[Tarih] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_Urunler_Ebat]    Script Date: 17.12.2026 22:05:04 ******/
CREATE NONCLUSTERED INDEX [IX_Urunler_Ebat] ON [dbo].[Urunler]
(
	[Ebat] ASC
)
INCLUDE([UrunAdi],[Marka]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_Urunler_Kategori_Tedarikci]    Script Date: 17.12.2026 22:05:04 ******/
CREATE NONCLUSTERED INDEX [IX_Urunler_Kategori_Tedarikci] ON [dbo].[Urunler]
(
	[KategoriID] ASC,
	[TedarikciID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[FiyatGecmisi] ADD  DEFAULT (getdate()) FOR [Tarih]
GO
ALTER TABLE [dbo].[MaasGecmisi] ADD  DEFAULT (getdate()) FOR [Tarih]
GO
ALTER TABLE [dbo].[Musteriler] ADD  DEFAULT (getdate()) FOR [KayitTarihi]
GO
ALTER TABLE [dbo].[Satislar] ADD  DEFAULT (getdate()) FOR [SatisTarihi]
GO
ALTER TABLE [dbo].[Satislar] ADD  DEFAULT ((0)) FOR [ToplamTutar]
GO
ALTER TABLE [dbo].[SilinenMusteriler] ADD  DEFAULT (getdate()) FOR [SilinmeTarihi]
GO
ALTER TABLE [dbo].[StokHareketleri] ADD  DEFAULT (getdate()) FOR [Tarih]
GO
ALTER TABLE [dbo].[Urunler] ADD  DEFAULT ((0)) FOR [StokMiktari]
GO
ALTER TABLE [dbo].[Urunler] ADD  DEFAULT ((5)) FOR [KritikStok]
GO
ALTER TABLE [dbo].[Urunler] ADD  DEFAULT ((1)) FOR [Aktif]
GO
ALTER TABLE [dbo].[SatisDetaylari]  WITH CHECK ADD FOREIGN KEY([HizmetID])
REFERENCES [dbo].[Hizmetler] ([HizmetID])
GO
ALTER TABLE [dbo].[SatisDetaylari]  WITH CHECK ADD FOREIGN KEY([SatisID])
REFERENCES [dbo].[Satislar] ([SatisID])
GO
ALTER TABLE [dbo].[SatisDetaylari]  WITH CHECK ADD FOREIGN KEY([UrunID])
REFERENCES [dbo].[Urunler] ([UrunID])
GO
ALTER TABLE [dbo].[Satislar]  WITH CHECK ADD FOREIGN KEY([MusteriID])
REFERENCES [dbo].[Musteriler] ([MusteriID])
GO
ALTER TABLE [dbo].[Satislar]  WITH CHECK ADD FOREIGN KEY([PersonelID])
REFERENCES [dbo].[Personel] ([PersonelID])
GO
ALTER TABLE [dbo].[StokHareketleri]  WITH CHECK ADD FOREIGN KEY([UrunID])
REFERENCES [dbo].[Urunler] ([UrunID])
GO
ALTER TABLE [dbo].[Urunler]  WITH CHECK ADD FOREIGN KEY([KategoriID])
REFERENCES [dbo].[Kategoriler] ([KategoriID])
GO
ALTER TABLE [dbo].[Urunler]  WITH CHECK ADD FOREIGN KEY([TedarikciID])
REFERENCES [dbo].[Tedarikciler] ([TedarikciID])
GO
ALTER TABLE [dbo].[Hizmetler]  WITH CHECK ADD CHECK  (([Fiyat]>=(0)))
GO
ALTER TABLE [dbo].[Personel]  WITH CHECK ADD CHECK  (([Maas]>=(0)))
GO
ALTER TABLE [dbo].[SatisDetaylari]  WITH CHECK ADD CHECK  (([BirimFiyat]>=(0)))
GO
ALTER TABLE [dbo].[SatisDetaylari]  WITH CHECK ADD CHECK  (([Adet]>(0)))
GO
ALTER TABLE [dbo].[SatisDetaylari]  WITH CHECK ADD  CONSTRAINT [CK_SatisDetaylari_UrunVeyaHizmet] CHECK  (([UrunID] IS NOT NULL AND [HizmetID] IS NULL OR [UrunID] IS NULL AND [HizmetID] IS NOT NULL))
GO
ALTER TABLE [dbo].[SatisDetaylari] CHECK CONSTRAINT [CK_SatisDetaylari_UrunVeyaHizmet]
GO
ALTER TABLE [dbo].[StokHareketleri]  WITH CHECK ADD CHECK  (([HareketTipi]='CIKIS' OR [HareketTipi]='GIRIS'))
GO
ALTER TABLE [dbo].[StokHareketleri]  WITH CHECK ADD CHECK  (([Miktar]>(0)))
GO
ALTER TABLE [dbo].[Urunler]  WITH CHECK ADD CHECK  (([AlisFiyati]>=(0)))
GO
ALTER TABLE [dbo].[Urunler]  WITH CHECK ADD CHECK  (([SatisFiyati]>=(0)))
GO
ALTER TABLE [dbo].[Urunler]  WITH CHECK ADD CHECK  (([StokMiktari]>=(0)))
GO
/****** Object:  StoredProcedure [dbo].[sp_Hizmet_Ekle]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Hizmetler
CREATE PROCEDURE [dbo].[sp_Hizmet_Ekle]
    @HizmetAdi NVARCHAR(100),
    @Fiyat DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON
    INSERT INTO Hizmetler (HizmetAdi, Fiyat)
    VALUES (@HizmetAdi, @Fiyat)
END
GO
/****** Object:  StoredProcedure [dbo].[sp_Hizmet_Guncelle]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_Hizmet_Guncelle]
    @HizmetID INT,
    @HizmetAdi NVARCHAR(100),
    @Fiyat DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON
    UPDATE Hizmetler
    SET HizmetAdi = @HizmetAdi,
        Fiyat = @Fiyat
    WHERE HizmetID = @HizmetID
END
GO
/****** Object:  StoredProcedure [dbo].[sp_Hizmet_Listele]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_Hizmet_Listele]
AS
BEGIN
    SELECT HizmetID, HizmetAdi, Fiyat FROM Hizmetler
END
GO
/****** Object:  StoredProcedure [dbo].[sp_Hizmet_Sil]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_Hizmet_Sil]
    @HizmetID INT
AS
BEGIN
    SET NOCOUNT ON
    DELETE FROM Hizmetler
    WHERE HizmetID = @HizmetID
END
GO
/****** Object:  StoredProcedure [dbo].[sp_Kategori_Ekle]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Kategoriler
CREATE PROCEDURE [dbo].[sp_Kategori_Ekle]
    @KategoriAdi NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON
    INSERT INTO Kategoriler (KategoriAdi)
    VALUES (@KategoriAdi)
END
GO
/****** Object:  StoredProcedure [dbo].[sp_Kategori_Guncelle]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_Kategori_Guncelle]
    @KategoriID INT,
    @KategoriAdi NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON
    UPDATE Kategoriler
    SET KategoriAdi = @KategoriAdi
    WHERE KategoriID = @KategoriID
END
GO
/****** Object:  StoredProcedure [dbo].[sp_Kategori_Listele]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_Kategori_Listele]
AS
BEGIN
    SELECT KategoriID, KategoriAdi FROM Kategoriler
END
GO
/****** Object:  StoredProcedure [dbo].[sp_Kategori_Sil]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_Kategori_Sil]
    @KategoriID INT
AS
BEGIN
    SET NOCOUNT ON
    DELETE FROM Kategoriler
    WHERE KategoriID = @KategoriID
END
GO
/****** Object:  StoredProcedure [dbo].[sp_Musteri_Ekle]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/* ===================== 3) STORED PROCEDURE (36) ===================== */

-- Musteriler
CREATE PROCEDURE [dbo].[sp_Musteri_Ekle]
    @Ad NVARCHAR(50),
    @Soyad NVARCHAR(50),
    @Telefon VARCHAR(15),
    @Plaka NVARCHAR(15) = NULL,
    @Adres NVARCHAR(200) = NULL
AS
BEGIN
    SET NOCOUNT ON
    INSERT INTO Musteriler (Ad, Soyad, Telefon, Plaka, Adres)
    VALUES (@Ad, @Soyad, @Telefon, @Plaka, @Adres)
END
GO
/****** Object:  StoredProcedure [dbo].[sp_Musteri_Guncelle]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_Musteri_Guncelle]
    @MusteriID INT,
    @Ad NVARCHAR(50),
    @Soyad NVARCHAR(50),
    @Telefon VARCHAR(15),
    @Plaka NVARCHAR(15) = NULL,
    @Adres NVARCHAR(200) = NULL
AS
BEGIN
    SET NOCOUNT ON
    UPDATE Musteriler
    SET Ad = @Ad,
        Soyad = @Soyad,
        Telefon = @Telefon,
        Plaka = @Plaka,
        Adres = @Adres
    WHERE MusteriID = @MusteriID
END
GO
/****** Object:  StoredProcedure [dbo].[sp_Musteri_Listele]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_Musteri_Listele]
AS
BEGIN
    SELECT MusteriID, Ad, Soyad, Telefon, Plaka, Adres, KayitTarihi FROM Musteriler
END
GO
/****** Object:  StoredProcedure [dbo].[sp_Musteri_Sil]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_Musteri_Sil]
    @MusteriID INT
AS
BEGIN
    SET NOCOUNT ON
    DELETE FROM Musteriler
    WHERE MusteriID = @MusteriID
END
GO
/****** Object:  StoredProcedure [dbo].[sp_Personel_Ekle]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Not: sp_Urun_Sil, Urunler tablosundaki INSTEAD OF DELETE trigger'i yuzunden urunu silmez, Aktif=0 yapar.
-- Stok miktari sadece StokHareketleri ile degisir (sp_Urun_Guncelle StokMiktari'na dokunmaz).

-- Personel
CREATE PROCEDURE [dbo].[sp_Personel_Ekle]
    @Ad NVARCHAR(50),
    @Soyad NVARCHAR(50),
    @Gorev NVARCHAR(50),
    @Maas DECIMAL(10,2),
    @IseGirisTarihi DATE
AS
BEGIN
    SET NOCOUNT ON
    INSERT INTO Personel (Ad, Soyad, Gorev, Maas, IseGirisTarihi)
    VALUES (@Ad, @Soyad, @Gorev, @Maas, @IseGirisTarihi)
END
GO
/****** Object:  StoredProcedure [dbo].[sp_Personel_Guncelle]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_Personel_Guncelle]
    @PersonelID INT,
    @Ad NVARCHAR(50),
    @Soyad NVARCHAR(50),
    @Gorev NVARCHAR(50),
    @Maas DECIMAL(10,2),
    @IseGirisTarihi DATE
AS
BEGIN
    SET NOCOUNT ON
    UPDATE Personel
    SET Ad = @Ad,
        Soyad = @Soyad,
        Gorev = @Gorev,
        Maas = @Maas,
        IseGirisTarihi = @IseGirisTarihi
    WHERE PersonelID = @PersonelID
END
GO
/****** Object:  StoredProcedure [dbo].[sp_Personel_Listele]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_Personel_Listele]
AS
BEGIN
    SELECT PersonelID, Ad, Soyad, Gorev, Maas, IseGirisTarihi FROM Personel
END
GO
/****** Object:  StoredProcedure [dbo].[sp_Personel_Sil]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_Personel_Sil]
    @PersonelID INT
AS
BEGIN
    SET NOCOUNT ON
    DELETE FROM Personel
    WHERE PersonelID = @PersonelID
END
GO
/****** Object:  StoredProcedure [dbo].[sp_Personel_ZamYap]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_Personel_ZamYap]
AS
BEGIN
    UPDATE Personel
    SET Maas = Maas * 1.10
END
GO
/****** Object:  StoredProcedure [dbo].[sp_Satis_Ekle]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Satislar
CREATE PROCEDURE [dbo].[sp_Satis_Ekle]
    @MusteriID INT,
    @PersonelID INT,
    @SatisTarihi DATETIME = NULL
AS
BEGIN
    SET NOCOUNT ON
    INSERT INTO Satislar (MusteriID, PersonelID, SatisTarihi)
    VALUES (@MusteriID, @PersonelID, ISNULL(@SatisTarihi, GETDATE()))
END
GO
/****** Object:  StoredProcedure [dbo].[sp_Satis_Guncelle]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_Satis_Guncelle]
    @SatisID INT,
    @MusteriID INT,
    @PersonelID INT,
    @SatisTarihi DATETIME
AS
BEGIN
    SET NOCOUNT ON
    UPDATE Satislar
    SET MusteriID = @MusteriID,
        PersonelID = @PersonelID,
        SatisTarihi = @SatisTarihi
    WHERE SatisID = @SatisID
END
GO
/****** Object:  StoredProcedure [dbo].[sp_Satis_Listele]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_Satis_Listele]
AS
BEGIN
    SELECT s.SatisID, s.MusteriID, s.PersonelID, s.SatisTarihi,
           m.Ad + N' ' + m.Soyad AS Musteri,
           p.Ad + N' ' + p.Soyad AS Personel,
           s.ToplamTutar
    FROM Satislar AS s
    INNER JOIN Musteriler AS m ON s.MusteriID = m.MusteriID
    INNER JOIN Personel AS p ON s.PersonelID = p.PersonelID
    ORDER BY s.SatisTarihi DESC
END
GO
/****** Object:  StoredProcedure [dbo].[sp_Satis_Sil]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_Satis_Sil]
    @SatisID INT
AS
BEGIN
    SET NOCOUNT ON
    BEGIN TRY
        BEGIN TRANSACTION
        DELETE FROM SatisDetaylari WHERE SatisID = @SatisID
        DELETE FROM Satislar WHERE SatisID = @SatisID
        COMMIT TRANSACTION
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION
        THROW
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[sp_SatisDetay_Ekle]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- SatisDetaylari
-- Birim fiyat verilmezse urunun/hizmetin fiyati otomatik alinir.
CREATE PROCEDURE [dbo].[sp_SatisDetay_Ekle]
    @SatisID INT,
    @Adet INT,
    @UrunID INT = NULL,
    @HizmetID INT = NULL,
    @BirimFiyat DECIMAL(10,2) = NULL
AS
BEGIN
    SET NOCOUNT ON
    IF @BirimFiyat IS NULL
    BEGIN
        IF @UrunID IS NOT NULL
            SELECT @BirimFiyat = SatisFiyati FROM Urunler WHERE UrunID = @UrunID
        ELSE
            SELECT @BirimFiyat = Fiyat FROM Hizmetler WHERE HizmetID = @HizmetID
    END
    INSERT INTO SatisDetaylari (SatisID, UrunID, HizmetID, Adet, BirimFiyat)
    VALUES (@SatisID, @UrunID, @HizmetID, @Adet, @BirimFiyat)
END
GO
/****** Object:  StoredProcedure [dbo].[sp_SatisDetay_Guncelle]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Sadece birim fiyat degistirilir. Adet degisecekse detayi silip yeniden ekle (stok tutarli kalsin).
CREATE PROCEDURE [dbo].[sp_SatisDetay_Guncelle]
    @DetayID INT,
    @BirimFiyat DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON
    UPDATE SatisDetaylari
    SET BirimFiyat = @BirimFiyat
    WHERE DetayID = @DetayID

    UPDATE s
    SET ToplamTutar = ISNULL((SELECT SUM(d.SatirToplami) FROM SatisDetaylari AS d WHERE d.SatisID = s.SatisID), 0)
    FROM Satislar AS s
    WHERE s.SatisID = (SELECT SatisID FROM SatisDetaylari WHERE DetayID = @DetayID)
END
GO
/****** Object:  StoredProcedure [dbo].[sp_SatisDetay_Listele]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_SatisDetay_Listele]
AS
BEGIN
    SELECT sd.DetayID, sd.SatisID, COALESCE(u.UrunAdi, h.HizmetAdi) AS Kalem,
           CASE WHEN sd.UrunID IS NOT NULL THEN N'Urun' ELSE N'Hizmet' END AS Tur,
           sd.Adet, sd.BirimFiyat, sd.SatirToplami
    FROM SatisDetaylari AS sd
    LEFT JOIN Urunler AS u ON sd.UrunID = u.UrunID
    LEFT JOIN Hizmetler AS h ON sd.HizmetID = h.HizmetID
END
GO
/****** Object:  StoredProcedure [dbo].[sp_SatisDetay_Sil]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_SatisDetay_Sil]
    @DetayID INT
AS
BEGIN
    SET NOCOUNT ON
    DELETE FROM SatisDetaylari
    WHERE DetayID = @DetayID
END
GO
/****** Object:  StoredProcedure [dbo].[sp_StokHareket_Ekle]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- StokHareketleri
CREATE PROCEDURE [dbo].[sp_StokHareket_Ekle]
    @UrunID INT,
    @HareketTipi VARCHAR(5),
    @Miktar INT,
    @Aciklama NVARCHAR(200) = NULL
AS
BEGIN
    SET NOCOUNT ON
    INSERT INTO StokHareketleri (UrunID, HareketTipi, Miktar, Aciklama)
    VALUES (@UrunID, @HareketTipi, @Miktar, @Aciklama)
END
GO
/****** Object:  StoredProcedure [dbo].[sp_StokHareket_Guncelle]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Stok tutarliligi icin sadece aciklama guncellenir.
CREATE PROCEDURE [dbo].[sp_StokHareket_Guncelle]
    @HareketID INT,
    @Aciklama NVARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON
    UPDATE StokHareketleri
    SET Aciklama = @Aciklama
    WHERE HareketID = @HareketID
END
GO
/****** Object:  StoredProcedure [dbo].[sp_StokHareket_Listele]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_StokHareket_Listele]
AS
BEGIN
    SELECT sh.HareketID, u.UrunAdi, sh.HareketTipi, sh.Miktar, sh.Tarih, sh.Aciklama
    FROM StokHareketleri AS sh
    INNER JOIN Urunler AS u ON sh.UrunID = u.UrunID
    ORDER BY sh.Tarih DESC
END
GO
/****** Object:  StoredProcedure [dbo].[sp_StokHareket_Sil]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Dikkat: Silinen hareket stoga geri yansimaz.
CREATE PROCEDURE [dbo].[sp_StokHareket_Sil]
    @HareketID INT
AS
BEGIN
    SET NOCOUNT ON
    DELETE FROM StokHareketleri
    WHERE HareketID = @HareketID
END
GO
/****** Object:  StoredProcedure [dbo].[sp_Tedarikci_Ekle]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Tedarikciler
CREATE PROCEDURE [dbo].[sp_Tedarikci_Ekle]
    @FirmaAdi NVARCHAR(100),
    @Telefon VARCHAR(15),
    @Sehir NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON
    INSERT INTO Tedarikciler (FirmaAdi, Telefon, Sehir)
    VALUES (@FirmaAdi, @Telefon, @Sehir)
END
GO
/****** Object:  StoredProcedure [dbo].[sp_Tedarikci_Guncelle]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_Tedarikci_Guncelle]
    @TedarikciID INT,
    @FirmaAdi NVARCHAR(100),
    @Telefon VARCHAR(15),
    @Sehir NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON
    UPDATE Tedarikciler
    SET FirmaAdi = @FirmaAdi,
        Telefon = @Telefon,
        Sehir = @Sehir
    WHERE TedarikciID = @TedarikciID
END
GO
/****** Object:  StoredProcedure [dbo].[sp_Tedarikci_Listele]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_Tedarikci_Listele]
AS
BEGIN
    SELECT TedarikciID, FirmaAdi, Telefon, Sehir FROM Tedarikciler
END
GO
/****** Object:  StoredProcedure [dbo].[sp_Tedarikci_Sil]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_Tedarikci_Sil]
    @TedarikciID INT
AS
BEGIN
    SET NOCOUNT ON
    DELETE FROM Tedarikciler
    WHERE TedarikciID = @TedarikciID
END
GO
/****** Object:  StoredProcedure [dbo].[sp_Urun_Ekle]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Urunler
CREATE PROCEDURE [dbo].[sp_Urun_Ekle]
    @UrunAdi NVARCHAR(100),
    @Marka NVARCHAR(50),
    @Ebat NVARCHAR(20) = NULL,
    @KategoriID INT,
    @TedarikciID INT,
    @AlisFiyati DECIMAL(10,2),
    @SatisFiyati DECIMAL(10,2),
    @StokMiktari INT = 0,
    @KritikStok INT = 5
AS
BEGIN
    SET NOCOUNT ON
    INSERT INTO Urunler (UrunAdi, Marka, Ebat, KategoriID, TedarikciID, AlisFiyati, SatisFiyati, StokMiktari, KritikStok)
    VALUES (@UrunAdi, @Marka, @Ebat, @KategoriID, @TedarikciID, @AlisFiyati, @SatisFiyati, @StokMiktari, @KritikStok)
END
GO
/****** Object:  StoredProcedure [dbo].[sp_Urun_Guncelle]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_Urun_Guncelle]
    @UrunID INT,
    @UrunAdi NVARCHAR(100),
    @Marka NVARCHAR(50),
    @Ebat NVARCHAR(20) = NULL,
    @KategoriID INT,
    @TedarikciID INT,
    @AlisFiyati DECIMAL(10,2),
    @SatisFiyati DECIMAL(10,2),
    @KritikStok INT = 5,
    @Aktif BIT = 1
AS
BEGIN
    SET NOCOUNT ON
    UPDATE Urunler
    SET UrunAdi = @UrunAdi,
        Marka = @Marka,
        Ebat = @Ebat,
        KategoriID = @KategoriID,
        TedarikciID = @TedarikciID,
        AlisFiyati = @AlisFiyati,
        SatisFiyati = @SatisFiyati,
        KritikStok = @KritikStok,
        Aktif = @Aktif
    WHERE UrunID = @UrunID
END
GO
/****** Object:  StoredProcedure [dbo].[sp_Urun_Listele]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_Urun_Listele]
AS
BEGIN
    SELECT u.UrunID, u.UrunAdi, u.Marka, u.Ebat, k.KategoriAdi, t.FirmaAdi AS Tedarikci,
           u.AlisFiyati, u.SatisFiyati, u.StokMiktari, u.KritikStok, u.Aktif
    FROM Urunler AS u
    INNER JOIN Kategoriler AS k ON u.KategoriID = k.KategoriID
    INNER JOIN Tedarikciler AS t ON u.TedarikciID = t.TedarikciID
END
GO
/****** Object:  StoredProcedure [dbo].[sp_Urun_Sil]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_Urun_Sil]
    @UrunID INT
AS
BEGIN
    SET NOCOUNT ON
    DELETE FROM Urunler
    WHERE UrunID = @UrunID
END
GO
/****** Object:  Trigger [dbo].[trg_Musteriler_Silinen]    Script Date: 17.12.2026 22:05:04 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   TRIGGER [dbo].[trg_Musteriler_Silinen]
ON [dbo].[Musteriler]
AFTER DELETE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO SilinenMusteriler (MusteriID, Ad, Soyad, Telefon, Plaka)
    SELECT MusteriID, Ad, Soyad, Telefon, Plaka
    FROM deleted;
END;
GO
ALTER TABLE [dbo].[Musteriler] ENABLE TRIGGER [trg_Musteriler_Silinen]
GO
/****** Object:  Trigger [dbo].[trg_Personel_MaasDegisimi]    Script Date: 17.12.2026 22:05:05 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   TRIGGER [dbo].[trg_Personel_MaasDegisimi]
ON [dbo].[Personel]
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
ALTER TABLE [dbo].[Personel] ENABLE TRIGGER [trg_Personel_MaasDegisimi]
GO
/****** Object:  Trigger [dbo].[trg_Zam]    Script Date: 17.12.2026 22:05:05 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TRIGGER [dbo].[trg_Zam]
ON [dbo].[Personel]
AFTER INSERT
AS
BEGIN
    UPDATE Personel
    SET Maas = Maas * 1.10
END
GO
ALTER TABLE [dbo].[Personel] ENABLE TRIGGER [trg_Zam]
GO
/****** Object:  Trigger [dbo].[trg_SatisDetaylari_AfterDelete]    Script Date: 17.12.2026 22:05:05 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Detay silinince satis toplami duzeltilir.
CREATE TRIGGER [dbo].[trg_SatisDetaylari_AfterDelete]
ON [dbo].[SatisDetaylari]
AFTER DELETE
AS
BEGIN
    SET NOCOUNT ON
    UPDATE s
    SET ToplamTutar = ISNULL((SELECT SUM(d.SatirToplami) FROM SatisDetaylari AS d WHERE d.SatisID = s.SatisID), 0)
    FROM Satislar AS s
    WHERE s.SatisID IN (SELECT SatisID FROM deleted)
END
GO
ALTER TABLE [dbo].[SatisDetaylari] ENABLE TRIGGER [trg_SatisDetaylari_AfterDelete]
GO
/****** Object:  Trigger [dbo].[trg_SatisDetaylari_AfterInsert]    Script Date: 17.12.2026 22:05:05 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Satis detayi eklenince satis toplami guncellenir; urun satildiysa otomatik stok CIKIS hareketi olusur.
CREATE TRIGGER [dbo].[trg_SatisDetaylari_AfterInsert]
ON [dbo].[SatisDetaylari]
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON
    UPDATE s
    SET ToplamTutar = ISNULL((SELECT SUM(d.SatirToplami) FROM SatisDetaylari AS d WHERE d.SatisID = s.SatisID), 0)
    FROM Satislar AS s
    WHERE s.SatisID IN (SELECT SatisID FROM inserted)

    INSERT INTO StokHareketleri (UrunID, HareketTipi, Miktar, Aciklama)
    SELECT UrunID, 'CIKIS', Adet, N'Satis #' + CAST(SatisID AS NVARCHAR(10))
    FROM inserted
    WHERE UrunID IS NOT NULL
END
GO
ALTER TABLE [dbo].[SatisDetaylari] ENABLE TRIGGER [trg_SatisDetaylari_AfterInsert]
GO
/****** Object:  Trigger [dbo].[trg_StokHareketleri_StokGuncelle]    Script Date: 17.12.2026 22:05:05 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/* ===================== 5) TRIGGER (4) ===================== */

-- Stok girisi/cikisinda Urunler.StokMiktari guncellenir; yetersiz stokta islem iptal edilir.
CREATE TRIGGER [dbo].[trg_StokHareketleri_StokGuncelle]
ON [dbo].[StokHareketleri]
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON
    IF EXISTS (
        SELECT 1
        FROM Urunler AS u
        INNER JOIN (SELECT UrunID,
                           SUM(CASE WHEN HareketTipi = 'GIRIS' THEN Miktar ELSE -Miktar END) AS Net
                    FROM inserted GROUP BY UrunID) AS x ON u.UrunID = x.UrunID
        WHERE u.StokMiktari + x.Net < 0)
    BEGIN
        RAISERROR(N'Yetersiz stok, islem iptal edildi.', 16, 1)
        ROLLBACK TRANSACTION
        RETURN
    END

    UPDATE u
    SET StokMiktari = u.StokMiktari + x.Net
    FROM Urunler AS u
    INNER JOIN (SELECT UrunID,
                       SUM(CASE WHEN HareketTipi = 'GIRIS' THEN Miktar ELSE -Miktar END) AS Net
                FROM inserted GROUP BY UrunID) AS x ON u.UrunID = x.UrunID
END
GO
ALTER TABLE [dbo].[StokHareketleri] ENABLE TRIGGER [trg_StokHareketleri_StokGuncelle]
GO
/****** Object:  Trigger [dbo].[trg_Urunler_FiyatDegisimi]    Script Date: 17.12.2026 22:05:05 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   TRIGGER [dbo].[trg_Urunler_FiyatDegisimi]
ON [dbo].[Urunler]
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
ALTER TABLE [dbo].[Urunler] ENABLE TRIGGER [trg_Urunler_FiyatDegisimi]
GO
/****** Object:  Trigger [dbo].[trg_Urunler_InsteadOfDelete]    Script Date: 17.12.2026 22:05:05 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Urun fiziksel silinmez, Aktif = 0 yapilir (soft delete).
CREATE TRIGGER [dbo].[trg_Urunler_InsteadOfDelete]
ON [dbo].[Urunler]
INSTEAD OF DELETE
AS
BEGIN
    SET NOCOUNT ON
    UPDATE Urunler
    SET Aktif = 0
    WHERE UrunID IN (SELECT UrunID FROM deleted)
END
GO
ALTER TABLE [dbo].[Urunler] ENABLE TRIGGER [trg_Urunler_InsteadOfDelete]
GO
