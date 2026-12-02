# Pickup prompts, item info popups and slot choice in 2D action games and roguelites

Scope: how 2D action games and roguelites handle pickups that are not auto-collected. Covers proximity prompts, the info popup (name, rarity, description, comparison), choosing a slot when slots are full, and passive versus active items. The target design is Runecrypt: two skills on Q/E with cooldowns, passive stacking relics, keyboard+mouse and gamepad.

Source quality note: Fandom wikis (Wizard of Legend, Hades, Soul Knight, Noita mirror) and hollowknight.wiki.gg returned HTTP 401/402 to the fetcher, and some wiki.gg pages returned 404. Several claims below therefore come from memory and are labelled **(unverified, memory)**. Every other claim has a URL. Wizard of Legend **2** is a 3D game, so its maxroll guides are used only as a hint about the 2D original.

## 1. Per-game findings: pickup trigger, popup, slot choice, passive vs active

### Takeaway
Of the 16 games, only Dead Cells' skill pickup confirms the exact Runecrypt flow in a source: "interact to pick up, then a compare menu where you choose which of your two skills to discard". Gungeon, Isaac and Children of Morta use the simpler flow: one active slot, and taking a new item swaps it, with the old one dropped on the floor or left on the pedestal. Passive items are almost always collected on contact or after one press, and are never slot-limited.

### Cited Findings

