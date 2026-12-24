using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using MercyMode.Battle;
using MercyMode.Battle.Encounters;
using Terraria;
using Terraria.ID;

namespace MercyMode.DarkWorld.Chapters
{
	/// <summary>
	/// The enemies nobody had to draw: any object from the room as a Darkner, and any of the biome's own enemies changed by
	/// the dark. Both work for things out of other mods.
	/// </summary>
	public static class RoomFoes
	{
		/// <summary>An object that got up. Null for one whose mod is gone.</summary>
		public static FoeKind Of(RoomObject o)
		{
			if (o == null || o.Id == 0)
				return null;
			ObjectEnemy.Part part = ObjectEnemy.For(o.Family);
			return new FoeKind
			{
				Key = "object:" + o.Item, Name = part.Name, Gait = part.Gait, Chase = part.Gait == Gait.Hop ? 1.9f : 1.4f, Lunges = part.Lunges,
				Tough = part.Tough, Costume = Costume.OfItem(o.Id, BodyOf(o.Family)), Fight = () => new ObjectEnemy(part, o.Id),
			};
		}

		/// <summary>By what the thing does: heavy, wide, long, afloat, a house, or a hat.</summary>
		private static string BodyOf(ObjectFamily f) => f switch
		{
			ObjectFamily.Storage or ObjectFamily.Station or ObjectFamily.Statue or ObjectFamily.Machine => CostumeBody.Porter,
			ObjectFamily.Bed or ObjectFamily.Table or ObjectFamily.Music => CostumeBody.Crew,
			// (Nothing that burns goes to the one in the hood, ever: hood, robe and torch is a picture of something else)
			ObjectFamily.Door or ObjectFamily.Banner or ObjectFamily.Clock or ObjectFamily.Light => CostumeBody.Bearer,
			ObjectFamily.Book or ObjectFamily.Picture => CostumeBody.Warden,
			ObjectFamily.Seat or ObjectFamily.Water or ObjectFamily.Trap => CostumeBody.Lodger,
			_ => CostumeBody.Dandy,
		};

		/// <summary>One of Terraria's enemies, by its type.</summary>
		public static FoeKind Of(int npc)
		{
			if (!ContentSamples.NpcsByNetId.TryGetValue(npc, out NPC sample))
				return null;
			LocalEnemy.Part part = LocalEnemy.For(sample.aiStyle);
			return new FoeKind
			{
				Key = "local:" + NPCID.Search.GetName(npc), Name = LocalEnemy.NameOf(sample), Gait = part.Gait, Chase = part.Gait == Gait.Float ? 1.7f : 1.25f,
				Lunges = part.Lunges, Costume = Dressed(npc, sample, part), Fight = () => new LocalEnemy(part, sample),
			};
		}

		private static Costume Dressed(int npc, NPC sample, LocalEnemy.Part part)
		{
			bool wasp = NPCID.Search.TryGetName(npc, out string name) && name.Contains("Hornet"), caster = sample.aiStyle == NPCAIStyleID.Caster;
			// (Walkers there are most of, so they take turns)
			string body = caster ? CostumeBody.Sleeves : part.Gait switch
			{
				Gait.Float => CostumeBody.Drifter,
				Gait.Hop or Gait.Slither => CostumeBody.Bouncer,
				_ => npc % 3 == 0 ? CostumeBody.Sleeves : CostumeBody.Strider,
			};
			Costume plain = Costume.OfNpc(npc, body, part.HasHead || caster);
			return sample.aiStyle == NPCAIStyleID.Slime || wasp ? plain.With(sample.aiStyle == NPCAIStyleID.Slime, wasp) : plain;
		}

		/// <summary>
		/// So many different enemies for a recipe, the same ones every time: the room's objects and the biome's enemies by
		/// turns, one of a sort each.
		/// </summary>
		public static List<FoeKind> Pick(DarkRecipe r, string salt, int count, params ObjectFamily[] not)
		{
			Dice dice = r.Dice("foes:" + salt);
			var objects = new Queue<FoeKind>(dice.Shuffle(r.Objects.Where(o => o.Id > 0 && !not.Contains(o.Family)).GroupBy(o => o.Family).Select(g => g.First())).Select(Of));
			var locals = new Queue<FoeKind>(dice.Shuffle(r.LocalIds).Select(Of).Where(k => k != null));
			var found = new List<FoeKind>();
			var spare = new List<FoeKind>();
			for (bool thing = dice.Chance(0.6f); found.Count < count && objects.Count + locals.Count > 0; thing = !thing)
				if ((thing ? objects : locals).TryDequeue(out FoeKind k) && found.All(f => f.Name != k.Name))
					// (No two on the same legs, if there's anybody else)
					(found.All(f => f.Costume?.Body != k.Costume?.Body) ? found : spare).Add(k);
			found.AddRange(spare.Where(k => found.All(f => f.Name != k.Name)).Take(count - found.Count));
			return found;
		}
	}

