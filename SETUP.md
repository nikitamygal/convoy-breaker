# Convoy Breaker — setup and technical baseline

Repository inspection: **2026-12-11**. Findings describe files and local tool output, not a successful Editor import or build. See [CORE_GAMEPLAY.md](docs/ai/CORE_GAMEPLAY.md) for requirements and [AGENTS.md](AGENTS.md) for development rules.

## Environment

- Required Editor: **6000.6.3f1**, revision **45d8eee7de74**, from `ProjectSettings/ProjectVersion.txt`. Present at `/Applications/Unity/Hub/Editor/6000.6.3f1`; `6000.3.14f1` is also present but is not the project version.
- Use Hub or Unity CLI to open this exact version. A valid Unity license is required; activation was not tested.
- Required tools: Git, Git access for UPM dependencies, and a C# IDE. Unity CLI **1.0.1** is installed at `/Users/nikita.myhal/.unity/bin/unity`. Keep that directory on PATH and verify `command -v unity` and `unity --version`.
- CLI installation is complete on this machine. On another machine, obtain Unity CLI through Unity's supported distribution, add it to PATH, and verify `unity --version` and `unity --help`. No installer was executed or validated during this audit.
- CLI reports an available **1.3.0** update and newer agent skills. Neither was updated. Recheck help after future updates.

## Dependencies

“Present” means manifest/lockfile plus resolved package metadata, or vendor files on disk. It does not establish runtime compatibility or distribution licensing.

| Dependency | Verified current state | Purpose/status |
| --- | --- | --- |
| URP | `com.unity.render-pipelines.universal` 17.6.0 | Present; 2D setup pending |
| New Input System | `com.unity.inputsystem` 1.20.0 | Present; `activeInputHandler: 1` |
| VContainer | `jp.hadashikick.vcontainer` 1.19.0 | Present; Git dependency tagged `#1.19.0` |
| UniTask | `com.cysharp.unitask` 2.5.11 in local cache | Present; Git URL without version tag |
| DOTween | `Assets/Plugins/Demigiant/DOTween/DOTween.dll` and modules | Present; exact release not established |
| Dreamteck Splines | `Assets/Plugins/Dreamteck/Splines` and Utilities | Present source/assemblies; exact release not established |
| Feel/Tools | `Assets/AssetsStuff/FX/Feel/MMFeedbacks`, `MMTools`, `NiceVibrations` | Present; exact release not established |
| 2D Sprite | `com.unity.2d.sprite` 1.0.0 | Present; does not select a 2D renderer |
| Unity UI | `com.unity.ugui` 2.6.0 | Present, reusable UI infrastructure |
| Test Framework | `com.unity.test-framework` 1.8.0, lockfile depth 1 | Resolved transitive dependency; no authored project test suite found |
| Pipeline | `com.unity.pipeline` absent from manifest/lockfile | Missing for live CLI Editor operations |

Other present dependencies are optional for the new prototype: Cinemachine 6.6.0, UIParticle 4.14.2 (`com.coffee.ui-particle`), Recorder 5.1.7, IDE integrations, and Version Control integration. Vendor folders also contain Odin Inspector, SerializedCollections, and Borodar. Current `GameplayConfig` references SerializedCollections: inspect consumers before removing extras.

Preserve `Packages/manifest.json` and `Packages/packages-lock.json`. Resolved Git hashes are UniTask `a77a1b4a89824fb6df293099de3060daf2a432c1`, VContainer `5401e5a7ebc4980a2b82141ffc26391a6547edd7`, and UIParticle `433071025490c0bcfc5f72508b3e1453f321789c`. Human-readable versions above were checked in local PackageCache metadata. No target gameplay library was found missing; Pipeline is a tooling prerequisite rather than a runtime dependency. No packages were installed, removed, or upgraded.

## Open the project and discover CLI capabilities

From the repository root:

```sh
unity --version
unity --help
unity open --help
unity open .
unity status --project-path . --format json
unity commands --grep recompile
unity recompile --help
unity command --help
```

Syntax was checked against CLI 1.0.1 help; `open .` was not executed. Alternatively, add the repository in Hub and open with 6000.6.3f1. Allow package resolution/import and inspect errors before proceeding.

