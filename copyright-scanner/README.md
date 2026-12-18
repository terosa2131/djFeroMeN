# DJ FeroMeN Copyright Scanner — v0.3.0

DJ FeroMeN için özgün siyah/kırmızı arayüzlü, Türkçe ve mobil uyumlu web uygulaması. MuteCheck'teki URL arama, şarkı arama, benzer video karşılaştırma ve ülke kontrolü iş akışlarından esinlenir; tasarım ve kod özgündür.

## Yayın adresi
https://terosa2131.github.io/djFeroMeN/copyright-scanner/

## Özellikler
- YouTube, youtu.be, Shorts, Live, Embed ve YouTube Music bağlantılarını tanıma.
- API anahtarı olmadan URL ile temel oEmbed önizlemesi.
- YouTube Data API v3 ile şarkı adı veya URL üzerinden arama.
- En fazla beş ilişkili videoyu karşılaştırma; lisans ve Content Partner alanları eksikse ayrı API çağrısıyla yeniden sorgulama.
- Video lisans beyanı, Content Partner / licensedContent işareti ve video bazlı ülke kısıtlarını görüntüleme.
- Ülke seçimi, tarama geçmişi, kişisel kütüphane, TXT raporu ve panoya kopyalama. Benzer videolardaki Content Partner işaretleri toplu özetlenir.
- Tarama verileri ve API anahtarı ziyaretçinin kendi tarayıcısında tutulur.

## Dağıtım dosyaları
- index.html: küçük yükleyici sayfa.
- app-payload.txt, app-payload-2.txt ve app-payload-3.txt: sıkıştırılmış uygulama paketinin üç parçası.
- .nojekyll: GitHub Pages'in klasörü Jekyll işleminden geçirmesini engeller.

## YouTube Data API anahtarı
Google Cloud Console'da YouTube Data API v3'ü etkinleştirip API anahtarı oluşturun. Anahtarı HTTP referrer kısıtlamasıyla yalnızca bu GitHub Pages alan adına ve gerekiyorsa localhost'a açın; API kısıtını yalnızca YouTube Data API v3 ile sınırlandırın. Ardından uygulamadaki Ayarlar bölümüne girin. API anahtarını kimseyle paylaşmayın.

## Önemli telif sınırı
Bu uygulama YouTube Content ID veritabanına veya YouTube Studio'daki hak talepleri ekranına erişmez. status.license, contentDetails.licensedContent ve contentDetails.regionRestriction YouTube'un kamuya açık video kaynağında döndürebildiği video düzeyi sinyallerdir. Bunlar videodaki belirli bir şarkının Content ID eşleşmesini, bütün hak sahiplerini veya yayın iznini kanıtlamaz. Kesin kontrol için YouTube Studio ve hak sahibinden alınmış lisans belgeleri gerekir.
