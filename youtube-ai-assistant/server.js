import express from "express";
import helmet from "helmet";
import rateLimit from "express-rate-limit";
import crypto from "node:crypto";

const app = express();
const PORT = Number(process.env.PORT || 3000);
const COOKIE_NAME = "feromen_ai_session";
const PREAUTH_COOKIE = "feromen_ai_oauth_state";
const OAUTH_SCOPES = [
  "https://www.googleapis.com/auth/youtube.readonly",
  "https://www.googleapis.com/auth/yt-analytics.readonly",
  "https://www.googleapis.com/auth/yt-analytics-monetary.readonly"
];
const sessionSecret = process.env.SESSION_SECRET || "";
const sessionKey = crypto.createHash("sha256").update(sessionSecret || "development-only-session-secret").digest();

app.set("trust proxy", 1);
app.disable("x-powered-by");
app.use(helmet({
  contentSecurityPolicy: {
    directives: {
      defaultSrc: ["'self'"],
      scriptSrc: ["'self'"],
      styleSrc: ["'self'", "https://fonts.googleapis.com"],
      fontSrc: ["'self'", "https://fonts.gstatic.com"],
      imgSrc: ["'self'", "https://i.ytimg.com", "https://yt3.ggpht.com", "data:"],
      connectSrc: ["'self'"],
      objectSrc: ["'none'"],
      frameAncestors: ["'none'"],
    }
  },
  crossOriginEmbedderPolicy: false
}));
app.use(express.json({ limit: "200kb" }));
app.use(express.static("public", { extensions: ["html"] }));

const generalLimiter = rateLimit({ windowMs: 15 * 60 * 1000, limit: 180, standardHeaders: "draft-7", legacyHeaders: false });
const authLimiter = rateLimit({ windowMs: 15 * 60 * 1000, limit: 12, standardHeaders: "draft-7", legacyHeaders: false });
const apiLimiter = rateLimit({ windowMs: 60 * 1000, limit: 45, standardHeaders: "draft-7", legacyHeaders: false });
app.use(generalLimiter);

