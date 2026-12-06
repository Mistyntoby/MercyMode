# MercyMode in-game test checklist

A run-through for checking a build in game. Each step says what to do and what you should see. Tick the box when it
matches; if it doesn't, note the step number and grab a screenshot.

The headless lab (`tools/lab`) already covers battle rules. This list is for what the lab can't see: drawing, sound,
feel and multiplayer clients.

## 0. Setup

- [ ] **0.1 Build and load.** Close tModLoader, run `dotnet build -c Release` in the mod folder, start tModLoader,
  open **Workshop > Manage Mods** and make sure **Mercy Mode** is enabled (reload mods if it asks).
  *Expect:* Mercy Mode is listed as enabled with the heart icon, version matches `build.txt`.
- [ ] **0.2 Use a throwaway world/character.** Some commands below delete items (`clearinv`) or spawn bosses. Use the
  lab save folder or a junk world.
- [ ] **0.3 Check the config.** Settings > Mod Configuration > **Mercy Mode**. Defaults should be: turn-based battles
  ON, regular enemy battles ON, Event Battles ON, Boss Battle Music ON.

### There is no single "toggle key"

The mod has no on/off hotkey. Battles are switched with config options:

| Config option | What it controls |
| --- | --- |
| Deltarune-style turn-based boss battles | Master switch. Off = no battles at all (bosses, enemies, duels). |
| Battles with regular enemies too | Off = only bosses start battles. |
| Event Battles | Off = no battles with invasion/moon/eclipse enemies while the event runs. |

Keybinds (Settings > Controls, all rebindable):

| Key | Bind name | Use |
| --- | --- | --- |
| Arrow keys | Battle: Up/Down/Left/Right | Menus; move the SOUL |
| Z | Battle: Confirm / Shoot | Confirm, FIGHT timing, yellow SOUL shots |
| X | Battle: Back / Move Slower | Back; hold to move the SOUL slower |
| B | Battle: Show / Hide Buffs | Buff drawer in a battle |
| J | Join Battle | Join a nearby multiplayer battle or accept a duel |
| Esc | (vanilla) | Pause menu |

## 1. Config switches

- [ ] **1.1 Master switch off.** Turn off *Deltarune-style turn-based boss battles*, then type `/mmbattle eye`.
  *Expect:* the Eye spawns but no battle screen opens; it fights you normally. Turn it back on and `/mmbattle clear`.
- [ ] **1.2 Enemy battles off.** Turn off *Battles with regular enemies too*, walk into a slime.
  *Expect:* normal Terraria contact damage, no battle. `/mmbattle eye` still opens a battle. Turn it back on.
- [ ] **1.3 Rebind survives.** Rebind Battle: Confirm to another key, restart the game.
  *Expect:* the new key is kept. Clear a binding to nothing and restart: it comes back as its default.

## 2. Starting a battle

- [ ] **2.1 Start by touch.** `/mmbattle spawn`, then walk into the Eye.
  *Expect:* the world freezes, battle-start sound, the hero glides into the battle screen, the panel slides up with
  FIGHT / ACT / ITEM / SPARE / DEFEND, the Eye's track plays (or Rude Buster if Boss Battle Music is off).
- [ ] **2.2 First strike.** `/mmbattle end`, wait 3 s, `/mmbattle spawn`, then hit the Eye with a weapon.
  *Expect:* the intro swing lands as a hit with a damage number and "* You struck first!" before the menu.
- [ ] **2.3 One-hit kill skips the battle.** Get a strong weapon (`/mmbattle loadout endgame`) and hit a lone slime.
  *Expect:* the slime just dies in the world, no battle screen.
- [ ] **2.4 Squads.** `/mmbattle group 3 zombie`.
  *Expect:* three zombies in formation; FIGHT/ACT/SPARE ask which one; each row shows its HP and MERCY.
- [ ] **2.5 Event army.** `/mmbattle group goblin peon, goblin archer, goblin sorcerer`.
  *Expect:* goblin-specific CHECK/ACT text. Spare one: the others gain MERCY ("the war isn't worth it").
- [ ] **2.6 Boulder.** `/mmbattle boulder` (also try `bouncy`, `crystal`, `moon`, `cactus`).
  *Expect:* the boulder rolls into you and becomes a battle.
- [ ] **2.7 Cooldown.** Right after a battle ends, touch another enemy.
  *Expect:* no new battle for about 2.5 s, then battles start again.
