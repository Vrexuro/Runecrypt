# Combat Room (Arena) Design and Floor Generation in Top-Down Roguelites (Gungeon, Isaac, Hades, Nuclear Throne)

Scope: principles, patterns and numbers for ~10 hand-authored 30x17-tile combat rooms (text maps) plus a 10-14 room grid floor generator (random walk, boss at farthest dead end, treasure at another dead end), for a dark game where light is a rule. Research only; no layouts or assets copied.

## Q1. Enter the Gungeon: room authoring, categories, cover, floor stitching

### Takeaway
Gungeon uses hand-designed, individually playtested rooms that are placed by a generator following hand-authored "flow" graphs (tree plus a few loops) per stage; room types are typed (normal, hub, reward, boss, connector, injected specials) and each room is meant to make the environment matter (flippable tables, barrels, chandeliers).

### Cited Findings
- Each stage has several hand-authored "flow" files (The Hollow: 4, Gungeon Proper: 8). A flow is a directed graph with no positions: a tree from a root plus extra edges that make loops. Flows are built around a distinct feature (a big loop, a multi-way fork, a route through the shop). — [Boris the Brave, Dungeon Generation in Enter the Gungeon](https://www.boristhebrave.com/2019/07/28/dungeon-generation-in-enter-the-gungeon/)
- Room categories: Normal (combat), Hub (larger, more exits), Reward, Boss, Connector (enemyless, often with an environmental hazard, often long and thin so orientation matters); special rooms (vendors, jails, fireplace, elevator, secret) are added by "node injection" rather than placed in the base flow. — [Boris the Brave](https://www.boristhebrave.com/2019/07/28/dungeon-generation-in-enter-the-gungeon/)
- Node injection data = room type + insertion point + spawn probability + preconditions. Example: secret rooms have 90% spawn chance, usually at dead ends, 1/5 chance of attaching to any room. — [Boris the Brave](https://www.boristhebrave.com/2019/07/28/dungeon-generation-in-enter-the-gungeon/)
- Room pool size: stage 1 has nearly 300 candidate rooms; a room is not picked twice in one floor. — [Boris the Brave](https://www.boristhebrave.com/2019/07/28/dungeon-generation-in-enter-the-gungeon/)
- Flow transforms: some nodes are replaced by a random-length line of rooms (only on later, larger stages); some sections have alternate paths, one picked at random (used in two places). — [Boris the Brave](https://www.boristhebrave.com/2019/07/28/dungeon-generation-in-enter-the-gungeon/)
- Layout: loops cut into "composites"; trees laid out depth-first, choosing exit pairs far from used exits, backtracking up to 3 times; loops built from both ends, closed with a small room or a pathfound corridor of 4-30 units (50 in the Mines). Philosophy: generate the hardest/most important part (central tight loops) first and fit the rest around it. — [Boris the Brave](https://www.boristhebrave.com/2019/07/28/dungeon-generation-in-enter-the-gungeon/)
- Dave Crooks (Dodge Roll): rooms are "more fun and more fair if we hand designed the rooms"; each room was "played over and over again"; goal was to "make Zelda dungeons"; algorithm "came out of a great deal of trial and error". — [Game Developer Q&A](https://www.gamedeveloper.com/design/q-a-the-guns-and-dungeons-of-i-enter-the-gungeon-i-)
- Environment interaction is a design goal: "we want the player to feel like the place they are having the gunfight is important"; first chamber has flippable tables, explosive barrels, droppable chandeliers; later chambers coffins and mine carts; flipped tables delete enemy bullets in a small radius. — [Game Developer Q&A](https://www.gamedeveloper.com/design/q-a-the-guns-and-dungeons-of-i-enter-the-gungeon-i-)
- Wikipedia confirms Dodge Roll designed and playtested every room and used procedural generation only to assemble them. — [Wikipedia](https://en.wikipedia.org/wiki/Enter_the_Gungeon)
- Gungeon-style recreation (Edgar for Unity): template types Entrance, Hub, Normal, Reward, Shop, Secret, plus horizontal/vertical corridor templates; shops and rewards typically sit on loops with locked doors as shortcuts back; combat rooms spawn 4-7 enemies (`Random.Next(4, 8)`); doors close when the player enters a combat room and reopen when all enemies die. Note: this is a third-party recreation, not Dodge Roll's code. — [Edgar-Unity Gungeon example](https://ondrejnepozitek.github.io/Edgar-Unity/docs/examples/enter-the-gungeon)

### Inferences
- For Runecrypt, the transferable part is the room typing and "every room has one environmental idea", not the composite/loop layout algorithm (too heavy for 1 dev and an Isaac-style grid).
- Gungeon's "connector" idea maps well to a no-enemy hazard room (e.g., a dark corridor with ice puddles) to vary pacing between fights.
- "Flipped table deletes bullets in a radius" is the model for an interactable cover prop; Runecrypt's equivalents are elemental props (ice crystal = cover that shatters with lightning, lightning pillar = hazard that also lights the room).
- Not repeating a room within a floor is cheap to implement (shuffle bag) and matters a lot with only ~10 rooms.

### Gaps
- No primary source found for Gungeon room sizes in tiles, pit design rules, or room-template file format; Boris the Brave explicitly says enemy and decoration placement is a separate, undocumented process.
- The original Dave Crooks GDC talk text was not retrieved.

## Q2. The Binding of Isaac: room shapes, floor algorithm, special rooms, doors

### Takeaway
Isaac uses a 9x8 cell grid, a breadth-first random growth from the start cell with a "no cell with more than one filled neighbour" rule (which yields a loop-free tree with many dead ends), places the boss at the farthest dead end and other specials at other dead ends, and fills normal cells from difficulty-tiered pools of hand-made 13x7 layouts.

### Cited Findings
- Grid 9x8 cells, numbered so neighbours are +/-1 (x) and +/-10 (y); column x=0 always empty to avoid boundary checks; start cell is 35 (roughly centre). — [Boris the Brave, Dungeon Generation in Binding of Isaac](https://www.boristhebrave.com/2020/09/12/dungeon-generation-in-binding-of-isaac/)
- Room count target: `random(2) + 5 + level * 2.6` (7-8 rooms early, +2-3 per level). — [Boris the Brave](https://www.boristhebrave.com/2020/09/12/dungeon-generation-in-binding-of-isaac/)
- Growth algorithm: queue with start cell; for each dequeued cell, for each of 4 neighbours: skip if occupied; skip if that neighbour already has more than one filled neighbour; stop if target count reached; skip with 50% chance; otherwise place room and enqueue. A cell that adds no new room is recorded as a dead end. For maps >16 rooms, re-enqueue the start room periodically. The neighbour rule keeps corridors separate, so no loops. — [Boris the Brave](https://www.boristhebrave.com/2020/09/12/dungeon-generation-in-binding-of-isaac/)
- Validation: wrong room count, or boss room adjacent to start -> regenerate the whole floor. — [Boris the Brave](https://www.boristhebrave.com/2020/09/12/dungeon-generation-in-binding-of-isaac/)
- Boss = last entry of the dead-end list (farthest from start, since growth is breadth-first). Other specials (shop, treasure, etc.) are usually placed at random dead ends; some guaranteed, some chance-based (sacrifice room ~1 in 7, ~1 in 3 at full health). — [Boris the Brave](https://www.boristhebrave.com/2020/09/12/dungeon-generation-in-binding-of-isaac/)
- Secret room: random search for an empty cell touching at least 3 rooms and no dead end; after 300 failures relax criteria, after 600 relax further, so it always succeeds. — [Boris the Brave](https://www.boristhebrave.com/2020/09/12/dungeon-generation-in-binding-of-isaac/)
- Normal room pools: easy/medium/hard; stage 1 of a chapter draws easy+medium, stage 2 medium+hard; Basement has 174 normal rooms. Adjacent rooms share a door at the centre of their shared wall; every normal room layout is enterable from all four directions. — [Boris the Brave](https://www.boristhebrave.com/2020/09/12/dungeon-generation-in-binding-of-isaac/)
- Large rooms (Rebirth): 2x2, 2x1, L, narrow corridors in rotations; tried first at random, only the entry neighbour is checked but whole footprint must fit; removed from pool with 95% probability after use; room selection considers which doors are needed. — [Boris the Brave](https://www.boristhebrave.com/2020/09/12/dungeon-generation-in-binding-of-isaac/)
- Room shapes: normal, double, quadruple, L-shaped triple, narrow hallways, tiny "closets" (closets are dead-end normal rooms). Boss rooms usually as far from the start as possible; secret rooms usually surrounded by 3-4 rooms; super secret only next to one non-special room. — [Isaac wiki, Rooms](https://bindingofisaacrebirth.wiki.gg/wiki/Rooms)
- Door rules: normal rooms lock until enemies are dead (explosions can open them); mini-boss doors cannot be blown open; treasure rooms free on early floors, need a key from Basement 2; curse room doors damage on entry/exit. — [Isaac wiki, Rooms](https://bindingofisaacrebirth.wiki.gg/wiki/Rooms)
- Room size: the wiki's layout module uses a 13-column x 7-row content grid for a normal room; with walls the 1x1 renders as 17x11 tiles, 2x1 as 30x11, 2x2 as 30x18, closets 9x11 / 17x7. (Tile counts derived by dividing pixel sizes by 26 px; the 13x7 loop is explicit in the code.) — [Isaac wiki, Module:Room layout](https://bindingofisaacrebirth.wiki.gg/wiki/Module:Room_layout)

### Inferences
- Runecrypt's 30x17 room (approx. 28x15 playable) is roughly 4.6x the floor area of an Isaac 13x7 room, close to an Isaac 2x2 room. That means much more room for cover clusters and lighting pockets, but also a real risk of "flat empty arena"; plan 3-5 distinct features per room rather than Isaac's 0-2.
- For 10-14 rooms, the Isaac formula's spirit is `10 + rand(0..4)`. A 9x8 grid is more than enough; a 7x7 grid with start at centre also works and makes long tendrils less likely.
- The "more than one filled neighbour -> skip" rule is what guarantees dead ends. Keep it; without it a random walk tends to make blobs with few dead ends.
- Require at least 2 (boss + treasure) dead ends, preferably 3 (boss, treasure, spare for a future shrine/shop); if fewer, regenerate (cheap, Isaac does the same).
- Because every Isaac layout must be enterable from all 4 sides, authoring rooms with a door slot on every wall centre and simply walling off unused ones (Isaac style) keeps 10 layouts reusable in any grid position. Add per-layout door masks only if a layout truly cannot accept a door on some wall.

### Gaps
- Exact Isaac room weight/difficulty values per layout and how weights bias selection were not found (wiki tables show a "Weight" column but no explanation).
- Exact treasure/shop placement rules beyond "random dead end" are not in Boris the Brave's article.

## Q3. Hades: encounter design, room shapes, traps, reward doors, waves

### Takeaway
Hades rooms are hand-crafted chambers with a small kit (full cover, half cover, traps, pillars, urns, exits), sized up as a biome progresses, with traps that supplement rather than dominate fights and can hurt enemies; the number of exits and the shown rewards are a balance lever.

### Cited Findings
- Kit: walls are full cover (block projectiles and movement) or half cover (block movement only); core gameplay objects are traps, pillars, tables, urns, exits; greybox art and lighting kept minimal so gameplay objects stay readable. — [Ed Gorinstein Blocktober thread (threadreader)](https://threadreaderapp.com/thread/1311777010239193088)
- Spawns: designers place spawn points by hand; enemies are categorized and prefer matching spawn points, but any enemy can spawn anywhere if needed. — [Gorinstein thread](https://threadreaderapp.com/thread/1311777010239193088)
- Tartarus (first biome): medium chambers, almost always fully walled, forgiving for learning and adds wall-slam damage. Smaller chambers early in a biome, larger later, matching escalating encounters. — [Gorinstein thread](https://threadreaderapp.com/thread/1311777010239193088)
- Exit/entry direction consistency: leaving a chamber in one direction means entering the next from that direction; the map is flipped to match. — [Gorinstein thread](https://threadreaderapp.com/thread/1311777010239193088)
- Traps vary by biome, "supplement encounters" without dominating; traps are neutral and can be used against foes; in Asphodel rooms start calm and new hazards (magma splashes, smoke traps) activate as each wave is cleared. — [Gorinstein thread](https://threadreaderapp.com/thread/1311777010239193088)
- Bosses: Tisiphone's arena constricts over the fight (partitioned map); a boss variant swaps to a smaller archipelago chamber built by reshaping an existing map. — [Gorinstein thread](https://threadreaderapp.com/thread/1311777010239193088)
- Rewards/exits: level layout determines offered rewards and number of exits; Tartarus mixes 1- and 2-exit chambers, Asphodel usually 2-3 exits. Hidden gold walls and huge rooms with scattered doors were rejected as they clashed with the art and fast pacing; discovery comes from small features instead (urns, troves, wells, gates). — [Gorinstein thread](https://threadreaderapp.com/thread/1311777010239193088)
- Styx: single-screen chambers with one-wave encounters leading to a larger final chamber ("push your luck"). — [Gorinstein thread](https://threadreaderapp.com/thread/1311777010239193088)
- Fan wiki (secondary): after all waves are defeated the reward appears and exit doors unlock; a skull on a door marks a harder encounter with a better reward. — [Hades Wiki, Chambers and Encounters (search snippet; page fetch blocked)](https://hades.fandom.com/wiki/Chambers_and_Encounters)

### Inferences
- "Traps neutral, usable against enemies" fits Runecrypt's elemental props directly: an ice puddle or lightning pillar should affect enemies too (and trigger reactions on them), so props are tools, not just hazards.
- "Calm start, hazards wake per wave" is a cheap way to make a 2-wave room feel different from a 1-wave room: e.g., wave 2 turns on a lightning pillar, which also lights part of the room (helps the player under the light rule) while being dangerous.
- "Smaller rooms early, larger later" suggests authoring 2-3 rooms with a reduced playable area (thick internal walls) for the first rooms of a run, even inside a fixed 30x17 frame.
- A door icon showing the next room's reward is not needed on an Isaac grid with free backtracking; a minimap icon for treasure/boss serves the same purpose. (Inference.)
- Wave structure: 1 wave for small rooms, 2 waves for big rooms, matches Hades' mix and the Gungeon-recreation 4-7 enemies per room.

### Gaps
- Primary-source Hades data on wave counts, enemies per wave, and door reward icon rules could not be fetched (fandom returned 402, Kotaku 403).

## Q4. General arena design rules for top-down twin-stick shooters

### Takeaway
Keep arenas compact and readable, telegraph spawns with recognisable shapes, place spawns to pull the player through the room rather than on top of them, use few but meaningful cover pieces (convex corners, pillars), give each room one clear idea/landmark, and keep pressure continuous with a short breather at the end.

### Cited Findings
- Nex Machina (twin-stick): compact layouts leave less room for error and raise tension; clear contrast between walkable and non-walkable areas; players should read a situation in under one second; a level lasts roughly 15-30 s. — [Game Developer, Maintaining tension in Nex Machina](https://www.gamedeveloper.com/design/game-design-deep-dive-maintaining-tension-in-i-nex-machina-i-)
- Spawn telegraphing: show some enemies before new spawns start; use recognisable spawn shapes (portals, area spawners) so players can anticipate; group spawns in compact readable areas rather than scattering them. — [Nex Machina deep dive](https://www.gamedeveloper.com/design/game-design-deep-dive-maintaining-tension-in-i-nex-machina-i-)
- Spawn vs player: spawning the player mid-room increases vulnerability; place spawns to pull the player through the layout away from their current position. — [Nex Machina deep dive](https://www.gamedeveloper.com/design/game-design-deep-dive-maintaining-tension-in-i-nex-machina-i-)
- Pacing: mix time-based and kill-based wave triggers; distinct phases; frequent short spawn intervals beat several long independent spawners; do not use all enemy types at once, give each type a spotlight; keep pressure constant and end with a few-seconds breather. — [Nex Machina deep dive](https://www.gamedeveloper.com/design/game-design-deep-dive-maintaining-tension-in-i-nex-machina-i-)
- Note: Nex Machina deliberately has "nowhere to hide" (no cover); Gungeon and Hades deliberately include cover/tables. Cover density is a genre choice, not a universal rule. — [Nex Machina deep dive](https://www.gamedeveloper.com/design/game-design-deep-dive-maintaining-tension-in-i-nex-machina-i-); [Gorinstein thread](https://threadreaderapp.com/thread/1311777010239193088)
- Twin-stick template guidance: combat in bounded spaces, walls create chokepoints, pillars give momentary cover. — [Summer Engine twin-stick template](https://www.summerengine.com/templates/shooter/twin-stick-shooter/twin-stick-shooter.md) (search snippet only)
- Convex corners make strong cover (step out, fire, step back) — stated for shooters in general. — [Game Developer, level design for combat (search snippet)](https://gamedeveloper.com/design/level-design-for-combat)
- Top-down shooter guidance (search snippet): wide projectiles and large AoE argue for fewer cover points so fights stay engaged; edge vs centre spawns change movement patterns. — [MY.GAMES, Top-down shooter level design (snippet; page 403)](https://medium.com/my-games-company/top-down-shooter-level-design-how-map-design-supports-game-mechanics-6ae39fdd095d)

### Inferences (applied to Runecrypt; not sourced)
- Room budget for a 30x17 room (28x15 playable, ~420 tiles): aim for roughly 10-20% of playable tiles blocked by obstacles (approx. 40-80 tiles) in 3-6 clusters, with at least a 2-tile clear lane around each cluster so the player and enemies are never pinned. Leave a clear 3-4 tile ring inside each door.
- Never place spawns within ~6 tiles of any door (the player enters there) or within ~5 tiles of the player at spawn time; Isaac-style door entry plus Nex Machina's "pull the player through" means spawning enemies on the far side or flanks.
- Each room = one "idea" (Gungeon/Hades): e.g. central pillar ring, split room with a lightning-pillar line, ice-puddle field, dark corridor with crystals, a lit island in a dark room. Asymmetry (one heavy side, one open side) makes rooms recognisable at a glance and aids memory for players who backtrack.
- Light rule turns lighting into level design: each room should have at least one fixed light source (brazier, lit pillar) or reaction source so the player has a "safe bright zone" to fight from, and at least one dark pocket where enemies hide and move 20% faster. Placing the bright zone away from the entrance pulls the player into the room (same purpose as Nex Machina's pull-through spawns).
- Elemental props should be indestructible-but-avoidable hazards or reusable triggers (Hades traps are neutral): ice puddle slows/marks whoever stands in it, lightning pillar pulses on a visible timer, ice crystal blocks bullets (cover) and shatters with lightning then regrows. Telegraph every timed hazard with a light flash, since the room is dark.
- Wall corners and pillars are the main cover; avoid long unbroken sightlines across the full 28-tile width unless that is the room's idea (a "gallery" room for ranged enemies).
- Camera follows player: in a 30x17 room the player will not see the whole room at once (depends on camera size), so spawn telegraphs off-screen need audio or a glow (eye glints) cue; prefer spawning on-screen edges or with a 0.5-1 s visible portal.
- Waves: 1 wave in early/small rooms, 2 waves later, enemy count per wave roughly 3-6 (anchored on the 4-7 used by the Gungeon recreation), escalating hazards in wave 2 (Hades).

### Gaps
- No primary source with numeric cover density, sightline length, or spawn distance for twin-stick roguelites was found; numbers above are design inference to be validated by playtest.
- MY.GAMES and the Game Developer "level design for combat" full texts were not retrievable (403 / index page).

## Q5. Floor generation: concrete steps, guaranteeing dead ends, difficulty curve; Nuclear Throne contrast

### Takeaway
An Isaac-style queue/random-walk on a small grid with the "max one filled neighbour" rule plus regenerate-on-failure reliably gives a 10-14 room tree with enough dead ends; boss = farthest dead end by BFS distance, treasure = another dead end; difficulty is controlled by choosing room layouts from tiered pools by distance from start. Nuclear Throne's walker carves open caves, not rooms, so it is a poor fit.

### Cited Findings
- Isaac algorithm, validation (count + boss not adjacent to start), dead-end list, boss = last dead end, other specials at random dead ends, regenerate on failure — [Boris the Brave, Isaac](https://www.boristhebrave.com/2020/09/12/dungeon-generation-in-binding-of-isaac/)
- Isaac difficulty: easy/medium pools on first stage of a chapter, medium/hard on the second — [Boris the Brave, Isaac](https://www.boristhebrave.com/2020/09/12/dungeon-generation-in-binding-of-isaac/)
- Gungeon: generate hardest/most important structure first; avoid repeating rooms on a floor — [Boris the Brave, Gungeon](https://www.boristhebrave.com/2019/07/28/dungeon-generation-in-enter-the-gungeon/)
- Hades: chambers grow larger and encounters escalate through a biome — [Gorinstein thread](https://threadreaderapp.com/thread/1311777010239193088)
- Nuclear Throne-style "walker" generation: start with walls, walkers move/turn randomly and carve floor until a fill threshold, then walls are placed next to floor; turn threshold changes layout feel; guarantees connectivity. These are secondhand descriptions; the original Vlambeer 2013 post ("Random level generation in Wasteland Kings") exists only on web.archive.org and could not be fetched. — [IndieDB devlog](https://www.indiedb.com/news/devlog-221); [Calcrogue devlog](https://nuclear-diamond.itch.io/calcrogue/devlog/204153/new-level-generator)

### Inferences: concrete generator for Runecrypt (not sourced; adapted from Isaac)
1. Grid 7x7 (or 9x8), start at centre. Target N = 10 + rand(0..4) (10-14).
2. Queue BFS growth: for each dequeued cell, shuffle 4 directions; for each neighbour: skip if out of bounds / occupied / neighbour has >1 occupied neighbours / count reached / 50% coin. Else occupy, set `dist = parent.dist + 1`, enqueue. If the start room exhausts and count < N, re-seed the queue with the start (Isaac re-enqueue trick) or just restart.
3. Dead ends = occupied cells (excluding start) with exactly 1 occupied neighbour. Compute BFS distance from start.
4. Reject and retry (cap e.g. 100 tries, then fall back to a known-good seed) if: count != N; dead ends < 2 (or 3 if a spare special is wanted); farthest dead end distance < 3 or boss adjacent to start.
5. Boss = dead end with max distance (tie: random). Treasure = a different dead end, preferably not adjacent to boss and with distance >= 2 (so it is a detour, not on the way). Spare dead ends become normal or future shrine.
6. Assign combat layouts to remaining cells from a shuffle bag (no repeats while bag not empty). Difficulty tier by `dist / maxDist`: first third easy, middle medium, last third hard (Isaac pools + Hades escalation). Start room = no-combat tutorial/safe room.
7. Doors at the centre of each shared wall (Isaac); every layout must keep its 4 door slots and 3-4 tile ring clear; unused slots become wall.
8. Unit-test the generator (TDD per project rules): over e.g. 1000 seeds assert room count in [10,14], connectivity, boss is farthest dead end, treasure != boss, boss not adjacent to start.
- Expected run time check: 10-14 rooms in a 6-8 minute run implies ~25-35 s per combat room including walking, which matches Nex Machina's 15-30 s fight length if rooms are 1-2 short waves. (Inference from cited number.)

### Gaps
- No source gives a measured dead-end count distribution for the Isaac algorithm at 10-14 rooms; validate empirically with the unit test above.
- Nuclear Throne's exact parameters (turn chances, floor target) could not be verified from the primary source.
