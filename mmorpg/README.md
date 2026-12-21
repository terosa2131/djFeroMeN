# ASHFALL — Shards of the Forgotten

An original browser-first MMORPG prototype. This is an independent project inspired by broad MMORPG conventions (classes, leveling, quests, monsters, loot and faction PvP); it does not use Knight Online code, art, maps, names, music or other proprietary assets.

## Play
If GitHub Pages is enabled for the parent repository, open:
https://terosa2131.github.io/djFeroMeN/mmorpg/

The first playable slice is a 3D browser prototype:
- Third-person/isometric-style 3D frontier scene (Three.js)
- Keyboard movement (WASD), mouse attack, potion and skill
- Touch joystick and action buttons for phones
- Enemy pursuit and combat, health/mana, XP, level-up, gold
- Starter quest, inventory/map panels
- Responsive layout

## Current limitations
This commit is a **single-player client prototype**, not yet a persistent online MMORPG. It has no account system, authoritative server, shared world, database, trading, clan system or real mobile package. Those are explicit next milestones; the UI must not imply that multiplayer is already live.

## Technical direction
- Client: Three.js (WebGL; mobile-friendly quality scaling)
- Realtime server: Node.js + Colyseus authoritative rooms over WebSockets
- Persistence: PostgreSQL for accounts/characters/items/quests; Redis only when needed for presence, queues or multi-process coordination
- Web delivery: GitHub Pages for static client or another static host
- Android: package the same web client with Capacitor after touch UX and performance are stable

## Roadmap
1. **Playable vertical slice** — movement, combat, enemy AI, starter quest, mobile controls. (Initial prototype)
2. **Online foundation** — Colyseus server, server-authoritative movement/combat, room/shard model, reconnect handling.
3. **Persistence** — account auth, character creation, inventory, equipment, quests and save/load.
4. **MMORPG loops** — classes (Warrior, Rogue, Mage, Priest), skill trees, drops, crafting, NPC vendors, party and guild.
5. **PvP** — two original factions, safe zones, contested frontier, battlegrounds and anti-cheat validation.
6. **Mobile polish** — touch targeting, camera controls, UI scaling, battery/performance profiles, Capacitor Android build.
7. **Operations** — logs, metrics, backups, rate limits, moderation, abuse protection and load tests.

## Free-tier reality
A static browser client can be hosted cheaply or free. A true always-online multiplayer game needs a running server and persistent database; free hosting tiers may sleep, impose bandwidth/build limits or change terms. We will use free/open-source software where possible, but cannot promise permanent free 24/7 hosting or production-scale capacity.

## Sources
- Knight Online official overview (reference for genre conventions only): https://www.nttgame.com/knight/tr/landingsite/glanding/19
- Phaser docs (HTML5 game framework; 2D-first): https://www.phaser.io/oss/docs
- Three.js / MDN browser 3D guide: https://developer.mozilla.org/en-US/docs/Games/Techniques/3D_on_the_web/Building_up_a_basic_demo_with_Three.js
- Colyseus docs (authoritative multiplayer rooms and state sync): https://docs.colyseus.io/
- Capacitor docs (web-first Android packaging): https://capacitorjs.com/docs
