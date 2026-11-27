using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

namespace YMH219_NotepadApp
{
    public class DosyaYoneticisi
    {
        private readonly string _dosyaYolu;
        private readonly JsonSerializerOptions _jsonAyarlari;

        public DosyaYoneticisi(string dosyaAdi = "notlar.json")
        {
            // Uygulamanın çalıştığı klasörde notlar.json dosyasının tam yolunu belirler
            _dosyaYolu = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, dosyaAdi);

            // JSON dosyasının okunabilir (girintili) ve Türkçe karakterlere uyumlu yazılmasını sağlar
            _jsonAyarlari = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
        }

        // Tüm not listesini JSON formatına çevirip dosyaya kaydeder
        public void NotlariKaydet(List<Not> notlar)
        {
            try
            {
                string jsonMetni = JsonSerializer.Serialize(notlar, _jsonAyarlari);
                File.WriteAllText(_dosyaYolu, jsonMetni, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                throw new IOException($"Notlar kaydedilirken bir dosya hatası oluştu: {ex.Message}", ex);
            }
        }

        // Uygulama açıldığında notlar.json dosyasını okur ve List<Not> olarak geri döndürür
        public List<Not> NotlariYukle()
        {
            try
            {
                // Uygulama ilk kez açılıyorsa ve dosya henüz yoksa hata vermek yerine boş liste döner
                if (!File.Exists(_dosyaYolu))
                {
                    return new List<Not>();
                }

                string jsonMetni = File.ReadAllText(_dosyaYolu, Encoding.UTF8);

                if (string.IsNullOrWhiteSpace(jsonMetni))
                {
                    return new List<Not>();
                }

                var yuklenenNotlar = JsonSerializer.Deserialize<List<Not>>(jsonMetni, _jsonAyarlari);
                return yuklenenNotlar ?? new List<Not>();
            }
            catch (JsonException ex)
            {
                // Dosya içeriği elle bozulmuşsa özel hata fırlatır
                throw new InvalidDataException("Kayıtlı not dosyası (notlar.json) bozuk veya geçersiz formatta.", ex);
            }
            catch (Exception ex)
            {
                throw new IOException($"Notlar yüklenirken beklenmeyen bir hata oluştu: {ex.Message}", ex);
            }
        }

        // Seçilen tek bir notu StreamWriter kullanarak düz metin (.txt) dosyası olarak dışa aktarır
        public void NotuTxtOlarakDisaAktar(Not not, string hedefDosyaYolu)
        {
            if (not == null)
                throw new ArgumentNullException(nameof(not), "Dışa aktarılacak not seçilmedi.");

            try
            {
                using (StreamWriter writer = new StreamWriter(hedefDosyaYolu, false, Encoding.UTF8))
                {
                    writer.WriteLine($"Başlık    : {not.Baslik}");
                    writer.WriteLine($"Kategori  : {not.Kategori}");
                    writer.WriteLine($"Oluşturma : {not.OlusturmaTarihi:dd.MM.yyyy HH:mm}");
                    writer.WriteLine($"Güncelleme: {not.GuncellemeTarihi:dd.MM.yyyy HH:mm}");
                    writer.WriteLine(new string('-', 45));
                    writer.WriteLine();
                    writer.WriteLine(not.Icerik);
                }
            }
            catch (Exception ex)
            {
                throw new IOException($"Not .txt dosyasına aktarılırken hata oluştu: {ex.Message}", ex);
            }
        }
    }
}