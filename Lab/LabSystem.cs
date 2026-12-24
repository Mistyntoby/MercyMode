using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Microsoft.Xna.Framework.Input;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using MercyMode.Battle;
using MercyMode.Battle.Encounters;
using MercyMode.Battle.Net;
using Phase = MercyMode.Battle.BattleSystem.Phase;

namespace MercyMode.Lab
{
	/// <summary>
	/// The headless lab: on a dedicated server started with MERCYMODE_LAB set (tools/lab/lab.sh), the server turns
	/// itself into a single-player game with a stand-in player, plays scripted battles by pressing keys, checks what
	/// happens and writes a report, then quits. It never runs in a normal game. Drawing and sound aren't covered
	/// (the server has neither); everything else in a battle runs for real.
	/// </summary>
	public partial class LabSystem : ModSystem
	{
		private static MethodInfo doUpdate;

		private static readonly string Wanted = Environment.GetEnvironmentVariable("MERCYMODE_LAB");
		public static bool Enabled => Main.dedServ && !string.IsNullOrWhiteSpace(Wanted);

		private static readonly HashSet<Keys> down = new();
		private readonly Stack<IEnumerator> stack = new();
		private readonly List<string> report = new();
		private readonly List<(string name, Func<IEnumerable> run)> queue = new();
		private string current;
		private int currentTicks, passed, failed, updates;
		private bool setUp;
		private Phase lastPhase;
		private const int ScenarioTimeout = 60 * 60 * 20;

		private static BattleSystem B => BattleSystem.Instance;

		/// <summary>Full health, in the world and in the battle's own copy of it.</summary>
		private static void Heal()
		{
			P.statLife = P.statLifeMax2;
			if (BattleSystem.Active)
				B.SetBattleLife(P.statLife);
		}
		private static Player P => Main.player[0];

		public override void Load()
		{
			if (!Enabled)
				return;
			Main.OnTickForThirdPartySoftwareOnly += ServerTick;
			// The server drops every player without a network client each tick; the lab's player has none
			On_Netplay.UpdateConnectedClients += _ => { };
			// The stand-in player has no save file: a death mustn't try to write one (it crashes the server)
			On_Player.SavePlayer += (_, _, _) => { };
			StandInTextures();
		}

		public override void Unload()
		{
			Main.OnTickForThirdPartySoftwareOnly -= ServerTick;
		}

		/// <summary>
		/// A dedicated server only updates the world while a client is connected. The lab has none, so once the world
		/// is up it plays single-player and runs the game's update itself, once per server tick.
		/// </summary>
		private void ServerTick()
		{
			if (!Main.dedServ || Main.gameMenu && !setUp)
				return;
			if (!setUp)
			{
				setUp = true;
				Setup();
			}
			// Faster than real time when asked (MERCYMODE_LAB_SPEED game ticks per server tick): nothing here waits on
			// a clock, so the battles play out the same, just sooner
			for (int i = 0; i < Speed; i++)
			{
				// The lab is the keyboard: keys for this tick, then the next step of the script, then the game's update
				Main.oldKeyState = Main.keyState;
				Main.keyState = new KeyboardState(down.ToArray());
				Main.hasFocus = true;
				Main.gameMenu = false;
				// A 1080p screen centred on the player, for the battle's world-to-screen math
				Main.screenWidth = 1920;
				Main.screenHeight = 1080;
				Main.screenPosition = P.Center - new Vector2(960f, 540f);
				P.statLifeMax = 500;
				Step();
				try
				{
					// Main.DoUpdate is what Main.Update runs, minus the catch that would hide a crash from the lab
					doUpdate ??= typeof(Main).GetMethod("DoUpdate", BindingFlags.Instance | BindingFlags.NonPublic);
					doUpdate.Invoke(Main.instance, new object[] { new GameTime() });
					updates++;
				}
				catch (Exception e)
				{
					Log("CRASH in the game update: " + (e is TargetInvocationException t ? t.InnerException : e));
					failed++;
					Finish();
				}
			}
		}

		private static readonly int Speed = Math.Clamp(int.TryParse(Environment.GetEnvironmentVariable("MERCYMODE_LAB_SPEED"), out int sp) ? sp : 1, 1, 32);

		/// <summary>
		/// The server has no textures, but battle code reads sprite sizes (bullet hitboxes, frames). Every texture
		/// becomes a 48x48 stand-in with no pixels: Asset.Value returns DefaultValue for anything not loaded, and the
		/// Load* calls that would fetch real art do nothing.
		/// </summary>
		private static void StandInTextures()
		{
			var tex = (Texture2D)RuntimeHelpers.GetUninitializedObject(typeof(Texture2D));
			GC.SuppressFinalize(tex);
			foreach (string f in new[] { "<Width>k__BackingField", "<Height>k__BackingField" })
				typeof(Texture2D).GetField(f, BindingFlags.Instance | BindingFlags.NonPublic)?.SetValue(tex, 48);
			Asset<Texture2D>.DefaultValue = tex;
			On_Main.LoadNPC += (_, _, _) => { };
			On_Main.LoadProjectile += (_, _, _) => { };
			On_Main.LoadItem += (_, _, _) => { };
			On_Main.LoadGore += (_, _, _) => { };
		}

		/// <summary>Fills empty texture slots (run once the arrays have their final, modded size).</summary>
		private static void FillTextureSlots()
		{
			foreach (Asset<Texture2D>[] set in new[] { TextureAssets.Npc, TextureAssets.Projectile, TextureAssets.Item, TextureAssets.Gore, TextureAssets.Extra })
				for (int i = 0; i < set.Length; i++)
					set[i] ??= Asset<Texture2D>.Empty;
		}

		// ================================================================== runner

		private void Setup()
		{
			// Become a single-player game with one player standing at spawn
			FillTextureSlots();
			// The server keeps running as a server (none of the client's lighting, clouds and art), with player 0 as
			// the local player; MercyMode.IsSingleplayer counts the lab as single-player
			Main.myPlayer = 0;
			var p = new Player { name = "Lab", whoAmI = 0 };
			Main.player[0] = p;
			p.active = true;
			p.statLifeMax = 500;
			p.statLifeMax2 = 500;
			p.statLife = 500;
			p.position = new Vector2(Main.spawnTileX * 16f, (Main.spawnTileY - 3) * 16f);
			p.inventory[0].SetDefaults(ItemID.CopperBroadsword);
			p.inventory[1].SetDefaults(ItemID.LesserHealingPotion);
			p.inventory[1].stack = 5;
			p.selectedItem = 0;

			var all = new List<(string, Func<IEnumerable>)>
			{
				("squad-fight", SquadFight),
				("goblin-squad-spare", GoblinSquadSpare),
				("army-enrage", ArmyEnrage),
				("act-second-target", ActSecondTarget),
				("boss-fights-alone", BossAlone),
				("single-enemy", SingleEnemy),
				("worm-chains", WormChains),
				("parts-skeletron", PartsSkeletron),
				("parts-wall", PartsWall),
				("attacks-wall", AttacksWall),
				("parts-twins", PartsTwins),
				("parts-golem", PartsGolem),
				("soul-blue", SoulBlue),
				("soul-gravity", SoulGravity),
				("side-fall", SideFallTest),
				("attacks-queen", AttacksQueen),
				("attacks-deerclops", AttacksDeerclops),
				("honey", HoneyTest),
				("soul-green", SoulGreen),
				("soul-purple", SoulPurple),
				("soul-yellow", SoulYellow),
				("desperation", Desperation),
				("attacks-enemies", AttacksEnemies),
				("attacks-signatures", AttacksSignatures),
				("attacks-armies", AttacksArmies),
				("attacks-bosses", AttacksBosses),
				("attacks-eye", AttacksEye),
				("eater-whole", EaterWhole),
				("attacks-evil", AttacksEvil),
				("attacks-skeletron", AttacksSkeletron),
				("eater-splits", EaterSplits),
				("cozy-heal", CozyHeal),
				("talker", TalkerQuestion),
				("hazard-damage", HazardDamage),
				("sans-bones", SansBonesTest),
				("vote", VoteTally),
				("boulder", BoulderBattle),
				("boss-kill", () => BossKill(NPCID.EyeofCthulhu)),
				("boss-kill-king-slime", () => BossKill(NPCID.KingSlime)),
				("boss-spare", BossSpare),
				("no-world-hits", NoWorldHits),
				("multi-hit-spills-over", MultiHitSpillsOver),
				("mp-server", MultiplayerServer),
				("frames", Frames),
				("eye-rips", EyeRips),
				("first-strike", FirstStrike),
				("shot-origin", ShotOriginTest),
				("calamity", CalamityBosses),
				("jojo", JoJoStands),
				("hotkey", HotkeyStart),
				("gear", GearTest),
				("modded-death", ModdedDeath),
				("everyone-talks", EveryoneTalks),
				("twins-summoned", TwinsSummoned),
				("twins-change", TwinsChange),
				("lose-despawns", LoseDespawns),
				("balance", Balance),
				("test-kits", TestKits),
				("spells", Spells),
				("spell-squad", SpellSquad),
				("spell-team", SpellTeam),
				("spell-balance", SpellBalance),
				("party", PartyBattle),
				("party-down", PartyDown),
				("party-dealer-kill", PartyDealerKill),
				("party-boss", PartyBoss),
				("party-balance", PartyBalance),
				("combo", Combo),
				("dark-build", DarkBuild),
				("dark-room", DarkRoom),
				("dark-theme", DarkTheme),
				("dark-fountain", DarkFountainRun),
				("save-point", SavePointRun),
				("dark-stays", DarkStays),
				("dark-walk", DarkWalkThrough),
				("dark-reader", DarkReader),
				("dark-cyber", DarkCyber),
				("dark-foes", DarkFoesRun),
				("dark-party", DarkPartyRun),
				("dark-things", DarkThings),
				("dark-tour", DarkTourRun),
				("dark-chapters", DarkChaptersRun),
				("dark-film", DarkFilmRun),
				("dark-stories", DarkStories),
				("dark-puzzle-show", PuzzleShow),
				("dark-chapter-fights", DarkChapterFights),
				("dark-chapter-spares", DarkChapterSpares),
				("dark-pictures", DarkPictures),
			};
			string want = Wanted.Trim().ToLowerInvariant();
			foreach (var s in all)
				if (want == "all" || want.Split(',').Select(w => w.Trim()).Contains(s.Item1))
					queue.Add(s);
			Log($"Lab: {queue.Count} scenario(s): {string.Join(", ", queue.Select(q => q.name))}");
		}

		private void Step()
		{
			if (stack.Count == 0)
			{
				if (current != null)
				{
					Pass();
				}
				if (queue.Count == 0)
				{
					Finish();
					return;
				}
				var (name, run) = queue[0];
				queue.RemoveAt(0);
				current = name;
				currentTicks = 0;
				Log($"--- {name}");
				stack.Push(Scenario(run).GetEnumerator());
			}
			currentTicks++;
			if (B.LabPhase != lastPhase)
			{
				lastPhase = B.LabPhase;
				Log($"    [{currentTicks / 60f:0.0}s] {lastPhase}" + (lastPhase is Phase.Message or Phase.Intro or Phase.Menu ? $" \"{B.LabText.Replace("\n", " / ")}\"" : ""));
			}
			try
			{
				if (currentTicks > ScenarioTimeout)
					throw new LabFail($"timed out (phase {B.LabPhase}, {updates} game updates)");
				// Run until something waits a tick (yield return null)
				while (stack.Count > 0)
				{
					IEnumerator top = stack.Peek();
					if (!top.MoveNext())
					{
						stack.Pop();
						continue;
					}
					if (top.Current is IEnumerable nested)
					{
						stack.Push(nested.GetEnumerator());
						continue;
					}
					break;
				}
			}
			catch (Exception e)
			{
				string why = e is LabFail ? e.Message : e.ToString();
				Log($"FAIL {current}: {why}");
				failed++;
				stack.Clear();
				current = null;
				down.Clear();
			}
		}

		private void Pass()
		{
			Log($"PASS {current} ({currentTicks / 60f:0.0}s)");
			passed++;
			current = null;
		}

		private void Finish()
		{
			Log($"Lab done: {passed} passed, {failed} failed");
			string dir = Environment.GetEnvironmentVariable("MERCYMODE_LAB_OUT");
			if (!string.IsNullOrEmpty(dir))
				File.WriteAllLines(Path.Combine(dir, "lab-results.txt"), report);
			Environment.Exit(failed == 0 ? 0 : 1);
		}

		/// <summary>No battle, no enemies, full health: each scenario starts clean (a failed one can leave a battle going).</summary>
		private static IEnumerable Scenario(Func<IEnumerable> run)
		{
			down.Clear();
			foreach (NPC n in Main.npc)
				if (n.active && !n.townNPC)
					n.active = false;
			yield return Until(() => !BattleSystem.Active, "the last battle ending", 60 * 20);
			P.statLife = P.statLifeMax;
			P.dead = false;
			Main.invasionType = 0;
			Main.invasionSize = 0;
			yield return run();
		}

		/// <summary>Presses through text boxes until the phase is one of the given ones, returning every line shown.</summary>
		private static IEnumerable ReadUntil(List<string> seen, params Phase[] stop)
		{
			int t = 0;
			while (!stop.Contains(B.LabPhase))
			{
				Check(++t < 60 * 30, $"never reached {string.Join("/", stop)} (phase {B.LabPhase})");
				if (B.LabPhase == Phase.Message && (seen.Count == 0 || seen[^1] != B.LabText))
					seen.Add(B.LabText);
				if (B.LabPhase is Phase.Message or Phase.Talk or Phase.Choice)
				{
					down.Add(t % 4 < 2 ? Keys.X : Keys.Z);
					yield return null;
					down.Clear();
				}
				yield return null;
			}
		}

		private void Log(string line)
		{
			// Never flood the disk
			if (report.Count > 5000)
				Environment.Exit(3);
			report.Add(line);
			Console.WriteLine("[LAB] " + line);
			ModContent.GetInstance<MercyMode>().Logger.Info("[LAB] " + line);
		}

		private sealed class LabFail : Exception
		{
			public LabFail(string message) : base(message) { }
		}

		private static void Check(bool ok, string what)
		{
			if (!ok)
				throw new LabFail(what);
		}

		// ================================================================== building blocks

		private static IEnumerable Wait(int ticks)
		{
			for (int i = 0; i < ticks; i++)
				yield return null;
		}

		private static IEnumerable Press(Keys k)
		{
			down.Add(k);
			yield return null;
			down.Remove(k);
			yield return null;
		}

		/// <summary>Waits for a condition, pressing through text boxes on the way (X fills the text, Z moves on).</summary>
		private static IEnumerable Until(Func<bool> done, string what, int timeout = 60 * 60, bool skipText = true)
		{
			int t = 0;
			while (!done())
			{
				if (++t > timeout)
					throw new LabFail($"never reached: {what} (phase {B.LabPhase}, text \"{B.LabText}\")");
				// Boss bullets are sized for a geared player of their stage; the lab's player has no armour, so scenarios
				// that aren't about damage keep it topped up while waiting through enemy turns (the damage checks run
				// their own loops)
				if (BattleSystem.Active && B.LabPhase == Phase.EnemyTurn)
					Heal();
				// (A talker's lines and questions too: Z through them, taking the first answer)
				if (skipText && B.LabPhase == Phase.Message || B.LabPhase is Phase.Talk or Phase.Choice)
				{
					down.Add(t % 4 < 2 ? Keys.X : Keys.Z);
					yield return null;
					down.Clear();
				}
				yield return null;
			}
		}

		private IEnumerable Menu() => Until(() => B.LabPhase == Phase.Menu || B.LabPhase == Phase.None, "the player's turn");

		/// <summary>FIGHT=0, ACT=1, ITEM=2, SPARE=3, DEFEND=4.</summary>
		private static IEnumerable Choose(int choice)
		{
			int guard = 0;
			while (B.LabMenuChoice != choice)
			{
				Check(++guard < 10, "couldn't move the menu cursor");
				foreach (object o in Press(Keys.Right))
					yield return o;
			}
			foreach (object o in Press(Keys.Z))
				yield return o;
		}

		/// <summary>In the enemy list, moves the cursor to the n-th living enemy and confirms.</summary>
		private static IEnumerable PickEnemy(int index)
		{
			yield return Until(() => B.LabPhase == Phase.EnemySelect, "the enemy list", skipText: false);
			int guard = 0;
			while (B.LabListIndex != index)
			{
				Check(++guard < 10, $"couldn't move the enemy cursor to {index}");
				yield return Press(Keys.Down);
			}
			Encounter want = Living()[index];
			Check(B.LabTarget == want, $"target is {B.LabTarget?.Name}, cursor is on {want.Name}");
			yield return Press(Keys.Z);
		}

		private static List<Encounter> Living() => B.LabEnemies.Where(e => !e.Out && e.E.Alive).Select(e => e.E).ToList();

