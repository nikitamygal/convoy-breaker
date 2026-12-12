# Convoy Breaker — agent instructions

## Project and documentation

Convoy Breaker is a portrait (9:16), top-down 2D sci-fi defense shooter for Android and WebGL. A stationary turret destroys a robotic convoy before it reaches an energy reactor. Scope: one level and 30–60 second sessions.

[SETUP.md](SETUP.md) records verified configuration and workflows; [CORE_GAMEPLAY.md](docs/ai/CORE_GAMEPLAY.md) defines mechanics and acceptance; [README.md](README.md) is the public overview. Treat inherited documentation/tools as legacy evidence and validate their relevance before using them. Distinguish target requirements from implemented behavior.

Stack: Unity 6 (`6000.6.3f1`), C#, URP, New Input System, VContainer, UniTask, DOTween, More Mountains Feel/Tools, Dreamteck Splines, and Unity CLI. Use only dependencies actually present. URP 2D is the target; current Universal 3D configuration has not been migrated.

## Architecture

- Inspect relevant existing code, assets, namespaces, and APIs before editing. Extend suitable services rather than introducing duplicate managers or a new framework.
- Use a pragmatic, maintainable, service-oriented architecture. Prefer composition over inheritance; apply SOLID where useful. Avoid speculative abstractions, excessive interfaces, global mutable state, and unnecessary singletons.
- Separate gameplay logic, presentation, input, and infrastructure. Prefer plain C# for gameplay rules/services. Use MonoBehaviour primarily for Unity lifecycle, component integration, and presentation. Use interfaces at meaningful architectural boundaries.
- Use ScriptableObject configuration where beneficial. Inspect the existing `GameplayConfig` before extending configuration; keep balancing values configurable rather than buried in controllers.
- Use New Input System in the input layer and expose intent to gameplay. Use Dreamteck Splines for convoy movement. Keep gameplay simulation independent of visual effects.
- Use UniTask when appropriate; propagate cancellation and respect scope/object lifetimes. Unsubscribe events and release owned resources on disposal/destruction.
- Use DOTween for presentation/transitions and Feel for audiovisual feedback. Feedback completion must not determine entity life or game outcomes.

## Dependency injection

- Use VContainer for service registration and scene dependencies. Existing composition roots are `RootLifetimeScope`, `BootstrapLifetimeScope`, and `GameLifetimeScope`; inspect registrations and initialization ordering before changing them.
- Match service lifetimes to ownership. Container singletons do not justify static mutable state. Register lifecycle interfaces deliberately and preserve shared instance identity.
- Reusable prefabs may serialize local components/assets, but receive scene-only references (such as the route or reactor) from their composition root. `GameObject.Find`, `FindAnyObjectByType`, and similar searches are not substitutes for DI.
- Use `[SerializeField]` or cached `GetComponent` for prefab-local references as appropriate. Inject spawned objects through existing helpers where suitable; do not assume Unity `Start` waits for asynchronous initialization.

## C# and Unity conventions

- Preserve established `Game.*` namespaces, layout, braces, and spacing. Use PascalCase for types/methods/properties and `_camelCase` for private fields. Use explicit `[SerializeField]` for Inspector fields; do not refactor unrelated legacy public fields.
- New gameplay uses XY positions and rotation around Z. Use Physics2D collision/hit detection; mixing Physics2D and Physics3D needs explicit justification. These are target requirements, not a claim that legacy scenes comply.
- Cache frequently accessed components, avoid unnecessary hot-path allocations and `Update` methods, and pool repeatedly spawned objects where justified.
- Keep changes focused. Do not rename namespaces, alter assemblies, upgrade packages, modify project settings, or remove legacy assets as incidental cleanup.

## Unity CLI workflow

- Use Unity CLI as the primary interface for supported Editor operations. Check `unity --version`, discover with `unity commands --grep <term>`, and inspect the selected command's `--help`. Never invent commands, arguments, flags, or capabilities.
- Target this checkout explicitly using `--project-path` where supported; `open`, `build`, and `test` take a positional project path. Never drive another checkout's Editor.
- Check `unity status --project-path . --format json` before live work. Live operations require Pipeline, currently absent. Do not silently install it or interpret unavailable integration as proof an Editor is stopped.
- Inspect relevant assets/scenes/components before mutation. Discover connected Editor commands and their help before using them; top-level command availability does not prove a particular live command exists.
- Validate compilation after code changes. Inspect Console errors and warnings after significant changes without clearing the user's Console. Report exact results and unavailable checks.
- Use a temporary Editor utility when required operations are unavailable through CLI and Editor APIs are necessary. Explain why, keep it scoped, and remove temporary code afterward. See SETUP for the verified CLI baseline.

