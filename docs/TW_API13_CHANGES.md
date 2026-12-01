# AdventurerInNeed Taiwan API 13 maintenance

## Lineage

- Upstream: <https://github.com/Caraxi/AdventurerInNeed> (remote `upstream`, default branch `master`). The fork is remote `origin`.
- Base: `4b78b5f1ab1e81d3ae9ce01f1512d1893dfb1d50` ("API13 / Update for 7.3", committed 2025-08-06). No tag. At this commit `AdventurerInNeed.csproj` uses `Microsoft.NET.Sdk` with `DalamudPackager` 13.0.0, `Version` 1.5.0.4, and Dalamud assemblies referenced through `DalamudLibPath`.
- Evidence: the next upstream commit moving `Dalamud.NET.Sdk` is `54f1e686ffdd731708025c955865109249ddb073` ("Update for 7.4", 2025-12-18), whose first parent is the base. It replaces `Microsoft.NET.Sdk` and `DalamudPackager` 13.0.0 with `Dalamud.NET.Sdk/14.0.0`. Later upstream commits `3e7db5a` ("SDK 14.0.1") and `0d7ed21` ("API15") move further.
- Other remotes compared: none.
- Local commits on `api13`: `4749f31` (the change below) and the record commits.

## Changes

- `AdventurerInNeed.cs` (`4749f31`): adds `using ContentRoulette = Lumina.Excel.Sheets.ContentRoulette;`. The FFXIVClientStructs build under `DalamudLibPath` defines `FFXIVClientStructs.FFXIV.Client.Game.UI.ContentRoulette`, and this file imports both that namespace and `Lumina.Excel.Sheets`, so the bare name is ambiguous; the alias binds it to the Lumina sheet. Whether the clash comes from the Taiwan API 13 ClientStructs specifically: Not recorded.
- Traditional Chinese (Taiwan) interface localization: added `Loc.cs`, embedded `Localization/zh-TW.json` (26 catalog entries) in `AdventurerInNeed.csproj`, recorded the string audit in `docs/zh-TW-inventory.tsv`, added `PreferredRoleExtensions.ToDisplayName` in `PreferredRoleList.cs`, and wrapped player-facing UI/chat/command-help strings in `AdventurerInNeed.cs` and `AdventurerInNeedConfig.cs` with `Loc.T`/`Loc.F` (active only when Dalamud's `UiLanguage == "tw"`, falling back to English otherwise). Hard-coded `description` and `punchline` in `AdventurerInNeed.yaml`.
- Traditional Chinese, gap round: the chat channel combo in `AdventurerInNeedConfig.cs` drew Dalamud's `XivChatTypeInfo` names (or the enum name); `ChatTypeName` now maps each `XivChatType` to a `Loc.T` literal holding that same English text, with the channel names from the Taiwan chat log filter rows (Addon 1907-1933, 4397-4508, 8389-8396).
- Traditional Chinese, review fixes: the chat channel combo in `AdventurerInNeedConfig.cs` uses `Loc.Label`, so each selectable keeps its English ID under `tw`. Dalamud names both `Party` and `CrossParty` "Party"; `CrossPartyName` keeps that English but renders `CrossParty` under its own key `Cross-world Party`, 「跨界組隊」 (Addon 10902), where it had shown 「小隊」 twice.

## Build and package

Build command, run from the repository root:

```bash
dotnet restore AdventurerInNeed.csproj --locked-mode "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo
dotnet build AdventurerInNeed.csproj -c Release --no-restore "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo
```

Last verified build: 2026-11-27, commit `4749f31a9`:

- `DalamudApiLevel`: 13.
- `AssemblyVersion`: 1.5.0.4.
- Package: `bin/Release/AdventurerInNeed/latest.zip`.
- `latest.zip` SHA-256: `72bced9423dad62cf5918e5ca161f96e1fedc33a7488e7adda15024446c8ab6b`.

Deployed on 2026-11-27 to `<deployRoot>/AdvanturerInNeed`, every file verified by SHA-256 against the Release output, with the package subfolder excluded. `<deployRoot>` is the machine's plugin collection folder, recorded in the home repo's gitignored `.local/dalamud.json`.

## Runtime verification

Confirmed in game: Not recorded.

Pending in the Taiwan client:
- Plugin load and the roulette role-bonus alert.
- With Dalamud language set to `tw`, the chat channel combo in `/pbonus` lists 說話, 小隊, 通訊貝1 and the rest, and the chosen channel still receives the alert; in English it lists Say, Party, Linkshell 1 as before.
- With Dalamud language set to `tw`, open `/pbonus` and verify the config window (headers, tooltips, role names, Yes/No status) and chat role-bonus alert display in Traditional Chinese; then switch Dalamud to English and verify the UI and alerts revert to English.
- Chat channel combo after the review fixes: in English it lists the same names as upstream (`Party` twice); under `tw` Party reads 「小隊」 and CrossParty 「跨界組隊」, and picking either still saves that channel.

## Rebase policy

The base is the first parent of the API 14 transition `54f1e68`, so no newer upstream `master` revision stays on API 13. Take a later upstream fix only as an individual cherry-pick that keeps the project on `DalamudPackager` 13.0.0 and builds against Dalamud API 13. Carry the change above across any rebuild of the branch. Before replacing or rebasing, list local commits with `git log --oneline HEAD --not --remotes`.
