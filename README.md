# Lastikçi Dükkanı Yönetim Sistemi

Bir lastik / oto servis dükkanının günlük işlerini (müşteri, ürün, stok, satış, personel) takip etmek için hazırlanmış **C# Windows Forms + SQL Server** uygulaması. VTYS (Veri Tabanı Yönetim Sistemleri) dersi final projesidir.

## Özellikler

- Müşteri, çalışan, hizmet, kategori, tedarikçi ve ürün kayıtlarını ekleme / güncelleme / silme / listeleme
- Satış ve satış detayı (ürün ve hizmet kalemleri) takibi
- Stok hareketleri ve kritik stok uyarısı
- Fiyat geçmişi, silinen müşteriler ve maaş geçmişi kayıtları (trigger'larla otomatik tutulur)
- Koyu temalı, tam ekran ana sayfa: bugünkü / aylık / yıllık ciro, en iyi müşteri ve kritik stok özet kartları
- Grafikler: aylık satışlar, en çok satılan ürün ve hizmetler, en iyi müşteriler (veritabanından canlı hesaplanır)
- Uygulama içinde küçült / büyüt / kapat düğmeleri olan özel pencere çubuğu

## Kullanılan Teknolojiler

| Alan | Teknoloji |
|---|---|
| Arayüz | C# Windows Forms (.NET Framework 4.7.2) |
| Veri erişimi | ADO.NET (`SqlConnection`, `SqlCommand`, `Db.cs`) |
| Veritabanı | Microsoft SQL Server (Express) |
| Yönetim | SQL Server Management Studio (SSMS) |

## Veritabanı

Veritabanı adı: `LastikciDukkaniDB`

- **12 tablo**: Kategoriler, Tedarikciler, Urunler, Musteriler, Personel, Hizmetler, Satislar, SatisDetaylari, StokHareketleri, FiyatGecmisi, MaasGecmisi, SilinenMusteriler
- **37 stored procedure**: tüm ekleme / güncelleme / silme / listeleme işlemleri prosedürlerle yapılır
- **8 trigger**: fiyat değişimi, maaş değişimi, silinen müşteri, stok güncelleme, satış detayı ekleme/silme, ürün silme (INSTEAD OF) ve zam işlemleri

### Tablo ilişkileri (veritabanı diyagramı)

![Veritabanı diyagramı](screenshots/13-veritabani-diyagrami.png)

## Kurulum

1. Bu depodaki **`LastikciDukkaniDB.sql`** dosyasını SSMS'de çalıştırın (veya `LastikciDukkaniDB.bak` dosyasını *Restore Database* ile geri yükleyin).
2. Projeyi Visual Studio ile açın (`lastikcidükkani.sln`).
3. `App.config` içindeki bağlantı bilgisini kendi SQL Server adınıza göre düzenleyin:
   ```xml
   Data Source=.\SQLEXPRESS;Initial Catalog=LastikciDukkaniDB;Integrated Security=True
   ```
   (Varsayılan örnek kullanıyorsanız `Data Source=localhost` yazın.)
4. **Start** ile çalıştırın. Açılışta bağlantı ekranı gelir, bağlantı başarılıysa ana menüye yönlendirilir.

## Ekran Görüntüleri

### Bağlantı ekranı
![Bağlantı](screenshots/01-baglanti.jpg)

### Ana sayfa
![Ana sayfa](screenshots/02-ana-sayfa.png)

### Müşteriler
![Müşteriler](screenshots/03-musteriler.png)

### Çalışanlar
![Çalışanlar](screenshots/04-calisanlar.png)

### Hizmetler
![Hizmetler](screenshots/05-hizmetler.png)

### Kategoriler
![Kategoriler](screenshots/06-kategoriler.png)

### Tedarikçiler
![Tedarikçiler](screenshots/07-tedarikciler.png)

### Ürünler
![Ürünler](screenshots/08-urunler.png)

### Satışlar
![Satışlar](screenshots/09-satislar.png)

### Satış detayları
![Satış detayları](screenshots/10-satis-detaylari.png)

### Stok hareketleri
![Stok hareketleri](screenshots/11-stok-hareketleri.png)

### Geçmiş kayıtları
![Geçmiş kayıtları](screenshots/12-gecmis-kayitlari.png)
