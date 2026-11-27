# AdventurerInNeed Taiwan API 13 maintenance

## Lineage

- Upstream: <https://github.com/Caraxi/AdventurerInNeed> (remote `origin`, default branch `master`).
- Base: `4b78b5f1ab1e81d3ae9ce01f1512d1893dfb1d50` ("API13 / Update for 7.3", committed 2025-08-06). No tag. At this commit `AdventurerInNeed.csproj` uses `Microsoft.NET.Sdk` with `DalamudPackager` 13.0.0, `Version` 1.5.0.4, and Dalamud assemblies referenced through `DalamudLibPath`.
- Evidence: the next upstream commit moving `Dalamud.NET.Sdk` is `54f1e686ffdd731708025c955865109249ddb073` ("Update for 7.4", 2025-12-18), whose first parent is the base. It replaces `Microsoft.NET.Sdk` and `DalamudPackager` 13.0.0 with `Dalamud.NET.Sdk/14.0.0`. Later upstream commits `3e7db5a` ("SDK 14.0.1") and `0d7ed21` ("API15") move further.
- Other remotes compared: none.
- Local commits on `api13`: none.

## Changes

- `AdventurerInNeed.cs` (uncommitted): adds `using ContentRoulette = Lumina.Excel.Sheets.ContentRoulette;`. The FFXIVClientStructs build under `DalamudLibPath` defines `FFXIVClientStructs.FFXIV.Client.Game.UI.ContentRoulette`, and this file imports both that namespace and `Lumina.Excel.Sheets`, so the bare name is ambiguous; the alias binds it to the Lumina sheet. Whether the clash comes from the Taiwan API 13 ClientStructs specifically: Not recorded.

## Build and package

Build command: Not recorded.

Last verified build: Not recorded.

Deployed copy (manifest file dated 2026-07-31):

- `DalamudApiLevel`: 13.
- `AssemblyVersion`: 1.5.0.4.
- Whether it was built with the uncommitted change: Not recorded.

## Runtime verification

Confirmed in game: Not recorded.

Pending in the Taiwan client: plugin load and the roulette role-bonus alert.

## Rebase policy

The base is the first parent of the API 14 transition `54f1e68`, so no newer upstream `master` revision stays on API 13. Take a later upstream fix only as an individual cherry-pick that keeps the project on `DalamudPackager` 13.0.0 and builds against Dalamud API 13. Carry the change above across any rebuild of the branch. Before replacing or rebasing, list local commits with `git log --oneline HEAD --not --remotes`.
