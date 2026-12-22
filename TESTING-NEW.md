# MercyMode: new-feature test checklist

Covers only what changed in the last stretch of work before release: commits from **2026-10-06 to 1.0.1**
(nothing gameplay-related has landed since). For the full mod, see `TESTING.md`.

Setup: build, load a throwaway world, type `/mmbattle kit`. `/mmbattle end` gets you out of any battle.
Tick a box when what you see matches; if it doesn't, note the number and grab a screenshot.

## 1. Battle starts

- [ ] **1.1 One-hit kill skips the battle.** `/mmbattle loadout endgame`, then hit a lone slime.
  *Expect:* it just dies in the world, no battle screen. Hit a boss the same way: you still get a battle.
- [ ] **1.2 Boulder battles.** `/mmbattle boulder`, then repeat with `bouncy`, `crystal`, `moon`, `cactus`.
  *Expect:* the boulder rolls into you and opens a battle. It asks odd questions, ACT has Push / Jump / Name / Pet
  with little cutscenes, attacks are rock themed (blue SOUL rollers, bouncing rocks, avalanche, big ricochet).
  Breaking it drops 10 stone.

## 2. Talking enemies

- [ ] **2.1** `/mmbattle npc tim` (also try `clown`, `pirate captain`, `goblin sorcerer`, `nymph`).
  *Expect:* at the start of its turn it talks in the text box with its face beside it and asks a question. Your
  answer changes something you can see: MERCY goes up, the turn hits harder or softer, you get healed, or it
  forgets to attack.

## 3. Player turn

