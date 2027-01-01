# City Blast! Unity port: notes

Khai (16/12): port the whole game to Unity; content limited to levels 1-5 for now. The web build (`src/` on `next`, built with
`src/tools/build-main.js`, default store flags) is the source of truth. This file has:

1. Decisions and ambiguities: where the web was unclear or where the port had to choose. Nothing new was added (D-blast-NONEW).
2. What is ported where (file map).
3. Not ported yet / known gaps.
4. The web specs the port follows. These were read from the code by research agents, with file:line refs in their reports;
   numbers are the web's.

## 1. Decisions and ambiguities

| # | Topic | Web | Port | Why |
|---|---|---|---|---|
| D1 | Levels after 5 | 58 levels; after the last, `levelDef` loops with +1 floor | Play on a level past the exported content shows the toast "More levels soon" and opens the Map. The Map ends in the "CITY LIMITS" board, as the store build's map does. | Only slots 1-5 are in scope. Export more with the exporter and they appear with no code change. |
| D2 | Level numbers for intros and boosters | The build remaps the play order (LV7O): Ball card at L9, Net L19, Sky L31; locked chips read Lv.9 / Lv.19 / Lv.31 | Same numbers | The docs say L11/L21/L31; the build wins. |
| D3 | Shop, No Ads, Restore, Fail Offer, rewarded x2 / +1 TNT Free, interstitials | Hidden in the store build (`IAP_READY = ADS_READY = false`, CSS `fx3shop`) | Built behind `Config.IAP_READY` / `ADS_READY` (both false), with stub services | Lead: stubs only, no SDK. |
| D4 | Piggy bank / RSMON | Do not exist in the web build | Not ported | Nothing to port. |
| D5 | Analytics | No network analytics. Local metrics only (attempt / session), plus the shop log names | `IAnalytics` with a debug-log stub: `level_start`, `level_end`, `upgrade` | Stub interface, as asked. |
| D6 | Haptics | Capacitor native L/M/H/selection/success/warning patterns (haptics2) | `IHaptics` with the web event names. The stub calls `Handheld.Vibrate` for the strong events only (no fine patterns without a native plugin). | A native plugin is group C. |
| D7 | Procedural sounds | WebAudio synth (boom, crack, snap, clang, coin, ticks, timber, ...) | Small synthesized clips at start (`AudioMan.Synth`), same events and roles, simpler timbres. The mp3s (music, stings, one-shots, TIMBER voice) are the web's files. | No sample files exist for the synth sounds. |
| D8 | Camera clearance | `zMin = min(zMin0, clearD/dist)` | `zMin = clamp(clearD/dist, 0.2, 1)`, so the camera can never zoom inside the lot | Lead: "never inside a building". |
| D9 | Camera TIMBER dolly | Re-solves every 0.1 s so the debris fills 70 % of the width | Yaw push (+0.12 rad, 1.2 s) and roll (1.5 deg) are ported; the dolly re-solve is not | Second-order; see §3. |
| D10 | Fonts | Bebas Neue (headlines) + Barlow 500/800 (body), from the web's woff2 | Same fonts, converted to TTF (OFL). Glyphs missing from the subset (→ ✓) are replaced by › and plain text. | Unity does not read woff2. |
| D11 | UI art | `src/gemart/assets-p1` (the live set), `design/home-elements`, `design/intro-premium` | Same files converted to PNG (Unity does not import webp), 9-slice borders set in code | — |
| D12 | Home plate | 864x1536 plate + hero; clouds and taxi drift | Plate + hero, crane sign swings ±2°; the drifting clouds are not animated (the taxi is part of the plate) | Second-order. |
| D13 | Debris coins in play | Visual only (polish B1), at most 12 per attempt | Off since U-303(5) (01/01/2027): the coin flew into the pill and the number did not change, so testers read it as a stray reward. `Game.DebrisCoins = true` brings back the old flight (at most 12, 1 per 250 ms). The wallet changes only by the win reward (10/20/30 × Coin Bonus). | Removed on purpose. |
| D14 | Protected (blue) buildings | Collateral rule, keepMax 5 % | Ported; slots 1-5 have no keep bodies in this build, so nothing exercises it | — |
| D15 | Reduce motion | OS setting or `save.rm` | `save.rm` only (Unity has no OS reduce-motion API) | — |
| D16 | Physics solver | Rapier (TGS-soft) | PhysX; same masses, springs, capacities, damage. Feel is checked by BENCH.md. | — |
| D17 | Sky Strike burst | r 4.4, dmg 300, imp 9000 | The TNT blast model (r 3.8 × power, dmg 260, imp 8000) after the shaft hit | Close; unreachable before L31. |

