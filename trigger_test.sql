-- TRIGGER DENEMELERİ
-- Fiyat ve maaş önce artırılır, sonra geri alınır: asıl veriler değişmez.
USE LastikciDukkaniDB;
GO

/* 1) Fiyat değişimi trigger'ı */
UPDATE Urunler SET SatisFiyati = SatisFiyati + 10
WHERE UrunID = (SELECT MIN(UrunID) FROM Urunler);

UPDATE Urunler SET SatisFiyati = SatisFiyati - 10
WHERE UrunID = (SELECT MIN(UrunID) FROM Urunler);

SELECT * FROM FiyatGecmisi ORDER BY KayitID DESC;
GO

/* 2) Silinen müşteri trigger'ı (deneme müşterisi ekleyip siler) */
INSERT INTO Musteriler (Ad, Soyad, Telefon, Plaka, Adres, KayitTarihi)
VALUES (N'Deneme', N'Müşteri', '00000000000', N'00 TEST 00', N'Deneme', GETDATE());

DELETE FROM Musteriler WHERE MusteriID = SCOPE_IDENTITY();

SELECT * FROM SilinenMusteriler ORDER BY KayitID DESC;
GO

/* 3) Maaş değişimi trigger'ı */
UPDATE Personel SET Maas = Maas + 100
WHERE PersonelID = (SELECT MIN(PersonelID) FROM Personel);

UPDATE Personel SET Maas = Maas - 100
WHERE PersonelID = (SELECT MIN(PersonelID) FROM Personel);

SELECT * FROM MaasGecmisi ORDER BY KayitID DESC;
GO