		/// <summary>FIGHT the n-th enemy with the first weapon, after dropping it to 1 HP so any hit kills.</summary>
		private IEnumerable FightAndKill(int index, bool checkKilled = true)
		{
			Encounter target = Living()[index];
			foreach (NPC m in target.Members())
				m.life = 1;
			yield return Choose(0);
			yield return Until(() => B.LabPhase == Phase.WeaponSelect, "the weapon list", skipText: false);
			Check(B.LabWeaponCount > 0, "no weapons listed");
			yield return Press(Keys.Z);
			yield return PickEnemy(index);
			yield return Until(() => B.LabPhase == Phase.FightBar, "the FIGHT bar", skipText: false);
			// Mash Z until the bar is done
			int t = 0;
			while (B.LabPhase == Phase.FightBar)
			{
				Check(++t < 60 * 20, "the FIGHT bar never finished");
				down.Add(Keys.Z);
				yield return null;
				down.Remove(Keys.Z);
				yield return null;
			}
			if (checkKilled)
				Check(!target.Alive, $"{target.Name} survived the hit with 1 HP");
		}

		/// <summary>
		/// A modded boss that refuses to die on the lethal hit (and plays its death in its AI): the battle ends anyway and
		/// it dies in the world afterwards. Also the stage a modded boss is sized against.
		/// </summary>
		private IEnumerable ModdedDeath()
		{
			yield return Until(() => !BattleSystem.Active, "no battle", 60 * 10);
			ClearEnemies();
			int type = ModContent.NPCType<LabDyingBoss>();
			var (turnDamage, hp, defense) = BattleSystem.BossStage(type);
			Log($"  modded boss stage: {Lang.GetNPCNameValue(TestLoadoutPlayer.ProgressStage() ?? 0)} ({hp:0} HP, {defense:0} defense, {turnDamage:0} a turn)");
			yield return StartWith(type);
			Check(B.LabTarget is GenericBoss, $"the lab boss is {B.LabTarget?.GetType().Name}");
			NPC boss = B.LabTarget.Npc;
			yield return Menu();
			yield return FightAndKill(0, checkKilled: false);
			var dying = boss.ModNPC as LabDyingBoss;
			Log($"  after the lethal hit: dying {dying?.Dying}, life {boss.life}, invulnerable {boss.dontTakeDamage}");
			Check(dying?.Dying == true, "the lab boss didn't refuse to die (the test isn't testing anything)");
			yield return Until(() => !BattleSystem.Active, "the battle ending after the refused death", 60 * 20);
			yield return Until(() => !boss.active, "the boss finishing its death in the world", 60 * 5);
			Log("  the battle ended and the boss died in the world");
		}

		private IEnumerable Spare(int index)
		{
			yield return Choose(3);
			yield return PickEnemy(index);
		}

		/// <summary>Spawns enemies around the player and starts the battle with the first, like /mmbattle group.</summary>
		private static IEnumerable StartWith(params int[] types)
		{
			NPC first = null;
			for (int i = 0; i < types.Length; i++)
			{
				int idx = NPC.NewNPC(P.GetSource_FromThis(), (int)P.Center.X + 160 + i * 70, (int)P.Center.Y - 40 - (i % 2) * 50, types[i]);
				first ??= Main.npc[idx];
			}
			BattleSystem.QueueStart(first, 20);
			int t = 0;
			while (!BattleSystem.Active)
			{
				if (++t > 60 * 5)
				{
					NPC root = EncounterRegistry.ResolveRoot(first);
					throw new LabFail($"the battle never started: npc active {first.active} life {first.life}, player dead {P.dead} active {P.active} " +
						$"whoAmI {P.whoAmI}/{Main.myPlayer}, single {MercyMode.IsSingleplayer}, eligible {EncounterRegistry.Eligible(root)}, " +
						$"canStart {BattleSystem.CanStart(root, P, true)}");
				}
				yield return null;
			}
		}

		private IEnumerable WaitForEnd() => Until(() => !BattleSystem.Active, "the battle ending", 60 * 30);

		/// <summary>Watches one enemy turn: who attacks and whether bullets know who fired them.</summary>
		private IEnumerable WatchEnemyTurn(int expectedAttackers)
		{
			yield return Until(() => B.LabPhase is Phase.EnemyTurn or Phase.Outro or Phase.None, "the enemy turn");
			if (B.LabPhase != Phase.EnemyTurn)
				yield break;
			var owners = new HashSet<Encounter>();
			int t = 0;
			while (B.LabPhase == Phase.EnemyTurn && t++ < 60 * 20)
			{
				foreach (Bullet b in B.Bullets)
					if (b.Owner != null)
						owners.Add(b.Owner);
				yield return null;
			}
			Log($"  enemy turn: bullets from {owners.Count} enemies ({string.Join(", ", owners.Select(o => o.Name))}), HP {P.statLife}/{P.statLifeMax2}");
			Check(owners.Count >= 1, "no bullet had an owner");
			Check(owners.Count <= expectedAttackers, $"{owners.Count} enemies attacked, expected at most {expectedAttackers}");
			Check(owners.All(o => Living().Contains(o)), "a spared or defeated enemy attacked");
		}

		// ================================================================== scenarios

		private IEnumerable SquadFight()
		{
			yield return StartWith(NPCID.Zombie, NPCID.Zombie, NPCID.Zombie);
			var all = B.LabEnemies;
			Log($"  opened with {all.Count} enemies: \"{B.LabText}\"");
			Check(all.Count == 3, $"expected 3 enemies, got {all.Count}");
			Check(all.Select(e => e.E.Slot).Distinct().Count() == 3 && all.All(e => e.E.Slot != null), "enemies don't have their own spots");

			yield return Menu();
			// Last one first, to check the cursor wraps and the target follows it. Leftover hits may take out more.
			yield return FightAndKill(2);
			int left = Living().Count;
			Check(left <= 2, $"expected at most 2 left, {left} living");
			if (left > 0)
			{
				yield return Until(() => B.LabPhase != Phase.FightResult, "the end of the FIGHT", skipText: false);
				Check(B.LabPhase is Phase.EnemyTalk or Phase.EnemyIntro or Phase.EnemyTurn, $"expected the enemy turn right after the kill, got {B.LabPhase}");
				yield return WatchEnemyTurn(left);
			}
			// Keep fighting until everyone is down, each turn's attackers matching who's left
			int guard = 0;
			while (BattleSystem.Active && Living().Count > 0)
			{
				Check(++guard < 5, "too many turns");
				yield return Menu();
				if (!BattleSystem.Active || B.LabPhase != Phase.Menu)
					break;
				yield return FightAndKill(0);
				if (Living().Count > 0)
					yield return WatchEnemyTurn(Living().Count);
			}
			yield return WaitForEnd();
			Check(Main.npc.Count(n => n.active && n.type == NPCID.Zombie) == 0, "zombies still around after the battle");
		}

		private IEnumerable GoblinSquadSpare()
		{
			// A goblin invasion in progress: spares should count toward it like kills
			Main.invasionType = InvasionID.GoblinArmy;
			Main.invasionSize = Main.invasionSizeStart = 80;
			yield return StartWith(NPCID.GoblinPeon, NPCID.GoblinThief, NPCID.GoblinSorcerer);
			var all = B.LabEnemies;
			Log($"  opened with {all.Count}: \"{B.LabText}\"");
			Check(all.Count == 3, $"expected 3 goblins, got {all.Count}");
			Check(all.All(e => e.E is ArmyEnemy a && a.Kind == ArmyKind.Goblins), "not all goblins are army enemies");

			yield return Menu();
			Encounter first = Living()[0];
			first.Mercy = 100f;
			float otherBefore = Living()[1].Mercy;
			yield return Spare(0);
			var seen = new List<string>();
			yield return ReadUntil(seen, Phase.EnemyIntro, Phase.EnemyTurn, Phase.Outro);
			Log($"  after the spare: {string.Join(" | ", seen.Select(l => l.Replace("\n", " ")))}");
			Check(seen.Any(l => l.Contains("other goblins")), "no squad line after the spare");
			Check(!Living().Contains(first), "the spared goblin is still fighting");
			Check(Living().Count == 2, $"expected 2 left, {Living().Count} living");
			Log($"  squad MERCY {otherBefore:0} -> {Living()[0].Mercy:0} after the spare; invasion {Main.invasionSize}/{Main.invasionSizeStart}");
			Check(Living()[0].Mercy >= otherBefore + ArmyEnemy.MoraleOnSpare - 0.1f, "squad MERCY didn't rise after the spare");
			Check(Main.invasionSize < 80, "the spare didn't count toward the invasion");

			yield return WatchEnemyTurn(2);
			yield return Menu();
			foreach (Encounter e in Living())
				e.Mercy = 100f;
			yield return Spare(1);
			yield return Menu();
			Check(Living().Count == 1, "expected 1 goblin left");
			yield return Spare(0);
			yield return WaitForEnd();
			Log($"  invasion {Main.invasionSize}/{Main.invasionSizeStart} after sparing all three");
			Check(Main.invasionSize <= 80 - 3, "not every spare counted toward the invasion");
		}

		private IEnumerable ArmyEnrage()
		{
			yield return StartWith(NPCID.PirateDeckhand, NPCID.PirateCorsair);
			Check(B.LabEnemies.Count == 2, "expected 2 pirates");
			yield return Menu();
			yield return FightAndKill(0);
			Check(Living().Count == 1 && Living()[0] is EnemyEncounter { Enraged: true }, "the other pirate didn't get enraged");
			// No "was defeated" box while others remain: straight to the bullet box
			yield return Until(() => B.LabPhase != Phase.FightResult, "the end of the FIGHT", skipText: false);
			Check(B.LabPhase is Phase.EnemyTalk or Phase.EnemyIntro or Phase.EnemyTurn, $"expected the enemy turn right after the kill, got {B.LabPhase}");
			yield return WatchEnemyTurn(1);
			yield return Menu();
			yield return FightAndKill(0);
			yield return WaitForEnd();
		}

		private IEnumerable ActSecondTarget()
		{
			yield return StartWith(NPCID.BlueSlime, NPCID.BlueSlime);
			Check(B.LabEnemies.Count == 2, "expected 2 slimes");
			yield return Menu();
			Encounter a = Living()[0], b = Living()[1];
			float aBefore = a.Mercy, bBefore = b.Mercy;
			yield return Choose(1);
			yield return PickEnemy(1);
			yield return Until(() => B.LabPhase == Phase.ActSelect, "the ACT list", skipText: false);
			// The last act is usually the MERCY one; Check is first
			yield return Press(Keys.Right);
			yield return Press(Keys.Z);
			yield return Until(() => B.LabPhase != Phase.ActSelect, "the act running", skipText: false);
			Log($"  ACT on the second slime: MERCY {aBefore:0}/{bBefore:0} -> {a.Mercy:0}/{b.Mercy:0}");
			Check(a.Mercy == aBefore, "the act changed the wrong slime");
			yield return WatchEnemyTurn(2);
			yield return Menu();
			// Mixed ending: spare the one we acted on, defeat the other
			b.Mercy = 100f;
			yield return Spare(Living().IndexOf(b));
			yield return Menu();
			Check(Living().Count == 1 && Living()[0] == a, "the spare took the wrong slime");
			yield return FightAndKill(0);
			yield return WaitForEnd();
		}

		private IEnumerable BossAlone()
		{
			for (int i = 0; i < 2; i++)
				NPC.NewNPC(P.GetSource_FromThis(), (int)P.Center.X - 120 - i * 60, (int)P.Center.Y - 20, NPCID.Zombie);
			yield return StartWith(NPCID.EyeofCthulhu);
			Check(B.LabEnemies.Count == 1, $"the boss brought {B.LabEnemies.Count - 1} zombies along");
			yield return Menu();
			yield return Choose(4); // DEFEND
			yield return WatchEnemyTurn(1);
			yield return Menu();
			foreach (NPC m in B.LabTarget.Members().ToList())
				m.active = false;
			yield return WaitForEnd();
		}

		private IEnumerable BossKill(int type)
		{
			yield return StartWith(type);
			Check(B.LabEnemies.Count == 1 && B.LabTarget.Slot == null, "a boss should fight alone, in its own spot");
			yield return Menu();
			yield return FightAndKill(0);
			yield return Until(() => B.LabPhase == Phase.Message, "the win message", skipText: false);
			Check(B.LabText.Contains("YOU WON"), $"expected the win text, got \"{B.LabText}\"");
			yield return WaitForEnd();
		}

		/// <summary>
		/// Bosses can be spared, but only the hard way: an ACT gives half its listed MERCY, SPARE below 100% is refused,
		/// a FIGHT turn halves the MERCY (once, however many bolts land), and at 100% SPARE ends the fight.
		/// </summary>
		private IEnumerable BossSpare()
		{
			yield return StartWith(NPCID.EyeofCthulhu);
			yield return Menu();
			Encounter eye = B.LabTarget;
			Check(eye.Mercy == 0f, $"the Eye started with MERCY ({eye.Mercy})");

			// ACT: the first non-Check act (Stare back, 30 listed) gives 15
			yield return Choose(1);
			yield return PickEnemy(0);
			yield return Until(() => B.LabPhase == Phase.ActSelect, "the ACT list", skipText: false);
			yield return Press(Keys.Right);
			yield return Press(Keys.Z);
			yield return Until(() => B.LabPhase != Phase.ActSelect, "the act running", skipText: false);
			Log($"  one ACT on the Eye: MERCY {eye.Mercy:0.##}");
			Check(eye.Mercy > 0f && eye.Mercy <= 30f * Encounter.BossMercyScale + 0.01f, $"expected 0 < MERCY <= {30f * Encounter.BossMercyScale}, got {eye.Mercy}");
			yield return Menu();

			// Below 100%: refused
			eye.Mercy = 60f;
			yield return Spare(0);
			yield return Until(() => B.LabPhase == Phase.Message, "the spare message", skipText: false);
			// (The raw line: the text box wraps it across lines)
			Check(B.LabRawText.Contains("won't back down"), $"expected the boss to refuse, got \"{B.LabRawText}\"");
			Check(Main.npc.Any(n => n.active && n.type == NPCID.EyeofCthulhu), "the Eye was spared below 100% MERCY");
			yield return Menu();

			// FIGHT (it survives: full HP): MERCY halves once
			yield return Choose(0);
			yield return Until(() => B.LabPhase == Phase.WeaponSelect, "the weapon list", skipText: false);
			yield return Press(Keys.Z);
			yield return PickEnemy(0);
			yield return Until(() => B.LabPhase == Phase.FightBar, "the FIGHT bar", skipText: false);
			int t = 0;
			while (B.LabPhase == Phase.FightBar)
			{
				Check(++t < 60 * 20, "the FIGHT bar never finished");
				down.Add(Keys.Z);
				yield return null;
				down.Remove(Keys.Z);
				yield return null;
			}
			Log($"  after a FIGHT turn: MERCY {eye.Mercy:0.##}, HP {eye.Npc.life}/{eye.Npc.lifeMax}");
			Check(eye.Npc.life < eye.Npc.lifeMax, "the FIGHT turn never hit");
			Check(Math.Abs(eye.Mercy - 60f * Encounter.BossFightMercyKeep) < 0.01f, $"expected MERCY {60f * Encounter.BossFightMercyKeep} after one FIGHT turn, got {eye.Mercy}");
			yield return Menu();

			// 100%: spared
			eye.Mercy = 100f;
			yield return Spare(0);
			yield return Until(() => B.LabPhase == Phase.Message, "the spare message", skipText: false);
			Check(B.LabRawText.Contains("spared"), $"expected the spare line, got \"{B.LabRawText}\"");
			yield return WaitForEnd();
			Check(!Main.npc.Any(n => n.active && n.type == NPCID.EyeofCthulhu), "the Eye is still around after the spare");
		}

