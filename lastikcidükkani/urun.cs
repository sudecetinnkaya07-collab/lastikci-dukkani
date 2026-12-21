using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;

namespace lastikcidükkani
{
    public partial class urun : Form
    {

        public urun()
        {
            InitializeComponent();
            Tema.Uygula(this);
            dataGridView1.DataBindingComplete += Tema.BasliklariDuzelt;
        }

        private void urun_Load(object sender, EventArgs e)
        {
            KutulariDoldur();
            Listele();
        }

        // Kategori ve tedarikçi listeleri: ekranda ad görünür, arkada ID tutulur
        private void KutulariDoldur()
        {
            cmbKategori.DisplayMember = "KategoriAdi";
            cmbKategori.ValueMember = "KategoriID";
            cmbKategori.DataSource = Db.Tablo("sp_Kategori_Listele");
            cmbKategori.SelectedIndex = -1;

            cmbTedarikci.DisplayMember = "FirmaAdi";
            cmbTedarikci.ValueMember = "TedarikciID";
            cmbTedarikci.DataSource = Db.Tablo("sp_Tedarikci_Listele");
            cmbTedarikci.SelectedIndex = -1;
        }

        private void Listele()
        {
            dataGridView1.DataSource = Db.Tablo("sp_Urun_Listele");
        }

        // Ekle ve Güncelle için ortak kontrol
        private bool BilgileriOku(out decimal alis, out decimal satis, out int kritik)
        {
            alis = 0;
            satis = 0;
            kritik = 0;

            if (txtUrunAdi.Text.Trim() == "" || txtMarka.Text.Trim() == "" ||
                cmbKategori.SelectedValue == null || cmbTedarikci.SelectedValue == null)
            {
                MessageBox.Show("Ürün adı, marka, kategori ve tedarikçi gir.");
                return false;
            }
            if (!decimal.TryParse(txtAlis.Text, out alis) || !decimal.TryParse(txtSatis.Text, out satis) ||
                !int.TryParse(txtKritik.Text, out kritik) || alis < 0 || satis < 0 || kritik < 0)
            {
                MessageBox.Show("Alış fiyatı, satış fiyatı ve kritik stok için geçerli sayı gir.");
                return false;
            }
            return true;
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!BilgileriOku(out decimal alis, out decimal satis, out int kritik)) return;
            if (!int.TryParse(txtStok.Text, out int stok) || stok < 0)
            {
                MessageBox.Show("Stok miktarı için geçerli sayı gir.");
                return;
            }
            try
            {
                Db.Calistir("sp_Urun_Ekle",
                    "@UrunAdi", txtUrunAdi.Text.Trim(), "@Marka", txtMarka.Text.Trim(), "@Ebat", txtEbat.Text.Trim(),
                    "@KategoriID", (int)cmbKategori.SelectedValue, "@TedarikciID", (int)cmbTedarikci.SelectedValue,
                    "@AlisFiyati", alis, "@SatisFiyati", satis, "@StokMiktari", stok, "@KritikStok", kritik);
                MessageBox.Show("Ürün eklendi.");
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
                MessageBox.Show("Önce listeden bir ürün seç.");
                return;
            }
            if (!BilgileriOku(out decimal alis, out decimal satis, out int kritik)) return;
            try
            {
                // Stok miktarı burada değişmez, Stok Hareketleri ekranından yönetilir
                Db.Calistir("sp_Urun_Guncelle",
                    "@UrunID", id, "@UrunAdi", txtUrunAdi.Text.Trim(), "@Marka", txtMarka.Text.Trim(), "@Ebat", txtEbat.Text.Trim(),
                    "@KategoriID", (int)cmbKategori.SelectedValue, "@TedarikciID", (int)cmbTedarikci.SelectedValue,
                    "@AlisFiyati", alis, "@SatisFiyati", satis, "@KritikStok", kritik, "@Aktif", chkAktif.Checked);
                MessageBox.Show("Ürün güncellendi.");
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
                MessageBox.Show("Önce listeden bir ürün seç.");
                return;
            }
            try
            {
                Db.Calistir("sp_Urun_Sil", "@UrunID", id);
                DataTable liste = Db.Tablo("sp_Urun_Listele");
                dataGridView1.DataSource = liste;

                DataRow kalan = liste.AsEnumerable().FirstOrDefault(x => x.Field<int>("UrunID") == id);
                if (kalan == null)
                {
                    Temizle();
                    MessageBox.Show("Ürün silindi.");
                }
                else if (!kalan.Field<bool>("Aktif"))
                {
                    Temizle();
                    MessageBox.Show("Ürün pasife alındı.");
                }
                else
                {
                    MessageBox.Show("Ürün silinemedi.");
                }
            }
            catch (Exception ex)
            {
                var sql = ex.GetBaseException() as SqlException;
                MessageBox.Show(sql != null && sql.Number == 547
                    ? "Bu ürünün satış veya stok kaydı var, silinemez. Aktif işaretini kaldırıp Güncelle'ye bas."
                    : ex.GetBaseException().Message);
            }
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            KutulariDoldur();
            Temizle();
            Listele();
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void Temizle()
        {
            txtID.Clear();
            txtUrunAdi.Clear();
            txtMarka.Clear();
            txtEbat.Clear();
            cmbKategori.SelectedIndex = -1;
            cmbTedarikci.SelectedIndex = -1;
            txtAlis.Clear();
            txtSatis.Clear();
            txtStok.Clear();
            txtStok.ReadOnly = false;
            txtKritik.Clear();
            chkAktif.Checked = true;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow s = dataGridView1.Rows[e.RowIndex];
            txtID.Text = s.Cells["UrunID"].Value?.ToString();
            txtUrunAdi.Text = s.Cells["UrunAdi"].Value?.ToString();
            txtMarka.Text = s.Cells["Marka"].Value?.ToString();
            txtEbat.Text = s.Cells["Ebat"].Value?.ToString();
            cmbKategori.SelectedIndex = cmbKategori.FindStringExact(s.Cells["KategoriAdi"].Value?.ToString());
            cmbTedarikci.SelectedIndex = cmbTedarikci.FindStringExact(s.Cells["Tedarikci"].Value?.ToString());
            txtAlis.Text = s.Cells["AlisFiyati"].Value?.ToString();
            txtSatis.Text = s.Cells["SatisFiyati"].Value?.ToString();
            txtStok.Text = s.Cells["StokMiktari"].Value?.ToString();
            txtStok.ReadOnly = true;
            txtKritik.Text = s.Cells["KritikStok"].Value?.ToString();
            chkAktif.Checked = Convert.ToBoolean(s.Cells["Aktif"].Value);
        }
    }
}
