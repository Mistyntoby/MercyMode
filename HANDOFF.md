# MercyMode handoff (November 2026)

Read this first, then `AGENTS.md` (commands and layout) and `MODLOG.md` (design notes and history). The source is the
final word if any of these disagree.

## 1. Where things stand

- **Released:** v1.0.0 is on the Steam Workshop as "Mercy Mode". The repo is at **v1.0.1** (`build.txt`), which only
  adds the multiplayer bad-packet fix below. Check the Workshop page to see whether 1.0.1 has been published yet;
  if not, it can go out with the next update.
- **Repo:** https://github.com/Mistyntoby/MercyMode (public). `main` and `claude/quirky-cori-ttdkui` point at the
  same commit. Work on a branch; merge into `main` when the owner says so.
- **Builds clean** (`dotnet build -c Release`, 0 errors). The headless lab passes.
- **Polish level:** the pre-Hardmode bosses got most of the playtesting and tuning: Eye of Cthulhu, King Slime,
  Eater of Worlds, Brain of Cthulhu, Queen Bee, Skeletron, Deerclops and the Wall of Flesh. The Hardmode bosses have
  battles but much less tuning. Not every weapon has been tried in FIGHT. The Workshop description says so.

## 2. Rules for working on this project

- **Privacy:** the owner publishes as **Mistyntoby**. Never put a real name, a personal email address or local
  user paths (`C:\Users\<name>`) in commits, files or messages. Before committing, check the git identity:
  `git config user.name` should be `Mistyntoby` (or the agent's own bot identity), and the email
  `147459291+Mistyntoby@users.noreply.github.com` (or the bot's noreply). The history was scrubbed once already.
- **Never commit `MercyMode.txt`** (the local transcript; it is gitignored). Stage with
  `git add -A -- . ':!MercyMode.txt'`.
- **Version:** bump `version` in `build.txt` for every release. tModLoader refuses to publish an update with the same
  version. The owner decides when a version number jumps (e.g. 1.1.0).
- **Workshop description:** `description.txt` is what Steam shows. It only changes when the owner publishes from
  tModLoader (Workshop > Develop Mods > Publish). Icons: `icon.png` must be exactly 80x80; `icon_workshop.png` is
  the 512x512 Workshop thumbnail.
- **Talking to the owner:** casual, no em dashes, and point out problems with an idea instead of just agreeing.
  The owner tests in game and sends screenshots; the lab can't see graphics, so say plainly what wasn't seen.

## 3. Build and test

From the repo root:

```bash
dotnet build -c Release                       # needs the tModLoader install that MercyMode.csproj imports
tools/lab/lab.sh test <scenario,...|all>      # Linux headless lab (Windows: .\tools\lab\lab.ps1 test)
```

On Linux the lab needs `TML_DIR` (tModLoader install) and `LAB_DIR` (a throwaway save folder); `LAB_SPEED=24`
speeds it up. A fresh cloud container has neither dotnet nor tModLoader. What worked (Dec 2026): install
`packages-microsoft-prod.deb` from packages.microsoft.com, then `apt-get install dotnet-sdk-8.0`; unzip
`https://github.com/tModLoader/tModLoader/releases/download/v2026.07.3.0/tModLoader.zip` into `~/tml/install`; and put a
`tModLoader.targets` next to the repo (`/home/user/tModLoader.targets`) that imports `~/tml/install/tMLMod.targets`. A full `all` run takes about 40 minutes, so run the scenarios you touched. Scenarios live in
`Lab/LabSystem.cs` (a list near the top), for example: `first-strike`, `talker`, `boulder`, `boss-spare`,
`soul-blue`, `soul-gravity`, `side-fall`, `parts-wall`, `attacks-wall`, `attacks-queen`, `attacks-deerclops`,
`attacks-skeletron`, `attacks-bosses`, `attacks-enemies`, `mp-server`.

The lab runs a dedicated server: it tests rules (phases, bullets, damage, parts), never drawing or sound. In game:
`/mmbattle npc <name> -test` gives a stage-typical kit, `/mmbattle turn N` picks the next attack,
`/mmbattle bosshp N` sets boss HP, `/mmbattle heal`, `/mmbattle end`.

`tools/lab/lab.ps1 client` opens the windowed lab. Pass the lab character with `-Character <name>` or set
`MERCYLAB_CHARACTER` once (it defaults to "Lab").

## 4. Code map (what's newer than AGENTS.md)

- **Battle start paths:** `BattleSystem.CanStart` / `TryStart` (`Battle/BattleSystem.cs`). Callers:
  - `Battle/BattleFreeze.cs`: `CanHitPlayer` (touch), `OnHitByItem` / `OnHitByProjectile` (hits; summons are
    skipped via `BattleSystem.IsSummonOf`).
  - `Battle/BattleCommand.cs` (`/mmbattle`) and `QueueStart`.
  - One-hit kills skip the battle: `FinishWithoutBattle` (`BattleSystem.FirstStrike.cs`).
- **Encounter hooks** (`Battle/Encounter.cs`):
  - Combat: `DamageFactor`, `PartDamageScale`, `PartPool`, `PartHit`, `PartLifeRatio` (parts with their own HP
    inside a shared pool: the Wall of Flesh's eyes).
  - Presentation: `DrawsSelf` / `DrawSelf` (custom drawing: the whole Wall), `IntroHold` (wait while the enemy
    makes its entrance), `BattleMusic` (hold a Terraria track for the whole battle, via `BossTrackScene` in
    `BattleFreeze.cs`).
  - Dialogue: `Talk` (talking enemies).
- **EnemyAttack flags:** `Grow` (box size, below 1 shrinks it), `FullScreen`, `Soul`, `Scripted` (grazing can't
  cut the turn short), `WaitForBullets` (the turn waits for its last bullet; used by green-SOUL spear turns).
- **SOUL** (`BattleSystem.Soul.cs`):
  - Blue gravity can point 4 ways (`SetGravity`, and the sprite turns with it). `Bullet.Platform` gives standable
    platforms.
  - `SlowSoul()` (honey), `PullSoul`, `Confuse`, `MakeSlippery`.
  - `Bullet.Sans` = 1 blue (hurts if moving) / 2 orange (hurts if still).
- **Camera** (`BattleSystem.Fall.cs`): `BoxOverride`, `HoldSoulX`, `HeroShift`, `EnemyShift`, `EnemyFade`,
  `SceneScroll`, all reset when the enemy turn ends. Used by Skeletron's sideways fall (`SideFall` in
  `PatternsSans.cs`).
- **Pattern files by theme:** `PatternsSans.cs` (Skeletron, Undertale-style), `PatternsEvil.cs` (Eater/Brain,
  Underground darkness), `PatternsBee.cs` (Queen Bee), `PatternsDeer.cs` (Deerclops), `PatternsWall.cs` (Wall of
  Flesh), `PatternsWeather.cs`, plus the generic `Patterns*.cs`.
- **Talkers and votes:** `Talk.cs`, `BattleSystem.Talk.cs`, `Net/VoteNet.cs`. Boulders: `Encounters/Boulder.cs`.
- **Multiplayer:** `Net/BattleNet.cs`. Malformed packets are now caught and logged in `MercyMode.HandlePacket`.
- **Keybinds:** registered in `MercyMode.Load`. `RestoreBlankKeybinds` gives any key that ended up blank its
  default back; `KeybindBackup.cs` keeps bindings across updates. Never rename a keybind (that loses it).

## 5. Community feedback to work on (Workshop comments, Oct to Nov 2026)

**Status (Dec 2026, two sessions' work combined):**
- 5.1 done: `Battle/BattleTrigger.cs`. `MercyConfig.BattleTrigger` (Automatic default / HotkeyForEnemies / HotkeyOnly),
  the Start Battle key (V, still answers to V if the binding comes out blank), a target marker while it's held, and an
  unbound toggle key for battles with regular enemies.
- 5.2 done: `Battle/ShotOrigin.cs`, only projectiles from an item use (or their children, or the player mid-swing)
  start battles. Lab `jojo` (`-ExtraMods JoJoStands`) summons a stand through JoJoStands' own SpawnStand: the stand is a
  minion already; its Fists punches are what used to start battles, and now don't.
- 5.3 done: `BattleSystem.Rewards.cs` (coins for a no-hit win, more for grazing, Lucky for sparing), config `BattleRewards`.
- 5.4 partial: lab scenario `calamity` (`lab.ps1 test calamity -ExtraMods CalamityModMusic,CalamityMod`). 24 Calamity
  bosses battle and can be finished with the generic boss encounter; modded bosses are sized against the player's
  own gear (`StageFor`). Providence, Devourer of Gods and Supreme Calamitas stay normal fights (`ModdedNeverBattle`).
  Every Calamity boss uses the same generic attacks; real support means custom encounters.
- 5.5 checked in the lab only: with Pacifist Route (`BossForgiveness`) loaded, squad, spare, boss-kill, first-strike,
  hotkey and rewards scenarios pass. How its own boss pacifying plays with a battle in the world is untested.

Roughly in priority order. Each has a suggested approach. Check it against the code and talk it through with the
owner before building.

Defaults picked without the owner: trigger mode Automatic, Start Battle on V, the toggle key unbound, rewards on. Seen
working in game: the Start Battle key and the reward popup. Not yet: Hotkey For Enemies, summons, the toggle key, Calamity.

### 5.1 Start battles on purpose, not only on contact (Starbow, the biggest one)

**Request:** a hotkey that starts a battle with the enemy (or enemies) nearest the cursor within some range,
instead of battles starting automatically when you touch or hit something. Reasons given: compatibility (see 5.2),
the novelty wearing off when every fight becomes a battle, and toggling the enemy-battles config option between
fights being a chore, worse in multiplayer where the game doesn't pause.

**Suggested design:**
- New config option `BattleTrigger`:
  - `Automatic` (today's behaviour)
  - `HotkeyForEnemies` (bosses still start on contact; regular enemies only by hotkey)
  - `HotkeyOnly`

  Pick the default with the owner. `HotkeyForEnemies` keeps boss fights automatic but stops random enemies pulling
  you in.
- New keybind "Start Battle" (registered with `Key(...)` in `MercyMode.Load`). On press, pick the eligible NPC
  closest to `Main.MouseWorld` within ~30 tiles of the player and in line of sight, then call
  `BattleSystem.TryStart(npc, player, "hotkey")`. Squad gathering (`GatherEnemies`) then pulls in its neighbours
  as usual. Show a small marker on the would-be target while the key is held, or a short "no enemy nearby" popup.
- Gate the automatic paths in `BattleFreeze.cs` (`CanHitPlayer`, `OnHitByItem`, `OnHitByProjectile`) on the mode.
  Boulders stay automatic in every mode (the commenter asked for that).
- Optional: a quick-toggle key for "enemy battles on/off" that flips `MercyConfig.BattlesWithEnemies` and saves the
  config, with a chat or popup confirmation. Check how tModLoader saves a ModConfig from code before relying on it.
- Multiplayer: `TryStart` already routes through `BattleNet.RequestBattle`, so the hotkey works the same way.
- Lab: add a scenario where the touch path does nothing in hotkey mode and the hotkey path starts the battle.

### 5.2 Other mods' projectiles starting battles (JoJoStands example)

A JoJoStands "stand" counts as a projectile, not a minion, so its hits start battles. You then can't use it in the
battle, and it still takes a summon slot. The hotkey mode solves this for people who use it. Under `Automatic`,
also stop non-player-weapon projectiles from starting battles:
- Skip projectiles with `minion`, `sentry`, `minionSlots > 0`, or `ProjectileID.Sets.MinionShot`.
- Skip modded projectiles that aren't fired from the item in hand, or add a config list of mod names to ignore.

Keep `IsSummonOf` working.

### 5.3 Rewards for battles (hollowarrior_1)

Battles currently give the normal kill loot, and spared bosses drop their loot. Ideas to discuss with the owner:
- A bonus for SPARE: extra coins, a short "Kindness" buff, or slightly better loot luck.
- A no-hit bonus for finishing a battle without taking damage.
- Graze-streak bonuses.

Check first what a spared regular enemy drops today (`Encounter.Spare`, `MercyGlobalNPC.cs`) so rewards don't
stack weirdly. Keep it modest so it doesn't beat normal farming by a mile.

### 5.4 Calamity compatibility (a Russian comment: "when Calamity compatibility")

Calamity bosses fall back to `GenericBoss` and Calamity enemies to the regular-enemy families. Untested.
1. Load Calamity alongside and check that its bosses start a battle, can be won and spared, and don't
   crash. Worm bosses with segments and multi-phase bosses are the risky ones.
2. Then consider custom encounters behind `ModLoader.TryGetMod("CalamityMod", out _)` (no hard dependency).

Calamity bosses are huge and fast, so damage scaling (`BossBulletDamage`, `DamageFactor`) will need tuning.

### 5.5 "Pacifist Route" combo (Hun-Ordos)

Another mod with a similar idea. Check that the two don't fight over the same hooks (sparing, loot, NPC AI
freezing). Low priority; only worth it if players report breakage.

### 5.6 Not actionable

"was this vibecoded" (the owner already replied). Compliments ("better looking than Deterministic Chaos", "taking
after SoulBound") need no changes.

## 6. Known gaps and open items

- **Multiplayer has never been tested with real clients**, only the server side in the lab. Treat it as
  experimental (the description says so).
- **Hardmode bosses need the same polish pass the pre-Hardmode ones got:** unique attacks, damage tuning, no
  copy-paste full-screen attacks.
- **Visuals are only verified in game by the owner.** Recent ones to re-check:
  - the Wall of Flesh drawing, entrance and blue/orange beams
  - Skeletron's sideways fall and tunnel
  - Deerclops' dark full-screen turn
  - Queen Bee's honey
- **Owner admin to-dos (not code):**
  - Send the Workshop URL to the tModLoader admins who granted the Deltarune-asset exemption, so they can note it.
  - Optionally, a GitHub Support ticket to purge cached PR refs (#1, #2) that still hold pre-scrub history.
- **Boss feedback poll:** the owner used to leave per-boss feedback in a shared Claude artifact poll on the old
  account. A new account can't read it. Ask the owner to paste feedback or screenshots instead, or make a new poll.
