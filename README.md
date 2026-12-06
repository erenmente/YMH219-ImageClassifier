# YMH219 – ML.NET ile Görüntü Sınıflandırma

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi.

**ML.NET** kullanan bir Windows Forms uygulaması. Kullanıcının seçtiği bir çiçek fotoğrafının hangi
kategoriye ait olduğunu (**papatya, gül, ayçiçeği, lale**) tahmin eder; tahmin edilen etiketi, güven
skorunu ve tüm kategorilerin olasılıklarını gösterir. Model **kodla** eğitilmiştir (transfer öğrenme) ve
uygulamanın içinden yeniden eğitilebilir.

## Kullanılan Teknolojiler

| Teknoloji / NuGet paketi | Açıklama |
|--------------------------|----------|
| C# / .NET 8 (`net8.0-windows`, x64) | Uygulama dili ve çalışma ortamı |
| Windows Forms | Arayüz (PictureBox, ListView, ProgressBar, StatusStrip) |
| **Microsoft.ML** 6.0.0 | ML.NET: veri işleme, eğitim, değerlendirme, `PredictionEngine` ile tahmin |
| **Microsoft.ML.ImageAnalytics** 6.0.0 | Görüntü yükleme, yeniden boyutlandırma, piksel çıkarma |
| **Microsoft.ML.OnnxTransformer** 6.0.0 + **Microsoft.ML.OnnxRuntime** 1.32.0 | Önceden eğitilmiş ONNX modelini ML.NET işlem hattında çalıştırma |
| MobileNetV2 (`mobilenetv2-7.onnx`, [ONNX Model Zoo](https://github.com/onnx/models)) | ImageNet üzerinde önceden eğitilmiş özellik çıkarıcı |

### Model nasıl eğitildi?

Model Builder yerine **kodla** eğitildi (`Services/ModelTrainer.cs`):

```
Görüntü yolu ─► LoadImages ─► ResizeImages (224x224) ─► ExtractPixels (normalleştirme)
            ─► ApplyOnnxModel (MobileNetV2 → 1000 boyutlu özellik vektörü)
            ─► LbfgsMaximumEntropy (çok sınıflı sınıflandırıcı) ─► PredictedLabel + Score[]
```

Önceden eğitilmiş MobileNetV2 her fotoğrafı sayısal bir özellik vektörüne dönüştürür; ML.NET bu vektörler
üzerinde yalnızca son sınıflandırıcıyı eğitir (**transfer öğrenme**). Bu sayede az görüntüyle ve birkaç
saniyede iyi sonuç alınır. Eğitilen model `Assets/model.zip` olarak kaydedilir (ONNX modeli de bu dosyanın
içine gömülür).

### Veri seti ve eğitim ortamı

| Bilgi | Değer |
|-------|-------|
| Veri seti | TensorFlow [flower_photos](https://www.tensorflow.org/datasets/catalog/tf_flowers) veri setinden seçilen alt küme (CC-BY 2.0, bkz. `dataset/LICENSE.txt`) |
| Kategori sayısı | 4 – `aycicegi`, `gul`, `lale`, `papatya` |
| Görüntü sayısı | 180 (kategori başına 45), uzun kenar 320 px'e küçültüldü |
| Eğitim / test ayrımı | %80 / %20 (138 eğitim, 42 test) |
| Test doğruluğu | **%85,7** (log-loss 0,55) |
| Eğitim ortamı | Yalnızca **CPU** (GPU kullanılmadı); macOS'ta ≈ 3 sn, Windows 11 sanal makinede ≈ 8 sn |
| Ek test görüntüleri | `samples/` – eğitimde kullanılmayan 20 fotoğraf (kategori başına 5) |

## Kurulum ve Çalıştırma

**Gereksinimler:** Windows 10/11 (x64 veya ARM64), Visual Studio 2022 veya 2026 (".NET masaüstü geliştirme"
iş yükü) ya da .NET 8 (veya daha yeni) SDK.

**Visual Studio ile:**
1. Depoyu klonlayın: `git clone https://github.com/erenmente/YMH219-ImageClassifier.git`
2. `YMH219-ImageClassifier.sln` dosyasını açın (NuGet paketleri otomatik yüklenir).
3. `F5` ile çalıştırın. Hazır model (`Assets/model.zip`) açılışta otomatik yüklenir.

**Komut satırı ile:**
```bash
git clone https://github.com/erenmente/YMH219-ImageClassifier.git
cd YMH219-ImageClassifier
dotnet run --project ImageClassifier
```

> Proje **x64 ve self-contained** derlenir; Windows on ARM bilgisayarlarda da x64 emülasyonu ile ek kurulum
> gerekmeden çalışır.

## Kullanım

1. **Görüntü Seç...** ile bir fotoğraf açın (veya fotoğrafı resim alanına sürükleyip bırakın).
   `samples/` klasöründe denemek için hazır fotoğraflar vardır.
2. Tahmin edilen kategori, güven skoru ve tüm kategorilerin skorları sağ tarafta görünür.
3. **Klasörü Toplu Tahmin Et...** ile bir klasördeki tüm görüntüleri tek seferde sınıflandırın; listedeki
   bir satıra tıklayınca o görüntü ve skorları gösterilir.
4. **Sonuçları Kaydet (CSV)...** ile sonuçları Excel'de açılabilen bir dosyaya kaydedin.
5. **Modeli Eğit...** ile `dataset/` klasörünü (veya kendi veri setinizi) seçerek modeli yeniden eğitin.
   Kendi veri setinizde her alt klasör bir kategori olmalıdır (ör. `kedi/*.jpg`, `kopek/*.jpg`).

## Temel Özellikler

- Görüntü seçme (dosya seçme penceresi veya **sürükle-bırak**) ve **PictureBox**'ta gösterme
- Tahmin edilen **etiket** ve **güven skoru** (yüzde + ilerleme çubuğu); güven %60'ın altındaysa
  turuncu **"emin değil"** uyarısı
- **Tüm kategorilerin güven skorlarını** listeleme
- **Kodla model eğitme** (uygulama içinden), eğitim sonunda doğruluk/log-loss/süre raporu
- Farklı bir **.zip model dosyası yükleme**
- **Bir klasördeki tüm görüntüleri toplu tahmin** etme ve kategori dağılımını gösterme
- Tahmin sonuçlarını **CSV dosyasına kaydetme**
- Uzun işlemler (`Task.Run` + `async/await`) arayüzü dondurmaz; durum çubuğunda ilerleme gösterilir
- **Hata yönetimi:** bulunamayan/bozuk görüntü, desteklenmeyen dosya türü, bulunamayan/geçersiz model
  dosyası, hatalı veri seti yapısı (tek kategori, çok az görüntü) kullanıcıya `MessageBox` ile anlaşılır
  şekilde bildirilir; uygulama çökmez. Toplu tahminde bozuk dosyalar atlanıp sonda listelenir.

## Sınıf Tasarımı

| Klasör / Sınıf | Görevi |
|----------------|--------|
| `Models/ImageData` | Eğitim/tahmin girdisi: görüntü yolu ve etiket |
| `Models/ImagePrediction` | ML.NET'in ham çıktısı (`PredictedLabel`, `Score[]`) |
| `Models/ClassScore`, `Models/PredictionResult` | Yorumlanmış sonuç: kategori skorları (büyükten küçüğe), tahmin, güven |
| `Models/TrainingReport` | Eğitim özeti (kategori, görüntü sayısı, doğruluk, süre) |
| `Services/DatasetLoader` | Klasör yapısından etiketli veri setini okur ve doğrular |
| `Services/ImagePipeline` | Ortak görüntü ön işleme + ONNX özellik çıkarma adımları |
| `Services/ModelTrainer` | Modeli eğitir, test verisiyle değerlendirir, `.zip` olarak kaydeder |
| `Services/ImageClassifierService` | Modeli yükler, `PredictionEngine` ile tahmin yapar |
| `Services/ResultExporter` | Sonuçları CSV'ye yazar |
| `Forms/MainForm` | Arayüz ve olaylar; iş mantığını servis sınıflarına bırakır |

## Ekran Görüntüleri

**Tek görüntü tahmini** (etiket, güven skoru ve tüm kategorilerin skorları):

![Tek görüntü tahmini](docs/screenshots/tahmin.png)

**Klasördeki görüntülerin toplu tahmini:**

![Toplu tahmin](docs/screenshots/toplu_tahmin.png)

**Uygulama içinden model eğitimi** (eğitim sonunda gösterilen rapor):

![Model eğitimi](docs/screenshots/egitim.png)

> Ekran görüntüleri Windows 11 (ARM64, VMware Fusion sanal makinesi) üzerinde, uygulamanın x64 emülasyonu
> ile çalıştırılmasıyla alınmıştır.

## Bilinen Sınırlamalar / Geliştirme Notları

- Model yalnızca 4 çiçek türünü tanır; başka bir nesnenin fotoğrafı da bu 4 kategoriden birine atanır
  (bu durumda güven skoru genellikle düşüktür ve "emin değil" uyarısı çıkar).
- Veri seti küçük olduğu için (180 görüntü) doğruluk ≈ %86'dır; özellikle **lale** ile **ayçiçeği/papatya**
  bazen karışabilir. Daha çok görüntüyle veya ince ayar (fine-tuning) ile doğruluk artırılabilir.
- ML.NET `ExtractPixels` her kanal için ayrı ortalama/sapma desteklemediğinden ImageNet normalleştirmesi
  tek bir ortalama değerle yaklaşık olarak yapılmıştır.
- Uygulama içinden eğitilen model, çalışma klasöründeki `Assets/model.zip` dosyasının üzerine yazılır;
  depodaki model dosyası değişmez.
- Model Builder (Visual Studio eklentisi) yerine eğitim kodla yapılmıştır; böylece eğitim adımları kodda
  açıkça görülebilir ve uygulama içinden tekrarlanabilir.

## Öğrenci Bilgileri

- **Ad Soyad:** Muhammet Eren Mente
- **Öğrenci No:** 250542026
