# Health / heart pickups in 2D action games and roguelites

Scope: 16 2D games. Claims tagged **(unverified, memory)** come from the researcher's own knowledge, not a fetched source. They are plausible but should be checked against gameplay video before anyone relies on them. Many wiki fetches failed: zelda.fandom, nuclear-throne.fandom and shovelknight.fandom returned 402, and zeldawiki.wiki and zeldadungeon.net returned 403. Coverage of Zelda, Shovel Knight and Nuclear Throne visuals is therefore weaker than intended.

## 1. Where health comes from, and drop chances

### Takeaway
Most games keep healing scarce. It comes either from random drops tied to breakables, enemies or room clears, or from a gated, rationed resource (flasks, stored health, a heal skill). Where numbers are documented, drop chances are low (Gungeon: 20% that a room clear drops anything at all) or scale with missing HP (Nuclear Throne: 0% at full HP, up to 66% near death).

### Cited Findings
- **The Binding of Isaac (Rebirth/Repentance):** When a random heart spawns (subtype 0), the type split is Red 39.98%, Half Red 39.99%, Soul 6.73%, Half Soul 2.24%, Eternal 1.80%, Rotten 1.71%, Scared 0.87%, Blended 0.87%, Gold 0.63%, Black 0.50%, Bone 0.47%. Double Heart is 5% (Normal) or 2% (Hard), in Repentance only. A Red Heart can be replaced by a Soul, Black or Eternal heart. A Red Heart heals 1 full heart (2 with Maggy's Bow). — [Isaac wiki: Hearts](https://bindingofisaacrebirth.wiki.gg/wiki/Hearts); [Isaac wiki: Red Heart](https://bindingofisaacrebirth.wiki.gg/wiki/Red_Heart)
- **Enter the Gungeon:** On room clear there is a 20% chance (30% in co-op) that a pickup spawns, drawn from a weighted table: Half Heart 36.06%, Key 24.36%, Blank 10.64%, Glass Guon Stone 9.12%, Armor 6.09%, Silver Shell 6.09%, Full Heart 4.345%, Ammo 3.045%. Nothing is guaranteed. Hearts also come from brown chests and the Blue Chest Break pool. A full heart restores 2 health points (one container) and a half heart restores 1. — [ETG wiki: Pickup](https://enterthegungeon.wiki.gg/wiki/Pickup); [ETG wiki: Hearts](https://enterthegungeon.wiki.gg/wiki/Hearts)
- **Nuclear Throne:** A Mini Ammo Chest can turn into a Mini Medkit with chance (66 / MaxHP) × (MaxHP − HP), which is 0% at full HP and approaches 66% near death. Medkits only spawn or drop while the player is damaged. A Mini Medkit heals 2 HP. The Chinese wiki gives 4 HP for a regular Medkit. Drop rates differ per enemy; one community wiki lists Green Rat at 20% and Rhino Freak at 46%. — [NT wiki (zh) drops page](https://nuclear-throne.fandom.com/zh/wiki/%E6%8E%89%E8%90%BD%E7%89%A9%E4%B8%8E%E7%8E%AF%E5%A2%83%E4%BA%92%E5%8A%A8), via search snippets; [Nuclear Throne ULTRA wiki](https://nuclear-throne-ultra.fandom.com/wiki/File:RhinoFreakGif.gif) (per-enemy %, community/mod wiki, so treat with caution)
- **Brotato:** Fruit drops from slain enemies (chance not given) and from trees. A destroyed tree always drops fruit unless it drops a Crate, which happens 20% of the time. The Luck stat scales drop rates: +100 Luck means 100% more consumables, and −100 means none. Fruit heals 3 HP, and items modify that (Lemonade +1, Weird Food +2, Jerky +3 over 4 s). — [Brotato wiki: Consumables](https://brotato.wiki.spellsandguns.com/Consumables)
- **Dead Cells:** The main heal is the Health Flask, which refills to about 75%. Food dropped by enemies heals 15% of max HP, occasionally 50%. Sources disagree on the Gastronomy bonus: 25% for minor food in one place, 65% in another. On 5 Boss Cells, drops always carry Malaise. — [Dead Cells wiki: Food](https://deadcells.wiki.gg/wiki/Food); [Twinfinite guide](https://twinfinite.net/guides/dead-cells-heal-how/)
- **Rogue Legacy 2:** Players report that food comes from breakable objects as a per-object percentage chance. A relic can make enemies drop food instead. — [Steam discussion](https://steamcommunity.com/app/1253920/discussions/0/5829358177507903367) (player reports, not official)
- **Rogue Legacy (1):** Breaking furniture or killing enemies can drop a chicken leg. With the Alektorophobia trait there is a small chance of a live chicken that damages you, and hitting it turns it into a chicken leg. — [TrophiesHunter: Alektorophobia](https://trophieshunter.com/games/rogue-legacy-xbox/achievements/alektorophobia)
- **Soul Knight:** A Health Pot restores 2 HP and a Large one restores 4. Potions mainly come from the "Potions from Crates" buff, and getting them without the buff is "extremely low" chance. Before v1.4.x potions could appear in Dungeon Chests. — [Soul Knight wiki: Potions](https://soul-knight.fandom.com/wiki/Potions)
- **Soul Knight Prequel:** Plants raise the card drop chance per biome. Nothing found about health drops. — [SKP wiki: Plants](https://soulknightprequel.wiki.gg/wiki/Plants)
- **Hyper Light Drifter:** Health packs are scarce ("few and far in-between") and often hidden in secret passages, so players ration them. — [Twinfinite tips p.4](https://twinfinite.net/ps4/hyper-light-drifter-beginners-tips/4/); [Twinfinite tips p.3](https://twinfinite.net/ps4/hyper-light-drifter-beginners-tips/3/). (The enemy-dropped green health orbs in search results belong to *Hyper Light Breaker*, the 3D spinoff, so they do not apply here.)
- **Zelda (series):** Recovery Hearts appear in every Zelda game except *Adventure of Link* and *Breath of the Wild* (as of that page). — [zeldawiki.wiki: Recovery Heart](https://www.zeldawiki.wiki/wiki/Recovery_Heart), via search snippet; the page itself returned 403

### Inferences
- **Zelda: A Link to the Past / Link's Awakening (unverified, memory):** Cutting grass, lifting and throwing pots, and killing enemies all drop recovery hearts (1 heart each) from a random table. This is the closest direct reference for "urn breaks, heart comes out". ALttP has fixed enemy-kill-chain drop tables (the "prize packs") rather than flat odds.
- **Shovel Knight (unverified, memory):** Food (apple, carrot, turkey/chicken, and others) is hidden in dirt piles, destructible walls and some enemy drops. Larger food heals more. The wiki fetch failed (402).
- **Hollow Knight (unverified, memory):** There are no heart drops. Healing is the Focus action, which spends SOUL gained by hitting enemies. Breakables and enemies drop only Geo currency. Lifeblood cocoons give temporary blue masks. This counts as a deliberate "no pickup heal" design.
- **Spelunky 2 (unverified, memory):** Pots and crates drop gold, items or hazards (snakes, spiders), not health. Health comes from rescuing pets or other set pieces, not random drops.
- **Children of Morta (unverified, memory):** Enemies and breakables can drop small red health orbs, and the family's rest/potion systems also heal. Low confidence.
- **Wizard of Legend (unverified, memory):** Healing mostly comes from consumables or shop items and occasional drops. Breakables mostly yield gold. Low confidence.
- **Moonlighter (unverified, memory):** Dungeon healing comes from potions and the mid-floor healing pool, not from enemy or pot drops. Low confidence.
- For Runecrypt, a "missing HP" scaling formula like Nuclear Throne's suits an urn heart well. It keeps urns from flooding a full-HP player with useless hearts, and it gives a mercy heal when the player is low. Runecrypt's current tuning is 35% from an urn, per the commit log; scaling could replace the flat chance or sit on top of it.

### Gaps
- Exact per-pot or per-grass heart odds for 2D Zelda games: the wiki pages were blocked.
- Isaac's per-source drop odds (room clear reward table, fireplaces, poop, urns or skulls) are not on the pages fetched.
- Brotato's base fruit drop percentage from enemies is not documented on the wiki page.
- No sources were fetched for Children of Morta, Wizard of Legend, Moonlighter, Spelunky 2 or Hollow Knight health sourcing.

## 2. Visual presentation and how the pickup spawns

### Takeaway
Documented visual detail is thin. What was found: Gungeon re-themes the heart icon to match the world (two bullets forming a heart) and uses a "Health Sparkles" VFX plus bump/teleport collection animations. Isaac uses pulsing for a special heart. Nuclear Throne pickups fade out, with a timer that depends on pickup type and loop count. Isaac (memory) and Brotato (cited) leave hearts on the floor indefinitely.

### Cited Findings
- **Enter the Gungeon:** Heart pickups "appear to be two bullets, positioned one in front of the other to resemble a heart". In pre-alpha the half heart was a smaller full heart. The asset list includes a "Health Sparkles" VFX and collection animations named big_bump, bump and teleport. — [ETG wiki: Hearts](https://enterthegungeon.wiki.gg/wiki/Hearts)
- **Enter the Gungeon:** Silver Shells stay on the ground until combat ends, then "slide across the floor to the player". This is an end-of-combat auto-magnet, but it applies to currency, not hearts. — [ETG wiki: Pickup](https://enterthegungeon.wiki.gg/wiki/Pickup)
- **Isaac:** The Scared Heart looks the same as a Red Heart but "pulse[s] faster" and runs away from Isaac, which means the normal heart pickup also pulses. Gold Hearts flash when depleted (a HUD effect). — [Isaac wiki: Hearts](https://bindingofisaacrebirth.wiki.gg/wiki/Hearts)
- **Nuclear Throne:** Pickup "fade time depends on the pickup type and how many times you looped the game". No exact timer was found. — search snippet from [Nuclear Throne wiki](https://nuclear-throne.fandom.com/wiki/Enemies) results; page fetch blocked (402)
- **Brotato:** "Consumables can be left on the map to pick up later". The wiki mentions no despawn timer. — [Brotato wiki: Consumables](https://brotato.wiki.spellsandguns.com/Consumables)
- **Rogue Legacy (1):** The heal pickup is a chicken leg, a food item rather than a heart icon. A live-chicken variant runs around and hurts you. — [TrophiesHunter](https://trophieshunter.com/games/rogue-legacy-xbox/achievements/alektorophobia)

### Inferences
- **Zelda ALttP / Minish Cap (unverified, memory):** A heart dropped from a pot or enemy appears in the air and flutters down side to side like a falling leaf before it lands. It is about half the player's width (8x8 on a 16x16 Link). Dropped items blink rapidly for the last couple of seconds and then vanish, roughly 8–10 s after the drop (exact timing unverified). This is the classic "heart from a pot" read.
- **Isaac (unverified, memory):** Pickups pop out of chests and rewards with a short physics bounce and slide. Hearts never despawn, and room-clear rewards appear at the room's center or near the player. A heart is roughly 1/2 to 2/3 of Isaac's head width.
- **Nuclear Throne (unverified, memory):** Medkits and ammo boxes blink before fading. Small floating text ("+2 HP", "MAX HP") appears on pickup. Rads (XP) drift toward the player.
- **Soul Knight (unverified, memory):** Blue energy orbs and coins burst out of killed enemies and magnetize toward the player. Potions sit on the floor as static bottle sprites.
- **Shovel Knight (unverified, memory):** Food pops out of a broken block with a small upward arc and falls to the ground, and some food sits idle on display.
- Common pattern: in pixel art, a heal pickup is about 1/2 the hero's height. It reads through a strong silhouette (heart or food shape), a saturated red, and motion such as a pulse, bob or flutter, more than through glow.
- For Runecrypt's dark tomb: a small self-lit heart (emissive pixels or a tiny Light2D/rim) would follow the existing "eyes glow red" logic. But red is already used for enemy eyes. The heart likely needs a distinct shape and pulse, and maybe a warm white core or another hue (ember orange, to match "Bara Pemulih" in the commit log), so players don't mistake it for an enemy in the dark. This is a design inference, not a sourced claim.

### Gaps
- Exact despawn timers, blink-start times and spawn arcs for any game: none were found in fetched sources.
- Pixel sizes relative to the player are not documented anywhere. Measuring them would need screenshots, which were not used (no assets copied).
- Spawn animations for Children of Morta, Wizard of Legend, Moonlighter, Hollow Knight and Spelunky 2 were not researched.

## 3. Pickup rule (touch, magnet or button) and behavior at full HP

### Takeaway
Behavior at full HP splits into three camps:
- **Refuse and leave it on the floor:** Isaac red hearts (memory), Brotato (cited).
- **Convert or store it:** Gungeon stores health via an interact button, Isaac Blended Hearts become Soul Hearts, Brotato items turn full-HP pickups into bonuses.
- **Consume it anyway with no effect:** Zelda (memory).

Touch pickup is the norm. Magnet attraction is usually reserved for currency/XP or is a stat (Brotato pickup range).

### Cited Findings
- **Isaac:** Isaac "cannot have more Red Hearts than Red Heart containers, but certain Heart pickups can circumvent that limit". A Blended Heart "will act as a Soul Heart when no containers are free". Eternal Hearts can sit over a full container. — [Isaac wiki: Hearts](https://bindingofisaacrebirth.wiki.gg/wiki/Hearts)
- **Enter the Gungeon:** "If the player has full health, they can interact with health pickups to save them for later." Stored health is withdrawn at heart dispensers (the exit elevator room, the shop, the next floor's entrance), does not carry between floors, and the stored count shows on the map screen. Overheal is wasted: picking up a full heart while missing only half a heart loses the other half. — [ETG wiki: Hearts](https://enterthegungeon.wiki.gg/wiki/Hearts); [ETG wiki: Pickup](https://enterthegungeon.wiki.gg/wiki/Pickup)
- **Enter the Gungeon:** Cell and Rat keys are "automatically collected by the player if they attempt to leave them behind". Ammo cannot be picked up at full ammo, and the Resourceful Rat can steal ammo or armor if you leave the room. — [ETG wiki: Pickup](https://enterthegungeon.wiki.gg/wiki/Pickup)
- **Brotato:** Fruit can be left on the map for later. Several items reward collecting at full HP: Extra Stomach gives +1 Max HP per pickup at full HP (up to +8 per wave), Glutton adds an explosion, Farmer gains +1 Harvesting, and the Fruit Basket unlock needs 100 fruits at full HP. Pickup range is a stat (Cauldron +50%). — [Brotato wiki: Consumables](https://brotato.wiki.spellsandguns.com/Consumables)
- **Nuclear Throne:** Medkits only spawn while the player is damaged, which avoids the full-HP problem at the source. — search snippet, [NT wiki](https://nuclear-throne.fandom.com/zh/wiki/%E6%8E%89%E8%90%BD%E7%89%A9%E4%B8%8E%E7%8E%AF%E5%A2%83%E4%BA%92%E5%8A%A8)

### Inferences
- **Isaac (unverified, memory):** Red hearts are collected by touch. At full red health Isaac walks over them and they stay on the floor. This is a well-known "save it for later" tactic.
- **Zelda 2D (unverified, memory):** Collected by touch even at full health; the heart vanishes with the normal sound and has no effect. The boomerang and hookshot can grab hearts at range.
- **Nuclear Throne (unverified, memory):** Collected by touch. At full HP the game still consumes the medkit and shows "MAX HP" text.
- **Soul Knight (unverified, memory):** Energy orbs and coins magnetize. Potions need a walk-over or an interact.
- **Dead Cells (unverified, memory):** Food is eaten on touch, or kept as a fallback, and it is the only healing that isn't the flask.
- For Runecrypt (collected on approach), these patterns suggest:
  - A short magnet radius (about 1–1.5 tiles) that pulls the heart in once the player is near. This fits "collected on approach" and avoids pixel-precise touching with twin-stick or mouse controls.
  - At full HP, either do not attract or collect it and leave it lying (Isaac-style, which rewards planning), or fold it into a full-HP bonus later (Brotato-style, which a relic could add without changing the player's code, matching the data-driven relic principle).
  - Nuclear Throne's "only drop if damaged" rule is the simplest way to sidestep the whole question.

### Gaps
- Fetched sources do not confirm whether Gungeon hearts auto-collect by walking over them when the player is damaged (the wiki only says "interact" for storing).
- Magnet radii are not documented for any game except Brotato's relative +50%.

## 4. Pickup feedback (sound, flash, particles, text, HUD)

### Takeaway
Almost no fetched source documents pickup feedback in detail. The only citable items are Gungeon's named collection animations and Health Sparkles VFX. Everything else is memory. The common stack is a distinct short pickup jingle, the pickup sprite popping or vanishing, a HUD heart refill animation, and, in more arcade-like games, floating "+N" text.

### Cited Findings
- **Enter the Gungeon:** "Health Sparkles" VFX plus collection animations named big_bump, bump and teleport. — [ETG wiki: Hearts](https://enterthegungeon.wiki.gg/wiki/Hearts)
- **Isaac:** Gold Hearts flash on the HUD when depleted (a HUD-level animation exists for heart state changes). — [Isaac wiki: Hearts](https://bindingofisaacrebirth.wiki.gg/wiki/Hearts)
- **Enter the Gungeon:** The map screen HUD shows the stored half-heart count in the bottom-left corner. — [ETG wiki: Hearts](https://enterthegungeon.wiki.gg/wiki/Hearts)

### Inferences
- **Zelda 2D (unverified, memory):** A short rising chime on pickup, and the HUD heart fills in. Low-HP beeping stops once HP is above the threshold.
- **Nuclear Throne (unverified, memory):** Floating pixel text ("+2 HP", "MAX HP"), a pickup sound, and the HP bar updating.
- **Isaac (unverified, memory):** A distinct wet "heartbeat/plop" pickup sound, with the HUD hearts updating instantly.
- **Hollow Knight (unverified, memory):** The heal is a channeled Focus with glowing particles converging, and the mask refills on the HUD with a pop. This is a useful reference for HUD juice even though it isn't a drop.
- Suggested minimum feedback set for Runecrypt, matching the existing juice rules (white flash, squash and stretch):
  - Pickup: a squash-pop and a tiny ember particle burst.
  - A short warm chime, generated with the existing Python SFX pipeline.
  - The HUD heart scales up and settles back (around 1.3x, then 1.0x).
  - Optionally, a brief local light flicker, which ties into "light is a mechanic".
  - Floating "+1" text is optional: it helps readability at a noisy, bright expo booth.

### Gaps
- No fetched source describes pickup sounds or HUD animations for any of the 16 games. Confirming them needs gameplay video, which is outside the fetch budget.
- Developer posts or GDC talks specifically about heart pickup design were not found in this pass.