Enabled build scenes, in order, are `Assets/_Scenes/EntryPoint.unity`, `Assets/_Scenes/Loading.unity`, and `Assets/_Scenes/GamePlay.unity`. Inspect bootstrap flow before testing a scene in isolation. There is also a scene under `Assets/_Game/Configs/LevelItems`; its presence does not make it a configured Convoy Breaker level.

The audit ran `unity status --project-path . --format json`: it returned `STATUS_NO_INSTANCES` and warned that running Editor detection could not be completed. This is not proof that no Editor is running. No connected Editor was inspected. Pipeline is absent from repository package configuration, so live command availability and Console access remain unverified.

For separately authorized tooling setup, `unity pipeline --help` exposes `install --project-path <path>`. Installation changes project dependencies and was not performed. Once integration is ready, use `unity command --project-path .` to discover actual Editor commands and request their help. Do not assume scene editing, Console, or script-evaluation commands from a different CLI/package version.

Reference material consulted: the Unity `using-unity` skill, its `unity-cli` guide, and `references/integration-advanced.md`. Installed command help takes precedence over examples for other versions.

## Compile and validate

For future code changes, open the correct Editor, resolve imports, and verify compilation. With a reachable Editor/Pipeline integration, the installed CLI advertises:

```sh
unity recompile --project-path . --format json
unity test --help
unity test . --mode EditMode --output /tmp/convoy-breaker-editmode.xml
unity test . --mode PlayMode --output /tmp/convoy-breaker-playmode.xml
```

These are help-verified workflows, not executed results. No authored project test assemblies/suite were found in this checkout. Add meaningful tests when implementing rules; a Test Framework dependency is not coverage. Read Console errors/warnings through commands discovered from the connected Editor, or directly in Unity if integration is unavailable. Do not clear the user's Console.

Validate touch/mouse aiming, cancellation, damage and weak-point neighbors, independent movement, outcomes, and restart in Play Mode, then on Android/browser. No compilation, live Console, Play Mode, browser, device, or build validation was performed for this documentation-only task.

The inherited `tools/validation/compile_gameplay.py` hardcodes Editor **6000.6.0f1** and depends on local Bee artifacts. It is not a validated compiler workflow for this checkout; review/update it separately before use. Old documentation test counts and absent standalone test files are not current evidence.

## Android requirements

The 6000.6.3f1 installation has `PlaybackEngines/AndroidPlayer` with SDK, NDK, and OpenJDK directories. Presence was checked; versions, External Tools selection, licensing, and execution were not validated. Use the toolchain supplied for this Editor and verify it in Unity.

Current project settings:

- Product `Convoy Breaker`, company `SilverHorse`, application ID `com.silverhorse.convoybreaker`.
- Minimum SDK 26, target SDK Automatic (`0`), ARM64 (`AndroidTargetArchitectures: 2`), IL2CPP (`scriptingBackend Android: 1`).
- Portrait (`defaultScreenOrientation: 0`); autorotation permission flags remain enabled. Verify actual orientation behavior and framing.
- No custom keystore assigned. Configure release signing separately when required.

Review scenes and settings in Build Profiles before making a development build. CLI help verifies this future invocation:

```sh
unity build --help
unity build . --target Android --output /tmp/ConvoyBreaker.apk
```

No build was run. The CLI also advertises profile-based builds, build-profile creation, and custom static build methods; inspect help before selecting a workflow. The default CLI build guard may require a clean/committed working tree. Device input, performance, frame-rate behavior, and restart must be tested; support-module presence does not establish build readiness.

## WebGL requirements

`PlaybackEngines/WebGLSupport` is present for 6000.6.3f1, but its toolchain was not executed. Review WebGL Build Profiles, plugin compatibility, scripting defines, memory, compression, and hosting. The default web canvas is **960×600**, not 9:16; standalone defaults are 1024×768. Responsive portrait browser framing is pending.

```sh
unity build . --target WebGL --output /tmp/ConvoyBreaker-WebGL
```