function getBaseUrl(req) {
  if (process.env.APP_BASE_URL) return process.env.APP_BASE_URL.replace(/\/+$/, "");
  const proto = req.headers["x-forwarded-proto"] || req.protocol;
  return proto + "://" + req.get("host");
}
function getRedirectUri(req) {
  return process.env.GOOGLE_REDIRECT_URI || getBaseUrl(req) + "/auth/google/callback";
}
function googleConfigured() {
  return Boolean(process.env.GOOGLE_CLIENT_ID && process.env.GOOGLE_CLIENT_SECRET && sessionSecret.length >= 32);
}
function isSecureRequest(req) {
  return req.secure || req.headers["x-forwarded-proto"] === "https";
}
function getCookie(req, name) {
  const raw = req.headers.cookie || "";
  const pair = raw.split(";").map(function (part) { return part.trim(); }).find(function (part) { return part.startsWith(name + "="); });
  return pair ? decodeURIComponent(pair.slice(name.length + 1)) : "";
}
function seal(value) {
  const iv = crypto.randomBytes(12);
  const cipher = crypto.createCipheriv("aes-256-gcm", sessionKey, iv);
  const encrypted = Buffer.concat([cipher.update(JSON.stringify(value), "utf8"), cipher.final()]);
  const tag = cipher.getAuthTag();
  return Buffer.concat([iv, tag, encrypted]).toString("base64url");
}
function unseal(value) {
  try {
    const data = Buffer.from(value, "base64url");
    if (data.length < 29) return null;
    const iv = data.subarray(0, 12);
    const tag = data.subarray(12, 28);
    const encrypted = data.subarray(28);
    const decipher = crypto.createDecipheriv("aes-256-gcm", sessionKey, iv);
    decipher.setAuthTag(tag);
    const plain = Buffer.concat([decipher.update(encrypted), decipher.final()]).toString("utf8");
    const parsed = JSON.parse(plain);
    if (parsed.exp && parsed.exp < Date.now()) return null;
    return parsed;
  } catch (_) {
    return null;
  }
}
function setEncryptedCookie(req, res, name, payload, maxAge) {
  const value = seal(Object.assign({}, payload, { exp: Date.now() + maxAge * 1000 }));
  const flags = ["Path=/", "HttpOnly", "SameSite=Lax", "Max-Age=" + maxAge];
  if (isSecureRequest(req)) flags.push("Secure");
  res.append("Set-Cookie", name + "=" + encodeURIComponent(value) + "; " + flags.join("; "));
}
function clearCookie(req, res, name) {
  const flags = ["Path=/", "HttpOnly", "SameSite=Lax", "Max-Age=0"];
  if (isSecureRequest(req)) flags.push("Secure");
  res.append("Set-Cookie", name + "=; " + flags.join("; "));
}
function readSession(req) {
  return unseal(getCookie(req, COOKIE_NAME));
}
function saveSession(req, res, session) {
  setEncryptedCookie(req, res, COOKIE_NAME, session, 7 * 24 * 60 * 60);
}
function requireConfigured(req, res, next) {
  if (!googleConfigured()) {
    return res.status(503).json({ error: "Google OAuth henüz yapılandırılmadı. Render ortam değişkenlerini README dosyasına göre doldur." });
  }
  next();
}
function requireSameOrigin(req, res, next) {
  const origin = req.get("origin");
  if (origin) {
    try {
      const incoming = new URL(origin);
      const expected = new URL(getBaseUrl(req));
      if (incoming.host !== expected.host || incoming.protocol !== expected.protocol) {
        return res.status(403).json({ error: "İstek kaynağı doğrulanamadı." });
      }
    } catch (_) {
      return res.status(403).json({ error: "Geçersiz istek kaynağı." });
    }
  }
  next();
}
function apiError(res, error) {
  const status = error.status || 500;
  if (status === 401) return res.status(401).json({ error: "Google bağlantısı sona erdi. Kanalı yeniden bağla." });
  console.error("API error:", error.message || error);
  return res.status(status).json({ error: error.publicMessage || "İşlem tamamlanamadı. Biraz sonra tekrar dene." });
}
function requireConnected(req, res, next) {
  const session = readSession(req);
  if (!session || !session.refresh_token) return res.status(401).json({ error: "Önce YouTube kanalını Google ile bağla." });
  req.youtubeSession = session;
  next();
}

