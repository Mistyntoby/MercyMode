# Dark World chapters

A room makes a Dark World. The knife lands, the room is read into a **recipe**, a **chapter** is picked for it, and the
chapter builds its rooms from the recipe. Everything is saved with the dark room, so going back in finds the same place.

```
DarkFountain.Land -> DarkRecipe.Read -> DarkChapters.For (best Score, a draw between close ones) -> chapter.Build(recipe)
```

Cyber World (the player's own Deltarune, if it's installed) still takes machine rooms.

## One chapter, one set of files

So that several people (or agents) can write chapters at once, nobody edits a shared list:

| File | What |
|---|---|
| `DarkWorld/Chapters/<Name>.cs` | the chapter, its story, its enemies and their battles |
| `DarkWorld/Foes/<Name>/*.png` | its enemies' sheets |
| `DarkWorld/Tiles/<Name>.png` | its tiles |
| `tools/art/<name>_foes.py`, `<name>_tiles.py` | the scripts that draw them |

tModLoader finds the class by itself, and the lab tests it by itself. `House.cs` (The Empty House) is the one to copy.
If the shared code needs changing, do it in a separate, small commit and say so: every other chapter depends on it.

## The class

```csharp
public sealed class SunkenBar : DarkChapter
{
	public override string Title => "...";
	public override float Score(DarkRecipe r) => ...;     // 0 no, 10 yes, 20 it could be nothing else
	public override string Arrival(DarkRecipe r) => ...;  // two short lines
	public override DarkPlace Build(DarkRecipe r) => new("first", rooms);
}
```

- **Score**: any room gives The Empty House 2 to 12.5, so a chapter with a real claim goes to 14 and more. Within 3 of the best
  it's a draw. The class name is saved in worlds: don't rename it afterwards.
- **Build** is pure: the same recipe gives the same rooms. Luck comes from `r.Dice("a word")`, never `Main.rand`, and
  nothing is looked up in the world. Load no textures in it (the lab has none).
- The recipe has `Objects` (with an `ObjectFamily`), `Loot`, `Locals` (the biome's enemies), `Biome`, `Depth`, `FarOut`,
  `Size`, `Night`, `Hardmode`. **Use it where the player can tell**: their own table on the stage, a line about what's in
  their chest, a longer way for a bigger room. A chapter that ignores the room has missed the point.

## Rooms

`ChapterMap` takes rows of letters (listed on the class). `Way('1', "room")` joins the `1` tiles to the `1` tiles of that room.
Capitals that mean nothing else are marks for `Put`. Walls over a floor need two rows (their face), and everything solid
needs a tile of floor beside it to press Z from.

**How a room looks.** `FlatSkin` is the skin for rooms: a plain floor of one colour in the black, no walls. The rows only say
roughly where the floor is; its edge is drawn as one bending line through them, a map pixel at a time, so no grid shows.
Override `Texel` for a quiet pattern. What makes it a room is `RoomPiece`: pictures at one pixel to a map pixel, at any
pixel position. `Stand` puts a big one on the floor (it blocks, and is drawn by its foot), `Hang` one on the wall or flat on
the floor, `Sketch` only the lines of one that isn't there. `EmptyHouse.FrontHall` and `tools/art/house_things.py` are the ones to
copy. What got it past the judge:
- One family of colour and a second soft one; one or two small warm spots in the whole room. The floor is greyer than
  everything on it. `LightTint` gives the light they came down in the room's colour, `LightSize` its size; keep the
  furniture out of its way.
- Two tones to a material: light on top surfaces, dark in front. A shadow is one hard shape. No gradients.
- Every big piece has two small things on it, under it or leaning on it, and at least five of them stand in a room.
- Lines, cloth and sky wobble a little (`wob`); furniture and rugs are clean. Two of the same thing never match.
- Nothing hung touches anything else hung. Nothing of what's behind the floor lies over it. Six pixels of floor under every
  foot. Whoever stands there gets a spot with nothing behind them.
- Pieces stand 2 to 7 pixels out of line, some touching, some with a gap.

`RoomMaker` makes rows nobody drew: `Hall`, `Cave` or `Walk`, with its ways out and the letters it has to hold. Everything
is in reach or it draws again. **Mix them**: rooms where the story happens by hand, the way between them made.

## Story

`DarkCast` is someone standing in a room, `DarkScene` something said, as data. The first scene whose `When` holds is the one
that plays. `Ask` branches, `Sets` leaves a flag, `Fights` starts the battle. After it there's a flag: `beat:Key` or
`spared:Key`. `Gate("beat:Boss|spared:Boss", "* (Locked.)")` opens the `G` tiles.

What makes a chapter one:
- One idea out of Terraria that one can say in a sentence, and something its people want.
- Three to five characters, one of them the boss, who can all be spared, and an ending that knows whether they were.
- Jokes in the lines, short. People say "you", nobody explains the lore.

More than flags: `Sets = "met&!angry&touches+1"` sets one, takes one away and counts. `When = "touches>=5"` asks a number, and
`{touches}` in a line prints it. From the start there's `map:<name>`, `been` (this chapter isn't new to them), `last:spared` and `last:beaten`.

