# Fallen mentor / corrupted master boss sprite (32-48 px) for Runecrypt

Evidence note: web search and fetch were thin. Many pages 403'd, and no source breaks down a robed-boss sprite at pixel level. Cited findings are real but general. The concrete drawing rules in Inferences are my synthesis (unsourced craft knowledge plus inference), not quotes from sources.

## Q1. How do robed/mentor/mage bosses in 2D games read, and how is corruption shown?

### Takeaway
Sources confirm only a few facts: size and colour contrast against the player (Hollow Knight), darkening/fading as the corruption cue, and hovering with a billowing cape (Magus). No source gave silhouette breakdowns for Soul Master, Blasphemous priests, Hand of the King, Gungeon priests or Cult of the Lamb bishops. Only 5 or 6 games are touched, so the 10-game target was NOT met with sourced material.

### Cited Findings
- Hollow Knight: the player Knight is lit and white, while the Hollow Knight is black with dark blue accents. This draws the eye to the player. It is shown as "faded and black", tied to corruption/death; its towering size dwarfs the player. (A student analysis, so low authority.) — [Mechanics of Magic](http://mechanicsofmagic.com/2023/04/18/visual-design-of-games-hollow-knight/)
- Hollow Knight Soul Master: a fan database describes him as round-bodied, in a ragged cloak, with crimson brooch and circlet ornaments (Japanese-language fan wiki). — [pixiv dic](https://dic.pixiv.net/a/SoulMaster)
- Hollow Knight's dev said colour choice is practical: does it look good and stay distinguishable from other colours. Attacks are often a single start frame plus follow-through, reading through motion not detail. — [80.lv](https://80.lv/articles/breakdown-hollow-knights-art-style)
- Chrono Trigger Magus: he hovers instead of walking, cape billowing in unseen wind. Fans note the sprite cape is dark blue/purple while the illustrated cape is magenta/red. — [Inverse](https://inverse.com/gaming/chrono-trigger-25th-anniversary-magus-best-villain), [USC Scalar](https://scalar.usc.edu/works/chronicles/media/magus-sprites)
- Blasphemous: the developer says the team chose a strict "purist" pixel-art approach with 25-year-old limits; a critic says the bosses feel intimidating despite 2D pixel art through animation. — [Hollywood Reporter](https://www.hollywoodreporter.com/heat-vision/blasphemous-designer-purist-approach-games-pixel-art-style-1238370)
- Dead Cells: animations are mostly 3D prerendered with a pixel-art shader, with some hand made. (A pipeline fact, not a silhouette rule.) — [80.lv](https://80.lv/articles/case-study-dead-cells-character-art-pipeline)
- Cult of the Lamb: the four bishops were designed by the creative director; the art director made the mini-boss versions; the bishops were inspired by metal music. (No silhouette analysis found.) — [DreadXP](https://www.dreadxp.com/?p=27832)
- Enter the Gungeon: the High Priest sprite is the engine's default boss placeholder art, reused by the unused Boss Template. (Trivia only.) — [Gungeon wiki](https://enterthegungeon.wiki.gg/wiki/Low_Priest)
- Hyper Light Drifter started as a full-HD illustrated style and moved to a small resolution and limited canvas because a solo developer could not sustain the detail. — [Wikipedia](https://en.wikipedia.com/wiki/Hyper_Light_Drifter)

### Inferences
- The pattern across these (with the caveat that the sources are thin) is a large, simple silhouette made of one dominant shape (cloak or hood), dark body with a few bright accents, and corruption shown as darkening, torn cloth and glowing ornaments. Inference.
- Hovering/billowing (Magus) and a dark-body-with-small-bright-accent scheme (Hollow Knight) fit Runecrypt: a floating robed keeper avoids needing leg animation.
- Because Runecrypt is a light-swallowing crypt, corruption can be shown as the master being the darkest object on screen (a light-absorbing void in the hood) with the only light being his eyes and the lantern. Inference.

### Gaps
- No sourced breakdowns for Soul Master, Pale King, Hand of the King, Collector, Gungeon High Priest, Wizard of Legend, Children of Morta, Moonlighter, Salt and Sanctuary, SotN/Aria, Death's Gambit, Katana Zero, Owlboy, Eastward, FFVI, Halls of Torment, or Undertale. Searches returned wikis or nothing relevant.
- Dev interviews on corruption visuals (Hollow Knight infection orange glow, Blasphemous) were not retrievable.

## Q2. Pixel-art rules at 32-64 px (folds, hoods, faces, outline, value grouping)

### Takeaway
Sourced guidance is generic: single-pixel clean outlines, selective outlining (lighter colour where light hits, drop outline at empty space), a fixed light direction with darker bottoms/backs, a squint test for value clusters, and treating cloth as independent segments. No page gave face-at-4-pixel rules or hood-shading steps.

### Cited Findings
- Derek Yu: clean outlines to a single-pixel thickness; pure black outline gives a cartoony, harsh segmentation; selective outlining uses lighter tones where light hits and drops the outline at empty space; internal detail uses darker shades instead of black. — [Derek Yu](https://www.derekyu.com/makegames/pixelart.html)
- Derek Yu: assume a light source and darken the bottom and back; if you squint, a few large clusters of light and dark should emerge; flip the art horizontally to expose proportion problems and desaturate to check shading still reads; use dithering sparingly. — [Derek Yu](https://www.derekyu.com/makegames/pixelart.html)
- Derek Yu: constrain the palette (16 or 32 colours common). — [Derek Yu](https://www.derekyu.com/makegames/pixelart.html)
- Cloth moves in segments with their own start/stop timing, in sequence "like dominoes", so identify independent cloth sections; a robe's lower part should hang straight down (forum, anecdotal). — [PixelJoint thread](https://pixeljoint.com/forum/printer_friendly_posts.asp?TID=19705)
- Setting the light first ("a sun in front, high") then placing shadow under the chin and where light reaches least; bounce light means away-facing surfaces need not be pure black. — [itch.io tutorial](https://itch.io/t/2487721/pixel-tutorial-how-i-shade-my-characters)
- A sprite guide suggests a shadow right above the eyes and darker tones in small areas near the face; at tiny scale there is just space for a pair of eyes. — [Tuts+ Kandi Runner](https://design.tutsplus.com/tutorials/kandi-runner-create-a-pixel-art-sprite-from-scratch--cms-21705)
- Saint11's tutorial page lists GIFs titled Silhouette, Fabric, Outlines, Shading, Portrait, AttackSheet, Squash, but the fetch returned no text of tips. — [Saint11](https://saint11.art/blog/pixel-art-tutorials/)

### Inferences
Concrete rules for the 32-48 px Keeper (my synthesis, not sourced as stated):
- **Silhouette:** one big triangle-to-bell robe, wider at the hem (about 70 percent of height is robe), a hood peak that breaks the top edge, one asymmetric element (staff on one side, hanging lantern on the other). Pass the filled-black test before any shading. Match the 16 px player's cone-and-hood language so he reads as the same order, only bigger.
- **Proportions:** player is about 16 px, so the master at 40-48 px is about 3x. Keep a stylised head-to-body of roughly 1:3 (hood 12-14 px of 44 px), not realistic 1:7, so the hood stays readable. Use the player's exact hood shape scaled and then broken (tattered, elongated).
- **Face:** no skin-colour blob. Reuse the player's black face opening, with two eyes of 2x1 or 2x2 px. Corrupted: eyes change colour (the entity's red or white) and the void is bigger. Human (cutscene): same hood shape, face opening shows a 6-8 px face with beard in a lighter tone, eyes yellow like the player's (shared motif).
- **Outline:** 1 px dark outline matching the player. Selective outline: replace outline with a darker palette tone on the shadow side, and a lighter rim (one light-colour column) on the lit side or toward the player's flame, so he separates from the dark crypt.
- **Value grouping:** three robe values plus one accent (four total), shadow folds as 2-3 vertical wedges starting at the belt and fanning to the hem, not many wiggles. Fold lines in the same direction as hem sway.
- **Palette relation:** reuse the player's dark purple ramp (same hue family), but shift the Keeper darker and more desaturated, plus one corruption hue (red or void-white) and gold on the staff/lantern. The same ramp implies the same order.
- **Corrupt vs human:** keep the identical silhouette skeleton (hood, staff, belt), swap: eyes, hood interior, tattering at the hem, and add a few absorbed-boss trophies (bone fragments, lantern pole) as small colour clusters.
- **Frames:** idle 4 (hover bob plus hem sway, 1 px shifts), attack 3 to 4 (windup 1-2 held, strike 1, recover 1), death 4 to 6 (flash, hood collapse, robe sinks, light release), cutscene human idle 2. Drawing the windup as a held pose with a distinct silhouette change follows Hollow Knight's single-frame-start-plus-follow-through approach cited above.

### Gaps
- No source on face rendering at 4-6 px, hood interior shading, beard rendering, or frame counts for large pixel bosses. Slynyrd, Lospec, AdamCYounis and Saint11 text were not retrievable.

## Q3. How games visually link mentor to student

### Takeaway
Sources are only general trope/design pages; no game-specific pixel-art breakdown. The linking tools they name are a shared motif, shared or inverted palette, and shape language.

### Cited Findings
- Mirror characters share traits and skills and often a mentor; a villain can be a warped mirror of the hero. — [TV Tropes](https://TVTropes.org/pmwiki/pmwiki.php/Main/MirrorCharacter), [No Film School](https://nofilmschool.com/dark-reflection-trope-hero-villain)
- Asura and his mentor Augus both wear knight armour in their decisive fight, strengthening the parallel; Elsa and Hans share a habit of gloves. — [TV Tropes](https://tvtropes.org/pmwiki/pmwiki.php/Main/DualityMotif)
- Colour motifs let audiences tell characters apart at a glance; villains are often angular with violet/black/red palettes; Dragon Ball's Black is a near-copy of Goku differing mainly in colour. — [TV Tropes](https://tvtropes.org:443/pmwiki/pmwiki.php/Main/ColorCodedCharacters), [TV Tropes](https://tvtropes.org/pmwiki/pmwiki.php/Main/EvilIsAngular)
- Hollow Knight contrasts the lit white player against a black, faded giant with blue accents. — [Mechanics of Magic](http://mechanicsofmagic.com/2023/04/18/visual-design-of-games-hollow-knight/)

### Inferences
- Best fit for Runecrypt: same hood shape, same purple ramp, same yellow eyes (human version) and a flame/lantern in hand. Corruption then reads as a mutation of the player's own design: yellow eyes turn red or white, flame becomes the void-lantern, and hood stays. The student sees "what I will become". Inference.
- Add one emblem (a rune on the hem or belt) on both sprites for the cutscene link.

### Gaps
- No pixel-art game case study of a mentor-student visual link found (Magus/Frog and similar were not covered).

## Studi gambar sosok guru (dilihat langsung, 16 Des 2026)

28 gambar dari 17 seri: Hollow Knight, Blasphemous, Final Fantasy IV dan VI, Enter the Gungeon, Dead Cells, Undertale, Deltarune, Hyper Light Drifter, Terraria, Cult of the Lamb, Crypt of the NecroDancer, Zelda, Octopath Traveler, Sea of Stars, Shovel Knight, Salt and Sanctuary, Stardew Valley. Sumber: berkas gambar di wiki fandom.com masing-masing.

Pola (pengamatan sendiri, prinsip saja):
- Orang tua bijak terbaca dari satu massa terang: janggut dan alis putih (Strago, Tellah, Moraine, NecroDancer, kakek Zelda).
- Siluet tidak simetris karena satu benda khas (tongkat Hierophant, tongkat Tellah, rantai High Priest).
- Pakaian berlapis: jubah luar, baju dalam, sabuk; lengan dan tangan terlihat.
- Garis luar gelap 1 px; tiga sampai empat tingkat terang per kain.
- Sosok bertudung yang jahat menyembunyikan wajah dan menyisakan satu atau dua aksen terang.

Penerapan: tudung, warna ungu, mata kuning, dan percik tangan sang mage; ciri guru = janggut dan tongkat berlentera. Versi dirasuki menyimpan keduanya, ditambah tengkorak (Ossuarium), lentera dingin (Pemungut), asap (Pemadam), dan sisa bara di dada.
