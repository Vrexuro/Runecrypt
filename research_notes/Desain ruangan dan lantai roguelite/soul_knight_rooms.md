# Soul Knight and Soul Knight Prequel: room and floor design

Research date: 1 Dec 2026. Access notes: soul-knight.fandom.com returned HTTP 402, namu.wiki and en.namu.wiki returned 403, dotgg.gg and speedrun.com returned 403, and r4-d3k.github.io/SoulKnightWiki returned 404. Facts from those sites come from **search-engine snippets** of the pages, not full reads, so check them before quoting exactly. Labels used below: [SNIPPET] = taken from a search snippet of the cited page; [READ] = page fetched and read; [MEMORY, unverified] = my own recollection of the game, with no source.

## 1. Floor structure (rooms per level, connections, room types, boss and treasure placement, doors)

### Takeaway
In Soul Knight a "floor" (biome/world) has 5 levels (x-1 to x-5). Each level is a small graph of about 5–8 rooms on a grid (at most 5x5, start room in the centre), joined by straight 5-tile-wide corridors. Most levels have 2 combat rooms between start and exit; the boss level (x-5) has 3 and replaces the exit-portal room with a boss room. Extra rooms (chest, special "!" room) branch off as side rooms.

### Cited Findings
- Every level has at least 5 rooms, entrance and exit included. The Magic Stone level is the exception, with only 2 rooms. [SNIPPET] — [Soul Knight Wiki: Level Mode](https://soul-knight.fandom.com/wiki/Level_Mode)
- Every level has at least 2 enemy rooms, and boss levels have at least 3. [SNIPPET] — [User blog: ReChording, Room Patterns and Generation (11 Mar 2022)](https://soul-knight.fandom.com/wiki/User_blog:ReChording/Room_Patterns_and_Generation)
- "In stages other than the boss stage, there are 2 normal rooms between the starting room and the portal room; in the boss stage, 3 normal rooms." [SNIPPET, machine-translated] — [NamuWiki: Soul Knight/Dungeon](https://en.namu.wiki/w/%EC%86%8C%EC%9A%B8%20%EB%82%98%EC%9D%B4%ED%8A%B8/%EB%8D%98%EC%A0%84)
- The first room after the start ("Home") room is always an enemy room. It connects to 1–3 further rooms, giving 5 possible layout patterns. A Chest room never appears alone when the first room has 3 connections; a Special "!" room comes with it, or sometimes a second Chest room in secret biomes. Rerolling a level also rerolls the layout. [SNIPPET] — [ReChording blog](https://soul-knight.fandom.com/wiki/User_blog:ReChording/Room_Patterns_and_Generation)
- The boss room appears only on x-5 and takes the place of the normal portal (exit) room. The map marks it with a helmet with a red visor. [SNIPPET] — [Level Mode](https://soul-knight.fandom.com/wiki/Level_Mode); [HUD](https://soul-knight.fandom.com/wiki/HUD)
- Boss on the last stage of each floor for floors 1–3. On floor 4, bosses appear at 4-3 and 4-5. Clearing a boss drops a golden chest plus materials. [SNIPPET] — [NamuWiki: Soul Knight/Boss](https://en.namu.wiki/w/%EC%86%8C%EC%9A%B8%20%EB%82%98%EC%9D%B4%ED%8A%B8/%EB%B3%B4%EC%8A%A4)
- Grid and geometry: a level never exceeds a 5x5 grid with the start room at the centre, and hidden rooms count toward that limit. Room width and height are 15, 21 or 25 tiles. Room centres sit 40 tiles apart, and corridors are 5 tiles wide, so corridor length depends on room size. [SNIPPET; **low-reliability source**: an anonymous PDF on img1.wsimg.com that, when fetched, contained only images plus a spam link. The numbers look like they were scraped from a fan wiki. They are plausible but unverified.] — [soul_knight_secret_levels.pdf](https://img1.wsimg.com/blobby/go/b298ce5b-3c11-48f0-9704-0e059e7cfa1a/downloads/soul_knight_secret_levels.pdf)
- Room types named by NamuWiki: starting room, monster room, portal room, boss room, chest room, merchant room, trap room (a chest-room variant), bonus/special room, elite monster room. [SNIPPET] — [NamuWiki: Soul Knight/Dungeon](https://en.namu.wiki/w/%EC%86%8C%EC%9A%B8%20%EB%82%98%EC%9D%B4%ED%8A%B8/%EB%8D%98%EC%A0%84)
- Special (bonus) rooms usually appear 0–1 times per floor. They typically hold a forging furnace, a disintegration or fusion furnace, or a vendor selling statues, mercenaries or mounts. [SNIPPET] — same NamuWiki page
- Statues (Knight, Berserker, Paladin, Priest, Elf, Assassin, Thief) sit in Special Rooms and are activated with gold. The cost starts at 15 gold and rises on deeper floors. Example effects: a temporary knight ally, blocking 1 hit, a zone that restores energy and armour. [SNIPPET] — [Statue of the Knight](https://soul-knight.fandom.com/wiki/Statue_of_the_Knight), [Statue of the Paladin](https://soul-knight.fandom.com/wiki/Statue_of_the_Paladin), [Statue of the Priest](https://soul-knight.fandom.com/wiki/Statue_of_the_Priest)
- Reward rooms appear at random with 2–4 stalls. With no Challenge Factors active, if two special rooms appear in the same level, one of them is an elite room. [SNIPPET] — [Baidu wiki (EN): Soul Knight](https://baike.baidu.com/en/item/Soul%20Knight/27974)
- Clearing an elite room gives a turquoise chest and a green material box instead of the usual white box. [SNIPPET] — NamuWiki Dungeon
- Destroying certain objects or "?" structures opens a portal to a special room. A drill item can open a path blocked by cover, leading to a portal to the cave map. [SNIPPET] — NamuWiki Dungeon
- The Ancient Battleground biome replaces normal room generation on 4-3 with corridor-style enemy rooms. [SNIPPET] — [Ancient Battleground](https://soul-knight.fandom.com/wiki/Ancient_Battleground)
- In The Origin, shrine-chamber room layouts stay the same between attempts while the enemies are still random. This shows a fixed hand-authored layout combined with random spawns. [SNIPPET] — [The Origin](https://soul-knight.fandom.com/wiki/The_Origin)
- ChillyRoom describes itself as making "roguelike dungeon crawlers such as Soul Knight and Otherworld Legends", based in Shenzhen. No design interview on rooms was found. [SNIPPET] — [ChillyRoom About](https://www.chillyroom.com/en/about-us)

### Inferences
- Structure as a graph: Start → combat → (side: chest / "!" special) → combat → Exit portal room. On x-5: Start → 3 combat → Boss. Minimum 5 rooms = start + 2 combat + exit + 1 side room. This is much smaller than Isaac's 8–12+ rooms per floor, and it is the reason a Soul Knight level takes about 1–3 minutes.
- Doors [MEMORY, unverified]: corridor openings into a combat room are sealed by barriers or gates the moment the player steps inside the room (not in the corridor). They open after the last wave dies. Start, chest, special and exit rooms never lock. The minimap shows room icons once seen. This matches Runecrypt's existing "pintu terkunci sampai musuh habis" rule.
- Corridors are a pacing device. A 5-wide corridor of roughly 15–25 tiles is a safe "breath" between fights, and the camera-follow lets the next room fill the screen as you enter. A 30x17 Runecrypt room (larger than SK's 15–25 squares on one axis, smaller on the other) can treat its door gaps as SK's 5-wide corridor mouths.
- For Runecrypt (8–12 rooms, 6–8 min run): copying SK's density (2–3 combat rooms per "level" plus 1 side room) means about 3 mini-levels of 3–4 rooms, or one flat floor of 8–12 rooms with 6–8 combat rooms, 1–2 chests, 1 Shrine or special, and 1 boss. Put the boss room at a dead end farthest from the start (SK puts it at the end of the chain).

### Gaps
- I could not confirm the full list of SK's "5 patterns" or the exact maximum rooms per level, because the Fandom page is blocked.
- No official ChillyRoom developer statement on room generation or level design was found (searched; only fan wikis turned up).
- The room-size numbers (15/21/25) and the 40-tile spacing come from an unreliable PDF and need checking on the Fandom Level Mode page in a browser.

## 2. Combat room layouts (size, shape, obstacles, cover, spawns, waves)

### Takeaway
SK combat rooms are mostly square or rectangular open arenas (about 15–25 tiles a side). Variety comes from interior obstacle "stamps" (pillar blocks, wall chunks, crate clusters, biome hazards), not from room outline. A combat room runs 1–3 waves, and enemies spawn in place mid-room with a short telegraph.

### Cited Findings
- Monster rooms are cleared in stages: "each room consists of 1–3 waves." [SNIPPET] — [NamuWiki: Soul Knight/Dungeon](https://en.namu.wiki/w/%EC%86%8C%EC%9A%B8%20%EB%82%98%EC%9D%B4%ED%8A%B8/%EB%8D%98%EC%A0%84)
- Some monster rooms show as "empty" on the map. One tip says to visit rooms without monsters first to power up before fighting. [SNIPPET] — same
- Room width and height: 15, 21 or 25 tiles. Corridors are 5 tiles wide. [SNIPPET, low reliability, see Q1] — [PDF](https://img1.wsimg.com/blobby/go/b298ce5b-3c11-48f0-9704-0e059e7cfa1a/downloads/soul_knight_secret_levels.pdf)
- Example boss-room description: 2x2 chests on the left and top right, with a tombstone in the middle (a single central obstacle). [SNIPPET] — [NamuWiki: Soul Knight/Dungeon](https://en.namu.wiki/w/%EC%86%8C%EC%9A%B8%20%EB%82%98%EC%9D%B4%ED%8A%B8/%EB%8D%98%EC%A0%84)
- In Prequel, the "3-wave room" restores a little HP after each wave cleared, and its reward is 2 silver chests and 1 gold chest. [READ] — [itemlevel.net: Soul Knight Prequel hidden room](https://itemlevel.net/soul-knight-prequel-how-to-get-to-hidden-room-in-season-1-rewards/)

### Inferences
[MEMORY, unverified], from playing and watching SK, to be used as design patterns rather than facts:
- Obstacle types:
  - Indestructible stone or pillar blocks (1x1 to 3x3), often in symmetric sets of 2–4.
  - Short wall segments, sometimes as low walls that bullets pass over but the player cannot.
  - Destructible wooden crates and boxes or pots, which drop coins or energy.
  - Biome props: cactus, ice blocks, gravestones, tech panels.
  - Explosive barrels in some biomes.
  - Hazards: spike floor traps that pop up periodically, poison or toxic pools, lava, slippery ice floor, plus electric or laser traps in tech biomes.
- Cover logic: blocks break enemy line-of-fire because many enemies shoot slow bullets. Crates are soft cover that gets destroyed, so a room opens up as the fight goes on.
- Spawns: enemies appear from spawn telegraphs (a glow or circle) spread over the room, not only at doors. Wave 1 spawns when the player enters, and the next wave spawns right after the previous one is fully cleared.
- Rough count: 3–7 enemies per wave on early floors (unverified).
- What makes rooms feel different:
  - Interior stamp (open, 4 pillars, centre block, maze-ish walls, crate field).
  - Hazard tile type.
  - Enemy mix: melee rushers, ranged shooters, and turrets or stationary enemies.
  - Room size (15 vs 25).
- Outline variety (L or cross shapes) is rare in SK [MEMORY].
- For Runecrypt's ~10 layouts at 30x17: build a small set of stamp archetypes and vary hazard placement and spawn points. Suggested archetypes:
  - open arena
  - 4 symmetric pillars (good for the light and shadow mechanic with ShadowCaster2D)
  - centre block or ring
  - two halves split by a wall with 2 gaps
  - crate field (destructible soft cover)
  - corridor-ish lanes
  - hazard ring (ice puddles or lightning pillars, which supply Runecrypt's second element)
  - L-shape made by filling one corner with solid wall
  - cross or plus shape made by filling all 4 corners
  - "ambush" room with spawns close to the entry door
- Keep a 3–4 tile clear zone inside each door so the player is not hit the moment they enter. Keep obstacles at least 2 tiles from walls so pathing doesn't clog. Place spawn markers at least 6 tiles from the entry door.
- Waves: with an 8–12-room run in 6–8 minutes, use 1 wave in early rooms and 2 waves in mid rooms, keeping 3 for a "challenge" room with a chest reward. Restore a small amount of HP or light per wave cleared, as in Prequel's 3-wave room.

### Gaps
- No sourced numbers for enemies per wave, obstacle counts per room, or spawn rules in the original SK. Fandom room/enemy pages are blocked.
- I could not verify which biomes have which hazards (spikes, poison, ice, lava); that comes from memory only.

## 3. Soul Knight Prequel differences

### Takeaway
Prequel is not a run-based room chain. It is an ARPG with a hub town and a world map of about 23 dungeons/zones. Each dungeon is a larger fog-of-war area of linked spaces containing monsters, breakables, chests and bosses. Random "?" structures portal to small special rooms: wave arenas, statues, a farm, a gold mine, a miniboss pair.

### Cited Findings
- After picking a class, the player goes to a hometown with NPCs and shops and opens a world map to pick a region. Each region is a dungeon-like set of open-world areas with monsters, treasure chests and bosses. [SNIPPET] — [TapTap: Soul Knight Prequel First Impressions](https://www.taptap.io/post/1472992?page=3)
- About 15 playable areas, unlocked by character level. A beta impression said the zones "weren't the largest" for this type of game. [SNIPPET, beta era] — [TapTap: Soul Knight fans are going to love the new Soul Knight Prequel](https://www.taptap.io/post/6585968)
- Excluding non-combat zones there are 23 dungeons: 16 on the Magic Continent, 2 on the Machine Continent, 5 on the Eastern Continent. Each unlocks by clearing the previous one, and cleared dungeons can be re-entered freely. [SNIPPET] — [NamuWiki: Soul Knight Prequel](https://en.namu.wiki/w/%EC%86%8C%EC%9A%B8%20%EB%82%98%EC%9D%B4%ED%8A%B8%20%ED%94%84%EB%A6%AC%ED%80%84)
- Each dungeon has its own enemy set, for example Misty Forest (gray wolves, dendroids, carnivorous plants) and Dry Desert (desert thieves, mummies, sand giants). Unique structures or "?" areas inside a dungeon can be destroyed to open a portal to a special room. [SNIPPET] — same
- The minimap greys out unexplored areas "until they are explored". Breakable objects and chests are spread through the dungeon. "Wishing pools" act as special loot sites. A campsite with a shop and a dismantling forge "usually appears in the middle of your expeditions". Multiplayer instances have buff statues, and buffs are shared with the party. Normal, Challenging and Extreme modes unlock after the story, with "tougher mobs and harder boss fights". [READ] — [Talk Android: Soul Knight Prequel guide](https://www.talkandroid.com/37077-soul-knight-prequel-gameplay-guide/)
- Hidden rooms (Season 1) are reached by hitting yellow "?" boxes, which give a random portal. Types:
  - Statue room: 3 buff statues, or 1 large statue.
  - Single-wave room with a reward.
  - 3-wave room: HP after each wave, 2 silver chests plus 1 gold chest.
  - Crystal Ball NPC room with a random good or bad outcome.
  - Farm room with plants and a scarecrow miniboss in the centre.
  - Gold Mine room with breakable gold rocks.
  - "Bad Guy" room with 2 minibosses and a gold chest.
  [READ] — [itemlevel.net](https://itemlevel.net/soul-knight-prequel-how-to-get-to-hidden-room-in-season-1-rewards/)
- Starting areas are the Southern Steppes and Bulrush Marshes. A character's party level must match the dungeon's requirement. [SNIPPET] — [GamingonPhone: SKP beginners guide](https://gamingonphone.com/guides/soul-knight-prequel-beginners-guide-and-tips/)
- One review warns Prequel may feel repetitive compared with the original. [SNIPPET] — [dotgg.gg: Soul Knight Prequel review](https://dotgg.gg/soul-knight-prequel-review/)

### Inferences
- Prequel trades SK's "small arena + lock + waves" rhythm for open exploration plus optional arenas. For a 6–8-minute expo run, the original SK model fits Runecrypt better.
- The part of Prequel worth borrowing is the special-room menu: a wave-challenge room, a statue or buff room (matching Runecrypt's Shrine), a "Bad Guy" double-miniboss room, and a resource room. All are small, single-purpose rooms that are cheap to author as prefabs.
- The "?" breakable that opens a portal is a cheap way to make a secret room. It needs no extra door type on the grid.

### Gaps
- No sourced room or zone dimensions, wave counts in normal zones, or hazard lists for Prequel. soulknightprequel.wiki.gg's main page only has beta-era info and no map or zone pages (checked [READ]: [SKP wiki.gg](https://soulknightprequel.wiki.gg/wiki/Soul_Knight_Prequel_Wiki)).
- No developer statement on why Prequel moved to open zones.

## 4. Difficulty progression across rooms and floors

### Takeaway
SK raises difficulty through more combat rooms on boss levels (3 instead of 2), deeper floors with new biome enemy sets, more expensive statues, optional elite rooms (elite-only spawns, better chest), extra bosses on floor 4, and opt-in modifiers (challenge factors, boss duo). Prequel uses level-gated zones and Normal, Challenging and Extreme difficulty tiers.

### Cited Findings
- Boss levels have at least 3 enemy rooms versus 2 on normal levels. [SNIPPET] — [ReChording blog](https://soul-knight.fandom.com/wiki/User_blog:ReChording/Room_Patterns_and_Generation)
- Floor 4 has two bosses (4-3 and 4-5). [SNIPPET] — [NamuWiki: Soul Knight/Boss](https://en.namu.wiki/w/%EC%86%8C%EC%9A%B8%20%EB%82%98%EC%9D%B4%ED%8A%B8/%EB%B3%B4%EC%8A%A4)
- The elite monster room spawns only elite monsters and gives a better chest. [SNIPPET] — [NamuWiki: Soul Knight/Dungeon](https://en.namu.wiki/w/%EC%86%8C%EC%9A%B8%20%EB%82%98%EC%9D%B4%ED%8A%B8/%EB%8D%98%EC%A0%84)
- "Boss duo" challenge condition: fight two slightly weakened bosses in the boss room. [SNIPPET] — [NamuWiki: Soul Knight/Challenge Conditions](https://en.namu.wiki/w/%EC%86%8C%EC%9A%B8%20%EB%82%98%EC%9D%B4%ED%8A%B8/%EB%8F%84%EC%A0%84%20%EC%A1%B0%EA%B1%B4)
- Statue activation cost starts at 15 gold and rises on deeper floors. [SNIPPET] — [Statue of the Knight](https://soul-knight.fandom.com/wiki/Statue_of_the_Knight)
- Prequel unlocks Normal, Challenging and Extreme after the story, with tougher mobs and harder bosses in exchange for better loot. [READ] — [Talk Android](https://www.talkandroid.com/37077-soul-knight-prequel-gameplay-guide/)

### Inferences
- [MEMORY, unverified] Within a floor, SK escalates by mixing more ranged enemies and adding an occasional elite (a larger, tinted variant with more HP) or "special" enemy in later levels. The biome change at each new floor swaps the whole enemy roster.
- For Runecrypt's single floor plus endless descent:
  - Rooms 1–3: 1 wave of 3–4 enemies, 1 type.
  - Rooms 4–7: 2 waves of 4–6 enemies, 2 types, with hazards.
  - 1 optional elite or challenge room for a better chest.
  - Boss.
  - Endless descent: reuse the same layouts with darker light radius, +1 wave, and an elite chance. This matches CLAUDE.md "prefab sama, lebih gelap dan lebih sulit".

### Gaps
- No sourced per-floor enemy HP or damage scaling numbers, and no enemies-per-wave counts.

## 5. Designer interviews and analyses

### Takeaway
I found no ChillyRoom designer interview about room or level design. The best structural sources are fan analyses: the ReChording blog on Fandom, NamuWiki's Dungeon page, and Fandom's Level Mode page. All are blocked to automated fetch and were seen only as snippets.

### Cited Findings
- ReChording's "Room Patterns and Generation" (11 Mar 2022) is the most specific fan analysis of the layout patterns. [SNIPPET] — [link](https://soul-knight.fandom.com/wiki/User_blog:ReChording/Room_Patterns_and_Generation)
- A fan page (shapes.inc) claims the team focuses on variety "through randomized room generation and a vast loot pool". It is an unverified aggregator. [SNIPPET] — [shapes.inc Soul Knight author page](https://shapes.inc/fandom/soul-knight/author)
- thegameswiki.com mentions a June 2026 interview with ChillyRoom CEO Li Zeyang about the studio's projects (3 PC/console and about 10 mobile). It says nothing about level design, and the interview itself was not accessible. [SNIPPET] — [thegameswiki.com ChillyRoom](https://thegameswiki.com/reblade-the-death-spiral/wiki/chillyroom)

### Inferences
- Recommended manual follow-up, by opening these in a normal browser: the Fandom pages Level Mode, Levels, Secret Rooms and the ReChording blog, plus NamuWiki "소울 나이트/던전". These would confirm the 5 patterns and the 15/21/25 room sizes.

### Gaps
- No video transcripts were checked (no tool access to YouTube transcripts in this pass).
- No Reddit threads were fetched.