		/// <summary>A swing or shot from before the battle (or still in the world) never hurts the enemy during it.</summary>
		/// <summary>
		/// The multiplayer server's bookkeeping, run directly (the lab has no game clients): who gets pulled into a
		/// battle, which NPCs freeze, the ready barrier and its timeout, shared MERCY, spares and leaving.
		/// </summary>
		private IEnumerable MultiplayerServer()
		{
			BattleNet.Reset();
			BattleNet.LabCapture = true;
			BattleNet.LabSent.Clear();
			var fakes = new[] { 1, 2, 3, 4 };
			try
			{
				// Players 1, 2 and 4 stand nearby, 3 far away
				foreach (int i in fakes)
				{
					var f = new Player { name = "Ally" + i, whoAmI = i };
					Main.player[i] = f;
					f.active = true;
					f.statLifeMax = f.statLifeMax2 = f.statLife = 100;
					f.position = P.position + new Vector2(i == 3 ? 4000f : 40f * i, 0f);
				}
				NPC Spawn(int x) => Main.npc[NPC.NewNPC(P.GetSource_FromThis(), (int)P.Center.X + x, (int)P.Center.Y - 40, NPCID.Zombie)];
				NPC z1 = Spawn(200), z2 = Spawn(-200), z3 = Spawn(260);
				z1.velocity = new Vector2(3f, 0f);
				z2.velocity = new Vector2(-2f, 1f);

				int id = BattleNet.ServerStartBattle(0, new List<NPC> { z1, z3 });
				var party = BattleNet.LabPlayers(id);
				Log($"  battle {id}: party {string.Join(",", party)}; sent {string.Join(" ", BattleNet.LabSent)}");
				Check(id > 0, "no battle was made");
				Check(party.SequenceEqual(new[] { 0, 1, 2 }), $"party {string.Join(",", party)}, expected 0,1,2 (3 is far, 4 is past the limit)");
				Check(BattleNet.IsFrozen(z1) && BattleNet.IsFrozen(z3), "the battle's enemies aren't frozen");
				Check(!BattleNet.IsFrozen(z2), "an enemy outside the battle froze");
				Check(z1.velocity == Vector2.Zero, "a frozen enemy kept moving");
				Check(new[] { 0, 1, 2 }.All(i => BattleNet.LabSent.Contains($"JoinBattle>{i}")), "not every party member was told to join");
				Check(BattleNet.LabSent.Contains("Frozen>all") && BattleNet.LabSent.Contains("BattleState>all"), "everyone wasn't told about the battle");
				Check(BattleNet.InBattle(1) && !BattleNet.InBattle(3), "InBattle is wrong");
				// Out in the world, nobody can hurt a player who's in a battle
				Check(BattleNet.IsBattling(1) && !BattleNet.IsBattling(3), "IsBattling is wrong");
				Check(!Main.player[3].GetModPlayer<BattleNetPlayer>().CanHitPvp(new Item(ItemID.CopperShortsword), Main.player[1]),
					"a player outside the battle could hit one inside it");
				Check(Main.player[1].GetModPlayer<BattleNetPlayer>().CanHitPvp(new Item(ItemID.CopperShortsword), Main.player[3]),
					"a player outside any battle couldn't be hit");
				Check(BattleNet.ServerStartBattle(4, new List<NPC> { z1 }) == -1, "a second battle took a frozen enemy");
				BattleNet.ServerJoin(4, z1);
				Check(!BattleNet.InBattle(4), "a fourth player joined a full party");

				int Sent(string m) => BattleNet.LabSent.Count(x => x.StartsWith(m + ">"));
				// Nobody acts until all three have picked
				BattleNet.LabSent.Clear();
				BattleNet.ServerReady(0, id, 1);
				BattleNet.ServerReady(1, id, 6);
				Check(Sent("TurnOf") == 0, "someone acted before everyone had picked");
				BattleNet.ServerReady(2, id, 3);
				// Player 0 picked FIGHT, 1 ACT, 2 ITEM: the ACT and the ITEM go first, one at a time, then the FIGHT
				Check(BattleNet.LabStage(id) == BattleNet.Stage.Acting && BattleNet.LabStep(id).SequenceEqual(new[] { 1 }), $"step {string.Join(",", BattleNet.LabStep(id))}, expected the ACT (1) first");
				Check(Sent("TurnOf") == 3, "the turn wasn't announced to all three");
				BattleNet.ServerActionDone(0, id);
				Check(BattleNet.LabStep(id).SequenceEqual(new[] { 1 }), "player 0 ended player 1's turn");
				BattleNet.ServerActionDone(1, id);
				Check(BattleNet.LabStep(id).SequenceEqual(new[] { 2 }), "the ITEM (2) isn't next");
				BattleNet.ServerActionDone(2, id);
				Check(BattleNet.LabStep(id).SequenceEqual(new[] { 0 }), "the FIGHT (0) isn't last");
				Check(Sent("BeginEnemyTurn") == 0, "the bullet box opened before the last action");
				BattleNet.ServerActionDone(0, id);
				Check(BattleNet.LabStage(id) == BattleNet.Stage.EnemyTurn && Sent("BeginEnemyTurn") == 3, "the bullet box didn't open for all three");

				// Someone leaves; a newcomer presses the join key: they watch, then jump in at the next bullet box
				BattleNet.ServerLeave(2, id);
				BattleNet.LabSent.Clear();
				BattleNet.ServerJoin(4, z1);
				Check(BattleNet.LabPending(id).SequenceEqual(new[] { 4 }) && BattleNet.LabSent.Contains("JoinBattle>4"), "the newcomer wasn't queued");
				BattleNet.ServerReady(4, id, 1);
				BattleNet.ServerReady(0, id, 1);
				BattleNet.ServerReady(1, id, 1);
				Check(BattleNet.LabCurrent(id) == 0, "a watcher held up (or joined) the round");
				BattleNet.ServerActionDone(0, id);
				BattleNet.ServerActionDone(1, id);
				Check(BattleNet.LabPlayers(id).SequenceEqual(new[] { 0, 1, 4 }) && BattleNet.LabPending(id).Count == 0, "the newcomer didn't jump in at the bullet box");
				Check(BattleNet.LabSent.Contains("BeginEnemyTurn>4"), "the newcomer isn't in the bullet box");

				// Everyone picked FIGHT: they all fight at once; the step ends when every one of them is done
				BattleNet.ServerReady(0, id, 1);
				BattleNet.ServerReady(1, id, 1);
				BattleNet.ServerReady(4, id, 1);
				Check(BattleNet.LabStep(id).SequenceEqual(new[] { 0, 1, 4 }), $"step {string.Join(",", BattleNet.LabStep(id))}, expected all three fighting together");
				BattleNet.ServerActionDone(1, id);
				Check(BattleNet.LabStage(id) == BattleNet.Stage.Acting, "the FIGHT step ended before everyone finished");
				// One of them leaves mid-FIGHT, another never finishes: the step still ends (timeout)
				BattleNet.ServerLeave(0, id);
				Check(BattleNet.LabStage(id) == BattleNet.Stage.Acting, "the FIGHT step ended with player 4 still fighting");
				for (int t = 0; t <= BattleNet.ActTimeoutTicks + 1; t++)
					BattleNet.ServerUpdate();
				Check(BattleNet.LabStage(id) == BattleNet.Stage.EnemyTurn, "a stuck FIGHT never timed out");
				// One AFK player: the others go ahead after the wait
				BattleNet.ServerReady(1, id, 1);
				for (int t = 0; t <= BattleNet.ChooseTimeoutTicks + 1; t++)
					BattleNet.ServerUpdate();
				Check(BattleNet.LabStage(id) == BattleNet.Stage.Acting && BattleNet.LabCurrent(id) == 1, "the wait for an AFK player never timed out");
				BattleNet.ServerActionDone(1, id);

				// MERCY adds up across the party, capped at 100
				BattleNet.ServerAddMercy(z1, 40f);
				BattleNet.ServerAddMercy(z1, 40f);
				Check(Math.Abs(z1.GetGlobalNPC<MercyGlobalNPC>().Mercy - 80f) < 0.01f, $"MERCY {z1.GetGlobalNPC<MercyGlobalNPC>().Mercy}, expected 80");
				BattleNet.ServerAddMercy(z1, 40f);
				Check(z1.GetGlobalNPC<MercyGlobalNPC>().Mercy == 100f, "MERCY went past 100");

				// A spare goes through the server: the enemy leaves, the others hear about it (not the one who spared)
				BattleNet.LabSent.Clear();
				BattleNet.ServerSpare(0, z1);
				Check(!z1.active, "the spared enemy is still there");
				Check(BattleNet.LabSent.Contains("Spared>1") && !BattleNet.LabSent.Contains("Spared>0"), $"spare sent {string.Join(" ", BattleNet.LabSent)}");
				Check(z1.playerInteraction[1] && z1.playerInteraction[4], "the party doesn't count for the boss bags");

				// Only a battle's own enemies can be killed through it
				BattleNet.ServerKill(0, new List<NPC> { z2 });
				Check(z2.active, "KillMembers killed an enemy outside the battle");
				BattleNet.ServerKill(0, new List<NPC> { z3 });
				Check(!z3.active, "KillMembers didn't kill a battle member");

				// Every enemy gone: the battle counts as won, nobody can join it, it stops showing as a battle
				BattleNet.ServerUpdate();
				Check(BattleNet.LabStage(id) == BattleNet.Stage.Over, $"stage {BattleNet.LabStage(id)} after every enemy went, expected Over");
				BattleNet.ServerJoin(2, z1);
				Check(!BattleNet.InBattle(2), "someone joined a battle that was already won");

				// Everyone leaves: the battle closes and its enemies are let go
				BattleNet.LabSent.Clear();
				BattleNet.ServerLeave(1, id);
				BattleNet.ServerDisconnect(4);
				Check(BattleNet.LabBattleCount == 0, "the battle stayed open with nobody in it");
				Check(BattleNet.LabSent.Contains("Unfrozen>all"), "clients weren't told the battle ended");

				// The whole party gone mid-battle (died or left): its enemies despawn, they aren't let go or killed
				int id2 = BattleNet.ServerStartBattle(3, new List<NPC> { z2 });
				// Player 3 is far from everyone: only close players come along, even if others stand by the enemy
				Check(BattleNet.LabPlayers(id2).SequenceEqual(new[] { 3 }), $"party {string.Join(",", BattleNet.LabPlayers(id2))}: players far from the starter were pulled in");
				Check(z2.velocity == Vector2.Zero && BattleNet.IsFrozen(z2), "z2 didn't freeze");
				BattleNet.ServerLeave(3, id2);
				Check(!z2.active, "z2 stayed in the world after its party left mid-battle");
				Check(!BattleNet.IsFrozen(z2), "z2 stayed frozen");
				Log("  server bookkeeping ok");
			}
			finally
			{
				foreach (int i in fakes)
					Main.player[i].active = false;
				BattleNet.LabCapture = false;
				BattleNet.Reset();
			}
			yield break;
		}

		private IEnumerable NoWorldHits()
		{
			// Mid-swing and with an arrow already flying when the battle starts
			P.itemAnimation = P.itemAnimationMax = 30;
			int arrow = Projectile.NewProjectile(P.GetSource_FromThis(), P.Center + new Vector2(300f, 0f), Vector2.Zero, ProjectileID.WoodenArrowFriendly, 20, 0f, 0);
			yield return StartWith(NPCID.Zombie);
			Check(P.itemAnimation == 0, $"the swing kept going into the battle ({P.itemAnimation})");
			Check(!Main.projectile[arrow].active, "the arrow from before the battle is still flying");
			NPC z = B.LabTarget.Npc;
			int life = z.life;
			// A friendly shot sitting right on the enemy for a second
			int shot = Projectile.NewProjectile(P.GetSource_FromThis(), z.Center, Vector2.Zero, ProjectileID.WoodenArrowFriendly, 20, 0f, 0);
			yield return Wait(60);
			Main.projectile[shot].active = false;
			Check(z.life == life, $"the enemy took damage outside FIGHT ({life} -> {z.life})");
			yield return Menu();
			yield return FightAndKill(0);
			yield return WaitForEnd();
		}

		/// <summary>A fast weapon's later hits move on to the next enemy once its target is down.</summary>
		private IEnumerable MultiHitSpillsOver()
		{
			Item saved = P.inventory[0];
			P.inventory[0] = new Item(ItemID.CopperShortsword);
			try
			{
				yield return StartWith(NPCID.Zombie, NPCID.Zombie, NPCID.Zombie);
				yield return Menu();
				foreach (Encounter e in Living())
					foreach (NPC m in e.Members())
						m.life = 1;
				yield return FightAndKill(0);
				yield return Until(() => B.LabPhase != Phase.FightResult, "the end of the FIGHT", skipText: false);
				int down = B.LabEnemies.Count(e => !e.E.Alive);
				Log($"  one FIGHT with a Copper Shortsword took down {down} of 3");
				Check(down >= 2, "the later hits didn't carry on to the next enemy");
				foreach (NPC n in Main.npc)
					if (n.active && n.type == NPCID.Zombie)
						n.active = false;
				yield return WaitForEnd();
			}
			finally
			{
				P.inventory[0] = saved;
			}
		}

		// ================================================================== attack sweeps

		private static int lastStartFailed;

		/// <summary>Like StartWith, but a battle that never starts is reported (some bosses can't spawn here) instead of failing.</summary>
		private IEnumerable TryStartWith(params int[] types)
		{
			lastStartFailed = 0;
			NPC first = null;
			for (int i = 0; i < types.Length; i++)
			{
				int idx = NPC.NewNPC(P.GetSource_FromThis(), (int)P.Center.X + 160 + i * 70, (int)P.Center.Y - 40 - (i % 2) * 50, types[i]);
				first ??= Main.npc[idx];
			}
			BattleSystem.QueueStart(first, 20);
			int t = 0;
			while (!BattleSystem.Active)
			{
				if (++t > 60 * 8)
				{
					lastStartFailed = 1;
					yield break;
				}
				yield return null;
			}
		}

		/// <summary>
		/// Plays one enemy's turns 0..count-1 (DEFEND each time, healed every tick) and checks every attack runs:
		/// spawns something, doesn't crash, and hands the turn back.
		/// </summary>
		private IEnumerable SweepAttacks(string label, int count, params int[] types) => SweepAttacks(label, count, 1f, types);

		/// <summary>Every attack in turn; <paramref name="life"/> below 1 hurts the boss first, for its phase-2 versions.</summary>
		private IEnumerable SweepAttacks(string label, int count, float life, params int[] types)
		{
			yield return TryStartWith(types);
			if (life < 1f && lastStartFailed == 0)
				foreach (NPC m in B.LabTarget.Members().ToList())
					m.life = Math.Max(1, (int)(m.lifeMax * life));
			if (lastStartFailed != 0)
			{
				Log($"  SKIP {label}: the battle didn't start here");
				foreach (NPC n in Main.npc)
					if (n.active && !n.townNPC)
						n.active = false;
				yield break;
			}
			Encounter e = B.LabTarget;
			var seen = new List<string>();
			for (int i = 0; i < count; i++)
			{
				yield return Menu();
				if (!BattleSystem.Active)
					break;
				e.Turn = i;
				Heal();
				// Keep the boss away from its desperation turn: this sweeps its normal attacks
				e.DesperationUsed = true;
				yield return Choose(4);
				yield return Until(() => B.LabPhase is Phase.EnemyTurn or Phase.None or Phase.Outro, "the enemy turn");
				string name = B.LabAttack is Combo ? "Combo" : B.LabAttack?.GetType().Name ?? "?";
				SoulMode mode = B.SoulMode;
				int most = 0, ticks = 0;
				while (B.LabPhase == Phase.EnemyTurn)
				{
					Heal();
					most = Math.Max(most, B.Bullets.Count);
					ticks++;
					Check(ticks < 60 * 40, $"{label} attack {i} ({name}) never ended");
					yield return null;
				}
				Check(B.LabPhase != Phase.Death, $"{label} attack {i} killed the player at full health: {B.LabDeath}");
				seen.Add($"{i}:{name}{(mode != SoulMode.Red ? "/" + mode : "")}({most})");
				Check(most > 0, $"{label} attack {i} ({name}) spawned nothing");
			}
			Log($"  {label} [{e.GetType().Name}]: {string.Join(" ", seen)}");
			foreach (NPC n in Main.npc)
				if (n.active && !n.townNPC)
					n.active = false;
			yield return Until(() => !BattleSystem.Active, "the battle ending", 60 * 30);
		}

		private IEnumerable AttacksEnemies()
		{
			var families = new (string, int)[]
			{
				("slime", NPCID.BlueSlime), ("fighter", NPCID.Zombie), ("flier", NPCID.DemonEye), ("caster", NPCID.DarkCaster),
				("worm", NPCID.GiantWormHead), ("water", NPCID.Piranha), ("spider", NPCID.Herpling), ("mimic", NPCID.Mimic),
				("charger", NPCID.Unicorn), ("spirit", NPCID.CursedSkull), ("blade", NPCID.EnchantedSword), ("snapper", NPCID.Antlion),
				("generic", NPCID.Harpy),
			};
			foreach (var (label, type) in families)
				yield return SweepAttacks(label, 7, type);
		}

