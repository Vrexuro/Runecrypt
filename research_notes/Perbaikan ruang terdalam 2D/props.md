# Large interactive dungeon props in 2D pixel art (furnace, boss chest, sealed gate)

Scope note: ~17 searches/fetches. Sources on specific games (Gungeon, Hades, Moonlighter, etc.) were thin; I found NO primary source describing how any of the 18 candidate games draws a furnace, chest or gate. Cross-game "cues" below are marked as inference or listed as gaps. Principles only, no designs copied.

## 1. What visual cues make furnace / chest / gate read instantly (cross-game)

### Takeaway
Citable sources give general rules (consistent 3/4 projection, simple symmetric silhouettes, open chest taller than closed, colour/material variants signal tier). Game-specific cue claims for the 10+ games could not be sourced; the furnace/chest/gate cue lists are inference.

### Cited Findings
- Pixelblog 21: use the 3/4 top-down projection; all objects must follow the same projection rules, most noticeable on man-made objects. Most objects fit one 16x16 tile; the large treasure chest is the exception, roughly filling 32x32 and acceptable because it is rare and placed alone. Simple symmetrical shapes give visual stability; asymmetry only for points of interest. — [SLYNYRD Pixelblog 21](https://www.slynyrd.com/blog/2019/9/18/pixelblog-21-top-down-objects)
- Chest asset packs commonly ship closed and open pairs; one 16x16 pack has closed at 16x16 and open at 16x32 (open state taller to show lid and contents). Animated sets add a half-open frame (closed frame with lid lifted, open frame with lid slightly lowered). — [OpenGameArt chest search result](https://opengameart.org/content/treasure-chests-32x32-and-16x16), [itch.io pixel art chests](https://t1-assets.itch.io/pixel-art-chests), [itch.io animated chest](https://commander-video.itch.io/animated-chest-pixel-art)
- Chest packs use material and lock variants (gold, silver, wooden, with/without lock) to signal loot tier. Enter the Gungeon chest colour encodes item quality (Brown, Blue, Green, Red, Black, common to rare); one player says colour/shape still did not tell them contents, so colour-only coding can be weak. — [Gungeon wiki Chests](https://enterthegungeon.wiki.gg/wiki/Chests), [Steam discussion](https://steamcommunity.com/app/311690/discussions/0/1681441347876999538)
- Gungeon mimics disguise as scenery/containers (relevant to Runecrypt Mimik: the real chest must stay distinguishable by a subtle tell). — [Gungeon wiki Mimic](https://enterthegungeon.wiki.gg/wiki/Mimic)
- Forge assets in searched packs read as "forge" via a central hearth opening with red/orange/yellow flames inside stone; unlit state convention not documented anywhere I found. — [pixie.haus isometric forge](https://origin.pixie.haus/pixelart/146875/isometric-forge-hearth-glowing-embers-scene)
- Moonlighter: no dynamic lighting, sprites are layered to suggest light (a lit glow overlay on a sprite is a legitimate technique). — [Pocket Tactics interview via search result](https://www.pockettactics.com/moonlighter/2-interview)
- Hades environment artist: scenery should never obscure action or combat readability. — [GameRant Hades art showcase (Reddit quote, secondary)](https://gamerant.com/hades-art-showcase/)

### Inferences
- Furnace cue stack: wide stone mass + one dark mouth/firebox opening + chimney/flue on top + grate/embers + glow. Cold state = same sprite, mouth filled with near-black and grey ash, no warm pixels; lit state = warm ramp inside the mouth plus an emissive overlay (Light2D) so the sprite swap is small.
- Chest cue stack: rectangular box + curved/arched lid + metal bands + lock/clasp. Boss chest should be larger (e.g. 32x24 to 32x32) than normal loot and have a rim/metal highlight that survives darkness.
- Gate cue stack: symmetric arch/lintel + two jambs + sealed door leaf + glowing glyphs at the centre; the glowing runes are the focal point, so everything else stays low-contrast.

### Gaps
- No source found for how Hades, Children of Morta, Moonlighter, Dead Cells, Blasphemous, Hyper Light Drifter, Nuclear Throne, Wizard of Legend, Core Keeper, Stardew, Terraria, Zelda, Soul Knight, Cult of the Lamb, CrossCode, Eastward or Halls of Torment draw furnace/chest/gate props. Needs screenshot study (not done here).
- No source on lit/unlit sprite pair conventions.

## 2. Why props "float" and how to fix

### Takeaway
Floating comes from missing ground contact (shadow), projection mismatch with walls/floor, and sprite/collision baseline mismatch. Fixes: short consistent drop shadow, same projection and palette, baseline alignment.

### Cited Findings
- LPC style guide (via search summary; page itself returned 403 on fetch): props need shadows or they look detached; orthographic rendering, camera ~60 degrees. — [LPC Style Guide](https://lpc.opengameart.org/static/LPC-Style-Guide/build/styleguide.html) (secondary, not verified by direct fetch)
- Use drop shadows for depth and clarity; cast mainly left or right and slightly from the bottom; keep shadows no longer than one tile to avoid overlap and lighting conflicts; put shadow tiles on a separate layer so one set works across environments. — [SLYNYRD Pixelblog 45](https://slynyrd.com/blog/2023/7/21/pixelblog-45-bricks-walls-doors-and-more)
- Pixelblog 21: keep shadows subtle with no long casts; bake into the sprite if it fits inside the frame, else a separate shadow layer. — [SLYNYRD Pixelblog 21](https://www.slynyrd.com/blog/2019/9/18/pixelblog-21-top-down-objects)
- Ground and wall tiles use the same design, contrast creates depth; wall-top tiles are much brighter than wall sides; brick size and colour affect implied perspective. — [Pixelblog 45](https://slynyrd.com/blog/2023/7/21/pixelblog-45-bricks-walls-doors-and-more)
- Props must follow the same projection as the rest; rocks should share hues with surrounding ground or look out of place. — [Pixelblog 21](https://www.slynyrd.com/blog/2019/9/18/pixelblog-21-top-down-objects)
- Light from a consistent top corner; about 3/4 of roof and facade visible; facade shortened to match tilt; clean angles preferred over realism. — [SLYNYRD Pixelblog 3](https://www.slynyrd.com/blog/2018/3/14/pixelblog-3-graphical-projections-1)
- A shadow takes the ramp of the surface it falls on (dark floor hue, not black). — [Pixel Grimoire / GameDev.net search results](https://gamedev.net/tutorials/visual-arts/color-palettes-r4964) (secondary, forum-grade)
- Sprite canvas padding or baked halo can make an object look raised; compute the real visible feet/base line rather than trusting the alpha bounding box; pixel-snapping can also leave a 1 px gap between collider and sprite. — [hey.paris sprite alignment](https://hey.paris/posts/leo-sprite-alignment/), [Godot forum 1px float](https://forum.godotengine.org/t/collisionshape2d-floating-1-pixel-above-the-ground/80545)

### Inferences
- Concrete grounding recipe for Runecrypt: (a) base row overlaps floor by 1-2 px with dark crack/soot pixels; (b) 1-2 px contact shadow in the floor's darkest ramp colour, offset down/right, max 1 tile; (c) rubble/ash/moss pixels breaking the base silhouette; (d) 2-3 floor-tile-coloured pixels of "dirt" climbing the lower faces; (e) lit furnace/gate: warm floor spill as Light2D plus a few warm pixels baked on adjacent floor, never a baked black shadow that fights the light.
- Props "don't belong" most likely when value range is wider than the walls or the outline colour differs. Not directly sourced.

### Gaps
- No tutorial found specifically on "sunk into wall" integration or rim-light spill; recommendations above are inference.

## 3. Collision footprint and y-sorting

### Takeaway
Consistent advice: sort pivot at the sprite base, collider covers only the bottom strip, player pivot at the feet, so the player can overlap and walk behind the top.

### Cited Findings
- Collision polygon over only the bottom ~6 px of tall furniture; player origin at feet; sort origin at the object's base. — [Getly y-sorting post (author-dated oddly; treat cautiously)](https://www.getly.store/store/procedural-pixel-works-mwgcav1z/posts/y-sorting-furniture-in-godot-4-walk-behind-beds-shelves-and-tables-in-top-down-interiors)
- Collision regions should cover only the part that others can collide with, not the whole image. — [gamedev.net thread](https://gamedev.net/forums/topic/620802-walking-in-front-ofbehind-sprites/4915954/)
- If sprite origin is above the wall tile top, depth flips and player draws behind wrongly. — [Godot forum](https://forum.godotengine.org/t/how-to-y-sort-player-with-3-4-view-tilemaplayer/83392)
- Tree example: rectangle collider only on trunk, y-sort origin at trunk base. — [Godot forum](https://forum.godotengine.org/t/y-sorting-difficulties/135043)
- Too many/oversized collision shapes cause the player to snag. — [Godot forum](https://forum.godotengine.org/t/player-sometimes-renders-behind-bushes-trees-even-when-clearly-in-front-collision-issues/141959)
- Alternative: split sprite into base and overhead layers; overhead has no collision. Stardew's method is only forum speculation. — [Reddit r/howdidtheycodeit via search](https://lr.eu.psf.lt/r/howdidtheycodeit/comments/1edcj9b/how_did_they_make_characters_in_stardew_valley)
- Unity: no authoritative Unity-specific source retrieved ([Unity discussion](https://discussions.unity.com/t/2d-tilemap-topdown-game-sorting-order-problem/856665) only appeared in search).

### Inferences
- Unity mapping: Transparency Sort Mode = Custom Axis (0,1,0) in the 2D Renderer, sprite Sort Point = Pivot with pivot at bottom centre; BoxCollider2D covering the lowest ~1/3 of height and ~full width minus 1-2 px for the furnace (about 40x14 for a 48x40 sprite); chest similar; gate: collider only on the two jambs plus a trigger in the doorway.
- Because the room uses ShadowCaster2D, the shadow-caster shape should match the base footprint, not the full sprite.

### Gaps
- Core Keeper, Stardew, Zelda real implementations unconfirmed.

## 4. Stone / brick / iron / wood texture at 16-48 px

### Takeaway
Use a small number of clusters, 1 px grout, planned brick sizes that divide the tile, and wide value separation; avoid pillow shading and orphan pixels.

### Cited Findings
- Brick sizes of 15, 7, 3, 1 px (plus 1 px grout) tile cleanly in 16 px; build outline grout, fill bricks, then add discolouration/damage; light vs dark grout changes feel. Make variants (cracked/discoloured) to reduce fatigue. Bricks are laid broad side down, so side-wall bricks are shorter than top-surface bricks. — [Pixelblog 45](https://slynyrd.com/blog/2023/7/21/pixelblog-45-bricks-walls-doors-and-more)
- Clusters: keep count low, avoid orphan pixels (except deliberate texture/eyes), avoid weak diagonal connections; start with big gestural blobs, paint back to front. — [Saint11 article 2](https://saint11.art/pixel_art_articles/article2/)
- Avoid pillow shading; reduce objects to simple base shapes; avoid 1 px protrusions; fewer colours with more contrast between them. — [Derek Yu pixel art tutorial](https://www.derekyu.com/makegames/pixelart2.html)
- Hue-shifted ramps (about 9 swatches, ~20 degree shift) and wide value range; dark scenes: darkest shades must still separate. Rule of thumb, contested as rigid rule. — [GameDev.net color palettes](https://gamedev.net/tutorials/visual-arts/color-palettes-r4964)

### Inferences
- Suggested rules for Runecrypt (not from a single source): outline selective, in a dark hue-shifted colour not pure black; 4-5 value steps for stone, 3 for iron (dark base, cool highlight edge, single bright specular pixel), 4 for wood (grain as 1 px vertical lines, 2-px knots); visible faces: top plane + front face only (2 faces, side faces only if symmetric and narrow), top lighter than front (consistent with wall-top brighter than side); keep the whole prop within the palette of the walls and add accent colour only at the focal point (fire mouth, rune glyphs, chest lock).

### Gaps
- Could not retrieve Pedro Medeiros/Saint11 material specifically on stone, metal, wood texture, nor AdamCYounis or Lospec texture tutorials; no sourced guidance on iron/wood specifics.

## 5. Studi gambar tungku (dilihat langsung, 16 Des 2026)

Dilihat: Terraria (furnace, hellforge), Core Keeper, Stardew Valley, Graveyard Keeper, Necesse, Don't Starve (fire pit), Coral Island, Sun Haven, Littlewood, UnderMine, LPC Blacksmith (aset, bukan game). Starbound dan Gungeon tidak terbaca.

Pola yang sama (pengamatan sendiri, prinsip saja):
- Mulut MELENGKUNG atau bulat, gelap di dalam, bara di dasar mulut. Kotak dengan lubang persegi terbaca sebagai meja atau peti.
- Batu satuan terlihat di tepi lengkungan; garis luar tidak lurus.
- Alas lebih lebar daripada badan, jadi benda terlihat berat dan menapak.
- Cerobong atau bahu menyempit di atas, jadi tingginya jelas.
- Padam = bentuk sama, mulut gelap dengan abu (Stardew). Menyala = hanya isi mulut dan tepi batu di dekat api yang berubah warna.

Sumber: terraria.wiki.gg/wiki/Furnace, core-keeper.fandom.com/wiki/Furnace, stardewvalleywiki.com/Furnace, graveyardkeeper.fandom.com/wiki/Furnace, necessewiki.com/Forge, dontstarve.wiki.gg/wiki/Campfire, coralisland/sun-haven/littlewood/undermine .fandom.com, opengameart.org/content/lpc-blacksmith.

## 6. Studi gambar peti (dilihat langsung, 16 Des 2026)

Dilihat: Moonlighter, UnderMine, Archvale, Core Keeper, Enter the Gungeon, Terraria, Stardew Valley, Soul Knight, Sun Haven, Children of Morta, Graveyard Keeper, Coral Island (12 game), ditambah aset CC0 OpenGameArt "Treasure chests".

Pola yang sama (pengamatan sendiri, prinsip saja):
- Dua massa jelas: tutup cembung (terang, lebih lebar) dan badan (gelap), dipisah satu garis bayangan.
- Dua pita logam VERTIKAL melintasi tutup dan badan; sudut diberi logam. Peti lama Runecrypt hanya punya garis emas mendatar, jadi terbaca sebagai kotak.
- Gembok di tengah, menimpa garis tutup, titik paling terang.
- Papan kayu terlihat sebagai garis mendatar 1 px, bukan satu warna rata.
- Peti boss atau langka: lebih besar atau logamnya lebih terang, bukan bentuk yang sama sekali baru.
- Terbuka: tutup rebah ke belakang memperlihatkan sisi dalam yang gelap, sprite lebih tinggi.

## 7. Studi gambar gerbang (dilihat langsung, 16 Des 2026)

Dilihat: Enter the Gungeon, Dead Cells, CrossCode, Zelda (A Link Between Worlds, Minish Cap), Hollow Knight, Terraria, Hyper Light Drifter, Death's Door, Cult of the Lamb, Undertale, Crypt of the NecroDancer, Stardew Valley, Shovel Knight (13 seri). Pintu boss Isaac dilihat hanya supaya tidak ditiru (tengkorak bertanduk, merah).

Pola yang sama (pengamatan sendiri, prinsip saja):
- Gerbang menempel atau masuk ke dinding; tidak pernah berdiri sendiri di tengah lantai.
- Tiang dan lengkungan dari balok yang terlihat satu per satu, tepinya tidak lurus.
- Satu lambang besar di tengah daun pintu atau di puncak; sisanya berkontras rendah.
- Ada ambang atau undakan di kaki, jadi terlihat berat dan menapak.
- Dua titik cahaya di kiri kanan mengarahkan mata ke pintu.

Sumber: berkas gambar di fandom.com untuk enterthegungeon, deadcells, crosscode, zelda, hollowknight, terraria, hyperlightdrifter, deaths-door-game, cult-of-the-lamb, undertale, crypt-of-the-necrodancer, stardewvalley, shovelknight.
