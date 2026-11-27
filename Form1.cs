using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace YMH219_NotepadApp
{
    public partial class Form1 : Form
    {
        private List<Not> _tumNotlar;
        private readonly DosyaYoneticisi _dosyaYoneticisi;
        private Not _seciliNot;

        public Form1()
        {
            InitializeComponent();
            _tumNotlar = new List<Not>();
            _dosyaYoneticisi = new DosyaYoneticisi("notlar.json");
            _seciliNot = null;
        }

        // Uygulama açıldığında kayıtlı JSON dosyasından notları otomatik geri yükler
        private void Form1_Load(object sender, EventArgs e)
        {
            cmbKategori.SelectedIndex = 0;

            try
            {
                _tumNotlar = _dosyaYoneticisi.NotlariYukle();
                ListeyiGuncelle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Kayıtlı notlar yüklenirken bir sorun oluştu:\n{ex.Message}\n\nUygulama boş liste ile başlatılacak.",
                    "Dosya Okuma Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                _tumNotlar = new List<Not>();
                ListeyiGuncelle();
            }
        }

        // Arama kutusuna göre not listesini filtreler ve ekrana yansıtır
        private void ListeyiGuncelle()
        {
            string aramaMetni = txtArama.Text.Trim().ToLower();

            var filtrelenmisListe = string.IsNullOrEmpty(aramaMetni)
                ? _tumNotlar.OrderByDescending(n => n.GuncellemeTarihi).ToList()
                : _tumNotlar
                    .Where(n => n.Baslik.ToLower().Contains(aramaMetni) ||
                                n.Icerik.ToLower().Contains(aramaMetni) ||
                                n.Kategori.ToLower().Contains(aramaMetni))
                    .OrderByDescending(n => n.GuncellemeTarihi)
                    .ToList();

            lstNotlar.Items.Clear();
            foreach (var not in filtrelenmisListe)
            {
                lstNotlar.Items.Add(not);
            }

            lblNotSayisi.Text = $"Gösterilen / Toplam Not: {filtrelenmisListe.Count} / {_tumNotlar.Count}";
        }

        // Form alanlarını yeni not girişi için temizler
        private void FormuTemizle()
        {
            _seciliNot = null;
            lstNotlar.ClearSelected();
            txtBaslik.Clear();
            rtbIcerik.Clear();
            cmbKategori.SelectedIndex = 0;
            lblTarihBilgi.Text = "Durum: Yeni Not";
            txtBaslik.Focus();
        }

        // Yeni Not butonu
        private void btnYeni_Click(object sender, EventArgs e)
        {
            FormuTemizle();
        }

        // Not Ekleme ve Güncelleme + Otomatik JSON Kaydetme
        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string baslik = txtBaslik.Text.Trim();
            string icerik = rtbIcerik.Text;
            string kategori = cmbKategori.SelectedItem?.ToString() ?? "Genel";

            if (string.IsNullOrWhiteSpace(baslik))
            {
                MessageBox.Show("Lütfen not için bir başlık giriniz.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBaslik.Focus();
                return;
            }

            try
            {
                if (_seciliNot == null)
                {
                    // Yeni not ekleme
                    Not yeniNot = new Not(baslik, icerik, kategori);
                    _tumNotlar.Add(yeniNot);
                    _seciliNot = yeniNot;
                }
                else
                {
                    // Mevcut notu güncelleme
                    _seciliNot.Baslik = baslik;
                    _seciliNot.Icerik = icerik;
                    _seciliNot.Kategori = kategori;
                    _seciliNot.GuncellemeTarihi = DateTime.Now;
                }

                // Her işlemden sonra JSON dosyasına otomatik kaydet
                _dosyaYoneticisi.NotlariKaydet(_tumNotlar);
                ListeyiGuncelle();

                // Güncellenen notu listede tekrar seçili hale getir
                lstNotlar.SelectedItem = _seciliNot;
                lblTarihBilgi.Text = $"Oluşturma: {_seciliNot.OlusturmaTarihi:dd.MM.yyyy HH:mm} | Son Güncelleme: {_seciliNot.GuncellemeTarihi:dd.MM.yyyy HH:mm}";

                MessageBox.Show("Not başarıyla kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Not kaydedilirken hata oluştu:\n{ex.Message}", "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ListBox'tan bir not seçildiğinde sağ taraftaki editöre yükler
        private void lstNotlar_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstNotlar.SelectedItem is Not secilen)
            {
                _seciliNot = secilen;
                txtBaslik.Text = secilen.Baslik;
                rtbIcerik.Text = secilen.Icerik;
                cmbKategori.SelectedItem = cmbKategori.Items.Contains(secilen.Kategori) ? secilen.Kategori : "Genel";
                lblTarihBilgi.Text = $"Oluşturma: {secilen.OlusturmaTarihi:dd.MM.yyyy HH:mm} | Son Güncelleme: {secilen.GuncellemeTarihi:dd.MM.yyyy HH:mm}";
            }
        }

        // Seçili notu siler ve JSON dosyasını günceller
        private void btnSil_Click(object sender, EventArgs e)
        {
            if (_seciliNot == null)
            {
                MessageBox.Show("Silmek için listeden bir not seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult onay = MessageBox.Show(
                $"'{_seciliNot.Baslik}' başlıklı notu silmek istediğinize emin misiniz?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (onay == DialogResult.Yes)
            {
                try
                {
                    _tumNotlar.Remove(_seciliNot);
                    _dosyaYoneticisi.NotlariKaydet(_tumNotlar);
                    FormuTemizle();
                    ListeyiGuncelle();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Not silinirken dosya hatası oluştu:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Seçili notu düz metin (.txt) olarak dışa aktarır
        private void btnTxtAktar_Click(object sender, EventArgs e)
        {
            if (_seciliNot == null && string.IsNullOrWhiteSpace(txtBaslik.Text))
            {
                MessageBox.Show("Dışa aktarmak için listeden bir not seçiniz veya not içeriği giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Not aktarilacakNot = _seciliNot ?? new Not(
                txtBaslik.Text.Trim(),
                rtbIcerik.Text,
                cmbKategori.SelectedItem?.ToString() ?? "Genel");

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Title = "Notu Düz Metin Olarak Dışa Aktar";
                sfd.Filter = "Metin Dosyası (*.txt)|*.txt";
                sfd.FileName = $"{aktarilacakNot.Baslik}.txt";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        _dosyaYoneticisi.NotuTxtOlarakDisaAktar(aktarilacakNot, sfd.FileName);
                        MessageBox.Show("Not .txt dosyası olarak başarıyla dışa aktarıldı.", "Dışa Aktarma Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Dışa Aktarma Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // Arama kutusu değiştikçe anlık filtreleme yapar
        private void txtArama_TextChanged(object sender, EventArgs e)
        {
            ListeyiGuncelle();
        }

        // Zengin Metin (RichTextBox) biçimlendirme yardımcısı
        private void YaziStiliDegistir(FontStyle stil)
        {
            if (rtbIcerik.SelectionFont != null)
            {
                Font mevcutFont = rtbIcerik.SelectionFont;
                FontStyle yeniStil = mevcutFont.Style ^ stil;
                rtbIcerik.SelectionFont = new Font(mevcutFont, yeniStil);
            }
            rtbIcerik.Focus();
        }

        private void btnKalin_Click(object sender, EventArgs e) => YaziStiliDegistir(FontStyle.Bold);
        private void btnItalik_Click(object sender, EventArgs e) => YaziStiliDegistir(FontStyle.Italic);
        private void btnAltiCizili_Click(object sender, EventArgs e) => YaziStiliDegistir(FontStyle.Underline);

        private void cikisMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}