		/// <summary>Enemies with their own attack (EnemySignatures): turn 0 is theirs.</summary>
		private IEnumerable AttacksSignatures()
		{
			var types = new (string, int)[]
			{
				("skeleton", NPCID.Skeleton), ("angry bones", NPCID.AngryBones), ("cave bat", NPCID.CaveBat), ("hellbat", NPCID.Hellbat),
				("hornet", NPCID.Hornet), ("eater of souls", NPCID.EaterofSouls), ("face monster", NPCID.FaceMonster), ("ice slime", NPCID.IceSlime),
				("fire imp", NPCID.FireImp), ("lava slime", NPCID.LavaSlime), ("jellyfish", NPCID.BlueJellyfish), ("shark", NPCID.Shark),
				("possessed armor", NPCID.PossessedArmor), ("wraith", NPCID.Wraith), ("pixie", NPCID.Pixie), ("mummy", NPCID.Mummy),
				("werewolf", NPCID.Werewolf), ("meteor head", NPCID.MeteorHead), ("granite", NPCID.GraniteFlyer), ("bone serpent", NPCID.BoneSerpentHead),
				("tim", NPCID.Tim), ("ghost", NPCID.Ghost), ("demon", NPCID.Demon), ("crab", NPCID.Crab), ("vulture", NPCID.Vulture),
				("bee", NPCID.Bee), ("umbrella slime", NPCID.UmbrellaSlime), ("ice elemental", NPCID.IceElemental), ("ice tortoise", NPCID.IceTortoise),
			};
			foreach (var (label, type) in types)
				yield return SweepAttacks(label, 1, type);
		}

		private IEnumerable AttacksArmies()
		{
			var soldiers = new (string, int)[]
			{
				("goblin peon", NPCID.GoblinPeon), ("goblin archer", NPCID.GoblinArcher), ("goblin sorcerer", NPCID.GoblinSorcerer),
				("pirate", NPCID.PirateDeckhand), ("frost legion", NPCID.SnowmanGangsta), ("martian", NPCID.GrayGrunt),
				("pumpkin moon", NPCID.Scarecrow1), ("frost moon", NPCID.ZombieElf), ("old one's army", NPCID.DD2GoblinT1),
				("eclipse", NPCID.SwampThing),
			};
			foreach (var (label, type) in soldiers)
				yield return SweepAttacks(label, 6, type);
		}

		private IEnumerable AttacksBosses()
		{
			var bosses = new (string, int[])[]
			{
				("eye of cthulhu", new int[] { NPCID.EyeofCthulhu }), ("king slime", new int[] { NPCID.KingSlime }),
				("eater of worlds", new int[] { NPCID.EaterofWorldsHead }), ("brain of cthulhu", new int[] { NPCID.BrainofCthulhu }),
				("queen bee", new int[] { NPCID.QueenBee }), ("skeletron", new int[] { NPCID.SkeletronHead }), ("deerclops", new int[] { NPCID.Deerclops }),
				("wall of flesh", new int[] { NPCID.WallofFlesh }), ("queen slime", new int[] { NPCID.QueenSlimeBoss }),
				("twins", new int[] { NPCID.Retinazer, NPCID.Spazmatism }), ("destroyer", new int[] { NPCID.TheDestroyer }),
				("skeletron prime", new int[] { NPCID.SkeletronPrime }), ("plantera", new int[] { NPCID.Plantera }), ("golem", new int[] { NPCID.Golem }),
				("duke fishron", new int[] { NPCID.DukeFishron }), ("empress", new int[] { NPCID.HallowBoss }), ("cultist", new int[] { NPCID.CultistBoss }),
				("moon lord", new int[] { NPCID.MoonLordCore }),
			};
			foreach (var (label, types) in bosses)
				yield return SweepAttacks(label, 9, types);
		}

		/// <summary>
		/// JoJoStands (only with it loaded: lab.ps1 -ExtraMods JoJoStands): a stand summoned through the mod's own
		/// MyPlayer.SpawnStand, and what it spawns, don't start battles when they hit; the mod's Viral Bow (which passes the
		/// player, not the item use, as its source) still does.
		/// </summary>
		private static ModPlayer FindModPlayer(Mod mod, string name)
		{
			foreach (ModPlayer m in P.ModPlayers)
				if (m.Mod == mod && m.Name == name)
					return m;
			return null;
		}