	/// <summary>A piece of furniture in battle. What it's like depends on what sort of thing it is; it throws itself around.</summary>
	public sealed class ObjectEnemy : DarkEnemy
	{
		public sealed class Part
		{
			public string Name, Arrival, Check;
			public Gait Gait = Gait.Hop;
			public bool Lunges;
			public float Tough = 1f;
			public string[] Says;
			/// <summary>What's up, in a few words, the ACT, its description, when it's right, when it's wrong.</summary>
			public (string line, string brief, string act, string desc, string good, string bad)[] Up;
			/// <summary>Its attacks, by <see cref="Move"/>.</summary>
			public Move[] Moves;
		}

		public enum Move { Rain, Bounce, Dash, Ring, Lob, Walk, Slam, Swoop, Rows, Flames, Notes, Pages, Swing, Ricochet }

		private readonly Part part;
		private readonly int item;

		public ObjectEnemy(Part part, int item) => (this.part, this.item) = (part, item);

		protected override string Arrival => part.Arrival;
		protected override string CheckText => "* " + part.Check;
		protected override string[] Bubbles => part.Says;
		protected override Trouble[] Troubles => part.Up.Select(u => new Trouble("* {0} " + u.line, "* {0} " + u.brief, u.act, u.desc, "* " + u.good, "* " + u.bad)).ToArray();

		private Bullet Me(Vector2 p, Vector2 v) => Shots.Item(item, p, v, 0.8f, 0.8f, new Vector2(13f), rotate: true);
		private static readonly Color Fire = new(255, 170, 60), Note = new(150, 200, 255), Paper = new(255, 244, 220);

		private EnemyAttack Attack(Move m) => m switch
		{
			Move.Rain => new Battle.Rain(Me, Hard ? 9 : 13),
			Move.Bounce => new Bouncers(Me, Hard ? 26 : 34),
			Move.Dash => new LaneDash(Me, Hard ? 44 : 58) { Speed = Hard ? 7.5f : 6.5f, AllowVertical = true },
			Move.Ring => new ClosingRing(Me, Hard ? 66 : 84) { Count = 12, GapSize = 3 },
			Move.Lob => new Lobs(Me, Hard ? 26 : 36) { MakeSplash = (p, v) => DarkShots.Pixel(p, v, Paper, 6f), Splash = 2 },
			Move.Walk => new Walkers(Me, Hard ? 30 : 42) { Speed = Hard ? 1.9f : 1.5f }.WithSoul(SoulMode.Blue),
			Move.Slam => new Slam(Me, (p, v) => DarkShots.Pixel(p, v, Paper, 6f), Hard ? 58 : 74) { Width = 34f, Shards = Hard ? 3 : 2 },
			Move.Swoop => new Swoopers(Me, Hard ? 24 : 34),
			Move.Rows => new GapRows(Me, Hard ? 38 : 48) { Spacing = 17f, GapSize = 48f },
			Move.Flames => new Fireworks((p, v) => Shots.Ball(p, v, Fire, 0.8f, 1.3f), (p, v) => Shots.Ball(p, v, Fire, 0.6f, 0.8f), Hard ? 38 : 50),
			Move.Notes => new SideShots((p, v) => DarkShots.Pixel(p, v, Note, 8f), Hard ? 11 : 16) { Side = 0, Speed = 2.6f },
			Move.Pages => new Battle.Rain((p, v) => DarkShots.Pixel(p, v, Paper, 9f), Hard ? 7 : 10) { Wobble = 0.9f, SpeedMin = 1.3f, SpeedMax = 2f },
			Move.Swing => new Pendulums { Count = 3, Speed = Hard ? 0.045f : 0.038f },
			_ => new Ricochet(Me, Hard ? 34 : 46),
		};

