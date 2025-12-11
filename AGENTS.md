# Repository Guidelines

## Project Structure & Module Organization
Unity assets live under `Assets`, with gameplay scripts in `Assets/Script`, reusable prefabs in `Assets/prefab`, and core scenes (menu, arena, etc.) in `Assets/Scenes`. Engine and package metadata sit in `ProjectSettings` and `Packages`. Keep work-in-progress assets inside `_Recovery` until stabilized, and place shared config (input maps, URP profiles) back into the root of `Assets` so other contributors can locate them quickly.

## Build, Test, and Development Commands
Use the Unity Editor (2022 LTS or newer) to iterate locally; open the project via Unity Hub and target the `Tenzin_Army.sln`. Headless builds can be produced with `Unity -batchmode -quit -projectPath "$(pwd)" -buildWindows64Player Builds/TenzinArmy.exe`, which generates a desktop build at `Builds/`. Automated tests can run through `Unity -batchmode -projectPath "$(pwd)" -runTests -testResults Logs/test-results.xml -testPlatform PlayMode`. Keep the `Logs/` artifacts for troubleshooting failed CI runs.

## Coding Style & Naming Conventions
Prefer four-space indentation and braces on new lines for C#. Game scripts should follow Unity patterns: PascalCase for classes and public members (`PlayerMovement`, `MaxSpeed`), camelCase for private fields, and ALL_CAPS for serialized constants. Group related MonoBehaviours (movement, combat, UI) into subfolders under `Assets/Script` when they exceed five files. Before submitting, run the Unity formatter or `dotnet format Tenzin_Army.sln` to normalize whitespace and `using` ordering.

## Testing Guidelines
Play Mode smoke tests should exercise spawning (`EnemySpawner`), player upgrades, and UI feedback (`HealthBar`, `Killcounter`). Create new tests inside `Assets/Tests/PlayMode` and mirror the `ClassNameTests` naming. Aim to cover any new public API and ensure hit feedback/regression scenarios are asserted in the Test Runner. When manual verification is unavoidable, document reproduction steps in the pull request and record the active scene + inspector values used.

## Commit & Pull Request Guidelines
Git history currently uses short, imperative messages (`Initial commit`). Continue that style: `"Add bullet pooling"` or `"Fix enemy navmesh"`. Each pull request should include a concise summary, testing notes (commands executed or manual steps), references to Jira/GitHub issues, and—when gameplay-visible changes occur—animated GIFs or screenshots captured in the relevant scene. Keep diffs focused; split large art drops and script rewrites into separate commits to ease review.

## Asset & Scene Workflow
When touching a scene in `Assets/Scenes`, note the Unity version in the PR to prevent downgrade conflicts. Prefabs under `Assets/prefab` are the single source of truth for enemies, bullets, and pickups; override them inside the prefab editor and apply changes immediately so scenes stay clean. Large binary assets (audio, textures) should be imported via Git LFS before pushing. Clean up the `Temp/` and `Library/` folders locally—never commit them.
