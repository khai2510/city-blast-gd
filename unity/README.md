# City Blast! — Unity prototype (`ws-unity`)

A prototype, not a port. It answers one question for Khai: **does the game play better in Unity than in the web build?**
It has the core loop on levels 1–5 of the current game (Khai 16/12: whole game, first 5 levels), the same buildings and the same damage and bond model,
so the comparison is fair. Art is plain colours; the art agent will own art in Unity later.

```
unity/
  tools/export-levels.js        web build (headless) -> level JSON. Nothing is hand-copied.
  CityBlastU/                   the Unity project (open this folder in Unity Hub)
    Packages/manifest.json      Input System, IMGUI, JSON, Physics modules only
    ProjectSettings/ProjectVersion.txt
    Assets/Scripts/             all code (Boot, Game, Sim, CameraRig, LevelData, MiniJson, Pointer)
    Assets/Resources/Levels/    L01.json … L05.json (exported; any Lxx.json added there is picked up)
    Assets/Resources/Toy.mat    one Standard material (so the shader ships in a device build)
  BENCH.md                      how to compare web and Unity
```

**Status: written without a Unity editor and NOT compiled.** There is no Unity editor in the cloud container, and installing the .NET
SDK there was not allowed, so the C# has not been through a compiler. Expect a few compile errors on first open; they should
be small (API names). The checklist at the end is for the Mac side to fill in.

## 1. Run it on the Mac

1. **Install Unity 6 LTS** in Unity Hub (Installs → Install Editor → the newest **6000.0.x LTS**; any 6000.x works). Add the
   iOS and/or Android module only if you want a device build.
2. **Open the project**: Unity Hub → Projects → Add → *Add project from disk* → choose `unity/CityBlastU`.
   - The project file asks for `6000.0.58f2`. If Hub says that version is not installed, pick the 6000.x you have and accept
     *Change Editor version* / *Continue*.
   - First import takes a few minutes (it makes `Library/`, which is git-ignored).
   - If Unity asks **"enable the native platform backends for the new Input System?"** answer **Yes** (it restarts). *No* also
     works: the code compiles against whichever input back end is on.
3. **Check the Console** (Window → General → Console). It should have no red errors. If it has some, copy them into the
   checklist below (or send them to the Unity agent) and stop here.
4. **Open `Assets/Scenes/Main.unity` and press Play.** The scene is empty on purpose: `Boot.cs` builds everything at runtime (any scene works).
   - Set the Game view to a phone size (e.g. *iPhone 15 Pro 1179x2556 Portrait* or *1080x1920 Portrait*).

### What you should see

- A sky-blue background, green lawn, a yellow sand pad, and **level 1 "Twin Mills"**: two timber mills on stone bases.
  The camera starts 1.6x too far and eases in over 1 s to a 3/4 view centred on the pad.
- Top: `LEVEL 1  TWIN MILLS`, the **% destroyed bar with a black notch at 85 %**, level buttons **1 2 7**, and a **DBG** button.
- Debug overlay (top-left, white box): `fps`, `bodies`, `bonds alive / total [Spring, J]`, `physics ms/step`, phase, and the web
  result for the level's own plan.
- Bottom: `TNT x 4` and a red **BLAST!** button (grey until a TNT is placed).

### Controls

| Action | Mouse / keyboard (editor) | Touch (device / Simulator) |
|---|---|---|
| Place a TNT on a member | click it | tap it |
| Orbit the camera | drag | swipe |
| Zoom | mouse wheel | pinch |
| BLAST | **B** or Space, or the button | the button |
| Retry / next level | **R** / **N**, or the card buttons | card buttons |
| Level 1–5 | **1**–**5**, or the top buttons | top buttons |
| Place the web's own solution (bench) | **P**, or the **PLAN** button | **PLAN** button |
| Bond model Spring ↔ Rigid (reloads) | **J** | — |
| Debug overlay on / off | **F1** or **DBG** | **DBG** |

### Try this

1. Level 1: press **P** (places the level's 2-TNT solution on one mill's posts), then **B**. The mill should lose its legs on
   that side, tip toward the lost side, and fall. Web result for the same plan: **97 %, WIN**. Wait for the card.
2. Level 2 "Pit Head": **P** then **B** (10 TNT). Web: **93.9 %, WIN** in one wave.
3. Levels 3–5 the same way. Web results for their plans: L3 "Market Hall" **91.1 %**, L4 "Lighthouse" **98.6 %**, L5 "Red Barn" **98.2 %**, all WIN in one wave.
4. Play each level by hand too: tap posts, BLAST, see waves, the win card (≥ 85 %) or the lose card (TNT gone, < 85 %).

