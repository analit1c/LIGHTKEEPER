# LIGHTKEEPER

A cozy low-poly fishing and lighthouse life simulation where you care for a small island, catch fish, and slowly restore your lighthouse.

## Team

| Full name | Student number | GitHub username | Role |
|---|---|---|---|
| **Dauren Gabdrakhmanov** | **2404040026** | [@analit1c](https://github.com/analit1c) | Solo developer, game design, programming, level design, testing, and audio integration |

> This is a solo project. Add the exact full name and student number required by the course before submission.

## Concept

LIGHTKEEPER is a small, relaxing life simulation set on a quiet forest island. The player lives beside an old lighthouse, fishes from a wooden pier, and uses the catch for food or coins. Coins can be spent on up to three simple lighthouse upgrades. The island is designed as a compact 10 by 10 grid, with clear paths and open spaces so the player remains easy to see. The demo focuses on a complete, pleasant gameplay loop rather than a large amount of content.

## Genre & Mood

- **Genre:** Cozy life simulation, light fishing, and exploration.
- **Mood:** Calm, warm, quiet, and welcoming.
- **Visual direction:** Low-poly 3D environment, readable shapes, soft lighting, an angled top-down camera, and a warm campfire near the lighthouse.

## Core Loop

1. Walk around the island and visit the pier.
2. Cast the fishing rod and wait for a bite.
3. Catch a fish and add it to the inventory.
4. Return to the lighthouse area and choose to eat the fish or sell it.
5. Use coins to improve the lighthouse, up to level 3.
6. Keep an eye on hunger, health, and stamina while enjoying the island.

## Controls

| Input | Action |
|---|---|
| WASD | Move |
| Shift | Sprint while stamina is available |
| E | Interact with nearby objects |
| Left mouse button | Cast the fishing rod / confirm a fishing action |
| Escape | Close the current menu |

Controls may be adjusted during playtesting and will be updated here if they change.

## Scope

**Included in the demo**
- One small island built on a 10 by 10 cell layout.
- One simple lighthouse building occupying one cell, with a cozy living/lookout room.
- One fishing pier occupying one cell.
- Forest, simple paths, open clearings, and a campfire with a gentle flame and glow effect.
- Player movement with a simple, readable walk animation.
- Basic fishing sequence: cast, wait for a bite, and catch.
- Ordinary and rare fish, with a 1% rare-fish chance.
- Inventory choice to eat or sell caught fish.
- Health, hunger, and stamina, with forgiving survival tuning.
- Up to three lighthouse upgrade levels.
- Basic saving and respawning.

**Not included in this demo**
- Multiplayer or online features.
- Large procedural worlds or multiple islands.
- Complex crafting, farming, quests, or combat.
- Complex building interiors or a detailed lighthouse restoration simulation.
- Advanced character rigs or highly complex animation systems.

The island grid is 10 by 10 cells (100 cells total). The lighthouse and pier each use one cell. The remaining space is mainly forest, paths, and small clearings.

## Gameplay Rules

| System | Initial design |
|---|---|
| Health | 100 |
| Hunger | 100, decreases slowly over time |
| Stamina | 100, recovers over time |
| Sprint | Hold Shift, consumes stamina and increases hunger drain |
| Food | Eating fish restores hunger |
| Empty hunger | Health gradually decreases |
| Respawn | Respawn near the lighthouse after death |
| Death penalty | Lose 10 coins |
| Ordinary fish | Sell for 1 coin |
| Rare fish | Sell for 5 coins |
| Rare fish chance | 1% |
| Lighthouse | Maximum of 3 upgrade levels |

These values are starting balance targets and may be tuned during testing.

## Audio Vision

The sound should support a peaceful island atmosphere and make important actions easy to understand without making the game noisy.

- **World sound:** Soft wind, distant water, and a quiet forest ambience create a calm sense of place.
- **Key sound 1 — Fishing bite:** A short, clear cue tells the player when a fish has bitten, so the player does not need to stare at the rod.
- **Key sound 2 — Catch result:** A pleasant catch sound gives feedback when the fishing action succeeds.
- **Key sound 3 — Campfire:** A subtle looping crackle makes the lighthouse area feel warm and lived-in.

Audio files will be added by the developer. No third-party audio assets are included at this stage.

## Sound List

| # | Sound | Category | Trigger | Where/When | Source | Why | Status |
|---:|---|---|---|---|---|---|---|
| 1 | Island ambience | Ambient | Continuous while playing | Across the island | To be added by developer | Establishes a calm outdoor atmosphere | Planned |
| 2 | Water and shoreline | Ambient | Continuous or near the coast | Around the pier | To be added by developer | Makes the fishing area feel alive | Planned |
| 3 | Fishing bite cue | Gameplay | Fish bites | During fishing | To be added by developer | Clearly signals when to react | Planned |
| 4 | Fish catch | Gameplay | Successful catch | At the pier | To be added by developer | Rewards the player and confirms success | Planned |
| 5 | Campfire crackle | Ambient | While fire is active | Near the lighthouse | To be added by developer | Adds warmth to the home area | Planned |
| 6 | UI confirmation | UI | Sell, eat, or upgrade action | Menus | To be added by developer | Confirms player choices | Planned |

## Credits & Licences

- No third-party assets or audio files have been added yet.
- Any external assets added later must be listed here with their creator, source link, and licence.
- Original project code and project-specific content will be credited to the solo developer.

## Development Notes

- **Engine:** Unity 6000.6.8f1
- **Art direction:** Simple low-poly 3D.
- **Animation direction:** Small, polished-enough animations with simple implementation. Prioritize readability and reliability over complex rigs or animation graphs.
- **Backup:** Keep a separate local backup outside the repository, for example `C:\\LIGHTKEEPER_BACKUP`.
- **Audio:** Audio files are intentionally left for later integration.
