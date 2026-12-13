# Convoy Breaker — core gameplay specification

## Status and scope

This document defines the target game. The convoy, reactor, damage feedback, and level outcomes have been exercised in Editor Play Mode. The reusable turret and pooled projectile prefabs are integrated into `GamePlay`; inverted aiming, input cancellation, continuous fire, and enemy damage have passed scripted Editor Play Mode checks. Physical-device/browser validation and final projectile artwork remain pending. The repository contains reusable infrastructure and inherited 3D scenes. See [SETUP.md](../../SETUP.md) for the actual baseline and [AGENTS.md](../../AGENTS.md) for development rules.

Convoy Breaker is a mobile 2D sci-fi defense shooter: a stationary player turret protects an energy reactor from robotic convoy modules. Deliver one playable level, targeting 30–60 second sessions, Android and mobile-compatible WebGL, portrait 9:16, top-down orthographic framing, and XY gameplay with Z-axis rotation.

## Core loop

1. A convoy of 6–8 robotic modules follows a winding predefined route toward the reactor.
2. The player holds one finger to shoot and moves it around the turret pivot; the gun aims in the opposite direction from the finger.
3. Projectiles damage individual modules. Destroyed modules disappear; survivors continue and leave gaps.
4. Destroying a highlighted weak point damages adjacent modules.
5. Destroy every module to win. Any surviving module reaching the reactor causes defeat.
6. Offer immediate restart after either outcome.

## Turret and input

- The base remains stationary. Only the gun rotates around its mount on the Z axis. Project the absolute pointer position into the XY plane through that mount, then aim **away from the pointer**, with a 180° offset: `aimDirection = pivotPosition - pointerWorldPosition`.
- Moving the finger around the pivot rotates the gun through all 360 degrees. This is absolute inverted aiming, without relative swipe movement, a virtual joystick, or direct touch-to-target aiming.
- Use frame-rate-independent exponential smoothing. Within a configurable dead zone around the pivot, retain the last rotation rather than normalizing an unstable near-zero direction. The muzzle follows the actual gun rotation; projectiles leave along its local +Y axis.
- Ignore gestures initiated over interactive UI. Moving an ignored gesture into the playfield does not start firing; the pointer must first be released.
- Holding a touch starts continuous shooting; moving updates aim; release stops shooting. Cancel interrupted input on focus loss, touch cancellation, or device loss.
- Mouse press/drag/release provides equivalent controls in the Editor and desktop WebGL. Keep device reads in the input layer.
- Use one finger with no separate fire button. The first accepted finger owns the hold until release or cancellation. Extra fingers neither fire nor take over; after cancellation or owner release with another finger held, release all pointers before starting a new gesture.
- Ammunition is infinite and there is no reload for the prototype. Input must respect game state and cannot fire after a terminal result.

## Convoy and route

Each module is an independent entity with its own health, collision representation, movement state, and visual feedback. Modules follow a shared predefined Dreamteck spline in the XY plane. Initial spacing must make the convoy recognizable.

Maintain consistent world-space movement speed along the route. Destruction must not interrupt survivors or close gaps; do not reindex living modules to remove spacing. Physical joints are unnecessary. Preserve stable original convoy order for weak-point neighbor selection.

The convoy takes eight Vacubots from the scene's PoolBoss through `PoolService`. Lethal damage stops movement and counts the kill immediately. The bot returns to the pool after 0.4 seconds so its destruction particles can play. Restart immediately returns any remaining bots and resets their health, hitboxes, visuals, and route positions for the next spawn.

Any living module reaching the reactor triggers defeat. The reactor starts at 1000/1000 HP by default. Damage updates its HUD and triggers feedback. Reaching zero raises a destruction event. Select route length, spacing, and speed together to support the intended session duration.

The reactor and Vacubot use the same `Health` component. Gameplay config supplies their starting and maximum HP. The reactor HUD displays whole HP and uses the actual HP fraction for its fill. Vacubot's `MMHealthBar` instantiates the world-space `RedProgressBar` prefab. Both prefabs show the damage actually applied, capped at the target's remaining HP.

`ReactorView` displays `reactor_active.png` while the reactor is alive and `reactor_destroyed.png` at zero HP, with operating glow and sparks disabled. Restoring health restores the active appearance. Sprite switching, re-enabling, and health reset were verified in Editor Play Mode.

## Weak point

One module contains a conspicuous vulnerable energy core, readable as a priority target without extensive instructions.