async function exchangeToken(params) {
  const response = await fetch("https://oauth2.googleapis.com/token", {
    method: "POST",
    headers: { "Content-Type": "application/x-www-form-urlencoded" },
    body: new URLSearchParams(params)
  });
  const data = await response.json().catch(function () { return {}; });
  if (!response.ok) {
    const error = new Error(data.error_description || data.error || "Google token exchange failed");
    error.status = response.status;
    error.publicMessage = "Google yetkilendirmesi tamamlanamadı. OAuth ayarlarını kontrol et.";
    throw error;
  }
  return data;
}
async function refreshSession(req, res, session) {
  const token = await exchangeToken({
    client_id: process.env.GOOGLE_CLIENT_ID,
    client_secret: process.env.GOOGLE_CLIENT_SECRET,
    refresh_token: session.refresh_token,
    grant_type: "refresh_token"
  });
  const updated = Object.assign({}, session, {
    access_token: token.access_token,
    expires_at: Date.now() + Number(token.expires_in || 3600) * 1000
  });
  saveSession(req, res, updated);
  return updated;
}
async function withGoogle(req, res, callback) {
  let session = req.youtubeSession || readSession(req);
  if (!session || !session.refresh_token) {
    const error = new Error("Not connected");
    error.status = 401;
    throw error;
  }
  if (!session.access_token || !session.expires_at || session.expires_at < Date.now() + 60000) {
    session = await refreshSession(req, res, session);
  }
  return callback(session.access_token, session);
}
async function googleGet(accessToken, apiPath, params) {
  const url = new URL("https://www.googleapis.com/youtube/v3/" + apiPath);
  Object.entries(params || {}).forEach(function (entry) {
    if (entry[1] !== undefined && entry[1] !== null && entry[1] !== "") url.searchParams.set(entry[0], String(entry[1]));
  });
  const response = await fetch(url, { headers: { Authorization: "Bearer " + accessToken } });
  const data = await response.json().catch(function () { return {}; });
  if (!response.ok) {
    const error = new Error(data.error && data.error.message ? data.error.message : "YouTube API request failed");
    error.status = response.status === 401 ? 401 : 502;
    error.publicMessage = response.status === 403 ? "YouTube API izni veya günlük kota sınırı kontrol edilmeli." : "YouTube verisi alınamadı.";
    throw error;
  }
  return data;
}
async function analyticsGet(accessToken, params) {
  const url = new URL("https://youtubeanalytics.googleapis.com/v2/reports");
  Object.entries(params).forEach(function (entry) {
    url.searchParams.set(entry[0], String(entry[1]));
  });
  const response = await fetch(url, { headers: { Authorization: "Bearer " + accessToken } });
  const data = await response.json().catch(function () { return {}; });
  if (!response.ok) {
    const error = new Error(data.error && data.error.message ? data.error.message : "Analytics API request failed");
    error.status = response.status === 401 ? 401 : 502;
    error.publicMessage = "YouTube Analytics verisi alınamadı. Kanal yetkisini ve kapsamları kontrol et.";
    throw error;
  }
  const headers = (data.columnHeaders || []).map(function (item) { return item.name; });
  return (data.rows || []).map(function (row) {
    const obj = {};
    headers.forEach(function (name, index) { obj[name] = row[index]; });
    return obj;
  });
}
function dateString(date) {
  return date.getUTCFullYear() + "-" + String(date.getUTCMonth() + 1).padStart(2, "0") + "-" + String(date.getUTCDate()).padStart(2, "0");
}
function number(value) {
  const n = Number(value);
  return Number.isFinite(n) ? n : 0;
}
function summarizeRows(rows) {
  const totals = rows.reduce(function (acc, row) {
    acc.views += number(row.views);
    acc.minutes += number(row.estimatedMinutesWatched);
    acc.gained += number(row.subscribersGained);
    acc.lost += number(row.subscribersLost);
    acc.revenue += number(row.estimatedRevenue);
    return acc;
  }, { views: 0, minutes: 0, gained: 0, lost: 0, revenue: 0 });
  totals.averageViewDuration = totals.views ? (totals.minutes * 60) / totals.views : 0;
  totals.netSubscribers = totals.gained - totals.lost;
  return totals;
}
const researchCache = new Map();

app.get("/health", function (_req, res) {
  res.json({ ok: true, service: "DJ FeroMeN YouTube AI Assistant", configured: googleConfigured() });
});

app.get("/api/status", function (req, res) {
  const session = readSession(req);
  res.json({
    configured: googleConfigured(),
    connected: Boolean(session && session.refresh_token),
    channel: session && session.channel ? session.channel : null,
    aiAvailable: Boolean(process.env.GROQ_API_KEY),
    readOnly: true
  });
});

app.get("/auth/google", authLimiter, requireConfigured, function (req, res) {
  const state = crypto.randomBytes(24).toString("hex");
  const previous = readSession(req);
  setEncryptedCookie(req, res, PREAUTH_COOKIE, {
    state: state,
    refresh_token: previous && previous.refresh_token ? previous.refresh_token : null,
    channel: previous && previous.channel ? previous.channel : null
  }, 10 * 60);
  const url = new URL("https://accounts.google.com/o/oauth2/v2/auth");
  url.searchParams.set("client_id", process.env.GOOGLE_CLIENT_ID);
  url.searchParams.set("redirect_uri", getRedirectUri(req));
  url.searchParams.set("response_type", "code");
  url.searchParams.set("scope", OAUTH_SCOPES.join(" "));
  url.searchParams.set("access_type", "offline");
  url.searchParams.set("prompt", "consent");
  url.searchParams.set("include_granted_scopes", "true");
  url.searchParams.set("state", state);
  res.redirect(url.toString());
});