		public override EnemyAttack NextAttack(BattleSystem battle) =>
			Cycle(part.Moves.Select(m => (Func<EnemyAttack>)(() => Attack(m).Lasting(TurnTicks))).ToArray());

		// ---------------------------------------------------------------- who they are

		public static Part For(ObjectFamily f) => parts.GetValueOrDefault(f, odd);

		private static readonly Part odd = new()
		{
			Name = "ODDMENT", Arrival = "* ODDMENT got up!", Check = "Nobody knows what it's for. It's a sore subject.",
			Says = new[] { "What am I?", "Put me somewhere!", "I'm decorative.", "[wave]Hmmm.[/wave]" },
			Moves = new[] { Move.Bounce, Move.Rain, Move.Ricochet },
			Up = new[]
			{
				("wonders what it's for.", "feels useless.", "Praise", "Say it's\nuseful", "You say you'd be lost without it. {0} stands up straighter.", "{0} was feeling fine. Now it wonders."),
				("is standing in the way.", "is in the way.", "Move", "Shift it\na bit", "You move {0} a foot to the left. Perfect. It agrees.", "You move {0}. You move it back. It's dizzy."),
				("is covered in dust.", "is dusty.", "Dust", "Dust\nit off", "You dust {0} off. There's a whole other colour under there!", "You dust the dusted {0}. It feels nagged."),
			},
		};