Proposed interpretation, to remain configurable:

- A dedicated weak-point hitbox has configurable health.
- Destroying the weak point destroys its host module.
- Apply configurable explosion damage to the immediately preceding and following modules in the **original convoy order**, only if each is still alive.
- Do not substitute another living module when an original neighbor is dead. At an end of the convoy, only the existing neighbor can be affected.
- Trigger the explosion once and provide distinctive visual/audio feedback. Overlapping host/core hitboxes must not cause unintended duplicate damage from one projectile.

The implemented Vacubot shares one Health component and one circular hitbox between the core and its host. The core replaces ordinary host HP with weak-unit HP. This interpretation is proposed, not an inflexible assessment assumption.

## Combat and configuration

- Projectiles originate at the turret muzzle and travel through the gameplay plane in the aimed direction.
- Each projectile normally damages one target, then stops affecting gameplay. Handle multiple callbacks/colliders without duplicate damage.
- Use Physics2D hit detection reliable across supported frame rates, including fast projectiles (for example, appropriate continuous collision detection or swept queries). Verify the chosen approach.
- Configure module/core health, projectile damage, fire rate, projectile speed, convoy speed, and explosion damage through gameplay configuration. Keep route spacing and presentation parameters tunable where useful.
- Clearly communicate aiming, firing, impact, damage, and destruction. Resolve health/destruction in gameplay logic immediately; visual cleanup may finish afterward.

## Turret implementation and verification

- `Assets/_Game/Turret/Prefabs/Turret.prefab` contains the stationary base, independent gun pivot, muzzle, coordination/orientation/shooting components, and a turret-owned adapter around More Mountains pooling. `GamePlay` supplies its camera through `GameLifetimeScope`; scene injection owns turret initialization.
- `Projectile.prefab` uses a swept Physics2D circle query against live enemy Health, chooses the nearest valid enemy hit, applies `DamageDealer` once, and returns to its pool on impact or expiry. It cannot damage the reactor. Victory and defeat preserve the turret’s final aim, stop firing, and return active shots. Restart resets aim, pointer ownership, cadence, projectile state, and optional feedback work.
- `GameplayConfig` controls fire rate, projectile speed/damage/lifetime, aim dead zone (0.25 world units), and aim sharpness (30). The `Aim Follow Multiplier` on `TurretOrientation` scales aim sharpness (default 0.75). Lower values make the gun follow the pointer more slowly. Ammunition is unlimited. Optional shooting and impact `MMF_Player` fields are unassigned and null-safe. Existing enemy feedback calls also tolerate unassigned references.
- The supplied turret artwork is wired into the prefab. The projectile currently uses an explicitly temporary amber line; dedicated projectile artwork matching the reference still needs to be supplied.
- On 2026-12-12, Unity CLI 1.3.0 / Editor 6000.6.3f1 compiled the change successfully. An ephemeral CLI validation utility passed 48 checks in Play Mode: a one-degree sweep of all 360 directions, stationary mount/base and muzzle alignment, near-pivot stability, smooth aim and fire cadence at simulated 30/60/120 FPS, mouse/touch ownership and cancellation, UI-start rejection, swept enemy damage at 500 units/second, single-hit behavior, lifetime/pool reuse, terminal states, original-order weak-point neighbors, and repeated restarts. The UI check temporarily placed the real pause button inside the CLI viewport; it is not evidence of device UI hit testing.
- Separate fresh Play sessions exercised queued New Input System mouse and touch events through the advancing player loop. Each approximately 1.05-second hold produced three projectiles; touch movement updated position, and no additional shots appeared during the 0.5-second post-release observation. These are simulated devices, not Android or browser tests. Frame-rate checks invoked the relevant updates with controlled deltas; they do not establish device performance.
- A portrait Game View capture was compared with `Assets/_Art/References/target.png` for turret placement, base size, mount, and barrel geometry. Existing environment/HUD differences remain outside this turret task. Final manual checks: physical single-touch and focus interruption on Android; mouse/touch in WebGL; interactive UI rejection at target aspect ratios/safe areas; sustained aim/fire feel and balance; final projectile artwork and optional feedback contents.

## Level and camera

One static portrait gameplay screen shows the complete route without camera scrolling. A winding road connects the convoy spawn area to a visually distinct energy reactor. Position the stationary turret for useful path coverage. Keep targets and UI readable throughout traversal, near screen edges, and across target aspect ratios/safe areas.

