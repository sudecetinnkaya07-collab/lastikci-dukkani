using System;
using System.Linq;
using System.Windows.Forms;

namespace lastikcidükkani
{
    public partial class stokh : Form
    {
        LastikciDukkaniDBEntities db = new LastikciDukkaniDBEntities();

        public stokh()
        {
            InitializeComponent();
            dataGridView1.DataBindingComplete += Tema.BasliklariDuzelt;
        }

        private void stokh_Load(object sender, EventArgs e)
        {
            // Ürün listesi: ekranda adı görünür, arkada ID tutulur
            cmbUrun.DisplayMember = "UrunAdi";
            cmbUrun.ValueMember = "UrunID";
            cmbUrun.DataSource = db.sp_Urun_Listele().ToList();
            cmbUrun.SelectedIndex = -1;

            Listele();
        }

        // Trigger stoğu güncelledikten sonra ürünün yeni stoğunu veritabanından okur
        private string YeniStok(int? urunId)
        {
            if (urunId == null) return "";
            int stok = db.Database.SqlQuery<int>("SELECT StokMiktari FROM Urunler WHERE UrunID = @p0", urunId.Value).FirstOrDefault();
            return "\nÜrünün yeni stoğu: " + stok;
        }

        private void Listele()
        {
            var liste = db.sp_StokHareket_Listele().ToList();
            dataGridView1.DataSource = liste;

            // Tip kutusunu tablodaki mevcut değerlerle doldurur
            foreach (var tip in liste.Select(x => x.HareketTipi).Distinct())
            {
                if (!cmbTip.Items.Contains(tip)) cmbTip.Items.Add(tip);
            }
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (cmbUrun.SelectedValue == null || cmbTip.Text.Trim() == "" ||
                !int.TryParse(txtMiktar.Text, out int miktar) || miktar <= 0)
            {
                MessageBox.Show("Ürün, hareket tipi ve miktar gir.");
                return;
            }
            try
            {
                int urunId = (int)cmbUrun.SelectedValue;
                db.sp_StokHareket_Ekle(urunId, cmbTip.Text.Trim(), miktar, txtAciklama.Text);
                MessageBox.Show("Stok hareketi eklendi." + YeniStok(urunId));
                Listele();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.GetBaseException().Message);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtID.Text, out int id))
            {
                MessageBox.Show("Önce listeden bir hareket seç.");
                return;
            }
            try
            {
                // Prosedür sadece açıklamayı değiştirir
                db.sp_StokHareket_Guncelle(id, txtAciklama.Text);
                MessageBox.Show("Açıklama güncellendi.");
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
                MessageBox.Show("Önce listeden bir hareket seç.");
                return;
            }
            try
            {
                db.sp_StokHareket_Sil(id);
                MessageBox.Show("Hareket silindi. (Stok miktarı geri değişmez.)");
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
            cmbUrun.SelectedIndex = -1;
            cmbTip.Text = "";
            txtMiktar.Clear();
            txtTarih.Clear();
            txtAciklama.Clear();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow s = dataGridView1.Rows[e.RowIndex];
            txtID.Text = s.Cells["HareketID"].Value?.ToString();
            cmbUrun.SelectedIndex = cmbUrun.FindStringExact(s.Cells["UrunAdi"].Value?.ToString());
            cmbTip.Text = s.Cells["HareketTipi"].Value?.ToString();
            txtMiktar.Text = s.Cells["Miktar"].Value?.ToString();
            txtTarih.Text = s.Cells["Tarih"].Value?.ToString();
            txtAciklama.Text = s.Cells["Aciklama"].Value?.ToString();
        }
    }
}
