# yjwq-unity2017 — 御剑问情 / 一剑问情 (YJWQ) Unity Client

Private reconstruction repository. Full leaked client source of the Chinese xianxia
MMO family internally codenamed **ug05/ug14** (Nirvana framework, company "YouYan"),
publicly published as 《一剑问情》 (YiWan/益玩, dev Wuhu KuaiYou, launched Dec 2017)
and ~107 white-label editions (奇迹灭天, 仙迹, 仙域争霸, …).

Provenance: RaGEZONE thread 1179676 full-source leak (July 2020); original archives
kept out of git. **This tree was already mid-upgrade to Unity 2017.4 when leaked**
(partially applied `#if UNITY_IOS` guards) — this repo completes that migration.

## What is here

- `Assets/` — full game: Nirvana engine plugins, ToLua bindings, Lua game logic
  (`Assets/Game/Lua`), UIs, actors, scenes, effects; `Assets/Editor/YjwqBatch.cs`
  is the added batch-build shim.
- `Config/` — the game-data XML tables (xls→xml pipeline output; server mirrors
  the same set).
- `AssetsCheck/` — the studio's content-validation tool text outputs.
- `Tools/` — Lua toolchain binaries (Windows lua.exe/luajit.exe — only needed for
  the *bundle rebuild* path, not for player builds), LuaSrcDiet, Bugly symbol tools.
- `ProjectSettings/`, `I18N/` (zh.po), `Settings.StyleCop`, `LuaProfile.csv`.
- Excluded by policy (see `.gitignore`): `Library/`, `Build/`, `SSHKeys/`
  (leaked deploy keys — never commit), `Assets/Game/Deploy/Keystore/` (signing
  material, password not part of the leak).
- Not in this repo: `sdk/` (Nirvana channel SDK from the same leak) and the
  prebuilt `AssetBundle/` sets — both live alongside the project as siblings at
  build time (`ug14_client_sdk.7z`, `ug14_client_AssetBundle.7z`).

## Engine

**Unity 2017.4.40f1** (the version this migration targets; original authoring was
2017.1.3f1 — that version has no Linux editor). Migration fix ledger:
`Migration/FIXES.md`.

## Build (Windows64 player, from Linux)

```
/home/dev/tools/unity/2017.4.40f1/unity2017 \
  -batchmode -nographics -accept-apiupdate \
  -projectPath <this repo checked out as "u3d_proj" with AssetBundle/ and sdk/ siblings> \
  -buildTarget Win64 \
  -executeMethod YjwqBatch.BuildWin64Release \
  -quit -logFile build.log
```

Layout requirement (studio convention): `u3d_proj/`, `AssetBundle/`, `sdk/` as
siblings — `BuilderConfig` resolves bundles at `Assets/../../AssetBundle/<plat>`
and exports Android Gradle projects to `../sdk/<plat>`.

Batch entry points (`YjwqBatch`): `BuildWin64Release`, `BuildWin64Dev`,
`BuildAndroidRelease`, `BuildAndroidDev`. The real pipeline is the game's own
`DeployTool` (menu 自定义工具/发布版本): Lua compile → bundle staging (size-M set
into StreamingAssets) → player. Note: the closed `NirvanaEditor.dll`
(`BuildSetting.BuildPlayer`) currently builds the *host-platform* player — a
`-buildTarget Win64` run on Linux produces a Linux64 ELF player named Game.exe.

## Server

The matching C++ server source lives in the sibling private repository
`happydreamforever/yjwq-server`.