## 2. File map (`CityBlastU/Assets/Scripts`)

| File | What |
|---|---|
| Boot.cs | `[RuntimeInitializeOnLoadMethod]` → App. Any scene works; `Assets/Scenes/Main.unity` is empty on purpose. |
| App.cs | Save load, world (camera, sun, lawn, pad), level list, Studio → Home → Play (intro cards first) → Home with the reward coin flight |
| Screens.cs | Studio card, Home (plate, logo, crane sign, Map bubble, coin pill, gear, Play, tab bar), City Map, Upgrades, Settings, Shop (hidden) |
| Hud.cs | In-level HUD (TNT card, level pill, meter + 85 % notch, pause, coin pill, tip, booster chips, BLAST), flash, vignette, TIMBER caption, confetti, fireworks, flying coins |
| Overlays.cs | CLEARED! stamp, lose card (rescue / Try Again / Skip / Hold to see), Pause, New card, Unlocked card, Get more sheet, tutorial layer |
| Game.cs | One level: phases, input (tap / double tap / swipe / pinch), BLAST and 3-2-1, waves, TIMBER, PASS crossing, win / lose, rescue, boosters (Ball, Net, Sky), L1/L2 lessons, debug overlay |
| Sim.cs | Physics + damage model (bonds, blast, impact, crush, fragments, BASE tip/ring, hit7, hard7, score), booster hits |
| CameraRig.cs | The CAM-ALL camera (opening, fit, lens shift, orbit, zoom, pan, tilt, clearance, shake, kick, TIMBER roll) |
| Fx.cs | 3D particles (fireball, ring, smoke, dust, sparks, chips, crumbs, landing, settle cloud, smoke column, scorch) |
| AudioMan.cs | Music (menu / play), crossfade, ducking, slow-mo filter, stings, random city one-shots, TIMBER voice, synth SFX |
| Economy.cs | Config flags, upgrades (costs, effects), win coins, boosters, intro schedule, quiet grants |
| Save.cs | `blastRush.save.v2` schema in PlayerPrefs (JSON), tutv migration, Restart from Level 1 |
| Services.cs | IAds / IIAP / IAnalytics / IHaptics + stubs |
| UIKit.cs | uGUI built from code (393x852 reference), sprites, fonts, text strokes, buttons, tweens, toast, coin pill |
| LevelData.cs, MiniJson.cs | Level JSON reader (exporter format), generic slot discovery |
| Pointer.cs | Touch / mouse / keys over either input back end |

## 3. Not ported yet / known gaps

