# ASHFALL asset manifest and art direction

## Visual target
ASHFALL uses the supplied Knight Online Mobile screenshots as visual direction, not as extractable game assets:
- grounded third-person camera behind a human-proportioned warrior
- steel plate, chain mail, leather and cloth materials; worn metal rather than plastic shine
- muted grass, stone, fortress architecture and readable silhouettes
- restrained weapon VFX and a classic MMORPG combat presentation
- landscape mobile controls sized for thumbs
- no cartoon characters, toy proportions, voxel look or exaggerated low-poly shapes

The game must have its own names, models, textures, maps, UI, lore and animations. Do not copy proprietary Knight Online code, characters, logos, maps, sound or extracted APK assets.

## Character models: free, commercial use with attribution
- Plate Armour Knight, Black Knight, Chain Mail Knight by vinish.dev
- Source: https://vinish.dev/free-3d-models/knights
- License: Creative Commons Attribution 4.0 International (CC BY 4.0)
- Rigged and animated; source page lists approximately 15.8k–31.5k triangles and Idle/Walk/Run clips.
- Required credit: "Plate Armour Knight", "Black Knight" and "Chain Mail Knight" by vinish.dev (https://vinish.dev/free-3d-models/), CC BY 4.0.
- The Unity Editor downloader is in Assets/Editor/ASHFALLArtBootstrapper.cs.

## CC0 environment sources
- Kenney Castle Kit: https://kenney-assets.itch.io/castle-kit
  - CC0 1.0 Universal; 70+ castle/siege models; OBJ, FBX and glTF.
- Poly Haven: https://polyhaven.com/
  - Models, PBR textures and HDRIs are CC0. If using the live Poly Haven API in tools, include a clear "Powered by Poly Haven" credit and a unique User-Agent per its API terms.
- Quaternius Animated Knight Pack: https://quaternius.com/packs/knightcharacter.html
  - CC0 but stylized/low-poly; not part of the final hero art direction.

## Import / setup
1. Open the Unity 6 project with Android Build Support installed.
2. Ensure the Unity glTFast package (com.unity.cloud.gltfast) is resolved.
3. Run ASHFALL > 01 - Download Free Realistic Knight Models.
4. Run ASHFALL > 02 - Build Knight Mobile Style Scene.

## Important status
This repository contains a Unity scene generator and an asset bootstrapper. It is not yet a compiled, rendered or device-tested APK. The Unity Editor is required to import the GLB models and make the Android build.