**People can move.** `Moves` play before a scene's words, while nobody can walk: `DarkMove.Walk("Tock", 'b')` (in a straight line to a mark, so
put one at each corner), `Walk("you", 'c')`, `Turn("Tock", 1)`, `Wait(30)`, `Play("bell")`. `Then` chains another scene. Several people talk in one
scene just by their names in the lines; `DarkTalk.SetVoice("TOCK", -0.4f)` gives a name its own pitch.
`map.Step('x', who, scenes)` starts one when they walk over those marks: give it a flag that stops it.

## Puzzles

`map.With(gadget)`. A gadget has a key, and leaves the flag `solved:Key`: `Gate("solved:table", ...)`. `Done` is the scene that plays then,
`Wrong` the ones for a mistake (`missed:Key` counts those: `When = "missed:pipes>=3"` is when somebody gives it away). All of it goes back
to the start when they walk in again, so nothing gets stuck. In `Chapters/Puzzles.cs`:

| | |
|---|---|
| `PushPuzzle` | things pushed a tile at a time onto marks; `Slides` until stopped, `Pit` to fill, `PlayerCounts` as one of them, or your own `Goal`. `PushPuzzle.Make` draws lots until the shortest solution is between so many pushes. |
| `SlickFloor` | tiles they slide over until something stops them; `Solve` gives the fewest slides from one tile to another, `Bump` says what they hit |
| `FlipPuzzle` | Z flips one and the ones beside it |
| `OrderPuzzle` | pressed in an order; with `Rest`, then left alone for a while |
| `LightPath` | tiles lit on the beat; on a dark one they're walked back |
| `StillPuzzle` | opens when they stand still |

The Empty House has bigger ones of its own in `Chapters/HousePuzzles.cs`, one to a map, so somebody else's shouldn't play like them:
`HuntPuzzle` (somebody chases you, and you lead them in front of the portraits), `ServePuzzle` (dishes passed down a table from your chair),
`BidPuzzle` (an auction against your reflection) and `DoorPuzzle` (signs on doors, one of them true).

They think in tiles and draw nothing: `DrawBlock`, `DrawMark`, `DrawOne`, `DrawTile` are yours. For one of your own, write a `TileGadget` in your chapter's
file (`Holds` moves the player itself, `Blocks` is in the way, `Press` is Z); `map.Change(x, y, c)` turns a tile into another letter until they walk in
again. `Solution()` has to say how it's solved from any point: **the lab plays every puzzle in every room with real keys**, on 40 seeds.

`Settles = true` on a gadget: solving it deals with whoever is in charge without a fight, and the visit's ending counts as spared.

One puzzle leads a map: plain, then harder, then turned round. One other at most.

## Different every time

