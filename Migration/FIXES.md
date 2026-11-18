# Migration fixes: Unity 2017.1.3f1 → 2017.4.40f1

The leak shipped a tree that was ALREADY mid-upgrade to 2017.4 (partially applied
`#if UNITY_IOS` guards in `LuaBinder.cs` / `UnityEngine_iOS_DeviceWrap.cs`, space-
indented API-updater edits). The following completes it. All fixes applied to the
build workspace copy; the pristine leak stays in the archives.

## Wave 1 — ToLua bindings referencing members removed by 2017.4 (CS0619)

Pattern: obsolete-to-error members in generated `LuaBind/*Wrap.cs`. Fix = remove the
`L.RegVar(...)` line and the `[MonoPInvokeCallback]` getter/setter method block.

- `UnityEngine_ApplicationWrap.cs`: `isWebPlayer`, `srcValue`
- `UnityEngine_CameraWrap.cs`: `stereoMirrorMode` (getter + setter)
- `UnityEngine_RuntimePlatformWrap.cs`: `OSXDashboardPlayer`
- `UnityEngine_LightWrap.cs`: `alreadyLightmapped` (getter + setter), `isBaked`

## Wave 2 — `EventType` lowercase members (CS0619, UnityUpgradable)

Replaced lowercase → PascalCase (`mouseDown→MouseDown`, `mouseUp`, `mouseDrag`,
`keyDown`, `keyUp`, `mouseMove`) in:
- `Assets/EasyTouchBundle/EasyTouch/Plugins/Editor/EasyTouchWelcomeScreen.cs`
- `Assets/Game/Scripts/Scene/Editor/SceneGridGroundMode.cs`
- `Assets/T4M/Editor/T4MExtendsSC.cs`

## Wave 3 — new `IPackerPolicy` member (CS0535)

- `Assets/Game/Scripts/UI/Editor/GameUIPackerPolicy.cs`: 2017.4 added
  `AllowSequentialPacking` to the interface; implemented as `true`.

## Wave 4 — batch build entry (`-executeMethod`)

2017.4's `-executeMethod` does not resolve namespace-qualified names, and the
game's `DeployTool` class is in the global namespace (it only does `using Build;`).
Added `Assets/Editor/YjwqBatch.cs` forwarding to `DeployTool.Build{Dev,Release}{Windows,Android}*`.

## Wave 5 — iOS-only type in platform-agnostic compile (CS0234)

- `Assets/Game/Scripts/Lua/LuaBind/UnityEngine_iOS_DeviceGenerationWrap.cs`:
  whole file wrapped in `#if UNITY_IOS` (matching the studio's own guard on
  `UnityEngine_iOS_DeviceWrap.cs`). `LuaBinder.cs` already guarded its
  registration.

## Ops notes

- CRLF endings throughout — patches must be `\r\n`-aware.
- `LuaTool` shells `Tools/lua.exe` / `Tools/luajit.exe` (Windows binaries) — only
  reached by the `BuildAssets` (bundle rebuild) path; `BuildPlayer` does not need them.
- One Unity instance per project copy (Temp/UnityLockfile); builds write per-target
  EXEs into `src/<target>/` on the server, `Build/` here.
