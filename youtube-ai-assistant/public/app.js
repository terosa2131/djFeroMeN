const $ = function (id) { return document.getElementById(id); };
let currentOverview = null;
let currentVideos = [];
let currentStatus = null;

function escapeHtml(value) {
  return String(value === null || value === undefined ? "" : value).replace(/[&<>"']/g, function (ch) {
    return { "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;" }[ch];
  });
}
function number(value) {
  const n = Number(value);
  return Number.isFinite(n) ? n : 0;
}
function formatNumber(value) {
  return number(value).toLocaleString("tr-TR", { maximumFractionDigits: 0 });
}
function formatHours(minutes) {
  const hours = number(minutes) / 60;
  return hours.toLocaleString("tr-TR", { maximumFractionDigits: 1 }) + " sa";
}
function formatDate(value) {
  if (!value) return "—";
  const d = new Date(value);
  return Number.isNaN(d.getTime()) ? "—" : d.toLocaleDateString("tr-TR", { day: "2-digit", month: "short", year: "numeric" });
}
function toast(message) {
  const element = $("toast");
  element.textContent = message;
  element.classList.add("show");
  window.clearTimeout(toast.timer);
  toast.timer = window.setTimeout(function () { element.classList.remove("show"); }, 2300);
}
async function api(url, options) {
  const response = await fetch(url, Object.assign({ credentials: "same-origin", headers: { "Content-Type": "application/json" } }, options || {}));
  const data = await response.json().catch(function () { return {}; });
  if (!response.ok) {
    const error = new Error(data.error || "İstek tamamlanamadı.");
    error.status = response.status;
    throw error;
  }
  return data;
}
function showView(name) {
  document.querySelectorAll(".view").forEach(function (section) {
    section.classList.toggle("active", section.id === "view-" + name);
  });
  document.querySelectorAll("[data-view]").forEach(function (button) {
    button.classList.toggle("active", button.dataset.view === name);
  });
  const labels = { dashboard: "Genel Bakış", research: "Anahtar Kelime Araştırma", advisor: "AI Danışman", seo: "SEO Atölyesi" };
  $("crumbLabel").textContent = labels[name] || "Genel Bakış";
  window.scrollTo({ top: 0, behavior: "smooth" });
}
function setConnection(connected, text) {
  $("connectionDot").className = "status-dot " + (connected ? "connected" : "offline");
  $("connectionText").textContent = text;
}
function setChannel(channel) {
  $("channelStrip").classList.remove("hidden");
  $("channelImage").src = channel.thumbnail || "";
  $("channelName").textContent = channel.title || "YouTube Kanalı";
  $("channelSubline").textContent = formatNumber(channel.subscriberCount) + " abone · " + formatNumber(channel.videoCount) + " video · " + formatNumber(channel.viewCount) + " görüntüleme";
  $("avatarButton").textContent = (channel.title || "F").slice(0, 1).toLocaleUpperCase("tr");
}
function clearChannel() {
  $("channelStrip").classList.add("hidden");
  $("metricViews").textContent = "—";
  $("metricWatch").textContent = "—";
  $("metricSubs").textContent = "—";
  $("metricCtr").textContent = "—";
  $("metricRevenue").textContent = "—";
  $("videoRows").innerHTML = '<tr><td colspan="5" class="table-empty">Kanalı bağladığında son videolar burada görünecek.</td></tr>';
  $("insightList").innerHTML = '<div class="empty-state">Kanal verisi bekleniyor.</div>';
  $("auditList").innerHTML = '<div class="empty-state">Kanal verisi bekleniyor.</div>';
  $("chartEmpty").classList.remove("hidden");
  const canvas = $("viewsChart");
  const ctx = canvas.getContext("2d");
  ctx.clearRect(0, 0, canvas.width, canvas.height);
}
function renderOverview(data) {
  currentOverview = data;
  const totals = data.totals || {};
  $("metricViews").textContent = formatNumber(totals.views);
  $("metricWatch").textContent = formatHours(totals.minutes);
  $("metricSubs").textContent = (number(totals.netSubscribers) > 0 ? "+" : "") + formatNumber(totals.netSubscribers);
  $("subsDetail").textContent = "+" + formatNumber(totals.gained) + " kazanılan · −" + formatNumber(totals.lost) + " kaybedilen";
  $("metricCtr").textContent = totals.ctr === null || totals.ctr === undefined ? "—" : (number(totals.ctr) * 100).toLocaleString("tr-TR", { maximumFractionDigits: 2 }) + "%";
  $("metricRevenue").textContent = totals.revenue === null || totals.revenue === undefined ? "—" : new Intl.NumberFormat("en-US", { style: "currency", currency: "USD", maximumFractionDigits: 2 }).format(number(totals.revenue));
  const start = data.period && data.period.start ? formatDate(data.period.start) : "";
  const end = data.period && data.period.end ? formatDate(data.period.end) : "";
  $("periodLabel").textContent = start && end ? start + " — " + end : "SON 28 GÜN";
  drawChart(data.days || []);
}
function drawChart(rows) {
  const canvas = $("viewsChart");
  const empty = $("chartEmpty");
  if (!rows.length) {
    empty.classList.remove("hidden");
    return;
  }
  empty.classList.add("hidden");
  const rect = canvas.getBoundingClientRect();
  const ratio = window.devicePixelRatio || 1;
  canvas.width = Math.max(1, Math.floor(rect.width * ratio));
  canvas.height = Math.max(1, Math.floor(rect.height * ratio));
  const ctx = canvas.getContext("2d");
  ctx.scale(ratio, ratio);
  const width = rect.width;
  const height = rect.height;
  const pad = { left: 35, right: 12, top: 15, bottom: 29 };
  const plotW = width - pad.left - pad.right;
  const plotH = height - pad.top - pad.bottom;
  const values = rows.map(function (row) { return number(row.views); });
  const max = Math.max.apply(null, values.concat([1]));
  ctx.font = "9px DM Sans, Arial";
  ctx.textBaseline = "middle";
  for (let i = 0; i <= 3; i++) {
    const y = pad.top + plotH * i / 3;
    ctx.strokeStyle = "#272c35";
    ctx.lineWidth = 1;
    ctx.beginPath();
    ctx.moveTo(pad.left, y);
    ctx.lineTo(width - pad.right, y);
    ctx.stroke();
    ctx.fillStyle = "#707986";
    ctx.textAlign = "right";
    ctx.fillText(formatAxis(max * (1 - i / 3)), pad.left - 8, y);
  }
  const points = values.map(function (value, i) {
    return { x: pad.left + (values.length <= 1 ? 0 : i * plotW / (values.length - 1)), y: pad.top + plotH - (value / max) * plotH };
  });
  if (points.length > 1) {
    const gradient = ctx.createLinearGradient(0, pad.top, 0, pad.top + plotH);
    gradient.addColorStop(0, "rgba(240,68,82,.28)");
    gradient.addColorStop(1, "rgba(240,68,82,0)");
    ctx.beginPath();
    ctx.moveTo(points[0].x, pad.top + plotH);
    points.forEach(function (p) { ctx.lineTo(p.x, p.y); });
    ctx.lineTo(points[points.length - 1].x, pad.top + plotH);
    ctx.closePath();
    ctx.fillStyle = gradient;
    ctx.fill();
    ctx.beginPath();
    points.forEach(function (p, i) { if (i === 0) ctx.moveTo(p.x, p.y); else ctx.lineTo(p.x, p.y); });
    ctx.strokeStyle = "#f04452";
    ctx.lineWidth = 2;
    ctx.stroke();
  }
  const labelCount = Math.min(5, rows.length);
  for (let i = 0; i < labelCount; i++) {
    const index = Math.round(i * (rows.length - 1) / Math.max(1, labelCount - 1));
    const d = rows[index].day || "";
    ctx.fillStyle = "#77808d";
    ctx.textAlign = i === 0 ? "left" : (i === labelCount - 1 ? "right" : "center");
    ctx.fillText(d.slice(5), points[index].x, height - 11);
  }
}
function formatAxis(value) {
  if (value >= 1000000) return (value / 1000000).toLocaleString("tr-TR", { maximumFractionDigits: 1 }) + "M";
  if (value >= 1000) return (value / 1000).toLocaleString("tr-TR", { maximumFractionDigits: 1 }) + "K";
  return Math.round(value).toString();
}
function renderVideos(videos) {
  currentVideos = videos || [];
  if (!currentVideos.length) {
    $("videoRows").innerHTML = '<tr><td colspan="5" class="table-empty">Görüntülenecek video bulunamadı.</td></tr>';
    return;
  }
  $("videoRows").innerHTML = currentVideos.map(function (video) {
    const id = /^[A-Za-z0-9_-]{6,20}$/.test(video.id || "") ? video.id : "";
    const thumb = video.thumbnail || (id ? "https://i.ytimg.com/vi/" + id + "/mqdefault.jpg" : "");
    return '<tr><td><div class="video-cell"><img src="' + escapeHtml(thumb) + '" alt=""><a href="https://www.youtube.com/watch?v=' + encodeURIComponent(id) + '" target="_blank" rel="noopener noreferrer">' + escapeHtml(video.title) + '</a></div></td><td>' + formatDate(video.publishedAt) + '</td><td>' + formatNumber(video.views) + '</td><td>' + formatNumber(video.likes) + '</td><td>' + formatNumber(video.comments) + '</td></tr>';
  }).join("");
}
function renderInsights(items) {
  const list = (items || []).slice(0, 6);
  $("insightList").innerHTML = list.length ? list.map(function (text, index) {
    return '<div class="insight-item"><span class="insight-mark">' + (index + 1) + '</span><p>' + escapeHtml(text) + '</p></div>';
  }).join("") : '<div class="empty-state">Henüz öneri bulunamadı.</div>';
}
function renderAudit(items) {
  $("auditList").innerHTML = (items || []).map(function (text, index) {
    return '<div class="audit-item"><span class="audit-number">' + String(index + 1).padStart(2, "0") + '</span><p>' + escapeHtml(text) + '</p></div>';
  }).join("") || '<div class="empty-state">Analiz sonucu bulunamadı.</div>';
}
async function loadDashboard() {
  const responses = await Promise.allSettled([api("/api/channel"), api("/api/overview?days=28"), api("/api/videos?limit=25"), api("/api/recommendations")]);
  const channelResponse = responses[0];
  if (channelResponse.status === "fulfilled" && channelResponse.value.channel) setChannel(channelResponse.value.channel);
  else if (channelResponse.status === "rejected") throw channelResponse.reason;
  if (responses[1].status === "fulfilled") renderOverview(responses[1].value);
  else toast(responses[1].reason.message);
  if (responses[2].status === "fulfilled") renderVideos(responses[2].value.videos);
  else toast(responses[2].reason.message);
  if (responses[3].status === "fulfilled") {
    renderInsights(responses[3].value.insights);
    renderAudit(responses[3].value.insights);
  } else renderInsights(["Kanal verisi alındı; öneri analizi şu anda tamamlanamadı."]);
}
async function init() {
  try {
    currentStatus = await api("/api/status");
    if (currentStatus.connected) {
      setConnection(true, "YouTube bağlı");
      $("connectBanner").classList.add("hidden");
      await loadDashboard();
      $("aiMode").textContent = currentStatus.aiAvailable ? "AI API BAĞLI" : "DAHİLİ MOD";
    } else {
      setConnection(false, "YouTube bağlı değil");
      clearChannel();
      $("connectBanner").classList.remove("hidden");
      if (!currentStatus.configured) {
        $("setupHint").textContent = "Google OAuth ayarları henüz sunucuya eklenmedi.";
        $("connectButton").disabled = true;
        $("connectButton").title = "Önce sunucu ayarları tamamlanmalı.";
      } else {
        $("setupHint").textContent = "Google hesabınla salt-okunur bağlantı kur.";
        $("connectButton").disabled = false;
      }
    }
  } catch (error) {
    setConnection(false, "Bağlantı hatası");
    toast(error.message);
  }
  const params = new URLSearchParams(window.location.search);
  if (params.get("connected") === "1") toast("YouTube kanalı güvenle bağlandı.");
  if (params.get("auth_error")) {
    const messages = { state: "Google güvenlik doğrulaması başarısız.", cancelled: "Google bağlantısı iptal edildi.", missing_code: "Google yetkilendirme kodu gelmedi.", missing_refresh: "Yenileme izni alınamadı. Google hesap erişimlerini sıfırlayıp yeniden bağla.", no_channel: "Bu Google hesabında erişilebilir bir YouTube kanalı bulunamadı.", callback: "Google bağlantısı tamamlanamadı. OAuth ayarlarını kontrol et." };
    toast(messages[params.get("auth_error")] || "Google bağlantısı başarısız.");
  }
  if (params.has("connected") || params.has("auth_error")) history.replaceState({}, "", "/");
}
document.querySelectorAll("[data-view]").forEach(function (button) {
  button.addEventListener("click", function () { showView(button.dataset.view); });
});
$("connectButton").addEventListener("click", function () { window.location.href = "/auth/google"; });
$("refreshButton").addEventListener("click", async function () {
  $("refreshButton").disabled = true;
  try { await loadDashboard(); toast("Kanal verileri yenilendi."); }
  catch (error) { toast(error.message); if (error.status === 401) init(); }
  $("refreshButton").disabled = false;
});
$("avatarButton").addEventListener("click", async function () {
  if (!currentStatus || !currentStatus.connected) return toast("Önce YouTube kanalını bağla.");
  if (!window.confirm("YouTube bağlantısını bu tarayıcıdan kaldırmak istiyor musun?")) return;
  try {
    await api("/auth/logout", { method: "POST", body: JSON.stringify({}) });
    currentStatus.connected = false;
    clearChannel();
    setConnection(false, "YouTube bağlı değil");
    $("connectBanner").classList.remove("hidden");
    $("connectButton").disabled = !currentStatus.configured;
    toast("Bağlantı kaldırıldı.");
  } catch (error) { toast(error.message); }
});
$("researchButton").addEventListener("click", async function () {
  const query = $("researchInput").value.trim();
  if (query.length < 2) return toast("En az iki karakterlik bir arama yaz.");
  $("researchButton").disabled = true;
  $("researchResults").innerHTML = '<div class="empty-state large">YouTube arama sonuçları inceleniyor…</div>';
  try {
    const data = await api("/api/research?q=" + encodeURIComponent(query));
    $("researchSummary").classList.remove("hidden");
    $("researchSummary").textContent = data.videos.length + " video örneği bulundu. Görüntüleme sayıları arama sonuçlarından alınır; arama hacmi değildir." + (data.cached ? " (Önbellekten)" : "");
    $("researchResults").innerHTML = data.videos.length ? data.videos.map(function (video) {
      const id = /^[A-Za-z0-9_-]{6,20}$/.test(video.id || "") ? video.id : "";
      return '<article class="research-card"><img src="' + escapeHtml(video.thumbnail || "") + '" alt=""><div class="research-card-copy"><a href="https://www.youtube.com/watch?v=' + encodeURIComponent(id) + '" target="_blank" rel="noopener noreferrer">' + escapeHtml(video.title) + '</a><p>' + escapeHtml(video.channelTitle) + '</p><p>' + formatNumber(video.views) + ' görüntüleme · ' + formatDate(video.publishedAt) + '</p></div></article>';
    }).join("") : '<div class="empty-state large">Bu aramayla video bulunamadı.</div>';
  } catch (error) {
    $("researchResults").innerHTML = '<div class="empty-state large">' + escapeHtml(error.message) + '</div>';
  }
  $("researchButton").disabled = false;
});
$("researchInput").addEventListener("keydown", function (event) {
  if (event.key === "Enter") $("researchButton").click();
});
$("runAuditButton").addEventListener("click", async function () {
  $("runAuditButton").disabled = true;
  $("auditList").innerHTML = '<div class="empty-state">Kanal denetimi çalışıyor…</div>';
  try {
    const data = await api("/api/recommendations");
    renderAudit(data.insights);
    renderInsights(data.insights);
    toast("Kanal önerileri yenilendi.");
  } catch (error) { $("auditList").innerHTML = '<div class="empty-state">' + escapeHtml(error.message) + '</div>'; }
  $("runAuditButton").disabled = false;
});
$("askAdvisorButton").addEventListener("click", async function () {
  const prompt = $("advisorPrompt").value.trim();
  if (!prompt) return toast("Önce danışmana bir soru yaz.");
  $("askAdvisorButton").disabled = true;
  $("advisorAnswer").classList.remove("hidden");
  $("advisorAnswer").textContent = "Yanıt hazırlanıyor…";
  try {
    const data = await api("/api/ai", { method: "POST", body: JSON.stringify({ prompt: prompt }) });
    $("advisorAnswer").textContent = data.answer || "Yanıt boş döndü.";
    $("aiMode").textContent = data.mode === "groq" ? "AI API BAĞLI" : "DAHİLİ MOD";
  } catch (error) { $("advisorAnswer").textContent = error.message; }
  $("askAdvisorButton").disabled = false;
});
$("makeSeoButton").addEventListener("click", async function () {
  const topic = $("seoTopic").value.trim();
  if (!topic) return toast("Video veya parça adını yaz.");
  $("makeSeoButton").disabled = true;
  try {
    const data = await api("/api/seo", { method: "POST", body: JSON.stringify({ topic: topic, keywords: $("seoKeywords").value, format: $("seoFormat").value }) });
    const blocks = [
      { title: "Başlık seçenekleri", text: data.titles.join("\n") },
      { title: "Açıklama", text: data.description },
      { title: "Etiketler", text: data.tags.join(", ") }
    ];
    $("seoResults").className = "";
    $("seoResults").innerHTML = blocks.map(function (block, index) {
      return '<div class="seo-result"><div class="seo-result-head"><span>' + escapeHtml(block.title) + '</span><button class="copy-btn" data-copy-index="' + index + '">Kopyala</button></div><pre>' + escapeHtml(block.text) + '</pre></div>';
    }).join("") + '<p class="helper-text">' + escapeHtml(data.note) + '</p>';
    document.querySelectorAll("[data-copy-index]").forEach(function (button) {
      button.addEventListener("click", function () { navigator.clipboard.writeText(blocks[Number(button.dataset.copyIndex)].text).then(function () { toast("Panoya kopyalandı."); }).catch(function () { toast("Kopyalama başarısız."); }); });
    });
  } catch (error) { toast(error.message); }
  $("makeSeoButton").disabled = false;
});
window.addEventListener("resize", function () { if (currentOverview) drawChart(currentOverview.days || []); });
init();
