# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## This is a learning project: read this first

The owner is a junior engineer rebuilding their coding skills. The learning focus is **C#, front-end code and how web pages are structured**.

- **Never edit the user's code files** (`.cs`, `.html`, `.css`, `.js`, `.csproj`). They type every line.
- **Showing code in chat is fine** when they ask or are stuck: give the exact code, say exactly where it goes, explain it line by line. Escalate quickly from hints to worked examples, and don't leave them lost.
- **Git/GitHub is Claude's job** when asked (commits, pushes, `.gitignore`). Write clear commit messages.
- **Never add Claude attribution** (co-author trailers, "Generated with Claude Code") to commits, PRs or files.
- **Keep the Obsidian concept notes updated every session**, at `../../../All Notes Obsidian Vault/All Notes/Cycloidal Drive Web App/Notes/` (relative to this file). Add a note per new concept, link it from `Cycloidal Web App - Index.md`, record misconceptions in `> [!warning] Misconception I had` callouts, and write in UK English. Don't use the note name `Cycloidal Drive`, because it already exists (the hardware note).
- **`ALGORITHMS.md` contains ONLY the formulas and why each is used** (plus a symbols table and sources). No statuses, code notes, test cases, material data, change logs or to-dos. **Everything else goes in Obsidian**: explanations in `Formulas Used.md`; material data, test cases, research items and deferred features in `Generator Design Notes.md` (both in the vault's `Cycloidal Drive Web App` folder). Claude may edit `ALGORITHMS.md`, since it's documentation, not code.
- **No emojis** anywhere: not in `ALGORITHMS.md`, not in the Obsidian notes, not in chat.
- The course material (phase guides, maths primer with the disc profile equations) lives in `Home Projects/Cycloidal Drive Web App/`. Its `CLAUDE.md` has the full teaching rules.

## Commands

The solution file name contains spaces, so quote it.

```
dotnet build "Cycloidal Drive Generator.sln"
dotnet run --project CycloidalDriveGenerator          # http://localhost:5203 (launch profile "http")
```

The user normally runs the app from JetBrains Rider. Only one process can hold port 5203. If a run fails with "address already in use", an earlier `CycloidalDriveGenerator` process is still running.

There's no test project yet. The plan is an xUnit project referencing `CycloidalDrive.Calculate`. Once it exists: `dotnet test`, and filter a single test with `dotnet test --filter "FullyQualifiedName~TestName"`.

## Architecture (current state and intended direction)

- **`CycloidalDriveGenerator/`**: ASP.NET Core (.NET 10) web project. `Program.cs` uses only `UseDefaultFiles()` and `UseStaticFiles()`, so for now it just serves `wwwroot/` (`index.html` and `styles.css`, with no JavaScript yet). Its `RootNamespace` is still `Cycloidal_Drive_Generator`, left over from before the folder was renamed.
- **`CycloidalDrive.Calculate/`**: class library meant for the pure cycloid geometry maths: the disc profile points from pin circle diameter, pin diameter, pin count (lobes = pins − 1), eccentricity and output pins. It currently has only the template `Class1`. **The web project doesn't reference it yet.**
- **The intended flow** (course Phases 3–5): sliders in `wwwroot` → JS `fetch` to a minimal API endpoint in `Program.cs` → calls the Calculate library → returns JSON points → JS draws the disc as SVG. Keep the maths library free of any ASP.NET dependency so it can be unit-tested on its own. Later phases containerise it (Docker) and deploy it to Azure Container Apps.
- **Disc thickness has two planned modes:** *Simple* (z is a user-entered `double`) comes first; *Optimal* (Phase 10) calculates the minimum thickness from load, material (Hertz contact stress, allowable stress) and safety factor.
- Browser caching often hides CSS/JS edits. Suggest a hard refresh (Ctrl + F5 *in the browser*: in Rider, Ctrl + F5 reruns the app).
