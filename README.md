# Convoy Breaker

A portrait, top-down 2D sci-fi defense shooter for **Android and WebGL**. Defend an energy reactor with a stationary turret while a robotic convoy follows a winding route toward it.

## Gameplay and controls

- Hold one finger to fire continuously; move it around the turret pivot to aim in the opposite direction (180° offset), and release to stop. Mouse press/drag/release provides equivalent Editor and desktop WebGL controls.
- Destroy individual convoy modules while survivors keep moving. Target a highlighted energy core to damage neighboring modules.
- Destroy the entire convoy to win. Any surviving module reaching the reactor causes defeat. Restart immediately after either outcome.

Prototype scope: one level, 6–8 convoy modules, and 30–60 second sessions.

## Technology and status

Unity **6000.6.3f1**, C#, URP, New Input System, VContainer, UniTask, DOTween, More Mountains Feel/Tools, and Dreamteck Splines are present. Unity CLI connects to the Editor through Unity Pipeline.

Level 01 loads Deck01 and a configurable Dreamteck road in the portrait Game View. The road prefab defines the XY spline and ribbon width. Its material controls the metallic edges, dashed centerline, and terminal chevrons. A stationary reactor at the endpoint has configurable health, an animated HUD bar, and damage feedback. Eight independently damageable Vacubots follow the road. Destroying the glowing core damages its surviving original neighbors. The HUD header displays destroyed enemies (`destroyed / total`), reactor health, and pause; its counter resets on restart. The first arrival damages the reactor and ends the run. The reusable turret supports inverted mouse/touch aiming and continuous shooting with pooled Physics2D projectiles; scripted Editor Play Mode checks pass. Projectile artwork is temporary. Physical-device/browser validation, balancing, and URP 2D migration remain pending.

Destroyed-enemy counts belong to the plain C# `ConvoyService`, registered once per `GameLifetimeScope`; `EnemiesCounter` reads its state and subscribes to changes. `ConvoyCreator` publishes creation and kill notifications and checks surviving unit health for victory without maintaining counters.

HUD counter checks passed in Editor Play Mode for single kills, repeated damage to a dead unit, weak-point chain kills, victory, and restart. These checks used temporary disabled feedback components on runtime enemies: the current Vacubot prefab has unassigned feedback references, and its existing `EnemyUnit.OnDeath` throws after notifying the counter. Portrait header rendering was checked at 720×1280; device/browser validation remains pending.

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

AI assistance was used to inspect the repository and initialize these project documents. Before assessment submission, update this section with tools used, implementation tasks assisted, human review performed, and validation actually completed. Codex implemented the reactor system, generated its sprite with ImageGen, and checked damage, HUD updates, and feedback in Unity Editor Play Mode. Codex also implemented the convoy and checked its movement, damage, outcomes, and retry flow in Editor Play Mode.
