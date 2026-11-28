# AK Speed Racing — Build Guide (GitHub Actions)

How to get a real APK/AAB. Unity Editor is not available in this
sandbox, so the build runs in GitHub Actions with
[game-ci/unity-builder](https://github.com/game-ci/unity-builder)
(Unity **2022.3.62f1**, Android target). The workflows already exist in
`.github/workflows/`.

## 0. Push the project to GitHub

Create a repository (e.g. `ak-speed-racing`) and push this whole folder,
including `.github/workflows/`, `Packages/manifest.json` and
`ProjectSettings/`.

## 1. One-time Unity license activation (Personal, free)

1. In GitHub, go to **Actions > Generate Unity manual activation file
   (.alf) > Run workflow**.
2. Download the `Manual Activation File` artifact (a `.alf` file).
3. Upload it at https://license.unity3d.com/manual — Unity returns a
   `.ulf` license file.
4. In the repository, go to **Settings > Secrets and variables >
   Actions** and add:
   - `UNITY_LICENSE` — the full contents of the `.ulf` file.
   - `UNITY_EMAIL` — your Unity ID email.
   - `UNITY_PASSWORD` — your Unity ID password.

This is needed once per Unity version. The build workflow returns the
license after every run, so the Personal activation limit is not used up.

## 2. Firebase setup (Analytics + Crashlytics)

The code is already in the project (`FirebaseManager`, SDK 14.2.0 via
UPM). Before the first build with Firebase:

1. Create a Firebase project at https://console.firebase.google.com
   (enable Google Analytics).
2. Register the Android app using the FINAL package name — the project
   still has the placeholder `com.example.akspeedracing`; change it
   first (see README.md), because the package name in
   `google-services.json` must match the app exactly.
3. Download `google-services.json` and put it in `Assets/` (the Unity
   project's Assets folder, not a subfolder).
4. The build workflow picks it up automatically — nothing else to
   configure.

Without `google-services.json` the game still runs (Firebase stays off),
but add the file before running the build workflow: the Firebase
Android build step expects it.

## 3. Build the test APK

**Actions > Build Android (APK + AAB) > Run workflow.**
The `build-apk` job builds an **unsigned test APK** and uploads it as the
`AKSpeedRacing-APK` artifact. Download it from the workflow run and
install it on an Android device to test.

## 4. Signed AAB (release, optional)

For the signed AAB job you need an Android keystore. Create one once
(in Android Studio, or with `keytool`), then add these repository
secrets:

- `ANDROID_KEYSTORE_BASE64` — base64 of the `.keystore` file
  (`base64 -w 0 user.keystore`)
- `ANDROID_KEYSTORE_PASS` — keystore password
- `ANDROID_KEYALIAS_NAME` — key alias
- `ANDROID_KEYALIAS_PASS` — key alias password

When these secrets exist, the `build-aab` job runs and uploads the
signed `AKSpeedRacing-AAB` artifact. **Keep the keystore file and its
passwords safe — losing them means you can never update the same Play
Store listing.**

## 5. Before a release build

- Enter your real package name, live AdMob IDs, developer details and
  privacy policy URL in `Assets/StreamingAssets/game_config.json`
  (see README.md). Set `useLiveAdIds` to `true` only for release testing.
- Bump `bundleVersion` / `AndroidBundleVersionCode` in
  `ProjectSettings/ProjectSettings.asset` (and `androidVersionCode` in
  `build-android.yml`) for each new release.
- Test with the test APK first, then do a final check of the signed AAB.

## Local build (if you install Unity)

Install Unity **2022.3.62f1** with Android Build Support, open this
folder, then use the menu **AK Speed Racing > Build Android APK / AAB**,
or run the CLI method in `Assets/Scripts/Editor/BuildScript.cs`.
