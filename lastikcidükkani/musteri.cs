using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace lastikcidükkani
{
    public partial class musteri : Form
    {
        public musteri()
        {
            InitializeComponent();
            dataGridView1.DataBindingComplete += Tema.BasliklariDuzelt;
        }

        LastikciDukkaniDBEntities db = new LastikciDukkaniDBEntities();

        // Listeyi getirir; arama kutusu doluysa ad, soyad, telefon ve plakaya göre süzer
        private void Listele()
        {
            var liste = db.sp_Musteri_Listele().ToList();
            string aranan = txtAra.Text.Trim().ToLower(new CultureInfo("tr-TR"));
            if (aranan != "")
            {
                liste = liste.Where(x =>
                    Icerir(x.Ad, aranan) ||
                    Icerir(x.Soyad, aranan) ||
                    Icerir(x.Telefon, aranan) ||
                    Icerir(x.Plaka, aranan)).ToList();
            }
            dataGridView1.DataSource = liste;
        }

        // Büyük/küçük harf fark etmez (Türkçe İ/ı dahil)
        private bool Icerir(string metin, string aranan)
        {
            return metin != null && metin.ToLower(new CultureInfo("tr-TR")).Contains(aranan);
        }

        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            Listele();
        }

        private void musteri_Load(object sender, EventArgs e)
        {
            Listele();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            db.sp_Musteri_Ekle(
                txtAd.Text,
                txtSoyad.Text,
                txtTelefon.Text,
                txtPlaka.Text,
                txtAdres.Text);
            MessageBox.Show("Müşteri eklendi.");
            Listele();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            db.sp_Musteri_Guncelle(
                int.Parse(txtID.Text),
                txtAd.Text,
                txtSoyad.Text,
                txtTelefon.Text,
                txtPlaka.Text,
                txtAdres.Text);
            MessageBox.Show("Müşteri güncellendi.");
            Listele();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            try
            {
                db.sp_Musteri_Sil(int.Parse(txtID.Text));
                MessageBox.Show("Müşteri silindi.");
            }
            catch
            {
                MessageBox.Show("Bu müşterinin satışı olduğu için silinemez.");
            }
            Listele();
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            Listele();
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            txtID.Clear();
            txtAd.Clear();
            txtSoyad.Clear();
            txtTelefon.Clear();
            txtPlaka.Clear();
            txtAdres.Clear();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow s = dataGridView1.Rows[e.RowIndex];
            txtID.Text = s.Cells["MusteriID"].Value.ToString();
            txtAd.Text = s.Cells["Ad"].Value.ToString();
            txtSoyad.Text = s.Cells["Soyad"].Value.ToString();
            txtTelefon.Text = s.Cells["Telefon"].Value.ToString();
            txtPlaka.Text = s.Cells["Plaka"].Value?.ToString();
            txtAdres.Text = s.Cells["Adres"].Value?.ToString();
        }
    }
}