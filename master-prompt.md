# AK Speed Racing — Master Prompt

**Project:** AK Speed Racing
**Ordered:** 2026-11-27 ~23:32 PKT
**Start:** 2026-11-28 09:00 PKT (scheduled — user order: "Kal subah 9:00 baje kam Shuru kar dena")
**Owner email for config:** to be entered manually by user (no identifiers invented)

Create a complete, professional-quality, fully playable 3D arcade racing game for Android using Unity 3D.

The game must have attractive graphics, smooth controls, exciting gameplay, advanced visual effects, multiple cars, missions, rewards, and full Google AdMob policy-compliant advertising integration.

IMPORTANT: Do not ask me to provide information that can be configured later. Build the complete game first and leave all personal, publisher, advertising, and application identifiers editable for manual configuration.

---

## 1. GAME DESIGN AND GAMEPLAY

Create a modern 3D endless racing and mission-based driving game.

Required features:

- Smooth 3D racing gameplay.
- Multiple selectable racing cars.
- Car selection and garage system.
- At least 20 progressively challenging missions.
- Endless racing mode.
- Traffic vehicles and road obstacles.
- Coins and reward collection.
- Increasing speed and difficulty.
- Nitro boost system.
- Car upgrades and unlockable vehicles.
- Score, distance, speed and coin counters.
- Pause, resume, restart and game-over screens.
- Daily rewards and achievement system.
- Save player progress automatically.
- Offline gameplay wherever possible.

## 2. ADVANCED 3D GRAPHICS AND VISUAL EFFECTS

Visual effects are essential. The game must look exciting and professionally designed.

Car effects

- Realistic 3D car models.
- Animated wheels and suspension.
- Tire smoke during drifting.
- Realistic skid marks.
- Nitro flames and glowing boost effects.
- Headlights and brake lights.
- Car body reflections.
- Collision sparks and crash animations.
- Optional visual damage effects.

Racing effects

- Motion blur at high speed.
- Camera shake during collisions.
- Smooth racing camera movement.
- Nitro speed camera effects.
- Dust and road particles.
- Rain and wet road reflections.
- Water splashes.
- Fog and atmospheric effects.
- Dynamic day and night environments.
- Realistic shadows and lighting.

Coins and rewards effects

- Rotating and glowing coins.
- Coin collection animations.
- Particle explosions.
- Reward celebration effects.
- Car unlocking animations.
- Level completion effects.

Environment effects

- Beautiful 3D roads and highways.
- Animated clouds and sky.
- Mountains, buildings and roadside scenery.
- Sunlight, sunset and night lighting.
- Weather variations.
- Smooth environment transitions.

UI animations

- Animated buttons.
- Smooth menu transitions.
- Animated score and coin counters.
- Attractive loading screens.
- Game-over animations.
- Reward notifications.

Optimize all visual effects for low-end and high-end Android devices. Provide graphics quality settings.

## 3. AUDIO REQUIREMENT

Do not include any audio in the initial game build.

Strictly exclude:

- Background music.
- Engine sounds.
- Tire sounds.
- Collision sounds.
- Button sounds.
- Voice-over.
- Any audio files.

Keep the audio architecture ready so I can add my own audio files later.

All visual effects must work perfectly without sound.

## 4. GOOGLE ADMOB INTEGRATION

Integrate Google AdMob using the official Google Mobile Ads SDK.

If Unity is used, use the official Google Mobile Ads Unity Plugin and its supported integration method.

Support these advertising formats:

1. Banner Ads.
2. Interstitial Ads.
3. Rewarded Ads.

Advertising placement rules

Banner Ads

- Place banners in suitable non-intrusive locations.
- Never cover gameplay controls.
- Never overlap important game content.
- Prevent accidental clicks.

Interstitial Ads

- Show only at natural breaks, such as after a completed mission or between game sessions.
- Never show during active gameplay.
- Never show immediately when the app launches.
- Never show unexpectedly when the player is driving.
- Avoid excessive or repetitive advertisements.

Rewarded Ads

- Offer optional rewarded ads for clearly explained rewards.
- Let the player choose whether to watch.
- Grant rewards only after receiving the official SDK reward callback.
- Never grant rewards for clicking advertisements.

IMPORTANT: MANUAL AD CONFIGURATION

Do not invent or hardcode any AdMob App ID or Ad Unit ID.

Create clearly labelled editable configuration fields for:

- AdMob App ID.
- Banner Ad Unit ID.
- Interstitial Ad Unit ID.
- Rewarded Ad Unit ID.

I will enter my own official IDs manually.

Use official Google test ad units during development and testing. Do not use live advertisements for testing.

## 5. GOOGLE ADMOB POLICY COMPLIANCE

Follow the latest applicable Google AdMob policies and Google Mobile Ads SDK requirements.

Strictly prohibit:

