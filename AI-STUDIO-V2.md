# DJ FeroMeN AI Studio V2

Android uyumlu, GitHub Pages üzerinde çalışan ücretsiz mobil stüdyo.

## Uygulama
- https://terosa2131.github.io/djFeroMeN/ai-studio-v2.html

## Eklenen gerçek entegrasyonlar
- Gemini 3.8 Flash Interactions API üzerinden canlı metin üretimi.
- Önerilen güvenli bağlantı: Cloudflare Worker proxy. Kaynak: `cloudflare-worker.js`.
- Yedek yöntem: Gemini API anahtarını yalnızca tarayıcı sekmesinde tutarak doğrudan API çağrısı. Bu yöntem Worker kadar güvenli değildir.
- Google Identity Services ile YouTube OAuth; `youtube.readonly` ve `yt-analytics.readonly` izinleri.
- YouTube kanal istatistikleri ve son 28 günlük (son iki gün hariç) temel Analytics raporu.
- Android tarayıcıda Canvas + MediaRecorder ile ses ve animasyonlu görseli WebM olarak render etme.

## Gemini canlı AI kurulumu (ücretsiz katman)
1. Google AI Studio'dan API key oluştur: https://aistudio.google.com/app/apikey
2. Cloudflare Dashboard > Workers & Pages > Create Worker.
3. `cloudflare-worker.js` içeriğini Worker editörüne yapıştır ve deploy et.
4. Worker Settings > Variables and Secrets > Add secret: `GEMINI_API_KEY`; değer olarak AI Studio anahtarını ekle.
5. AI Studio sayfasındaki Canlı AI bölümüne Worker URL'sini `https://...workers.dev/ai` biçiminde gir.
6. Google AI Studio kullanım/kota sayfasından ücretsiz kullanım limitlerini izle. Ücretsiz erişim model, hesap ve bölge kotalarına tabidir.

## YouTube OAuth / Analytics kurulumu
1. https://console.cloud.google.com/ adresinde proje oluştur veya seç.
2. API Library'den YouTube Data API v3 ve YouTube Analytics API'yi etkinleştir.
3. OAuth consent screen / Google Auth Platform ayarlarını yap. Test modundaysa kendi Google hesabını test user olarak ekle.
4. Credentials > Create credentials > OAuth client ID > Web application seç.
5. Authorized JavaScript origins alanına tam olarak `https://terosa2131.github.io` ekle. Redirect URI bu token flow için kullanılmaz.
6. Oluşan Client ID'yi Studio > YouTube bölümüne gir ve Google ile bağlan.
7. İstenen izinler salt okunurdur: `youtube.readonly`, `yt-analytics.readonly`. Analytics API özel kanal verisi için OAuth gerektirir.

## Render
- Ses dosyası + isteğe bağlı arka plan görseli seç.
- 16:9, 9:16 veya 1:1 seçip Render başlat.
- Çıktı WebM'dir; telefon tarayıcısında yerel olarak hazırlanır. Uzun dosyalarda cihaz ısınabilir veya bellek yetersiz kalabilir.
- Bu ilk sürüm otomatik YouTube yüklemesi yapmaz; çıktı indirilip kullanıcı tarafından yüklenir.

## Güvenlik ve sınırlar
- API anahtarını GitHub deposuna, HTML'ye veya sohbete koyma.
- En iyi seçenek Worker Secret kullanmaktır. Tarayıcıya doğrudan anahtar girme yöntemi yalnızca kişisel cihazda ve geçici oturum için yedek seçenektir.
- YouTube Client ID gizli değildir; OAuth erişim token'ı uygulama belleğinde tutulur ve kalıcı depoya yazılmaz.
- Worker Free plan limitleri ve Gemini Free Tier kotaları değişebilir. Kota/ücret sınırlarını kontrol et.
- Canlı AI ve YouTube bağlantısı için Google/Cloudflare hesaplarında kullanıcı tarafından yapılması gereken API anahtarı, OAuth Client ID ve Worker Secret adımları vardır; GitHub dosyaları tek başına bu kimlik bilgilerini oluşturamaz.
