using System.Collections.Generic;
using System.Windows.Forms;

namespace lastikcidükkani
{
    // Tablo başlıklarını Türkçe gösterir. Sütunların kod içindeki adları değişmez.
    public static class Tema
    {
        private static readonly Dictionary<string, string> Basliklar = new Dictionary<string, string>
        {
            { "MusteriID", "Müşteri ID" }, { "Telefon", "Telefon" }, { "KayitTarihi", "Kayıt Tarihi" },
            { "PersonelID", "Personel ID" }, { "Gorev", "Görev" }, { "Maas", "Maaş" }, { "IseGirisTarihi", "İşe Giriş" },
            { "HizmetID", "Hizmet ID" }, { "HizmetAdi", "Hizmet Adı" },
            { "KategoriID", "Kategori ID" }, { "KategoriAdi", "Kategori" },
            { "DetayID", "Detay ID" }, { "SatisID", "Satış ID" }, { "Tur", "Tür" },
            { "BirimFiyat", "Birim Fiyat" }, { "SatirToplami", "Satır Toplamı" },
            { "SatisTarihi", "Satış Tarihi" }, { "Musteri", "Müşteri" }, { "ToplamTutar", "Toplam Tutar" },
            { "HareketID", "Hareket ID" }, { "UrunAdi", "Ürün Adı" }, { "HareketTipi", "Tip" }, { "Aciklama", "Açıklama" },
            { "TedarikciID", "Tedarikçi ID" }, { "FirmaAdi", "Firma Adı" }, { "Sehir", "Şehir" }, { "Tedarikci", "Tedarikçi" },
            { "UrunID", "Ürün ID" }, { "AlisFiyati", "Alış" }, { "SatisFiyati", "Satış" },
            { "StokMiktari", "Stok" }, { "KritikStok", "Kritik" }
        };

        public static void BasliklariDuzelt(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewColumn sutun in ((DataGridView)sender).Columns)
            {
                if (Basliklar.TryGetValue(sutun.Name, out string baslik)) sutun.HeaderText = baslik;
                if (sutun.Name == "IseGirisTarihi") sutun.DefaultCellStyle.Format = "dd.MM.yyyy";
            }
        }
    }
}
