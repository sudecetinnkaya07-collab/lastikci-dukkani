using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace lastikcidükkani
{
    public partial class kategori : Form
    {

        public kategori()
        {
            InitializeComponent();
            Tema.Uygula(this);
            dataGridView1.DataBindingComplete += Tema.BasliklariDuzelt;
        }

        private void Listele()
        {
            dataGridView1.DataSource = Db.Tablo("sp_Kategori_Listele");
        }

        private void kategori_Load(object sender, EventArgs e)
        {
            Listele();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (txtAd.Text.Trim() == "")
            {
                MessageBox.Show("Kategori adı gir.");
                return;
            }
            Db.Calistir("sp_Kategori_Ekle", "@KategoriAdi", txtAd.Text);
            MessageBox.Show("Kategori eklendi.");
            Listele();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtID.Text, out int id) || txtAd.Text.Trim() == "")
            {
                MessageBox.Show("Listeden bir kategori seç ve adını gir.");
                return;
            }
            Db.Calistir("sp_Kategori_Guncelle", "@KategoriID", id, "@KategoriAdi", txtAd.Text);
            MessageBox.Show("Kategori güncellendi.");
            Listele();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtID.Text, out int id))
            {
                MessageBox.Show("Önce listeden bir kategori seç.");
                return;
            }
            try
            {
                Db.Calistir("sp_Kategori_Sil", "@KategoriID", id);
                MessageBox.Show("Kategori silindi.");
            }
            catch
            {
                MessageBox.Show("Bu kategoriye bağlı ürün olduğu için silinemez.");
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
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow s = dataGridView1.Rows[e.RowIndex];
            txtID.Text = s.Cells["KategoriID"].Value.ToString();
            txtAd.Text = s.Cells["KategoriAdi"].Value.ToString();
        }
    }
}