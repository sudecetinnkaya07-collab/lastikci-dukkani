using System;
using System.Data;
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
            Tema.Uygula(this);
            dataGridView1.DataBindingComplete += Tema.BasliklariDuzelt;
        }


        // Listeyi getirir; arama kutusu doluysa ad, soyad ve göreve göre süzer
        private void Listele()
        {
            DataTable liste = Db.Tablo("sp_Personel_Listele");
            dataGridView1.DataSource = Db.Filtrele(liste, txtAra.Text, "Ad", "Soyad", "Gorev");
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
            Db.Calistir("sp_Personel_Ekle",
                "@Ad", txtAd.Text,
                "@Soyad", txtSoyad.Text,
                "@Gorev", txtGorev.Text,
                "@Maas", decimal.Parse(txtMaas.Text),
                "@IseGirisTarihi", dtpIseGiris.Value.Date);
            MessageBox.Show("Personel eklendi.");
            Listele();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            Db.Calistir("sp_Personel_Guncelle",
                "@PersonelID", int.Parse(txtID.Text),
                "@Ad", txtAd.Text,
                "@Soyad", txtSoyad.Text,
                "@Gorev", txtGorev.Text,
                "@Maas", decimal.Parse(txtMaas.Text),
                "@IseGirisTarihi", dtpIseGiris.Value.Date);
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
                Db.Calistir("sp_Personel_Sil", "@PersonelID", id);
                bool halaVar = Db.Tablo("sp_Personel_Listele").AsEnumerable().Any(x => x.Field<int>("PersonelID") == id);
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
            Db.Calistir("sp_Personel_ZamYap");
            MessageBox.Show("Tüm personele %10 zam yapıldı.");
            Listele();
        }
    }
}