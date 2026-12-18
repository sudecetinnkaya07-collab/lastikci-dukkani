using System;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;

namespace lastikcidükkani
{
    public partial class tedarikci : Form
    {
        LastikciDukkaniDBEntities db = new LastikciDukkaniDBEntities();

        public tedarikci()
        {
            InitializeComponent();
            dataGridView1.DataBindingComplete += Tema.BasliklariDuzelt;
        }

        private void tedarikci_Load(object sender, EventArgs e)
        {
            Listele();
        }

        private void Listele()
        {
            dataGridView1.DataSource = db.sp_Tedarikci_Listele().ToList();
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
                db.sp_Tedarikci_Ekle(txtFirmaAdi.Text.Trim(), txtTelefon.Text.Trim(), txtSehir.Text.Trim());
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
                db.sp_Tedarikci_Guncelle(id, txtFirmaAdi.Text.Trim(), txtTelefon.Text.Trim(), txtSehir.Text.Trim());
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
                db.sp_Tedarikci_Sil(id);
                var liste = db.sp_Tedarikci_Listele().ToList();
                dataGridView1.DataSource = liste;

                if (liste.Any(x => x.TedarikciID == id))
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
