using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace lastikcidükkani
{
    public partial class satisdet : Form
    {

        public satisdet()
        {
            InitializeComponent();
            Tema.Uygula(this);
            dataGridView1.DataBindingComplete += Tema.BasliklariDuzelt;
        }

        private void Listele()
        {
            dataGridView1.DataSource = Db.Tablo("sp_SatisDetay_Listele");
        }

        // Boş kutu null olur
        private int? SayiYaDaBos(TextBox kutu)
        {
            return int.TryParse(kutu.Text, out int sayi) ? sayi : (int?)null;
        }

        // Trigger stoğu güncelledikten sonra ürünün yeni stoğunu veritabanından okur
        private string YeniStok(int? urunId)
        {
            if (urunId == null) return "";
            int stok = Convert.ToInt32(Db.Deger("SELECT StokMiktari FROM Urunler WHERE UrunID = @UrunID", "@UrunID", urunId.Value));
            return "\nÜrünün yeni stoğu: " + stok;
        }

        private void satisdet_Load(object sender, EventArgs e)
        {
            Listele();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtSatisID.Text, out int satisId) ||
                !int.TryParse(txtAdet.Text, out int adet) ||
                !decimal.TryParse(txtFiyat.Text, out decimal fiyat) ||
                (SayiYaDaBos(txtUrunID) == null && SayiYaDaBos(txtHizmetID) == null))
            {
                MessageBox.Show("Satış ID, adet, birim fiyat ve ürün ID ya da hizmet ID gir.");
                return;
            }
            try
            {
                Db.Calistir("sp_SatisDetay_Ekle", "@SatisID", satisId, "@Adet", adet, "@UrunID", SayiYaDaBos(txtUrunID), "@HizmetID", SayiYaDaBos(txtHizmetID), "@BirimFiyat", fiyat);
                MessageBox.Show("Satış detayı eklendi." + YeniStok(SayiYaDaBos(txtUrunID)));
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
                MessageBox.Show("Önce listeden bir kayıt seç.");
                return;
            }
            if (!decimal.TryParse(txtFiyat.Text, out decimal fiyat))
            {
                MessageBox.Show("Geçerli bir birim fiyat gir.");
                return;
            }
            try
            {
                Db.Calistir("sp_SatisDetay_Guncelle", "@DetayID", id, "@BirimFiyat", fiyat);
                MessageBox.Show("Birim fiyat güncellendi.");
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
                MessageBox.Show("Önce listeden bir kayıt seç.");
                return;
            }
            int? urunId = SayiYaDaBos(txtUrunID);
            try
            {
                Db.Calistir("sp_SatisDetay_Sil", "@DetayID", id);
                MessageBox.Show("Satış detayı silindi." + YeniStok(urunId));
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
            txtSatisID.Clear();
            txtUrunID.Clear();
            txtHizmetID.Clear();
            txtAdet.Clear();
            txtFiyat.Clear();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow s = dataGridView1.Rows[e.RowIndex];
            txtID.Text = s.Cells["DetayID"].Value?.ToString();
            txtSatisID.Text = s.Cells["SatisID"].Value?.ToString();
            // Liste ürün/hizmet ID'sini döndürmediği için tablodan okunur
            int detayId = Convert.ToInt32(s.Cells["DetayID"].Value);
            DataTable detay = Db.Tablo("SELECT UrunID, HizmetID FROM SatisDetaylari WHERE DetayID = @DetayID", "@DetayID", detayId);
            txtUrunID.Text = detay.Rows.Count > 0 ? detay.Rows[0]["UrunID"].ToString() : "";
            txtHizmetID.Text = detay.Rows.Count > 0 ? detay.Rows[0]["HizmetID"].ToString() : "";
            txtAdet.Text = s.Cells["Adet"].Value?.ToString();
            txtFiyat.Text = s.Cells["BirimFiyat"].Value?.ToString();
        }
    }
}