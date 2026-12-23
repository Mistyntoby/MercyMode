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

## Music

Optional. Tunes go in `DarkWorld/Tunes/<Name>*.ogg` (OGG Vorbis; not a folder called Music, tModLoader takes those for its own) and
are set on each room: `m.Music = new DarkTrack("MercyMode/DarkWorld/Tunes/BoneChoir.ogg")`. Rooms with the same track, volume and
pitch play on without a restart. The whole file loops, so it has to run from its end into its beginning. **Original music
only**, nothing from Deltarune or Terraria. Keep it small (a couple of MB): it ships with the mod.

## Enemies

Real enemies: each is one of Terraria's enemies, or an object, that turned into someone in the dark. Three kinds:

1. **By hand**: a `FoeKind` with a sheet and a `DarkEnemy`. Three troubles, each with the ACT that helps, and three attacks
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
- Low resolution: a drawn pixel is 1.5 map pixels, three tones to a material (light, middle, dark) and a dark outline.
  Interest comes from the shape, not from more shading.
- Floors are calm. The room is background.
- `tools/art/darkart.py` has the tools. Look at the result at the game's scale next to a player before it's done.
- No sheet of your own? `Costume.OfItem(ItemID.X, CostumeBody.Porter)` carries it, `Dandy` wears it as a hat, `Warden` holds it;
  `Costume.OfNpc(NPCID.X)` puts a creature's head on a body, `headOnly: false` all of it, `CostumeBody.Drifter` if it flies. Fine for
  the crowd, and for named characters until they have a sheet. `MERCYMODE_DEMO=costumes` makes a picture of everything that comes out.
- The bar for named ones: `tools/art/house_foes.py`. Side-on, bent by the object they were, under 18 colours, saved at 3x.
- **Never** put Deltarune's or Terraria's own files in the repo or the mod, or trace them. (`Costume` dresses up Terraria's
  sprites from the player's own game, while it runs.)

## Trying it

- `/darkworld room`: which chapter the room you're in makes. `/darkworld enter house 12`: straight in, with made-up room number 12.
- `tools/lab/lab.sh test dark-chapters`: every chapter with many made-up rooms: the way to the fountain, everything in reach, every word's
  length, the same again after saving, its tunes.
- `tools/lab/lab.sh test dark-chapter-fights`: real battles with everyone in them.
- The lab draws nothing: look at it in the game.