### Device build (optional, for fps on a phone)

`Assets/Scenes/Main.unity` is already in the build list. File → Build Profiles → switch to iOS or Android → Build. Nothing else is needed: the bootstrap removes the scene's camera and light and builds the game.

## 2. Why Built-in render pipeline

- **Opens clean with zero hand-written pipeline assets.** URP needs a pipeline asset, a renderer asset and Graphics/Quality
  settings that point at them, all as serialized YAML with GUIDs. Written blind, that is the most likely thing to break the
  first open. Built-in needs nothing.
- The prototype measures **physics and collapse feel**, where the pipeline does not matter; plain coloured Standard materials
  are enough.
- **For a real port, use URP** (Mobile renderer): it is Unity's mobile path, has the SRP batcher, and is what the art agent should
  author for. Moving these scripts to URP is a material swap (`Toy.mat` → URP/Lit); no gameplay code touches the pipeline.

## 3. How the web model maps to Unity

The exporter reads what the web game **built at runtime** (after all its patches: levels6, g7 engine, BASE v15), so Unity gets
the exact bodies, bonds and capacities. Unity then runs the same rules on PhysX.

Coordinates: three.js is right-handed, Unity left-handed: positions `(x, y, -z)`, rotations `(-x, -y, z, w)`, a bond on the
z axis flips its sign.

| Web (Rapier 0.19 + game code) | Unity (PhysX) | 1:1? |
|---|---|---|
| `world.timestep = 1/60`, max 2 steps per frame, excess dropped | `Physics.simulationMode = Script`, `Physics.Simulate(1/60)` called from `Update`, max 2 per frame, excess dropped | yes |
| `numSolverIterations 12`, `numInternalPgsIterations 4` | `defaultSolverIterations 12`, `defaultSolverVelocityIterations 4` | **no**: different solvers (Rapier TGS-soft substeps vs PhysX PGS); numbers are a starting point |
| cuboid collider, `density` → mass | `BoxCollider` + `Rigidbody.mass` = exported mass (density × volume) | yes |
| friction / restitution, combine = average | `PhysicsMaterial`, combine = Average | yes |
| fixed body (base, anchors) | kinematic `Rigidbody` | yes |
| CCD on bodies thinner than 0.3 m | `CollisionDetectionMode.ContinuousDynamic` | close |
| ground `cuboid(90,1,90)` at y = −1 | static `BoxCollider` 180×2×180 at y = −1 | yes |
| **bond** = generic joint, 6 free axes, ForceBased motor per axis: spring `k`, damper `2√(k·m)` | **Spring mode** (default): `ConfigurableJoint`, all axes Free, `JointDrive` positionSpring `k`, positionDamper `2√(k·m)`, maxForce ∞, `enableCollision = false` | yes in form; PhysX drives are implicit springs like Rapier's, stiffness behaviour may differ |
| bond load = anchor separation in A's frame × k → axial (tension / crush) + shear; relative angle × k → moment; break when load / capacity > 1 (capacities t / s / m / c from `BONDS` × patch area) | same formula, same exported `k` and capacities, checked every step (`Sim.BondLoad`) | yes |
| — | **Rigid mode** (key **J**): joint locked, load from `Joint.currentForce / currentTorque` | alternative to compare; PhysX joint forces are noisier |
| `setContactsEnabled(false)` on a bond | `ConfigurableJoint.enableCollision = false` | yes |
| bond crush on a column → column pulverised | same (`IsColumn`: half-height > 0.8, half-width < 0.6) | yes |
| contact-force event > `CRUSH_N` 3 MN on a concrete / masonry column (not ground) → crush | `CrushSensor`: `Collision.impulse / dt` > 3 MN, ground excluded | close: PhysX contact impulses are per pair per step, Rapier events sum the patch |
| blast damage: `dmg × (1−d/R)^1.1 × member dmg`, armor, nearest point of the box | same (`Sim.Blast`) | yes |
| blast push: impulse `imp × (1−d/R)² × exposed area` at the nearest point | `AddForceAtPosition(…, ForceMode.Impulse)` | yes |
| impact: velocity change per step minus gravity > 2.6 → damage `(dv−3.5)×10×dmg`, > shatter → fail | same, measured around each `Simulate` | yes |
| fragments: 1–4 tiles, keep 0.6 (blast) / 0.85 (impact), inherit `v + ω×r`, cap 60, oldest resting removed, dust when over budget | same | yes |
| wake bodies near a removed one (Rapier does not wake sleepers) | same (`WakeAround`, 0.8 m) | yes (PhysX might wake them anyway) |
| BASE v15 tip / ring rule per building (piers, skin, decks, hold, sag, shove, "no stubs") | same, timers on game time (`Sim.Go`) | yes, except `via` (below) |
| score: 60 % mass brought down + 40 % height lost; standing = dropped < 1.2 m and tilt < 25° | same (`Sim.Score`), plus the g7 `hard7` variant | yes |
| wave end: 0.5 s still, dud after 1 s, 4 s / 10 s caps; WIN ≥ 85 % and protected ≤ 5 % | same (`Game.WaveDone / WaveEnd`) | yes |
| charges fire 0.2 s apart, ride their block (g7) | same | yes |