A new fountain is a new recipe, also in the same room (`r.Seed` has the fountain's number in it). `Maps` names a chapter's maps, `r.Map` is the
one it is this time, never the one that room had last. Two maps differ in shape, order and what you do in them, not only in
furniture. `Build` branches on `r.Map`; scenes can ask `map:<name>`. An open fountain keeps its map. The lab makes seven fountains in a row in one room
and compares.

## Music

Optional. Tunes go in `DarkWorld/Tunes/<Name>*.ogg` (OGG Vorbis; not a folder called Music, tModLoader takes those for its own) and
are set on each room: `m.Music = new DarkTrack("MercyMode/DarkWorld/Tunes/BoneChoir.ogg")`. Rooms with the same track, volume and
pitch play on without a restart. The whole file loops, so it has to run from its end into its beginning. **Original music
only**, nothing from Deltarune or Terraria. Keep it small (a couple of MB): it ships with the mod.

## Enemies

Real enemies: each is one of Terraria's enemies, or an object, that turned into someone in the dark. Three kinds:

1. **By hand**: a `FoeKind` with a sheet and a `DarkEnemy`. A rule of their own for being spared (below), and three attacks
   of its own. For the cast and the boss.
2. **`RoomFoes.Of(object)`**: any object from the room gets up, with the battle for its family (`ObjectEnemy`).
3. **`RoomFoes.Of(npc)`**: any of the biome's enemies, with its family's attacks from `EnemyFamilies` and troubles of its
   own down there (`LocalEnemy`).

`RoomFoes.Pick(r, salt, count)` mixes 2 and 3 for a room: `map.Foes.AddRange(...)`. A `Lively` map gets skitters.
Attacks are the classes in `Battle/Patterns*.cs`; read a few encounters before writing new ones.

## Words

Checked by the lab: a page is 3 lines of 33 letters and starts with `* `; a question 2 lines, its answers 11 letters; the
troubles' lines 2, their short form 1; an ACT's name 10 letters; a name 13, in capitals.

## Art

The owner's rules: enemies are based on Terraria's sprites with Deltarune's ideas in them; tiles look like Deltarune's but
are about Terraria. In practice:

- Not a face on furniture: somebody the object turned into. An odd silhouette and a pose; arms and legs one can read.
- One drawn pixel is one and a half map pixels, as big as the player's own, saved at 3x (`tools/art/small.py`). In map pixels somebody is
  about 30 by 42 with what they hold, at most 40 by 48; one big one to a map up to 45 by 60; a map's boss 60 by 70, the last one 70 by 80.
- Half of somebody is head. Making one smaller, take it off the body and the coat first, and look at old and new filled in black.
- Shaded like the player's armour: three to five tones to a material counting its own dark line, light from the upper front, 14 to 20
  colours. `lit()` in small.py does that. More tones, never more things.
- Limbs grow out of the body: one outline round the whole figure, none across a shoulder or a hip. Near arm in front of the
  body, far arm behind, darker. Hands are big. `arm()` in small.py draws the near one: the shoulder is the same spot in every frame, no line
  where it joins, only under it and at the end.
- No shine on cloth, skin or wood. One small glint on metal and eyes, three at the most.
- Floors are calm, and the lightest big thing there is. A wall behind them: `FlatSkin.Paper`, a pattern to a room (`ChapterMap.Paper`
  picks one). Two or three sets of colours to a map. Paths going up get a dark opening in it by themselves.
- Nothing twice. A `Deck` deals the furniture out: what has stood in one room of a map isn't there for the next, and the lab fails if a
  picture turns up in two (`DarkChapter.Common` may). `Deck.Theme` picks what a hall is about. For rows, `Deck.Row` and
  `ChapterMap.Letters` give different versions, never one next to itself.
- A room with the lights out (`DarkSkin`) has its floor and wall dimmed, under the furniture and not over it. At least a fifth of the
  picture stays brighter than a middle tone.
- `tools/art/darkart.py` has the tools. Look at the result at the game's scale next to a player before it's done.
- No sheet of your own? `Costume.OfItem(ItemID.X, CostumeBody.Porter)` carries it, `Dandy` wears it as a hat, `Warden` holds it;
  `Costume.OfNpc(NPCID.X)` puts a creature's head on a body, `headOnly: false` all of it, `CostumeBody.Drifter` if it flies. Fine for
  the crowd, and for named characters until they have a sheet. `MERCYMODE_DEMO=costumes` makes a picture of everything that comes out.
- **Never** put Deltarune's or Terraria's own files in the repo or the mod, or trace them. (`Costume` dresses up Terraria's
  sprites from the player's own game, while it runs.)

## Trying it

- `/darkworld room`: which chapter the room you're in makes. `/darkworld enter house 12`: straight in, with made-up room number 12.
- `tools/lab/lab.sh test dark-chapters`: every chapter with many made-up rooms: the way to the fountain, everything in reach, every word's
  length, the same again after saving, its tunes.
- `MERCYMODE_STORIES="EmptyHouse 18" tools/lab/lab.sh test dark-stories`: the whole of a chapter played with real keys, first room to
  fountain, in so many made-up rooms: puzzles, everybody talked to, half of them spared and half beaten (the fights themselves are skipped).
  It fails where it can't get on, with a picture of the room. `"EmptyHouse 1 10"` is only number 10. A gap only just wide enough counts as
  shut: move the furniture.
- `MERCYMODE_DEMO=puzzles` in the game: stills of one of each sort of puzzle while it's being played; `play` with `MERCYMODE_DEMO_CHAPTER`
  adds the rooms and the fights. `tools/lab/lab.sh test dark-puzzle-show` runs the same script without the game.
- `tools/lab/lab.sh test dark-chapter-spares`: everyone with a name, spared by their own rule, and which rule each of them has.
- `tools/lab/lab.sh test dark-chapter-fights`: real battles with everyone in them.
- `MERCYMODE_PICTURES="EmptyHouse 3" tools/lab/lab.sh test dark-pictures`, then `tools/art/room_preview.py`: pictures of every room, without
  the game. What comes from Terraria's own files is a grey box in them, and the light round the player is missing. Look at it in the game, too.

## How somebody is spared

Random enemies all share one rule (`TroubleRule`): the text says what's up, one of three ACTs fits. Nobody with a name should: give
them a `SpareRule` (Battle/Encounters/SpareRules.cs) out of what they are on the map, and return it from `DarkEnemy.MakeRule()`.

- `Line`: what the text box says each turn. It has to be readable from the first turn. Two lines of 33 letters, name included.
- `Acts()`: with `Act(name, description, () => (mercy, "* What's said."))`. `ActOption.TPCost` makes one cost TP.
- `Shape(attack)`: changes the attack that comes next. `Grow` under 1 is a smaller box; `new Gazed(attack, looks, kept => ...)`
  stops everything now and then and says whether the SOUL kept still.
- `After(hits)`: the enemy's turn is over, with so many hits. `Give(mercy)` works here and from `Shape`.
- `Answer`: the ACT that gets on this turn, null for DEFEND. The lab spares everybody by it.
- `Words(name)`: everything it can say, for the lab to measure.

Taken so far, in DarkWorld/Chapters/HouseFights.cs: a smaller box each time you sit down (Settley), a stare that a hit breaks (Unblink),
what did I just throw (Lady Clasp's shop), buy yourself back with TP (her auction), a knock knock joke in the right order (Mr. Knocks),
keep still while a portrait looks (Surge), do now what was called out last turn (Old Tock).
In HoardFights.cs: say hello to everybody once and nobody twice (Mr. Silver), pick somebody's own coin out of the bullets and give it back
(Sgt. Snout), be hurt, or limp and dodge like it (Last Sip, `EnemyAttack.Limp`: the SOUL is slow for that attack), four quarters of a turn the
same way (Turnkey), look away until the lid opens (Mr. Brimful), a vote to be called when it stands right (the 99).
