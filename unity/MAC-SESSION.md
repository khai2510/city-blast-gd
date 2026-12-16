# Brief for the Mac session (Unity Editor via MCP for Unity)

You are the **Mac test session** for the City Blast! Unity port on branch `ws-unity`. The cloud Unity agent owns the code.
Your job is to **compile and play-test only**, then report back.

## Setup (once)

1. `git fetch origin ws-unity && git checkout ws-unity && git pull`
2. Unity Hub → Add project from disk → `unity/CityBlastU` → open with the installed Unity 6 LTS (accept "change editor version"
   if asked). If asked to enable the new Input System backends, answer **Yes**.
3. MCP for Unity: if `com.coplaydev.unity-mcp` is not in `unity/CityBlastU/Packages/manifest.json`, add it with
   Window → Package Manager → + → *Add package from git URL* →
   `https://github.com/CoplayDev/unity-mcp.git?path=/MCPForUnity#v10.0.0`, then connect it as its README says.
   Do not commit that manifest change unless the Lead asks.

## Each test round

1. `git pull` on `ws-unity`, let Unity recompile.
2. Read the Console. Note **every** compile error and warning from `Assets/Scripts` (file, line, message).
3. If it compiles: open `Assets/Scenes/Main.unity`, set the Game view to a portrait phone size, enter Play mode.
   - Follow `unity/README.md` §1 "Try this", and in each level, press **P** then **B**.
   - Write down the % at the end of each wave, the win or lose card, and the debug overlay's fps, bodies and physics ms.
   - Take screenshots: before BLAST, mid-collapse, the result card. Do this for each level.
4. Write `unity/MAC-REPORT.md` with: date, Unity version, commit tested (`git rev-parse --short HEAD`), compile errors
   (verbatim), the README §5 checklist filled in, observations (anything wrong on screen), screenshot paths.
   Put screenshots in `unity/mac-shots/<commit>/` (PNG, phone portrait, ≤ 1 MB each).
5. Commit **only** `unity/MAC-REPORT.md` and `unity/mac-shots/`, then push to `ws-unity`. Message: `mac: test report <commit>`.

## Rules

- **Do not rewrite gameplay code.** The only code edits allowed are minimal fixes to make a compile error go away (a renamed
  API, a missing `using`). For each one, list in MAC-REPORT.md: file, line, before → after. Anything bigger: report it, don't fix.
- No new packages, scenes, assets or settings beyond what Unity itself regenerates. `Library/`, `Temp/`, `Logs/`,
  `UserSettings/` are git-ignored; never commit them.
- Never force-push. Pull before you push; if the push is rejected, pull with rebase and push again.
- Public repo: no keys, accounts, personal data or other games' media in the report or screenshots.