		private IEnumerable JoJoStands()
		{
			if (!ModLoader.TryGetMod("JoJoStands", out Mod jojo))
			{
				Log("  SKIP: JoJoStands isn't loaded");
				yield break;
			}
			ModPlayer mp = FindModPlayer(jojo, "MyPlayer");
			Check(mp != null, "no JoJoStands MyPlayer");
			Type t = mp.GetType();
			foreach (MethodInfo m in t.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).Where(m => m.Name.Contains("SpawnStand")))
				Log($"  {m.Name}({string.Join(", ", m.GetParameters().Select(x => x.ParameterType.Name + " " + x.Name))})");
			foreach (FieldInfo f in t.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).Where(f => f.Name.Contains("Stand") && (f.FieldType == typeof(Item) || f.FieldType.Name.Contains("Item"))))
				Log($"  field {f.FieldType.Name} {f.Name}");
			foreach (PropertyInfo f in t.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).Where(f => f.Name.Contains("Stand")))
				Log($"  prop {f.PropertyType.Name} {f.Name}");

			// Put a stand in the stand slot and summon it the mod's way
			string standItem = new[] { "StarPlatinumT1", "TheWorldT1", "GoldExperienceT1", "KillerQueenT1" }.FirstOrDefault(n => jojo.TryFind(n, out ModItem _));
			Check(standItem != null, "no tier 1 stand item found");
			jojo.TryFind(standItem, out ModItem si);
			Item stand = new Item(si.Type);
			object slot = t.GetField("StandSlot", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)?.GetValue(mp)
				?? t.GetProperty("StandSlot", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)?.GetValue(mp);
			Log($"  stand slot object: {slot?.GetType().FullName ?? "none"}");
			if (slot is Item)
				t.GetField("StandSlot", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)?.SetValue(mp, stand);
			else if (slot != null)
			{
				PropertyInfo itemProp = slot.GetType().GetProperty("SlotItem") ?? slot.GetType().GetProperty("Item");
				FieldInfo itemField = slot.GetType().GetField("SlotItem") ?? slot.GetType().GetField("Item");
				if (itemProp != null && itemProp.CanWrite) itemProp.SetValue(slot, stand);
				else itemField?.SetValue(slot, stand);
				Log($"  stand slot item set via {(itemProp != null ? itemProp.Name : itemField?.Name ?? "nothing")}");
			}
			var before = Main.projectile.Where(p => p.active).Select(p => p.whoAmI).ToHashSet();
			MethodInfo spawn = t.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).FirstOrDefault(m => m.Name == "SpawnStand");
			Check(spawn != null, "no SpawnStand");
			object[] args = spawn.GetParameters().Select(x => x.ParameterType.IsValueType ? Activator.CreateInstance(x.ParameterType) : null).ToArray();
			try
			{
				spawn.Invoke(mp, args);
			}
			catch (Exception e)
			{
				Log("  SpawnStand threw: " + (e.InnerException ?? e).Message);
			}
			var seenTypes = new HashSet<string>();
			var spawned = new List<Projectile>();
			for (int w = 0; w < 30; w++)
			{
				foreach (Projectile p in Main.projectile)
					if (p.active && !before.Contains(p.whoAmI) && p.ModProjectile?.Mod == jojo && !spawned.Contains(p))
						spawned.Add(p);
				yield return null;
			}
			Log($"  after: {string.Join(", ", t.GetFields(BindingFlags.Instance | BindingFlags.Public).Where(f => f.FieldType == typeof(bool) && f.Name.ToLowerInvariant().Contains("stand")).Select(f => f.Name + "=" + f.GetValue(mp)))}");
			spawned = spawned.Where(p => p.active).Concat(spawned.Where(p => !p.active)).ToList();
			Log($"  spawned: {string.Join(", ", spawned.Select(p => $"{p.ModProjectile.Name} minion={p.minion} slots={p.minionSlots} battles={ShotOrigin.StartsBattles(p)}"))}");
			Check(spawned.Count > 0, $"summoning {standItem} spawned nothing");
			Check(spawned.All(p => !ShotOrigin.StartsBattles(p)), "a stand (or its punches) would start battles");

			// The stand's punches: Fists projectiles the stand spawns from itself (StandDamageClass, not minions, so the old
			// summon check let them start battles)
			if (jojo.TryFind("Fists", out ModProjectile fists))
			{
				Projectile punch = Main.projectile[Projectile.NewProjectile(spawned[0].GetSource_FromThis(), spawned[0].Center, Vector2.UnitX * 8f, fists.Type, 20, 0f, P.whoAmI)];
				bool oldRule = !punch.npcProj && !BattleSystem.IsSummonOf(punch, punch.owner);
				Log($"  stand punch ({fists.Name}): minion={punch.minion}, old rule starts battles {oldRule}, now {ShotOrigin.StartsBattles(punch)}");
				Check(!ShotOrigin.StartsBattles(punch), "the stand's punch would start battles");
				spawned.Add(punch);
			}

			// The stand hitting an enemy: no battle
			int idx = NPC.NewNPC(P.GetSource_FromThis(), (int)P.Center.X + 64, (int)P.Center.Y, NPCID.Zombie);
			NPC z = Main.npc[idx];
			z.lifeMax = z.life = 500;
			var hit = new NPC.HitInfo { Damage = 10, HitDirection = 1 };
			ModContent.GetInstance<BattleFreezeNPC>().OnHitByProjectile(z, spawned[0], hit, 10);
			yield return Wait(40);
			Check(!BattleSystem.Active, "the stand's hit started a battle");

			// JoJoStands' Viral Bow passes the player as the source: mid-shot, that still counts as a weapon
			if (jojo.TryFind("ViralBow", out ModItem vb))
			{
				P.inventory[9].SetDefaults(vb.Type);
				int was = P.selectedItem;
				P.selectedItem = 9;
				P.itemAnimation = P.itemAnimationMax = 20;
				Projectile arrow = Main.projectile[Projectile.NewProjectile(P.GetSource_FromThis(), P.Center, Vector2.UnitX, ProjectileID.WoodenArrowFriendly, 10, 0f, P.whoAmI)];
				P.itemAnimation = 0;
				Projectile idle = Main.projectile[Projectile.NewProjectile(P.GetSource_FromThis(), P.Center, Vector2.UnitX, ProjectileID.WoodenArrowFriendly, 10, 0f, P.whoAmI)];
				Log($"  Viral Bow style shot mid-swing: {ShotOrigin.StartsBattles(arrow)}, same spawn with no swing: {ShotOrigin.StartsBattles(idle)}");
				Check(ShotOrigin.StartsBattles(arrow), "a player-sourced shot mid-swing doesn't start battles");
				Check(!ShotOrigin.StartsBattles(idle), "a player-sourced projectile with no swing starts battles");
				arrow.Kill();
				idle.Kill();
				P.selectedItem = was;
				P.inventory[9].TurnToAir();
			}
			z.active = false;
			foreach (Projectile p in spawned)
				p.Kill();
		}

		/// <summary>
		/// Calamity's bosses (only with CalamityMod loaded: lab.ps1 -ExtraMods CalamityMod): each one starts a battle,
		/// plays three enemy turns without crashing, and can be finished with FIGHT. Logs the encounter used, a bullet's
		/// damage and the FIGHT scale so the balance can be checked.
		/// </summary>
		private IEnumerable CalamityBosses()
		{
			if (!ModLoader.TryGetMod("CalamityMod", out Mod cal))
			{
				Log("  SKIP: CalamityMod isn't loaded");
				yield break;
			}
			string[] names =
			{
				"DesertScourgeHead", "Crabulon", "HiveMind", "PerforatorHive", "SlimeGodCore", "Cryogen", "AquaticScourgeHead",
				"BrimstoneElemental", "CalamitasClone", "Leviathan", "AstrumAureus", "PlaguebringerGoliath", "RavagerBody",
				"AstrumDeusHead", "ProfanedGuardianCommander", "Bumblefuck", "Providence", "StormWeaverHead", "CeaselessVoid",
				"Signus", "Polterghast", "OldDuke", "DevourerofGodsHead", "Yharon", "AresBody", "ThanatosHead", "Apollo",
				"SupremeCalamitas", "PrimordialWyrmHead",
			};
			int started = 0, failedToStart = 0;
			var problems = new List<string>();
			foreach (string name in names)
			{
				if (!cal.TryFind(name, out ModNPC mn))
				{
					Log($"  {name}: not in this Calamity version");
					continue;
				}
				if (EncounterRegistry.ModdedNeverBattle(ContentSamples.NpcsByNetId[mn.Type]))
				{
					Log($"  {name}: left as a normal fight (ModdedNeverBattle)");
					continue;
				}
				yield return TryStartWith(mn.Type);
				if (lastStartFailed != 0)
				{
					failedToStart++;
					// The Aquatic Scourge is passive (no contact damage) until provoked, like a critter: no battle is right
					if (name != "AquaticScourgeHead")
						problems.Add($"{name} didn't start a battle");
					Log($"  {name}: NO BATTLE (eligible {EncounterRegistry.Eligible(EncounterRegistry.ResolveRoot(Main.npc.FirstOrDefault(n => n.active && n.type == mn.Type) ?? new NPC()))})");
					foreach (NPC n in Main.npc)
						if (n.active && !n.townNPC)
							n.active = false;
					yield return Wait(30);
					continue;
				}
				started++;
				Encounter e = B.LabTarget;
				Log($"  {name}: {e.GetType().Name} \"{e.Name}\" {e.Life}/{e.LifeMax} HP, {e.Members().Count()} member(s), " +
					$"bullet {BattleSystem.BossBulletDamage(e, 0.8f, 0)} dmg vs {P.statLifeMax2} HP, FIGHT x{BattleSystem.HitScale(e):0.0}");
				var seen = new List<string>();
				for (int i = 0; i < 3 && BattleSystem.Active; i++)
				{
					yield return Menu();
					if (!BattleSystem.Active)
						break;
					Heal();
					e.DesperationUsed = true;
					yield return Choose(4);
					yield return Until(() => B.LabPhase is Phase.EnemyTurn or Phase.None or Phase.Outro, "the enemy turn");
					seen.Add(B.LabAttack is Combo ? "Combo" : B.LabAttack?.GetType().Name ?? "?");
					int ticks = 0;
					while (B.LabPhase == Phase.EnemyTurn)
					{
						Heal();
						Check(++ticks < 60 * 40, $"{name}'s turn {i} never ended");
						yield return null;
					}
				}
				Log($"    attacks: {string.Join(" ", seen)}");
				// Finish it with FIGHT (the boss at 1 HP)
				yield return Menu();
				if (BattleSystem.Active)
				{
					foreach (NPC m in e.Members())
						m.life = 1;
					Heal();
					yield return Choose(0);
					yield return Until(() => B.LabPhase is Phase.WeaponSelect or Phase.EnemySelect or Phase.FightBar, "the FIGHT menu", skipText: false);
					int guard = 0;
					while (BattleSystem.Active && B.LabPhase is Phase.WeaponSelect or Phase.EnemySelect or Phase.FightBar or Phase.FightResult && guard++ < 60 * 20)
					{
						down.Add(Keys.Z);
						yield return null;
						down.Remove(Keys.Z);
						yield return null;
					}
					yield return Until(() => B.LabPhase is Phase.Menu or Phase.EnemyTurn or Phase.EnemyTalk or Phase.EnemyIntro or Phase.Outro or Phase.None, "after the FIGHT");
					Log($"    after FIGHT at 1 HP: alive {e.Alive}, phase {B.LabPhase}, life {e.Life}, members " +
						string.Join(",", e.Members().Take(4).Select(m => $"{m.ModNPC?.Name ?? m.TypeName}#{m.whoAmI} {m.life} rl{m.realLife} dtd{m.dontTakeDamage} imm{m.immortal}")));
					if (e.Alive)
						problems.Add($"{name} survived FIGHT at 1 HP");
				}
				foreach (NPC n in Main.npc)
					if (n.active && !n.townNPC)
						n.active = false;
				yield return Until(() => !BattleSystem.Active, "the battle ending", 60 * 30);
				yield return Wait(30);
			}
			Log($"  Calamity: {started} battles, {failedToStart} didn't start");
			Check(problems.Count == 0, string.Join("; ", problems));
		}

		/// <summary>Every Queen Bee move, healthy and below half HP.</summary>
		private IEnumerable AttacksQueen()
		{
			yield return SweepAttacks("queen bee", 18, NPCID.QueenBee);
			yield return SweepAttacks("queen bee (hurt)", 18, 0.4f, NPCID.QueenBee);
		}

		/// <summary>Every Deerclops move, healthy and below half HP (its full-screen dark turn).</summary>
		private IEnumerable AttacksDeerclops()
		{
			yield return SweepAttacks("deerclops", 17, NPCID.Deerclops);
			yield return SweepAttacks("deerclops (hurt)", 17, 0.4f, NPCID.Deerclops);
		}

		/// <summary>In honey the SOUL wades at under half speed.</summary>
		private IEnumerable HoneyTest()
		{
			try
			{
				yield return ForcedTurn(() => new HoneyFlood { Fill = 1f, RiseTicks = 20 });
				yield return Wait(40);
				float x0 = B.LabSoul.X;
				down.Add(Keys.Left);
				yield return Wait(10);
				down.Remove(Keys.Left);
				float moved = x0 - B.LabSoul.X;
				Log($"  moved {moved:0.0} px in 10 ticks of honey");
				Check(moved > 1f && moved < 12f, $"honey didn't slow the SOUL ({moved:0.0} px)");
			}
			finally
			{
				BattleSystem.LabForcedAttack = null;
			}
			yield return EndForced();
		}

		/// <summary>Every Eye of Cthulhu move (the boss tuned most often), without the full sweep.</summary>
		private IEnumerable AttacksEye()
		{
			yield return SweepAttacks("eye of cthulhu", 9, new int[] { NPCID.EyeofCthulhu });
		}

		/// <summary>Worms are drawn as a chain of segments from the head to the tail, not just their head.</summary>
		private IEnumerable WormChains()
		{
			foreach (var (label, type, tail) in new (string, int, int)[]
			{
				("destroyer", NPCID.TheDestroyer, NPCID.TheDestroyerTail),
				("eater of worlds", NPCID.EaterofWorldsHead, NPCID.EaterofWorldsTail),
				("giant worm", NPCID.GiantWormHead, NPCID.GiantWormTail),
			})
			{
				yield return StartWith(type);
				yield return Menu();
				var chain = B.LabTarget.DrawParts().ToList();
				string kinds = string.Join(" ", chain.Select(n => n.type == type ? "H" : n.type == tail ? "T" : "b"));
				Log($"  {label}: {chain.Count} segments drawn: {kinds}");
				Check(chain.Count >= 5, $"{label}: only {chain.Count} segments in the chain");
				Check(chain[0].type == type && chain[^1].type == tail, $"{label}: the chain doesn't run head to tail ({kinds})");
				foreach (NPC m in B.LabTarget.Members().ToList())
					m.active = false;
				yield return Until(() => !BattleSystem.Active, "the battle ending", 60 * 30);
			}
		}

		// ================================================================== breakable bosses

		/// <summary>FIGHT the part named in the enemy list, after dropping it to 1 HP so the hit breaks it.</summary>
		private IEnumerable FightPart(string part, bool expectLocked = false)
		{
			yield return Choose(0);
			yield return Until(() => B.LabPhase == Phase.WeaponSelect, "the weapon list", skipText: false);
			yield return Press(Keys.Z);
			yield return Until(() => B.LabPhase == Phase.EnemySelect, "the enemy list", skipText: false);
			var rows = B.LabRows;
			int want = rows.FindIndex(r => r.Name == part);
			Check(want >= 0, $"no {part} in the list: {string.Join(", ", rows.Select(r => r.Name + (r.Locked ? " (guarded)" : "")))}");
			int guard = 0;
			while (B.LabListIndex != want)
			{
				Check(++guard < 12, $"couldn't move the cursor to {part}");
				yield return Press(Keys.Down);
			}
			NPC chosen = B.LabTarget.ChosenPart;
			Check(chosen != null && B.LabTarget.PartName(chosen) == part, $"the cursor is on {part} but the chosen part is {(chosen == null ? "none" : B.LabTarget.PartName(chosen))}");
			if (expectLocked)
			{
				yield return Press(Keys.Z);
				yield return Wait(4);
				Check(B.LabPhase == Phase.EnemySelect, $"a guarded {part} could be picked");
				yield return Press(Keys.X);
				yield return Press(Keys.X);
				yield return Until(() => B.LabPhase == Phase.Menu, "back to the menu", skipText: false);
				yield break;
			}
			chosen.life = 1;
			yield return Press(Keys.Z);
			yield return Until(() => B.LabPhase == Phase.FightBar, "the FIGHT bar", skipText: false);
			int t = 0;
			while (B.LabPhase == Phase.FightBar)
			{
				Check(++t < 60 * 20, "the FIGHT bar never finished");
				down.Add(Keys.Z);
				yield return null;
				down.Remove(Keys.Z);
				yield return null;
			}
			Check(!chosen.active || chosen.life <= 0 || !B.LabTarget.Members().Contains(chosen), $"{part} survived the hit with 1 HP");
		}

		private IEnumerable PartsSkeletron()
		{
			yield return StartWith(NPCID.SkeletronHead);
			yield return Menu();
			yield return Choose(0);
			yield return Until(() => B.LabPhase == Phase.WeaponSelect, "the weapon list", skipText: false);
			yield return Press(Keys.Z);
			yield return Until(() => B.LabPhase == Phase.EnemySelect, "the enemy list", skipText: false);
			var rows = B.LabRows.Select(r => r.Name).ToList();
			Log($"  rows: {string.Join(", ", rows)}");
			Check(rows.SequenceEqual(new[] { "SKELETRON", "LEFT HAND", "RIGHT HAND" }), "expected the head and both hands");
			yield return Press(Keys.X);
			yield return Press(Keys.X);
			yield return Until(() => B.LabPhase == Phase.Menu, "back to the menu", skipText: false);

			yield return FightPart("LEFT HAND");
			Check(BattleSystem.Active && B.LabTarget.Alive, "breaking a hand ended the fight");
			yield return Until(() => B.LabPhase is Phase.EnemyTurn, "the enemy turn after the hand broke");
			yield return Menu();
			yield return FightPart("SKELETRON");
			yield return WaitForEnd();
			Check(!Main.npc.Any(n => n.active && n.type == NPCID.SkeletronHand), "a hand outlived the head");
		}

		/// <summary>The Wall of Flesh: its mouth and both eyes are separate targets; an eye breaks alone, the mouth ends it.</summary>
		private IEnumerable PartsWall()
		{
			yield return StartWith(NPCID.WallofFlesh);
			yield return Menu();
			var wall = B.LabTarget as global::MercyMode.Battle.Encounters.WallOfFlesh;
			Check(wall != null, $"the encounter is {B.LabTarget?.GetType().Name}");
			Log($"  eyes: {wall.Eyes.Count}");
			yield return Choose(0);
			yield return Until(() => B.LabPhase == Phase.WeaponSelect, "the weapon list", skipText: false);
			yield return Press(Keys.Z);
			yield return Until(() => B.LabPhase == Phase.EnemySelect, "the enemy list", skipText: false);
			var rows = B.LabRows.Select(r => r.Name).ToList();
			Log($"  rows: {string.Join(", ", rows)}");
			Check(rows.SequenceEqual(new[] { "MOUTH", "LOWER EYE", "UPPER EYE" }), "expected the mouth and both eyes");
			yield return Press(Keys.X);
			yield return Press(Keys.X);
			yield return Until(() => B.LabPhase == Phase.Menu, "back to the menu", skipText: false);

			NPC upper = wall.Eyes.First();
			wall.LabSetEyeHp(upper, 1);
			int mouthLife = wall.CorePart.life;
			yield return FightPart("UPPER EYE");
			Check(!upper.active, "the upper eye didn't break");
			Check(BattleSystem.Active && wall.Alive, "breaking an eye ended the fight");
			Check(wall.CorePart.life < mouthLife, "hitting an eye didn't hurt the wall");
			Check(wall.Eyes.Count == 1, $"{wall.Eyes.Count} eyes left, not 1");
			yield return Until(() => B.LabPhase is Phase.EnemyTurn, "the enemy turn after the eye broke");
			yield return Menu();
			yield return FightPart("MOUTH");
			yield return WaitForEnd();
			Check(!Main.npc.Any(n => n.active && n.type == NPCID.WallofFleshEye), "an eye outlived the mouth");
		}

		/// <summary>Every Wall of Flesh move, healthy and below half HP.</summary>
		private IEnumerable AttacksWall()
		{
			yield return SweepAttacks("wall of flesh", 12, NPCID.WallofFlesh);
			yield return SweepAttacks("wall of flesh (hurt)", 12, 0.4f, NPCID.WallofFlesh);
		}

		private IEnumerable PartsTwins()
		{
			yield return StartWith(NPCID.Retinazer, NPCID.Spazmatism);
			yield return Menu();
			// They spawn on one spot: posed for the battle screen they sit apart, both looking left at the party
			var twins = B.LabTarget.DrawParts().ToList();
			Check(twins.Count == 2, $"{twins.Count} twins drawn, not 2");
			Vector2[] saved = twins.Select(n => n.position).ToArray();
			float[] savedRot = twins.Select(n => n.rotation).ToArray();
			B.LabTarget.PoseForBattle(twins, twins[0], 0, 0f);
			float apart = twins.Count == 2 ? Vector2.Distance(twins[0].Center, twins[1].Center) : 0f;
			bool lookLeft = twins.All(n => Math.Abs(MathHelper.WrapAngle(n.rotation - MathHelper.PiOver2)) < 0.3f);
			for (int i = 0; i < twins.Count; i++)
			{
				twins[i].position = saved[i];
				twins[i].rotation = savedRot[i];
			}
			Log($"  posed {apart:0} px apart, looking left: {lookLeft}");
			Check(apart > 100f, $"the twins are drawn only {apart:0} px apart");
			Check(lookLeft, "a twin doesn't look at the party");
			yield return FightPart("RETINAZER");
			Check(BattleSystem.Active && B.LabTarget.Alive, "breaking one twin ended the fight");
			yield return Until(() => B.LabPhase is Phase.EnemyTurn, "the enemy turn");
			string name = B.LabAttack?.GetType().Name;
			Log($"  Spazmatism alone attacks with {name}");
			Check(name is "Sprinkler" or "LaneDash" or "Forecast", $"the lone Spazmatism used {name}, one of Retinazer's attacks");
			yield return Menu();
			yield return FightPart("SPAZMATISM");
			yield return WaitForEnd();
		}

		private IEnumerable PartsGolem()
		{
			yield return StartWith(NPCID.Golem);
			yield return Menu();
			yield return FightPart("GOLEM", expectLocked: true);
			yield return FightPart("HEAD");
			yield return Until(() => B.LabPhase is Phase.EnemyTurn, "the enemy turn");
			yield return Menu();
			yield return FightPart("GOLEM");
			yield return WaitForEnd();
		}

		// ================================================================== SOUL modes

		/// <summary>Starts a zombie battle whose enemy turns all run one attack, and goes to the first enemy turn.</summary>
		private IEnumerable ForcedTurn(Func<EnemyAttack> attack)
		{
			BattleSystem.LabForcedAttack = attack;
			yield return StartWith(NPCID.Zombie);
			yield return Menu();
			yield return Choose(4);
			yield return Until(() => B.LabPhase == Phase.EnemyTurn, "the enemy turn");
		}

		private IEnumerable EndForced()
		{
			BattleSystem.LabForcedAttack = null;
			foreach (NPC n in Main.npc)
				if (n.active && !n.townNPC)
					n.active = false;
			yield return Until(() => !BattleSystem.Active, "the battle ending", 60 * 30);
		}

		private IEnumerable SoulBlue()
		{
			try
			{
				yield return ForcedTurn(() => new BoneWalls(40));
				Check(B.SoulMode == SoulMode.Blue, $"mode is {B.SoulMode}");
				float floor = B.Box.Bottom - BattleConstants.BoxClampHigh;
				yield return Wait(30);
				Check(Math.Abs(B.LabSoul.Y - floor) < 1f, $"the blue SOUL isn't on the floor ({B.LabSoul.Y} vs {floor})");
				down.Add(Keys.Up);
				yield return Wait(18);
				float peak = B.LabSoul.Y;
				down.Remove(Keys.Up);
				Check(peak < floor - 30f, $"the jump only got to {floor - peak:0} px");
				yield return Wait(70);
				Check(Math.Abs(B.LabSoul.Y - floor) < 1f, "the blue SOUL didn't land again");
				// A tap of Up jumps lower than holding it
				down.Add(Keys.Up);
				yield return Wait(2);
				down.Remove(Keys.Up);
				float lowPeak = floor;
				for (int i = 0; i < 40; i++)
				{
					lowPeak = Math.Min(lowPeak, B.LabSoul.Y);
					yield return null;
				}
				Log($"  held jump {floor - peak:0} px, tapped jump {floor - lowPeak:0} px");
				Check(floor - lowPeak < floor - peak, "a tap jumped as high as a hold");
			}
			finally
			{
				BattleSystem.LabForcedAttack = null;
			}
			yield return EndForced();
		}

		/// <summary>A blue turn with nothing in it but a still platform over the SOUL's head.</summary>
		private sealed class PlatformProbe : EnemyAttack
		{
			public float Top;

			public PlatformProbe()
			{
				Soul = SoulMode.Blue;
				Duration = 900;
			}

			public override void Update(BattleSystem battle, int tick)
			{
				if (tick != 1)
					return;
				Top = battle.Box.Bottom - 42f;
				float x = battle.LabSoul.X + BattleConstants.SoulSize / 2f;
				battle.Spawn(BonePlatforms.Make(new Vector2(x, Top + 3f), Vector2.Zero, 52f));
			}
		}

		/// <summary>Blue SOUL extras: it lands on a platform from below, and falls whichever way gravity points.</summary>
		private IEnumerable SoulGravity()
		{
			var probe = new PlatformProbe();
			try
			{
				yield return ForcedTurn(() => probe);
				yield return Wait(30);
				float floor = B.Box.Bottom - BattleConstants.BoxClampHigh;
				Check(Math.Abs(B.LabSoul.Y - floor) < 1f, $"the blue SOUL isn't on the floor ({B.LabSoul.Y} vs {floor})");
				// Jump up through the platform and land on top of it
				down.Add(Keys.Up);
				yield return Wait(22);
				down.Remove(Keys.Up);
				yield return Wait(60);
				float feet = B.LabSoul.Y + BattleConstants.SoulSize;
				Log($"  feet {feet:0}, platform top {probe.Top:0}, floor {floor + BattleConstants.SoulSize:0}");
				Check(Math.Abs(feet - probe.Top) < 1.5f, "the SOUL didn't land on the platform");
				// Gravity to the right: it falls to the right wall, and Left jumps off it
				B.SetGravity(3);
				yield return Wait(50);
				float wall = B.Box.Right - BattleConstants.BoxClampHigh;
				Check(Math.Abs(B.LabSoul.X - wall) < 1f, $"the SOUL didn't fall right ({B.LabSoul.X:0} vs {wall:0})");
				down.Add(Keys.Left);
				yield return Wait(14);
				down.Remove(Keys.Left);
				Check(B.LabSoul.X < wall - 25f, $"Left didn't jump off the right wall ({wall - B.LabSoul.X:0} px)");
				yield return Wait(60);
				Check(Math.Abs(B.LabSoul.X - wall) < 1f, "the SOUL didn't fall back to the right wall");
				// Up and Down slide along it
				float y0 = B.LabSoul.Y;
				down.Add(Keys.Up);
				yield return Wait(10);
				down.Remove(Keys.Up);
				Check(B.LabSoul.Y < y0 - 10f, "Up didn't slide the SOUL along the wall");
			}
			finally
			{
				BattleSystem.LabForcedAttack = null;
			}
			yield return EndForced();
		}

		/// <summary>
		/// Skeletron's fall: the box stretches past the screen, the SOUL is held still (only up and down), the hero slides
		/// away, then the right wall arrives, the SOUL lands on it and everything is back to normal by the turn's end.
		/// </summary>
		private IEnumerable SideFallTest()
		{
			var fall = new SideFall { MakeSkull = (p, v) => Shots.Ball(p, v, Color.White) };
			try
			{
				yield return ForcedTurn(() => fall);
				int fallAt = fall.FloorFor + 20;
				for (int i = 0; i < fallAt + 90; i++)
				{
					Heal();
					yield return null;
				}
				Check(B.Box.Width > 2000, $"the box didn't stretch ({B.Box.Width} px)");
				Check(B.HeroShift.X < -200f, $"the hero didn't slide away ({B.HeroShift.X:0})");
				float x0 = B.LabSoul.X;
				down.Add(Keys.Left);
				for (int i = 0; i < 20; i++)
				{
					Heal();
					yield return null;
				}
				down.Remove(Keys.Left);
				Check(Math.Abs(B.LabSoul.X - x0) < 3f, $"the held SOUL moved sideways ({x0:0} -> {B.LabSoul.X:0})");
				float y0 = B.LabSoul.Y;
				down.Add(Keys.Up);
				yield return Wait(8);
				down.Remove(Keys.Up);
				Check(B.LabSoul.Y < y0 - 5f, "the held SOUL can't move up");
				// Through to the wall
				int landed = -1;
				for (int i = 0; i < fall.FallFor + 60 && B.LabPhase == Phase.EnemyTurn; i++)
				{
					Heal();
					if (landed < 0 && B.HoldSoulX == null)
						landed = i;
					yield return null;
				}
				Check(landed >= 0, "the SOUL never hit the wall");
				Log($"  hit the wall {landed + fallAt + 90 + 28} ticks in");
				yield return Until(() => B.LabPhase != Phase.EnemyTurn, "the turn ending", 60 * 30);
				Check(B.HeroShift == Vector2.Zero && B.EnemyShift == Vector2.Zero && B.BoxOverride == null, "the camera wasn't reset");
			}
			finally
			{
				BattleSystem.LabForcedAttack = null;
			}
			yield return EndForced();
		}

		private IEnumerable SoulGreen()
		{
			try
			{
				yield return ForcedTurn(() => new ShieldSpears((p, v) => Shots.Ball(p, v, Color.White), 18) { TricksterEvery = 0 });
				Check(B.SoulMode == SoulMode.Green, $"mode is {B.SoulMode}");
				Vector2 centre = B.LabSoul + new Vector2(BattleConstants.SoulSize / 2f);
				Check(Vector2.Distance(centre, B.Box.Center.ToVector2()) < 2f, "the green SOUL isn't in the middle");
				yield return Press(Keys.Right);
				Check(B.LabShieldDir == 1, $"shield faces {B.LabShieldDir}, expected right");
				B.LabBlocks = 0;
				int hp = P.statLife, live = 0;
				// Turn the shield to the nearest spear, like a player would
				while (B.LabPhase == Phase.EnemyTurn)
				{
					live = B.Bullets.Count(b => b.Harmful && !b.Dead);
					Bullet near = B.Bullets.Where(b => b.Harmful && !b.Waiting).OrderBy(b => Vector2.DistanceSquared(b.Position, centre)).FirstOrDefault();
					down.Clear();
					if (near != null)
					{
						Vector2 d = near.Position - centre;
						down.Add(Math.Abs(d.X) > Math.Abs(d.Y) ? (d.X > 0 ? Keys.Right : Keys.Left) : (d.Y > 0 ? Keys.Down : Keys.Up));
					}
					yield return null;
					down.Clear();
					yield return null;
				}
				Log($"  blocked {B.LabBlocks} spears, HP {hp} -> {P.statLife}");
				Check(B.LabBlocks >= 5, "the shield blocked almost nothing");
				Check(live <= 1, $"the shield turn ended with {live} spears still flying");
			}
			finally
			{
				BattleSystem.LabForcedAttack = null;
			}
			yield return EndForced();
		}

		private IEnumerable SoulPurple()
		{
			try
			{
				yield return ForcedTurn(() => new StringRunners((p, v) => Shots.Ball(p, v, Color.White), 40));
				Check(B.SoulMode == SoulMode.Purple, $"mode is {B.SoulMode}");
				float OnString(int i) => B.PurpleStringY(i) - BattleConstants.SoulSize / 2f;
				yield return Wait(20);
				Check(Math.Abs(B.LabSoul.Y - OnString(1)) < 1f, "the purple SOUL isn't on the middle string");
				yield return Press(Keys.Down);
				yield return Wait(12);
				Check(Math.Abs(B.LabSoul.Y - OnString(2)) < 1f, "Down didn't move it to the bottom string");
				yield return Press(Keys.Down);
				yield return Wait(12);
				Check(Math.Abs(B.LabSoul.Y - OnString(2)) < 1f, "it left the strings");
				yield return Press(Keys.Up);
				yield return Wait(4);
				yield return Press(Keys.Up);
				yield return Wait(12);
				Check(Math.Abs(B.LabSoul.Y - OnString(0)) < 1f, "Up didn't move it to the top string");
				float x0 = B.LabSoul.X;
				down.Add(Keys.Left);
				yield return Wait(10);
				down.Clear();
				Check(B.LabSoul.X < x0 - 5f, "it can't slide along the string");
			}
			finally
			{
				BattleSystem.LabForcedAttack = null;
			}
			yield return EndForced();
		}

		private IEnumerable SoulYellow()
		{
			try
			{
				yield return ForcedTurn(() => new Gunships((p, v) => Shots.Ball(p, v, Color.Gray, 1f, 2.4f), (p, v) => Shots.Ball(p, v, Color.Red), 40) { Toughness = 3 });
				Check(B.SoulMode == SoulMode.Yellow, $"mode is {B.SoulMode}");
				B.LabBroken = 0;
				int bigShots = 0, t = 0;
				// Line up with the nearest ship and tap Z; every so often hold for a big shot
				while (B.LabPhase == Phase.EnemyTurn)
				{
					t++;
					Bullet ship = B.Bullets.Where(b => b.Toughness > 0 && !b.Dead).OrderBy(b => b.Position.X).FirstOrDefault();
					down.Remove(Keys.Up);
					down.Remove(Keys.Down);
					if (ship != null)
					{
						float dy = ship.Position.Y - (B.LabSoul.Y + 10f);
						if (Math.Abs(dy) > 3f)
							down.Add(dy > 0 ? Keys.Down : Keys.Up);
					}
					bool charging = t % 160 >= 100;
					if (charging)
						down.Add(Keys.Z);
					else if (t % 160 == 0)
						bigShots++;
					else if (t % 8 == 0)
						down.Add(Keys.Z);
					else
						down.Remove(Keys.Z);
					yield return null;
				}
				down.Clear();
				Log($"  broke {B.LabBroken} bullets");
				Check(B.LabBroken >= 2, "the yellow SOUL's shots broke nothing");
			}
			finally
			{
				BattleSystem.LabForcedAttack = null;
			}
			yield return EndForced();
		}

		private IEnumerable Desperation()
		{
			yield return StartWith(NPCID.EyeofCthulhu);
			yield return Menu();
			Encounter eoc = B.LabTarget;
			foreach (NPC m in eoc.Members())
				m.life = (int)(m.lifeMax * 0.2f);
			yield return Choose(4);
			yield return Until(() => B.LabPhase == Phase.Message || B.LabPhase == Phase.EnemyIntro, "the turn after DEFEND", skipText: false);
			Check(B.LabText.Contains("everything"), $"no desperation line, got \"{B.LabText}\"");
			yield return Until(() => B.LabPhase == Phase.EnemyTurn, "the all-out turn");
			Check(eoc.DesperationUsed, "the all-out turn wasn't used");
			Log($"  all-out turn: {B.LabAttack?.GetType().Name}");
			int most = 0;
			while (B.LabPhase == Phase.EnemyTurn)
			{
				Heal();
				most = Math.Max(most, B.Bullets.Count);
				yield return null;
			}
			Check(most > 0, "the all-out turn spawned nothing");
			// It only happens once
			yield return Menu();
			yield return Choose(4);
			yield return Until(() => B.LabPhase is Phase.EnemyIntro or Phase.EnemyTurn or Phase.Message, "the next turn", skipText: false);
			Check(B.LabPhase != Phase.Message || !B.LabText.Contains("everything"), "it went all out twice");
			foreach (NPC m in eoc.Members().ToList())
				m.active = false;
			yield return Until(() => !BattleSystem.Active, "the battle ending", 60 * 30);
		}

		/// <summary>Each boss's -test kit: what it gives, how a typical fight with it adds up, and that the player's own gear comes back.</summary>
		private IEnumerable TestKits()
		{
			var kit = P.GetModPlayer<TestLoadoutPlayer>();
			int ownWeapon = P.inventory[0].type, ownMax = P.statLifeMax;
			var bosses = new (string, int)[]
			{
				("King Slime", NPCID.KingSlime), ("Eye of Cthulhu", NPCID.EyeofCthulhu), ("Eater of Worlds", NPCID.EaterofWorldsHead),
				("Brain of Cthulhu", NPCID.BrainofCthulhu), ("Queen Bee", NPCID.QueenBee), ("Skeletron", NPCID.SkeletronHead),
				("Deerclops", NPCID.Deerclops), ("Wall of Flesh", NPCID.WallofFlesh), ("Queen Slime", NPCID.QueenSlimeBoss),
				("The Twins", NPCID.Retinazer), ("The Destroyer", NPCID.TheDestroyer), ("Skeletron Prime", NPCID.SkeletronPrime),
				("Plantera", NPCID.Plantera), ("Golem", NPCID.Golem), ("Duke Fishron", NPCID.DukeFishron),
				("Empress of Light", NPCID.HallowBoss), ("Lunatic Cultist", NPCID.CultistBoss), ("Moon Lord", NPCID.MoonLordCore),
			};
			foreach (var (label, type) in bosses)
			{
				string given = kit.Apply(type);
				yield return Wait(2); // armour counts from the next update
				var sample = new NPC();
				sample.SetDefaults(type);
				var enc = EncounterRegistry.Create(sample);
				int weaponDamage = P.GetWeaponDamage(P.inventory[0]);
				// (The lab's player never runs Terraria's equipment update, so the armour's own defense is added up here)
				int armour = P.armor[0].defense + P.armor[1].defense + P.armor[2].defense;
				int raw = BattleSystem.BossBulletDamage(enc, 0.8f, armour);
				int taken = Math.Max(1, raw - armour / 2);
				float scale = BattleSystem.HitScale(enc);
				float turnsToWin = enc.LifeMax / Math.Max(1f, weaponDamage * 2f * scale);
				var (_, stageHp, stageDef) = BattleSystem.BossStage(type);
				Check(Math.Abs(armour - stageDef) <= 1, $"{label}'s kit armour gives {armour} defense, the balance assumes {stageDef}");
				Log($"  {label}: {given}; armour {armour} defense; ordinary bullet hits for {taken} ({stageHp / taken:0.0} hits to die); weapon {weaponDamage} a hit, ~{turnsToWin:0} turns to win with 2 good hits a turn");
				Check(P.statLifeMax > 100 || type == NPCID.KingSlime, $"{label}'s kit left max HP at {P.statLifeMax}");
				Check(P.inventory[0].type != ownWeapon, $"{label}'s kit didn't give a weapon");
			}
			kit.Restore();
			Check(P.inventory[0].type == ownWeapon && P.statLifeMax == ownMax, $"own gear not back: weapon {P.inventory[0].type}, max HP {P.statLifeMax}");

			// In a real battle: the kit goes on, and comes off when it ends
			kit.Apply(NPCID.EyeofCthulhu);
			yield return StartWith(NPCID.EyeofCthulhu);
			Check(kit.Testing && P.inventory[0].type == ItemID.PlatinumBroadsword, "the Eye's kit isn't on in the battle");
			yield return Menu();
			foreach (NPC m in B.LabTarget.Members().ToList())
				m.active = false;
			yield return WaitForEnd();
			Check(!kit.Testing && P.inventory[0].type == ownWeapon, "the kit stayed on after the battle");
			Log($"  {BattleSystem.LastTestReport}");
			Check(BattleSystem.LastTestReport?.Contains("turn") == true, "no turn and time report after the test run");
			P.statLife = 500;
		}

		/// <summary>Boss hits scale to a fair number of turns; potions bring on potion sickness; slime bullets keep their colour.</summary>
		private IEnumerable Balance()
		{
			// Sickness from outside doesn't follow you into the battle
			P.AddBuff(BuffID.PotionSickness, 3600);
			yield return StartWith(NPCID.EyeofCthulhu);
			Check(!P.HasBuff(BuffID.PotionSickness), "potion sickness from outside carried into the battle");
			yield return Menu();
			Encounter eye = B.LabTarget;
			float scale = BattleSystem.HitScale(eye);
			float par = BattleSystem.BossStage(NPCID.EyeofCthulhu).turnDamage;
			float turnsPar = eye.LifeMax / (par * scale);
			Log($"  Eye of Cthulhu: {eye.LifeMax} HP, hits x{scale:0.0}; the kit weapon's turn ({par:0}) wins in {turnsPar:0.0} turns");
			Check(turnsPar > 14f && turnsPar < 18f, $"the kit weapon takes {turnsPar:0.0} turns");

			// Boss bullets against a typical player for the stage: an ordinary one takes about a tenth of the bar
			foreach (var (type, label) in new[] { (NPCID.KingSlime, "King Slime"), (NPCID.EyeofCthulhu, "Eye of Cthulhu"), (NPCID.Plantera, "Plantera") })
			{
				var sample = new NPC();
				sample.SetDefaults(type);
				var enc = EncounterRegistry.Create(sample);
				var (_, hp, def) = BattleSystem.BossStage(type);
				int raw = BattleSystem.BossBulletDamage(enc, 0.8f, (int)def);
				float taken = raw - def * 0.5f;
				// Armour counts: the stage's armour takes the standard hit, no armour takes more, twice the armour less
				float bare = BattleSystem.BossBulletDamage(enc, 0.8f, 0), heavy = BattleSystem.BossBulletDamage(enc, 0.8f, (int)def * 2) - def;
				Log($"  {label}: ordinary bullet {taken:0} to a typical {hp:0} HP / {def:0} defense player ({taken / hp:P0}); no armour {bare:0}, double armour {heavy:0}");
				Check(taken / hp > 0.17f && taken / hp < 0.23f, $"{label}'s bullets take {taken / hp:P0} of a typical health bar");
				Check(bare > taken * 1.1f && heavy < taken * 0.9f, $"{label}: armour barely matters (none {bare}, typical {taken}, double {heavy})");
			}

			// A slime bullet is drawn blue, not grey
			Bullet slime = Shots.Npc(NPCID.BlueSlime, Vector2.Zero, Vector2.Zero, 1f, 1f, new Vector2(8, 8));
			Log($"  blue slime bullet colour {slime.Color}");
			Check(slime.Color.B > slime.Color.R + 60, $"slime bullet is {slime.Color}, not blue");

			// A potion, then ITEM is locked for a few turns
			P.inventory[1].SetDefaults(ItemID.LesserHealingPotion);
			P.inventory[1].stack = 5;
			P.statLife = 200;
			yield return Choose(2);
			yield return Until(() => B.LabPhase == Phase.ItemSelect, "the item list", skipText: false);
			yield return Press(Keys.Z);
			yield return Until(() => B.LabPhase is Phase.EnemyTalk or Phase.EnemyIntro or Phase.EnemyTurn, "the enemy turn after healing");
			yield return Menu();
			Log($"  potion sickness: {B.LabPotionSick} turns left");
			Check(B.LabPotionSick > 0, "using a potion didn't bring on potion sickness");
			Check(P.HasBuff(BuffID.PotionSickness), "potion sickness isn't in the effects list");
			// ITEM still opens; the potion in it can't be used while sick
			yield return Choose(2);
			yield return Until(() => B.LabPhase == Phase.ItemSelect, "the item list while sick", skipText: false);
			yield return Press(Keys.Z);
			yield return Wait(10);
			Check(B.LabPhase == Phase.ItemSelect, $"a potion was used while sick (phase {B.LabPhase})");
			yield return Press(Keys.X);
			yield return Wait(5);
			P.statLife = 500;
			foreach (NPC m in eye.Members().ToList())
				m.active = false;
			yield return WaitForEnd();
		}

		/// <summary>Losing the battle (the SOUL breaks) despawns its enemies: no kill, no loot, no downed flag.</summary>
		private IEnumerable LoseDespawns()
		{
			bool downedBefore = NPC.downedQueenBee;
			yield return StartWith(NPCID.QueenBee);
			yield return Menu();
			NPC bee = B.LabTarget.Npc;
			int items = Main.item.Count(i => i.active);
			B.RequestSoulDeath(Terraria.DataStructures.PlayerDeathReason.ByCustomReason(Terraria.Localization.NetworkText.FromLiteral("lab")), 9999);
			yield return Until(() => !BattleSystem.Active, "the battle ending after the SOUL broke", 60 * 10, skipText: false);
			Log($"  after losing: Queen Bee active {bee.active}, life {bee.life}, downed {NPC.downedQueenBee}, items {items} -> {Main.item.Count(i => i.active)}");
			Check(!bee.active, "the Queen Bee is still there after the player lost");
			Check(NPC.downedQueenBee == downedBefore, "losing counted as defeating the Queen Bee");
			Check(Main.item.Count(i => i.active) <= items, "losing dropped loot");
			// Back on our feet for the next scenario
			P.respawnTimer = 0;
			if (P.dead)
				P.Spawn(PlayerSpawnContext.ReviveFromDeath);
			P.statLife = 500;
			yield return Wait(30);
		}

		/// <summary>A twin below 40% spends a turn changing form (laser cannon / mouth), once; the other keeps its eye.</summary>
		private IEnumerable TwinsChange()
		{
			yield return StartWith(NPCID.Retinazer, NPCID.Spazmatism);
			yield return Menu();
			var twins = (Twins)B.LabTarget;
			NPC ret = twins.Members().First(n => n.type == NPCID.Retinazer);
			ret.life = (int)(ret.lifeMax * 0.35f);
			yield return Choose(4);
			yield return Until(() => B.LabPhase is Phase.EnemyTurn, "the enemy turn");
			string name = B.LabAttack?.GetType().Name;
			Log($"  Retinazer at 35%: {name}");
			Check(name == "ChangeForm", $"Retinazer attacked with {name} instead of changing form");
			yield return Menu();
			Check(twins.Changed(NPCID.Retinazer), "Retinazer didn't change form");
			Check(!twins.Changed(NPCID.Spazmatism), "Spazmatism changed form above 40%");
			yield return Choose(4);
			yield return Until(() => B.LabPhase is Phase.EnemyTurn, "the next enemy turn");
			Check(B.LabAttack?.GetType().Name != "ChangeForm", "Retinazer changed form twice");
			foreach (NPC m in twins.Members().ToList())
				m.active = false;
			yield return WaitForEnd();
		}

		/// <summary>The Twins as the Mechanical Eye summons them: both in the fight, both listed, drawn apart.</summary>
		private IEnumerable TwinsSummoned()
		{
			Main.dayTime = false;
			Main.time = 0;
			NPC.SpawnOnPlayer(P.whoAmI, NPCID.Retinazer);
			NPC.SpawnOnPlayer(P.whoAmI, NPCID.Spazmatism);
			yield return Wait(30);
			foreach (NPC n in Main.npc.Where(n => n.active && n.type is NPCID.Retinazer or NPCID.Spazmatism))
				Log($"  world: {n.FullName} #{n.whoAmI} life {n.life}/{n.lifeMax} realLife {n.realLife} at {n.Center - P.Center}");
			NPC ret = Main.npc.First(n => n.active && n.type == NPCID.Retinazer);
			BattleSystem.QueueStart(ret, 1, "touch");
			yield return Until(() => BattleSystem.Active, "the battle starting", 60 * 5);
			yield return Menu();
			foreach (NPC n in B.LabTarget.Members())
				Log($"  member: {n.FullName} #{n.whoAmI} life {n.life}/{n.lifeMax} active {n.active}");
			var rows = B.LabTarget.TargetParts();
			Log($"  target rows: {string.Join(", ", rows.Select(B.LabTarget.PartName))}");
			Check(rows.Count == 2, $"{rows.Count} twin(s) listed");
			foreach (NPC m in B.LabTarget.Members().ToList())
				m.active = false;
			yield return WaitForEnd();
		}

		/// <summary>Every living enemy says something before the box opens, the ones sitting the turn out and bosses too.</summary>
		private IEnumerable EveryoneTalks()
		{
			foreach (int[] group in new[] { new int[] { NPCID.BlueSlime, NPCID.BlueSlime, NPCID.BlueSlime }, new int[] { NPCID.EyeofCthulhu } })
			{
				yield return StartWith(group);
				yield return Menu();
				yield return Choose(4);
				yield return Until(() => B.LabPhase is Phase.EnemyTalk or Phase.EnemyIntro or Phase.EnemyTurn, "the enemy turn");
				List<string> said = B.LabBubbles;
				Log($"  {B.LabTarget.Name} x{said.Count}: {string.Join(" | ", said)}");
				Check(said.All(b => !string.IsNullOrEmpty(b)), $"{said.Count(b => string.IsNullOrEmpty(b))} of {said.Count} said nothing");
				Check(B.LabPhase == Phase.EnemyTalk, $"no talking before the box ({B.LabPhase})");
				foreach (NPC m in B.LabEnemies.SelectMany(e => e.E.Members()).ToList())
					m.active = false;
				yield return WaitForEnd();
			}
		}

		/// <summary>
		/// Only a weapon's shots start battles: an arrow fired by an item use (and what it spawns) does, the same arrow
		/// spawned by the player some other way (an accessory, another mod's stand) and a minion don't.
		/// </summary>
		private IEnumerable ShotOriginTest()
		{
			Item bow = new Item(ItemID.WoodenBow);
			Projectile Spawn(Terraria.DataStructures.IEntitySource src, int type)
				=> Main.projectile[Projectile.NewProjectile(src, P.Center, Vector2.UnitX, type, 10, 0f, P.whoAmI)];
			Projectile shot = Spawn(new Terraria.DataStructures.EntitySource_ItemUse_WithAmmo(P, bow, ItemID.WoodenArrow), ProjectileID.WoodenArrowFriendly);
			Projectile child = Spawn(shot.GetSource_FromThis(), ProjectileID.WoodenArrowFriendly);
			Projectile stray = Spawn(P.GetSource_FromThis(), ProjectileID.WoodenArrowFriendly);
			Projectile minion = Spawn(new Terraria.DataStructures.EntitySource_ItemUse(P, new Item(ItemID.SlimeStaff)), ProjectileID.BabySlime);
			Log($"  item-use arrow {ShotOrigin.StartsBattles(shot)}, its child {ShotOrigin.StartsBattles(child)}, " +
				$"player-spawned arrow {ShotOrigin.StartsBattles(stray)}, minion {ShotOrigin.StartsBattles(minion)}");
			Check(ShotOrigin.StartsBattles(shot), "a bow's arrow doesn't start battles");
			Check(ShotOrigin.StartsBattles(child), "a projectile spawned by a bow's arrow doesn't start battles");
			Check(!ShotOrigin.StartsBattles(stray), "an arrow that no weapon fired starts battles");
			Check(!ShotOrigin.StartsBattles(minion), "a minion starts battles");
			shot.sentry = true;
			Check(!ShotOrigin.StartsBattles(shot), "a sentry starts battles");
			foreach (Projectile p in new[] { shot, child, stray, minion })
				p.Kill();
			yield return Wait(2);
		}

		/// <summary>Hitting an enemy to start the battle lands a FIGHT hit before the panel comes up.</summary>
		private IEnumerable FirstStrike()
		{
			int idx = NPC.NewNPC(P.GetSource_FromThis(), (int)P.Center.X + 160, (int)P.Center.Y - 40, NPCID.Zombie);
			NPC z = Main.npc[idx];
			z.lifeMax = z.life = 500;
			BattleSystem.QueueStart(z, 20, "hit by lab");
			yield return Until(() => BattleSystem.Active, "the battle starting", 60 * 5);
			int before = z.life;
			bool sawLine = false;
			while (B.LabPhase == Phase.Intro)
			{
				sawLine |= B.LabFirstStrike;
				yield return null;
			}
			Log($"  first strike: {before} -> {z.life} HP, then {B.LabPhase}");
			Check(sawLine, "the battle didn't open with a first strike");
			Check(z.life < before, "the first strike did no damage");
			yield return Menu();
			foreach (NPC m in B.LabTarget.Members().ToList())
				m.active = false;
			yield return WaitForEnd();

			// A hit that the first strike would finish: it just dies out in the world, no battle screen
			int weakIdx = NPC.NewNPC(P.GetSource_FromThis(), (int)P.Center.X + 160, (int)P.Center.Y - 40, NPCID.Zombie);
			NPC weak = Main.npc[weakIdx];
			weak.lifeMax = 100;
			weak.life = 1;
			weak.defense = 0;
			// (The last battle's outro may still be finishing: the queued start waits for it)
			BattleSystem.QueueStart(weak, 20, "hit by lab");
			for (int i = 0; i < 400 && weak.active && weak.life > 0; i++)
			{
				Check(!BattleSystem.Active || B.LabTarget?.Npc != weak, "a one-hit enemy opened a battle");
				yield return null;
			}
			for (int i = 0; i < 30; i++)
			{
				Check(!BattleSystem.Active, "a one-hit enemy opened a battle");
				yield return null;
			}
			Log($"  one-hit zombie: active {weak.active}, life {weak.life}");
			Check(!weak.active || weak.life <= 0, "the one-hit enemy wasn't killed");

			// A battle started any other way opens as usual
			yield return StartWith(NPCID.Zombie);
			Check(!B.LabFirstStrike, "a battle not started by a hit opened with a strike");
			yield return Menu();
			foreach (NPC m in B.LabTarget.Members().ToList())
				m.active = false;
			yield return WaitForEnd();
		}

		/// <summary>Below half HP the Eye spends a turn tearing open, then shows its mouth.</summary>
		private IEnumerable EyeRips()
		{
			yield return StartWith(NPCID.EyeofCthulhu);
			yield return Menu();
			Check(B.LabTarget.FrameOverride(0, 6) is < 3, "the Eye shows its mouth before tearing open");
			NPC eye = B.LabTarget.Npc;
			eye.life = (int)(eye.lifeMax * 0.45f);
			yield return Choose(4);
			yield return Until(() => B.LabPhase is Phase.EnemyTurn, "the enemy turn");
			string name = B.LabAttack?.GetType().Name;
			Log($"  turn at 45% HP: {name}");
			Check(name == "RipOpen", $"the Eye attacked with {name} instead of tearing open");
			Check(B.Bullets.All(b => !b.Harmful), "tearing open hurt the SOUL");
			yield return Menu();
			int? shown = B.LabTarget.FrameOverride(0, 6);
			Log($"  frame afterwards: {shown}");
			Check(shown is >= 3, "the Eye didn't switch to its mouth frames");
			yield return Choose(4);
			yield return Until(() => B.LabPhase is Phase.EnemyTurn, "the next enemy turn");
			Check(B.LabAttack?.GetType().Name != "RipOpen", "the Eye tore open twice");
			foreach (NPC m in B.LabTarget.Members().ToList())
				m.active = false;
			yield return WaitForEnd();
		}

		/// <summary>A blue bone passes through a SOUL that stands still; an orange one hits it.</summary>
		private IEnumerable SansBonesTest()
		{
			yield return StartWith(NPCID.IceSlime);
			var lost = new List<int>();
			foreach (int kind in new[] { 1, 2 })
			{
				yield return Menu();
				yield return Spare(0);
				yield return Until(() => B.LabPhase is Phase.EnemyTurn, "the enemy turn");
				for (int i = 0; i < 5; i++)
					yield return null;
				B.Bullets.Clear();
				P.statLife = P.statLifeMax2;
				B.SetBattleLife(P.statLife);
				int before = P.statLife;
				B.Spawn(SansBones.Make(B.SoulCenter, Vector2.Zero, 60f, kind));
				for (int i = 0; i < 6; i++)
					yield return null;
				lost.Add(before - P.statLife);
				B.Bullets.Clear();
			}
			Log($"  standing still: blue bone took {lost[0]}, orange bone took {lost[1]}");
			Check(lost[0] == 0, "a blue bone hurt a SOUL standing still");
			Check(lost[1] > 0, "an orange bone didn't hurt a SOUL standing still");
			foreach (NPC m in B.LabTarget.Members().ToList())
				m.active = false;
			yield return WaitForEnd();
		}

		/// <summary>Weak enemies still hurt: a hazard takes its share of max HP, any regular bullet at least 3%.</summary>
		private IEnumerable HazardDamage()
		{
			yield return StartWith(NPCID.IceSlime);
			int Hit(float mult, float share)
			{
				B.Bullets.Clear();
				P.statLife = P.statLifeMax2;
				B.SetBattleLife(P.statLife);
				B.Spawn(new Bullet { Position = B.SoulCenter, HitSize = new Vector2(20), DamageMult = mult, MinLifeShare = share, Lifetime = 5 });
				return 0;
			}
			var results = new List<(string, int, int)>();
			foreach (var (label, mult, share, least) in new[] { ("icicle", 1.5f, 0.08f, 0.08f), ("weak shot", 0.1f, 0f, 0.03f) })
			{
				// Each on an enemy turn of its own (not DEFEND: that halves the hits)
				yield return Menu();
				yield return Spare(0);
				yield return Until(() => B.LabPhase is Phase.EnemyTurn, "the enemy turn");
				for (int i = 0; i < 5; i++)
					yield return null;
				Hit(mult, share);
				int before = P.statLife;
				for (int i = 0; i < 4; i++)
					yield return null;
				int lost = before - P.statLife;
				int want = (int)(P.statLifeMax2 * least);
				Log($"  {label}: {lost} HP off {P.statLifeMax2} (at least {want})");
				Check(lost >= want, $"{label} only did {lost}");
			}
			B.Bullets.Clear();
			foreach (NPC m in B.LabTarget.Members().ToList())
				m.active = false;
			yield return WaitForEnd();
		}

		/// <summary>A talker speaks in the text box, asks, and the answer takes effect (here: it forgets to attack).</summary>
		private IEnumerable TalkerQuestion()
		{
			yield return StartWith(NPCID.Tim);
			yield return Menu();
			Encounter tim = B.LabTarget;
			tim.Turn = 1;
			float before = tim.Mercy;
			yield return Choose(4);
			// Through his lines to the question
			for (int i = 0; i < 60 * 20 && B.LabPhase != Phase.Choice; i++)
			{
				Check(B.LabPhase is not Phase.EnemyTurn, "the enemy turn started without the question");
				if (B.LabPhase == Phase.Talk)
					foreach (object o in Press(Keys.Z))
						yield return o;
				yield return null;
			}
			Check(B.LabPhase == Phase.Choice, $"never got to the question (phase {B.LabPhase})");
			Log($"  question: {B.LabRawText} [{string.Join(" / ", B.LabQuestion.Answers.Select(a => a.Option))}]");
			// The third answer ("What hat?"): MERCY, and he forgets to attack. Where it sits depends on the layout (a row
			// under the first two, or beside them), so head down, then right, until the heart's on it.
			for (int i = 0; i < 60; i++)
				yield return null;
			for (int tries = 0; tries < 4 && B.LabChoiceIndex != 2; tries++)
				foreach (object o in Press(B.LabChoiceIndex < 2 && tries == 0 ? Keys.Down : Keys.Right))
					yield return o;
			Check(B.LabChoiceIndex == 2, $"couldn't get the heart to the third answer (on {B.LabChoiceIndex})");
			foreach (object o in Press(Keys.Z))
				yield return o;
			yield return Until(() => B.LabPhase is Phase.EnemyTurn or Phase.EnemyIntro, "the enemy turn");
			Log($"  MERCY {before} -> {tim.Mercy}, attack {B.LabAttack?.GetType().Name}");
			Check(tim.Mercy > before, "the answer gave no MERCY");
			Check(B.LabAttack is QuietAttack, "he attacked anyway");
			yield return Menu();
			foreach (NPC m in tim.Members().ToList())
				m.active = false;
			yield return WaitForEnd();
		}

		/// <summary>The server counts a party's votes: most votes win, a tie goes to one of the tied answers.</summary>
		private IEnumerable VoteTally()
		{
			BattleNet.Reset();
			BattleNet.LabCapture = true;
			var fakes = new[] { 1, 2 };
			try
			{
				foreach (int i in fakes)
				{
					var f = new Player { name = "Ally" + i, whoAmI = i };
					Main.player[i] = f;
					f.active = true;
					f.statLifeMax = f.statLifeMax2 = f.statLife = 100;
					f.position = P.position + new Vector2(40f * i, 0f);
				}
				NPC z = Main.npc[NPC.NewNPC(P.GetSource_FromThis(), (int)P.Center.X + 200, (int)P.Center.Y - 40, NPCID.Zombie)];
				int id = BattleNet.ServerStartBattle(0, new List<NPC> { z });
				Check(id > 0 && BattleNet.LabPlayers(id).Count == 3, "no party of three");
				// Two of three for answer 1
				BattleNet.ServerVote(0, id, 5, 1, 3);
				Check(BattleNet.LabSettled(id) == -1, "settled before everyone voted");
				BattleNet.ServerVote(1, id, 5, 1, 3);
				BattleNet.ServerVote(2, id, 5, 0, 3);
				Log($"  2-1 vote: {BattleNet.LabSettled(id)}; sent {string.Join(" ", BattleNet.LabSent.Where(x => x.StartsWith("VoteResult")))}");
				Check(BattleNet.LabSettled(id) == 1, "the majority didn't win");
				Check(BattleNet.LabSent.Count(x => x.StartsWith("VoteResult>")) == 3, "not everyone heard the result");
				// A three-way tie: one of the three, at random (and it varies)
				var seen = new HashSet<int>();
				for (int round = 10; round < 40; round++)
				{
					BattleNet.ServerVote(0, id, round, 0, 3);
					BattleNet.ServerVote(1, id, round, 1, 3);
					BattleNet.ServerVote(2, id, round, 2, 3);
					seen.Add(BattleNet.LabSettled(id));
				}
				Log($"  tie results: {string.Join(",", seen.OrderBy(x => x))}");
				Check(seen.All(x => x is >= 0 and <= 2) && seen.Count > 1, "a tie wasn't decided at random between the tied answers");
				// Someone who doesn't vote: settled after the timeout with the votes there are
				BattleNet.ServerVote(0, id, 50, 2, 3);
				for (int t = 0; t <= BattleNet.VoteTimeoutTicks + 1; t++)
					BattleNet.ServerUpdate();
				Check(BattleNet.LabSettled(id) == 2, "the vote never timed out");
				z.active = false;
			}
			finally
			{
				BattleNet.LabCapture = false;
				BattleNet.Reset();
				foreach (int i in fakes)
					Main.player[i] = new Player();
			}
			yield return null;
		}

		/// <summary>A rolling boulder that hits you starts a battle with it; break it and it's gone.</summary>
		/// <summary>Removes every enemy in the world (leftovers from earlier scenarios would join the next squad).</summary>
		private static void ClearEnemies()
		{
			foreach (NPC n in Main.ActiveNPCs)
				if (!n.townNPC && !n.friendly)
					n.active = false;
		}

		private static NPC SpawnNear(int type, float dx, float dy)
		{
			int idx = NPC.NewNPC(P.GetSource_FromThis(), (int)(P.Center.X + dx), (int)(P.Center.Y + dy), type);
			return Main.npc[idx];
		}

		/// <summary>
		/// Battle trigger modes: in hotkey mode touching or hitting an enemy is an ordinary hit and the Start Battle key
		/// starts the battle; bosses still start on contact in HotkeyForEnemies. Then the rewards for a no-hit spare.
		/// </summary>
		private IEnumerable HotkeyStart()
		{
			var cfg = ModContent.GetInstance<MercyConfig>();
			BattleTriggerMode savedMode = cfg.BattleTrigger;
			try
			{
				yield return Until(() => !BattleSystem.Active, "no battle", 60 * 10);
				yield return Wait(200);
				ClearEnemies();
				cfg.BattleTrigger = BattleTriggerMode.HotkeyOnly;
				NPC z = SpawnNear(NPCID.Zombie, 120, -10);
				z.lifeMax = z.life = 500;
				var freeze = z.GetGlobalNPC<BattleFreezeNPC>();
				Check(BattleSystem.CanStart(z, P), "the zombie couldn't start a battle at all");
				Vector2 spot = z.Center;
				z.Center = P.Center;
				int cooldown = -1;
				bool hurts = freeze.CanHitPlayer(z, P, ref cooldown);
				freeze.OnHitByItem(z, P, P.HeldItem ?? new Item(), default, 1);
				yield return Wait(30);
				Log($"  hotkey only: touch hurts {hurts}, battle {BattleSystem.Active}");
				Check(hurts, "touching the zombie didn't hurt like an ordinary hit");
				Check(!BattleSystem.Active, "touching or hitting the zombie started a battle in hotkey mode");

				z.Center = spot;
				z.velocity = Vector2.Zero;
				NPC target = BattleTrigger.FindTarget(P, z.Center + new Vector2(20f, 0f));
				Log($"  aimed at the zombie: found {target?.FullName ?? "nothing"}");
				Check(target == z, "the Start Battle key didn't find the zombie");
				Check(BattleTrigger.FindTarget(P, P.Center + new Vector2(3000f, 0f)) == z, "the nearest-to-cursor pick ignored the zombie");
				// Out of reach: nothing
				NPC far = SpawnNear(NPCID.Zombie, BattleTrigger.Range + 400f, -10);
				Check(BattleTrigger.FindTarget(P, far.Center) != far, "picked a zombie out of reach");
				far.active = false;
				Check(BattleTrigger.StartFromHotkey(P, z.Center), "the Start Battle key didn't start a battle");
				yield return Until(() => BattleSystem.Active, "the battle starting", 60 * 5);
				Check(B.LabTarget?.Npc == z, $"the battle is against {B.LabTarget?.Name}");
				Check(!B.LabFirstStrike, "a hotkey battle opened with a first strike");

				// No hits, then SPARE: Lucky and the no-hit coins
				yield return Menu();
				foreach (Encounter e in Living())
					e.Mercy = 100f;
				int coinsBefore = CoinsAround();
				P.ClearBuff(BuffID.Lucky);
				yield return Spare(0);
				yield return WaitForEnd();
				yield return Wait(5);
				Log($"  rewards: \"{B.LabLastReward}\", lucky {P.HasBuff(BuffID.Lucky)}, coin items {coinsBefore} -> {CoinsAround()}");
				Check(P.HasBuff(BuffID.Lucky), "no Lucky buff after the spare");
				Check(B.LabLastReward.Contains("NO HIT"), "no no-hit bonus");

				// A FIGHT kill counts too (no luck without a spare)
				yield return Wait(200);
				ClearEnemies();
				NPC z3 = SpawnNear(NPCID.Zombie, 120, -10);
				Check(BattleTrigger.StartFromHotkey(P, z3.Center), "the Start Battle key didn't start the second battle");
				yield return Until(() => BattleSystem.Active, "the second battle starting", 60 * 5);
				yield return Menu();
				yield return FightAndKill(0);
				yield return WaitForEnd();
				Log($"  kill rewards: \"{B.LabLastReward}\"");
				Check(B.LabLastReward.StartsWith("NO HIT"), "a no-hit FIGHT win gave no bonus (or a spare's luck)");

				// Bosses still start on contact in HotkeyForEnemies; regular enemies don't
				cfg.BattleTrigger = BattleTriggerMode.HotkeyForEnemies;
				yield return Wait(200);
				ClearEnemies();
				NPC z2 = SpawnNear(NPCID.Zombie, 120, -10);
				z2.Center = P.Center;
				hurts = z2.GetGlobalNPC<BattleFreezeNPC>().CanHitPlayer(z2, P, ref cooldown);
				yield return Wait(30);
				Check(hurts && !BattleSystem.Active, "a regular enemy's touch started a battle in HotkeyForEnemies");
				z2.active = false;
				NPC eye = SpawnNear(NPCID.EyeofCthulhu, 160, -40);
				eye.Center = P.Center;
				eye.GetGlobalNPC<BattleFreezeNPC>().CanHitPlayer(eye, P, ref cooldown);
				yield return Until(() => BattleSystem.Active, "the boss battle starting on contact", 60 * 5);
				Log($"  hotkey for enemies: zombie touch ignored, Eye touch started {B.LabTarget?.Name}");
				yield return Menu();
				foreach (NPC m in B.LabTarget.Members().ToList())
					m.active = false;
				yield return WaitForEnd();
				Check(B.LabLastReward == "", "rewards for a battle that wasn't won");
			}
			finally
			{
				cfg.BattleTrigger = savedMode;
			}
		}

		/// <summary>Coin items lying around the player (bonus coins pop out there when the inventory can't take them).</summary>
		private static int CoinsAround()
		{
			int n = 0;
			foreach (Item it in Main.item)
				if (it.active && it.IsACoin)
					n += it.stack;
			foreach (Item it in P.inventory)
				if (it != null && !it.IsAir && it.IsACoin)
					n += it.stack;
			return n;
		}

		private IEnumerable BoulderBattle()
		{
			yield return Until(() => !BattleSystem.Active, "no battle", 60 * 10);
			for (int i = 0; i < 200; i++)
				yield return null;
			int idx = Projectile.NewProjectile(P.GetSource_FromThis(), P.Center, new Vector2(-4f, 0f), ProjectileID.Boulder, 70, 0f, Main.myPlayer);
			Projectile rock = Main.projectile[idx];
			rock.hostile = true;
			Check(BattleSystem.TryStartBoulder(rock, P), "the boulder didn't start a battle");
			Check(!rock.active, "the boulder kept rolling in the world");
			yield return Menu();
			Check(B.LabTarget is BoulderEncounter, $"the battle is against {B.LabTarget?.GetType().Name}");
			Log($"  {B.LabTarget.Name}: HP {B.LabTarget.Life}");
			// Its attacks, one each
			for (int i = 0; i < 5; i++)
			{
				B.LabTarget.Turn = i;
				Heal();
				yield return Choose(4);
				yield return Until(() => B.LabPhase is Phase.EnemyTurn, "the enemy turn");
				string name = B.LabAttack is Combo ? "Combo" : B.LabAttack?.GetType().Name;
				int most = 0;
				while (B.LabPhase == Phase.EnemyTurn)
				{
					Heal();
					most = Math.Max(most, B.Bullets.Count);
					yield return null;
				}
				Log($"  turn {i}: {name} ({most})");
				yield return Menu();
			}
			NPC proxy = B.LabTarget.Npc;
			proxy.life = 1;
			yield return FightAndKill(0);
			yield return WaitForEnd();
			Check(!Main.npc[Main.maxNPCs].active, "the boulder's stand-in stayed");
		}

		/// <summary>A campfire or Heart Lantern heals a little each turn and says so under the turn's line.</summary>
		private IEnumerable CozyHeal()
		{
			yield return StartWith(NPCID.EyeofCthulhu);
			yield return Menu();
			Player p = Main.LocalPlayer;
			yield return Choose(4);
			yield return Until(() => B.LabPhase is Phase.EnemyTurn, "the enemy turn");
			// (Until tops the HP up during the enemy turn: the low HP is set once it's over)
			yield return Until(() => B.LabPhase is Phase.EnemyOutro, "the end of the enemy turn");
			p.AddBuff(BuffID.Campfire, 600);
			p.AddBuff(BuffID.HeartLamp, 600);
			p.statLife = 100;
			B.SetBattleLife(100);
			yield return Menu();
			string line = B.LabRawText ?? "";
			Log($"  HP {p.statLife}/{p.statLifeMax2}, text: {line.Replace("\n", " / ")}");
			Check(p.statLife > 100, "the campfire and Heart Lantern didn't heal");
			Check(line.Contains("campfire") && line.Contains("Heart Lantern"), "the heal wasn't mentioned");
			Check(line.StartsWith("* "), "the turn's own line is gone");
			foreach (NPC m in B.LabTarget.Members().ToList())
				m.active = false;
			yield return WaitForEnd();
		}

		/// <summary>Skeletron's moves, healthy and below half HP (the bouncing skull is its phase-2 full-screen turn).</summary>
		private IEnumerable AttacksSkeletron()
		{
			yield return SweepAttacks("skeletron", 18, NPCID.SkeletronHead);
			yield return SweepAttacks("skeletron (hurt)", 18, 0.4f, NPCID.SkeletronHead);
		}

		/// <summary>The Eater of Worlds' and Brain of Cthulhu's moves, healthy and below half HP.</summary>
		private IEnumerable AttacksEvil()
		{
			yield return SweepAttacks("eater of worlds", 9, NPCID.EaterofWorldsHead);
			yield return SweepAttacks("eater of worlds (hurt)", 9, 0.4f, NPCID.EaterofWorldsHead);
			yield return SweepAttacks("brain of cthulhu", 16, NPCID.BrainofCthulhu);
			yield return SweepAttacks("brain of cthulhu (hurt)", 16, 0.4f, NPCID.BrainofCthulhu);
		}

		/// <summary>Shooting a segment out of a yellow-SOUL worm splits it: the back half grows a head of its own.</summary>
		private IEnumerable EaterSplits()
		{
			yield return StartWith(NPCID.EaterofWorldsHead);
			yield return Menu();
			B.LabTarget.Turn = 0;
			B.LabTarget.DesperationUsed = true;
			yield return Choose(4);
			yield return Until(() => B.LabPhase is Phase.EnemyTurn, "the enemy turn");
			Check(B.LabAttack is SplittingWorms, $"turn 0 was {B.LabAttack?.GetType().Name}, not the splitting worms");
			Check(B.SoulMode == SoulMode.Yellow, "the worms aren't a yellow-SOUL attack");
			// (The server has no real textures, so heads are told apart by their hitbox)
			bool IsHead(Bullet b) => b.Toughness > 0 && b.HitSize == WormLook.Eater.HeadHit && !b.Dead;
			bool IsBody(Bullet b) => b.Toughness > 0 && b.HitSize == WormLook.Eater.BodyHit && !b.Dead;
			for (int i = 0; i < 40; i++)
			{
				Heal();
				yield return null;
			}
			int heads = B.Bullets.Count(IsHead);
			var bodies = B.Bullets.Where(IsBody).ToList();
			Check(bodies.Count >= 4, $"only {bodies.Count} body segments on screen");
			if (bodies.Count >= 4)
				bodies[bodies.Count / 2].Dead = true;
			for (int i = 0; i < 6; i++)
			{
				Heal();
				yield return null;
			}
			int after = B.Bullets.Count(IsHead);
			Log($"  heads before the shot: {heads}, after: {after}");
			Check(after == heads + 1, "the worm didn't grow a new head where it was cut");
			foreach (NPC m in B.LabTarget.Members().ToList())
				m.active = false;
			yield return WaitForEnd();
		}

		/// <summary>The Eater of Worlds keeps its body as it's hurt (it used to shrink to a bare head by 90% HP).</summary>
		private IEnumerable EaterWhole()
		{
			yield return StartWith(NPCID.EaterofWorldsHead);
			yield return Menu();
			var enc = B.LabTarget;
			int start = enc.Life, hits = 0;
			while (enc.Life > start * 0.6f && hits++ < 2000)
			{
				NPC t = enc.StrikeTarget();
				if (t == null || !t.active)
					break;
				t.StrikeNPC(new NPC.HitInfo { Damage = 60, HitDirection = 1 });
			}
			NPC head = BossKit.OfTypes(NPCID.EaterofWorldsHead).FirstOrDefault();
			int shown = BossKit.WormChain(head, 10).Count;
			Log($"  at {enc.Life * 100 / Math.Max(1, start)}% HP after {hits} hits: {shown} segments drawn, {BossKit.OfTypes(NPCID.EaterofWorldsHead).Count()} head(s)");
			Check(head != null && head.active, "the head died first");
			Check(shown >= 10, $"the worm shrank to {shown} segments");
			foreach (NPC m in enc.Members().ToList())
				m.active = false;
			yield return WaitForEnd();
		}

		/// <summary>Frozen enemies keep animating: a live frozen flying fish, then every hostile type simulated.</summary>
		private IEnumerable Frames()
		{
			yield return StartWith(NPCID.FlyingFish);
			NPC fish = B.LabTarget.Npc;
			var seen = new HashSet<int>();
			for (int i = 0; i < 120; i++)
			{
				seen.Add(fish.frame.Y);
				yield return null;
			}
			Log($"  frozen flying fish: {seen.Count} frames ({string.Join(" ", seen)})");
			Check(seen.Count > 1, "the frozen flying fish stays on one frame");
			var still = new List<string>();
			for (int type = 1; type < NPCID.Count; type++)
			{
				var n = new NPC();
				try
				{
					n.SetDefaults(type);
					if (n.friendly || n.townNPC || n.boss || n.damage <= 0 || Main.npcFrameCount[type] < 2 || n.lifeMax <= 5)
						continue;
					n.whoAmI = 199;
					n.position = new Vector2(Main.spawnTileX * 16f, (Main.spawnTileY - 10) * 16f);
					n.direction = n.spriteDirection = -1;
					var frames = new HashSet<int>();
					for (int t = 0; t < 120; t++)
					{
						Frozen.Freeze(n);
						BattleFreezeNPC.AnimateInPlace(n, n.FindFrame);
						frames.Add(n.frame.Y);
					}
					if (frames.Count < 2)
						still.Add($"{type}:{Lang.GetNPCNameValue(type)}");
				}
				catch (Exception e)
				{
					still.Add($"{type}:(error {e.GetType().Name})");
				}
			}
			// How often a few common ones change frame, frozen (ticks per change)
			foreach (int type in new[] { NPCID.BlueSlime, NPCID.Zombie, NPCID.DemonEye, NPCID.FlyingFish, NPCID.Skeleton })
			{
				var n = new NPC();
				n.SetDefaults(type);
				n.whoAmI = 199;
				n.direction = n.spriteDirection = -1;
				int changes = 0, last = n.frame.Y;
				for (int t = 0; t < 240; t++)
				{
					Frozen.Freeze(n);
					BattleFreezeNPC.AnimateInPlace(n, n.FindFrame);
					if (n.frame.Y != last)
						changes++;
					last = n.frame.Y;
				}
				Log($"  {Lang.GetNPCNameValue(type)}: a frame change every {(changes > 0 ? 240f / changes : 0):0.0} ticks");
			}
			Log($"  {still.Count} hostile types stand still when frozen:");
			foreach (var chunk in still.Chunk(8))
				Log("    " + string.Join(", ", chunk));
			// Casters, closed mimics, turrets and boss parts really do hold one frame; 256 did before battle enemies
			// pretended to move while picking frames
			Check(still.Count < 60, $"{still.Count} enemy types stopped animating when frozen");
			foreach (NPC m in B.LabTarget.Members().ToList())
				m.active = false;
			yield return WaitForEnd();
		}

		/// <summary>What the battle freeze leaves an NPC with right before Terraria picks its frame.</summary>
		private static class Frozen
		{
			public static void Freeze(NPC n)
			{
				n.velocity = Vector2.Zero;
				if (!n.noGravity)
					n.velocity.Y += 0.3f;
			}
		}

		private IEnumerable SingleEnemy()
		{
			yield return StartWith(NPCID.DemonEye);
			Check(B.LabEnemies.Count == 1 && B.LabTarget.Slot == null, "a lone enemy should use its own spot");
			yield return Menu();
			yield return FightAndKill(0);
			yield return Until(() => B.LabPhase == Phase.Message, "the win message", skipText: false);
			Check(B.LabText.Contains("YOU WON"), $"expected the win text, got \"{B.LabText}\"");
			yield return WaitForEnd();
		}
	}
}