		private static readonly Dictionary<ObjectFamily, Part> parts = new()
		{
			[ObjectFamily.Light] = new()
			{
				Name = "WICKLE", Gait = Gait.Float, Arrival = "* WICKLE flared up!", Check = "Afraid of the dark. Bad place for it.",
				Says = new[] { "Too dark!", "[tremble]Who's there?[/tremble]", "I'm not scared!", "Don't blow!" },
				Moves = new[] { Move.Flames, Move.Swoop, Move.Ring },
				Up = new[]
				{
					("is flickering. A draught got in.", "is flickering.", "Shield", "Block the\ndraught", "You cup your hands around {0}. It burns steady again.", "You block the air. {0} can't breathe!"),
					("heard something in the dark.", "is scared.", "Look", "Check the\ndark", "You check behind everything. Nothing there. {0} glows.", "You say you saw something. {0} did NOT need that."),
					("is burning far too bright.", "burns too bright.", "Trim", "Trim the\nwick", "Snip. {0} settles down to a cosy glow.", "You trim {0} down to nothing. It relights, furious."),
				},
			},
			[ObjectFamily.Table] = new()
			{
				Name = "TABITHA", Gait = Gait.Walk, Tough = 1.25f, Lunges = true, Arrival = "* TABITHA set herself!", Check = "Four legs, no patience. Elbows OFF.",
				Says = new[] { "Elbows!", "Use a coaster!", "Who's eating?", "Wipe your feet!" },
				Moves = new[] { Move.Dash, Move.Walk, Move.Rows },
				Up = new[]
				{
					("wobbles. One leg's too short.", "is wobbling.", "Prop", "Fold some\npaper", "You fold some paper under one leg. {0} is a rock.", "You prop up a good leg. Now {0} wobbles."),
					("hasn't been set in years.", "wants to be set.", "Set", "Lay the\ntable", "Fork left, knife right. {0} is close to tears.", "You lay a second fork. {0} knows it's wrong."),
					("spotted a ring from a wet glass.", "has a water ring.", "Polish", "Rub the\nstain out", "You rub until it's gone. {0} gleams.", "You polish a clean spot. {0} finds that pushy."),
				},
			},
			[ObjectFamily.Storage] = new()
			{
				Name = "HOARDLY", Arrival = "* HOARDLY snapped open!", Check = "What's inside is none of your business.",
				Says = new[] { "Mine!", "Hands off!", "I'm FULL.", "No peeking!" }, Tough = 1.15f,
				Moves = new[] { Move.Lob, Move.Slam, Move.Bounce },
				Up = new[]
				{
					("is stuffed so full it can't shut.", "is overstuffed.", "Sort", "Tidy its\ninsides", "You sort it all by size. {0} clicks shut. Bliss.", "You go through {0}'s things. Rude!"),
					("thinks you're after its things.", "suspects you.", "Show", "Show empty\nhands", "You show your empty hands. {0} lowers its lid.", "You show your hands. {0} counts its things again."),
					("has something stuck in its hinge.", "has a stuck hinge.", "Oil", "Oil the\nhinge", "A drop of oil. {0} opens and shuts just to hear it.", "{0} is dripping with oil. It slips off its own lid."),
				},
			},
			[ObjectFamily.Bed] = new()
			{
				Name = "SNOOZLE", Gait = Gait.Slither, Arrival = "* SNOOZLE rolled over!", Check = "Has been up for days. Ironic, really.",
				Says = new[] { "[wave]Zzz...[/wave]", "Five more minutes!", "Shhh!", "[wave]Sleepy...[/wave]" }, Tough = 1.3f,
				Moves = new[] { Move.Rows, Move.Rain, Move.Ring },
				Up = new[]
				{
					("can't sleep.", "can't sleep.", "Lullaby", "Sing to\nit", "You hum something slow. {0} sighs with all its springs.", "{0} was nearly asleep. You sang LOUD."),
					("is a mess of blankets.", "is unmade.", "Make", "Make the\nbed", "Corners tucked, pillow up. {0} feels like a hotel.", "You make the bed again. {0} can't move its arms."),
					("wants a story.", "wants a story.", "Story", "Tell it\na story", "You tell it about a hero who took a nap. {0} loves it.", "You start another story. {0} has heard this one."),
				},
			},
			[ObjectFamily.Door] = new()
			{
				Name = "KNOCKLIN", Gait = Gait.Walk, Lunges = true, Arrival = "* KNOCKLIN swung open!", Check = "Only wants to know who's there.",
				Says = new[] { "Who's there?", "Closed!", "Knock first!", "Were you born in a barn?" },
				Moves = new[] { Move.Dash, Move.Slam, Move.Rows },
				Up = new[]
				{
					("asks who's there.", "asks who's there.", "Joke", "Knock,\nknock", "You tell it a knock-knock joke. {0} is off its hinges.", "You knock. {0} wasn't asking. Awkward."),
					("squeaks with every step.", "is squeaking.", "Grease", "Grease its\nhinges", "The squeak is gone. {0} swings about without a sound.", "You grease {0}. It can't stop swinging now."),
					("keeps banging in the wind.", "is banging.", "Hold", "Hold it\nstill", "You hold {0} still. It leans on you a little.", "You hold it shut. {0} had somewhere to be."),
				},
			},
			[ObjectFamily.Plant] = new()
			{
				Name = "SPROUTLE", Arrival = "* SPROUTLE popped up!", Check = "Needs water, sun and to be told it's pretty.",
				Says = new[] { "Water!", "Sun? Sun?", "Look at me!", "I grew a bit!" }, Tough = 0.85f,
				Moves = new[] { Move.Lob, Move.Rain, Move.Walk },
				Up = new[]
				{
					("is drooping. The soil's dry.", "is thirsty.", "Water", "Give it a\ndrink", "You water {0}. It perks up leaf by leaf.", "{0}'s feet are soaked now. It glares."),
					("grew a new leaf and wants you to see.", "has a new leaf.", "Admire", "Admire\nit", "You say it's the best leaf you've ever seen. {0} blushes green.", "You admire an old leaf. {0} hides it."),
					("is crowded with weeds.", "has weeds.", "Weed", "Pull the\nweeds", "You pull them all. {0} stretches its roots out.", "That wasn't a weed. {0} wants it back."),
				},
			},
			[ObjectFamily.Station] = new()
			{
				Name = "HAMMOND", Gait = Gait.Walk, Tough = 1.35f, Arrival = "* HAMMOND clocked in!", Check = "Hasn't had a day off since it was crafted.",
				Says = new[] { "Back to work!", "No breaks!", "Measure twice!", "I've got orders!" },
				Moves = new[] { Move.Slam, Move.Ricochet, Move.Dash },
				Up = new[]
				{
					("has been working all night.", "is overworked.", "Break", "Give it\na break", "You put up a sign: BACK SOON. {0} doesn't know what to do. Nice.", "{0} was on its break already."),
					("lost its favourite tool.", "lost a tool.", "Find", "Look for\nit", "It was behind its ear all along. {0} laughs.", "You bring it a spoon. {0} says nothing."),
					("wants to know what you're making.", "wants an order.", "Order", "Ask for\nsomething", "You order one wooden sword. {0} calls it a classic.", "You order a thousand torches. {0} sits down."),
				},
			},
			[ObjectFamily.Book] = new()
			{
				Name = "PAGELING", Gait = Gait.Float, Tough = 0.85f, Arrival = "* PAGELING turned over!", Check = "Knows how this ends. Won't tell.",
				Says = new[] { "Spoilers!", "Shhh!", "Chapter two!", "You're overdue!" },
				Moves = new[] { Move.Pages, Move.Swoop, Move.Ring },
				Up = new[]
				{
					("has a page folded over.", "has a dog-ear.", "Smooth", "Smooth the\npage", "You smooth out the corner. {0} shivers with relief.", "You crease a new one. {0} gasps."),
					("wants to be read.", "wants a reader.", "Read", "Read a\npage", "You read a page out loud, with voices. {0} swoons.", "You skip to the end. {0} is horrified."),
					("lost its place.", "lost its place.", "Mark", "Lend it a\nbookmark", "You lend it a bookmark. {0} knows where it is again.", "You mark the wrong page. {0} is confused."),
				},
			},
			[ObjectFamily.Music] = new()
			{
				Name = "OCTAVE", Gait = Gait.Walk, Tough = 1.15f, Arrival = "* OCTAVE struck a chord!", Check = "Slightly out of tune. Don't bring it up.",
				Says = new[] { "[wave]La la la![/wave]", "From the top!", "One, two, three!", "You're flat!" },
				Moves = new[] { Move.Notes, Move.Walk, Move.Rows },
				Up = new[]
				{
					("hits a sour note and winces.", "is out of tune.", "Tune", "Tune its\nstrings", "A quarter turn. There it is. {0} plays a perfect chord.", "You turn the wrong one. {0} sounds like a cat."),
					("is playing to an empty room.", "wants applause.", "Clap", "Clap along", "You clap on two and four. {0} is having the best night.", "You clap in the quiet part. {0} stops dead."),
					("forgot how the song goes.", "forgot the song.", "Hum", "Hum the\ntune", "You hum the next bit. {0} has it!", "You hum something else. Now {0} is lost."),
				},
			},
			[ObjectFamily.Picture] = new()
			{
				Name = "FRAMBLE", Gait = Gait.Float, Arrival = "* FRAMBLE hung around!", Check = "Its eyes follow you. So does the rest of it.",
				Says = new[] { "Hold still!", "Is it art?", "No flash!", "I'm priceless." },
				Moves = new[] { Move.Ricochet, Move.Swoop, Move.Ring },
				Up = new[]
				{
					("is hanging crooked.", "is crooked.", "Level", "Straighten\nit", "A little left. Bit more. There. {0} breathes out.", "It was straight. {0} is seasick now."),
					("asks what you see in it.", "wants a critic.", "Critique", "Say what\nyou see", "You say it's about loneliness. {0} whispers: finally.", "You say it's a nice frame. {0} is wounded."),
					("wants you to pose.", "wants you to pose.", "Pose", "Strike a\npose", "You hold it for a whole minute. {0} got your good side.", "You pose. {0} isn't that sort of picture."),
				},
			},
			[ObjectFamily.Statue] = new()
			{
				Name = "PEDESTA", Gait = Gait.Walk, Tough = 1.5f, Arrival = "* PEDESTA stopped posing!", Check = "Has held that pose since before you were born.",
				Says = new[] { "...", "Pigeons.", "Don't touch.", "My arm's asleep." },
				Moves = new[] { Move.Slam, Move.Walk, Move.Dash },
				Up = new[]
				{
					("has a terrible cramp.", "has a cramp.", "Stretch", "Stretch\ntogether", "You stretch together. {0} cracks, but in a good way.", "You bend its arm. That wasn't a joint."),
					("wants to know who it's of.", "wants a name.", "Name", "Read the\nplaque", "You read the plaque: SOMEONE GREAT. {0} knew it.", "The plaque says DO NOT TOUCH. {0} nods at you."),
					("has a crack in its base.", "is cracked.", "Patch", "Patch the\ncrack", "A bit of clay and it's whole again. {0} stands tall.", "You patch its nose shut. {0} can't sneeze."),
				},
			},
			[ObjectFamily.Clock] = new()
			{
				Name = "TICKLETON", Gait = Gait.Walk, Tough = 1.1f, Arrival = "* TICKLETON struck!", Check = "Right twice a day. Proud of both.",
				Says = new[] { "You're late!", "Tick.", "Tock.", "Time's up!" },
				Moves = new[] { Move.Swing, Move.Ring, Move.Dash },
				Up = new[]
				{
					("is running slow.", "is running slow.", "Wind", "Wind\nit up", "You wind {0} up. It's twenty years younger.", "You wind it too tight. {0} is vibrating."),
					("insists that you're late.", "says you're late.", "Sorry", "Say\nsorry", "You say sorry. {0} says it's the thought that counts.", "You say sorry. {0} hadn't noticed. Now it has."),
					("can't agree with your watch.", "doubts its time.", "Set", "Set the\nhands", "You set it to now. {0} has never been so right.", "You set {0} to yesterday. It feels ill."),
				},
			},
			[ObjectFamily.Seat] = new()
			{
				Name = "STOOLEY", Tough = 0.95f, Lunges = true, Arrival = "* STOOLEY pulled itself out!", Check = "Please, take a seat. No, really. TAKE it.",
				Says = new[] { "Sit!", "Taken!", "Musical chairs!", "Mind my legs!" },
				Moves = new[] { Move.Bounce, Move.Dash, Move.Walk },
				Up = new[]
				{
					("begs you to sit down.", "wants a sitter.", "Sit", "Have\na seat", "You sit. {0} holds very, very still. It's an honour.", "{0} wasn't ready. You both fall over."),
					("wants a cushion.", "wants a cushion.", "Cushion", "Fluff one\nup", "You fluff up a cushion. {0} is a throne now.", "You put a third cushion on. {0} can't see."),
					("scrapes along the floor.", "is scraping.", "Lift", "Pick\nit up", "You carry {0} for a while. It's flying!", "You pick {0} up. It liked it down there."),
				},
			},
			[ObjectFamily.Water] = new()
			{
				Name = "DRIBBLE", Gait = Gait.Slither, Arrival = "* DRIBBLE leaked in!", Check = "Runs hot and cold.",
				Says = new[] { "Drip.", "[wave]Splish![/wave]", "Did you wash?", "Behind the ears!" },
				Moves = new[] { Move.Rain, Move.Lob, Move.Bounce },
				Up = new[]
				{
					("won't stop dripping.", "is dripping.", "Washer", "Fit a\nwasher", "You fit a new washer. Silence. {0} could cry, but can't.", "You turn it off. {0} was talking!"),
					("thinks your hands are dirty.", "sees dirt on you.", "Wash", "Wash your\nhands", "Twenty whole seconds, with soap. {0} salutes you.", "They were clean. {0} worries about you."),
					("is clogged.", "is clogged.", "Unclog", "Clear the\npipe", "Something with hair comes out. {0} runs clear.", "You poke the pipe. {0} giggles. Then coughs."),
				},
			},
			[ObjectFamily.Machine] = new()
			{
				Name = "CLICKET", Arrival = "* CLICKET switched on!", Check = "It's either on or off. Mostly off with you.",
				Says = new[] { "Click!", "ON!", "OFF!", "Error?" },
				Moves = new[] { Move.Ricochet, Move.Notes, Move.Ring },
				Up = new[]
				{
					("is stuck between on and off.", "is stuck.", "Flip", "Flip the\nswitch", "Click. {0} is ON. It feels ON.", "You flip it off. And on. And off. {0} reels."),
					("has its wires crossed.", "has crossed wires.", "Rewire", "Uncross\nthem", "Red to red. {0} thinks clearly for the first time.", "You cross them. {0} speaks backwards."),
					("is waiting for a signal.", "wants a signal.", "Signal", "Give a\nsignal", "You wave. Signal received! {0} beeps happily.", "You wave. {0} was counting. It starts over."),
				},
			},
			[ObjectFamily.Banner] = new()
			{
				Name = "PENNANT", Gait = Gait.Float, Tough = 0.8f, Arrival = "* PENNANT unfurled!", Check = "Marches for a side. Forgot which.",
				Says = new[] { "Charge!", "For the... thing!", "Salute!", "[wave]Flap flap![/wave]" },
				Moves = new[] { Move.Swoop, Move.Rows, Move.Rain },
				Up = new[]
				{
					("wants to be saluted.", "wants a salute.", "Salute", "Stand to\nattention", "You salute. {0} ripples with pride.", "You salute with the wrong hand. {0} noticed."),
					("is full of creases.", "is creased.", "Iron", "Iron it\nflat", "Not a crease left. {0} looks brand new.", "Too hot! {0} smells a little burnt."),
					("hangs limp. There's no wind.", "hangs limp.", "Blow", "Make some\nwind", "You blow until you're dizzy. {0} streams out behind.", "There's plenty of wind. {0} is wrapped round a pole."),
				},
			},
			[ObjectFamily.Trap] = new()
			{
				Name = "SNAPPLE", Lunges = true, Arrival = "* SNAPPLE went off!", Check = "Has been waiting for someone to step there.",
				Says = new[] { "Gotcha!", "Step here!", "Surprise!", "Aw, come on." },
				Moves = new[] { Move.Dash, Move.Ricochet, Move.Slam },
				Up = new[]
				{
					("hopes you'll step on it.", "wants a victim.", "Step", "Fall\nfor it", "You step on it and scream. {0} has waited ages for that.", "You step on it early. It wasn't armed yet."),
					("is badly hidden.", "is badly hidden.", "Pretend", "Pretend not\nto see", "You whistle and look away. {0} giggles.", "You pretend so hard you bump into {0}."),
					("is jammed.", "is jammed.", "Reset", "Reset the\nspring", "Click. {0} is ready again. It thanks you. Sort of.", "You reset a loaded trap. {0} goes off."),
				},
			},
		};
	}

