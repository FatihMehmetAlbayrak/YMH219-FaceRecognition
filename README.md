# YMH219-FaceRecognition — OpenCV ile Yüz Algılama ve Tanıma

## 1. Proje Adı ve Kısa Açıklama
**YMH219-FaceRecognition**, Nesne Tabanlı Programlama (YMH 219) dersi kapsamında C# / .NET 8 Windows Forms ve OpenCV (`OpenCvSharp4`) kullanılarak geliştirilmiş bir masaüstü yüz algılama ve yerel yüz tanıma uygulamasıdır.

Uygulama; web kamerasından veya diskten seçilen görüntüler üzerinden Haar Cascade sınıflandırıcısı ile yüz bölgelerini tespit eder, her yüzü dikdörtgen ile işaretler ve yerel olarak eğitilen **LBPH (Local Binary Patterns Histograms)** yüz tanıma modeli üzerinden tahmin edilen kişi etiketini ve güven skorunu arayüzde gösterir.

---

## 2. Kullanılan Teknoloji ve NuGet Paketleri
- **Platform:** .NET 8 (`net8.0-windows`) · C# · Windows Forms
- **IDE:** Visual Studio 2022 / .NET CLI
- **NuGet Paketleri:**
  - `OpenCvSharp4` (`4.10.0.20241108`)
  - `OpenCvSharp4.Extensions` (`4.10.0.20241108`)
  - `OpenCvSharp4.runtime.win` (`4.10.0.20241108`)
- **Algılama Modeli:** `Models/haarcascade_frontalface_default.xml` (OpenCV Haar Cascade)
- **Tanıma Algoritması:** `OpenCvSharp.Face.LBPHFaceRecognizer`

---

## 3. Kurulum ve Çalıştırma Adımları
1. Depoyu klonlayın veya proje klasörünü açın:
   ```bash
   git clone <repo-url>
   cd YMH219-FaceRecognition
   ```
2. NuGet paketlerini geri yükleyin ve projeyi derleyin:
   ```bash
   dotnet restore
   dotnet build
   ```
3. Uygulamayı çalıştırın (veya `YMH219-FaceRecognition.sln` dosyasını Visual Studio ile açıp `F5` ile başlatın):
   ```bash
   dotnet run
   ```
4. İlk açılışta uygulama, `SampleData/` altındaki örnek yerel sınıfları (`Barack_Obama` ve `Joe_Biden`) otomatik olarak `Dataset/` klasörüne işleyip LBPH modelini eğitir. Dilerseniz kendi yüzünüzü veya gönüllü örnekleri **Eğitim ve Veri Ekleme** panelinden ekleyip modeli yeniden eğitebilirsiniz.

---

## 4. Uygulamanın Temel Özellikleri
- **Kamera Başlat / Durdur:** Seçilen kamera indeksinden (`0`–`5`) gerçek zamanlı görüntü alma ve yüz algılama.
- **Dosyadan Görüntü Seçme:** `.jpg`, `.jpeg`, `.png`, `.bmp` formatındaki görüntüler üzerinde yüz algılama ve tanıma.
- **Çoklu Yüz İşaretleme:** Aynı karede veya fotoğrafta bulunan birden fazla yüzü ayrı dikdörtgenlerle işaretleme, her biri için etiket ve güven skoru (%) hesaplama.
- **Eğitim ve Veri Ekleme Ekranı:**
  - Aktif kamera görüntüsünden veya seçilen resim dosyalarından yeni kişi/etiket örnekleri ekleme.
  - Kayıtlı sınıfları listeleme, sınıf silme ve **LBPH** modelini tek tıkla yeniden eğitme.
- **Algılanan Yüzleri Kaydetme:** Tespit edilen yüz bölgelerini kırpıp normalize ederek `SavedFaces/` klasörüne kaydetme.
- **Kapsamlı Hata Yönetimi:** Kamera bulunamadığında, başka uygulama tarafından kullanıldığında veya `haarcascade_frontalface_default.xml` dosyası eksik/bozuk olduğunda kullanıcıya anlaşılır hata mesajı ve durum göstergesi sunma.
- **Nesne Tabanlı Mimari:** `FaceDetectorService`, `FaceRecognizerService`, `CameraService`, `FaceImageHelper` ve `Models/` sınıfları ile sorumlulukların ayrıştırılması.

---

## 5. Ekran Görüntüleri

### Ana Ekran ve Eğitim Paneli
![Ana Ekran](screenshots/01_ana_ekran.png)

### Çoklu Yüz Algılama, Etiket ve Güven Skoru Gösterimi
![Çoklu Yüz Tanıma](screenshots/02_coklu_yuz_tanima.png)

---

## 6. Bilinen Sınırlamalar ve Güvenlik Notları
- **Kapsam ve Güvenlik Sınırı:** Bu uygulama yalnızca YMH 219 dersi kapsamında yerel ve gönüllü örneklerle çalıştırılmak üzere geliştirilmiştir. Kamuya açık alanlarda izinsiz kimlik takibi, gizli görüntü toplama veya ağ üzerinden veri aktarımı yapılmaz.
- **Aydınlatma ve Açı Hassasiyeti:** Haar Cascade ve LBPH algoritmaları aşırı karanlık ortamlarda veya aşırı yan profil açılarında algılama/tanıma doğruluğunda düşüş yaşayabilir.
- **Eğitim Gereksinimi:** LBPH modelinin eğitilebilmesi için yerel veri kümesinde en az 2 farklı sınıf/etiket bulunmalıdır.

---

## 7. Öğrenci Bilgileri
- **Adı Soyadı:** [Adınız Soyadınız]
- **Öğrenci Numarası:** [Öğrenci Numaranız]
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
