using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace lastikcidükkani
{
    // Tüm formların koyu teması burada. Her form kurucusunda Tema.Uygula(this) çağırır,
    // butonlar, kutular ve tablolar çalışma anında boyanır. Sütunların kod içindeki adları değişmez.
    public static class Tema
    {
        public static readonly Color Zemin = Color.FromArgb(28, 34, 51);
        public static readonly Color Yan = Color.FromArgb(19, 24, 38);
        public static readonly Color Kart = Color.FromArgb(36, 43, 64);
        public static readonly Color Girdi = Color.FromArgb(26, 32, 49);
        public static readonly Color Cizgi = Color.FromArgb(55, 65, 90);
        public static readonly Color Yazi = Color.FromArgb(232, 238, 247);
        public static readonly Color Soluk = Color.FromArgb(148, 163, 184);
        public static readonly Color Vurgu = Color.FromArgb(20, 184, 166);
        public static readonly Color Mor = Color.FromArgb(99, 102, 241);
        public static readonly Color Mavi = Color.FromArgb(37, 99, 235);
        public static readonly Color Yesil = Color.FromArgb(16, 185, 129);
        public static readonly Color Kirmizi = Color.FromArgb(220, 53, 53);
        public static readonly Color Turuncu = Color.FromArgb(245, 158, 11);
        public static readonly Color Gri = Color.FromArgb(51, 65, 85);

        private static readonly Dictionary<string, string> Basliklar = new Dictionary<string, string>
        {
            { "MusteriID", "Müşteri ID" }, { "Telefon", "Telefon" }, { "KayitTarihi", "Kayıt Tarihi" },
            { "PersonelID", "Personel ID" }, { "Gorev", "Görev" }, { "Maas", "Maaş" }, { "IseGirisTarihi", "İşe Giriş" },
            { "HizmetID", "Hizmet ID" }, { "HizmetAdi", "Hizmet Adı" },
            { "KategoriID", "Kategori ID" }, { "KategoriAdi", "Kategori" },
            { "DetayID", "Detay ID" }, { "SatisID", "Satış ID" }, { "Tur", "Tür" },
            { "BirimFiyat", "Birim Fiyat" }, { "SatirToplami", "Satır Toplamı" },
            { "SatisTarihi", "Satış Tarihi" }, { "Musteri", "Müşteri" }, { "ToplamTutar", "Toplam Tutar" },
            { "HareketID", "Hareket ID" }, { "UrunAdi", "Ürün Adı" }, { "HareketTipi", "Tip" }, { "Aciklama", "Açıklama" },
            { "TedarikciID", "Tedarikçi ID" }, { "FirmaAdi", "Firma Adı" }, { "Sehir", "Şehir" }, { "Tedarikci", "Tedarikçi" },
            { "UrunID", "Ürün ID" }, { "AlisFiyati", "Alış" }, { "SatisFiyati", "Satış" },
            { "StokMiktari", "Stok" }, { "KritikStok", "Kritik" }
        };

        public static void BasliklariDuzelt(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewColumn sutun in ((DataGridView)sender).Columns)
            {
                if (Basliklar.TryGetValue(sutun.Name, out string baslik)) sutun.HeaderText = baslik;
                if (sutun.Name == "IseGirisTarihi") sutun.DefaultCellStyle.Format = "dd.MM.yyyy";
            }
        }

        // Formun tamamını koyu temaya çevirir
        public static void Uygula(Form form)
        {
            form.BackColor = Zemin;
            form.ForeColor = Yazi;
            Boya(form);
        }

        private static void Boya(Control ana)
        {
            foreach (Control c in ana.Controls)
            {
                Buyut(c);
                if (c is Button) ButonBoya((Button)c, ButonRengi(c.Name));
                else if (c is DataGridView) TabloBoya((DataGridView)c);
                else if (c is TextBox)
                {
                    c.BackColor = Girdi;
                    c.ForeColor = Yazi;
                    ((TextBox)c).BorderStyle = BorderStyle.FixedSingle;
                }
                else if (c is ComboBox)
                {
                    ((ComboBox)c).FlatStyle = FlatStyle.Flat;
                    c.BackColor = Girdi;
                    c.ForeColor = Yazi;
                }
                else if (c is NumericUpDown)
                {
                    c.BackColor = Girdi;
                    c.ForeColor = Yazi;
                }
                else if (c is DateTimePicker)
                {
                    DateTimePicker d = (DateTimePicker)c;
                    d.CalendarMonthBackground = Girdi;
                    d.CalendarForeColor = Yazi;
                    d.CalendarTitleBackColor = Kart;
                    d.CalendarTitleForeColor = Yazi;
                    d.CalendarTrailingForeColor = Soluk;
                }
                else if (c is CheckBox)
                {
                    c.BackColor = Color.Transparent;
                    c.ForeColor = Yazi;
                }
                else if (c is Label)
                {
                    c.BackColor = Color.Transparent;
                    c.ForeColor = c.Name == "lblBaslik" ? Vurgu : Yazi;
                }
                else if (c is Panel)
                {
                    if (c.Name == "pnlBaslik")
                    {
                        c.BackColor = Yan;
                        c.Paint += BaslikCizgisi;
                    }
                    else c.BackColor = Kart;
                }
                else if (c is GroupBox)
                {
                    c.BackColor = Kart;
                    c.ForeColor = Yazi;
                }
                Boya(c);
            }
        }

        // Okunaklı olsun diye yazı boyutları 1.5 punto büyütülür (büyük başlıklara dokunulmaz)
        private static void Buyut(Control c)
        {
            if (c is Button || c is DataGridView || c is Panel || c is GroupBox) return;
            if (c.Name == "lblBaslik" || c.Font.Size >= 12F) return;
            c.Font = new Font(c.Font.FontFamily, c.Font.Size + 1.5F, c.Font.Style);
        }

        private static void BaslikCizgisi(object sender, PaintEventArgs e)
        {
            Control p = (Control)sender;
            using (SolidBrush firca = new SolidBrush(Vurgu))
                e.Graphics.FillRectangle(firca, 0, p.Height - 3, p.Width, 3);
        }

        private static Color ButonRengi(string ad)
        {
            string a = (ad ?? "").ToLowerInvariant();
            if (a.Contains("ekle") && !a.Contains("listele")) return Yesil;
            if (a.Contains("kaydet")) return Yesil;
            if (a.Contains("guncelle")) return Mavi;
            if (a.EndsWith("sil")) return Kirmizi;
            if (a.Contains("listele")) return Mor;
            if (a.Contains("temizle")) return Gri;
            if (a.Contains("maas") || a.Contains("fiyat") || a.Contains("silinen")) return Turuncu;
            return Vurgu;
        }

        public static void ButonBoya(Button b, Color renk)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = renk;
            b.ForeColor = Color.White;
            b.UseVisualStyleBackColor = false;
            b.Cursor = Cursors.Hand;
            b.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            b.FlatAppearance.MouseOverBackColor = ControlPaint.Light(renk, 0.25f);
            b.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(renk, 0.1f);
        }

        public static void TabloBoya(DataGridView g)
        {
            g.BackgroundColor = Zemin;
            g.BorderStyle = BorderStyle.None;
            g.GridColor = Cizgi;
            g.EnableHeadersVisualStyles = false;
            g.RowHeadersVisible = false;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

            g.ColumnHeadersDefaultCellStyle.BackColor = Yan;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Vurgu;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Yan;
            g.ColumnHeadersDefaultCellStyle.SelectionForeColor = Vurgu;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 40;
            g.RowTemplate.Height = 34;

            // Tasarımcıdan gelen stil nesnelerine güvenmeden yeni stiller atanır
            DataGridViewCellStyle satir = new DataGridViewCellStyle();
            satir.BackColor = Kart;
            satir.ForeColor = Yazi;
            satir.SelectionBackColor = Color.FromArgb(15, 118, 110);
            satir.SelectionForeColor = Color.White;
            satir.Font = new Font("Segoe UI", 10.5F);
            g.DefaultCellStyle = satir;
            g.RowsDefaultCellStyle = satir.Clone();

            DataGridViewCellStyle cift = satir.Clone();
            cift.BackColor = Color.FromArgb(31, 38, 58);
            g.AlternatingRowsDefaultCellStyle = cift;

            // Fare üstüne gelen satır hafifçe aydınlanır (seçili satır hariç)
            g.CellMouseEnter += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.RowIndex < g.Rows.Count && !g.Rows[e.RowIndex].Selected)
                    g.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(48, 60, 88);
            };
            g.CellMouseLeave += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.RowIndex < g.Rows.Count)
                    g.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Empty;
            };
        }
    }
}
