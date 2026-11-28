# AK Speed Racing — Unity 3D Android Racing Game

A complete, fully playable 3D arcade racing game for Android, built with
Unity 2022.3 LTS (target **2022.3.62f1**, the latest 2022.3 LTS, so Android
target API 35 is supported).

**What it is:** endless 3D racing + 20 missions, 6 selectable cars, garage
with upgrades, traffic, obstacles, coins, nitro, daily rewards,
13 achievements, auto-save, offline play, AdMob (interstitial /
rewarded — NO banner ads, user decision 2026-11-28) with UMP consent,
privacy + settings screens. Firebase Analytics + Crashlytics are wired
in (see below); they stay off until `google-services.json` is added.
**No audio in the first build** — the audio architecture is ready for
clips later.

## Open the project

1. Install **Unity 2022.3.62f1 (LTS)** with the **Android Build Support**
   module (IL2CPP + Android SDK/NDK).
2. Open this folder in Unity Hub. On first open, Unity resolves packages
   from OpenUPM (see below) and imports the project.
3. Open `Assets/Scenes/MainMenu.unity` and press Play. The game starts on
   the Splash screen, then the Main Menu.

## AdMob setup (Google Mobile Ads Unity plugin, v10.5.0)

The plugin is installed through **OpenUPM** — this is the official UPM
route. `Packages/manifest.json` already contains:

```json
{
  "dependencies": { "com.google.ads.mobile": "10.5.0" },
  "scopedRegistries": [
    { "name": "OpenUPM", "url": "https://package.openupm.com",
      "scopes": ["com.google"] }
  ]
}
```

Unity resolves it automatically on first open (internet required once).

**Fallback:** if OpenUPM is unavailable, download the `.unitypackage`
from the official releases page —
https://github.com/googleads/googleads-mobile-unity/releases — and import
it via `Assets > Import Package > Custom Package`, then remove the
`com.google.ads.mobile` line from `Packages/manifest.json`.

The game ships with **Google's official test ad units only**. Live ads are
never used until you enter your own IDs.

## Firebase setup (Analytics + Crashlytics, SDK 14.2.0)

`Packages/manifest.json` already contains the Firebase Unity SDK
(`com.google.firebase.app`, `.analytics`, `.crashlytics`, all 14.2.0)
from Google's UPM registry (`https://packages.google.com`). Unity
resolves it automatically on first open (internet required once).

`FirebaseManager` (`Assets/Scripts/Core/FirebaseManager.cs`) initialises
Firebase at startup, next to the ads. It logs `game_start`,
`mission_complete`, `interstitial_shown` and `rewarded_earned`, sets the
`selected_car` user property, and enables Crashlytics — **only after**
Firebase initialises successfully.

**Without `google-services.json` the game still runs fine:** Firebase
reports itself unavailable, `FirebaseManager` logs a warning, and
Analytics + Crashlytics simply stay off. Gameplay and ads are unaffected.

To finish the setup (needs the FINAL package name — the project still
uses the placeholder `com.example.akspeedracing`, see below):

1. Create a Firebase project at https://console.firebase.google.com
   (enable Google Analytics when asked — Crashlytics works best with it).
2. Register the Android app with the final package name, then download
   `google-services.json` and drop it in `Assets/`.
3. Reopen the project in Unity and build — see `BUILD_GUIDE.md`.

**Fallback:** if the UPM registry is unavailable, download the
`.unitypackage` files from
https://github.com/firebase/firebase-unity-sdk/releases and import
`FirebaseApp`, `FirebaseAnalytics` and `FirebaseCrashlytics` via
`Assets > Import Package > Custom Package`, then remove the three
`com.google.firebase.*` lines from `Packages/manifest.json`.

## Configure your own IDs (manual — nothing is invented)

Edit **`Assets/StreamingAssets/game_config.json`** (or the same fields in
`Assets/Scripts/Config/GameConfig.cs`):

