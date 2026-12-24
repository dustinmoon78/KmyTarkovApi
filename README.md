# KmyTarkovApi — SPT 5.0 port

A community port of [kmyuhkyuk's KmyTarkovApi](https://github.com/kmyuhkyuk/KmyTarkovApi),
adapted to **SPT 5.0** (IL2CPP client, BepInEx 6). Hard dependency of
[GamePanelHUD](https://github.com/kmyuhkyuk/GamePanelHUD).

Upstream last published **1.5.0** for SPT 4.0. No 4.1 or 5.0 build has ever been released upstream.
The last version for SPT 4.1.6 is commit `be145d9`.

> **This branch — `spt-4.1-port` — is the source of every published binary.**
> If you are reading `master` and see `ToolsVersion 15.0` / `net472` project files,
> you are looking at upstream's 4.0 code.

---

## Modules

| Project | Ships as | Purpose |
|---|---|---|
| `KmyTarkovApi` | `KmyTarkovApi.dll` | EFT session/player/trader helpers |
| `KmyTarkovReflection` | `KmyTarkovReflection.dll` | Reflection helpers (field/method refs, hooks) |
| `KmyTarkovUtils` | `KmyTarkovUtils.dll` | Update manager, MonoBehaviour utils |
| `KmyTarkovConfiguration` | `KmyTarkovConfiguration.dll` | In-game configuration UI (default key: Home) |

`Build/Build.csproj` packs the mod after every build of the solution. It replaces upstream's packer, whose
`Program.cs`, `App.config` and `packages.config` are no longer used.

`ConfigurationTest/` is upstream's dev tool, kept unchanged. It is **not** part of `KmyTarkovApi.sln` and doesn't build:
it is still a `ToolsVersion 15.0` / `net472` project.

---

## How to build

### 1. Requirements

| Tool | Version |
|---|---|
| .NET SDK | 10.0 or newer |
| SPT | **5.0.x** client, started once so BepInEx has generated `BepInEx\interop` |

The projects reference the assemblies directly in your SPT folder. Nothing is copied into the
repository, and none of those assemblies may be redistributed.

### 2. Build

```powershell
dotnet build -p:SPTPath="C:\SPT"
```

This builds Release, `Directory.Build.rsp` makes it the default. Add `-c Debug` for a debug build.

Output, written by `Build/Build.csproj`. HtmlAgilityPack comes from nuget.org.

| Path | Content |
|---|---|
| `bin\Release\BepInEx\plugins\KmyTarkovApi\` | The mod, laid out as it is installed |
| `KmyTarkovApi.zip` | The same, packed. Every build overwrites it, a debug build too |

The projects also keep their DLLs in `<Project>\bin\Release\`. GamePanelHUD compiles against those if this mod isn't
installed in the SPT folder.

### 3. Install

Extract the zip into the SPT folder. It puts these into `BepInEx\plugins\KmyTarkovApi\`:

| File | From |
|---|---|
| `KmyTarkovApi.dll`, `KmyTarkovReflection.dll`, `KmyTarkovUtils.dll`, `KmyTarkovConfiguration.dll` | Their projects |
| `HtmlAgilityPack.dll` | nuget.org |
| `bundles\kmytarkovconfiguration.bundle` | `Build\bundles\` |
| `localized\*.json` | `Build\localized\` |

If an older version is installed in `BepInEx\plugins\kmyuhkyuk-KmyTarkovApi\`, delete that folder first.

The bundle of the 4.1 release does not work in SPT 5.0. `Build\bundles` has the converted one, made with
`python tools/convert-bundle.py <4.1 bundle> <output>`. `Crc32.NET.dll` is no longer needed.

---

## What this port changes

| Area | Change |
|---|---|
| Target framework | `netstandard2.1` → `net10.0`; plugins are `BasePlugin` with `Load()` |
| Plugin GUIDs | `com.dustimoon18.*` → `com.kmyuhkyuk.*` (lowercase; the Forge requires lowercase and the upstream namespace is taken) |
| Dependencies | `com.sptushonka.core` `~5.0.0` |
| Patches and hooks | All go through SPT's `ModulePatch`, plain Harmony patches are not supported in 5.0 |
| Configuration UI | Its components are injected into il2cpp, the asset bundle is converted to find them |
| Game API | Adapted to the 5.0 client |

### Porting a mod that uses this API

| 4.1 | 5.0 |
|---|---|
| `RefHelper.FieldRef<T, TF>` on a game field | Same code. Game fields are properties now, `FieldRef` finds them by the field name |
| Hook parameters | Same names, but the types of the 5.0 client: `Il2CppSystem.Threading.Tasks.Task`, `Il2CppSystem.Collections.Generic.*`, … |
| `HarmonyPatchType.Transpiler` / `ILManipulator` hooks, `[PatchTranspiler]`, `[PatchILManipulator]` | Not possible, game methods have no IL. Use a prefix, postfix or finalizer |
| `EftBattleUIScreenHelper.Constructor` | `EftBattleUIScreenHelper.Show` |
| `CustomDictionaryConverter` (Newtonsoft.Json) | Same class for `System.Text.Json`. The game's Newtonsoft.Json can't serialize .NET objects |
| `KeyboardShortcut` of `BepInEx.Configuration` | `BepInEx.Unity.IL2CPP.Configuration` |

---

## License and attribution

Upstream KmyTarkovApi is **GPL-3.0**; the original `LICENSE` is kept unchanged.
Source availability is satisfied by this repository.

The 4.1 port was submitted upstream as
[kmyuhkyuk/KmyTarkovApi#3](https://github.com/kmyuhkyuk/KmyTarkovApi/pull/3) and merged
on 2026-09-06 without review comments.

Authorization from the original author (2026-11-14, PR #12):

> "I authorize kmyuhkyuk to maintain and release version 4.1.6 of GamePanelHUD and
> KmyTarkovApi source, pending the time when I can rewrite the entire GamePanelHUD."
> — kmyuhkyuk, https://github.com/kmyuhkyuk/GamePanelHUD/pull/12#issuecomment-6875707053