Target/output flags were verified through help; the build was not executed. Serve output through an HTTP(S) host configured for the chosen compression. Verify loading, touch, mouse, aspect ratio, and audio interaction in actual desktop/mobile browsers. The inherited input service compiles mouse support only for Editor/Standalone, so desktop WebGL mouse controls need implementation. Review existing filesystem-based saves and vendor/native plugins for browser compatibility.

## Current rendering and pending URP 2D migration

Current configuration is Universal **3D**:

- Graphics Settings has no default pipeline asset (`m_CustomRenderPipeline: {fileID: 0}`); its URP global-settings map is populated.
- Quality overrides assign `Assets/Settings/Mobile_RPAsset.asset` and `PC_RPAsset.asset`. Android/WebGL default to Mobile; Standalone to PC. Serialized current quality index is 1 (PC).
- Both pipeline assets include a Universal 3D renderer and `Assets/_Art/Rendering/Stylized_Renderer.asset`. Renderer script GUIDs resolve to `UniversalRendererData`, not Renderer2DData.
- `Assets/_Scenes/GamePlay.unity` uses an orthographic Main Camera with an authored size of 11.4 and renderer index 1. Its Cinemachine camera faces the XY plane and shows 12.825 × 22.8 world units at 9:16. Taller views retain that world width and reveal more of the mirrored Deck01 background above and below the level. The HUD header extends its artwork to the top of the canvas while Unity’s SafeArea positions the controls.
- Physics2D still has gravity `(0, -9.81)` and the fixed timestep is 0.02 seconds. Review gravity/body configuration for top-down movement during implementation; no physics settings were changed. Existing layers include Ground and Obstacles, which need a deliberate 2D collision policy.

Target: URP **2D**, orthographic camera, XY gameplay with Z rotation, Physics2D, and one static portrait screen. Migration is **not complete** and was not attempted.

Recommended separate migration task:

1. Inspect materials, renderer features, and camera dependencies.
2. Create/select Renderer2DData using Unity APIs; assign the intended pipeline/renderer consistently for Graphics/Quality targets. Review the current missing default-pipeline assignment explicitly.
3. Verify portrait framing as XY/Physics2D content is added; adapt materials, sorting, lighting, and feedback while preserving references.
4. Check Console, visual readability, and Android/WebGL output before gameplay acceptance.

## Infrastructure audit and cleanup backlog

- Game code has no custom `.asmdef` under `Assets/_Game`, using Unity's default assembly arrangement. Vendor assemblies include Dreamteck, MoreMountains.Tools, NiceVibrations, and SerializedCollections. Existing namespaces include `Game.Scopes`, `Game.GameFSM`, `Game.Core.*`, `Game.Services`, `Game.Configs`, `Game.Sound`, and `Game.UI`. Root/Bootstrap scopes are currently global. No assemblies/namespaces changed.
- `RootLifetimeScope` registers the application state machine, scene map, MM scene service, event bus, save service, and entry/loading/gameplay states. `BootstrapLifetimeScope` registers `GameBootstrapper`. `GameLifetimeScope` waits for save loading and registers gameplay, input, UI, level/loadout, and sound services plus scene components.
- Reuse candidates: DI scopes/helpers, application state and scene loading, event bus, UI/popup/safe-area components, sound/settings, and ScriptableObject configuration patterns. Review ownership and browser compatibility before reuse.
- Legacy assumptions to adapt: `None/Start/Play/Win/Lose` gameplay enum; loadouts/decks/world/level progression; XZ Cinemachine controllers; inherited UI/config/prefab/scene content. The turret prefab, inverted pointer input, and pooled shooting are now implemented; see CORE_GAMEPLAY for their verification scope. Empty `_Specifically` folders do not establish additional gameplay systems. Do not restore removed sphere/mass mechanics from outdated descriptions.
- The four requested documentation files were legacy and have been replaced. `.codex/config.toml` disables agents and remains unchanged; no `.agents` directory was found. Old overlay documentation described files/workflows absent here.
- Initial Git status was clean. This task changes only the four requested Markdown files; it does not remove legacy content, install tooling, configure 2D, or implement gameplay.

Remaining work: configure live CLI integration if desired, verify import/compilation, perform the separate 2D migration, implement the loop, then validate builds and session balance. Exact vendor releases/licenses, toolchain functionality, runtime references, Console state, and platform compatibility remain unverified.