- **Not compiled.** There is no Unity editor or .NET SDK in the cloud container. The C# passed a syntax parse
  (tree-sitter C#) and a cross-file member check only. The Mac session compiles it (MAC-SESSION.md).
- Camera: TIMBER dolly re-solve (D9), win-payoff rubble centring (400 ms vertical re-aim), the replan glide (FIX-1205), and
  the "pinch out fades to the engine pose" weight W.
- FX: flipbook fireball frames (a soft sprite instead), the material smoke tint per member, glass shards and glints,
  steel bend and sparks, 1-bounce chips. Combo praise stays off (as in the web).
- Booster forced first use (dim + hole on the chip): the chip use is marked when tapped; the dimmed spotlight is not built
  yet. Unreachable in L1-5.
- Booster "Confirm boosters" setting: stored, but no confirm dialog yet (the web's is a small sheet). Hidden until a booster is unlocked.
- Pre-level booster offer (Hard/Boss only): not built; L1-5 are T/T/T/N/N, so it never shows. The first is L8.
- Booster Pocket grants on Hard/Boss levels: the upgrade can be bought; the grant has no Hard/Boss level in L1-5 to fire on.
- "New:" place / look spotlight modes (brick L11, keep L15): not built; L2's BLAST card (noForce) is the only one in L1-5.
- Home clouds drift; the City Map is a simple vertical path, not the web's art map.

## 4. Web specs followed

### g7 layer7 (U-19, L18 Watch Keep; also in the web data of Canal Row / Glass Spine / Floodlit Stand / Library)

```
# web: g7 sequencing block in the build (/tmp/cb-game.html:27990-28012, "layer7 = {keys, n}"), RC_KEEP (:21640, :22032),
# L18 override src/main/wslv-lane-b.js:21 ("Watch Keep" L.layer7 {keys:["hrc"], n:2}); design: city-blast/levels-gd/DIFFICULTY-MECHANICS.md:90
RULE: a member whose key is in layer7.keys loses at most l7max/n hp per BLAST (wave), however many TNT / impacts hit it; damage stays.
 l7max = full hp (first hit); per wave l7d resets; eff = amount*(1-armor) unless pierce; eff = min(eff, max(0, l7max/n - l7d)); l7d += eff;
 then plain damage(eff, pierce=true). All causes (blast, impact, crush damage) go through it; failMember calls (tip / ring / crush fail) do not.
 n default 3 (`Y.n || 3`). L18 export: rules.layer7 {keys:["hrc"], n:2}; 4 `hrc` legs (hp 600, armor 0.05) -> 2 blasts each.
 Web heals every member to hp0 at BLAST (v10 detonateAll :13087) but layer7 sets hp0 = hp and RC_KEEP {hrc, mdeck} keeps the damage.
 Unity never heals at BLAST (all members keep damage between waves — a known difference for non-RC members, not touched here).
UNITY: LevelData.cs layer7Keys/layer7N (rules.layer7); Sim.Damage (layer7 branch before hit7/armor); Member.l7max/l7d/l7w;
 Sim.wave set by Game at Phase.Boom (Fire) and Phase.Booster (Ball/Sky), = Game.wave (web wave, ++ at wave end / rescue).
```

### flow-ui

```
# Home/flow/coins spec (agent). Live art set = src/gemart/assets-p1 (NOT assets/). Fonts Bebas Neue (headlines CAPS .02em) + Barlow 500/800 (body).
Studio card: bg radial #26386A->#18243D->#111A30, logo design/studio/hitmaker-lockup-stacked@3x.png min(60vw,300px) fade+scale .9->1 560ms; >=1200ms & ready+300; cap 20s; fade out 320ms; tap after ready skips; cold start only.
HOME: bg design/home-elements/e1-plate-864x1536.png cover; hero+crane e2-hero.png at plate (358,348) 391x588; clouds+taxi drift. Top row: avatar badge, coin pill (coin+number), gear btn (e7v2-gear.png) -> Settings. Logo "CITY / BLAST!" plate 246,140 373x238. Map bubble (gold rim "Map", plate 711,463) -> City Map. Crane sign "LEVEL N" at 437,452 swings +-2deg -> Map. Play btn btn-green-l/m/r "Play" + subline 16px "Level N"/"Hard · Level N"/"Boss · Level N"; hard purple btn-hard, boss orange btn-boss; tap -> level (prelevel sheet if hard/boss first try w/ booster). Tab bar 2 tabs Home | Upgrades (active on gold plate). City Map: back, "CITY MAP" ribbon, coin pill, nodes node-open/-hard/-cur/-lock/-boss, Play "Level N"; last board "CITY LIMITS".
HUD (sflay, side=14+safe): top-left TNT card x1.5 blue grad #3D7DF2/#2156D9/#1A44B8 (hard #B57CF5/#8A3ED8/#6420A8, boss #FFB640/#FB8C18/#E0640A), "TNT" tag, count Bebas, grey at 0, bump 1->1.18. Top-centre level pill "Level N" (pill-level). Meter under pill 120-200 px ONLY after BLAST; PASS notch ink #0E2466 ring #FFF8E1 label "85%", #FFB400 near, #FFC93A+glow reached; fill gold #FFE27A->#FFB400 past PASS. Top-right Pause (gear round x1.12). Coin pill under gear (+66) visible only boom/settle/done. Tip bubble under TNT card L1-2 only, fades after first TNT or 6 s. Bottom corners booster buttons bs=clamp(52,W*.158,64): Ball low-left, Net above it, Sky low-right; locked beige disc padlock, tap wiggle + toast "Unlocks at Level N". BLAST btn-blast.webp bottom-centre width W-2(side+bs+10) h 64-80; disabled when nothing placed; gold pop-glow x3 first time L2; HIDDEN on L1. No undo/remove. Toasts only: "Tap a building","Protected! Hands off.","Tap BLAST!", booster-buy.
PAUSE: "Paused" ribbon; toggle rows 292x48 gap 8: Sound, Music, Vibration, Reduce motion; Restart | Home; Resume primary.
SETTINGS: "Settings" ribbon; Sound, Music, Vibration, Booster confirmation (hidden until booster unlocked), Reduce motion; link "Restart from Level 1" -> confirm; Done.
WIN: no card. Stamp 1.8 s: dim, confetti (#FFCB2E #FD702A #4DBA2F #2F7CF6 #FFF #E5352B), "CLEARED!" Bebas 84 white stroke #0E2466 7px; gold #FFCB2E 34px "LEVEL N · 94%"; coin row "+N" 40px counts up 0.7 s ease-out; "+N" by coin pill 34px; fireworks. Auto Home after 2000 ms (waits for NEW card). On Home "+N" at (50%,45%), up to 10 coins fly to pill 400 ms each 60 ms apart, counter counts up.
LOSE card: round Home btn top-right, coin pill left of it; title "SO CLOSE!" if within 10 pts else "NOT YET!" (rule fail -> reason); "LEVEL N" 18px #3A2E54; meter+notch; "72%"; ftip line; Rescue "+1 TNT (c)150" (once/attempt, cream; only <=15 pts short & code pct/core/height & placeable member exists; short coins -> "150 · need more" disabled) -> -150, +1 TNT, back to plan, tip "Hit what still stands.", toast "+1 TNT! Tap the building"; Try Again primary; "Skip for Now" only replaying beaten level; "Hold to see" pill shows "72% · need 85%".
COINS: win pays 10 normal/20 hard/30 boss x Coin Bonus ceil(base*(10+l)/10); loss 0. Debris coins off (U-303(5); were visual only, not counted). Shown: Home pill, map, upgrades, in-level pill while moving, stamp, lose card.
Colours: ink #0E2466 cream #FEF5E1 gold #FFCB2E orange #FD702A; hard #7A2BC4 outline #2A0B4D; boss #FFB640->#FB8C18 outline #7A3200; tab bar #4A84EC->#152867; active tab #FFF3A6->#F2A812; tutorial ring #FFC633, dim rgba(27,20,48,.6). Ribbon titles 30-33 white outline #0E2466; primary btn 28-34 white outline #14460F; body Barlow 800 18-20 #3A2E54 on cream.
PROGRESSION: save.level next unbeaten; win sets max(level, idx+1); Home Play opens save.level; replay via Map; after win auto Home (no Next). L1: no BLAST btn; double tap (<=300ms <=24px; 400ms L1) places TNT+fires; L2+ single tap places; stacking ok; TNT permanent. L1 hand: "Double-tap!" -> "Double-tap the TNT!" once a TNT down.
```

### camera

```
# camera spec (agent 16/12) L1-5 = CAM-ALL path, pad x1.2
FOV 34 vertical; near=max(.5,min(6,.04*distToFocus,max(.5,.5*camY))); far 600.
Pivot: pad centre, or (FIX-1237) xz centre of counting members if it gives shorter distance. focusY=frameBox.y1*.5; camFocusY critically damped t=.83 s.
Opening "par": start yaw = nearest face (baseYaw rounded to pi/2); zoomT=zoomK=1.22*zOpen; turn +pi/4 always same dir, 0.6 s ease-in-out cubic; zoom-in 1.0 s ease-out cubic. pitch CF.pitch .36, CF.tilt .17.
 Distance fitCH: for 4 faces x 4 turn samples x sway{-.06,0,.06} solve d: lot half-width either side of pivot projected x <= VW/2-16px and lot height <= .9*playH (between topH,botH); D=max; CAM-NEAR D=max(D*.8,DE) DE= keep every member within 16 px sides and .97 play height at the 4 final 45deg yaws. zOpen=D/dist.
 placeCH: lens shift (view offset) puts pivot projected x at screen centre and lot vertical centre at play-area centre; damp .25 s.
 Build phase held until opening over & still (cap 2.5 s). Touch during opening: ends zoom ease; if plan open, rest of turn in .2 s, tap discarded. Retry/ReduceMotion: start at final pose.
Orbit: 1-finger horizontal drag (>10px and |dx|>6): baseYaw=yaw0-clamp(dx*.006,+-pi/2); release |dx|>40 -> snap +-90deg else back; then refit keeping opening distance. No pitch change, no inertia. yaw=damp(yaw,target,.5 s). 2 fingers midpoint horizontal >12px turns.
 Idle sway constant offset (frozen) - ignore.
Zoom: pinch zoomT=z0*d0/d; wheel zoomT*=exp(clamp(dy,+-200)*.0015); zoomK=damp(zoomK,zoomT,.14 s); D=camDist*zoomK; no zoom during build.
 zMin=min(zMin0, clearD/dist); zMax=max(dist*1.2,min(97,max(dist*1.6,fit(lot r16)*1.1)))/dist, >= zEnd=max(1,zFrom+.25).
 Pinch out fades framing W=clamp((zEnd-zoomK)/(zEnd-zFrom)) -> engine pose (flat face, pitch .22, box centre).
 Tilt: close=clamp((1-zoomK)/.45); tiltK=damp(close,.3); pitch=.36+.17*min(close,closeO)-.17*tiltK, closeO=clamp((1-zOpen)/.45); look-at slides to hero xz by tiltK.
 Vertical pan: 1-finger drag |dy|>1.15|dx| or 2-finger midpoint: panT=p0+dy*(visH/VH); range low=max(2,min(fy,.15top,.25v)) high=min(top,max(fy,.9top,top-.25v)); damp .25; added to focusY; reset outside plan.
 Double-tap empty ground (<400ms,<40px): reset framing.
Clearance: blocked = point inside any non-hero part box grown 3 m (below top+3) or hero radial bands every 4 m: r < band radius+6 (below hero top+6). clearD: step D 6..110 by 1 along ray from hero centre (yaw, pitch-.17); last blocked +1, min 8. ease up: k=kPrev+(lim-kPrev)*min(1,dt/.12).
BLAST: keep 45 pose, pitch, pivot, zoomT through boom/settle; pan 0. boom/settle: camDist->dist (x.97 during fuse t .2); camFocusY->max(.3*buildingH,.5*standingH,3). TIMBER slowmo: yaw +.12 rad over 1.2 s, dolly re-solve every .1 s debris fills 70% width/95% height clamp .82-1.15 damp .3; roll 1.5deg during slowmo; ease back .6 s.
Shake: trauma += .5*scale/sqrt(waveN) cap 1.2 decay 2.5/s; amp px = trauma^2*.3*VH/(2D tan(fov/2)); noise sines 41/67 Hz x, 47/71 Hz y; kickPx=8*scale/sqrt(waveN) over .25 s linear; hitStop .06 s; as view offset; 0 with reduce motion.
Done: framing falls to engine pose ~.3 s. Win payoff: 400 ms ease-in-out vertical offset centres rubble (5-95 pct screen y) at 50% H, cap +-.3VH.
Replan after blast: opening pose & zOpen come back; glide orbit sine T=clamp(.35+d/420,.45,1.3).
Home: fixed camera fov 34.
```

### fx-audio

```
# FX/audio/haptics spec (agent). Reduce motion: no shake/kick/roll, flash max .15, particles -50%, no confetti/fireworks.
BLAST per primary charge: trauma+=.5*scale/sqrt(waveN) cap1.2 decay 2.5/s amp=trauma^2*.3 m (x=.6sin41t+.4sin(67t+1.3), y=.6sin(47t+.7)+.4sin(71t+2.1)); kick 8px*scale/sqrt(waveN) .25s linear; hitstop .06; screen flash #FFF6D6 .35*min(1,scale) first boom of wave only, v*=.0005^dt, max 1 per 333ms.
 fireball flipbook 4 frames white size 1.9R->2.4R life .37 s fade from 62%; shock ring camera-facing 0.7R->3.4R .4 s a0 .85; smoke 7 puffs size 1.4R material smoke tint else #FFF4DC->#E8CFA6, life .6-.85, vy .24-.72 drag 1.2; sparks 5wk (wk=min(1,1.7/sqrt(waveN))) speed 11, life .25-.38; chips 8wk main mat +3wk second speed 5-9 g-16 life .7-.95 1 bounce; Q4 dust 14*min(1,2.2/sqrt(waveN)) #E8CFA6->#C9A27A life 1.6-2 size R*.35->R*(.75-1.2) a .62 outward 1.2-3.4; scorch decal dia R*(1-1.3) max 24/level. Pool 160 (60 in collapse).
 fuse 3-2-1 sparkle every .2 s +2 embers.
Member break: 4 crumbs (3 impact) .3x.14x.3 fly 1.5-3.5 up .5-2.5 life .9-1.3 member colour; 2 dust puffs size 1.7 #ECEAE6->#B9B5AE. break sound by material: wood beam_snap, metal steel_clang, brick/stone concrete_crack+gravel, concrete beam heavy debris. Steel bend .3 rad/hit max .42 + 7 sparks.
Landing (drop>1.3 & y<2): dust + 2 ground puffs life 1.2 (max 6/100ms). Settle cloud 6 puffs size 3.3-4.2 life 1.5-1.9 a .55. Smoke column 2 s after TIMBER wave.
TIMBER: once/level, boom/settle >.12 s after first blast, when fast members (v>3, not keep/prop) >= max(6,.18*targetCount) OR standingH < .8*buildingH. groan first (>=3 fast or h<.93H). slowmo timeScale .35 for 0.8+.1*upg.slowmo s then ramp to 1 over .25 s real; vignette; roll 1.5deg; caption "TIMBER!" 42px #FFD23F 12px ink stroke at 22% height popin .9 s; voice timber-call.mp3 gain .6 (once per 6 s) + synth timber; music duck; haptic timber H x3 80ms; timber_catch M at end.
PASS crossing: screenFlash .12, slow to .4 for .5 s, haptic pass_cross. Stamp when meter > PASS for .5 s (or finish): "CLEARED!" 56px #FFF4DC stroke #11205C -5deg scale 0->1.2->1 300 ms, 1.5 s; star sting; haptic win; 42 confetti 9x14 1.2 s; 500 ms after stamp rest of fall 3x fast-forward.
Fireworks: 12 bursts 150 ms apart order BL,BR,TC x4; rockets rise 320 ms; pop 64px flash 300 ms + 24 pieces (4 white) 4 hues life ~980ms; palette #FF1A8C #FF2424 #FF7A00 #FFC800 #A8FF00 #00E85C #00E1FF #2F5BFF #9B30FF #FF2EF0.
In-play coins: visual only; 12 coins shown per attempt max 1/250ms; after rest up to 24 coins stream from right 40 ms apart 540 ms; pill bump 1.15 180ms; clink.
MUSIC: menu.mp3 loop on home/map; play.mp3 loop in level; crossfade ~.8 s; duck to .25: 2 s at BLAST, 1.5 on booms, slowDur+.5 on TIMBER; slowmo low-pass 500+6000k^2, rate .9+.1k. Stings win.mp3/lose.mp3 .85 + 2.2 s duck; unlock.mp3 / new.mp3 (New card) .7; hard.mp3 .9 on Hard/Boss banner. Random one-shots horn/beep/birds/crane/pigeon every 6-18 s -28..-20 dB pan +-.6 rate .92-1.08, never during count/boom/slowmo. amb.mp3 off.
SFX (procedural in web): ui_tap bong; place TNT clamp+tssk; BLAST press pow; countdown 3-2-1 ticks G5 G5 D6 150ms apart; fuse sizzle; boom (crack+body+rumble 2.4 s); concrete_crack; beam_snap; steel_clang; glass; groan; pancake; timber; dust_tail; gravel; debris impacts dv>4.5; coin clink pentatonic from C6; coin_burst; star C6-E6-G6; protected_hit; upgrade/unlock. Sound switch save.mute, Music save.music.
HAPTICS (L 10ms M 20 H 40 S 6, OK, W): place_tnt M,L@70; stacked H,M@60; blast_press H,M@150,H@300; boom_first +25ms H,H@60,M@450,L@700; follow-up boom M; groan L,L@220; timber H x3 80ms; pancake M; pass_cross M; protected_warn W; win OK; lose L; coin_tick S; unlock_card L,M@120,H@240; upgrade M,L@80; ui_tap L. Budget <=10/s, >=40ms apart. Vibration switch localStorage blastRush.haptics.v1.
```

### boosters-intro

```
# boosters/intro spec (agent 16/12). Build remaps levels (LV7O); use build numbers.
BOOSTERS (pack 3; card grants INTRO_FREE=2; start stock 0; BOOST_ORDER wreck,net,sky):
 wreck "Wrecking Ball"/Ball "Smash a whole chunk." unlocked by winning L8 (Hard Coaling Tower); card+forced use L9; get more x3 360
 net "Safety Net"/Net "Catches flying rubble." L18 -> card L19; x3 300
 sky "Sky Strike"/Strike "Drop it from the sky." L30 -> card L31; x3 300
 Locked chips Lv.9 / Lv.19 / Lv.31. Quiet grant (+2, no card) if player passes later without card.
 Ball v3: 1 use=2 swings; aim view pitch .1 zoom .9 aimZoom .94; ring "Tap to swing" 72px snap 30px; crane pendulum r .9625 m mass 2500 cable 13 from .75 rad w0 .5 damp .12 winch back 1.2s; settle .4 s still cap 6 s (no wave used). Hit: s=clamp(levelTNT/8,.4,1); capsule depth 4 m; dmg 360*f*mat, f=1 inside Rc 1.3 -> 0 at R 3.5 exp .9, vertical /Ry 1.3; mat timber 1.5 glass 2 brick 1.15 stone/concrete/rc 1 steel 0; rc only inside Rc; steel within 2.4 shoved 14000 bent .34; steel first -> rest x.45; bonds within shockR 7.5 x.55 (min x.4); impulse 9000 drive (radius 4.4, from 1.6 m behind), shock 1600; max 60 kills; hitstop .12 slowmo .32 "SMASH!"/"CLANG!"; keep never touched.
 Net: tap arms/disarms; spent on BLAST; toast "Safety Net up on BLAST · catches rubble, not buildings"; none to protect -> "Nothing to protect on this level"; kerb fence 2.4 tall .3 thick .35 inside street, x+-16; gap fences 3.0 in gaps >=.7 to keep; no score effect; ball passes through.
 Sky: chip -> toast "Tap a building" -> tap; shadow+red ring grows .75 s; bomb falls last .45 s from 28 m; shaft roof down 7.5*s dmg 780*f Rc 1.4 R 3.2 exp .9; burst r 4.4 dmg 300 imp 9000; down drive 11000; bonds x.55 within 7; mats as ball, steel/rc only inside Rc; steel shove 9000 bend .38; max 80 kills; "STRIKE!"; keep tap -> "Protected! Hands off."
 Tray: Ball,Net,Sky chips 76px icon+count badge 46px: orange #FB7418 count, blue #2F7CF6 live, green #4DBA2F "+" at 0, grey disabled; shows from L1; locked grey lock "Lv.N". Icons src/gemart/assets-1203e/ic-ball/net/sky/lock.webp; card art src/design/intro-premium/art-wreck/net/sky.webp.
INTRO schedule: L1 tnt,timber,dbltap hand only; L2 "New: BLAST" card "Tap to place. BLAST to blow them all." Got It (noForce); L9 wreck; L10 steps "Blast again!"; L11 brick (place spotlight); L15 keep "Blue Building" (look); L16 rotate "Swipe to turn"; L19 net; L21 concrete; L25 barrels; L31 sky; L36 steel; Hard levels never show cards.
 Cards show on Play before 3D; spotlight/forced after opening camera; 450 ms tap swallow after close.
 Unlocked card: blue ribbon name, round art, "Unlocked!", line, "Claim x2": stock+2, bseen[k]=1, intro[id].c=1, card flies to slot 300 ms; sound unlock, haptic upgrade.
 Forced use: wait plan+.6s; dim, hole on chip r=max(30,half+8), hand from up-left; other taps swallowed (first nudges chip); Pause & BLAST(if TNT placed) pass; tap chip -> booster flow; intro[id].f=1; level end marks done.
 New card: ribbon "New: <name>", line, "Got It"; then noForce / place (spotlight r46 on member of material, tap places TNT) / look (ring+dim 4 s or first touch).
 Save: intro[id]={c,f}; bseen; bst; pre.t; tutv=2 (older clears t2l1,t2l2,blast).
 L1 (tap2): NO BLAST button on L1; dim + gold ring r40 on post then on placed TNT; hand double-press 2 ripples label "Double-tap!"; before first TNT only ring takes taps; double tap = within 600 ms & 40 px => TNT+BLAST; ends at first blast intro.t2l1={f:1}; idle 5-8 s hint ring (no dim) at mill B or TNT.
 L2: after BLAST card, BLAST button pops (scale .4->1.15->1) glows gold x3; hand taps leg A, leg B, BLAST; BLAST glows again when 2 TNT placed; ends first BLAST intro.t2l2.
PRELEVEL offer: only Hard/Boss, first try only, skip if all unaffordable; title "Hard Level N"/"Boss Level N"+crown, "Pick Your Boosters", x; 3 tiles 76px count/"+"/locked Lv.N; Play 240x76; pick costs 1 use at start. L1-5 tiers T,T,T,N,N -> none. First is L8.
L1-5 player sees: L1 locked tray + double-tap hand + idle hint, no BLAST btn; L2 New BLAST card + hand; L3-5 nothing new.
```

### shop-save

```
# shop/settings/save spec (agent, 16/12) -- G=game.html S=src/main/shop.js
STORE BUILD: Shop tab, coin "+", Daily, Home No Ads, Shop screen, Restore, Fail Offer HIDDEN (css fx3shop). IAP_READY=false, ADS_READY=false -> rewarded buttons hidden, interstitial decide() runs but shows nothing. Live: Home, Upgrades, Settings, booster "Get more" (coins), +1 TNT rescue (coins 150). Tab bar = Home + Upgrades.
Shop (hidden, port as stub/1.1): Starter(L10+, 48h, 1200+2 each $2.99) -> NoAds card -> "Coin Packs": 600 $1.99,1700 $4.99,3800 $9.99 POPULAR,8500 $19.99,24000 $49.99 -> "Booster Bundles": Small 1000+2 each $4.99, Builder 2500+4 $9.99 POPULAR, Mega 6000+10 $19.99 -> Restore -> footnote. noads $6.99, failoffer +1TNT+1000 $4.99. bonus% badges +13/+26/+41/+59 vs 600 pack; BEST VALUE on 24000.
UPGRADES (LIVE): cost(b,l)=round(b*1.4^l/5)*5
 power "Blast Power" max8: 40,55,80,110,155,215,300,420 ; powerMul d=1+.08l p=1+.06l r=1+.03l
 charge "Starting TNT" max2: 250,600 ; stock.tnt += l at level start
 magnet "Coin Bonus" max5: 50,70,100,140,195 ; win pay ceil(base*(10+l)/10), base 10/20 Hard/30 Boss; loss 0
 pocket "Booster Pocket" max3: 150,250,400 ; first open of each Hard/Boss level gives n free uses (least-owned unlocked booster), shop.pk[lv]; toast "Booster Pocket: +1 Wrecking Ball"; locked "Lv.<n>" (11) "Unlocks with your first booster"
 slowmo "Slow-mo" max6: 40,55,80,110,155,215 ; slowDur=0.8+0.1l, slowLeft=slowDur+0.25, timeScale .35
 Row order: power, charge, magnet, pocket, slowmo. Subtitle "Permanent. Paid with coins only." effect "now -> next" (+8% -> +16%, +1 -> +2 TNT, 0.9 s); pips; coin price btn; MAX+check; 55% opacity if short.
Booster Get more (coins): 3 uses/pack wreck 360, net 300, sky 300, tnt1 390. Coin rescue +1 TNT = 150.
Ads facade: rewardedReady(), showRewarded(pl)->bool, showInterstitial(pl,lv). Rewarded lose "+1 TNT Free" from L5, once/attempt, canRescue & within 10 pts of PASS. Win "x2 -> 2N" card "Cleared!" "+N" link "Collect N" from L5. Interstitial only going Home after win; decide order: loss, noAds, <L15, sess<=1, rewarded this lv, purchase this lv, next is Boss, <2 levels since last, <90 s; nDay daily; after 3rd/day NoAds popup auto once/day. NoAds popup texts: "No Ads"/"Play with no ads between levels."/"Bonus videos (free TNT, double coins) stay, only when you tap them. One purchase, forever, on all your devices." price/"Not now"/x. FailOffer Hard/Boss lose, 2nd+ fail, max 3/day "One more go?" "+1 TNT now + 1,000 coins".
SETTINGS (live) order: Sound(save.mute, default on), Music(save.music), Vibration (localStorage blastRush.haptics.v1 {enabled}; hidden when no haptics platform), "Confirm boosters"(save.bconf, hidden until a booster unlocked), Reduce motion(save.rm), [Restore hidden], "Restart from Level 1" -> confirm "You'll lose all progress"/"Level, coins and upgrades go back to zero." Cancel/Restart, DONE. ON/OFF labels. Pause has Sound/Music/Vibration/Reduce motion.
PIGGY / RSMON: DO NOT EXIST.
SAVE blastRush.save.v2: cv(6), level(0-based next), coins, upg{power,charge,magnet,slowmo,pocket}, best{}, bp{}, mute, music, rm, zh, nu{}, bst{wreck,net,sky}, bseen{}, bconf, intro{id:{c,f}}, pre{t:{k:1}}, tutv(2), shop{noAds,noAdsNew,starter,starterNew,starterT,txn{},pk{},ads{lastLv,lastT,day,nDay,autoDay},fo{day,n},sess}.
ANALYTICS: none networked. Local metrics: attempt{lvl,res win|lose|abandon,pct,...}, session{}. Shop log names: iap_view, iap_start, iap_success, iap_cancel, iap_error, grant, restore, rv_offer, rv_watch, rv_reward, int_decide, int_show, noads_popup, fo_offer, pocket.
```

## 5. Mac test rounds

### Round 1 (bdac7d0, 16/12, Unity 6000.7.0f1)
Compile: 0 errors, 58 warnings. No runtime exceptions.

P + B (Spring mode), Unity vs web: L1 99.2 / 97.0, L2 93.3 / 93.9, L3 93.6 / 91.1, L4 93.8 / 98.6, L5 91.0 / 98.2. All WIN. Peak physics 1.0-1.7 ms/step, 59-60 fps.

Fixed in the next commit:
- warnings: obsolete Find* APIs (Boot, UIKit), an unused field, unreachable code (`Config` flags are now `static readonly`), serialization of `L`, and static fields not reset when Enter Play Mode skips the domain reload (every class with statics now resets them at SubsystemRegistration).
- the crane sign text sat above the board: it is now placed with its top centre at plate (437, 452).
- "Map replay of L1, then the game jumped into L5": the most likely cause is a UI Submit key (Space / Enter) pressing the last selected button (the Map's "LEVEL 5" button). Fixes: Space no longer fires BLAST, buttons have no keyboard navigation, and the selection is cleared on every click.
- L4 / L5 ran 5-7 points under the web: the wave ended 2.5 s after the PASS crossing while rubble still fell, so the score was read early. That shortcut is gone: the wave now ends when the world settles, with the 3x fast-forward after the stamp, as the web does.
- Rigid joints (J): debug only, documented as not holding the buildings.

Not bugs:
- the first click only focuses the Game view (editor behaviour);
- "steps this frame" is 0-2 at 60 fps and up to 6 in the post-stamp fast-forward;
- the stamp's coins count up from 0 to +N over 0.7 s (web ux1208), so a mid-count value such as +8 can show before +10.
