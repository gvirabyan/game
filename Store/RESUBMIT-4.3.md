# Bastion Road 1.1.0: resubmission after the Guideline 4.3(a) rejection

The 1.0.0 (build 1) rejection came on 13 Nov 2026 and Apple repeated it on 24 Nov 2026.
This file holds everything for the 1.1.0 resubmission: what changed, the new App Store texts, Notes for Review,
the App Review Board appeal and a checklist. Texts for Apple are in English.

---

## 1. What changed in 1.1.0 (facts, verifiable in the repo)

1. **New core mechanic: Links.** When two *different* towers stand on neighbouring pads (within 2.5 map units) they
   connect with a glowing cable and get a named combo effect. Both towers receive it. There are 15 links, for example:
   - Crossfire (machine gun + cannon): +25% fire rate
   - Flak (cannon + missiles): cannon shells can hit aircraft
   - Incendiary rounds / Napalm / Firestorm (flamer + MG / cannon / mortar): hits set enemies on fire
   - Thermal shock (flamer + cryo) and Deep freeze (sniper + cryo): +60% damage against slowed enemies
   - Superconductor (tesla + cryo): +2 chain-lightning jumps
   - Avalanche (mortar + cryo): mortar hits slow enemies

   A tower can join at most 2 links, so the player has to plan which neighbours to pair. Code:
   `Game.RebuildLinks`, `Game.Hit`, `LinksConfig` in `Balance.cs`. Data: `links` in `balance.json`.
2. **Links show in all the UI:**
   - a "LINK: Crossfire +25% fire rate" banner when a link forms;
   - a coloured badge on the build cards that says which link a tower would form on the selected pad;
   - the active links (or the possible partners) in the tower panel;
   - a "NEW LINK!" card when a mission unlocks a new link (the first one, Crossfire, comes in mission 1);
   - a line on the mission card.
3. Texts in all 16 languages. New automated tests: link config, linkable pads on all 100 maps, and building, linking
   and selling through the real UI.
4. New store screenshots, all taken from the real game, show Links in every frame. New subtitle, promotional text,
   description and keywords (below).
5. Version 1.1.0, new build.

What did not change and is true: every 3D model, icon and UI graphic, every sound and both music tracks are generated
by the game's own code at startup. There are no asset packs, templates or purchased code. Font: Russo One (SIL OFL).
The only third-party code is the Google Mobile Ads SDK (with the Unity Ads adapter), Google UMP and Firebase Analytics.
The developer's other apps (Jongly Mahjong, which is Flutter, and the Mntom web shop, which is PHP) share no code or
assets with this game.

---

## 2. App Store metadata (English)

**Subtitle (29/30):**
```
Link towers. Stop the convoy.
```

**Promotional text (157/170):**
```
New in 1.1: Links. Build two towers side by side and they team up: Crossfire, Napalm, Thermal Shock and 12 more combos that change how you defend every road.
```

**Keywords (≤100, no spaces after commas):**
```
synergy,combo,tower defense,strategy,tactics,offline,lowpoly,army,tank,flamethrower,tesla,mortar
```

**Description:**
```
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
```

**Screenshot order (Store/screenshots/<set>/), all from real gameplay:**
| # | Shows | Optional caption |
|---|---|---|
| 01 | Mission 7: linked towers, "LINK: Crossfire" banner | Link towers into combos |
| 02 | Desert: build menu with link badges (Crossfire, Skyguard, Incendiary…) | See the link before you build |
| 03 | Snow: machine gun with two links (Overcharge + Crossfire) | Two links per tower: plan every pad |
| 04 | "NEW LINK!" card: Incendiary rounds | 15 links to discover |
| 05 | Autumn: a full line of linked towers | 100 missions, 4 regions |
| 06 | Campaign map | Campaign + Endless |

**Icon ideas (not done yet, can be rendered by `AppIcon.cs` from the game's models):**
two different towers (cannon and tesla) joined by a glowing link cable with a spark in the middle, on a dark-blue
background. That is the mechanic itself, not a single turret like most TD icons.

---

## 3. Notes for Review (paste into App Review Information → Notes)

```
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
```

---

## 4. App Review Board appeal (send after the new build is uploaded and submitted)

App Store Connect → Resolution Center message, or https://developer.apple.com/contact/app-store/?topic=appeal

```
Hello,

My app Bastion Road (Apple ID 6832220428) was rejected under Guideline 4.3(a) for version 1.0.0. I took the feedback seriously and have submitted version 1.1.0, which adds a core mechanic I have not seen in other tower defense games.

In 1.1.0 towers are no longer independent. Two different towers built on neighbouring pads connect with a visible cable and form one of 15 named combos that changes how both of them fight: Crossfire speeds up a machine gun and cannon pair, Flak lets cannon shells hit aircraft, Thermal Shock makes a flamer and cryo pair deal extra damage to frozen enemies, and so on. A tower can hold only two links, so choosing neighbours is the main strategic decision on every map. The build menu shows the link before you build, and the new screenshots and description are about this mechanic.

The game is my own work. I designed and built it from scratch in Unity, without templates, purchased code or asset packs. All models, graphics, sounds and music are generated by the game's code. It shares no code or assets with my other app on the App Store.

The Notes for Review explain how to see the mechanic within two minutes, and a gameplay video is attached.

If the app still does not meet the guideline, could you please tell me which part (binary, metadata or concept) is the problem? With a specific reason I can fix it properly.

Thank you for your time.
Gegham Virabyan
```

---

## 5. Checklist before resubmitting

- [x] New build with real changes (Links), version 1.1.0
- [x] Unique mechanic, visible in mission 1 within a minute
- [x] New screenshots from real gameplay (`Store/screenshots/iphone-6.7`, `iphone-6.1`, `play-16x9`; 6 frames each)
- [ ] Upload the 6 screenshots per size in App Store Connect (delete the old 5)
- [ ] New subtitle, promotional text, description and keywords from §2
- [ ] Optional new icon (two linked towers), see §2
- [ ] Gameplay video (30–60 s, phone screen recording of mission 1: build MG + cannon, the link forms; then a later mission with several links), attached to Notes for Review
- [ ] iOS export of 1.1.0 → `ios-export` branch → tag `v1.1.0` → Codemagic → TestFlight (see SUBMISSION.md §2)
- [ ] Notes for Review from §3
- [ ] Submit, then send the appeal from §4 (one appeal, after the new build is in review)
- [ ] App Information → new age-rating questions (location sharing: No; dating/social: No; user-generated content: No)
- [ ] Google Play: same texts; upload an AAB with a higher versionCode