- [ ] **3.1 Weapon menu sort.** FIGHT with several weapons in your inventory.
  *Expect:* the first stat line is **VS DEF** (a perfect turn after the enemy's defense), and the list is sorted
  by that number, best first. Per-hit number is under it, ATK below that.
- [ ] **3.2 Campfire heal.** Place a campfire, `/mmbattle hp 50`, `/mmbattle eye`.
  *Expect:* each new player turn says "* The campfire's warmth restored N HP." with a green number. A Heart
  Lantern alone says "The Heart Lantern...". Full HP: no line.
- [ ] **3.3 Potion sickness.** Drink a potion via ITEM, then try another.
  *Expect:* blocked; the buff drawer (B) shows potion sickness counting down in TURNS.

## 4. New enemy attacks

- [ ] **4.1 Umbrella Slime.** `/mmbattle npc umbrella slime`.
  *Expect:* rain pours over the box; you're only safe under its umbrella as it drifts along the top.
- [ ] **4.2 Ice floor.** `/mmbattle npc ice slime` (also `flinx`, `ice bat`, `ice elemental`).
  *Expect:* the SOUL slides with momentum, glinting icicles drop near it, snowballs roll in.
- [ ] **4.3 Lava rise.** `/mmbattle npc lava slime` (also `fire imp`, `hellbat`).
  *Expect:* lava climbs to about half the box, throws embers, then sinks before the turn ends.
- [ ] **4.4 Hazards hurt properly.** With good armor on, get hit by rain, an icicle, lava or a rock.
  *Expect:* still takes a real chunk (roughly 4-12% of max HP), not 1 damage.

## 5. Boss reworks (use `-test` for typical gear, `/mmbattle turn N` to pick an attack)

- [ ] **5.1 Brain of Cthulhu.** `/mmbattle npc brain of cthulhu -test`.
  *Expect:* holds its eye open while attacking; mind-read drops two marks; a second reflection once hurt.
- [ ] **5.2 Eater of Worlds.** `/mmbattle npc eater of worlds -test`.
  *Expect:* worm drawn whole with even spacing. Underground darkness turn: dark except the light around the SOUL,
  worm heads show as two red glints, cracks flash purple then fade to a seam.
- [ ] **5.3 Skeletron.** `/mmbattle npc skeletron -test`. Play several turns.
  *Expect:* most turns are two patterns at once; blue SOUL gravity can flip and go sideways (sprite turns with it);
  bone platforms you can stand on. No dark full-screen arena any more.
- [ ] **5.4 Skeletron's sideways fall.** Keep going (or `/mmbattle bosshp` under 40%).
  *Expect:* gravity swings right, the box stretches across the screen, hero and Skeletron slide off left, bone walls
  with a gap, then a winding bone tunnel, then the SOUL hits the wall and everything comes back. Skeletron's whole
  skull shows above the box. Grazing doesn't cut it short. Leftover bones slide off and fade.
- [ ] **5.5 Skeletron in daylight.** Fight it during the day.
  *Expect:* FIGHT does real damage (not blocked by its daytime defense) and bullets don't one-shot you.
- [ ] **5.6 Queen Bee.** `/mmbattle npc queen bee -test`.
  *Expect:* honey slows the SOUL; green-SOUL spear turns last until every spear is gone; swarm, royal dash, larva
  hatch, waggle dance (a guide bee shows the path first).
- [ ] **5.7 Deerclops.** `/mmbattle npc deerclops -test`.
  *Expect:* rubble marching along floor/ceiling, blizzard wind pushes the SOUL, frost stare (keep still), stomp
  waves, shadow grab. One dark full-screen turn. Shadow hands are slower and fewer than before.
- [ ] **5.8 Wall of Flesh.** `/mmbattle npc wall of flesh -test`.
  *Expect:* the hero glides in right away while the Wall slides in from the right and fades up; one flesh strip,
  mouth in the middle, eyes above and below that follow the SOUL; the wall heaves and breathes; its own music plays
  the whole battle. Eye beams: **blue = keep still, orange = keep moving**. Breaking an eye leaves a torn hole.

## 6. Keybinds

- [ ] **6.1 Blank keybind comes back.** Settings > Controls, clear **Join Battle**, restart the game.
  *Expect:* it's J again. Same for any battle key you clear.

## 7. Multiplayer only (skip if solo)

- [ ] **7.1 No outside hits.** Player A in a battle, player B (PvP on) attacks A in the world.
  *Expect:* A takes no damage.
- [ ] **7.2 Talker votes.** Both players in a battle with `tim`.
  *Expect:* both vote; most votes win, ties random, 20 s timeout; both screens get the same answer.
- [ ] **7.3 PvP duel.** PvP on, hit the other player, both press J.
  *Expect:* 1/2 then 2/2, duel starts, turns alternate, no stuck 1/2.

The 1.0.1 change (bad multiplayer packets are dropped instead of crashing) can't be triggered from normal play.

## TP spells

Each spell is the last entry in the ACT list, in its own colour. Start each check in a throwaway world with
`/mmbattle clearinv confirm` (deletes your bag), then the loadout, then put the weapon named in your hand.

- [ ] **S1 Rude Buster.** `/mmbattle loadout melee`, hold Night's Edge, `/mmbattle eye`, `/mmbattle tp 100`, ACT > Rude Buster.
  *Expect:* the text says you cast it, a big purple crescent swoops down and up into the Eye with a trail
  behind it, bursts into pieces along the diagonals, the enemy flashes white, one big number, TP drops by 50, then the Eye's turn.
- [ ] **S2 The Z press.** Same again, press Z as the bolt is about to land. *Expect:* an extra slash sound on the hit and a
  yellow, higher number. Pressing as it leaves your hand gives the normal hit.
- [ ] **S3 IceShock.** `/mmbattle loadout magic`, hold Water Bolt. *Expect:* three ice crystals around the enemy that break into spiralling pieces, a white ring, then one hit. No mana used.
- [ ] **S4 BIG SHOT.** `/mmbattle loadout ranged`, hold the Minishark, `/mmbattle group 3 zombie`, `/mmbattle tp 100`.
  *Expect:* all three zombies take damage, the one you picked the most. No ammo used.
- [ ] **S5 Team ACT.** `/mmbattle loadout summon`, hold the whip, `/mmbattle group 2 zombie`, `/mmbattle tp 100`.
  *Expect:* a summon gets called, the text names it, and both zombies gain 50 MERCY.
- [ ] **S6 The list fits.** On a zombie the ACT list has seven entries in four rows. *Expect:* nothing cut off at the bottom,
  and the text on the right doesn't run off the screen.
- [ ] **S7 Too little TP.** `/mmbattle tp 10`. *Expect:* the spell is grey and Z only buzzes.
- [ ] **S8 Feel.** Fight a boss with `-test` without setting TP. *Expect:* two to four casts in the whole fight, FIGHT the rest.

## 9. Town NPCs in your party (singleplayer)

Needs a Nurse, Arms Dealer or Dryad in the world. To get one in a test world: `/mmbattle spawnnpc nurse`
(or `arms dealer`, `dryad`).

- [ ] **9.1 Joining.** Talk to the Nurse.
  *Expect:* **Join Party** just above her chat window. Click it: a yellow chat line, and it says **Leave Party** now.
  With two in, a third shows **Party Full**. `/party` lists them.
- [ ] **9.2 They show up.** With two in the party, `/mmbattle group 2 zombie`.
  *Expect:* they run in from the left, stand behind you facing right, and each has a box with head, name and HP.
- [ ] **9.3 They act.** `/mmbattle hp 100`, then FIGHT.
  *Expect:* after your hit, one text box: the Nurse heals you, the Arms Dealer shoots with a bullet and a damage number.
  ACT instead (not a damage spell): the Dryad raises MERCY and the Arms Dealer holds fire.
- [ ] **9.4 Targets.** Get hit on purpose for a few turns.
  *Expect:* a red heart over whoever is the target, and the damage comes off them.
- [ ] **9.5 DOWN.** Keep getting hit while a partner has the heart.
  *Expect:* DOWN, they go dark, HP below zero in red. They heal a bit each turn and are back up on the fourth turn.
- [ ] **9.6 Difficulty.** Fight the same enemy alone and with two partners.
  *Expect:* not faster with them. If it feels easier or too slow, say which.
