# Convoy Breaker

A portrait, top-down 2D sci-fi defense shooter for **Android and WebGL**. Defend an energy reactor with a stationary turret while a robotic convoy follows a winding route toward it.

## Gameplay and controls (planned)

- Hold one finger to aim and fire continuously; drag to adjust aim and release to stop. Mouse press/drag/release provides equivalent Editor and desktop WebGL controls.
- Destroy individual convoy modules while survivors keep moving. Target a highlighted energy core to damage neighboring modules.
- Destroy the entire convoy to win. Any surviving module reaching the reactor causes defeat. Restart immediately after either outcome.

Prototype scope: one level, 6–8 convoy modules, and 30–60 second sessions.

## Technology and status

Unity **6000.6.3f1**, C#, URP, New Input System, VContainer, UniTask, DOTween, More Mountains Feel/Tools, and Dreamteck Splines are present. Unity CLI supports the intended development workflow; live Editor integration still needs setup.

**Status: documentation initialized; gameplay implementation pending.** The repository contains inherited infrastructure, scenes, and 3D rendering configuration. URP 2D migration, orthographic XY gameplay, target controls, and Convoy Breaker gameplay are not verified as implemented. This initialization claims no completed gameplay tests or Android/WebGL builds.

## Repository

| Path | Contents |
| --- | --- |
| `Assets/_Game/Core` | Existing services, DI scopes, UI, and configuration patterns |
| `Assets/_Game/Configs`, `Assets/_Game/Maps`, `Assets/_Game/Turret` | Configuration/content folders; names do not imply completed gameplay |
| `Assets/_Scenes` | Existing EntryPoint, Loading, and GamePlay scenes |
| `Assets/Settings`, `Assets/_Art` | Rendering configuration and art |
| `Assets/Plugins`, `Assets/AssetsStuff` | Third-party dependencies/content |
| `Packages`, `ProjectSettings` | Package resolution and Unity configuration |
| `docs/ai` | Gameplay specification |

Start with [SETUP.md](SETUP.md). See [CORE_GAMEPLAY.md](docs/ai/CORE_GAMEPLAY.md) for mechanics and [AGENTS.md](AGENTS.md) for development conventions.

## AI-assisted development disclosure

AI assistance was used to inspect the repository and initialize these project documents. Before assessment submission, update this section with tools used, implementation tasks assisted, human review performed, and validation actually completed. No generated gameplay implementation or completed build is asserted here.
