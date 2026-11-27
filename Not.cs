using System;

namespace YMH219_NotepadApp
{
    public class Not
    {
        // Her notu benzersiz şekilde ayırt etmek için kimlik (ID)
        public Guid Id { get; set; }

        // Temel alanlar
        public string Baslik { get; set; }
        public string Icerik { get; set; }

        // İsteğe bağlı geliştirme: Kategori desteği
        public string Kategori { get; set; }

        // Tarih takibi gereksinimi
        public DateTime OlusturmaTarihi { get; set; }
        public DateTime GuncellemeTarihi { get; set; }

        // JSON serileştirme (Deserialization) sırasında parametresiz kurucu metot gereklidir
        public Not()
        {
            Id = Guid.NewGuid();
            Baslik = string.Empty;
            Icerik = string.Empty;
            Kategori = "Genel";
            OlusturmaTarihi = DateTime.Now;
            GuncellemeTarihi = DateTime.Now;
        }

        // Yeni not oluştururken kolaylık sağlayan kurucu metot
        public Not(string baslik, string icerik, string kategori = "Genel")
        {
            Id = Guid.NewGuid();
            Baslik = baslik;
            Icerik = icerik;
            Kategori = string.IsNullOrWhiteSpace(kategori) ? "Genel" : kategori;
            OlusturmaTarihi = DateTime.Now;
            GuncellemeTarihi = DateTime.Now;
        }

        // ListBox kontrolünde notun nasıl görüneceğini belirler
        public override string ToString()
        {
            return $"[{Kategori}] {Baslik} ({GuncellemeTarihi:dd.MM.yyyy HH:mm})";
        }
    }
}