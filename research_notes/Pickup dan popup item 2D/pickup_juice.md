# Pickup juice in 2D games: collect effects for health, currency, skills and relics

Scope note: research was limited to ~18 web calls. Several primary sources were blocked (GameSpot 403, Vampire Survivors fandom 402, DK Liao devlog 404), and wikis rarely describe feedback frame by frame. Claims marked **UNVERIFIED (memory)** come from the researcher's general knowledge of the games and were NOT confirmed by a fetched source in this session; treat them as leads to check by watching gameplay footage. No assets were downloaded.

## What happens on collect, per game (10+ 2D games)

### Takeaway
Across the genre, the common pattern is: small pickups get a magnet pull, a short pop/sparkle, a bright short SFX (often pitch-rising on chains) and a HUD counter tick, with no screen shake; important items get a pause in play (hold-up pose, freeze, or modal card), an item-name banner with flavor text, and a distinct jingle. Only a few of these specifics are documented in citable sources; most per-game detail below is memory-based and labeled.

### Cited Findings

**Celeste (strawberries)**
- A touched strawberry is not banked immediately: the player must wait briefly on a solid, still platform for it to collect; players can keep dashing or bunny-hopping to delay collection and build a chain — [Celeste Wiki via search snippet](https://celestegame.fandom.com/wiki/Celeste)
- Each strawberry gives a score of 1000; the on-screen score sprite escalates along a chain (1000, 2000, 3000, 4000, 5000) and the sixth becomes "1UP", which unlocks an achievement — [Celeste Wiki (Achievements)](https://celestegame.fandom.com/wiki/Achievements?oldid=3788); tally wording from [TrueAchievements 1UP comment](https://www.trueachievements.com/a246714/1up-achievement). Note: the two sources describe the tally slightly differently.
- Matt (Maddy) Thorson posted a thread of ~10 Celeste "game-feel things" (e.g. coyote time) — [GameSpot](https://www.gamespot.com/articles/celeste-dev-explains-how-they-made-their-game-feel/1100-6474775/) (page returned 403; content known only from the search snippet).
- UNVERIFIED (memory): a touched berry trails behind Madeline with a soft bob; on bank it pops with a small burst and the floating score text rises and fades; the collect jingle pitch steps up with chain length. Crystal Hearts get a much bigger ceremony (gameplay stops, heart is held, large burst and a dedicated sting/screen). Celeste's publicly released Player.cs uses short freeze frames (around 0.05 s) on dash, a reference for "hit-stop" scale in a pickup context.

**The Binding of Isaac (Rebirth line)**
- Official changelog for Afterbirth †: "Adjusted pickup animation so items no longer obstruct Isaac's face" — confirms the item-hold pickup animation exists and was tuned for readability — [Isaac wiki, Afterbirth † changes](https://bindingofisaacrebirth.wiki.gg/wiki/The_Binding_of_Isaac:_Afterbirth_%E2%80%A0/Changes)
- A Steam mod changelog notes fixing item "stuttering over your head on pickup" — overhead hold confirmed as the pickup pose — [Steam Workshop changelog](https://steamcommunity.com/sharedfiles/filedetails/changelog/2570913695?l=danish)
- Pickups (hearts, coins, keys, bombs) are "minor items"; most come from room-clear rewards — [Isaac wiki: Pickups](https://bindingofisaacrebirth.wiki.gg/wiki/Pickups)
- UNVERIFIED (memory): when a passive/active item is taken, Isaac raises it overhead with both hands for roughly a second, a banner "streak" shows the item name plus a one-line tagline, and a short choir/jingle plays; small pickups (hearts, coins) just vanish with a short SFX and HUD count change. Red hearts cannot be picked up at full red health (they stay on the floor), which is itself a feedback rule.

**Enter the Gungeon**
- Every item has a short flavor "Quote" stored with its name, type and quality — [EtG wiki: Item](https://enterthegungeon.wiki.gg/wiki/Item); e.g. Shotgrub's quote "No Worries" — [TV Tropes](https://www.tvtropes.org/pmwiki/pmwiki.php/ShoutOut/EnterTheGungeon)
- Items have quality tiers (D to S) — [EtG wiki: Quality](https://enterthegungeon.wiki.gg/wiki/Quality)
- UNVERIFIED (memory): on picking up a gun/item, a notification box slides in showing icon, name and the quote, without pausing play; chest color telegraphs quality before opening; shell-casing currency is magnet-pulled to the player with a clink.

**Sonic (classic, incl. Sonic Mania lineage)**
- The ring sound uses stereo effects; an emulator developer explains that on mono output "you sometime got one of two sound[s]" — supports the well-known left/right alternation of the ring chime — [Genesis Plus GX issue #281](https://bitbucket.org/eke/genesis-plus-gx/issues/281/sonic-2-ring-sounds)
- UNVERIFIED (memory): each ring becomes a 3-4 frame sparkle on touch; no pause or shake; rings are high-frequency currency, so the effect is tiny and the sound carries it. Getting hit scatters rings that blink and despawn (loss is juiced more than gain).

**Vampire Survivors**
- Gems are pulled to the player once inside the Magnet radius; Attractorb widens it greatly — [VS wiki (snippet)](https://vampire-survivors.fandom.com/wiki/Experience_Gem), [Altema](https://altema.jp/vampiresurvivors/attractorb)
- Blue gems up to 2 XP, green up to 9 XP, red beyond; when too many gems are on the floor, new XP accumulates into a single red gem — [VS wiki (snippet)](https://vampire-survivors.fandom.com/wiki/Experience_Gem)
- A player found the gem pickup sound "a bit too loud and annoying" — evidence that high-frequency pickup SFX must be quiet/short — [itch.io thread](https://itch.io/post/1903845)
- UNVERIFIED (memory): gems do a small "back-off then rush" arc toward the player; treasure chests trigger a modal slot-machine style opening with a coin fountain, rising music and escalating sparkle, scaled by how many items it gives (1/3/5) — the clearest example of escalating ceremony in the list.

**Hollow Knight**
- No citable description of Geo or charm pickup feedback was found; a student sound-design write-up recreated a "Geo Collect FX rack", grouping Geo collect with player-triggered SFX — [blog](https://janaanahmed.blogspot.com/2025/07/sonic-design-final-project-game-audio.html); Team Cherry discuss audio generally — [Team Cherry blog](https://www.teamcherry.com.au/blog/composers-sound-designers-hollow-knights-getting-aural)
- UNVERIFIED (memory): Geo spills from enemies with physics bounce, collected on touch with a bright clink, and the HUD Geo counter ticks up with a separate "+N" tally that merges into the total. Major pickups (charms, abilities) stop play: the Knight kneels/holds, the screen darkens, the item icon and name appear with a fanfare, and abilities get a full-screen illustrated prompt.

**Dead Cells**
- UNVERIFIED (memory): gold and cells drop and auto-fly to the player after a beat; Scrolls of Power show a stat-choice popup; blueprints drop with a glow/light beam; weapon pickups show a stat card when standing near, then swap on button press. Common pickups never pause play.

**Nuclear Throne (Vlambeer)**
- Nijman's talk uses Nuclear Throne examples; for the pistol: play sound, kick the camera ~6 px back from aim, "add 4 to the screenshake" — [Game Developer: Vlambeer advice](https://gamedeveloper.com/design/vlambeer-co-founder-shares-advice-on-building-better-action-games) and [DEV summary](https://dev.to/dat_one_dev/the-art-of-screen-shake-33bi) (via search snippets)
- UNVERIFIED (memory): rads (green XP) magnet to the player; ammo/health pickups show floating text ("+X BULLETS", "MAX") and blink before despawning; level-up is deferred to the safe moment between levels.

**Spelunky 2**
- UNVERIFIED (memory): gold nuggets/gems pop with a small sparkle and a "+$" value tally beside the HUD money counter that sums then merges; important items show the item name briefly.

**Shovel Knight**
- UNVERIFIED (memory): gems of several colors/values burst out and bounce, collected on touch with a pitched chime; the gold counter ticks; relic chests stop play for a short presentation with name and description.

**Soul Knight**
- UNVERIFIED (memory): coins and blue energy orbs magnet to the player automatically; weapons on the floor show a name label tinted by rarity when nearby and need an explicit pickup button.

**Hyper Light Drifter, Downwell, Ori (2D presentation), Brotato**
- UNVERIFIED (memory): HLD gearbits are collected with a flash and a 4-piece completion meter; Downwell gems feed a "gem high" state when collected fast (chain reward); Ori's spirit-light orbs stream into Ori; Brotato auto-collects remaining materials at end of wave, flying to the player.

### Inferences
- Pickups separate into two families: **pull-in, non-blocking** (currency, XP, health, ammo) and **stop-and-present** (items, relics, abilities). Isaac, Hollow Knight and Shovel Knight (memory) all present important items by pausing; Gungeon (memory) presents without pausing via a corner notification. For a 6-8 minute expo run, a short pose plus banner (Isaac-style, ~1 s) fits better than a modal screen.
- For Runecrypt's **small heart**: magnet pull within a short radius, scale punch (pop to ~1.3-1.6x then ease back), small warm particle burst matching the player's light color, HUD heart pulse, short soft SFX; no shake, no hit-stop. If the player is at full HP, follow Isaac's rule (leave it on the floor) with a visual cue so it does not read as a bug.
- For a **skill pickup** (mid-tier): brief time-scale dip or 2-4 frame freeze, light flare that briefly widens the player's light radius (ties pickup to the game's light mechanic), name banner with a one-line effect description.
- For a **relic** (top-tier): Isaac-style hold-overhead pose (~1 s), room light swell, rising jingle, name + flavor-quote banner (Gungeon-style quote), then the relic icon flies to the HUD relic row.

### Gaps
- No frame-accurate source for any game's collect animation was found; all per-game durations are unknown. Verifying requires frame-stepping gameplay footage.
- Matt Thorson's Celeste game-feel thread could not be read (403).
- Vampire Survivors gem pitch behavior and chest timing not confirmed.

## Small common pickups vs rare/important ones (escalating ceremony), and durations

### Takeaway
Ceremony scales with rarity: small pickups resolve in a fraction of a second with no interruption, chains are rewarded by escalating pitch/score, and rare items interrupt play for roughly a second or more with pose, banner and jingle. Almost no game publishes exact ms values.

### Cited Findings
- Celeste escalates the score popup per chained strawberry up to a 1UP on the sixth — [Celeste Wiki](https://celestegame.fandom.com/wiki/Achievements?oldid=3788)
- Raising the pitch on consecutive pickups is "the same technique used in the Mario games"; the author kept it subtle and suggests reserving it for harder challenges — [Teh Lemon, "Platformer Game Collectibles" (2016)](https://teh-lemon.github.io/articles/2010/cpg-drops)
- Same source: drops hop straight up, freeze about one second, then fly to the player with drag so they curve and leave a particle trail; contact plays a shattering-glass-like particle burst; only activates with line of sight — [Teh Lemon](https://teh-lemon.github.io/articles/2010/cpg-drops)
- Randomize pitch, volume and clip length; cull clips that play too close together; a sparkly sound replaced foley that became obnoxious when repeated — [Teh Lemon](https://teh-lemon.github.io/articles/2010/cpg-drops)
- Community feedback: one player disliked how high the rising pitch went — [itch.io comment](https://itch.io/post/2515770) (via search snippet)
- A tutorial "pop on pickup" sets the icon scale to 1.6 and eases back toward 1 — [Coddy: pop on pickup](https://coddy.tech/learn/pygame/sound_and_game_feel/pop_on_pickup)
- Vampire Survivors merges excess gems into one red gem (caps on-screen pickup count) — [VS wiki (snippet)](https://vampire-survivors.fandom.com/wiki/Experience_Gem)

### Inferences
- Suggested starting timings for Runecrypt (design assumptions, not sourced): small pickup pop 80-150 ms, sparkle particles 200-400 ms, HUD pulse ~150 ms; skill pickup freeze 50-80 ms + banner 1.2-1.5 s; relic hold pose 800-1200 ms + banner 2 s. Celeste's ~0.05 s dash freeze (memory) is a sane lower bound for "felt but not noticed" hit-stop.
- Pitch chains need a cap and a reset window (e.g. reset after ~0.5-1 s without a pickup), otherwise they become shrill (itch.io complaint).
- Because Runecrypt is a dark tomb, a "light swell" (temporary Light2D intensity/radius bump on the player) is a cheap, on-theme way to scale ceremony per tier.

### Gaps
- No published ms durations for Isaac's item hold, Hollow Knight's item presentation, or Vampire Survivors chest animation were found.

## General game-feel principles (talks and articles)

### Takeaway
"Juice" means maximum feedback for minimum input, added on top of mechanics that already work, built from many small layered tweaks (tweening/easing, particles, sound, brief holds, camera); critics warn it can reduce readability and immersion, so it must stay subordinate to clarity.

### Cited Findings
- "Juice It or Lose It" — Martin Jonasson and Petri Purho, GDC Europe 2012 Independent Games Summit; they take a plain game and "crank it up to eleven" live, and source code was provided — [GDC Vault](https://gdcvault.com/play/1016487/Juice-It-or-Lose); Jonasson's definition: juice is usually auditory or visual but "it's about maximum output for minimum input" (quoted in search results; original attribution page not fetched).
- Counterpoint: Folmer Kelly's "Don't Juice It or Lose It" (GDC Europe 2014) argued excessive juice can cost immersion — [Game Developer](https://gamedeveloper.com/design/video-indies-resist-the-urge-to-juice-it-or-lose-it-); [GDC Vault](https://gdcvault.com/play/1020861/Don-t-Juice-It-or)
- "The Art of Screenshake" (Jan Willem Nijman, Vlambeer, 2013) starts from a dull shooter and adds ~30 small tweaks: animation, lower time-to-kill, fire rate, bigger/faster bullets, muzzle flash, accuracy variation, impact/hit reactions, enemy knockback, permanence (bodies/debris stay), camera lerp, screenshake, player knockback, hit pause, recoil, random explosions — [DK Liao recreation listing (search snippet)](https://dkliao.itch.io/the-art-of-screenshake-recreation/devlog); [Game Developer](https://gamedeveloper.com/design/vlambeer-co-founder-shares-advice-on-building-better-action-games)
- Nathan Lovato, "Squeezing more juice out of your game design!" (Game Developer, 2015): juice should reinforce core mechanics; linear motion looks mechanical, use easing; appearing UI should ease out; sparkles/stars on collisions signal impact; a brief "hold" of a few frames emphasizes hits; gameplay sounds should be louder and compressed relative to ambience — [Game Developer](https://gamedeveloper.com/design/squeezing-more-juice-out-of-your-game-design-)
- Pickups are undervalued and work as "sensory confirmation systems" — [Hongmoe, "Found, Not Earned"](https://gamedesign.hongmoe.com/?p=138) (search snippet only)
- UNVERIFIED (memory): Steve Swink's *Game Feel* (2008) frames feel as real-time control + simulated space + polish, where polish is effects that add impression without changing simulation; pickup juice belongs to "polish".

### Inferences
- Runecrypt's existing feedback system (particles, screen shake, hit-stop, flash, SFX) already covers the toolset; pickups mainly need tier presets, not new systems. Keep screen shake off for all pickups except possibly a relic reveal (tiny, ≤ 0.1 s) to keep combat shake meaningful.
- Readability under expo lighting (bright room) favors bright banners and light swells over subtle particle detail.
- Data-driven fit: a per-pickup "feedback tier" field (small / skill / relic) on the pickup data asset keeps new relics from needing code changes, consistent with the project's architecture rule.

### Gaps
- No transcript of "Juice It or Lose It" or "Art of Screenshake" was fetched; the Breakout-clone demo detail and exact tweak list order come from secondary sources.
- Swink's book was not consulted directly.