- Fake impressions.
- Artificial clicks.
- Bot traffic.
- Purchased or incentivized ad clicks.
- Clicking your own advertisements.
- Asking players to click advertisements.
- Misleading advertising buttons.
- Disguised advertisements.
- Accidental-click ad placements.
- Excessive advertisements.
- Automatically refreshing ads in violation of Google policies.
- Any method intended to manipulate ad engagement.

Do not use scripts, automation or any system to generate artificial ad impressions or clicks.

Advertisements must be clearly distinguishable from game content.

Implement appropriate ad loading, failure handling, lifecycle management and safe SDK initialization.

Do not show an advertisement if it has not successfully loaded.

## 6. USER CONSENT AND PRIVACY

Integrate Google's official User Messaging Platform (UMP) SDK where required.

Implement:

- Consent information updates.
- Consent form display when required.
- Consent status handling.
- Privacy options entry point when required.
- Appropriate ad request configuration based on consent.
- Support for applicable privacy requirements, including GDPR and relevant US state privacy laws.

Do not assume that consent is always required or that every user has the same consent status. Follow the applicable SDK guidance and regional requirements.

## 7. PRIVACY POLICY AND SETTINGS

Create a Settings screen containing:

- Privacy Policy.
- About Game.
- Advertising and privacy options where applicable.
- Optional Contact Us section.

Provide an editable public Privacy Policy URL field.

The privacy policy must accurately explain:

- What data the game and its SDKs collect.
- How data is used.
- Advertising and third-party SDK involvement.
- Data sharing.
- Data retention and deletion.
- Applicable privacy rights.
- Developer contact information.

Do not publish a fake or incomplete privacy policy.

A separate in-game Contact Us page is optional, but provide a suitable developer support contact in the Google Play listing and required policy disclosures.

Do not invent an email address, website, developer identity or contact details. Leave editable placeholders for my manual configuration.

## 8. GOOGLE PLAY STORE COMPLIANCE

Prepare the game for Google Play publishing.

Include support for correctly completing:

- Google Play Data Safety form.
- Target audience and age rating.
- Advertising declaration.
- App permissions declaration.
- Privacy Policy URL.
- Developer support email.
- Store listing information.
- Content rating questionnaire.
- Appropriate SDK and target API requirements.

Use only necessary Android permissions.

Do not request unnecessary access to contacts, location, microphone, camera, files or other sensitive device features.

Do not claim the game is approved or guaranteed to be approved. Ensure it is prepared for review and follows current Google Play policies.

## 9. SECURITY AND PERFORMANCE

- Securely handle advertising SDK callbacks.
- Prevent crashes and memory leaks.
- Handle internet disconnections.
- Handle failed ad requests gracefully.
- Save game progress reliably.
- Optimize 3D models and textures.
- Optimize particles and shaders.
- Support different Android screen sizes.
- Provide low, medium and high graphics settings.
- Maintain smooth performance.
- Avoid unnecessary background services.
- Use current supported SDK versions.

## 10. REQUIRED SCREENS

Create all these screens:

1. Splash Screen.
2. Main Menu.
3. Play Menu.
4. Car Garage.
5. Car Selection.
6. Mission Selection.
7. Racing Gameplay.
8. Pause Menu.
9. Game Over.
10. Level Complete.
11. Rewards Screen.
12. Settings.
13. Privacy Policy.
14. About Game.
15. Optional Contact Us.

All screens must be properly connected and functional.

## 11. MANUAL CONFIGURATION — DO NOT FIX IDENTIFIERS

Do not invent or permanently hardcode:

- Application package name.
- Google AdMob App ID.
- Banner Ad Unit ID.
- Interstitial Ad Unit ID.
- Rewarded Ad Unit ID.
- Developer name.
- Developer email.
- Website URL.
- Privacy Policy URL.
- Publisher information.
- Store listing identity.

Create a clear configuration section where I can enter these details manually.

## 12. FINAL DELIVERABLES

Deliver a complete working project, not just a visual demo or design.

Provide:

1. Complete Unity project and source files.
2. Fully playable Android game.
3. Android APK.
4. Android App Bundle (AAB).
5. Working car selection and garage.
6. Working missions and endless racing.
7. All visual effects.
8. AdMob SDK integration.
9. UMP consent integration where applicable.
10. Privacy and settings screens.
11. Editable configuration settings.
12. Testing and build instructions.

## 13. FINAL TESTING REQUIREMENTS

Before delivery, test:

- Game launch and navigation.
- Racing controls.
- Car selection.
- Coins and rewards.
- Mission completion.
- Game saving and loading.
- All visual effects.
- Different Android screen sizes.
- AdMob test advertisements.
- Rewarded ad reward callbacks.
- Consent handling.
- Privacy settings.
- Internet disconnection handling.
- Performance and crash stability.

Fix all critical bugs before delivering the project.

FINAL INSTRUCTION: Build AK Speed Racing as a complete, attractive, professional 3D Android racing game with exciting visual effects, smooth gameplay, official Google SDK integration and careful Google Play and AdMob policy compliance. Do not leave essential gameplay systems as placeholders. Only personal information, publisher details, application identifiers and live advertising IDs should remain for my manual configuration.
