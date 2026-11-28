# FlappyBird

C# ve Windows Forms ile geliştirilen bir engellerden geçme oyunu. Oyuncu W tuşuyla kuşu yükseltir ve iki hareketli engel grubunun arasından geçerek puan toplar. Kuş ikonu, şeffaf arka planlı bir PNG olarak uygulamaya gömülüdür.

## İndir ve oyna

1. [Windows için FlappyBird v1.0.0 sürümünü indir](https://github.com/mehmettalhakaya/FlappyBird/releases/download/v1.0.0/FlappyBird-v1.0.0-Windows.zip).
2. ZIP dosyasını bir klasöre çıkart.
3. Klasördeki `FlappyBird.exe` dosyasını aç.
4. **Yeni Oyun** düğmesine tıkla ve **W** tuşuna aralıklı basarak yüksel.

Bilgisayarında .NET Framework 4.7.2 veya uyumlu daha yeni bir .NET Framework sürümü bulunmalıdır. Oyun taşınabilir bir Windows uygulamasıdır ve kurulum sihirbazı gerektirmez.

## Oynanış

![FlappyBird oynanışı](docs/images/oynanis.gif)

## Geliştirici

Mehmet Talha Kaya — 250542009

## Kullanılan teknolojiler

- C# ve .NET Framework 4.7.2
- Windows Forms
- System.Drawing ile şeffaf PNG gösterimi ve dikdörtgen çarpışma kontrolü
- Windows Forms Timer ve Stopwatch ile oyun döngüsü
- Git ve GitHub

Proje harici NuGet paketi gerektirmez.

## Kurulum ve çalıştırma

1. Depoyu Windows bilgisayarınıza klonlayın veya ZIP olarak indirip çıkartın.
2. Visual Studio Installer üzerinden **.NET masaüstü geliştirme** iş yükünü ve **.NET Framework 4.7.2 targeting pack** bileşenini kurun.
3. Visual Studio'da **Dosya → Aç → Proje/Çözüm** yoluyla `FlappyBird.csproj` dosyasını açın. Visual Studio 2022 ve üzeri kullanılabilir. Visual Studio 2026'da `FlappyBird.slnx` dosyası da açılabilir.
4. **F5** ile derleyip çalıştırın.
5. **Yeni Oyun** düğmesine tıklayın ve **W** tuşuna aralıklı basarak engellerin arasından geçin.

Visual Studio Developer PowerShell üzerinden derlemek için `msbuild FlappyBird.csproj /p:Configuration=Release` komutu kullanılabilir. Derlenen uygulama `bin/Release/FlappyBird.exe` konumunda oluşur. Bu dosyayı çalıştıracak bilgisayarda .NET Framework 4.7.2 veya uyumlu daha yeni bir .NET Framework sürümü bulunmalıdır.

## Temel özellikler ve kontroller

- **W** tuşuna her basış kuşa yukarı yönde hız verir. Yeni bir sıçrama için tuşu bırakıp tekrar basın.
- Yerçekimi kuşu aşağı çeker. Ekranın üst kenarı kuşu oyun alanı içinde tutar.
- İki engel grubu sağdan sola ilerler. Ekran dışına çıkan grup, yeni bir geçiş yüksekliğiyle sağda yeniden konumlanır.
- Bir engel grubu tamamen geçilince skor bir kez artar.
- Engel veya zeminle çarpışınca hareket durur ve **Game Over** gösterilir.
- **Yeniden Başlat** konumu, hızı, engelleri, skoru ve puanlama bilgilerini sıfırlar. Oyun sırasında **Yeni Oyun** da yeni bir tur başlatır.
- Başka pencereye geçilince oyun bekler. Oyun penceresine dönülünce devam eder.
- Uygulama standart kullanıcı hesabıyla çalışır.
- Formun altındaki GitHub ve `mtkaya.me` yazıları oyun durumundan bağımsız, yumuşak renk geçişleriyle gösterilir.

## Sınıf yapısı

| Dosya | Sorumluluğu |
| --- | --- |
| `Oyuncu.cs` | Oyuncunun konumu, dikey hızı, yerçekimi ve sıçraması |
| `EngelGrubu.cs` | Üst ve alt engelin birlikte hareketi, çarpışma ve tek seferlik puanlama |
| `Oyun.cs` | Oyun durumu, skor, engellerin geri dönüşü ve yeniden başlatma |
| `Form1.cs` | Klavye ve düğme olayları, zamanlayıcı ve modelin arayüze aktarılması |
| `Form1.Designer.cs` | Windows Forms tasarımcısının oluşturduğu görsel yerleşim |

Konumlar ve hızlar sınıflarda tutulur. Ekrandaki kontroller her zamanlayıcı adımında modeldeki değerlerle güncellenir. Uzun bir gecikmede tek adımın süresi sınırlandırılır.

## Ekran görüntüleri

### Oynanış

![Kuşun ve hareketli engellerin gösterildiği oynanış ekranı](docs/images/oynanis.png)

### Oyun sonu

![Çarpışma sonrası Game Over ve Yeniden Başlat düğmesi](docs/images/oyun-sonu.png)

## Bilinen sınırlamalar ve geliştirme notları

- Uygulama Windows masaüstünde çalışır ve oyun alanı sabit boyutludur.
- Çarpışma, kuşun 30 × 30 boyutundaki kapsayıcı dikdörtgenine göre hesaplanır. Resimdeki saydam köşeler de bu alana dahildir.
- Skor yalnızca mevcut tur boyunca saklanır.
- Pencere odağının kaybında oyun bekler. Yoğun sistem yükünde kare hızı azalabilir.

## Doğrulama

Debug ve Release yapılandırmalarıyla derleme, yerçekimi ve sıçrama, üst/alt engel ve zemin çarpışmaları, tek seferlik skor, engellerin yeniden konumlanması ve yeniden başlatma kontrol edildi. Klavye ve pencere odağı olayları ayrıca bileşen düzeyinde kontrol edildi. README'deki görüntüler çalışan uygulamadan alındı.
