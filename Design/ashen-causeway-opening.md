# Emberwatch — The Ashen Causeway: first jump

**Goal:** A first-time player sees where to land before jumping, then learns that an Ember lights a checkpoint. The opening teaches movement and jumping, not combat.

## Player sequence

| Beat | What the player sees and does |
| --- | --- |
| Spawn, x=0 | Quiet flat runway. A small `← → / A D` cue near the character fades after movement. Keep the background low-contrast; only the Ember across the gap should use animated amber. |
| Approach, x≈4–5 | Stand still and the frame must already show the hero, near lip at x=7, the entire gap, far lip at x=9, and the first Ember. Use a light stone rim on both lips and dark negative space in the gap. A small `Space` cue appears above a stone mark around x=4.5, before the lip; no modal or camera cut. |
| First jump | Preserve both lips and the landing platform in frame until the player lands. Keep the first landing free of enemies. The player should be able to follow the prompt while holding right without having to brake in midair. |
| Reward | Put the first Ember in the landing lane, starting the playtest at x≈14, y=2. Play the existing pickup chime, advance the HUD count, and light a small persistent amber checkpoint marker on the platform. On a miss before pickup, retain the existing respawn at the start. After pickup, verify that a fall returns the player to the lit platform. |

## Handoff and playtest

- Keep the existing first gap (x=7→9) and platform top (y=0.6) for the first pass. Current Ember is x=12; x≈14 is a proposed placement, not an implemented change.
- At current scene settings, a simplified ballistic estimate gives ~10 units of horizontal travel to the higher surface at full speed; a jump at x=6 could land near x=16, the far edge of the first platform. This is not a Unity measurement. Test the prompted jump at x=4–5 and a late jump near x=6. If the late jump overshoots, add safe landing room before changing global jump feel; check that the next gap still works.
- In Play Mode, pause at x≈4–5 on desktop and at the narrowest supported viewport. The hero, both lips and the Ember must be fully visible together without input. Then test one held-right jump from the mark: land safely, collect the Ember without a second jump, and confirm checkpoint respawn.
