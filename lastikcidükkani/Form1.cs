using System;
using System.Data;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace lastikcidükkani
{
    // Ana ekran: solda menü, üstte özet kutuları, altta son satışlar ve kritik stok tabloları.
    public partial class Form1 : Form
    {
        private Label lblSaat;
        private Label lblUrunSayisi, lblKritikSayisi, lblStokAdedi, lblMusteriSayisi, lblCiro;
        private DataGridView dgvSatislar, dgvKritik;
        private Label lblBaglanti;
        private Button btnBuyut;
        private Label lblBugun, lblBuAy, lblBuYil, lblEnIyi, altBugun, altBuAy, altBuYil, altEnIyi, altKritik;
        private Grafik grAylik, grUrun, grMusteri;

        [DllImport("user32.dll")] private static extern bool ReleaseCapture();
        [DllImport("user32.dll")] private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);
        private Timer saat;
        private DateTime sonYenileme = DateTime.MinValue;

        public Form1()
        {
            InitializeComponent();
            // Windows başlık çubuğu yok; küçült / büyüt / kapat düğmeleri uygulamanın içinde
            this.FormBorderStyle = FormBorderStyle.None;
            this.MaximizedBounds = Screen.PrimaryScreen.WorkingArea;
            ArayuzuKur();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            Yenile();
        }

        // ---------- Arayüz ----------

        private void ArayuzuKur()
        {
            this.BackColor = Tema.Zemin;
            this.ForeColor = Tema.Yazi;
            this.Font = new Font("Segoe UI", 10.5F);

            Panel govde = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Zemin, Padding = new Padding(24, 0, 24, 24) };
            Panel yan = YanMenuKur();
            this.Controls.Add(govde);
            this.Controls.Add(yan);
            this.Controls.Add(UstCubukKur());

            // Gövde: üstte grafikler, altta tablolar; sonra özet kutuları, en son başlık
            TableLayoutPanel icerik = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, BackColor = Tema.Zemin };
            icerik.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            icerik.RowStyles.Add(new RowStyle(SizeType.Percent, 52F));
            icerik.RowStyles.Add(new RowStyle(SizeType.Percent, 48F));

            TableLayoutPanel grafikler = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, BackColor = Tema.Zemin, Margin = new Padding(0) };
            grafikler.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            grafikler.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            grafikler.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            grafikler.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            grAylik = new Grafik { Dock = DockStyle.Fill, Renk = Tema.Vurgu, Bicim = "N0" };
            grUrun = new Grafik { Dock = DockStyle.Fill, Yatay = true, Renk = Tema.Mor, Bicim = "N0" };
            grMusteri = new Grafik { Dock = DockStyle.Fill, Yatay = true, Renk = Tema.Turuncu, Bicim = "N0" };
            grafikler.Controls.Add(GrafikKarti("Aylık Satışlar", "Bu yıl, aylara göre ciro (₺)", grAylik), 0, 0);
            grafikler.Controls.Add(GrafikKarti("En Çok Satılan", "Ürün ve hizmetler, satış adedi", grUrun), 1, 0);
            grafikler.Controls.Add(GrafikKarti("En İyi Müşteriler", "Toplam alışveriş tutarı (₺)", grMusteri), 2, 0);

            TableLayoutPanel tablolar = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = Tema.Zemin, Margin = new Padding(0) };
            tablolar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            tablolar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            tablolar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tablolar.Controls.Add(TabloKarti("Son Satışlar", "En yeni 8 satış", out dgvSatislar), 0, 0);
            tablolar.Controls.Add(TabloKarti("Kritik Stoktaki Ürünler", "Stok, kritik seviyenin altına düşenler", out dgvKritik), 1, 0);
            dgvSatislar.DataBindingComplete += Tema.BasliklariDuzelt;
            dgvKritik.DataBindingComplete += Tema.BasliklariDuzelt;
            icerik.Controls.Add(grafikler, 0, 0);
            icerik.Controls.Add(tablolar, 0, 1);

            TableLayoutPanel kutular = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 150,
                ColumnCount = 5,
                RowCount = 1,
                BackColor = Tema.Zemin,
                Padding = new Padding(0, 6, 0, 18)
            };
            for (int i = 0; i < 5; i++) kutular.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            kutular.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            kutular.Controls.Add(OzetKutusu("BUGÜNKÜ CİRO", Tema.Vurgu, out lblBugun, out altBugun), 0, 0);
            kutular.Controls.Add(OzetKutusu("BU AYKİ CİRO", Tema.Mor, out lblBuAy, out altBuAy), 1, 0);
            kutular.Controls.Add(OzetKutusu("BU YILKI CİRO", Tema.Yesil, out lblBuYil, out altBuYil), 2, 0);
            kutular.Controls.Add(OzetKutusu("EN İYİ MÜŞTERİ", Tema.Turuncu, out lblEnIyi, out altEnIyi), 3, 0);
            kutular.Controls.Add(OzetKutusu("KRİTİK STOK", Tema.Kirmizi, out lblKritikSayisi, out altKritik), 4, 0);
            lblEnIyi.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblEnIyi.Location = new Point(16, 56);

            Panel baslik = BaslikKur();

            govde.Controls.Add(icerik);
            govde.Controls.Add(kutular);
            govde.Controls.Add(baslik);

            saat = new Timer { Interval = 1000 };
            saat.Tick += (s, e) => lblSaat.Text = DateTime.Now.ToString("dd.MM.yyyy  •  HH:mm:ss");
            saat.Start();
            lblSaat.Text = DateTime.Now.ToString("dd.MM.yyyy  •  HH:mm:ss");

            // Başka formdan dönünce rakamlar güncellensin
            this.Activated += (s, e) =>
            {
                if ((DateTime.Now - sonYenileme).TotalSeconds > 2) Yenile();
            };
        }

        // İnce üst şerit: sürükleyerek pencereyi taşı, sağda küçült / büyüt / kapat
        private Panel UstCubukKur()
        {
            Panel bar = new Panel { Dock = DockStyle.Top, Height = 38, BackColor = Tema.Yan };
            bar.MouseDown += PencereTasi;
            bar.DoubleClick += (s, e) => BuyutKucult();

            bar.Controls.Add(PencereDugmesi("\uE921", Color.FromArgb(48, 60, 88), () => this.WindowState = FormWindowState.Minimized));
            btnBuyut = PencereDugmesi("\uE922", Color.FromArgb(48, 60, 88), BuyutKucult);
            bar.Controls.Add(btnBuyut);
            bar.Controls.Add(PencereDugmesi("\uE8BB", Tema.Kirmizi, () => Application.Exit()));
            this.Resize += (s, e) => btnBuyut.Text = this.WindowState == FormWindowState.Maximized ? "\uE923" : "\uE922";
            return bar;
        }

        private Button PencereDugmesi(string simge, Color ustundeyken, Action islem)
        {
            Button b = new Button
            {
                Text = simge,
                Font = new Font("Segoe MDL2 Assets", 10F),
                Dock = DockStyle.Right,
                Width = 56,
                FlatStyle = FlatStyle.Flat,
                BackColor = Tema.Yan,
                ForeColor = Tema.Yazi,
                Cursor = Cursors.Hand,
                TabStop = false
            };
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = ustundeyken;
            b.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(ustundeyken, 0.1f);
            b.UseVisualStyleBackColor = false;
            b.Click += (s, e) => islem();
            return b;
        }

        private void BuyutKucult()
        {
            this.WindowState = this.WindowState == FormWindowState.Maximized ? FormWindowState.Normal : FormWindowState.Maximized;
        }

        private void PencereTasi(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            ReleaseCapture();
            SendMessage(this.Handle, 0xA1, 0x2, 0);
        }

        private Panel YanMenuKur()
        {
            Panel yan = new Panel { Dock = DockStyle.Left, Width = 270, BackColor = Tema.Yan };

            // Dock = Top/Bottom olduğu için alttan yukarı eklenir
            Panel cikis = MenuOgesi("\uE7E8", "Çıkış Yap", Tema.Kirmizi, false);
            cikis.Dock = DockStyle.Bottom;
            cikis.Height = 56;
            TiklamaBagla(cikis, () => Application.Exit());
            yan.Controls.Add(cikis);

            // Başlık (null) = grup yazısı, diğerleri menü öğesi
            object[][] menu =
            {
                new object[] { "GENEL" },
                new object[] { "\uE80F", "Ana Sayfa", (Action)(() => Yenile()), true },
                new object[] { "KAYITLAR" },
                new object[] { "\uE716", "Müşteriler", (Action)(() => new musteri().Show()), false },
                new object[] { "\uE77B", "Çalışanlar", (Action)(() => new calisanlar().Show()), false },
                new object[] { "\uE90F", "Hizmetler", (Action)(() => new hizmetlerr().Show()), false },
                new object[] { "\uE8FD", "Kategoriler", (Action)(() => new kategori().Show()), false },
                new object[] { "\uE774", "Tedarikçiler", (Action)(() => new tedarikci().Show()), false },
                new object[] { "STOK VE SATIŞ" },
                new object[] { "\uE719", "Ürünler", (Action)(() => new urun().Show()), false },
                new object[] { "\uE7BF", "Satışlar", (Action)(() => new Satıss().Show()), false },
                new object[] { "\uE8A5", "Satış Detayları", (Action)(() => new satisdet().Show()), false },
                new object[] { "\uE895", "Stok Hareketleri", (Action)(() => new stokh().Show()), false },
                new object[] { "\uE81C", "Geçmiş Kayıtlar", (Action)(() => new gecmis().Show()), false }
            };
            for (int i = menu.Length - 1; i >= 0; i--)
            {
                object[] o = menu[i];
                if (o.Length == 1)
                {
                    Label g = new Label
                    {
                        Text = (string)o[0],
                        Dock = DockStyle.Top,
                        Height = 40,
                        TextAlign = ContentAlignment.BottomLeft,
                        Padding = new Padding(26, 0, 0, 6),
                        Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                        ForeColor = Tema.Soluk,
                        BackColor = Tema.Yan
                    };
                    yan.Controls.Add(g);
                }
                else
                {
                    Panel p = MenuOgesi((string)o[0], (string)o[1], Tema.Yan, (bool)o[3]);
                    p.Dock = DockStyle.Top;
                    TiklamaBagla(p, (Action)o[2]);
                    yan.Controls.Add(p);
                }
            }

            Panel logo = new Panel { Dock = DockStyle.Top, Height = 104, BackColor = Tema.Yan };
            Label l1 = new Label
            {
                Text = "LASTİKÇİ",
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                ForeColor = Tema.Vurgu,
                AutoSize = true,
                Location = new Point(22, 18),
                BackColor = Color.Transparent
            };
            Label l2 = new Label
            {
                Text = "DÜKKAN YÖNETİM PANELİ",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Tema.Soluk,
                AutoSize = true,
                Location = new Point(25, 66),
                BackColor = Color.Transparent
            };
            Panel ayrac = new Panel { Dock = DockStyle.Bottom, Height = 1, BackColor = Tema.Cizgi };
            logo.Controls.Add(l1);
            logo.Controls.Add(l2);
            logo.Controls.Add(ayrac);
            yan.Controls.Add(logo);
            return yan;
        }

        // Soldan renkli şerit, simge ve yazıdan oluşan menü öğesi; üzerine gelince ve seçiliyken renklenir
        private Panel MenuOgesi(string simge, string yazi, Color vurgu, bool secili)
        {
            bool kirmizi = vurgu == Tema.Kirmizi;
            Color zemin = secili ? Color.FromArgb(22, 52, 64) : Tema.Yan;
            Panel p = new Panel { Height = 50, BackColor = zemin, Cursor = Cursors.Hand };
            Panel serit = new Panel { Dock = DockStyle.Left, Width = 4, BackColor = secili ? Tema.Vurgu : zemin, Enabled = false };
            Label ik = new Label
            {
                Text = simge,
                Font = new Font("Segoe MDL2 Assets", 14F),
                ForeColor = kirmizi ? Tema.Kirmizi : (secili ? Tema.Vurgu : Tema.Soluk),
                AutoSize = false,
                Size = new Size(36, 50),
                Location = new Point(24, 0),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };
            Label yz = new Label
            {
                Text = yazi,
                Font = new Font("Segoe UI", 12F, secili ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = kirmizi ? Tema.Kirmizi : (secili ? Color.White : Tema.Yazi),
                AutoSize = false,
                Size = new Size(190, 50),
                Location = new Point(68, 0),
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent
            };
            p.Controls.Add(yz);
            p.Controls.Add(ik);
            p.Controls.Add(serit);

            EventHandler gir = (s, e) =>
            {
                if (secili) return;
                p.BackColor = kirmizi ? Color.FromArgb(52, 30, 40) : Color.FromArgb(30, 44, 70);
                serit.BackColor = kirmizi ? Tema.Kirmizi : Tema.Vurgu;
                yz.ForeColor = Color.White;
                if (!kirmizi) ik.ForeColor = Tema.Vurgu;
            };
            EventHandler cik = (s, e) =>
            {
                if (secili) return;
                if (p.ClientRectangle.Contains(p.PointToClient(Cursor.Position))) return;
                p.BackColor = Tema.Yan;
                serit.BackColor = Tema.Yan;
                yz.ForeColor = kirmizi ? Tema.Kirmizi : Tema.Yazi;
                ik.ForeColor = kirmizi ? Tema.Kirmizi : Tema.Soluk;
            };
            foreach (Control c in new Control[] { p, ik, yz })
            {
                c.MouseEnter += gir;
                c.MouseLeave += cik;
            }
            return p;
        }

        private void TiklamaBagla(Panel p, Action islem)
        {
            foreach (Control c in p.Controls)
                if (c.Enabled) c.Click += (s, e) => islem();
            p.Click += (s, e) => islem();
        }

        private Panel BaslikKur()
        {
            Panel baslik = new Panel { Dock = DockStyle.Top, Height = 104, BackColor = Tema.Zemin };
            Label t = new Label
            {
                Text = "Ana Sayfa",
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(0, 20),
                BackColor = Color.Transparent
            };
            Label a = new Label
            {
                Text = "Stok, satış ve müşteri özeti (tetikleyiciler otomatik kayıt tutar)",
                Font = new Font("Segoe UI", 11F),
                ForeColor = Tema.Soluk,
                AutoSize = true,
                Location = new Point(2, 68),
                BackColor = Color.Transparent
            };
            lblBaglanti = new Label
            {
                Text = "● LastikciDukkaniDB bağlı",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Tema.Vurgu,
                AutoSize = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = Color.Transparent
            };
            lblSaat = new Label
            {
                Font = new Font("Segoe UI", 11F),
                ForeColor = Tema.Soluk,
                AutoSize = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = Color.Transparent
            };
            baslik.MouseDown += PencereTasi;
            t.MouseDown += PencereTasi;
            baslik.Controls.Add(t);
            baslik.Controls.Add(a);
            baslik.Controls.Add(lblBaglanti);
            baslik.Controls.Add(lblSaat);
            // Sağ üst köşeye hizala
            baslik.Resize += (s, e) => SagaHizala(baslik);
            lblSaat.Text = DateTime.Now.ToString("dd.MM.yyyy  •  HH:mm:ss");
            SagaHizala(baslik);
            lblSaat.TextChanged += (s, e) => SagaHizala(baslik);
            return baslik;
        }

        private void SagaHizala(Panel baslik)
        {
            if (lblBaglanti == null || lblSaat == null) return;
            lblBaglanti.Location = new Point(baslik.Width - lblBaglanti.Width, 24);
            lblSaat.Location = new Point(baslik.Width - lblSaat.Width, 54);
        }

        private Panel OzetKutusu(string baslik, Color renk, out Label deger, out Label alt)
        {
            Panel kart = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Kart, Margin = new Padding(0, 0, 14, 0) };
            Panel serit = new Panel { Dock = DockStyle.Left, Width = 5, BackColor = renk };
            Label b = new Label
            {
                Text = baslik,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Tema.Soluk,
                AutoSize = true,
                Location = new Point(18, 14),
                BackColor = Color.Transparent
            };
            deger = new Label
            {
                Text = "-",
                Font = new Font("Segoe UI", 26F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(16, 40),
                BackColor = Color.Transparent
            };
            alt = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 10F),
                ForeColor = Tema.Soluk,
                AutoSize = true,
                Location = new Point(18, 100),
                BackColor = Color.Transparent
            };
            kart.Controls.Add(alt);
            kart.Controls.Add(deger);
            kart.Controls.Add(b);
            kart.Controls.Add(serit);
            return kart;
        }

        private Panel GrafikKarti(string baslik, string altBaslik, Grafik grafik)
        {
            Panel kart = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Kart, Margin = new Padding(0, 0, 14, 14), Padding = new Padding(16, 8, 16, 12) };
            Label b = new Label { Text = baslik, Font = new Font("Segoe UI", 14F, FontStyle.Bold), ForeColor = Color.White, AutoSize = false, Dock = DockStyle.Top, Height = 34, BackColor = Color.Transparent };
            Label a = new Label { Text = altBaslik, Font = new Font("Segoe UI", 10.5F), ForeColor = Tema.Soluk, AutoSize = false, Dock = DockStyle.Top, Height = 28, BackColor = Color.Transparent };
            kart.Controls.Add(grafik);
            kart.Controls.Add(a);
            kart.Controls.Add(b);
            return kart;
        }

        private Panel TabloKarti(string baslik, string altBaslik, out DataGridView tablo)
        {
            Panel kart = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Kart, Margin = new Padding(0, 0, 14, 0), Padding = new Padding(16, 8, 16, 16) };
            Label b = new Label
            {
                Text = baslik,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                Dock = DockStyle.Top,
                Height = 34,
                BackColor = Color.Transparent
            };
            Label a = new Label
            {
                Text = altBaslik,
                Font = new Font("Segoe UI", 10.5F),
                ForeColor = Tema.Soluk,
                AutoSize = false,
                Dock = DockStyle.Top,
                Height = 28,
                BackColor = Color.Transparent
            };
            DataGridView g = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowTemplate = { Height = 34 }
            };
            Tema.TabloBoya(g);
            g.BackgroundColor = Tema.Kart;
            g.DefaultCellStyle.BackColor = Tema.Kart;
            g.ColumnHeadersHeight = 40;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            kart.Controls.Add(g);
            kart.Controls.Add(a);
            kart.Controls.Add(b);
            tablo = g;
            return kart;
        }

        // ---------- Veri ----------

        private void Yenile()
        {
            try
            {
                string tl = "N0";
                DataRow bg = Db.Tablo("SELECT ISNULL(SUM(ToplamTutar),0) AS T, COUNT(*) AS A FROM Satislar WHERE CAST(SatisTarihi AS date) = CAST(GETDATE() AS date)").Rows[0];
                lblBugun.Text = Convert.ToDecimal(bg["T"]).ToString(tl) + " ₺";
                altBugun.Text = bg["A"] + " satış bugün";
                DataRow ay = Db.Tablo("SELECT ISNULL(SUM(ToplamTutar),0) AS T, COUNT(*) AS A FROM Satislar WHERE YEAR(SatisTarihi) = YEAR(GETDATE()) AND MONTH(SatisTarihi) = MONTH(GETDATE())").Rows[0];
                lblBuAy.Text = Convert.ToDecimal(ay["T"]).ToString(tl) + " ₺";
                altBuAy.Text = ay["A"] + " satış bu ay";
                DataRow yil = Db.Tablo("SELECT ISNULL(SUM(ToplamTutar),0) AS T, COUNT(*) AS A FROM Satislar WHERE YEAR(SatisTarihi) = YEAR(GETDATE())").Rows[0];
                lblBuYil.Text = Convert.ToDecimal(yil["T"]).ToString(tl) + " ₺";
                altBuYil.Text = yil["A"] + " satış bu yıl";
                lblKritikSayisi.Text = Db.Deger("SELECT COUNT(*) FROM Urunler WHERE Aktif = 1 AND StokMiktari <= KritikStok").ToString();
                altKritik.Text = "ürün kritik seviyede";

                DataTable musteriler = Db.Tablo(
                    "SELECT TOP 5 m.Ad + N' ' + m.Soyad AS Musteri, SUM(s.ToplamTutar) AS Toplam " +
                    "FROM Satislar AS s INNER JOIN Musteriler AS m ON s.MusteriID = m.MusteriID " +
                    "GROUP BY m.MusteriID, m.Ad, m.Soyad ORDER BY SUM(s.ToplamTutar) DESC");
                if (musteriler.Rows.Count > 0)
                {
                    lblEnIyi.Text = musteriler.Rows[0]["Musteri"].ToString();
                    altEnIyi.Text = "toplam " + Convert.ToDecimal(musteriler.Rows[0]["Toplam"]).ToString(tl) + " ₺";
                }
                else { lblEnIyi.Text = "-"; altEnIyi.Text = "henüz satış yok"; }
                string[] me = new string[musteriler.Rows.Count]; double[] md = new double[musteriler.Rows.Count];
                for (int i = 0; i < me.Length; i++) { me[i] = musteriler.Rows[i]["Musteri"].ToString(); md[i] = Convert.ToDouble(musteriler.Rows[i]["Toplam"]); }
                grMusteri.Veri(me, md);

                DataTable urunler = Db.Tablo(
                    "SELECT TOP 5 COALESCE(u.UrunAdi, h.HizmetAdi) AS Kalem, SUM(d.Adet) AS Adet " +
                    "FROM SatisDetaylari AS d LEFT JOIN Urunler AS u ON d.UrunID = u.UrunID LEFT JOIN Hizmetler AS h ON d.HizmetID = h.HizmetID " +
                    "GROUP BY COALESCE(u.UrunAdi, h.HizmetAdi) ORDER BY SUM(d.Adet) DESC");
                string[] ue = new string[urunler.Rows.Count]; double[] ud = new double[urunler.Rows.Count];
                for (int i = 0; i < ue.Length; i++) { ue[i] = urunler.Rows[i]["Kalem"].ToString(); ud[i] = Convert.ToDouble(urunler.Rows[i]["Adet"]); }
                grUrun.Veri(ue, ud);

                DataTable aylik = Db.Tablo("SELECT MONTH(SatisTarihi) AS Ay, SUM(ToplamTutar) AS T FROM Satislar WHERE YEAR(SatisTarihi) = YEAR(GETDATE()) GROUP BY MONTH(SatisTarihi)");
                double[] ad = new double[12];
                foreach (DataRow r in aylik.Rows) ad[Convert.ToInt32(r["Ay"]) - 1] = Convert.ToDouble(r["T"]);
                grAylik.Aktif = DateTime.Now.Month - 1;
                grAylik.Veri(new[] { "Oca", "Şub", "Mar", "Nis", "May", "Haz", "Tem", "Ağu", "Eyl", "Eki", "Kas", "Ara" }, ad);

                DataTable satislar = Db.Tablo(
                    "SELECT TOP 8 s.SatisTarihi, m.Ad + N' ' + m.Soyad AS Musteri, s.ToplamTutar " +
                    "FROM Satislar AS s INNER JOIN Musteriler AS m ON s.MusteriID = m.MusteriID " +
                    "ORDER BY s.SatisTarihi DESC");
                dgvSatislar.DataSource = satislar;
                if (dgvSatislar.Columns.Contains("SatisTarihi")) dgvSatislar.Columns["SatisTarihi"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                if (dgvSatislar.Columns.Contains("ToplamTutar")) dgvSatislar.Columns["ToplamTutar"].DefaultCellStyle.Format = "N2";

                dgvKritik.DataSource = Db.Tablo(
                    "SELECT UrunAdi, Marka, StokMiktari, KritikStok FROM Urunler " +
                    "WHERE Aktif = 1 AND StokMiktari <= KritikStok ORDER BY StokMiktari");

                dgvSatislar.ClearSelection();
                dgvKritik.ClearSelection();
                lblBaglanti.Text = "● LastikciDukkaniDB bağlı";
                lblBaglanti.ForeColor = Tema.Vurgu;
                sonYenileme = DateTime.Now;
            }
            catch (Exception ex)
            {
                lblBaglanti.Text = "● Bağlantı hatası";
                lblBaglanti.ForeColor = Tema.Kirmizi;
                MessageBox.Show("Ana sayfa verileri okunamadı: " + ex.GetBaseException().Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            SagaHizala((Panel)lblBaglanti.Parent);
        }
    }
}
