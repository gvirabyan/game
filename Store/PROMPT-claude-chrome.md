# Prompt for Claude in Chrome: fill App Store Connect for Bastion Road 1.1.0

Before you start:
- Log in to https://appstoreconnect.apple.com in Chrome.
- Have these files ready on your PC (upload them yourself when Claude asks):
  - `D:\Corehold\Store\screenshots\iphone-6.7\01.png` … `06.png`
  - `D:\Corehold\Store\screenshots\iphone-6.1\01.png` … `06.png`
  - the gameplay video (.mp4)

Copy everything between the lines below into Claude in Chrome.

---

```
You are helping me resubmit my iPhone game "Bastion Road" (Apple ID 6832220428, bundle com.virabyan.bastionroad) in App Store Connect after a Guideline 4.3(a) rejection of version 1.0.0. I am already logged in. Work in a new tab: https://appstoreconnect.apple.com/apps/6832220428

Rules:
- Paste the texts below EXACTLY as written (no rewording, no extra spaces).
- Do not change price, availability, privacy answers, bundle ID, categories or anything not listed here.
- File uploads (screenshots, video): open the upload dialog, then STOP and tell me which files to choose. I will pick them myself.
- Before the final "Submit for Review" / "Add for Review" click, STOP and show me a summary of everything you filled. Click it only after I say yes.
- If something looks different from these instructions (e.g. no build 1.1.0 yet, an error message), stop and tell me what you see.

STEP 1. Check the build
TestFlight tab → iOS builds. There must be a build of version 1.1.0 that is processed (not "Processing"). If it asks about Export Compliance / encryption, answer: "None of the algorithms mentioned above" (the app uses no non-exempt encryption). If there is no 1.1.0 build yet, stop and tell me.

STEP 2. Create version 1.1.0
Distribution (App Store) tab. If there is a rejected version 1.0.0 that can still be edited, change its version number to 1.1.0. Otherwise click "+" next to "iOS App" and create version 1.1.0.

STEP 3. Fill the version page (English (U.S.) localisation)

Promotional Text:
New in 1.1: Links. Build two towers side by side and they team up: Crossfire, Napalm, Thermal Shock and 12 more combos that change how you defend every road.

Description:
Every tower is stronger next to the right partner.

In Bastion Road you don't just place towers, you link them. Build two different towers on neighbouring pads and a glowing cable joins them into a combo: a machine gun and a cannon lay down Crossfire, a flamer turns cannon shells into Napalm, cryo plus a sniper sets up a Deep Freeze. Each tower can hold only two links, so every pad you pick is a choice.

• 15 tower links with their own effects: faster fire, more range, burning hits, extra lightning jumps, bonus damage to frozen enemies, cannons that shoot down aircraft
• The build menu shows which link a tower would form before you spend a coin
• 8 towers (machine gun, cannon, missiles, flamer, tesla, mortar, sniper, cryo), 3 upgrades each, every upgrade changes the model
• 100 campaign missions across grasslands, desert, snow and autumn forest; new links, towers and enemies unlock as you go
• 17 enemy types: soldiers, jeeps, drones, tanks, helicopters, jets, mechs, medics that heal, carriers that launch drones, and a boss every tenth mission
• Endless mode for your best link setup
• Low-poly world, one-finger controls in landscape, pinch to zoom, x2 speed
• Plays offline. Free, no in-app purchases. 16 languages

Keywords:
synergy,combo,tower defense,strategy,tactics,offline,lowpoly,army,tank,flamethrower,tesla,mortar

What's New in This Version:
New: Links. Build two different towers side by side and they team up into one of 15 combos.

Support URL: keep the current value (https://github.com/gvirabyan/game/issues). Marketing URL: leave as is.

Screenshots (iPhone, landscape):
- Delete ALL existing screenshots for the 6.9"/6.7" display and for the 6.3"/6.1" display (if present).
- 6.9"/6.7" display: open upload → STOP and ask me to choose iphone-6.7/01.png … 06.png. Keep the order 01 to 06.
- 6.3"/6.1" display: open upload → STOP and ask me to choose iphone-6.1/01.png … 06.png. Keep the order 01 to 06.
(If App Store Connect only shows one iPhone size, use the 6.7 set there.)

Build: in the "Build" section select the 1.1.0 build from step 1.

App Review Information:
- Sign-in required: No.
- Contact info: keep what is there.
- Notes:
This is an updated build (1.1.0) made after the 4.3(a) rejection of 1.0.0. We reworked the game around a mechanic of its own instead of resubmitting the same app.

What changed since 1.0.0:
- New core mechanic, "Links": two different towers on neighbouring pads connect with a visible cable and form a named combo that affects both towers (15 combos, e.g. Crossfire: +25% fire rate; Flak: cannon shells hit aircraft; Thermal Shock: +60% damage to slowed enemies). Each tower holds at most two links, so placement is the core decision.
- The build menu shows which link a tower would create before it is built; the tower panel lists active links; a "NEW LINK" card introduces each combo as it unlocks.
- New screenshots, subtitle, promotional text, description and keywords that describe the game as it now plays.

How to see it in under 2 minutes:
1. On the map tap mission 1, then Play. A "NEW LINK: Crossfire" card explains the first combo. Tap Got it.
2. Tap an empty pad and build a Machine gun.
3. Tap a pad next to it: the Cannon card shows a yellow "Crossfire" badge. Build the cannon. A cable connects the two towers and a "LINK: Crossfire" banner appears. Tap either tower to see the link in its panel.
(Mission 8 adds the flamer with two more links; Endless mode, the orange button on the map, has all towers and links.)

About the app: Bastion Road is designed and developed by me, an independent developer in Armenia, in Unity. It contains no templates, purchased source code or asset-store packs. All 3D models, icons, UI graphics, sound effects and music are generated procedurally by the game's own code at startup; the only bundled asset is the Russo One font (SIL Open Font License). My other apps on the App Store are unrelated (a mahjong game written in Flutter) and share no code or assets with this game.

No account is needed; the game is fully playable offline. Ads: AdMob (Unity Ads via mediation): interstitials only between missions (from mission 4), an optional rewarded ad on the defeat screen (+5 lives). UMP consent and ATT are shown before personalised ads. Analytics: Firebase.

A short gameplay video showing Links is attached.

- Attachment: open the attachment upload → STOP and ask me to choose the video file.

Click Save.

STEP 4. App Information page (left menu, under "General")
- Subtitle (English (U.S.)): Link towers. Stop the convoy.
- Age Rating → Edit. Answer any NEW questions this way (keep existing answers unchanged):
  location sharing with other users: No; dating / meeting people: No; user-generated content: No; unrestricted web access: No; messaging/chat: No; gambling / contests: No; advertising: Yes (if asked); in-app purchases: No; Made for Kids: No.
  Cartoon or fantasy violence stays as it was (Frequent/Intense). Realistic violence, blood, sexual content, profanity, drugs, horror: None.
- Click Save.

STEP 5. Back to version 1.1.0 → "Add for Review". STOP here and show me a summary of every field you filled and any warnings App Store Connect shows. After I confirm, click "Submit for Review" (or "Submit to App Review").

STEP 6. After it is submitted, open https://developer.apple.com/contact/app-store/?topic=appeal (App Review Board appeal). Fill:
- App name: Bastion Road. Apple ID: 6832220428. Platform: iOS. Guideline: 4.3(a) Design - Spam.
- Message (exactly):
Hello,

My app Bastion Road (Apple ID 6832220428) was rejected under Guideline 4.3(a) for version 1.0.0. I took the feedback seriously and have submitted version 1.1.0, which adds a core mechanic I have not seen in other tower defense games.

In 1.1.0 towers are no longer independent. Two different towers built on neighbouring pads connect with a visible cable and form one of 15 named combos that changes how both of them fight: Crossfire speeds up a machine gun and cannon pair, Flak lets cannon shells hit aircraft, Thermal Shock makes a flamer and cryo pair deal extra damage to frozen enemies, and so on. A tower can hold only two links, so choosing neighbours is the main strategic decision on every map. The build menu shows the link before you build, and the new screenshots and description are about this mechanic.

The game is my own work. I designed and built it from scratch in Unity, without templates, purchased code or asset packs. All models, graphics, sounds and music are generated by the game's code. It shares no code or assets with my other app on the App Store.

The Notes for Review explain how to see the mechanic within two minutes, and a gameplay video is attached.

If the app still does not meet the guideline, could you please tell me which part (binary, metadata or concept) is the problem? With a specific reason I can fix it properly.

Thank you for your time.
Gegham Virabyan

Contact fields (name, email, phone): if they are not prefilled, STOP and ask me. Before clicking Submit on the appeal form, STOP and show me the filled form.

When everything is done, give me a short report: what was submitted, the version/build number, and anything you could not do.
```
