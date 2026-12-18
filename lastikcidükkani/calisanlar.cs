using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace lastikcidükkani
{
    public partial class calisanlar : Form
    {
        public calisanlar()
        {
            InitializeComponent();
            dataGridView1.DataBindingComplete += Tema.BasliklariDuzelt;
        }

        LastikciDukkaniDBEntities db = new LastikciDukkaniDBEntities();

        // Listeyi getirir; arama kutusu doluysa ad, soyad ve göreve göre süzer
        private void Listele()
        {
            var liste = db.sp_Personel_Listele().ToList();
            string aranan = txtAra.Text.Trim().ToLower(new CultureInfo("tr-TR"));
            if (aranan != "")
            {
                liste = liste.Where(x =>
                    Icerir(x.Ad, aranan) ||
                    Icerir(x.Soyad, aranan) ||
                    Icerir(x.Gorev, aranan)).ToList();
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

        private void calisanlar_Load(object sender, EventArgs e)
        {
            Listele();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            db.sp_Personel_Ekle(
                txtAd.Text,
                txtSoyad.Text,
                txtGorev.Text,
                decimal.Parse(txtMaas.Text),
                dtpIseGiris.Value.Date);
            MessageBox.Show("Personel eklendi.");
            Listele();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            db.sp_Personel_Guncelle(
                int.Parse(txtID.Text),
                txtAd.Text,
                txtSoyad.Text,
                txtGorev.Text,
                decimal.Parse(txtMaas.Text),
                dtpIseGiris.Value.Date);
            MessageBox.Show("Personel güncellendi.");
            Listele();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtID.Text, out int id))
            {
                MessageBox.Show("Önce listeden bir personel seç.");
                return;
            }
            try
            {
                db.sp_Personel_Sil(id);
                bool halaVar = db.sp_Personel_Listele().Any(x => x.PersonelID == id);
                Listele();

                if (halaVar)
                {
                    MessageBox.Show("Personel silinemedi.");
                }
                else
                {
                    btnTemizle_Click(sender, e);
                    MessageBox.Show("Personel silindi.");
                }
            }
            catch (Exception ex)
            {
                var sql = ex.GetBaseException() as System.Data.SqlClient.SqlException;
                MessageBox.Show(sql != null && sql.Number == 547
                    ? "Bu personelin satış kaydı var, silinemez."
                    : ex.GetBaseException().Message);
            }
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
            txtGorev.Clear();
            txtMaas.Clear();
            dtpIseGiris.Value = DateTime.Today;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow s = dataGridView1.Rows[e.RowIndex];
            txtID.Text = s.Cells["PersonelID"].Value.ToString();
            txtAd.Text = s.Cells["Ad"].Value.ToString();
            txtSoyad.Text = s.Cells["Soyad"].Value.ToString();
            txtGorev.Text = s.Cells["Gorev"].Value.ToString();
            txtMaas.Text = s.Cells["Maas"].Value.ToString();
            dtpIseGiris.Value = Convert.ToDateTime(s.Cells["IseGirisTarihi"].Value);
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow s = dataGridView1.Rows[e.RowIndex];
            txtID.Text = s.Cells["PersonelID"].Value.ToString();
            txtAd.Text = s.Cells["Ad"].Value.ToString();
            txtSoyad.Text = s.Cells["Soyad"].Value.ToString();
            txtGorev.Text = s.Cells["Gorev"].Value.ToString();
            txtMaas.Text = s.Cells["Maas"].Value.ToString();
            dtpIseGiris.Value = Convert.ToDateTime(s.Cells["IseGirisTarihi"].Value);
        }

        private void btnZam_Click(object sender, EventArgs e)
        {
            db.sp_Personel_ZamYap();
            MessageBox.Show("Tüm personele %10 zam yapıldı.");
            Listele();
        }
    }
}