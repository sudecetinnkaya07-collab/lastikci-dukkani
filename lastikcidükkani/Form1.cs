using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lastikcidükkani
{
    public partial class Form1 : Form
    {
        LastikciDukkaniDBEntities db = new LastikciDukkaniDBEntities();

        public Form1()
        {
            InitializeComponent();
        }
        
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            //MÜSTERİ TABLOSU AÇILIR
            musteri musteriForm = new musteri();
            musteriForm.Show();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //ÇALIŞANLAR TABLOSU AÇILIR
            calisanlar calisanlarForm = new calisanlar();
            calisanlarForm.Show();


        }

        private void button3_Click(object sender, EventArgs e)
        {
            //HİZMETLER TABLOSU AÇILIR
            hizmetlerr hizmetlerForm = new hizmetlerr();
            hizmetlerForm.Show();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            
            kategori kategorilerForm = new kategori();
            kategorilerForm.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            //satışlar tablosu açılır
            satisdet satislarForm = new satisdet();
            satislarForm.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            //SATIŞALAR AÇILIR
            Satıss satisForm = new Satıss();
            satisForm.Show();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            //STOK HAREKETLERİ AÇILIR
            stokh stokForm = new stokh();
            stokForm.Show();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            //ÜRÜNLER AÇILIR
            urun urunForm = new urun();
            urunForm.Show();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            //TEDARİKÇİLER AÇILIR
            tedarikci tedarikciForm = new tedarikci();
            tedarikciForm.Show();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            //GEÇMİŞ KAYITLARI AÇILIR
            gecmis gecmisForm = new gecmis();
            gecmisForm.Show();
        }
    }
}
