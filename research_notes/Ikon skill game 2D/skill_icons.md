# Skill, ability, and spell icon design in 2D games, applied to the 5 Runecrypt fire-skill icons

Source note: web search coverage of icon-specific design for these games was thin. Wikis and fan guides describe what the icons mean, not how they were drawn. Few developer posts discuss icons directly. Every claim with a URL was found in this session. Claims marked **[unverified, memory]** come from the researcher's general knowledge of the games and were not confirmed by a source. Treat them as leads to check on a wiki or in Game UI Database (gameuidatabase.com), not as facts. No game assets were downloaded or copied.

## Q1. Per-game findings (12 games): size, framing, shape language, element/type signal, outline/contrast, cooldown overlay

### Takeaway
Most 2D roguelites draw ability icons in one of three ways. Some show the **object** (Isaac, Gungeon, Terraria, Stardew, Dead Cells, Brotato). Some show the **effect or motion** (Wizard of Legend, Hollow Knight spells, Risk of Rain, Noita projectiles). Some combine an **owner symbol with an effect** (Hades boons). Category or rarity is almost always shown by something outside the drawing: a frame color, a background plate, a letter, or a chest color. The drawing itself stays free to show what the ability is.

### Cited Findings

**1. Dead Cells (Motion Twin)**
- Gear is color-coded by one of three stats: Brutality = red, Tactics = purple, Survival = green. Items on the ground get a colored aura that matches the stat they scale with. — [Dead Cells wiki, Stats](https://deadcells.fandom.com/wiki/Stats); [Dead Cells wiki, Weapon](https://deadcells.wiki.gg/wiki/Weapon)
- Art direction: enemies, projectiles, and spells get "high levels of saturation, contrast and brightness so the immediate danger is quickly identifiable." A "very pronounced graphic charter" separates key gameplay elements (power upgrade, teleporter, chest) from background decoration. Recurring gameplay objects share one visual structure so players recognize them anywhere. — [Game Developer, Dead Cells art deep dive](https://www.gamedeveloper.com/production/art-design-deep-dive-giving-back-colors-to-cryptic-worlds-in-i-dead-cells-i-)
- The weapon design article covers making each of 50 weapons feel distinctive. Only the title was seen, not the content. — [Game Developer](https://www.gamedeveloper.com/design/designing-each-of-the-50-weapons-in-i-dead-cells-i-to-feel-distinctive)
- **[unverified, memory]** Skill icons (grenades, turrets, traps, powers) show the object, drawn larger than its in-world sprite, on a dark square slot. The stat color shows as a tint or border on the slot, not on the object. On cooldown the slot darkens and refills, with a timer.

**2. Wizard of Legend (Contingent99)**
- The game has five base elements (Air, Earth, Fire, Lightning, Water) plus Chaos arcana, which only come from trials. Arcana have named icon files on the wiki (for example "Shock Nova"). — [Wizard of Legend wiki, Arcana](https://wizardoflegend.gamepedia.com/Arcana?oldid=4745); [File:Shock Nova](https://wizardoflegend.gamepedia.com/File:Shock_Nova.png)
- No source was found for icon frame colors per element.
- **[unverified, memory]** Arcana icons are small pixel art showing the **effect shape** (a dragon arc, a ring nova, a stream of fireballs). They are not a portrait of the caster. The element is carried by the icon's dominant hue. Arcana sit in a slot row (basic/dash/standard/signature) with a key or button label. Cooldown is a dark overlay that clears as it recharges.

**3. Soul Knight (ChillyRoom)**
- **[unverified, memory]** Mobile UI. The character skill sits in a large round button at the lower right, showing a simplified emblem of the skill (for example a crosshair or a shield). Cooldown is a dark radial wipe over the round button. The round frame is the "this is your special" signal. No sourced page on Soul Knight icon framing was found in this session.

**4. Soul Knight Prequel (ChillyRoom)**
- **[unverified, memory]** Action-RPG skills use square or rounded-square slots with rarity-colored borders and an effect-style picture (slash arcs, beams). Cooldown is a darkened overlay with a radial sweep. Not confirmed. Check gameuidatabase.com.

**5. Enter the Gungeon (Dodge Roll)**
- Item quality tiers are D, C, B, A, S, each with its own letter icon. Chest color signals tier: S = black, A = red, B = green, C = blue, plus rainbow chests. — [Enter the Gungeon wiki, Quality](https://enterthegungeon.wiki.gg/wiki/Quality)
- **[unverified, memory]** Item and active-item icons are the in-world sprite itself: a pixel-art object with a dark outline and no background plate. Rarity never appears on the icon. It shows on the chest and as a letter in the Ammonomicon. Active-item cooldown shows as a charge bar or fill next to the icon.

**6. The Binding of Isaac: Rebirth / Repentance (Nicalis / Edmund McMillen)**
- Most collectible item sprites sit in a 32x32 frame. A modder redrawing them at 48x48 found that "all the sprites are too large to fit in the 32x32 frame most items are in." — [r/themoddingofisaac thread (mirror)](https://axebps-redlib.hf.space/r/themoddingofisaac/comments/1i50f41/changing_sprite_resolution_retexturing)
- Collectible sprites share sprite sheets, and some sprites were swapped between versions. — [Isaac wiki, Afterbirth† changes](https://bindingofisaacrebirth.wiki.gg/wiki/The_Binding_of_Isaac:_Afterbirth_%E2%80%A0/Changes)
- **[unverified, memory]** Items are plain objects with a thick dark outline and no frame. They float on a pedestal in the room, and the pedestal is the "pickup" signal. Active items show a segmented charge bar beside the HUD icon. Runecrypt must NOT copy this look (project rule), but the plate/pedestal idea applies to floor pickups.

**7. Hades (Supergiant). Not pixel art, but a strong system reference.**
- Each god has a symbol: Ares a red sword, Artemis a green bow, Poseidon a blue vertical trident, Hermes a golden wing, Athena a golden ring with four dots. Door reward icons are framed by laurels. — [Inverse, Hades symbol guide](https://www.inverse.com/gaming/hades-symbol-guide-hera-dionysus-apollo-ares-aphrodite); [HyperX, all god symbols](https://blog.hyperx.com/article/10973/all-god-symbols-in-hades)
- Hades II uses similar symbols (for example Hestia = flame, Apollo = sun, Demeter = frozen feather). — [Twinfinite, Hades 2 symbols](https://twinfinite.net/guides/hades-2-all-symbol-meanings/)
- No official Supergiant write-up on boon icon design was found.
- **[unverified, memory]** Boon icons use a consistent frame shape. The frame color shows rarity (Common, Rare, Epic, Heroic, Legendary, Duo). The art inside shows the boon's effect in the god's color. Takeaway: one color carries the *source* (god) and the frame carries *rarity*. Two separate channels.

**8. Hollow Knight (Team Cherry). Hand-drawn, not pixel art.**
- **[unverified, memory]** Spell icons (the fireball-like spirit, the dive, the scream) are near-monochrome pale shapes on dark, showing the **effect motion**: a wisp shooting forward, a downward slam burst, an upward scream. Charms are drawn objects in ornate round notches. The spell HUD is the Soul vessel, not a cooldown icon. Lesson: a single-color silhouette of a *motion* can be very readable.

**9. Noita (Nolla Games)**
- 422 spells in 8 types: Projectile, Static Projectile, Passive, Utility, Projectile Modifier, Material, Multicast, Other. The wiki shows icons at 42px by default (a display size, not the native size). — [Noita wiki, Spells](https://noita.wiki.gg/wiki/Spells); [Template:SpellIcon](https://noita.wiki.gg/wiki/Template:SpellIcon)
- **[unverified, memory]** The native spell sprites are about 16x16 pixel art drawn on a card. The card's border or background color shows the **spell type**, not the element. Projectile icons show the projectile itself (a bolt, a ball, a disc) often with a short trail. Variant icons ("with trigger", "with timer") add a small corner glyph. This is a strong precedent for a **corner glyph** to separate similar icons.

**10. Risk of Rain (Hopoo Games). The 2D original / Returns.**
- **[unverified, memory]** Four skill slots with pixel-art icons that show the action (a shot burst, a dodge arc, a grenade). The cooldown darkens the icon and shows a countdown number on top. Icons are square with a thin border. No source found in this session.

**11. Terraria (Re-Logic)**
- **[unverified, memory]** Magic weapons are drawn as the object (a tome, a staff, a scythe) roughly 16–32 px, with no frame. The element shows through the object's color: a blue water tome, a purple demon scythe, orange and red fire tomes. Rarity shows as the **name text color**, not on the icon. Lesson: when every icon is the same element (as in Runecrypt), the shape has to carry identity.

**12. Stardew Valley (ConcernedApe). Benchmark for 16x16 readability.**
- Item sprites live in `Content\Maps\springobjects.xnb`, and the wiki indexes each sprite by ID. — [Stardew wiki, Object sprites](https://stardewvalleywiki.com/Modding:Items/Object_sprites)
- **[unverified, memory]** Each object is 16x16 with a dark (not pure black) colored outline. It has strong top-left lighting, a 1–2 px specular highlight, and 3–4 tones per material. It is readable at 1x because each item has a unique silhouette.

**13. Brotato / Vampire Survivors (bonus)**
- **[unverified, memory]** Brotato weapon and item icons are objects on a square plate whose **background color = tier** (roughly grey, blue, purple, red). Vampire Survivors uses small pixel weapon icons in a HUD row with no rarity frame, and evolutions are separate icons. Lesson: a colored plate behind a neutral object makes rarity readable at a glance.

**Not covered (no sources found, and not enough reliable memory):** Children of Morta, Rogue Legacy 2, Hyper Light Drifter, and Moonlighter icon specifics.

### Inferences
- Across these games, **rarity or category is kept out of the drawing** and placed on a frame, plate, letter, or text color. Runecrypt's 24x24 frame with a rarity color fits this pattern well.
- Games whose abilities share one element (Hollow Knight's spells, Terraria's same-element tomes) depend on **distinct silhouettes**. Runecrypt has 5 fire skills, so it has to differentiate by shape and motion, not hue.
- Effect-style icons (Wizard of Legend, Hollow Knight, Noita) suit spells. Object-style icons (Isaac, Gungeon, Terraria) suit items. Runecrypt's skills mix both: a disc, scythe, and bow are objects, while a meteor and a dragon are effects. A hybrid (object plus motion mark) fits.
- The most common cooldown pattern is a dark overlay that clears (radial or bottom-up), sometimes with a number.

### Gaps
- Exact native icon sizes for Dead Cells, Wizard of Legend, Soul Knight, Soul Knight Prequel, Noita, and Risk of Rain were not confirmed. Only Isaac's 32x32 frame was found.
- No developer post on icon design was found for any of these games. gameuidatabase.com was not fetched (it is a JS-heavy site); it is the best next place to verify framing and cooldown screenshots.
- Hades rarity frame colors, Brotato tier colors, and all cooldown overlay styles are unverified.

## Q2. General pixel-art icon principles

### Takeaway
Silhouette first, color second. Use a single-pixel, mostly exterior outline, a small hue-shifted ramp, one clear light direction, and as little detail as possible. Design the set together so every icon differs by shape, not only by color.

### Cited Findings
- **Silhouette first.** Draw the silhouette before line art. A shape that is "recognizable even when filled solid black" passes the check. — [Kodeco/Raywenderlich, Intro to Pixel Art for Games](https://www.kodeco.com:443/2888-introduction-to-pixel-art-for-games); [Pixnote, How to Draw Pixel Art Characters](https://pixnote.net/en/learn/character)
- Workflow: draw the dark silhouette, check it at 100% zoom, then add color. — [Pixnote](https://pixnote.net/en/learn/character)
- **Outline.** A single-pixel connected line is "the most commonly used outline for pixel art." Outlining only the exterior keeps contrast with the background and leaves room inside, and internal lines are needed only where contrast is low. "Not every part of your object needs to have an outline." — [Lospec, Pixel Art Outlines](https://lospec.com/articles/pixel-art-outlines)
- Outlines keep a sprite from blending into the background, which matters with small palettes. — [Lospec](https://lospec.com/articles/pixel-art-outlines)
- Pixel outlines cannot be thin, delicate lines as in other drawing. — [Skillshare blog](https://www.skillshare.com/en/blog/how-to-make-pixel-art-a-step-by-step-guide/)
- A step-by-step 16x16 sprite tutorial exists. — [Photon Storm, 16x16 Pixel Art Tutorial](https://photonstorm.com/art/tutorials-art/16x16-pixel-art-tutorial)
- **Hue shifting.** Hue-shifted color ramps add contrast and avoid dull "straight ramps." Use cooler shadows and warmer highlights. — [Pixel Joint forum](https://pixeljoint.com/forum/forum_posts.asp?TID=15138); [Gamedev.net, Color Palettes](https://gamedev.net/tutorials/visual-arts/color-palettes-r4964/); [Pixel Grimoire #6](https://medium.com/pixel-grimoire/how-to-start-making-pixel-art-6-a74f562a4056)
- It is a rule of thumb, not a formula. — [Aseprite community](https://community.aseprite.org/t/just-a-purple-tree/13562/7)
- **Color is a backup, not the identity.** Icons should be distinguishable by shape alone. Color can hide a design mistake. Detail that looks good large loses clarity small. Design the whole set together, and avoid sets that differ only by hue. — [Game Developer, Icon design rules you should know](https://gamedeveloper.com/design/icon-design-rules-you-should-know); [Made Good Designs, Game Icon Design](https://madegooddesigns.com/?p=5494)
- **Attention hierarchy.** How much attention an ability grabs should match its importance. — [Riot, Clarity in League](https://www.leagueoflegends.com/en-au/news/dev/clarity-in-league/)
- **Saturation for gameplay.** Spells and projectiles get the highest saturation and brightness. — [Dead Cells deep dive](https://www.gamedeveloper.com/production/art-design-deep-dive-giving-back-colors-to-cryptic-worlds-in-i-dead-cells-i-)

### Inferences (practitioner conventions, not sourced in this session)
- **Light source:** one fixed direction for the whole set (top-left). Put the brightest 1–2 px highlight on the edge facing the light.
- **Motion at 16x16:** use 1-px speed lines or a trail that fades through the ramp (core, then orange, then red, then gone) behind the moving object, about 3–5 px long. An arc reads as motion when its thickness tapers (thick leading edge, thin tail). Leave 1 px of empty space between the object and its trail so they don't merge.
- **Clutter:** at 16x16, allow at most two "ideas" per icon (object + motion, or object + glyph). Use about 4–6 colors per icon. Leave 1 px of air inside the 24x24 frame.
- **Set consistency:** use the same outline color, ramp, light direction, and filled area (about 10–13 px tall) for every icon.
- **Telling similar icons apart:** give each icon a different **dominant shape and direction**: circle, crescent, vertical, diagonal down, S-curve. Use a corner glyph only as a last resort (Noita-style).
- **Cooldown:** a dark overlay at about 60–70% opacity, plus desaturation, clearing radially clockwise from 12 o'clock or filling bottom-up. Flash the frame for 1–2 frames when the skill is ready. A number for long cooldowns.

### Gaps
- No Saint11 (Pedro Medeiros) or Slynyrd icon-specific tutorial page was retrieved. Slynyrd's blog index was seen, but no icon post was confirmed. — [Slynyrd Pixelblog](https://www.slynyrd.com/blog)
- No GDC talk on game iconography was retrieved.

## Q3. Original icon concepts for the 5 Runecrypt fire skills (16x16 art inside a 24x24 frame)

### Takeaway
All five are fire, so hue cannot separate them. Give each skill a **unique dominant shape and direction**: Cakram = circle and spin, Sabit = crescent sweeping sideways, Busur = vertical bow with a diagonal arrow, Bintang Runtuh = diagonal fall onto an ellipse, Naga Timur = an S-curve with a head. The frame carries rarity. The art carries the action.

### Cited Findings
- These concepts apply the cited principles above: silhouette-first ([Kodeco](https://www.kodeco.com:443/2888-introduction-to-pixel-art-for-games)), exterior 1-px outline ([Lospec](https://lospec.com/articles/pixel-art-outlines)), shape before color ([Game Developer icon rules](https://gamedeveloper.com/design/icon-design-rules-you-should-know)), hue-shifted ramps ([Gamedev.net](https://gamedev.net/tutorials/visual-arts/color-palettes-r4964/)), and the attention hierarchy for the Epic skill ([Riot](https://www.leagueoflegends.com/en-au/news/dev/clarity-in-league/)).
- The concepts themselves are original proposals, not taken from any game.

### Inferences (proposals)

**Shared system for all five**
- **Plate:** the 24x24 frame's inner area is filled with #1A1420. The frame border is 1 px in the rarity color, with a 1-px #342852 inner bevel.
- **Fire ramp (dark to light):** #E0474C (shadow edge), #FF8A3D (body), #FFCC66 (bright), #FFE296 (core and highlight, 1–3 px only).
  - Risk: #E0474C is also the enemy-eye red. In icons, use it only as the darkest fire edge, never as a solid dot shape.
  - Optional: add one darker ember (for example a deep brown-red) for the outline. Adding it changes the palette, so it is the user's decision.
- **Outline:** exterior only, 1 px. Use #1A1420 where the art meets the plate (this gives a glow-on-dark look). For a selective outline, use #544280 where the plate needs separation.
- **Non-fire materials:** charcoal and wood use #342852/#544280. Bone, metal, and handles use #D9D1BD.
- **Light:** from the top-left. Highlights on the top-left edges.
- **Size:** each icon's art fills about 12–14 px of the 16x16, leaving 1–2 px of air.

**1. Cakram Bara (ember disc thrown like a boomerang)**
- **A. "Spinning disc + return arc."** A 9x9 ring disc at center-left (x 2–10, y 4–12): #FF8A3D rim, a 3x3 hole in #1A1420, and four 1-px #FFE296 notches on the rim at 45° like teeth. A thin #FFCC66 arc (1 px, a 3/4 circle) runs from the disc's right side, curving clockwise around the top back toward the disc and ending in a 2-px arrowhead. This reads as "comes back."
- **B. "Disc with motion smear."** The disc sits on the right (x 7–15). Three horizontal 1-px streaks trail to the left (#FF8A3D, #E0474C, fading). One tooth flares #FFE296. Simpler, but it reads more as "throw" than "return."
- **C. "Two discs, out and back."** A large disc at the upper right and a ghost disc (outline only, #544280) at the lower left, joined by a dotted curved path. It shows the boomerang loop but is busier. Use only if A fails the silhouette test.
- Silhouette: a round shape with a curling tail. No other icon in the set is a ring.

**2. Sabit Bara (180° fire scythe slash that also shatters ice shards)**
- **A. "Crescent sweep + shards."** A wide crescent slash covers the upper two-thirds, from lower left (x1, y10) over the top to the right (x14, y9). It is thick (3 px) at the leading right end and tapers to 1 px at the left tail. The ramp runs from a #FFE296 inner edge through #FFCC66 and #FF8A3D to a #E0474C outer edge. Below the arc's right end, 2–3 tiny broken shards (2x2 diamonds) fly outward in pale bone #D9D1BD with a #544280 edge. These show "breaks ice" without adding a new blue to the fire set.
- **B. "Scythe object."** A charcoal handle (#342852/#544280) runs diagonally from the bottom left. A crescent blade made of flame (#FF8A3D/#FFCC66) curves over the top. A faint 180° 1-px arc (#E0474C) traces the swing. It reads as a weapon more than an action.
- **C. "Half-moon of fire."** A pure 180° fire half-ring (a top semicircle, 2–3 px thick) with a 1-px shard burst at each end. It is the boldest silhouette but could be mistaken for Cakram's arc. Test them side by side.
- Silhouette: a wide, sideways crescent open at the bottom.

**3. Busur Arang (charcoal bow; charge for a Perfect Shot; arrows become embers)**
- **A. "Charged bow."** A vertical bow on the left third (x 2–6, y 1–14), its limbs in charcoal #342852 with #544280 highlight and 1–2 ember cracks in #FF8A3D. The string is pulled back (1 px #D9D1BD). A diagonal arrow points up-right, with its head at (x13, y3) as a glowing ember in #FFE296 and #FFCC66. A 1-px #FFE296 sparkle (a 4-point plus) at the tip marks the Perfect Shot.
- **B. "Ember arrow in flight."** An arrow runs diagonally from the lower left to the upper right. Its shaft is #D9D1BD, its head a 3x3 ember. Its tail breaks into 3 falling sparks. A tiny bow arc sits in the lower-left corner. It shows "arrows become embers" but loses the bow identity.
- **C. "Crosshair-ring charge."** The bow as in A, with a broken 1-px ring around the arrowhead made of 4 short segments in #FFCC66 that reads as "charge complete." This could also become the HUD ready-state.
- Silhouette: a tall vertical D shape plus a diagonal line. It is the only icon with a strong vertical.

**4. Bintang Runtuh (a falling star/meteor marked on the ground, then an impact crater)**
- **A. "Meteor + target ellipse."** A small 4x4 meteor head at the upper right (x 10–13, y 1–4) in a #FFE296 core with a #FFCC66 rim. A tapered tail streaks to the upper right, off the art area (#FF8A3D, then #E0474C). The fall runs diagonally down-left toward a flat ellipse at the bottom (x 2–12, y 12–14), drawn as a dashed 1-px #FFCC66 ring (the ground marker). Empty space between them sells the fall.
- **B. "Impact crater."** A wide crater bowl at the bottom (a #342852/#544280 rim with a #FF8A3D molten center). Three 1-px rays burst upward (#FFE296), and a 4-point star sits above. It shows the result, not the fall, so it reads less as an action.
- **C. "Star with a dropline."** A 5-point star (7x7, #FFCC66/#FFE296) at the top center, a vertical dashed 1-px line in #FF8A3D down to a small X or ring marker at the bottom. Very clean and symbolic. Check it against any "star" relic icons.
- Silhouette: a diagonal from top-right to bottom-left ending in a horizontal ellipse. Keep the ellipse flat (3 px tall) so it does not read as Cakram's disc.

**5. Naga Timur (Epic: summons an eastern fire spirit-dragon that bites)**
- This is the Epic skill, so per the attention hierarchy it should be the most elaborate and brightest. It still needs to fit within the shared system.
- **A. "S-coil dragon, head biting."** A long serpentine body in an S-curve from the lower left to the upper right, 2–3 px thick: #FF8A3D body, #E0474C belly or shadow side, and 1-px #FFCC66 scale dots. The head is at the upper right (about 5x5), with an open jaw facing left or down: two 1-px #D9D1BD fangs, a #FFE296 eye, and a 1-px whisker trailing back in #FFCC66. Flame tufts sit on the spine, and the tail ends in a wisp.
- **B. "Head portrait."** A large dragon head filling about 12x12 in 3/4 view, jaw open in a bite, horns in #D9D1BD, mane flames up and back (#FFCC66 to #FFE296), and an eye in #FFE296. The body is only hinted at by one curl behind. Very readable, but less "spirit summoning."
- **C. "Coil around a seal."** A small rune circle (#544280 1-px ring) at the center with the dragon body coiled around it, the head biting toward the viewer at the top right. Suggests "summon," but is the most detailed. Test it at 1x.
- Epic touch: add 1–2 extra #FFE296 sparkle pixels outside the body and use the Epic rarity frame. Do not add a new hue.
- Silhouette: an S-curve with a big head at one end. It is the only icon with a "creature" shape.

**Set checks before approving**
1. Fill all five in solid black on the 16x16 grid and view them at 1x side by side. Each should name itself: ring, crescent, vertical bow, diagonal fall, S-dragon.
2. Desaturate to grayscale. The core #FFE296 should still be the brightest point, in a different place in each icon.
3. Compare Cakram A and Sabit A/C at 1x. They are the most likely to be confused because both have arcs.
4. Test each icon on the floor pickup (no frame, on the tomb floor) and in the info card (scaled up). The exterior #1A1420 outline must not vanish on the dark floor. Use a 1-px selective outline in #544280, or the pickup glow, there.
5. Cooldown: a #1A1420 overlay at about 65% opacity plus desaturation, with a clockwise radial reveal. Flash the rarity frame #FFE296 for 2 frames when ready.

### Gaps
- No user feedback on *why* the current icons "don't fit" was available. The concepts assume the problems are readability and set consistency. Confirm with the user (too similar, too detailed, wrong palette, or not "fire" enough).
- The concepts have not been drawn or tested at 1x. The silhouette checks above have to be run once they are drawn with the project's Pillow scripts.