app.get("/auth/google/callback", authLimiter, requireConfigured, async function (req, res) {
  try {
    const preauth = unseal(getCookie(req, PREAUTH_COOKIE));
    clearCookie(req, res, PREAUTH_COOKIE);
    if (!preauth || !req.query.state || req.query.state !== preauth.state) {
      return res.redirect("/?auth_error=state");
    }
    if (req.query.error) return res.redirect("/?auth_error=cancelled");
    if (!req.query.code) return res.redirect("/?auth_error=missing_code");
    const token = await exchangeToken({
      code: String(req.query.code),
      client_id: process.env.GOOGLE_CLIENT_ID,
      client_secret: process.env.GOOGLE_CLIENT_SECRET,
      redirect_uri: getRedirectUri(req),
      grant_type: "authorization_code"
    });
    const refreshToken = token.refresh_token || preauth.refresh_token;
    if (!refreshToken) return res.redirect("/?auth_error=missing_refresh");
    const profile = await googleGet(token.access_token, "channels", {
      part: "snippet,statistics,contentDetails",
      mine: true
    });
    const item = (profile.items || [])[0];
    if (!item) return res.redirect("/?auth_error=no_channel");
    const session = {
      access_token: token.access_token,
      refresh_token: refreshToken,
      expires_at: Date.now() + Number(token.expires_in || 3600) * 1000,
      channel: {
        id: item.id,
        title: item.snippet && item.snippet.title ? item.snippet.title : "YouTube Kanalı",
        thumbnail: item.snippet && item.snippet.thumbnails && item.snippet.thumbnails.default ? item.snippet.thumbnails.default.url : "",
        customUrl: item.snippet && item.snippet.customUrl ? item.snippet.customUrl : "",
        subscriberCount: item.statistics && item.statistics.subscriberCount ? Number(item.statistics.subscriberCount) : null,
        videoCount: item.statistics && item.statistics.videoCount ? Number(item.statistics.videoCount) : null,
        viewCount: item.statistics && item.statistics.viewCount ? Number(item.statistics.viewCount) : null,
        uploadsPlaylistId: item.contentDetails && item.contentDetails.relatedPlaylists ? item.contentDetails.relatedPlaylists.uploads : null
      }
    };
    saveSession(req, res, session);
    res.redirect("/?connected=1");
  } catch (error) {
    console.error("OAuth callback error:", error.message || error);
    res.redirect("/?auth_error=callback");
  }
});

app.post("/auth/logout", apiLimiter, requireSameOrigin, function (req, res) {
  clearCookie(req, res, COOKIE_NAME);
  res.json({ ok: true });
});

app.get("/api/channel", apiLimiter, requireConnected, async function (req, res) {
  try {
    const data = await withGoogle(req, res, async function (token) {
      const response = await googleGet(token, "channels", { part: "snippet,statistics,contentDetails", mine: true });
      const item = (response.items || [])[0];
      if (!item) return null;
      return {
        id: item.id,
        title: item.snippet.title,
        description: item.snippet.description || "",
        thumbnail: item.snippet.thumbnails && item.snippet.thumbnails.medium ? item.snippet.thumbnails.medium.url : "",
        customUrl: item.snippet.customUrl || "",
        publishedAt: item.snippet.publishedAt,
        subscriberCount: number(item.statistics.subscriberCount),
        viewCount: number(item.statistics.viewCount),
        videoCount: number(item.statistics.videoCount),
        uploadsPlaylistId: item.contentDetails && item.contentDetails.relatedPlaylists ? item.contentDetails.relatedPlaylists.uploads : null
      };
    });
    res.json({ channel: data });
  } catch (error) { apiError(res, error); }
});

