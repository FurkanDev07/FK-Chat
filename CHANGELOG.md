# Sürüm geçmişi

## 1.0.0 — Yankı · 12 Aralık 2026

FK Sohbet 1.0.2-recovery.1 taban alınarak hazırlanan ilk Yankı sürümü.

- **Ad değişikliği:** FK Sohbet → **Yankı**. Android paket kimliği `com.yanki.app`, Windows çalıştırılabilir dosyası `Yanki.exe`; başlıklar, bildirimler, kayıt defteri ve veri klasörü adları güncellendi.
- **Görünüm:** Tını teması — koyu gri zemin (`#24282b`), yeşil vurgular (`#8cd24e`), açık yeşil birincil düğmeler; tüm tonlar CSS değişkenleriyle güncellendi.
- **Yeni simgeler:** eko (yankı) dalgası simgesi; Android başlatıcı ve bildirim ikonları, Windows `app.ico`, web logosu ve favicon yenilendi.
- **Taşıma:** MC Sohbet ve FK Sohbet'ten veri klasörü, otomatik başlatma kaydı ve web ayarlarının (localStorage) taşınması güncellendi.
- **Belgeler:** README Türkçe olarak yeniden yazıldı, ekran görüntüleri yeni görünüme göre alındı, eski tanıtım videosu kaldırıldı.
- **Sürümler:** Android `1.0.0` (sürüm kodu `1`), Windows dosya sürümü `1.0.0.0`, npm `1.0.0`.

## FK Sohbet kurtarma geçmişi (1.0.2-recovery.1)

Aşağıdaki maddeler FK Sohbet kurtarma çalışmasının özgün kaydıdır; olduğu gibi korunmuştur.

- Import edilen, sağlama toplamları doğrulanmış kurtarma kaynakları ve dört tarayıcı ekran görüntüsü; deneysel APK/EXE artefaktları dışarıda bırakıldı.
- Geliştirme sürümü Android, Windows ve npm arasında eşitlendi.
- Seçili bağlantı durumları ve eş bildirimleri yerelleştirildi; eş adları ve sohbet mesajları çevrilmedi. Yerel çevirisi tamamlanmadı.
- Bozuk ve kullanılmayan Android `readUri` JavaScript köprü metodu kaldırıldı. Dosya seçici değiştirilmedi; dosya aktarımı cihazlarda doğrulanmadı.
- Web denetimleri ve yerel derleme işleri eklendi. Etiket, imzalı ikili veya yayın oluşturulmadı.

### Daha önceki kurtarma çalışmaları

- Ana ekran ve bazı ayar/yardım mesajları sadeleştirildi; gizlilik, güvenlik ve hata yönlendirmeleri korundu. Karşılık gelen İngilizce önizleme metinleri ve odaklanmış bir test eklendi.
- Kurtarılan Java, bildirim, kaynaklar ve mevcut web varlıkları etrafında bir Android Gradle projesi yeniden kuruldu.
- `CallService.startCall()` kurtarılan kaynaktaki yönlendirme listesinden yeniden kuruldu; cihazda doğrulanmadı.
- Derlemeyi engelleyen bazı geçersiz decompiler Java geri çağrı referansları ve yakalama bildirimleri onarıldı.
- Windows projesine WebView2 referans yolları ve .NET Framework referans derlemesi geri yükleme eklendi; derlemeyi engelleyen bozuk bir enum karşılaştırması onarıldı.
- Seçili statik web metinlerinin **eksik, deneysel** İngilizce çevirisi ve kalıcı önizleme seçici eklendi. Dinamik metinler ve yerel arayüz tam çevrilmedi.
- Sınırlı jsdom testleri, kurtarma notları ve muhafazakâr bir `.gitignore` eklendi.
- İmzalanmamış Android ve Windows deneme derlemeleri oluşturuldu; ikisi de doğrulanmış bir yayın değildir. Android imzası orijinal yayın imza kimliği değildir.
- Üretim imzalama kurulumu oluşturulmadı.
