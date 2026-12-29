# DJ FeroMeN Vocal Studio (Android)

A minimal Android app build based on the MIT-licensed Demixr mobile source-separation engine.

## What it does
- Select a song stored on the phone.
- Run Demucs v4 (HTDemucs) separation on the device.
- Export the separated stems to local storage.
- No song upload to a cloud service is required for separation.

## Build
The GitHub Actions workflow at `.github/workflows/vocal-studio-android.yml` checks out the upstream MIT project at `demixr/demixr-app` tag `v0.7.0`, changes the Android display name and application ID, and builds an ARM64 release APK.

After the workflow completes, download `DJ-FeroMeN-Vocal-Studio-Android-APK` from the run's **Artifacts** section.

## Important offline note
The separation itself runs locally on the phone. The upstream app downloads its AI model the first time it is used; after that initial model download, separation can run offline. Keep the model available on the device.

## Upstream and license
Engine/application source: https://github.com/demixr/demixr-app  
Upstream release: https://github.com/demixr/demixr-app/releases/tag/v0.7.0  
License: MIT. The upstream copyright and license are retained in the checked-out source used for the build.
