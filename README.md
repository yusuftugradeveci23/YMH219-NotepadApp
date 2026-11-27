# YMH219-NotepadApp — Not Defteri Uygulaması

Nesne Tabanlı Programlama (YMH 219) dersi kapsamında geliştirilmiş; dosya işlemleri (File I/O) ve JSON serileştirme (Serialization) kullanarak notları kalıcı olarak saklayan C# Windows Forms masaüstü uygulamasıdır.

## Öğrenci Bilgileri
* **Ad-Soyad:** Yusuf Tuğra Deveci
* **Öğrenci Numarası:** 250541095

## Kullanılan Teknoloji ve Kütüphaneler
* **Programlama Dili:** C# (.NET Windows Forms)
* **Geliştirme Ortamı:** Visual Studio
* **Dosya İşlemleri:** `System.IO` (`File`, `StreamWriter`, `Path`)
* **Serileştirme:** `System.Text.Json` (`JsonSerializer`, `JsonSerializerOptions`)
* **Sürüm Kontrolü:** Git & GitHub

## Kurulum ve Çalıştırma Adımları
1. Depoyu bilgisayarınıza klonlayın veya ZIP olarak indirin: git clone https://github.com/yusuftugradeveci23/YMH219-NotepadApp.git
2. Proje klasöründeki `YMH219-NotepadApp.slnx` (veya `.csproj`) dosyasını Visual Studio ile açın.
3. Üst menüden **Derle -> Çözümü Derle (Build Solution)** seçeneğini çalıştırın.
4. `F5` tuşuna basarak veya **Başlat** butonuna tıklayarak uygulamayı çalıştırın.

## Uygulamanın Temel Özellikleri
* **Not Yönetimi (CRUD):** Başlık, kategori ve içerikten oluşan yeni not ekleme, mevcut notları listeleme, düzenleme ve onay penceresiyle silme.
* **Kalıcı Veri Depolama (JSON Serialization):** Eklenen, güncellenen veya silinen her not otomatik olarak `notlar.json` dosyasına serileştirilerek kaydedilir; uygulama kapatılıp tekrar açıldığında otomatik olarak geri yüklenir.
* **Düz Metin (.txt) Dışa Aktarma:** Seçili herhangi bir notu `SaveFileDialog` ve `StreamWriter` kullanarak düzenli başlık/tarih formatıyla `.txt` dosyası olarak dışa aktarma.
* **Tarih Takibi:** Her notun oluşturulma ve son güncellenme tarih/saat bilgisini otomatik olarak kaydetme ve görüntüleme.
* **Arama ve Filtreleme:** Başlık, içerik veya kategori bilgisine göre not listesini anlık olarak filtreleme.
* **Kategori ve Zengin Metin Desteği:** Notları kategorilere (`Genel`, `Ders`, `Proje`, `Kişisel`, `Önemli`) ayırma ve editör üzerinde seçili metni kalın, italik veya altı çizili yapabilme.
* **Hata Yönetimi:** İlk açılışta `notlar.json` dosyasının bulunmaması veya dosya içeriğinin bozulmuş olması durumlarında uygulamanın çökmesini önleyen `try-catch` mekanizması.

## Ekran Görüntüleri

### 1. Ana Ekran ve Not Listeleme
![Ana Ekran](ekran1.png)

### 2. Başlık ve İçeriğe Göre Anlık Arama / Filtreleme
![Arama ve Filtreleme](ekran2.png)

### 3. Düz Metin (.txt) Dışa Aktarma
![TXT Dışa Aktarma](ekran3.png)

## Bilinen Sınırlamalar / Geliştirme Notları
* Editör üzerindeki kalın, italik ve altı çizili metin biçimlendirmeleri anlık düzenleme sırasında görüntülenmektedir; veriler JSON dosyasına düz metin (`Text`) olarak serileştirildiği için uygulama yeniden başlatıldığında biçimlendirme stilleri korunmaz. İlerleyen sürümlerde `Rtf` formatı serileştirilerek kalıcı biçimlendirme eklenebilir.
* `notlar.json` dosyası uygulamanın çalıştığı derleme dizininde (`AppDomain.CurrentDomain.BaseDirectory`) tutulmaktadır.