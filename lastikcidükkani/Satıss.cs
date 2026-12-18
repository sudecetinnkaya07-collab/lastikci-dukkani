using System;
using System.Linq;
using System.Windows.Forms;

namespace lastikcidükkani
{
    public partial class Satıss : Form
    {
        LastikciDukkaniDBEntities db = new LastikciDukkaniDBEntities();

        public Satıss()
        {
            InitializeComponent();
            dataGridView1.DataBindingComplete += Tema.BasliklariDuzelt;
        }

        private void Listele()
        {
            dataGridView1.DataSource = db.Database
                .SqlQuery<SatisSatiri>("EXEC sp_Satis_Listele")
                .ToList();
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
                db.sp_Satis_Ekle(musteriId, personelId, DateTime.Now);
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
                db.sp_Satis_Guncelle(id, musteriId, personelId, DateTime.Parse(txtTarih.Text));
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
                db.sp_Satis_Sil(id);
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

    // Prosedürden gelen bir satır
    public class SatisSatiri
    {
        public int SatisID { get; set; }
        public int MusteriID { get; set; }
        public int PersonelID { get; set; }
        public DateTime SatisTarihi { get; set; }
        public string Musteri { get; set; }
        public string Personel { get; set; }
        public decimal? ToplamTutar { get; set; }
    }
}