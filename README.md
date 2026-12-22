# DJ FeroMeN — YouTube AI Assistant

A private read-only YouTube analytics and channel optimization workspace.

[![Deploy to Render](https://render.com/images/deploy-to-render-button.svg)](https://render.com/deploy?repo=https://github.com/terosa2131/djFeroMeN/tree/youtube-ai-assistant)

## What it does
- Reads channel profile and recent video statistics through the official YouTube APIs.
- Summarizes the last 28 days of views, watch time, subscriber gains/losses, and estimated revenue when available.
- Searches YouTube for real video examples around a keyword.
- Produces channel improvement suggestions and SEO drafts.
- Never edits, deletes, uploads, schedules, or publishes YouTube content.

## Deploy
Use the Render button above. It selects the youtube-ai-assistant branch and its render.yaml Blueprint. After the initial deploy, follow the OAuth setup in youtube-ai-assistant/README.md.

The free Render instance is suitable for testing and may sleep when idle. The first request after idle can take around a minute to wake up.

## Project source
The complete app lives in youtube-ai-assistant/. The existing DJ FeroMeN website and other project folders are left untouched on the main branch.