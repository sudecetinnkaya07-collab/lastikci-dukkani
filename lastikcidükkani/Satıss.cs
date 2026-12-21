using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace lastikcidükkani
{
    public partial class Satıss : Form
    {

        public Satıss()
        {
            InitializeComponent();
            Tema.Uygula(this);
            dataGridView1.DataBindingComplete += Tema.BasliklariDuzelt;
        }

        private void Listele()
        {
            dataGridView1.DataSource = Db.Tablo("sp_Satis_Listele");
        }

        private void Satis_Load(object sender, EventArgs e)
        {
            Listele();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMusteriID.Text, out int musteriId) ||
                !int.TryParse(txtPersonelID.Text, out int personelId))
            {
                MessageBox.Show("Müşteri ID ve personel ID gir.");
                return;
            }
            try
            {
                Db.Calistir("sp_Satis_Ekle", "@MusteriID", musteriId, "@PersonelID", personelId, "@SatisTarihi", DateTime.Now);
                MessageBox.Show("Satış eklendi.");
                Listele();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.GetBaseException().Message);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtID.Text, out int id) ||
                !int.TryParse(txtMusteriID.Text, out int musteriId) ||
                !int.TryParse(txtPersonelID.Text, out int personelId))
            {
                MessageBox.Show("Listeden bir satış seç, müşteri ve personel ID gir.");
                return;
            }
            try
            {
                Db.Calistir("sp_Satis_Guncelle", "@SatisID", id, "@MusteriID", musteriId, "@PersonelID", personelId, "@SatisTarihi", DateTime.Parse(txtTarih.Text));
                MessageBox.Show("Satış güncellendi.");
                Listele();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.GetBaseException().Message);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtID.Text, out int id))
            {
                MessageBox.Show("Önce listeden bir satış seç.");
                return;
            }
            try
            {
                Db.Calistir("sp_Satis_Sil", "@SatisID", id);
                MessageBox.Show("Satış silindi.");
                Listele();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.GetBaseException().Message);
            }
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            Listele();
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            txtID.Clear();
            txtMusteriID.Clear();
            txtPersonelID.Clear();
            txtTarih.Clear();
            txtTutar.Clear();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow s = dataGridView1.Rows[e.RowIndex];
            txtID.Text = s.Cells["SatisID"].Value?.ToString();
            txtMusteriID.Text = s.Cells["MusteriID"].Value?.ToString();
            txtPersonelID.Text = s.Cells["PersonelID"].Value?.ToString();
            txtTarih.Text = s.Cells["SatisTarihi"].Value?.ToString();
            txtTutar.Text = s.Cells["ToplamTutar"].Value?.ToString();
        }
    }

}