#### Dead Cells (2D, two weapon slots and two skill slots)
- Gear is not auto-collected: it "must be picked up with the Interact key/button." — [Dead Cells wiki: Weapon](https://deadcells.wiki.gg/wiki/Weapon)
- The loadout is 5 slots: 2 weapons, 2 skills, 1 amulet. — [Dead Cells wiki: Weapon](https://deadcells.wiki.gg/wiki/Weapon)
- Skills, which match Runecrypt's Q/E: "Upon picking up a third skill, a menu which compares all three appears", and the player chooses which of the three to discard. — [Dead Cells wiki: Weapon](https://deadcells.wiki.gg/wiki/Weapon)
- Two-handed weapons take both slots. Swapping either slot for a one-handed weapon "will result in dropping the entire two-handed item." — [Dead Cells wiki: Weapon](https://deadcells.wiki.gg/wiki/Weapon)
- Backpack (unlockable third weapon, stored and unusable): to swap it in, leave the equipment menu, then hold interact to drop the stored weapon. Skills cannot go in the backpack. — [Dead Cells wiki: Weapon](https://deadcells.wiki.gg/wiki/Weapon)
- Info encoding on the item name: a roman-numeral level after the name, quality marks "+", "++", "S", "L", and colour by scaling stat. Colourless items are white, and Legendary items get an "L" suffix and a gold icon border. — [Dead Cells wiki: Weapon](https://deadcells.wiki.gg/wiki/Weapon)
- Unwanted gear left on the ground can be recycled for gold (Recycling I returns 7%, II returns 15%), so dropped items keep some value. — [Dead Cells wiki: Weapon](https://deadcells.wiki.gg/wiki/Weapon)
- **(unverified, memory)** Standing over an item shows a world-space info card above it: icon, name in scaling colour, damage/DPS and effect text, with a green/red difference against the item in the matching slot. Gameplay does not pause while the card is shown. For weapons with both slots full, the player presses the attack button of the weapon to replace, and the old weapon drops on the floor where it can be picked up again.

#### Enter the Gungeon (2D top-down, many guns, active and passive items)
- Facing an item and pressing interact (default E) swaps it with the current active item. — [Steam discussion](https://steamcommunity.com/app/311690/discussions/0/1762481957305943832)
- Dropping is deliberate and uses a hold: "Drop Item: Hold G" in the default PC preset, and "Drop Gun: Hold F". Left Shift cycles to the active item to discard, left Ctrl to the gun. — [GamerJournalist](https://gamerjournalist.com/how-to-drop-weapons-active-passive-items-in-enter-the-gungeon/); [Yekbot controls](https://www.yekbot.com/enter-the-gungeon-controls-key-bindings-settings/)
- There is no fixed base for the number of active slots in the source. Items add slots: Utility Belt and Hidden Compartment "Grant an extra active item slot", and Resourceful Sack grants 3. — [Gungeon wiki: Item](https://enterthegungeon.wiki.gg/wiki/Item)
- Every item has a short flavor "Quote" line (for example Master Round I: "First Chamber") and a quality tier icon: D, C, B, A or S. — [Gungeon wiki: Item](https://enterthegungeon.wiki.gg/wiki/Item); [Gungeon wiki: Quality](https://enterthegungeon.wiki.gg/wiki/Quality)
- Items left alone in a room are taken by the Resourceful Rat, but items on pedestals (boss rewards) are not. A left-behind item has a cost. — [Gungeon wiki: Item](https://enterthegungeon.wiki.gg/wiki/Item)
- **(unverified, memory)** On pickup a top-of-screen notification shows the icon, name and quote line. The full description lives in the Ammonomicon (the pause-menu encyclopedia), not in the world. Guns hold up to a large inventory, so there is no slot choice for guns. Only the active item slot swaps.

#### The Binding of Isaac: Rebirth / Repentance (2D, pedestal items)
- "Only one activated item can be held at a time" unless the player has the Schoolbag. Picking up a new active item places the old one on the pedestal, so the swap can be undone. — [Isaac wiki: Items](https://bindingofisaacrebirth.wiki.gg/wiki/Items)
- Passive items "add an effect permanently to Isaac", with no slot limit. — [Isaac wiki: Items](https://bindingofisaacrebirth.wiki.gg/wiki/Items)
- Repentance adds a special consumable slot for some activated items. It "can't be lost" except to the Dice Bag. — [Isaac wiki: Items](https://bindingofisaacrebirth.wiki.gg/wiki/Items)
- **(unverified, memory)** There is no prompt and no pre-pickup popup: touching the pedestal takes the item. Isaac lifts it overhead, and a banner across the top of the screen shows the item name plus a cryptic one-line "pickup quote". The real effect is not explained in game (Repentance added an optional item description mod scene, and the collection page shows only the name and quote). This is the opposite of what Runecrypt wants: it relies on community wikis.

#### Soul Knight (2D top-down, two carried weapons)
- Earlier Runecrypt notes found no fetched source for the exact weapon count. "2 carried weapons" is widely known but unverified. — `research_notes/Analisis Soul Knight dan Prequel/soul_knight_gameplay.md` (internal, line 62)
- A search snippet attributed to the Soul Knight wiki says weapon names appear as coloured (rarity) text for a while when the weapon is switched to or picked up. The page could not be fetched (HTTP 402). **(unverified)**
- **(unverified, memory)** Walking near a weapon on the floor shows its name and energy cost above it, and the swap/interact button picks it up. With two weapons held, picking up a third replaces the one in hand, and the old one drops on the floor at that spot. On mobile the attack button turns into a pickup icon when the player is near an item. Many buffs and potions are instant on contact.

#### Soul Knight Prequel (2D, ARPG loot)
- Season 0 change: characters "automatically pick up cards, coins, and materials" with a larger pickup range, while "Gear still requires manual pickup". — [Chillyroom SS0 Optimization Overview](https://prequel.chillyroom.com/et/article/base/137) (attribution of the quote to this exact article is from a search summary)
- Players praised "choosing which items to pick up" (selective pickup). — [TapTap 2022](https://www.taptap.io/post/1472992?page=3), via internal note `soul_knight_prequel_gameplay.md`
- Two weapon slots, swapped by swiping, and each weapon carries 4 skills, so the weapon is the skill loadout. — [TalkAndroid](https://www.talkandroid.com/37077-soul-knight-prequel-gameplay-guide/), via the internal note

#### Wizard of Legend (2D top-down, arcana slots)
- The Fandom wiki returned HTTP 402. The WoL2 guides (3D sequel) say relic altars offer a choice of 3 relics and relics can be dropped from the character screen after a mistaken pickup. Cursed relics cannot be removed. — [maxroll WoL2 relic guide](https://maxroll.gg/wizard-of-legend-2/guides/wizard-of-legend-2-relic-guide) (sequel, use only as a hint)
- **(unverified, memory, original WoL)** Arcana bought in the dungeon shop or from chests go to the player's run inventory and are slotted from the inventory screen, which pauses the game. The six slots are Basic, Dash, Signature and three Standard, each tied to a button. Relics are passive and appear in a relic bar. Each shop item shows a world-space card with name, element icon, cooldown and description when the player stands near it.

#### Hades (2D isometric art, boon choice)
- Boon rarity is colour-coded: Common white, Rare blue, Epic purple, Heroic red. — [Hades wiki (Fextralife): Boons](https://hades.wiki.fextralife.com/Boons)
- Slots are Attack, Special, Cast, Dash and Call, one boon each. Taking a boon for a filled slot means "you will have to let go of the previously-acquired Boon". Passive boons "do not subscribe to the same one-per-slot limitations." — [Hades wiki (Fextralife): Boons](https://hades.wiki.fextralife.com/Boons)
- Replacing a slot boon is described as sacrificing the current one, and the replacement may come at higher rarity. — [Game8 (Hades 2)](https://game8.co/games/Hades-2/archives/453218); [Steam discussion](https://steamcommunity.com/app/1145360/discussions/0/2784864483546937468)
- **(unverified, memory)** The player walks up to a floating boon and presses interact (the prompt reads "Use"/"Interact" with the bound key or button). A full-screen menu then pauses the game and shows 3 (sometimes 4) cards: icon, name in rarity colour, slot type, short description with numbers. A card that would replace an existing boon shows the replaced boon's icon, and the replacement is not reversible. This is the "choose from N" pattern, not "choose a slot".

#### Hyper Light Drifter (2D top-down)
- **(unverified, memory)** There are few loose pickups: gearbits and health packs are taken on contact. Weapons (guns) come from shops and secret pickups and go straight into the loadout. The secondary weapon is chosen in the pause menu, and nothing is dropped. Text is minimal: the game shows the icon with little or no explanatory text, by design. No fetched source.

#### Risk of Rain / Risk of Rain Returns (2D side-scroller)
- The RoR Returns wiki lists stacking items ("Hold up to 10" for some). Passive items stack without slots. — [RoR Returns wiki: Items](https://riskofrainreturns.wiki.gg/wiki/Items)
- The RoR2 (3D, used only as a cross-check) Recycler page implies dropped equipment is a separate world object that can be swapped back. — [RoR2 wiki: Recycler](https://riskofrain2.wiki.gg/wiki/Recycler)
- **(unverified, memory)** Items from chests pop out and are taken by walking over them. On pickup, a banner at the bottom of the screen shows the name and a one-line effect summary. There is one Equipment (active, cooldown) slot: interacting with a new Equipment swaps it, and the old one drops where the player stands. The interact prompt names the bound key.

#### Children of Morta (2D top-down ARPG roguelite)
- Divine Graces are passive, temporary, run-only buffs, and the player "can hold multiple" at once. — [gameplay.tips guide](https://gameplay.tips/guides/5223-children-of-morta.html); [GamesHedge items guide](https://www.gameshedge.com/children-of-morta-items-guide/)
- Divine Relics are active, with one held at a time until later upgrades. Swapping "drops the previously held Divine Relic on the ground", where it can be swapped back. — [gameplay.tips guide](https://gameplay.tips/guides/5223-children-of-morta.html); [GamesHedge items guide](https://www.gameshedge.com/children-of-morta-items-guide/) (quote attribution between the two pages comes from a search summary)

#### Moonlighter (2D top-down ARPG)
- No source was fetched. **(unverified, memory)** Loot is collected by walking over it into a grid backpack. When the backpack is full, items stay on the floor. Weapon and equipment changes happen in the inventory or the town shop, not through world swaps. This shows the "bag first, equip later" pattern, which is slower and fits Runecrypt's 6–8 minute expo run badly.

#### Noita (2D side-view, wands)
- Unpicked wands "emit a gold-colored sparkle that can be seen even in the dark". — [Noita wiki: Wands](https://noita.wiki.gg/wiki/Wands)
- "When you click to pick up a wand it completely pauses the game, unlike looking at the Inventory screen." — [Noita wiki: Wands](https://noita.wiki.gg/wiki/Wands)
- The player holds "up to four wands". Shown stats: Shuffle, Spells/Cast, Cast delay, Recharge time, Mana max, Mana charge speed, Capacity, Spread, Speed. "The wand pickup menu considers higher Spells/Cast to be better" (that is, it marks better or worse stats). Wands are dropped by dragging them out of the inventory. — [Noita wiki: Wands](https://noita.wiki.gg/wiki/Wands)
- **(unverified, memory)** A world prompt ("Press E to pick up" with the wand name) appears near the wand. With 4 slots full, the paused pickup menu shows the new wand next to the current ones and the player chooses which to replace. The replaced wand is dropped into the world.

#### Spelunky 2 (2D platformer)
- To pick up, the player crouches next to the item and presses the Use/whip-adjacent button (Square on PS). The same button then uses or throws the held item. — [Twinfinite](https://twinfinite.net/guides/spelunky-2-pick-up-throw-objects-items/); [AOTF](https://attackofthefanboy.com/guides/spelunky-2-how-to-pick-up-drop-use-and-throw-items/)
- **(unverified, memory)** Passive gear (spring shoes, climbing gloves, spectacles) is equipped on contact and shown as HUD icons. "Back" items (jetpack, cape) take a single back slot, and a new one replaces and drops the old. In shops a price tag floats over the item, and buying is a separate button press.

#### Rogue Legacy 2 (2D platformer)
- Relics change many stats (damage, gold and more). Characters may start with some, and more are found while exploring. — [GGRecon](https://ggrecon.com/guides/rogue-legacy-2-relics)
- Taking a relic plays an animation each time, and a fan mod exists only to remove that delay. The pickup confirmation was slow enough to irritate players. — [Nexus Mods RL2 mod 18](https://www.nexusmods.com/roguelegacy2/mods/18)
- **(unverified, memory)** Relic rooms show 1–2 relics on pedestals with a world prompt. Taking one costs Resolve (max-HP-like) and is permanent for the run, with no slots.

#### Brotato (2D top-down arena)
- The player has up to 6 auto-firing weapons. Two identical weapons of the same tier combine into the next tier. If slots are full and the player buys a duplicate, they auto-combine. — [Brotato wiki: Weapons](https://brotato.wiki.spellsandguns.com/Weapons); [Brotato wiki: Shop](https://brotato.wiki.spellsandguns.com/Shop)
- **(unverified, memory)** All choices happen in a between-wave shop (paused), with rarity-coloured cards (tier I white/grey, II blue, III purple, IV red). Passive items stack without limit. A weapon can be sold back from the shop card (recycle).

#### Hollow Knight (2D metroidvania, charms)
- The charm page returned HTTP 401. **(unverified, memory)** Charms lie in the world as shiny items. Pressing interact plays a pickup and shows a full-screen popup with the name, a one-line hint and "equip at benches". Charms are equipped only at benches, using notches (cost shown as pips). The charm menu shows the name, notch cost and full description. Overcharming is allowed at a damage penalty. Swap mistakes are avoided because equipping happens only in a safe, paused place.

#### Terraria (2D sandbox)
- An item's rarity is shown "by the color of its name text" (tooltip, and the same `PopUpText` colours on pickup). The page lists hex codes: Gray #828282, White #FFFFFF, Blue #9696FF, Green #96FF96, Orange #FFC896, Light Red #FF9696, Pink #FF96FF, Light Purple #D2A0FF, Lime #96FF0A, Yellow #FFFF0A, Cyan #05C8FF, Red #FF2864, Purple #B428FF, Expert rainbow, Master fiery red, Quest amber #FFAF00. — [Terraria wiki: Rarity](https://terraria.wiki.gg/wiki/Rarity)
- **(unverified, memory)** Items are auto-collected by walking near them (magnet radius). A floating text in rarity colour rises above the player with the name and stack count. Equipping is done in the inventory with drag-and-drop, and the hover tooltip shows stats and a comparison when the player is equipping.

### Inferences
- Two families exist. (a) **Swap-in-place**: one active slot, take the new item and the old one drops or stays on the pedestal (Isaac, Gungeon, Children of Morta, Soul Knight, RoR). (b) **Choose-what-to-discard menu**: a third item opens a compare UI (Dead Cells skills, Noita wands, Hades boons). Runecrypt's two-slot Q/E matches Dead Cells skills exactly.
- In every family, the old active item becomes a world object rather than being destroyed (Isaac pedestal, CoM drop, Dead Cells floor + recycle, Gungeon drop). That is the main safeguard against mistakes: the player can take the old one back.

### Gaps
- No fetched source confirms the exact prompt wording or icon, or the trigger radius, for any game. Wiki pages do not document UI distances.
- The Dead Cells weapon-swap method with both slots full, Soul Knight's exact swap behaviour and Wizard of Legend's arcana slot assignment are not confirmed by any fetched source.
- Game UI Database (gameuidatabase.com) was not consulted within the tool budget. Its screenshots would settle the layout questions.

## 2. Info popup contents, layout, position and pause

### Takeaway
Real-time action games (Dead Cells, Soul Knight, Gungeon) show a small card or label near the item without pausing. Choice-heavy games (Hades, Noita pickup, Hollow Knight, Brotato) pause with a full menu. Rarity is almost always the colour of the name text, sometimes with a border or letter tier.

### Cited Findings
- Rarity is shown by name colour in Terraria ("by the color of its name text"). — [Terraria wiki: Rarity](https://terraria.wiki.gg/wiki/Rarity)
- Hades: white/blue/purple/red for Common/Rare/Epic/Heroic. — [Hades wiki (Fextralife)](https://hades.wiki.fextralife.com/Boons)
- Dead Cells: name colour by scaling stat, suffix marks (+, ++, S, L) and a gold border for Legendary. — [Dead Cells wiki](https://deadcells.wiki.gg/wiki/Weapon)
- Gungeon: letter quality D–S plus a one-line flavor quote per item. — [Gungeon wiki: Item](https://enterthegungeon.wiki.gg/wiki/Item)
- Noita pauses on wand pickup and shows a full stat list, marking better and worse values. — [Noita wiki: Wands](https://noita.wiki.gg/wiki/Wands)
- Noita's unpicked wands sparkle gold, visible in the dark. This is directly relevant to a dark tomb. — [Noita wiki: Wands](https://noita.wiki.gg/wiki/Wands)
- Dead Cells skill third-pickup: a compare menu of all three. — [Dead Cells wiki](https://deadcells.wiki.gg/wiki/Weapon)
- Rogue Legacy 2's per-relic pickup animation annoyed players enough to get a removal mod. Long pickup ceremonies hurt pacing. — [Nexus Mods](https://www.nexusmods.com/roguelegacy2/mods/18)

### Inferences
- For Runecrypt: a small **world-space card above the item** (name in rarity colour, a type tag such as "Skill" or "Relic", 1–2 line description, cooldown for skills) with no pause, matching Dead Cells and Soul Knight. This fits a 6–8 minute expo run. Pause only for the Q/E slot choice (see section 3).
- In a dark tomb, the item should emit its own glow or sparkle (Noita precedent) so it reads even outside the player's light radius, and the card needs a solid backing panel to stay readable in a bright expo room.
- Keep the description to one mechanical line, unlike Isaac's cryptic quotes. Expo players will not look anything up.

### Gaps
- No source gives pixel sizes, font sizes or exact trigger distances for any of these popups.
- No source confirms whether Dead Cells' compare menu pauses the game (memory says no for the world card and yes for the menu).

## 3. Slot choice when slots are full, fate of the replaced item, mistake prevention

### Takeaway
The safest pattern from these games is: interact → if a free slot exists, auto-fill it. If both are full, show a two-option chooser bound to the slots' own buttons (press Q or E, or the matching gamepad button) plus a cancel. The replaced skill drops to the floor where it can be retaken.

### Cited Findings
- Dead Cells: a third skill opens a compare menu, and the player chooses which to discard. — [Dead Cells wiki](https://deadcells.wiki.gg/wiki/Weapon)
- Isaac: the old active item goes back onto the pedestal. — [Isaac wiki: Items](https://bindingofisaacrebirth.wiki.gg/wiki/Items)
- Children of Morta: the old relic drops on the ground and can be swapped back. — [gameplay.tips](https://gameplay.tips/guides/5223-children-of-morta.html)
- Gungeon: dropping is a hold action (hold G / hold F), which prevents accidental drops. — [Yekbot controls](https://www.yekbot.com/enter-the-gungeon-controls-key-bindings-settings/)
- Hades: the replaced boon is lost permanently ("let go of the previously-acquired Boon"). This is the irreversible version. — [Hades wiki (Fextralife)](https://hades.wiki.fextralife.com/Boons)
- Dead Cells: dropped gear can be recycled for gold, so a discarded item still has value. — [Dead Cells wiki](https://deadcells.wiki.gg/wiki/Weapon)
- Gungeon: items left in a room are stolen by the Resourceful Rat (pedestal items are exempt). — [Gungeon wiki: Item](https://enterthegungeon.wiki.gg/wiki/Item)
- Brotato avoids the choice entirely for duplicates by auto-merging them when slots are full. — [Brotato wiki: Weapons](https://brotato.wiki.spellsandguns.com/Weapons)
- Wizard of Legend 2 (sequel, hint only) lets the player drop relics from the character screen if picked by mistake. — [maxroll WoL2](https://maxroll.gg/wizard-of-legend-2/guides/wizard-of-legend-2-relic-guide)

### Inferences
- Proposed Runecrypt flow, combining the confirmed patterns:
  1. Within about 1–1.5 tiles: the card appears with the prompt "[F] Ambil" (gamepad: South/A button, with the glyph swapped by the current Input System control scheme).
  2. If a Q or E slot is empty: fill it directly (Q first).
  3. If both are full: show a small chooser with the two current skills side by side, "[Q] ganti <nama>" and "[E] ganti <nama>" (gamepad: LB/RB or whatever binds the skills), with cancel on moving away or pressing B/Esc. Using the slot's own button maps intent directly and avoids a cursor. Time slows or pauses briefly while the chooser is open (Dead Cells and Noita pause, which is safer for new expo players).
  4. The old skill drops on the floor at the item spot as a normal pickup (Isaac, CoM, Dead Cells), so a wrong choice can be undone by walking back.
- Do not copy Hades' irreversible loss or Gungeon's room-stealing rat for the MVP. Both punish mistakes, and expo players are first-timers.
- A swap cooldown or a "skill on cooldown carries its remaining cooldown" rule prevents the exploit of swapping out and back to reset cooldowns. No source covers this, so it is a design choice.

### Gaps
- No source documents how Dead Cells or Noita map the chooser to gamepad buttons.
- There is no evidence on whether players prefer "slot button" choosers over cursor selectors. The comparison is based on reasoning, not data.

## 4. Relic/passive versus active/skill handling

### Takeaway
Across the games, passives (Isaac passives, Gungeon passives, CoM Graces, Hades passive boons, Brotato items, RoR items, Terraria/Spelunky gear) are taken in one action with no slot decision and stack. Actives (Isaac active, Gungeon active, CoM Divine Relic, RoR equipment, Dead Cells skills, Hades slot boons) are slot-limited and swappable.

### Cited Findings
- Isaac: passive items add effects permanently, with no limit. Active items are limited to one (Schoolbag aside). — [Isaac wiki: Items](https://bindingofisaacrebirth.wiki.gg/wiki/Items)
- Children of Morta: multiple Graces (passive) versus one Divine Relic (active, swap drops the old one). — [gameplay.tips](https://gameplay.tips/guides/5223-children-of-morta.html); [GamesHedge](https://www.gameshedge.com/children-of-morta-items-guide/)
- Hades: passive boons are exempt from the one-per-slot rule. — [Hades wiki (Fextralife)](https://hades.wiki.fextralife.com/Boons)
- Gungeon: active slots are expandable by items. Passives have no stated limit. — [Gungeon wiki: Item](https://enterthegungeon.wiki.gg/wiki/Item)
- RoR Returns: items stack (some up to 10). — [RoR Returns wiki: Items](https://riskofrainreturns.wiki.gg/wiki/Items)
- Soul Knight Prequel: low-value loot (cards, coins, materials) is auto-collected, and gear needs manual pickup. — [Chillyroom SS0](https://prequel.chillyroom.com/et/article/base/137)

### Inferences
- Runecrypt relics should still need one interact press, so they are not grabbed by accident in combat and the player reads the card first. They should never trigger a slot chooser. They go to a relic row on the HUD with stack count. Embers, gold and healing (like Bara Pemulih) stay auto-collected on contact, following Soul Knight Prequel's split.
- Cursed relics from the Shrine could reuse Wizard of Legend 2's "cannot drop" rule as a readable consequence.

### Gaps
- No sourced data on whether relic pickups in these games show a prompt before pickup or only a banner after. Isaac (banner after, memory) and Dead Cells (card before, memory) differ, and neither is confirmed by a fetched page.