app.get("/api/overview", apiLimiter, requireConnected, async function (req, res) {
  try {
    const days = Math.min(90, Math.max(7, Number(req.query.days) || 28));
    const end = new Date();
    const start = new Date();
    start.setUTCDate(start.getUTCDate() - (days - 1));
    const base = { ids: "channel==MINE", startDate: dateString(start), endDate: dateString(end), dimensions: "day", sort: "day", maxResults: days };
    const result = await withGoogle(req, res, async function (token) {
      let rows;
      try {
        rows = await analyticsGet(token, Object.assign({}, base, { metrics: "views,estimatedMinutesWatched,averageViewDuration,subscribersGained,subscribersLost,estimatedRevenue" }));
      } catch (_) {
        rows = await analyticsGet(token, Object.assign({}, base, { metrics: "views,estimatedMinutesWatched,averageViewDuration,subscribersGained,subscribersLost" }));
      }
      let impressions = [];
      try {
        impressions = await analyticsGet(token, Object.assign({}, base, { metrics: "impressions,impressionClickThroughRate" }));
      } catch (_) {}
      const totals = summarizeRows(rows);
      totals.impressions = impressions.reduce(function (sum, row) { return sum + number(row.impressions); }, 0);
      totals.ctr = totals.impressions
        ? impressions.reduce(function (sum, row) { return sum + number(row.impressionClickThroughRate) * number(row.impressions); }, 0) / totals.impressions
        : null;
      return { days: rows, totals: totals, period: { start: dateString(start), end: dateString(end), days: days } };
    });
    res.json(result);
  } catch (error) { apiError(res, error); }
});

app.get("/api/videos", apiLimiter, requireConnected, async function (req, res) {
  try {
    const limit = Math.min(50, Math.max(5, Number(req.query.limit) || 25));
    const result = await withGoogle(req, res, async function (token, session) {
      let playlistId = session.channel && session.channel.uploadsPlaylistId;
      if (!playlistId) {
        const channelData = await googleGet(token, "channels", { part: "contentDetails", mine: true });
        playlistId = channelData.items && channelData.items[0] && channelData.items[0].contentDetails.relatedPlaylists.uploads;
      }
      if (!playlistId) return [];
      const playlist = await googleGet(token, "playlistItems", { part: "snippet,contentDetails", playlistId: playlistId, maxResults: limit });
      const ids = (playlist.items || []).map(function (x) { return x.contentDetails.videoId; }).filter(Boolean);
      if (!ids.length) return [];
      const videos = await googleGet(token, "videos", { part: "snippet,statistics,contentDetails,status", id: ids.join(",") });
      return (videos.items || []).map(function (video) {
        return {
          id: video.id,
          title: video.snippet.title,
          description: video.snippet.description || "",
          publishedAt: video.snippet.publishedAt,
          thumbnail: video.snippet.thumbnails && (video.snippet.thumbnails.medium || video.snippet.thumbnails.default) ? (video.snippet.thumbnails.medium || video.snippet.thumbnails.default).url : "",
          views: number(video.statistics.viewCount),
          likes: number(video.statistics.likeCount),
          comments: number(video.statistics.commentCount),
          duration: video.contentDetails.duration,
          privacyStatus: video.status && video.status.privacyStatus ? video.status.privacyStatus : "unknown"
        };
      }).sort(function (a, b) { return new Date(b.publishedAt) - new Date(a.publishedAt); });
    });
    res.json({ videos: result });
  } catch (error) { apiError(res, error); }
});