	/// <summary>
	/// One of Terraria's own, changed by the dark: it attacks the way its family does up there (<see cref="EnemyFamilies"/>),
	/// but down here something's on its mind.
	/// </summary>
	public sealed class LocalEnemy : DarkEnemy
	{
		public sealed class Part
		{
			public Gait Gait = Gait.Walk;
			public bool Lunges;
			/// <summary>Shaped like a person, so its head can be told from the rest.</summary>
			public bool HasHead;
			public string Check;
			public string[] Says;
			public (string line, string brief, string act, string desc, string good, string bad)[] Up;
		}

		private readonly Part part;
		private readonly NPC sample;
		private Encounter family;

		public LocalEnemy(Part part, NPC sample) => (this.part, this.sample) = (part, sample);

		/// <summary>Two words of its real name at most, in capitals.</summary>
		public static string NameOf(NPC n)
		{
			string[] words = Lang.GetNPCNameValue(n.type).ToUpperInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries);
			string two = string.Join(" ", words.Take(2));
			return words.Length == 0 ? "STRANGER" : two.Length <= 13 ? two : words[^1].Length <= 13 ? words[^1] : words[^1][..13];
		}

		protected override string Arrival => $"* {NameOf(sample)} crept up!";
		protected override string CheckText => "* " + part.Check;
		protected override string[] Bubbles => part.Says;
		protected override Trouble[] Troubles => part.Up.Select(u => new Trouble("* {0} " + u.line, "* {0} " + u.brief, u.act, u.desc, "* " + u.good, "* " + u.bad)).ToArray();