## States and restart

| State | Required behavior |
| --- | --- |
| Ready | Initialize the level and show minimal guidance. Exact initial start trigger remains an implementation decision. |
| Playing | Enable aiming, firing, movement, damage, and outcome checks. |
| Victory | All modules destroyed; show result and restart. |
| Defeat | A surviving module reaches the reactor; show result and restart. |

Terminal states stop gameplay interactions, firing, further damage, and convoy movement. The first callback that commits a result wins. A living module reaching the reactor commits defeat before applying its arrival damage. Depleting the reactor during play also commits defeat. Later callbacks cannot replace a committed result.

Restart resets module health/original order/alive state/positions, weak-point state, projectiles/pools, route progress, input ownership and fire cadence, counters/timer, result UI, and active feedback/async work. Repeated restarts must not accumulate subscriptions or stale callbacks.

The result buttons start the next run in the loaded gameplay scene. Retry keeps the current level index. The victory button advances the index before rebuilding the level.

Unity 6000.6.3f1 Play Mode checks covered projectile damage, original-order weak-point neighbors, reactor damage and destruction, victory and defeat, and the Retry button. Source-specific invulnerability was also checked at simulated 30, 60, and 120 FPS. Android and WebGL behavior remain unverified for this change.

## UI and UX

- Destroyed-module counter (`destroyed / total`, starting at `0 / 8`) and individual enemy health indicators. Count chain-reaction kills and reset the counter on restart.
- Clearly highlighted weak point and minimal first-time control guidance.
- `ControlTipsPanel` shows **HOLD & DRAG TO SHOOT** and an animated hand when each run starts. The first accepted gameplay press dismisses the text for that run. The hand pauses and hides during a hold, resumes on release or cancellation, and hides in the settings pause and after either outcome. The hand follows a lower semicircle around the gun pivot, with a pulsing ring at the fingertip.
- Victory/defeat screens with an immediate restart button.
- Optional time indicator if beneficial; it is informational and introduces no timer-based defeat condition.

Avoid unnecessary menus and UI complexity. Reactor arrival is the primary defeat condition.

## Game feel and art

Prioritize responsive aiming, visible projectiles/trails, muzzle flash, turret recoil, impact effects, enemy hit flash, destruction effects, a distinctive core explosion, subtle camera shake, and clear audio feedback. Use Feel and DOTween where appropriate. Feedback must not obscure targets, reduce readability, or determine simulation outcomes.

Use clean, mobile-oriented, stylized sci-fi visuals with strong silhouettes and minimal clutter:

| Element | Direction |
| --- | --- |
| Enemy modules | Red |
| Player turret | Blue/cyan |
| Reactor | Green |
| Vulnerable core | Yellow/orange |
| Road/environment | Readable markings and subordinate environmental detail |

## Initial balance — requires playtesting

| Parameter | Starting value |
| --- | --- |
| Convoy size | 8 modules |
| Target session | 30–60 seconds |
| Ordinary module health | 12 |
| Weak-point health | 4 |
| Projectile damage | 1 |
| Fire rate | 2.5 shots/second |
| Explosion damage per eligible neighbor | 6 |
| Leading module arrival without interference | Approximately 55 seconds |
| Convoy speed and spacing | 0.62 world units/second and 1.1 world units between centers |
| Projectile speed / lifetime | 18 world units/second / 3 seconds |

These are configurable hypotheses, not a verified difficulty budget. Tune after testing hit rates, weak-point usefulness, and completion duration.

## Out of scope

Meta progression, currency/economy, weapon upgrades, extra levels/turret types, multiplayer, monetization, advertising/analytics SDKs, complex enemy AI, and unrelated inherited gameplay features.

## Acceptance criteria (not yet validated)

- One playable level with 6–8 modules following the route in XY.
- One-finger aiming/continuous shooting and equivalent Editor/desktop WebGL mouse controls.
- Independent damage/destruction; survivors keep moving and destroyed modules leave gaps.
- One identifiable weak point with configurable damage to eligible original-order neighbors.
- Correct, mutually exclusive victory/defeat and immediate, complete restart.
- Clear aiming, firing, hit, destruction, and weak-point feedback with readable UI.
- A playable Android build or mobile-compatible web build, validated on its target.
- Observed gameplay sessions within the 30–60 second target after balancing.

Record evidence as implementation proceeds. Compilation alone does not establish gameplay, visuals, balance, or platform acceptance.