app.get("/api/research", apiLimiter, requireConnected, async function (req, res) {
  const query = String(req.query.q || "").trim().slice(0, 100);
  if (query.length < 2) return res.status(400).json({ error: "En az iki karakterlik bir arama yaz." });
  const cached = researchCache.get(query.toLocaleLowerCase("tr"));
  if (cached && cached.expires > Date.now()) return res.json(Object.assign({}, cached.value, { cached: true }));
  try {
    const result = await withGoogle(req, res, async function (token) {
      const search = await googleGet(token, "search", { part: "snippet", type: "video", q: query, maxResults: 15, order: "relevance" });
      const ids = (search.items || []).map(function (item) { return item.id && item.id.videoId; }).filter(Boolean);
      if (!ids.length) return { query: query, videos: [] };
      const stats = await googleGet(token, "videos", { part: "snippet,statistics", id: ids.join(",") });
      const videos = (stats.items || []).map(function (item) {
        return {
          id: item.id,
          title: item.snippet.title,
          channelTitle: item.snippet.channelTitle,
          publishedAt: item.snippet.publishedAt,
          thumbnail: item.snippet.thumbnails && item.snippet.thumbnails.medium ? item.snippet.thumbnails.medium.url : "",
          views: number(item.statistics.viewCount),
          likes: number(item.statistics.likeCount),
          comments: number(item.statistics.commentCount)
        };
      }).sort(function (a, b) { return b.views - a.views; });
      return { query: query, videos: videos };
    });
    researchCache.set(query.toLocaleLowerCase("tr"), { value: result, expires: Date.now() + 10 * 60 * 1000 });
    res.json(result);
  } catch (error) { apiError(res, error); }
});

app.post("/api/seo", apiLimiter, requireSameOrigin, function (req, res) {
  const topic = String(req.body.topic || "").trim().slice(0, 180);
  const keywords = String(req.body.keywords || "").trim().slice(0, 250);
  const format = String(req.body.format || "Uzun video").slice(0, 40);
  if (!topic) return res.status(400).json({ error: "Video konusunu yaz." });
  const words = keywords.split(/[,\n|]+/).map(function (x) { return x.trim(); }).filter(Boolean);
  const cleanTopic = topic.replace(/\s+/g, " ");
  const titles = [
    cleanTopic,
    cleanTopic + " | DJ FeroMeN",
    cleanTopic + " - " + format + " | DJ FeroMeN"
  ];
  const tags = Array.from(new Set(["DJ FeroMeN", "DJ FeroMeN Remix", "Türkçe Remix"].concat(words).concat(cleanTopic.split(/\s+/)))).slice(0, 25);
  const description = cleanTopic + "\n\n" + format + " içeriği DJ FeroMeN kanalında. Beğendiysen yorum bırakmayı ve kanalı takip etmeyi unutma.\n\n" + (words.length ? words.join(" • ") + "\n\n" : "") + "#DJFeroMeN #Remix #Music";
  res.json({ titles: titles, description: description, tags: tags, note: "Bu yerel SEO taslağıdır; canlı arama hacmi veya garanti edilmiş sıralama verisi değildir." });
});

app.get("/api/recommendations", apiLimiter, requireConnected, async function (req, res) {
  try {
    const data = await withGoogle(req, res, async function (token, session) {
      const channel = await googleGet(token, "channels", { part: "snippet,statistics,contentDetails", mine: true });
      const item = (channel.items || [])[0];
      if (!item) return { insights: ["Kanal bilgisi alınamadı."] };
      const uploadId = item.contentDetails.relatedPlaylists.uploads;
      const playlist = await googleGet(token, "playlistItems", { part: "snippet,contentDetails", playlistId: uploadId, maxResults: 20 });
      const ids = (playlist.items || []).map(function (x) { return x.contentDetails.videoId; }).filter(Boolean);
      const videos = ids.length ? await googleGet(token, "videos", { part: "snippet,statistics", id: ids.join(",") }) : { items: [] };
      const list = (videos.items || []).map(function (x) {
        return { id: x.id, title: x.snippet.title, views: number(x.statistics.viewCount), likes: number(x.statistics.likeCount), comments: number(x.statistics.commentCount) };
      }).sort(function (a, b) { return b.views - a.views; });
      const insights = [];
      const subs = number(item.statistics.subscriberCount);
      const views = number(item.statistics.viewCount);
      const count = number(item.statistics.videoCount);
      if (subs > 0) insights.push("Kanalın " + subs.toLocaleString("tr-TR") + " abonesi var. Yeni videolarda ilk 24 saatte gelen abone ve görüntüleme değişimini ayrı izle.");
      if (count > 0) insights.push("Kanalında " + count.toLocaleString("tr-TR") + " video bulunuyor. Eski videoları toplu değiştirmek yerine önce son 10 videoda küçük testler yap.");
      if (list.length >= 5) {
        insights.push("Son 20 videon içinde en yüksek görüntüleme alan içerik: \"" + list[0].title + "\" (" + list[0].views.toLocaleString("tr-TR") + " görüntüleme). Bu videonun konu ve başlık kalıbını yeni içerikte özgün biçimde test et.");
        const tail = list.slice(-5).sort(function (a, b) { return a.views - b.views; })[0];
        insights.push("İzlenmesi daha düşük videolardan biri: \"" + tail.title + "\" (" + tail.views.toLocaleString("tr-TR") + " görüntüleme). Başlık vaadi, kapak okunabilirliği ve ilk 15 saniyeyi karşılaştır.");
      } else {
        insights.push("Karşılaştırmalı değerlendirme için daha fazla video verisi gerekiyor.");
      }
      insights.push("Küçük resimde tek ana odak ve telefonda okunabilen kısa metin kullan; başlıkla aynı vaadi vermesine dikkat et.");
      insights.push("Açıklamanın ilk iki satırında parçanın adı, müzik tarzı ve izleyiciye net bilgi ver. Hashtag sayısını sınırlı tut.");
      return { insights: insights, videos: list, channel: { title: item.snippet.title, subscriberCount: subs, viewCount: views, videoCount: count } };
    });
    res.json(data);
  } catch (error) { apiError(res, error); }
});