| Field | What to enter |
|---|---|
| `liveAdmobAppId` | Your AdMob App ID (also set it in the AdMob plugin settings: `Assets > Google Mobile Ads > Settings`) |
| `liveBannerAdUnitId` | Your banner ad unit ID — unused while banner ads are off (`enableBannerAds: false`) |
| `liveInterstitialAdUnitId` | Your interstitial ad unit ID |
| `liveRewardedAdUnitId` | Your rewarded ad unit ID |
| `useLiveAdIds` | Set to `true` only after entering the live IDs above |
| `packageName` | Your package name — **PLACEHOLDER `com.example.akspeedracing` — MUST CHANGE** (also in `ProjectSettings/ProjectSettings.asset`, field `applicationIdentifier.Android`) |
| `developerName`, `developerEmail`, `supportEmail` | Your developer identity — empty placeholders |
| `websiteUrl`, `privacyPolicyUrl` | Your website / published privacy policy URL — empty placeholders |

Until `useLiveAdIds` is `true` and the live fields are filled, the game
uses only Google's public test IDs:
interstitial `ca-app-pub-3940256099942544/1033173712`,
rewarded `ca-app-pub-3940256099942544/5224354917`,
test App ID `ca-app-pub-3940256099942544~3347511713`.
(Banner test ID `ca-app-pub-3940256099942544/6300978111` is unused —
banner ads are off.)

## Build an APK / AAB

**In the Unity Editor:** `AK Speed Racing > Build Android APK` (or AAB)
from the top menu. Output goes to `Builds/Android/`.

**From the command line:**

```
Unity -quit -batchmode -projectPath . -executeMethod AKSpeedRacing.BuildScript.BuildAndroidAAB
```

**CI (GitHub Actions):** build with
[game-ci/unity-builder](https://github.com/game-ci/unity-builder)
(Unity 2022.3.62f1, Android target). That route needs a Unity license
activation in the workflow (a Unity Personal license serial, or a
license file from `game-ci/unity-activate`), plus the Android SDK/NDK
that the game-ci image provides. The workflow must run the UMP/AdMob
setup with your live IDs before building a release. No APK/AAB can be
produced in a plain sandbox — Unity Editor is not installed here, and
**no APK/AAB is included in this delivery for that reason**.

## How the game is put together

- **Two scenes only** (`Assets/Scenes/MainMenu.unity`, `Assets/Scenes/Race.unity`).
  They are thin bootstraps (camera, light, manager objects). Everything
  else — all 15 UI screens, the road, cars, traffic, coins — is built at
  runtime by code, so the scenes stay small and deterministic.
- **UI:** `UIManager` builds the full Canvas in code (Splash, Main Menu,
  Play Menu, Garage, Car Selection, Mission Selection, Race HUD, Pause,
  Game Over, Level Complete, Rewards, Settings, Privacy Policy, About,
  Contact Us).
- **Cars:** procedural 3D models from primitives (`CarModelBuilder`) —
  no FBX models in the first build, by design. 6 cars, spinning/steering
  wheels, spoiler, headlights, brake lights, nitro flames.
- **Track:** pooled endless 3-lane road (`TrackGenerator`) with buildings,
  trees, mountains, drifting clouds, day/night cycle, fog and optional rain
  with wet-road gloss.
- **Effects:** particles in code (smoke, sparks, confetti, coin bursts),
  camera shake, nitro FOV kick — no post-processing packages.
- **Ads:** `AdManager` (UMP consent → MobileAds init → interstitial
  only at natural breaks with cooldown, rewarded only via the official
  reward callback; banner ads disabled). Nothing is shown unless loaded.
- **Save:** JSON in `Application.persistentDataPath/save.json`, auto-saved
  on every change.
- **Regenerate scenes:** `python3 Tools/generate_scenes.py` (deterministic
  GUIDs, registry in `Tools/guid_registry.json`).
- **Verify in-sandbox:** `python3 Tools/verify_project.py`.

## Known limits (first build)

- No audio files and no audio clips — `AudioManager` is an architecture
  stub with TODOs; add your own clips later.
- Cars are procedural primitives, not FBX models.
- No real Unity compile/run or APK build was possible in this sandbox —
  see `BUILD_NOTES.md` for exactly what was and was not verified.
- The project was **not** opened in Unity here; open it in Unity
  2022.3.62f1 and fix any import-time warnings before your first build.