		public override EnemyAttack NextAttack(BattleSystem battle)
		{
			family ??= EnemyFamilies.For(sample);
			// (Its bullets are little pictures of itself: that's the real one's picture)
			family.Npc = sample;
			family.Turn = Turn;
			return family.NextAttack(battle);
		}

		public static Part For(int ai) => ai switch
		{
			NPCAIStyleID.Slime => slime,
			NPCAIStyleID.DemonEye or NPCAIStyleID.Bat or NPCAIStyleID.Flying or NPCAIStyleID.HoveringFighter or NPCAIStyleID.Vulture or NPCAIStyleID.FlyingFish => flier,
			NPCAIStyleID.Caster or NPCAIStyleID.CursedSkull or NPCAIStyleID.DungeonSpirit or NPCAIStyleID.AncientVision => ghost,
			NPCAIStyleID.Worm or NPCAIStyleID.Piranha or NPCAIStyleID.Jellyfish or NPCAIStyleID.Spider or NPCAIStyleID.Herpling or NPCAIStyleID.Unicorn
				or NPCAIStyleID.GiantTortoise or NPCAIStyleID.SandShark or NPCAIStyleID.ManEater or NPCAIStyleID.Antlion => beast,
			_ => walker,
		};

		private static readonly Part walker = new()
		{
			HasHead = true,
			Check = "Walked in from upstairs. Can't find the way out.",
			Says = new[] { "Have we met?", "This isn't my floor.", "Hrrm.", "Stairs? Where?" },
			Up = new[]
			{
				("is lost, and won't admit it.", "is lost.", "Point", "Point the\nway", "You point up. {0} pretends it knew.", "{0} knows exactly where it is. It says so. Loudly."),
				("wants to know what day it is.", "asks the day.", "Tell", "Tell it\nthe day", "You tell it. {0} has a birthday to get to!", "You guess. {0} doesn't think that's a day."),
				("has walked its feet sore.", "has sore feet.", "Rest", "Sit down\ntogether", "You sit down for a bit. {0} wiggles its toes.", "You sit down. {0} trips over you."),
			},
		};

