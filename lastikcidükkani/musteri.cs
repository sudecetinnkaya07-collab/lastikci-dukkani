using System;
using System.Data;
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
            Tema.Uygula(this);
            dataGridView1.DataBindingComplete += Tema.BasliklariDuzelt;
        }


        // Listeyi getirir; arama kutusu doluysa ad, soyad, telefon ve plakaya göre süzer
        private void Listele()
        {
            DataTable liste = Db.Tablo("sp_Musteri_Listele");
            dataGridView1.DataSource = Db.Filtrele(liste, txtAra.Text, "Ad", "Soyad", "Telefon", "Plaka");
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
            Db.Calistir("sp_Musteri_Ekle",
                "@Ad", txtAd.Text,
                "@Soyad", txtSoyad.Text,
                "@Telefon", txtTelefon.Text,
                "@Plaka", txtPlaka.Text,
                "@Adres", txtAdres.Text);
            MessageBox.Show("Müşteri eklendi.");
            Listele();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            Db.Calistir("sp_Musteri_Guncelle",
                "@MusteriID", int.Parse(txtID.Text),
                "@Ad", txtAd.Text,
                "@Soyad", txtSoyad.Text,
                "@Telefon", txtTelefon.Text,
                "@Plaka", txtPlaka.Text,
                "@Adres", txtAdres.Text);
            MessageBox.Show("Müşteri güncellendi.");
            Listele();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            try
            {
                Db.Calistir("sp_Musteri_Sil", "@MusteriID", int.Parse(txtID.Text));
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