### Not mapped (on purpose, or not 1:1)

- **Solver differences.** Rapier and PhysX are different solvers. Same masses, springs and capacities do not mean the same
  collapse. This is the main thing the bench measures.
- **`via` base groups** (the old v14 8-pier tip of the L1–5 heroes; one group in level 2, building A): played with the plain
  BASE tip rule.
- **materials-fx** look and sounds (glass shock-shatter, steel bend, sparks, dust, chips), audio, haptics, combo, coins,
  boosters (Wrecking Ball, Safety Net, Sky Strike), pre-level offer, tutorial hand, double-tap = TNT + BLAST: not in the
  prototype (none changes the physics of slots 1–5 except glass shock, and these levels have no glass).
- **Collapse camera** (the web frames the collapse and the rubble), the 45° opening *turn*: the prototype keeps the 3/4 view and
  only zooms back a little on BLAST.
- **g7 rules** `stage7`, `rack7`, `drop7`, `layer7`, `cap7`, `hit7`, `dom7`: not used by slots 1–5 except `hit7` (L5), which is ported
  (TNT barely hurts those members; a part landing on them does). `hard7` scoring is ported too; the others are written into
  `rules` by the exporter when a level has them, not implemented yet.
- **Protected building:** this build spawns **no protected (keep) bodies** in slots 1–5.
  The collateral rule is implemented and shows on the HUD only when a level has keep bodies.
- **Fuel tank** is a cylinder in the web; none in these levels, so every body is a box here.
- **Textures:** the `src/gemart/assets/tx-*.webp` textures are concrete / brick / steel / glass; these levels are mostly timber,
  and Unity does not import `.webp`, so plain colours only.

## 4. Re-export the levels

```bash
# local copies of the libraries the page loads from a CDN
mkdir -p /tmp/cb-libs && cd /tmp/cb-libs && npm pack three@0.128.0 @dimforge/rapier3d-compat@0.19.3
mkdir -p three rap lib/rapier3d-compat-0.19.3 && tar xzf three-0.128.0.tgz -C three && tar xzf dimforge-rapier3d-compat-0.19.3.tgz -C rap
cp three/package/build/three.min.js lib/ && cp rap/package/rapier* lib/rapier3d-compat-0.19.3/
# build the web game, then export
cd <repo> && node src/tools/build-main.js /tmp/game.html
NODE_PATH=$(npm root -g) BLAST_LIBS=/tmp/cb-libs/lib node unity/tools/export-levels.js /tmp/game.html 1,2,7
```

Other slots: pass them (e.g. `1,2,7,10`) and add the slot number to `LevelData.Slots`.

## 5. Mac checklist (fill in, commit, or send back)

| # | Check | Result |
|---|---|---|
| 1 | Unity version used | |
| 2 | Project opens; Console compile errors (paste them) | |
| 3 | Play: level 1 shows, camera eases in, HUD and debug overlay visible | |
| 4 | Tap / click places a TNT on a post; BLAST fires it | |
| 5 | L1 with **P** + **B**: result % (web 97 %, WIN) | |
| 6 | L2 with **P** + **B**: result % (web 93.9 %, WIN) | |
| 7 | L3 / L4 / L5 with **P** + **B**: results (web 91.1 / 98.6 / 98.2 %, all WIN) | |
| 8 | Buildings stand still before BLAST (no sagging, no bonds breaking on load: `bonds a / b` equal) | |
| 9 | Same 3 with **J** (Rigid mode): results | |
| 10 | Editor fps and physics ms during the L2 collapse (from the overlay) | |
| 11 | Device fps (iPhone / Android model): idle / collapse | |
| 12 | Collapse feel vs web (1–5, notes) | |
| 13 | Screenshots: each level before BLAST, mid-collapse, result card | |
