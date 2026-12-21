using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;

namespace lastikcidükkani
{
    public partial class tedarikci : Form
    {

        public tedarikci()
        {
            InitializeComponent();
            Tema.Uygula(this);
            dataGridView1.DataBindingComplete += Tema.BasliklariDuzelt;
        }

        private void tedarikci_Load(object sender, EventArgs e)
        {
            Listele();
        }

        private void Listele()
        {
            dataGridView1.DataSource = Db.Tablo("sp_Tedarikci_Listele");
        }

        private bool AlanlarDolu()
        {
            if (txtFirmaAdi.Text.Trim() == "" || txtTelefon.Text.Trim() == "" || txtSehir.Text.Trim() == "")
            {
                MessageBox.Show("Firma adı, telefon ve şehir gir.");
                return false;
            }
            return true;
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!AlanlarDolu()) return;
            try
            {
                Db.Calistir("sp_Tedarikci_Ekle", "@FirmaAdi", txtFirmaAdi.Text.Trim(), "@Telefon", txtTelefon.Text.Trim(), "@Sehir", txtSehir.Text.Trim());
                MessageBox.Show("Tedarikçi eklendi.");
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
                MessageBox.Show("Önce listeden bir tedarikçi seç.");
                return;
            }
            if (!AlanlarDolu()) return;
            try
            {
                Db.Calistir("sp_Tedarikci_Guncelle", "@TedarikciID", id, "@FirmaAdi", txtFirmaAdi.Text.Trim(), "@Telefon", txtTelefon.Text.Trim(), "@Sehir", txtSehir.Text.Trim());
                MessageBox.Show("Tedarikçi güncellendi.");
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
                MessageBox.Show("Önce listeden bir tedarikçi seç.");
                return;
            }
            try
            {
                Db.Calistir("sp_Tedarikci_Sil", "@TedarikciID", id);
                DataTable liste = Db.Tablo("sp_Tedarikci_Listele");
                dataGridView1.DataSource = liste;

                if (liste.AsEnumerable().Any(x => x.Field<int>("TedarikciID") == id))
                {
                    MessageBox.Show("Tedarikçi silinemedi.");
                }
                else
                {
                    Temizle();
                    MessageBox.Show("Tedarikçi silindi.");
                }
            }
            catch (Exception ex)
            {
                var sql = ex.GetBaseException() as SqlException;
                MessageBox.Show(sql != null && sql.Number == 547
                    ? "Bu tedarikçiye bağlı ürün var, silinemez."
                    : ex.GetBaseException().Message);
            }
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            Listele();
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void Temizle()
        {
            txtID.Clear();
            txtFirmaAdi.Clear();
            txtTelefon.Clear();
            txtSehir.Clear();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow s = dataGridView1.Rows[e.RowIndex];
            txtID.Text = s.Cells["TedarikciID"].Value?.ToString();
            txtFirmaAdi.Text = s.Cells["FirmaAdi"].Value?.ToString();
            txtTelefon.Text = s.Cells["Telefon"].Value?.ToString();
            txtSehir.Text = s.Cells["Sehir"].Value?.ToString();
        }
    }
}
