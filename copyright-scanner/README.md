# DJ FeroMeN Copyright Scanner v1.0.0

DJ FeroMeN için hazırlanmış, MuteCheck benzeri bir müzik araştırma iş akışına sahip özgün web uygulaması. Tasarım, metinler ve kod bağımsız geliştirilmiştir; MuteCheck'in kapalı backend'ini, Content ID veritabanını veya özel marka varlıklarını kopyalamaz.

## Canlı adres
https://terosa2131.github.io/djFeroMeN/copyright-scanner/

## Özellikler
- YouTube video URL'si veya sanatçı/parça adıyla arama.
- YouTube, Shorts, Live, Embed, youtu.be ve YouTube Music bağlantılarını tanıma.
- Genel, canlı performans ve cover aramalarını birleştiren Multi-Probe araştırması.
- Beş adede kadar ilişkili videonun video lisans beyanı, Content Partner işareti ve video bazlı coğrafi kısıtlarını karşılaştırma.
- Cover, canlı ve enstrümantal başlıklı alternatif adayları bulma (yayın izni olduğu iddia edilmez).
- Türkiye dahil farklı hedef ülke seçimi.
- Araştırma geçmişi, yerel parça kütüphanesi, yedi günlük önbellek, TXT/JSON raporu, dışa ve içe aktarma.
- Masaüstü ve mobil uyumlu arayüz.

## İlk kullanım
1. Google Cloud Console'da bir proje oluşturun.
2. YouTube Data API v3'ü etkinleştirin.
3. Bir API key oluşturun.
4. API key'e HTTP referrer kısıtlaması ekleyin: `https://terosa2131.github.io/*` ve isterseniz geliştirme için `http://localhost/*`.
5. API kısıtlamasında yalnızca YouTube Data API v3'e izin verin.
6. Siteyi açın, Ayarlar bölümüne girin, anahtarı bu tarayıcıya kaydedin ve bağlantı testini çalıştırın.

API key bu ziyaretçinin tarayıcısının yerel depolamasında tutulur; GitHub deposuna yazılmaz. Anahtarı mutlaka referrer ve API bazında kısıtlayın.

## Kota notu
Multi-Probe derinliği 2 veya 3 seçilebilir. Her tarama iki veya üç `search.list` çağrısı ve video ayrıntıları için `videos.list` çağrısı yapabilir. YouTube'un güncel varsayılan kotasında `search.list` için ayrı bir günlük 100 çağrı sınırı bulunur; dolayısıyla üç sorgulu derinlikte teorik olarak yaklaşık 33 tam tarama bu arama kotasını tüketebilir. Güncel sınırı Google Cloud Console'dan kontrol edin; gereksiz tekrar taramalarından kaçının. Önbellek yedi gün aynı video/ülke kombinasyonundaki önceki raporu saklar; `Yeniden tara` yeni istek gönderir.

## Telif ve Content ID sınırları
Bu uygulama YouTube Content ID özel referans veritabanına, claim/asset paneline veya hak sahibinin gelir politikası verisine doğrudan erişmez. YouTube Data API'deki:
- `status.license`: videonun beyan edilen YouTube lisans türü;
- `contentDetails.licensedContent`: videonun içerik ortağıyla ilişkili ve partner tarafından talep edilmiş olabileceğine dair video düzeyi sinyal;
- `contentDetails.regionRestriction`: video düzeyindeki açık ülke kısıtları;

alanları, videodaki belirli bir bestenin veya master kaydın Content ID eşleşmesini, hak sahibini, gelir paylaşımını veya yayın iznini kanıtlamaz. Multi-Probe, benzer başlık/kanal metadatasına sahip yüklemeleri bulup bu video düzeyi sinyalleri karşılaştırır; ses parmak izi analizi değildir.

Kesin Content ID sonucu için YouTube Studio'daki yükleme kontrolleri veya yetkili bir Content Manager / hak sahibi veri kaynağı gerekir. İsteğe bağlı ses tanıma sağlayıcısı eseri tanımlamaya yardımcı olabilir; ancak Content ID hak talebini veya gelir politikasını tek başına doğrulamaz. Cover, karaoke, remix veya Creative Commons beyanı üçüncü taraf beste/master haklarını otomatik olarak ortadan kaldırmaz.

## Gizlilik
Tarama geçmişi, kütüphane, önbellek ve API key bu tarayıcıdaki localStorage'da tutulur. Başka cihazlarla otomatik senkronize edilmez. Ayarlar bölümündeki yerel kayıtları temizleme seçeneği ile silinebilir.

## Sürüm
v1.0.0 — özgün responsive UI, YouTube Data API v3 video lookup, çok sorgulu Multi-Probe, coğrafi karşılaştırma, alternatif adaylar, TXT/JSON rapor, geçmiş/kütüphane/önbellek.
