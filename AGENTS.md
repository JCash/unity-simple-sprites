# Repository Guidelines

## Project Structure & Module Organization
This Unity project targets editor version 6000.2.9f1. Gameplay assets live under `Assets/`, with scenes in `Assets/Scenes` and shared render/input settings in `Assets/Settings`. Project configuration (graphics, input, scripting symbols) resides in `ProjectSettings/`. Dependency versions are pinned in `Packages/manifest.json`; update packages through the Unity Package Manager rather than editing generated cache folders. `Library/`, `Temp/`, and `Logs/` are build artifacts and should stay untracked.

## Build, Test, and Development Commands
Open the project through Unity Hub or from the CLI:
`/Applications/Unity/Hub/Editor/6000.2.9f1/Unity.app/Contents/MacOS/Unity -projectPath "$(pwd)"`
Build a desktop player in batch mode with:
`/Applications/Unity/Hub/Editor/6000.2.9f1/Unity.app/Contents/MacOS/Unity -projectPath "$(pwd)" -quit -batchmode -logFile Logs/Build.log -buildTarget StandaloneOSX -buildPlayer Build/Standalone/MyProject.app`
Use the generated `My project.slnx` solution with Rider or Visual Studio for C# editing and IntelliSense.

## Coding Style & Naming Conventions
Adopt 4-space indentation and UTF-8 encoding. Class and method names use PascalCase, while local variables and non-serialized fields use camelCase. Private serialized fields prefer `_camelCase` with `[SerializeField]`. Scene files and prefabs use PascalCase with a clear noun (`SampleScene`, `PlayerController`). Input actions and assets use descriptive kebab-case (`player-actions.inputactions`). Favor Unity's `var` keyword sparingly—declare numeric types explicitly for clarity. Run your IDE's C# formatter before committing.

## Testing Guidelines
The project ships with the Unity Test Framework (`com.unity.test-framework`). Place edit-mode tests under `Assets/Tests/EditMode` and play-mode tests under `Assets/Tests/PlayMode`. Execute tests locally or in CI with:
`/Applications/Unity/Hub/Editor/6000.2.9f1/Unity.app/Contents/MacOS/Unity -projectPath "$(pwd)" -runTests -testPlatform EditMode -logFile Logs/EditModeTests.log -testResults Logs/EditModeResults.xml`
and repeat with `-testPlatform PlayMode` for runtime coverage. Failing tests must be fixed before merging.

## Commit & Pull Request Guidelines
While the repository currently lacks tracked Git history, follow an imperative, present-tense subject line under 72 characters (e.g., `Add tilemap collision helpers`). Group related scene, script, and asset changes together and exclude generated folders. Pull requests should list the test commands you ran, reference tracked issues, and provide screenshots or clips for visible changes. Request at least one peer review before merging.

## Asset Management & Scene Workflow
Keep a single authoritative scene per feature branch. Use additive scenes for modular levels and commit only intentionally modified assets. When updating Input System assets, regenerate the C# class and confirm references before submitting.