## Scenes and assets

- Prefer Unity Editor APIs through available CLI operations for asset changes. Do not require Unity MCP. If direct serialized editing is necessary and safer, inspect the existing schema/references first and validate the result.
- Preserve GUIDs, `.meta` files, prefab connections, overrides, and serialized references. Never manually invent GUIDs or serialized property names; let Unity generate asset identities.
- Wire required Inspector/component references into actual scenes/prefabs. Code alone does not complete a gameplay feature. Avoid unrelated serialization churn.
- Never claim running Editor inspection, visual validation, Play Mode, or builds without evidence.

## Validation, maintenance, and definition of done

- Run checks appropriate to the change: links/diff checks for documentation, compilation and meaningful rule tests for code, reference checks and Play Mode for integrated gameplay, and device/browser checks for platform claims.
- When implementing gameplay, cover input cancellation, independent module destruction, original-order weak-point neighbors, mutually exclusive terminal outcomes, full restart reset, and supported frame rates.
- Keep documents focused: AGENTS defines development rules; README overview/status; SETUP environment/workflows; CORE_GAMEPLAY mechanics. Update affected documents when decisions change and avoid unnecessary duplication.
- Work as one agent and preserve unrelated uncommitted changes. Review legacy repair/setup tools before executing them.
- Done means authorized changes are integrated, relevant available checks pass, the Git diff is reviewed, and documentation reflects reality. Finish with modified files, verification evidence, limitations, and exact remaining manual checks. Never label planned functionality, unrun tests, or unbuilt platforms as complete.

## Unity CLI Integration

- Use Unity CLI 1.3.0 or a compatible newer version.
- Use Unity CLI as the primary interface for Unity Editor operations.
- Load the unity-cli and unity-pipeline skills.
- Run Unity CLI commands from the project root.
- Verify Editor connectivity with `unity status`.
- Discover Editor commands using `unity command`.
- Search available commands using `unity commands --grep`.
- Check Console status before and after Editor modifications.
- Prefer Unity CLI and Unity Editor APIs over manual YAML editing.
- Do not use MCP when Unity CLI provides equivalent functionality.
- Never invent CLI commands or parameters.

## Architecture rules

- Always follow SOLID, DRY, and KISS: give each class one responsibility, depend on
  clear contracts, reuse shared logic, and choose the simplest design that meets the task.
- Preserve `RootLifetimeScope`, `BootstrapLifetimeScope`, `GameLifetimeScope`, and the
  `EntryPoint → Loading → GamePlay` flow. Root must not retain level object references.
- A singleton registered in `GameLifetimeScope` lives for that scope's lifetime.
- Plain services receive constructor dependencies; MonoBehaviours use `[Inject]`.
  Keep `Resolve` at existing composition boundaries rather than in new gameplay logic.
- Respect `InjectMonoBehaviour` / `SceneInjector` and `InjectAndInitialize` lifecycle.
  Do not run initialization, start callbacks, or subscriptions twice.
  UI follows its own `GUIService → UIPanel.Init → UIElement` path.
- Execute commands directly through services; publish completed facts through the
  existing `IEventBus` where useful. Owners must release their subscriptions.

## Visual Fidelity Rules

- `Assets/_Art/References/target.png` is the authoritative visual target, not merely a source of inspiration.
- Match the reference as closely as possible in proportions, geometry, colors, outlines, lighting, shading, typography, and visual hierarchy.
- Do not reinterpret or simplify the established art style without approval.
- Do not substitute unrelated assets or default Unity UI elements.
- Do not use procedurally generated artwork as final artwork when it cannot match the reference quality.
- If suitable artwork is unavailable, use temporary placeholders and explicitly report which assets need to be created externally.
- Capture a Game View screenshot after visual changes and compare it against the reference.
- Identify and correct visible discrepancies before completing the task.
