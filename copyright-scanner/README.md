# DJ FeroMeN Copyright Scanner — v0.2.0

Turkish responsive single-page web app, designed for DJ FeroMeN with an original black/red interface and workflow inspired by MuteCheck.

## Open
https://terosa2131.github.io/djFeroMeN/copyright-scanner/

## Features
- YouTube, youtu.be, Shorts, Live, Embed and YouTube Music URL parsing.
- Basic YouTube oEmbed preview without an API key.
- Search by song name or URL through YouTube Data API v3.
- Compare up to five related public videos.
- Inspect video license, Content Partner / licensedContent flag and video-level region restrictions.
- Target country, local scan history, personal library, TXT report and copy report.
- Data is stored locally in the visitor's browser.

## API key
Enable YouTube Data API v3 in Google Cloud Console and create an API key. Restrict it by HTTP referrer to your GitHub Pages domain and optionally localhost; restrict APIs to YouTube Data API v3 only. Add it under Settings in the app. Never share the key in chat.

## Copyright / Content ID limits
The app does not access the private YouTube Content ID database or YouTube Studio claims. status.license, contentDetails.licensedContent and contentDetails.regionRestriction are video-level signals returned by YouTube's public API. They do not prove a Content ID match for a particular song, identify every rights holder or establish permission to publish. Verify in YouTube Studio and with license documents.