		private static readonly Part flier = new()
		{
			Gait = Gait.Float, Check = "There's no sky down here. It keeps looking.",
			Says = new[] { "[wave]Up, up![/wave]", "Low ceiling!", "Ow. Lamp.", "Where's the moon?" },
			Up = new[]
			{
				("keeps bumping into the ceiling.", "hit the ceiling.", "Duck", "Show it how\nto duck", "You duck. {0} ducks. No more bumps!", "You both duck and knock heads."),
				("is looking for the moon.", "misses the moon.", "Light", "Hold up\na light", "You hold a light up high. {0} circles it, humming.", "You hold up a light. It's in {0}'s eyes."),
				("is too tired to land.", "can't land.", "Perch", "Hold out\nan arm", "You hold out an arm. {0} lands on it, light as a leaf.", "You hold out an arm. {0} thinks you want to fight."),
			},
		};

		private static readonly Part slime = new()
		{
			Gait = Gait.Hop, Check = "The same slime as ever, but it's thinking now.",
			Says = new[] { "Blorp?", "I think!", "[wave]Wobble.[/wave]", "Therefore I blorp." },
			Up = new[]
			{
				("just had its first thought ever.", "had a thought.", "Ask", "Ask what\nit was", "It was about lunch. You say that's a great first thought.", "You ask. {0} forgot it. Forever."),
				("wants to stand up straight.", "wants to stand.", "Mould", "Shape\nit up", "You pat {0} into a neat cone. So tall!", "You pat {0} flat. It says that's worse."),
				("swallowed something and regrets it.", "ate something.", "Tickle", "Get it\nto cough", "You tickle it. Out pops a boot. {0} feels lighter.", "You tickle it. There was nothing in there but air."),
			},
		};