- [ ] **2.8 World is safe during a battle.** In a battle, check nothing outside moves or hurts you.
  *Expect:* NPCs and projectiles frozen, no world damage, chat still opens with Enter (and battle keys stop while
  it's open).

## 3. Player turn (use the Eye: `/mmbattle eye`, plus `/mmbattle kit` first)

- [ ] **3.1 Menu.** Left/Right moves between the five buttons with a tick sound; Z selects, X backs out.
- [ ] **3.2 FIGHT.** FIGHT > pick a weapon > Eye > press Z as the bolt crosses the line.
  *Expect:* damage number on the Eye, slash/shot animation, TP goes up. A dead-centre press shows a yellow burst
  (crit). Not pressing at all = MISS.
- [ ] **3.3 FIGHT costs.** Pick the bow/gun/wand/shurikens from the kit.
  *Expect:* ammo, mana or throwables are used per bolt. A weapon with no ammo or mana is greyed out.
- [ ] **3.4 ACT on a boss.** ACT > Eye > Check, then Stare back, Offer eye drops, Talk about the sunrise.
  *Expect:* Check shows AT/DF and flavor text. Each other ACT gives half its listed MERCY (Stare back: +15), and a
  repeat gives less (2nd time 1/2, 3rd 1/3...). Getting a boss to 100% should take around 14 ACT turns.
- [ ] **3.4b ACT on an enemy.** `/mmbattle end`, `/mmbattle npc blue slime`, use two different ACTs.
  *Expect:* MERCY popup and sound each time (+60, then +50); repeating the same ACT gives half as much.
- [ ] **3.5 Heal Prayer.** `/mmbattle tp 50`, `/mmbattle hp 50`, then ACT > Heal Prayer.
  *Expect:* costs 32% TP, heals with green stars and a number. With under 32% TP it's greyed out and won't cast.
- [ ] **3.6 ITEM.** ITEM > a healing potion.
  *Expect:* potion is consumed, heal number, "HP was maxed out" if full. Potion sickness shows in turns and blocks
  another potion until it runs out.
- [ ] **3.7 Buff drawer.** Press B (or click the tab).
  *Expect:* the drawer slides out with your buffs, debuffs first; B again hides it.
- [ ] **3.8 Campfire heal.** Place a campfire next to you, start a battle with HP below max.
  *Expect:* each player turn says "* The campfire's warmth restored N HP." (Heart Lantern works too.)
- [ ] **3.9 DEFEND.** Pick DEFEND, then take a hit.
  *Expect:* TP goes up about 16%, the hit does about 2/3 damage.
- [ ] **3.10 SPARE an enemy.** `/mmbattle npc zombie`, `/mmbattle mercy 100`, then SPARE.
  *Expect:* SPARE glows, the enemy fades out with stars, it counts like a kill. Below 100%: "name wasn't YELLOW".
- [ ] **3.10b SPARE a boss.** `/mmbattle eye`, `/mmbattle mercy 60`, SPARE.
  *Expect:* "tried to spare... But it won't back down." Then FIGHT it once: MERCY drops to 30 (once per turn, however
  many bolts hit). Then `/mmbattle mercy 100`, SPARE: the Eye is spared, boss loot drops, it counts as defeated.
- [ ] **3.11 Win by FIGHT.** `/mmbattle bosshp 1`, then FIGHT.
  *Expect:* death animation, YOU WON!, loot drops, continues by itself after 5 s.

## 4. Enemy turn

- [ ] **4.1 Dodging.** Arrow keys move the red SOUL; holding X makes it slower; it can't leave the box.
- [ ] **4.2 Getting hit.** Touch a bullet.
  *Expect:* hurt sound, HP drops (your real Terraria HP), SOUL blinks and can't be hit again for about 1.3 s.
- [ ] **4.3 Grazing.** Brush past bullets without touching.
  *Expect:* graze sound and sparkle, TP rises, the turn ends a little sooner.
- [ ] **4.4 Death.** `/mmbattle hp 1`, then take a hit.
  *Expect:* black screen, SOUL alone, cracks, shatters into shards, then normal Terraria death. The boss resumes.
- [ ] **4.5 Desperation.** `/mmbattle bosshp` to under 30% of max, end your turn.
  *Expect:* "is fighting with everything it has left!" and a doubled attack, once per battle.
- [ ] **4.6 Pick an attack.** `/mmbattle turn N` before ending your turn to try a specific attack.

### SOUL modes

- [ ] **4.7 Blue (gravity).** `/mmbattle npc king slime`, play until a slam turn.
  *Expect:* SOUL turns blue and falls; Up jumps (hold for higher). Skeletron: gravity can point sideways and the
  sprite turns with it; platforms can be stood on.
- [ ] **4.8 Green (shield).** `/mmbattle npc queen bee`, wait for a stinger turn.
  *Expect:* SOUL pinned in the middle, arrows turn the shield, blocked bullets break and give TP.
- [ ] **4.9 Purple (strings).** `/mmbattle npc brain of cthulhu`.
  *Expect:* three strings stretch out; Up/Down hop between them, Left/Right slide; strings wobble when landed on.
- [ ] **4.10 Yellow (shooting).** `/mmbattle npc retinazer` (the Twins).
  *Expect:* Z fires shots up the box (3 max). Hold Z, sparks spiral in, release for a big shot that breaks tougher
  bullets.
- [ ] **4.11 Honey.** Queen Bee honey turn: SOUL slows down while in honey.

## 5. Talking enemies

- [ ] **5.1** `/mmbattle npc tim` (also `clown`, `pirate captain`, `goblin sorcerer`, `nymph`).
  *Expect:* the enemy talks and asks a question with answers to pick; your answer changes the fight.
- [ ] **5.2 TIRED and PACIFY.** Get a regular enemy under ~34% HP.
  *Expect:* name turns blue, "looks TIRED", z's drift off it. ACT > PACIFY (16 TP) puts it to sleep and spares it.

## 6. Bosses (pre-Hardmode first, these are the polished ones)

For each: `/mmbattle npc <name> -test` (gives typical gear for that point, restored after). Play at least 3 enemy
turns, then win once by FIGHT (`/mmbattle bosshp 1` speeds it up) and once by SPARE (`/mmbattle mercy 100`).

- [ ] Eye of Cthulhu (`/mmbattle eye -test`)
- [ ] King Slime
- [ ] Eater of Worlds (whole worm drawn, not just the head)
- [ ] Brain of Cthulhu (FIGHT hits Creepers first)
- [ ] Queen Bee
- [ ] Skeletron (hands are separate FIGHT targets; sideways fall + bone tunnel)
- [ ] Deerclops (dark full-screen turn)
- [ ] Wall of Flesh (slides in from the right, blue/orange eye beams: blue = stay still, orange = keep moving)
- [ ] Hardmode spot check: Twins, Destroyer, Skeletron Prime, Golem, Moon Lord (parts pickable, no crash, sizes OK)
- [ ] A modded boss, if you have one (generic battle)

*Expect for all:* drawn at a sane size and position, attacks dodgeable, no crash, loot drops on a win and on a spare.

## 7. Deltarune assets

- [ ] **7.1** With Deltarune installed, type `/drassets`.
  *Expect:* state "loaded", sounds listed as "real", sprite/font counts, battle music "yes".
- [ ] **7.2** Turn off *Use assets from your Deltarune install*, then `/drassets reload`.
  *Expect:* battles still work with Terraria fallback sounds and the mod's own sprites.
- [ ] **7.3 Sound redirects and volumes.** Set one redirect (e.g. Graze) to Silent and change Battle sound volume.
  *Expect:* that sound goes quiet, the rest scale with the slider.

## 8. Multiplayer (experimental, needs a second player or a second client)

- [ ] **8.1 Party pull-in.** Two players within ~7 tiles; one touches an enemy.
  *Expect:* both enter the same battle, each in their party color.
- [ ] **8.2 Turn order.** Both pick actions; "Waiting for X to choose..." shows until both have; then actions play
  one at a time and both dodge in the same box.
- [ ] **8.3 Join later.** A third player walks up to the battle.
  *Expect:* "Press J to join the battle!"; pressing J joins as a watcher, then jumps in at the next enemy turn.
- [ ] **8.4 Outside view.** A player not in the battle sees "IN BATTLE" over fighters and can't hurt them.
- [ ] **8.5 Leaving.** `/mmbattle end` from one player: they walk off, the battle carries on for the others.
- [ ] **8.6 PvP duel.** PvP on, hit the other player.
  *Expect:* duel offer, both press J (counter goes 1/2, 2/2), turns alternate; on the other's turn you build their
  attack from your weapons (click, drag, ink meter, DONE). Losing is a real death; SPARE at 100% ends it peacefully.

## Handy commands

`/mmbattle` with nothing after it lists everything. Most used: `kit`, `eye`, `npc <name> [-test]`,
`group ...`, `end`, `heal`, `hp <n>`, `tp <n>`, `mercy <n>`, `bosshp <n>`, `turn <n>`, `clear`, `night`,
and `/drassets [reload]`.
