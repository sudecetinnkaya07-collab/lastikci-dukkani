using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;

namespace lastikcidükkani
{
    // Veritabanı işlemleri burada toplanır: bağlantı cümlesi App.config'ten okunur,
    // formlar stored procedure'leri bu sınıf üzerinden çalıştırır.
    internal static class Db
    {
        public static readonly string BaglantiCumlesi =
            ConfigurationManager.ConnectionStrings["LastikciDukkaniDBConnectionString"].ConnectionString;

        // Veritabanına bağlanılabiliyor mu diye dener
        public static bool BaglantiAcik()
        {
            using (SqlConnection baglanti = new SqlConnection(BaglantiCumlesi))
            {
                baglanti.Open();
                return baglanti.State == ConnectionState.Open;
            }
        }

        // "sp_" ile başlıyorsa stored procedure, değilse SQL sorgusu çalıştırır; sonucu tablo olarak döndürür
        // Parametreler ad, değer, ad, değer şeklinde verilir
        public static DataTable Tablo(string komut, params object[] parametreler)
        {
            using (SqlConnection baglanti = new SqlConnection(BaglantiCumlesi))
            using (SqlCommand cmd = KomutHazirla(baglanti, komut, parametreler))
            using (SqlDataAdapter adaptor = new SqlDataAdapter(cmd))
            {
                DataTable tablo = new DataTable();
                adaptor.Fill(tablo);
                return tablo;
            }
        }

        // Ekle, güncelle, sil gibi sonuç döndürmeyen prosedürleri çalıştırır
        public static void Calistir(string komut, params object[] parametreler)
        {
            using (SqlConnection baglanti = new SqlConnection(BaglantiCumlesi))
            using (SqlCommand cmd = KomutHazirla(baglanti, komut, parametreler))
            {
                baglanti.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Tek bir değer döndüren sorgular için
        public static object Deger(string komut, params object[] parametreler)
        {
            using (SqlConnection baglanti = new SqlConnection(BaglantiCumlesi))
            using (SqlCommand cmd = KomutHazirla(baglanti, komut, parametreler))
            {
                baglanti.Open();
                return cmd.ExecuteScalar();
            }
        }

        private static SqlCommand KomutHazirla(SqlConnection baglanti, string komut, object[] parametreler)
        {
            SqlCommand cmd = new SqlCommand(komut, baglanti);
            if (komut.StartsWith("sp_")) cmd.CommandType = CommandType.StoredProcedure;
            for (int i = 0; i + 1 < parametreler.Length; i += 2)
                cmd.Parameters.AddWithValue((string)parametreler[i], parametreler[i + 1] ?? DBNull.Value);
            return cmd;
        }

        // Arama kutusu için: seçilen sütunlardan birinde aranan geçen satırları bırakır (büyük/küçük harf fark etmez, Türkçe İ/ı dahil)
        public static DataTable Filtrele(DataTable tablo, string aranan, params string[] sutunlar)
        {
            if (string.IsNullOrWhiteSpace(aranan)) return tablo;
            CultureInfo tr = new CultureInfo("tr-TR");
            aranan = aranan.Trim().ToLower(tr);
            DataTable sonuc = tablo.Clone();
            foreach (DataRow satir in tablo.Rows)
            {
                if (sutunlar.Any(s => !satir.IsNull(s) && satir[s].ToString().ToLower(tr).Contains(aranan)))
                    sonuc.ImportRow(satir);
            }
            return sonuc;
        }
    }
}
