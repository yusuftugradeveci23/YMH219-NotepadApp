namespace YMH219_NotepadApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            dosyaToolStripMenuItem = new ToolStripMenuItem();
            yeniNotMenuItem = new ToolStripMenuItem();
            kaydetMenuItem = new ToolStripMenuItem();
            txtDisaAktarMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            cikisMenuItem = new ToolStripMenuItem();
            duzenToolStripMenuItem = new ToolStripMenuItem();
            silMenuItem = new ToolStripMenuItem();
            lblArama = new Label();
            txtArama = new TextBox();
            lstNotlar = new ListBox();
            lblNotSayisi = new Label();
            lblBaslik = new Label();
            txtBaslik = new TextBox();
            lblKategori = new Label();
            cmbKategori = new ComboBox();
            btnKalin = new Button();
            btnItalik = new Button();
            btnAltiCizili = new Button();
            rtbIcerik = new RichTextBox();
            lblTarihBilgi = new Label();
            btnYeni = new Button();
            btnKaydet = new Button();
            btnSil = new Button();
            btnTxtAktar = new Button();
            menuStrip1.SuspendLayout();
            SuspendLayout();

            // menuStrip1
            menuStrip1.Items.AddRange(new ToolStripItem[] { dosyaToolStripMenuItem, duzenToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(920, 28);
            menuStrip1.TabIndex = 0;

            // dosyaToolStripMenuItem
            dosyaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { yeniNotMenuItem, kaydetMenuItem, txtDisaAktarMenuItem, toolStripSeparator1, cikisMenuItem });
            dosyaToolStripMenuItem.Name = "dosyaToolStripMenuItem";
            dosyaToolStripMenuItem.Size = new Size(60, 24);
            dosyaToolStripMenuItem.Text = "Dosya";

            yeniNotMenuItem.Name = "yeniNotMenuItem";
            yeniNotMenuItem.ShortcutKeys = Keys.Control | Keys.N;
            yeniNotMenuItem.Size = new Size(235, 26);
            yeniNotMenuItem.Text = "Yeni Not";
            yeniNotMenuItem.Click += btnYeni_Click;

            kaydetMenuItem.Name = "kaydetMenuItem";
            kaydetMenuItem.ShortcutKeys = Keys.Control | Keys.S;
            kaydetMenuItem.Size = new Size(235, 26);
            kaydetMenuItem.Text = "Kaydet / Güncelle";
            kaydetMenuItem.Click += btnKaydet_Click;

            txtDisaAktarMenuItem.Name = "txtDisaAktarMenuItem";
            txtDisaAktarMenuItem.ShortcutKeys = Keys.Control | Keys.E;
            txtDisaAktarMenuItem.Size = new Size(235, 26);
            txtDisaAktarMenuItem.Text = "TXT Olarak Dışa Aktar...";
            txtDisaAktarMenuItem.Click += btnTxtAktar_Click;

            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(232, 6);

            cikisMenuItem.Name = "cikisMenuItem";
            cikisMenuItem.Size = new Size(235, 26);
            cikisMenuItem.Text = "Çıkış";
            cikisMenuItem.Click += cikisMenuItem_Click;

            // duzenToolStripMenuItem
            duzenToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { silMenuItem });
            duzenToolStripMenuItem.Name = "duzenToolStripMenuItem";
            duzenToolStripMenuItem.Size = new Size(62, 24);
            duzenToolStripMenuItem.Text = "Düzen";

            silMenuItem.Name = "silMenuItem";
            silMenuItem.ShortcutKeys = Keys.Delete;
            silMenuItem.Size = new Size(180, 26);
            silMenuItem.Text = "Seçili Notu Sil";
            silMenuItem.Click += btnSil_Click;

            // lblArama
            lblArama.AutoSize = true;
            lblArama.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblArama.Location = new Point(16, 40);
            lblArama.Name = "lblArama";
            lblArama.Size = new Size(118, 21);
            lblArama.Text = "Notlarda Ara:";

            // txtArama
            txtArama.Font = new Font("Segoe UI", 10F);
            txtArama.Location = new Point(16, 65);
            txtArama.Name = "txtArama";
            txtArama.PlaceholderText = "Başlık, içerik veya kategori ara...";
            txtArama.Size = new Size(300, 30);
            txtArama.TabIndex = 1;
            txtArama.TextChanged += txtArama_TextChanged;

            // lstNotlar
            lstNotlar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            lstNotlar.Font = new Font("Segoe UI", 9.5F);
            lstNotlar.FormattingEnabled = true;
            lstNotlar.ItemHeight = 21;
            lstNotlar.Location = new Point(16, 105);
            lstNotlar.Name = "lstNotlar";
            lstNotlar.Size = new Size(300, 403);
            lstNotlar.TabIndex = 2;
            lstNotlar.SelectedIndexChanged += lstNotlar_SelectedIndexChanged;

            // lblNotSayisi
            lblNotSayisi.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblNotSayisi.AutoSize = true;
            lblNotSayisi.ForeColor = SystemColors.ControlDarkDark;
            lblNotSayisi.Location = new Point(16, 522);
            lblNotSayisi.Name = "lblNotSayisi";
            lblNotSayisi.Size = new Size(105, 20);
            lblNotSayisi.Text = "Toplam Not: 0";

            // lblBaslik
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblBaslik.Location = new Point(340, 40);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(88, 21);
            lblBaslik.Text = "Not Başlığı:";

            // txtBaslik
            txtBaslik.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtBaslik.Font = new Font("Segoe UI", 10.5F);
            txtBaslik.Location = new Point(340, 65);
            txtBaslik.Name = "txtBaslik";
            txtBaslik.PlaceholderText = "Not başlığını giriniz...";
            txtBaslik.Size = new Size(390, 31);
            txtBaslik.TabIndex = 3;

            // lblKategori
            lblKategori.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblKategori.AutoSize = true;
            lblKategori.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblKategori.Location = new Point(745, 40);
            lblKategori.Name = "lblKategori";
            lblKategori.Size = new Size(73, 21);
            lblKategori.Text = "Kategori:";

            // cmbKategori
            cmbKategori.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cmbKategori.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKategori.Font = new Font("Segoe UI", 10F);
            cmbKategori.FormattingEnabled = true;
            cmbKategori.Items.AddRange(new object[] { "Genel", "Ders", "Proje", "Kişisel", "Önemli" });
            cmbKategori.Location = new Point(745, 65);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Size = new Size(155, 31);
            cmbKategori.TabIndex = 4;

            // Biçimlendirme Butonları (Zengin Metin Desteği)
            btnKalin.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnKalin.Location = new Point(340, 105);
            btnKalin.Name = "btnKalin";
            btnKalin.Size = new Size(34, 30);
            btnKalin.TabIndex = 5;
            btnKalin.Text = "K";
            btnKalin.Click += btnKalin_Click;

            btnItalik.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            btnItalik.Location = new Point(380, 105);
            btnItalik.Name = "btnItalik";
            btnItalik.Size = new Size(34, 30);
            btnItalik.TabIndex = 6;
            btnItalik.Text = "İ";
            btnItalik.Click += btnItalik_Click;

            btnAltiCizili.Font = new Font("Segoe UI", 9F, FontStyle.Underline);
            btnAltiCizili.Location = new Point(420, 105);
            btnAltiCizili.Name = "btnAltiCizili";
            btnAltiCizili.Size = new Size(34, 30);
            btnAltiCizili.TabIndex = 7;
            btnAltiCizili.Text = "A";
            btnAltiCizili.Click += btnAltiCizili_Click;

            // lblTarihBilgi
            lblTarihBilgi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTarihBilgi.ForeColor = SystemColors.ControlDarkDark;
            lblTarihBilgi.Location = new Point(470, 110);
            lblTarihBilgi.Name = "lblTarihBilgi";
            lblTarihBilgi.Size = new Size(430, 22);
            lblTarihBilgi.Text = "Durum: Yeni Not";
            lblTarihBilgi.TextAlign = ContentAlignment.MiddleRight;

            // rtbIcerik
            rtbIcerik.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            rtbIcerik.Font = new Font("Segoe UI", 10.5F);
            rtbIcerik.Location = new Point(340, 142);
            rtbIcerik.Name = "rtbIcerik";
            rtbIcerik.Size = new Size(560, 355);
            rtbIcerik.TabIndex = 8;
            rtbIcerik.Text = "";

            // btnYeni
            btnYeni.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnYeni.Location = new Point(340, 512);
            btnYeni.Name = "btnYeni";
            btnYeni.Size = new Size(115, 36);
            btnYeni.TabIndex = 9;
            btnYeni.Text = "Yeni Not";
            btnYeni.Click += btnYeni_Click;

            // btnKaydet
            btnKaydet.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnKaydet.BackColor = Color.FromArgb(0, 120, 215);
            btnKaydet.ForeColor = Color.White;
            btnKaydet.Location = new Point(465, 512);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(145, 36);
            btnKaydet.TabIndex = 10;
            btnKaydet.Text = "Kaydet / Güncelle";
            btnKaydet.UseVisualStyleBackColor = false;
            btnKaydet.Click += btnKaydet_Click;

            // btnSil
            btnSil.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnSil.BackColor = Color.Firebrick;
            btnSil.ForeColor = Color.White;
            btnSil.Location = new Point(620, 512);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(110, 36);
            btnSil.TabIndex = 11;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = false;
            btnSil.Click += btnSil_Click;

            // btnTxtAktar
            btnTxtAktar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnTxtAktar.Location = new Point(740, 512);
            btnTxtAktar.Name = "btnTxtAktar";
            btnTxtAktar.Size = new Size(160, 36);
            btnTxtAktar.TabIndex = 12;
            btnTxtAktar.Text = "TXT Dışa Aktar";
            btnTxtAktar.Click += btnTxtAktar_Click;

            // Form1
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(920, 565);
            Controls.Add(btnTxtAktar);
            Controls.Add(btnSil);
            Controls.Add(btnKaydet);
            Controls.Add(btnYeni);
            Controls.Add(lblTarihBilgi);
            Controls.Add(rtbIcerik);
            Controls.Add(btnAltiCizili);
            Controls.Add(btnItalik);
            Controls.Add(btnKalin);
            Controls.Add(cmbKategori);
            Controls.Add(lblKategori);
            Controls.Add(txtBaslik);
            Controls.Add(lblBaslik);
            Controls.Add(lblNotSayisi);
            Controls.Add(lstNotlar);
            Controls.Add(txtArama);
            Controls.Add(lblArama);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            MinimumSize = new Size(820, 500);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "YMH 219 - Not Defteri Uygulaması";
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem dosyaToolStripMenuItem;
        private ToolStripMenuItem yeniNotMenuItem;
        private ToolStripMenuItem kaydetMenuItem;
        private ToolStripMenuItem txtDisaAktarMenuItem;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem cikisMenuItem;
        private ToolStripMenuItem duzenToolStripMenuItem;
        private ToolStripMenuItem silMenuItem;
        private Label lblArama;
        private TextBox txtArama;
        private ListBox lstNotlar;
        private Label lblNotSayisi;
        private Label lblBaslik;
        private TextBox txtBaslik;
        private Label lblKategori;
        private ComboBox cmbKategori;
        private Button btnKalin;
        private Button btnItalik;
        private Button btnAltiCizili;
        private RichTextBox rtbIcerik;
        private Label lblTarihBilgi;
        private Button btnYeni;
        private Button btnKaydet;
        private Button btnSil;
        private Button btnTxtAktar;
    }
}