		private static readonly Part ghost = new()
		{
			Gait = Gait.Float, Check = "Feels at home down here, and hates that.",
			Says = new[] { "[tremble]Ooooh.[/tremble]", "Boo. Sorry.", "It's cold.", "Do you see me?" },
			Up = new[]
			{
				("tries to be scary.", "wants to be scary.", "Scream", "Scream\nloudly", "You scream your head off. {0} is so flattered.", "You scream. {0} screams. Everyone's upset."),
				("isn't sure that you can see it.", "feels unseen.", "Greet", "Say hello\nto it", "You look right at it and say hello. {0} fills in a little.", "You greet the wall next to {0}."),
				("is shivering.", "is cold.", "Warm", "Share your\nwarmth", "You share your cloak. It goes through {0}, but still.", "{0} says it's fine. It's a dry cold."),
			},
		};

		private static readonly Part beast = new()
		{
			Gait = Gait.Slither, Lunges = true, Check = "Teeth first, questions later. It does have questions.",
			Says = new[] { "[shake]Rrrr.[/shake]", "Food?", "*sniff sniff*", "[shake]Snap![/shake]" },
			Up = new[]
			{
				("is sniffing your pockets.", "smells food.", "Feed", "Share a\nsnack", "You share a snack. {0} eats the wrapper too.", "You offer {0} a snack. It wanted the other pocket."),
				("has something stuck in its teeth.", "has a sore tooth.", "Pick", "Pull\nit out", "One brave tug. {0} runs its tongue over the gap.", "You reach in. Nothing's stuck. {0} closes up."),
				("wants to be scratched.", "has an itch.", "Scratch", "Find the\nspot", "Left. Up. THERE. One of {0}'s legs starts kicking.", "Not there. Not there either. {0} gives up on you."),
			},
		};
	}
}