app.post("/api/ai", apiLimiter, requireSameOrigin, async function (req, res) {
  const prompt = String(req.body.prompt || "").trim().slice(0, 4000);
  if (!prompt) return res.status(400).json({ error: "Önce bir soru yaz." });
  if (!process.env.GROQ_API_KEY) {
    return res.json({
      mode: "built-in",
      answer: "Dahili analiz modu etkin. Bu sürüm, kanal verilerinden kural tabanlı öneriler çıkarır; serbest metinli üretken AI için sunucuya isteğe bağlı bir Groq API anahtarı eklenmelidir. İlk kontrol: YouTube Analytics bölümündeki izlenme, izlenme süresi, abone artışı ve videolar arası farkları incele. Sorununu daha net bir video veya metin üzerinden sorarsan yerel SEO aracıyla taslak hazırlayabilirsin."
    });
  }
  try {
    const response = await fetch("https://api.groq.com/openai/v1/chat/completions", {
      method: "POST",
      headers: { "Content-Type": "application/json", Authorization: "Bearer " + process.env.GROQ_API_KEY },
      body: JSON.stringify({
        model: process.env.GROQ_MODEL || "openai/gpt-oss-20b",
        temperature: 0.35,
        max_tokens: 850,
        messages: [
          { role: "system", content: "Sen DJ FeroMeN adlı müzik YouTube kanalı için çalışan profesyonel bir YouTube büyüme danışmanısın. Türkçe, net ve ölçülebilir öneriler ver. Metrik yoksa uydurma. Telif hakkı ihlali veya yanıltıcı metadata önerme. Kanalda hiçbir değişiklik yapmadığını ve yalnızca öneri verdiğini unutma." },
          { role: "user", content: prompt }
        ]
      })
    });
    const data = await response.json().catch(function () { return {}; });
    if (!response.ok) return res.status(502).json({ error: "AI sağlayıcısından yanıt alınamadı. API anahtarı ve ücretsiz kullanım sınırını kontrol et." });
    res.json({ mode: "groq", answer: data.choices && data.choices[0] && data.choices[0].message ? data.choices[0].message.content : "AI yanıtı boş döndü." });
  } catch (error) {
    res.status(502).json({ error: "AI servisine bağlanılamadı." });
  }
});

app.get("*", function (_req, res) {
  res.sendFile(process.cwd() + "/public/index.html");
});

app.listen(PORT, "0.0.0.0", function () {
  console.log("DJ FeroMeN YouTube AI Assistant listening on port " + PORT);
  if (!googleConfigured()) console.warn("OAuth not configured yet. Set GOOGLE_CLIENT_ID, GOOGLE_CLIENT_SECRET and SESSION_SECRET.");
});
