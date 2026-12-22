# DJ FeroMeN YouTube AI Assistant

A private, read-only YouTube channel analysis dashboard. It never uploads, edits, deletes, schedules, or publishes videos.

## Stack
- Node.js 20+ and Express
- Google OAuth 2.0 authorization-code flow
- YouTube Data API v3 + YouTube Analytics API
- Responsive vanilla HTML/CSS/JS dashboard
- Optional Groq-compatible AI endpoint; built-in heuristic insights work without an AI key

## Run locally
1. Install Node.js 20 or newer.
2. Copy `.env.example` to `.env` and fill in the Google OAuth values.
3. In Google Cloud, enable **YouTube Data API v3** and **YouTube Analytics API**.
4. Create a Web application OAuth client. Add `http://localhost:3000/auth/google/callback` as an authorized redirect URI for local use.
5. Set `GOOGLE_REDIRECT_URI=http://localhost:3000/auth/google/callback` and `APP_BASE_URL=http://localhost:3000`.
6. Generate a strong `SESSION_SECRET` (at least 32 random characters).
7. Run `npm install` and `npm start`, then open `http://localhost:3000`.

## Deploy on Render (free tier for testing)
[![Deploy to Render](https://render.com/images/deploy-to-render-button.svg)](https://render.com/deploy?repo=https://github.com/terosa2131/djFeroMeN/tree/youtube-ai-assistant)

Click the button above, review the service, and approve the deployment. The Blueprint selects the `youtube-ai-assistant` branch and `youtube-ai-assistant` root directory.
- Root Directory: `youtube-ai-assistant`
- Runtime: Node
- Build Command: `npm install`
- Start Command: `npm start`
- Health Check Path: `/health`

After the first deploy, copy the service URL, then set these Render environment variables:
- `GOOGLE_CLIENT_ID`
- `GOOGLE_CLIENT_SECRET`
- `GOOGLE_REDIRECT_URI` = `https://YOUR-SERVICE.onrender.com/auth/google/callback`
- `APP_BASE_URL` = `https://YOUR-SERVICE.onrender.com`
- `SESSION_SECRET` = a unique random value (never commit it)
- `GROQ_API_KEY` is optional

Save the variables and redeploy. Add the redirect URI above to the OAuth client's **Authorized redirect URIs** in Google Cloud.

## Google OAuth consent setup
For a personal test, configure the consent screen as External / Testing and add the Google account that owns the YouTube channel as a test user. Google shows a test-app warning. While the app remains in Testing, Google authorizations and refresh tokens for these YouTube scopes expire after 7 days; this is a Google policy, not an app bug. A longer-lived production setup can require Google's verification process.

Requested scopes are read-only:
- `youtube.readonly`
- `yt-analytics.readonly`
- `yt-analytics-monetary.readonly`

Revenue metrics are displayed only when the channel/account is eligible and Google returns them.

## Security
- Google client secrets and the session encryption secret live only in Render/local environment variables.
- OAuth tokens are encrypted in an HttpOnly, Secure (on HTTPS), SameSite=Lax cookie; they are never sent to browser JavaScript or written to the repository.
- OAuth state is checked on callback. API calls are rate-limited.
- The app requests no YouTube write permissions. The dashboard offers analysis and recommendations only.
- Do not share `.env`, OAuth client secrets, session secrets, or exported browser cookies.

## Quota notes
YouTube Data API has daily quota limits. Keyword research uses `search.list`, which has its own 100-calls-per-day default bucket. Use it deliberately rather than repeatedly refreshing searches.

## Current scope
Channel profile, 28-day analytics, recent videos, keyword/search snapshots, and rule-based recommendations. Thumbnail CTR/impressions are not returned by the standard channel metrics used here, so that card stays blank rather than inventing a value; add a YouTube Studio CSV import in a later version if required. The optional Groq integration is disabled unless an API key is configured. Provider free limits and availability are controlled by that provider.