const ALLOWED_ORIGIN = "https://terosa2131.github.io";
const cors = {
  "Access-Control-Allow-Origin": ALLOWED_ORIGIN,
  "Access-Control-Allow-Methods": "POST, OPTIONS",
  "Access-Control-Allow-Headers": "Content-Type",
  "Vary": "Origin"
};
export default {
  async fetch(request, env) {
    const origin = request.headers.get("Origin") || "";
    if (origin !== ALLOWED_ORIGIN) return new Response("Forbidden origin", { status: 403 });
    if (request.method === "OPTIONS") return new Response(null, { status: 204, headers: cors });
    const url = new URL(request.url);
    if (url.pathname !== "/ai") return new Response("Not found", { status: 404, headers: cors });
    if (request.method !== "POST") return new Response("Method not allowed", { status: 405, headers: cors });
    if (!env.GEMINI_API_KEY) return Response.json({ error: { message: "GEMINI_API_KEY secret is missing" } }, { status: 503, headers: cors });
    let body;
    try { body = await request.json(); } catch { return Response.json({ error: { message: "Invalid JSON" } }, { status: 400, headers: cors }); }
    if (typeof body.input !== "string" || body.input.length > 16000) return Response.json({ error: { message: "Input must be text up to 16000 characters" } }, { status: 400, headers: cors });
    const model = typeof body.model === "string" && /^gemini-[a-z0-9.-]+$/.test(body.model) ? body.model : "gemini-3.8-flash";
    const upstream = await fetch("https://generativelanguage.googleapis.com/v1beta/interactions", {
      method: "POST",
      headers: { "Content-Type": "application/json", "x-goog-api-key": env.GEMINI_API_KEY },
      body: JSON.stringify({ model, input: body.input })
    });
    const data = await upstream.text();
    return new Response(data, { status: upstream.status, headers: { ...cors, "Content-Type": "application/json", "Cache-Control": "no-store" } });
  }
};