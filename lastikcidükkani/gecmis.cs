using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace lastikcidükkani
{
    // Trigger'ların doldurduğu tabloları gösterir. Sadece okur.
    public partial class gecmis : Form
    {
        LastikciDukkaniDBEntities db = new LastikciDukkaniDBEntities();

        public gecmis()
        {
            InitializeComponent();
            dataGridView1.DataBindingComplete += TarihleriDuzelt;
        }

        private void gecmis_Load(object sender, EventArgs e)
        {
            btnFiyat_Click(sender, e);
        }

        // TRIGGER 1: trg_Urunler_FiyatDegisimi
        private void btnFiyat_Click(object sender, EventArgs e)
        {
            Goster(btnFiyat,
                @"SELECT u.UrunAdi AS [Ürün], f.EskiFiyat AS [Eski Fiyat], f.YeniFiyat AS [Yeni Fiyat], f.Tarih
                  FROM FiyatGecmisi f
                  LEFT JOIN Urunler u ON u.UrunID = f.UrunID
                  ORDER BY f.KayitID DESC");
        }

        // TRIGGER 2: trg_Musteriler_Silinen
        private void btnSilinen_Click(object sender, EventArgs e)
        {
            Goster(btnSilinen,
                @"SELECT MusteriID AS [Müşteri ID], Ad, Soyad, Telefon, Plaka, SilinmeTarihi AS [Silinme Tarihi]
                  FROM SilinenMusteriler
                  ORDER BY KayitID DESC");
        }

        // TRIGGER 3: trg_Personel_MaasDegisimi
        private void btnMaas_Click(object sender, EventArgs e)
        {
            Goster(btnMaas,
                @"SELECT p.Ad + ' ' + p.Soyad AS [Personel], m.EskiMaas AS [Eski Maaş], m.YeniMaas AS [Yeni Maaş], m.Tarih
                  FROM MaasGecmisi m
                  LEFT JOIN Personel p ON p.PersonelID = m.PersonelID
                  ORDER BY m.KayitID DESC");
        }

        private void Goster(Button secilen, string sorgu)
        {
            // Seçili buton turuncu olur
            foreach (Button buton in new[] { btnFiyat, btnSilinen, btnMaas })
                buton.BackColor = buton == secilen ? Color.FromArgb(242, 153, 62) : Color.FromArgb(139, 158, 178);

            try
            {
                using (SqlDataAdapter adaptor = new SqlDataAdapter(sorgu, db.Database.Connection.ConnectionString))
                {
                    DataTable tablo = new DataTable();
                    adaptor.Fill(tablo);
                    dataGridView1.DataSource = tablo;
                }
            }
            catch (SqlException ex)
            {
                dataGridView1.DataSource = null;
                // 208 = tablo bulunamadı
                MessageBox.Show(ex.Number == 208
                    ? "Geçmiş tablosu yok. Önce trigger_ve_index.sql dosyasını SSMS'te çalıştır."
                    : ex.Message);
            }
        }

        private void TarihleriDuzelt(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewColumn sutun in dataGridView1.Columns)
                if (sutun.ValueType == typeof(DateTime))
                    sutun.DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
        }
    }
}
