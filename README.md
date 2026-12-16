# Yankı — 1.0.0

**Yankı - Oda koduyla arkadaşlarınızla sesli sohbet edin, mesajlaşın ve dosya paylaşın.**

Yankı; 5 haneli oda koduyla eşler arası (peer-to-peer) sesli sohbet, yazılı mesajlaşma ve dosya aktarımı sunan bir iletişim uygulamasıdır. Android (WebView) ve Windows (WebView2) üzerinde çalışan ortak bir HTML/CSS/JavaScript arayüzü kullanır.

Yankı, **FK Sohbet 1.0.2-recovery.1** sürümü temel alınarak geliştirilmiştir: uygulamanın adı **Yankı** olarak değiştirilmiş, simgeler yenilenmiş ve arayüz **Tını temasına** (koyu gri zemin, yeşil vurgular) göre güncellenmiştir. Kurtarma çalışmasının tarihi kaydı için [docs/KURTARMA-VE-TEST-RAPORU.md](docs/KURTARMA-VE-TEST-RAPORU.md) belgesine bakın.

> **Durum:** Derlemeler ve web testleri geçmiştir; ancak Android ve Windows üzerinde gerçek cihaz/cihaz testi yapılmamıştır. Günlük kritik görüşmeler için kullanmadan önce kendi testlerinizi yapın.

## Ekran görüntüleri

Aşağıdaki görüntüler tarayıcı önizlemesinden alınmıştır; yüklü Android/Windows uygulamasının ekran görüntüsü değildir.

### Ana ekran — Türkçe

![Yankı ana ekran, Türkçe](Images/home-tr.png)

### Ayarlar — Türkçe

![Yankı ayarlar ekranı, Türkçe](Images/settings-tr.png)

### Ana ekran — İngilizce önizleme

![Yankı ana ekran, İngilizce önizleme](Images/home-en.png)

### Ayarlar — İngilizce önizleme

![Yankı ayarlar ekranı, İngilizce önizleme](Images/settings-en.png)

## Özellikler

- Oda koduyla eşler arası bağlantı (PeerJS/WebRTC), sesli görüşme ve yazılı sohbet
- Dosya aktarımı, profil ayarları (isim, kullanıcı adı, profil fotoğrafı)
- Ayarlar'da deneysel Türkçe/İngilizce seçici (arayüz metinlerinin bir bölümü; sohbet içerikleri çevrilmez)
- Windows'a özgü oyun içi gösterge (overlay) ve uzaktan kontrol kodları
- MC Sohbet ve FK Sohbet'ten ayar/veri taşıma

## Kurulum

### Android

1. `releases/Yanki-v1.0.0-Android.apk` dosyasını telefonunuza aktarın.
2. Bilinmeyen kaynaklardan kurulum izni vererek APK'yı yükleyin.
3. İlk kullanımda mikrofon ve bildirim izinlerini onaylayın.

APK, bu sürüm için üretilen **yeni bir sertifika** ile imzalanmıştır; FK Sohbet'in orijinal imzasıyla **yerinde güncelleme yapamaz**. Yan yana yeni uygulama olarak kurulur.

### Windows

1. `releases/Yanki-v1.0.0-Windows.zip` dosyasını açın.
2. **Microsoft .NET Framework 4.8** ve **Microsoft Edge WebView2 Runtime** kurulu olmalıdır (Windows 11 ve güncel Windows 10'da genelde yüklü gelir).
3. `Yanki.exe` dosyasını çalıştırın.

Uygulama tek başına (self-contained) değildir; .NET Framework 4.8 gerektirir.

## Yapım (derleme) talimatları

### Android

Gereksinimler: JDK 17, Android SDK platform 34, build-tools 34.0.0, Gradle/Maven erişimi. `ANDROID_HOME` tanımlayın veya `local.properties` içinde `sdk.dir` gösterin. `android/` klasöründe:

```sh
./gradlew assembleRelease        # Windows: gradlew.bat assembleRelease
```

Çıktı: `app/build/outputs/apk/release/app-release-unsigned.apk`. İmzalama `zipalign` + `apksigner` ile yapılır; ayrıntılar [docs/RELEASE-CHECKLIST.md](docs/RELEASE-CHECKLIST.md) belgesinde.

### Windows

Gereksinimler: .NET SDK 10 (C# 14), NuGet ile geri yüklenen .NET Framework 4.8 referans derlemeleri ve `windows/` içindeki WebView2 dosyaları. `windows/` klasöründe:

```sh
dotnet build Yanki.csproj -c Release -p:EnableWindowsTargeting=true
```

Çıktı: `windows/bin/Release/net48/Yanki.exe` (yanında `.exe.config` ve bağımlılık dosyaları bulunmalıdır).

### Web testleri

Node.js 20+ ve npm ile:

```sh
npm ci
npm test
```

Bu testler jsdom kullanır; Android WebView veya WebView2 üzerinde çalışmaz. Bağlantı, ses, dosya aktarımı, overlay ve uzaktan kontrolü **test etmez**.

## Gereksinimler ve bağımlılıklar

- **Android:** en düşük SDK 24, hedef SDK 34; mikrofon/ağ/ön plan servisi izinleri.
- **Windows:** .NET Framework 4.8, Windows Forms, WebView2 Runtime.
- **JavaScript:** PeerJS gömülüdür (kendi lisansı `PEERJS-LICENSE.txt` dosyasında).
- **Servisler:** PeerJS sinyal sunucusu ve STUN yapılandırması gömülüdür; TURN ve Giphy anahtarları isteğe bağlı, kullanıcı tarafından Ayarlar'dan girilir.

## Yapı

```text
android/       Android Gradle projesi ve web varlıkları
windows/       Windows projesi, WebView2 dosyaları ve gömülü web kopyaları
tests/         jsdom duman ve dil testleri
Images/        Bu README'de kullanılan ekran görüntüleri
docs/          Kurtarma kaydı ve yayın kontrol listesi
releases/      Hazır APK ve Windows paketi (bu arşivde)
```

Web varlıkları iki platform klasöründe çoğaltılır (`android/.../web/` kaynak, `windows/web.*` gömülü kopyalar); değişikliklerin ikisinde de eşitlenmesi gerekir.

## Sürüm geçmişi

Bkz. [CHANGELOG.md](CHANGELOG.md). Yankı 1.0.0, FK Sohbet 1.0.2-recovery.1 tabanlı ilk sürümdür (Android sürüm kodu `1`, Windows dosya sürümü `1.0.0.0`).

## Lisans

[MIT](LICENSE). PeerJS kendi lisansıyla birlikte gelir. FK Sohbet kurtarma arşivlerinin hak durumu için [docs/RELEASE-CHECKLIST.md](docs/RELEASE-CHECKLIST.md) belgesindeki notlara bakın.

## Güvenlik

- İmza anahtarları, parolalar ve kullanıcı verilerini Git'e koymayın. Bu arşivin kökündeki `Yanki-imza-anahtari/` klasörü (APK imzalama anahtarı ve parolası) yalnızca size özeldir ve depo ağacının dışındadır; **içeriğini asla GitHub'a yüklemeyin.**
- Giphy ve TURN kimlik bilgileri localStorage içinde saklanır; işletim sistemi düzeyinde şifreleme yoktur. Gerçek cihazlarda uzaktan kontrol, izinler ve eşler arası mesaj doğrulamasını kullanmadan önce gözden geçirin.
