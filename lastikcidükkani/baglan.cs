using System;
using System.Threading;
using System.Windows.Forms;

namespace lastikcidükkani
{
    // Açılış ekranı: BAĞLAN'a basınca veritabanı bağlantısı denenir, başarılıysa ana menü açılır
    public partial class baglan : Form
    {
        public baglan()
        {
            InitializeComponent();
            Tema.Uygula(this);
        }

        private void btnBaglan_Click(object sender, EventArgs e)
        {
            try
            {
                if (Db.BaglantiAcik())
                {
                    MessageBox.Show("1 saniye sonra ana menüye yönlendirileceksiniz.", "Bağlantı AÇIK",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Thread.Sleep(1000);

                    Form1 anaForm = new Form1();
                    anaForm.FormClosed += (s, a) => Application.Exit();
                    anaForm.Show();
                    Hide();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata = " + ex.GetBaseException().Message, "Bağlantı HATASI",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
