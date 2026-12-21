# ASHFALL Unity 3D

This is the Unity-first development branch for the ASHFALL mobile MMORPG.

## Art direction
Use the original Knight Online Mobile screenshots supplied as visual reference for the overall presentation: grounded third-person camera, human-proportioned armored warriors, worn steel and chain mail, muted grass and stone, fortress-scale architecture, readable combat silhouettes and landscape mobile controls. Build original ASHFALL assets and systems; do not extract proprietary files, code, sounds, maps, names or logos from the reference APK.

## Target
- Unity 6 / URP
- Android landscape
- Third-person character controller and camera
- Rigged knight characters with locomotion animation support
- Original medieval fantasy setting

## First playable scene workflow
1. Open the project in Unity 6 with Android Build Support.
2. Allow Package Manager to resolve the Unity glTFast package (`com.unity.cloud.gltfast`).
3. Run **ASHFALL > 01 - Download Free Realistic Knight Models**.
   - Downloads the CC BY 4.0 Plate Armour Knight, Black Knight and Chain Mail Knight models.
   - Attempts to download CC0 stone and grass surface textures from Poly Haven.
   - Imports the models and generates the test scene automatically.
4. Open `Assets/Scenes/ASHFALL_Ardream_Prototype.unity` and press Play.

The scene generator uses the rigged models when present and leaves a clearly named temporary placeholder only if the download/import did not complete.

## Licensing
- vinish.dev knight models: CC BY 4.0; preserve the credit in `Assets/ASHFALL/CREDITS.txt`.
- Poly Haven textures: CC0.
- Do not extract proprietary assets from the supplied reference APK.

## Current status
This branch now contains a Unity scene generator, a free model/texture downloader, rigged knight placement and animation-controller setup. It has **not** yet been opened, compiled, visually verified or tested in Unity on an Android device in this environment. It is not yet a signed APK or a networked MMORPG. Unity Editor + Android Build Support are still required for the actual build and device test.
