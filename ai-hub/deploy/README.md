# FEROMEN AI HUB - n8n otomasyon kurulumu

Bu klasör, n8n Community Edition'ı kendi bilgisayarında Docker ile çalıştırmak içindir. GitHub Pages statik paneldir; tek başına webhook sunucusu çalıştırmaz.

## Gereksinimler
- Docker Desktop ve Docker Compose
- Bilgisayarın açık ve internete bağlı olması
- n8n yönetim ekranına yalnızca güvenilir cihazlardan erişim

## Başlatma
1. Bu klasördeki `docker-compose.yml` dosyasını bilgisayarına indir.
2. `.env.example` dosyasını `.env` olarak kopyala ve güçlü, benzersiz değerlerle doldur.
3. Terminalde bu klasöre girip `docker compose up -d` çalıştır.
4. Tarayıcıda `http://localhost:5678` aç ve n8n ilk kurulumunu tamamla.
5. n8n içinde **Workflows > Import from File** ile `../automation/feromen-brief-webhook.json` dosyasını içe aktar.
6. Workflow'u kaydet ve etkinleştir. Webhook URL'si yalnızca sunucu çalışırken kullanılabilir.

## Güvenlik
- `.env`, parolalar, API anahtarları ve webhook adresleri GitHub'a yüklenmemelidir.
- n8n portunu internete doğrudan açma. Uzaktan erişim gerekiyorsa HTTPS, kimlik doğrulama ve güvenli tünel/reverse proxy yapılandır.
- Bu başlangıç workflow'u yalnızca brief'i doğrular ve alındı yanıtı döndürür. Henüz müzik, görsel, video veya YouTube API'sine bağlanmaz.
- Üçüncü taraf servislerin ücretsiz kotaları, API ücretleri ve ticari kullanım koşulları değişebilir; her entegrasyondan önce kontrol edilmelidir.

## İlk test
Webhook'a şu JSON gövdesiyle POST gönder:

```json
{
  "channel": "DJ FeroMeN",
  "project": "Örnek remix",
  "contentType": "Arabesk remix",
  "notes": "Kırmızı-siyah kapak, YouTube 16:9"
}
```

Başarılı yanıt `ok: true` ve normalize edilmiş brief içerir.
