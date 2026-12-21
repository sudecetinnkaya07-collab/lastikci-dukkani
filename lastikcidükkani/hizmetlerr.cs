using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace lastikcidükkani
{
    public partial class hizmetlerr : Form
    {
        public hizmetlerr()
        {
            InitializeComponent();
            Tema.Uygula(this);
            dataGridView1.DataBindingComplete += Tema.BasliklariDuzelt;
        }


        private void Listele()
        {
            dataGridView1.DataSource = Db.Tablo("sp_Hizmet_Listele");
        }

        private void hizmetlerr_Load(object sender, EventArgs e)
        {
            txtID.ReadOnly = true;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.MultiSelect = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Listele();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (txtAd.Text.Trim() == "" || !decimal.TryParse(txtMaas.Text, out decimal fiyat))
            {
                MessageBox.Show("Hizmet adı ve geçerli bir fiyat gir.");
                return;
            }
            Db.Calistir("sp_Hizmet_Ekle", "@HizmetAdi", txtAd.Text, "@Fiyat", fiyat);
            MessageBox.Show("Hizmet eklendi.");
            Listele();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtID.Text, out int id))
            {
                MessageBox.Show("Önce listeden bir hizmet seç.");
                return;
            }
            if (txtAd.Text.Trim() == "" || !decimal.TryParse(txtMaas.Text, out decimal fiyat))
            {
                MessageBox.Show("Hizmet adı ve geçerli bir fiyat gir.");
                return;
            }
            Db.Calistir("sp_Hizmet_Guncelle", "@HizmetID", id, "@HizmetAdi", txtAd.Text, "@Fiyat", fiyat);
            MessageBox.Show("Hizmet güncellendi.");
            Listele();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtID.Text, out int id))
            {
                MessageBox.Show("Önce listeden bir hizmet seç.");
                return;
            }
            try
            {
                Db.Calistir("sp_Hizmet_Sil", "@HizmetID", id);
                MessageBox.Show("Hizmet silindi.");
            }
            catch
            {
                MessageBox.Show("Bu hizmet bir satışta kullanıldığı için silinemez.");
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
            txtMaas.Clear();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow s = dataGridView1.Rows[e.RowIndex];
            txtID.Text = s.Cells["HizmetID"].Value.ToString();
            txtAd.Text = s.Cells["HizmetAdi"].Value.ToString();
            txtMaas.Text = s.Cells["Fiyat"].Value.ToString();
        }
    }
}