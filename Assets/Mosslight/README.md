# Mosslight

An original, small cartoon action-platformer prototype for Unity 6000.2.13f1. Explore the Lantern Grove as Sprig, an acorn-capped knight, collect three light seeds, defeat the Briar Guardian, and reach the lantern gate. Inspired by the exploration and melee combat of metroidvania games; all characters and vector artwork are original.

## Play

Open `Assets/Mosslight/Scenes/Mosslight.unity` and press Unity's Play button. Choose **Enter the grove**, or press Enter. If the scene is missing, use **Mosslight → Create or open adventure**.

The Windows player is built into `Builds/Mosslight/Mosslight.exe`. Keep the executable beside its data folder and DLLs. Use **Mosslight → Build Windows player** to rebuild.

| Action | Keyboard / mouse | Controller |
| --- | --- | --- |
| Move | A / D or left / right arrows | Left stick |
| Jump; release for a shorter jump | Space or W | South / A |
| Sword attack | J or left mouse button | West / X |
| Dash | Left Shift or K | Right shoulder |
| Rest at a lantern | E | North / Y |
| Start / pause / resume | Enter; Escape during play | Start |
| Menu navigation | Mouse or arrows and Enter | D-pad and South / A |

The three seeds sit on elevated ruins. Lanterns near the start and beyond the second gap restore all five health points and set a checkpoint. Dashes briefly protect against contact damage. Jump over the Guardian's telegraphed charge or dash through it, and attack during its recovery. The exit requires all three seeds and the defeated Guardian.

Death offers a retry at the most recently activated lantern, preserving collected seeds and defeated enemies for the current run. **Play again** and **Return to title** reload the scene with fresh enemies, seeds, health, and counters. Checkpoints do not persist after closing the game. Music and sound volume do persist locally.

## Implementation

- `MossGame.cs`: one owner for title, gameplay, pause, loss, and win; progression, checkpoint interactions, particles, and camera setup.
- `MossHero.cs`: Rigidbody2D movement, buffered jumps, coyote time, variable jump height, dash cooldown, melee, damage, and hit protection.
- `MossEnemy.cs`: ledge-aware beetle patrols, Guardian windup/charge/recovery, damage, and defeat.
- `MossWorld.cs`: deterministic level construction, solid platforms, gaps, layered parallax forest, lanterns, collectibles, and enemies.
- `Ink.cs`: original mesh artwork with consistent outlines and linear-color-space conversion. Meshes are released when objects are destroyed.
- `MossHUD.cs`: TextMesh Pro/uGUI menus, health, dash indicator, seed count, boss health, control hints, and audio sliders.
- `MossAudio.cs`: synthesized melody and action cues, with shared music/SFX gains.
- `Editor/MosslightSetup.cs`: scene generation and Windows build commands.

The scene has a bootstrap object; it constructs the authored level at runtime. Edit level placements in `MossWorld.Build`, or change the controller's public tuning fields. This is a compact playable level, not a full metroidvania campaign: it has no world map, inventory, ability unlock tree, hand-drawn animation sheets, or disk-based campaign saves.

## Art direction

Storybook forest with flat vector shapes, dark ink outlines, a leaf cloak, and warm acorn and lantern accents.

Palette: ink `#182D38`, face/highlights `#FFF0C4`, mint `#9FE3BD`, moss `#4E9D86`, lantern gold `#F9C875`, coral `#ED907C`, ruin blue `#527D91`. Background shades derive from blue-green forest values.

Mood: a cool moonlit grove with small pockets of warm lantern light. The 2D depth treatment uses parallax, color separation, silhouettes, and outlines; it does not use a 3D toon-lighting pipeline.

## Project integration

The original `Assets/Scenes/SampleScene.unity`, its player/enemy scripts, and original artwork remain unchanged. Mosslight is first in the Editor build scene list; the standalone build helper explicitly includes only Mosslight. Existing uncommitted settings were preserved.

Added packages: Cinemachine 3.1.8 for the follow camera and impulses, and Unity Pipeline 1.0.1 for local editor verification. Imported TextMesh Pro Essential Resources. A Resources material pins the runtime artwork shader into player builds.

Pre-change copies were made in `Temp/restore/mosslight`; Unity cleared that temporary directory when opening, so those copies are not a permanent backup. The original test scene and scripts were not edited. To remove this prototype, remove `Assets/Mosslight` and its build-scene entry, then remove only the added packages if unused. Do not blindly revert the user's pre-existing settings changes.

## Verification

Unity compilation and live runtime checks covered title boot, grounding, actual queued keyboard movement/jump/dash, lantern healing, seed pickups, sword hits, beetle rewards, pause, loss, checkpoint retry, Guardian engagement and defeat, win gating, music volume, and complete scene reset. Temporary verification code is outside Assets and is not shipped.

Art review corrected vertex colors for the project's linear color space, reduced low canopy clutter, fixed slider fill anchors, and added URP camera data. Boss engagement and its HUD stop when the hero leaves the arena. Captures and the detailed runtime check report are in `Temp/Mosslight` (Unity may clear Temp on a later launch).

Durable copies of the title, gameplay, and Guardian captures, runtime check results, and build summary are in `Documentation/Mosslight`. Final Windows x64 build: succeeded, 0 errors, 0 warnings; 103,667,099 bytes reported by Unity. The executable itself is 667,648 bytes and requires its adjacent player data and libraries.

Guidance consulted: Unity craft references for art direction, playable loop, camera rigs, game feel, game audio, game shell, and visual scorecard; legacy 2D physics; uGUI layout; Unity CLI/Pipeline play verification. API references: [Rigidbody2D (Unity 6.2)](https://docs.unity3d.com/6000.2/Documentation/ScriptReference/Rigidbody2D.html), [SceneManager.LoadScene (Unity 6.2)](https://docs.unity3d.com/6000.2/Documentation/ScriptReference/SceneManagement.SceneManager.LoadScene.html), and [uGUI Canvas](https://docs.unity3d.com/Packages/com.unity.ugui@2.0/manual/UICanvas.html).

The initial review scored palette and UI at 2/5 due to washed-out mesh colors and overflowing sliders; the other axes were 3/5. Visual scorecard after the fixes (prototype quality):

- Palette discipline: 3/5 — consistent forest palette, corrected linear vertex colors.
- Style uniformity: 3/5 — shared outlined vector vocabulary for hero, creatures, and props.
- Outline/depth: 3/5 — outlined gameplay shapes with layered, quieter background silhouettes.
- Silhouette: 3/5 — acorn cap, leaf plume, cloak, and thorn sword distinguish the hero.
- UI intentionality: 3/5 — themed title, aligned HUD, legible controls, and bounded sliders.
- Feedback visibility: 3/5 — visible sword arcs, damage/pickup motes, health, and boss telegraphs.

Audio uses synthesized clips and shared gain controls; authoring a dedicated AudioMixer remains a future polish step. Controller bindings are implemented; the automated input checks used keyboard controls.
