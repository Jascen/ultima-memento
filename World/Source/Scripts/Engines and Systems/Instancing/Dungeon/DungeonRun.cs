using System;
using System.Collections.Generic;
using Scripts.Mythik.Systems.Achievements;
using Server;
using Server.Engines.CannedEvil;
using Server.Items;
using Server.Mobiles;
using Server.Misc;
using Server.Network;
using Server.Regions;
using Server.Timers;

namespace Server.Engines.Instancing
{
	public partial class DungeonInstanceType
	{
		private sealed class DungeonRun
		{
			public readonly DungeonInstanceDefinition Definition;
			public readonly Difficulty Difficulty;
			public readonly int SpawnDensity;
			public readonly TimeSpan TimeLimit;
			public RuntimeDungeonState State;

			public DungeonRun( DungeonInstanceDefinition definition, Difficulty difficulty, int density, TimeSpan timeLimit )
			{
				Definition = definition;
				Difficulty = ClampDifficulty( difficulty );
				SpawnDensity = ClampSpawnDensity( density );
				TimeLimit = timeLimit > TimeSpan.Zero ? timeLimit : TimeSpan.Zero;
			}

			public bool Timed { get { return TimeLimit > TimeSpan.Zero; } }

			public bool Matches( DungeonRun other )
			{
				return other != null && Object.ReferenceEquals( Definition, other.Definition ) && Difficulty == other.Difficulty && SpawnDensity == other.SpawnDensity && TimeLimit == other.TimeLimit;
			}
		}

		// MONSTERS ARE WORTH THEIR LEVEL IN POINTS; 70% OF THE POINTS WAKES THE BOSS, WHOSE DEATH WINS THE RUN
		private sealed class RuntimeDungeonState
		{
			private const int BossThresholdPercent = 70;
			private const int MinMonsters = 25;
			private const int StrongKinds = 3;

			// AN ELITE IS IN THE TOP SHARE OF A DUNGEON'S MONSTERS AND WELL ABOVE THEIR AVERAGE WORTH, BUT NEVER A KIND THAT IS COMMON THERE
			private const int EliteTopPercent = 20;
			private const int EliteAveragePercent = 150;
			private const int CommonPercent = 5;

			private static readonly int[] OmenPercents = new int[] { 20, 40, 60, 80 };

			private static readonly string[] Omens = new string[]
			{
				"A low groan rolls through the stone. Something deep below has noticed you.",
				"The torches gutter and the air turns cold. The master of this place stirs in its sleep.",
				"Dust sifts down from above as heavy footsteps pace somewhere in the dark.",
				"The walls seem to breathe around you. Its patience is nearly at an end."
			};

			// WHAT THE SIGIL SAYS OF THE MASTER BEFORE IT WAKES, ONE FOR EACH OMEN REACHED
			private static readonly string[] MasterStates = new string[] { "Sleeping", "Dreaming", "Stirring", "Restless", "Awakening" };

			private const string WakeOmen = "The ground heaves and a terrible voice fills the halls. The master of this place has awoken!";

			private static readonly TimeSpan[] ClockWarnings = new TimeSpan[] { TimeSpan.FromMinutes( 10 ), TimeSpan.FromMinutes( 5 ), TimeSpan.FromMinutes( 1 ) };
			private static readonly TimeSpan MinimumRestoredTime = TimeSpan.FromMinutes( 2 );

			// WHEN THE DUNGEON MASTER JUDGES THE PACE OF A TIMED RUN, AS A SHARE OF ITS TIME
			private static readonly double[] PaceChecks = new double[] { 0.5, 0.75 };
			private const int PaceMargin = 20;
			private static readonly TimeSpan RemarkCooldown = TimeSpan.FromSeconds( 60 );

			private enum BossPhase { Dormant, Awake, Slain }

			private readonly DungeonRun m_Run;
			private readonly Map m_Map;
			private readonly HashSet<Serial> m_Scaled = new HashSet<Serial>();
			private readonly Dictionary<Mobile, int> m_Monsters = new Dictionary<Mobile, int>();
			private readonly Dictionary<Type, int> m_Elites = new Dictionary<Type, int>(); // ELITE KINDS AND HOW MANY EXTRAS WERE REMOVED
			private double m_EliteCutoff;
			private List<BaseRegion> m_Regions = new List<BaseRegion>();
			private int m_KilledPoints;
			private int m_RequiredPoints;
			private int m_Omens;
			private Timer m_Timer;
			private bool m_Deleted;

			private BossPhase m_BossPhase;
			private BaseCreature m_Boss;
			private Type m_BossType;
			private bool m_BossPending;

			private DateTime m_Deadline;
			private TimeSpan m_StoppedAt;
			private int m_NextWarning;
			private int m_NextPace;
			private int m_BigKill;
			private DateTime m_NextRemark;
			private bool m_Expired;
			private bool m_AnyDeaths;

			public RuntimeDungeonState( DungeonRun run, Map map )
			{
				m_Run = run;
				m_Map = map;
			}

			private bool Won { get { return m_BossPhase == BossPhase.Slain; } }
			private int Level { get { return (int)m_Run.Difficulty; } }

			public int KilledPoints { get { return m_KilledPoints; } }

			// THE KILLS THAT WAKE THE MASTER, FIXED WHEN THE RUN IS BUILT FROM WHAT LIVES HERE, UP TO ITS COMPLEXITY GROUP'S CAP
			public int RequiredPoints { get { return m_RequiredPoints; } }

			// THE COUNTED MONSTERS STILL STANDING AND WHAT EACH IS WORTH
			public Dictionary<Mobile, int> Monsters { get { return m_Monsters; } }

			public int TotalPoints
			{
				get
				{
					int total = m_KilledPoints;
					foreach ( int points in m_Monsters.Values )
						total += points;

					return total;
				}
			}

			// HOW CLOSE THE MASTER IS TO WAKING: 100% IS THE KILLS THAT WAKE IT
			public int ProgressPercent
			{
				get
				{
					return m_RequiredPoints > 0 ? (int)Math.Min( 100, m_KilledPoints * 100L / m_RequiredPoints ) : 0;
				}
			}

			public string BossLabel
			{
				get
				{
					if ( m_BossPhase == BossPhase.Slain )
						return "boss slain";

					if ( m_BossPhase == BossPhase.Awake )
						return m_Boss != null && !m_Boss.Deleted ? String.Format( "boss {0} up ({1}/{2} hits)", m_Boss.Name, m_Boss.Hits, m_Boss.HitsMax ) : "boss waking";

					return String.Format( "boss dormant ({0})", m_BossType != null ? m_BossType.Name : "none" );
				}
			}

			public DungeonProgress GetProgress()
			{
				DungeonProgress p = new DungeonProgress();
				p.Dungeon = m_Run.Definition.Name;
				p.Difficulty = m_Run.Difficulty;
				p.Percent = ProgressPercent;
				p.Risen = m_BossPhase != BossPhase.Dormant;
				p.Clock = m_Run.Timed ? ClockLabel : "Untimed";

				if ( m_BossPhase == BossPhase.Slain )
				{
					p.Master = "Slain";
					p.Omen = "The master of this place is dead. The sigil has gone still.";
				}
				else if ( m_BossPhase == BossPhase.Awake )
				{
					p.MasterAwake = m_Boss != null && !m_Boss.Deleted;
					p.Master = p.MasterAwake ? String.Format( "{0} {1}", m_Boss.Name, m_Boss.Title ) : MasterStates[Omens.Length];
					p.Omen = WakeOmen;
				}
				else
				{
					p.Master = MasterStates[m_Omens];
					p.Omen = m_Omens > 0 ? Omens[m_Omens - 1] : "The sigil is quiet. Nothing below has noticed you yet.";
				}

				return p;
			}

			public void Start( List<BaseRegion> regions )
			{
				m_Regions = regions;
				m_Timer = Timer.DelayCall( TimeSpan.FromSeconds( 5.0 ), TimeSpan.FromSeconds( 5.0 ), new TimerCallback( OnTick ) );
			}

			private void OnTick()
			{
				ApplyDifficulty();
				PruneMonsters();
				CheckClock();
				CheckOmens();
				CheckBoss( Point3D.Zero, false );
				RefreshGumps();
			}

			// KEEPS EVERY OPEN PROGRESS GUMP IN THE DUNGEON CURRENT; ONE THAT ALREADY SHOWS THE LATEST IS LEFT ALONE
			private void RefreshGumps()
			{
				DungeonProgress progress = null;

				foreach ( Mobile m in GetAllConnectedPlayers( m_Map ) )
				{
					DungeonSigilGump gump = m.FindGump( typeof( DungeonSigilGump ) ) as DungeonSigilGump;
					if ( gump == null )
						continue;

					if ( progress == null )
						progress = GetProgress();

					if ( !progress.Matches( gump.Progress ) )
						DungeonInstanceType.Instance.SendProgress( m );
				}
			}

			public void Delete()
			{
				m_Deleted = true;

				if ( m_Timer != null )
					m_Timer.Stop();

				// UNREGISTERING A REGION DELETES ITS SPAWN ENTRIES
				foreach ( BaseRegion region in m_Regions )
				{
					if ( region.Registered )
						region.Unregister();
				}
			}

			private void Broadcast( int hue, string text )
			{
				foreach ( Mobile m in GetAllConnectedPlayers( m_Map ) )
					m.SendMessage( hue, text );
			}

			private static bool IsScalable( BaseCreature bc )
			{
				return bc != null && MobileUtilities.TryGetMasterPlayer( bc ) == null;
			}

			// WHAT COUNTS TOWARD WAKING THE BOSS, AND WHAT THE BOSS MAY BE. ONLY A RUN SAVED BEFORE THEY WERE KEPT OUT HOLDS A VILLAIN
			private static bool IsCountedMonster( BaseCreature bc )
			{
				return IsMonster( bc ) && !IsQuestVillain( bc.GetType() );
			}

			private static bool IsMonster( BaseCreature bc )
			{
				return IsScalable( bc ) && !bc.Blessed && !( bc is BaseVendor ) && bc.AI != AIType.AI_Citizen;
			}

			public void ApplyDifficulty()
			{
				foreach ( Rectangle3D rect in m_Run.Definition.Area )
				{
					IPooledEnumerable eable = m_Map.GetMobilesInBounds( new Rectangle2D( rect.Start.X, rect.Start.Y, rect.Width, rect.Height ) );
					foreach ( Mobile m in eable )
					{
						BaseCreature bc = m as BaseCreature;
						if ( IsScalable( bc ) )
							Scale( bc );
					}
					eable.Free();
				}
			}

			// LIKE A CHAMPION'S SPAWN, WHAT A RUN HAS MADE STRONGER CANNOT BE TAMED AND TAKEN HOME
			private void Scale( BaseCreature bc )
			{
				if ( !m_Scaled.Add( bc.Serial ) )
					return;

				bc.Tamable = false;
				BaseCreature.BeefUp( bc, m_Run.Difficulty, false );
			}

			public void ExemptFromDifficulty( BaseCreature bc )
			{
				m_Scaled.Add( bc.Serial );
			}

			// CREATURES RESTORED FROM A SAVE WERE SCALED BEFORE IT
			public void MarkAllScaled()
			{
				foreach ( Mobile m in World.Mobiles.Values )
				{
					if ( Object.ReferenceEquals( m.Map, m_Map ) && IsScalable( m as BaseCreature ) )
						m_Scaled.Add( m.Serial );
				}
			}

			public string EliteReport
			{
				get
				{
					List<string> kinds = new List<string>();
					int removed = 0;
					foreach ( KeyValuePair<Type, int> kvp in m_Elites )
					{
						kinds.Add( String.Format( "{0} (-{1})", kvp.Key.Name, kvp.Value ) );
						removed += kvp.Value;
					}
					kinds.Sort( StringComparer.Ordinal );

					return String.Format( "cutoff {0:0.0} points before difficulty, {1} extras removed: {2}", m_EliteCutoff, removed, kinds.Count > 0 ? String.Join( ", ", kinds.ToArray() ) : "no elites" );
				}
			}

			// ONE OF THE STRONGEST KINDS THAT LIVE HERE TAKES EACH QUEST VILLAIN'S PLACE. RUNS BEFORE DIFFICULTY, LIKE THE THINNING BELOW
			public void FillVacancies( List<Point3D> vacancies )
			{
				if ( vacancies.Count == 0 )
					return;

				Dictionary<Mobile, int> monsters = new Dictionary<Mobile, int>();
				foreach ( Mobile m in World.Mobiles.Values )
				{
					BaseCreature bc = m as BaseCreature;
					if ( bc != null && Object.ReferenceEquals( bc.Map, m_Map ) && IsCountedMonster( bc ) )
						monsters[bc] = GetPoints( bc );
				}

				List<Type> kinds = StrongestKinds( monsters );

				foreach ( Point3D vacancy in vacancies )
				{
					Point3D p = vacancy;
					if ( m_Map.CanFit( p.X, p.Y, p.Z, 16, false, false ) || m_Run.Definition.TryGetRandomStandable( m_Map, out p ) )
						Settle( kinds.Count > 0 ? kinds[Utility.Random( kinds.Count )] : typeof( Daemon ), p );
				}
			}

			// NULL WHERE A REGION REMOVES WHAT DOES NOT BELONG THERE
			private BaseCreature Settle( Type kind, Point3D p )
			{
				BaseCreature bc = (BaseCreature)Activator.CreateInstance( kind );
				bc.Home = p;
				bc.RangeHome = 10;
				bc.MoveToWorld( p, m_Map );
				bc.OnAfterSpawn();
				return bc.Deleted ? null : bc;
			}

			// DENSITY DOES NOT MULTIPLY ELITES. RUNS BEFORE DIFFICULTY, WHICH WOULD SKEW WHAT EACH MONSTER IS WORTH
			public void ThinElites( HashSet<Mobile> extras )
			{
				Dictionary<Type, List<BaseCreature>> kinds = new Dictionary<Type, List<BaseCreature>>();
				int count = 0;

				foreach ( Mobile m in World.Mobiles.Values )
				{
					BaseCreature bc = m as BaseCreature;
					if ( bc == null || !Object.ReferenceEquals( bc.Map, m_Map ) || !IsMonster( bc ) )
						continue;

					List<BaseCreature> kind;
					if ( !kinds.TryGetValue( bc.GetType(), out kind ) )
						kinds[bc.GetType()] = kind = new List<BaseCreature>();

					kind.Add( bc );
					count++;
				}

				if ( count == 0 )
					return;

				// STATS ARE PARTLY RANDOM, SO A KIND IS JUDGED BY ITS AVERAGE
				Dictionary<Type, double> worth = new Dictionary<Type, double>();
				List<double> ranked = new List<double>();
				double total = 0.0;

				foreach ( KeyValuePair<Type, List<BaseCreature>> kvp in kinds )
				{
					double sum = 0.0;
					foreach ( BaseCreature bc in kvp.Value )
						sum += GetPoints( bc );

					double average = sum / kvp.Value.Count;
					worth[kvp.Key] = average;
					total += sum;

					for ( int i = 0; i < kvp.Value.Count; i++ )
						ranked.Add( average );
				}

				ranked.Sort();
				m_EliteCutoff = Math.Max( ranked[count * ( 100 - EliteTopPercent ) / 100], total / count * EliteAveragePercent / 100.0 );

				foreach ( KeyValuePair<Type, List<BaseCreature>> kvp in kinds )
				{
					// NOTHING IS THINNED YET, SO A KIND'S SHARE IS THE SAME AT EVERY DENSITY
					bool common = kvp.Value.Count * 100 >= count * CommonPercent;
					if ( common || worth[kvp.Key] < m_EliteCutoff )
						continue;

					int removed = 0;
					foreach ( BaseCreature bc in kvp.Value )
					{
						if ( !extras.Contains( bc ) )
							continue;

						bc.SpawnerID = 0;
						bc.Delete();
						removed++;
					}

					m_Elites[kvp.Key] = removed;
				}
			}

			// SPAWNERS ARE BUILT FOR A MONSTER OR TWO, SO THE EXTRAS WOULD PILE UP ON THEM
			public void SpreadExtras( HashSet<Mobile> extras )
			{
				List<BaseCreature> monsters = new List<BaseCreature>();
				foreach ( Mobile m in extras )
				{
					BaseCreature bc = m as BaseCreature;
					if ( bc != null && !bc.Deleted && Object.ReferenceEquals( bc.Map, m_Map ) && IsMonster( bc ) )
						monsters.Add( bc );
				}

				if ( monsters.Count > 0 )
					SpawnSpreader.Spread( m_Run.Definition, m_Map, monsters );
			}

			private static int GetPoints( BaseCreature bc )
			{
				return Math.Max( 1, Avatar.CoinRewardCalculator.GetKillCoinValue( bc ) );
			}

			public void TrackMonsters()
			{
				foreach ( Mobile m in World.Mobiles.Values )
				{
					BaseCreature bc = m as BaseCreature;
					if ( bc == null || !Object.ReferenceEquals( bc.Map, m_Map ) )
						continue;

					// A PREMIUM SPAWNER RESTARTS ITSELF WHEN ITS CREATURE DIES
					bc.SpawnerID = 0;

					if ( IsCountedMonster( bc ) )
						m_Monsters[bc] = GetPoints( bc );
				}

				TopUp();

				// A SPRAWLING DUNGEON ASKS NO MORE THAN ITS COMPLEXITY GROUP'S CAP
				int density = DensityRaisesKills ? m_Run.SpawnDensity : MinSpawnDensity;

				// ELITES ARE AT THEIR OVERWORLD COUNT ALREADY; ONLY THE REST SHRINKS TO THE DENSITY ASKED FOR
				long weighted = 0;
				foreach ( KeyValuePair<Mobile, int> kvp in m_Monsters )
					weighted += (long)kvp.Value * ( m_Elites.ContainsKey( kvp.Key.GetType() ) ? m_Run.SpawnDensity : density );

				long required = weighted * BossThresholdPercent / ( 100 * m_Run.SpawnDensity );
				DungeonComplexity complexity = DungeonComplexity.Find( m_Run.Definition );
				if ( complexity != null )
					required = Math.Min( required, complexity.GetCap( density ) );

				m_RequiredPoints = (int)Math.Max( 1, required );
				ChooseBossType();
			}

			// A DUNGEON THAT IS ALMOST EMPTY GETS MORE OF WHAT ALREADY LIVES THERE, BUT NO MORE ELITES
			private void TopUp()
			{
				List<Type> kinds = new List<Type>();
				foreach ( Mobile m in m_Monsters.Keys )
				{
					if ( m.GetType().GetConstructor( Type.EmptyTypes ) != null && !m_Elites.ContainsKey( m.GetType() ) )
						kinds.Add( m.GetType() );
				}

				for ( int count = m_Monsters.Count; kinds.Count > 0 && count < MinMonsters * m_Run.SpawnDensity; count++ )
				{
					Point3D p;
					if ( !m_Run.Definition.TryGetRandomStandable( m_Map, out p ) )
						return;

					BaseCreature bc = Settle( kinds[Utility.Random( kinds.Count )], p );
					if ( bc == null )
						continue;

					Scale( bc );
					m_Monsters[bc] = GetPoints( bc );
				}
			}

			// THE KILLS WORTH A REMARK: THE STRONGEST TENTH OF WHAT LIVES HERE
			private int BigKill
			{
				get
				{
					if ( m_BigKill == 0 && m_Monsters.Count > 0 )
					{
						List<int> points = new List<int>( m_Monsters.Values );
						points.Sort();
						m_BigKill = Math.Max( 2, points[points.Count * 9 / 10] );
					}

					return m_BigKill > 0 ? m_BigKill : int.MaxValue;
				}
			}

			// THE DUNGEON MASTER SPEAKS ONLY NOW AND THEN, EXCEPT WHEN IT MATTERS
			private void Remark( DungeonMaster.Remark remark, bool always )
			{
				DungeonMaster master = DungeonInstanceType.Instance.GetDungeonMaster( m_Map );
				if ( master == null || ( !always && DateTime.Now < m_NextRemark ) )
					return;

				m_NextRemark = DateTime.Now + RemarkCooldown;
				master.Speak( remark, m_Map );
			}

			// THE BOSS'S FALL OPENS A WAY BACK TO WHERE THE RUN BEGAN
			private void OpenWayBack( Point3D near )
			{
				Point3D p = near;
				for ( int i = 0; i < 8; i++ )
				{
					int x = near.X + Utility.RandomMinMax( -3, 3 ), y = near.Y + Utility.RandomMinMax( -3, 3 );
					if ( ( x != near.X || y != near.Y ) && m_Map.CanFit( x, y, near.Z, 16, false, false ) && m_Run.Definition.Contains( new Point3D( x, y, near.Z ) ) )
					{
						p = new Point3D( x, y, near.Z );
						break;
					}
				}

				DungeonInstanceExitTeleporter gate = new DungeonInstanceExitTeleporter( 0xF6C );
				gate.Name = DungeonInstanceType.Instance.GetDungeonMaster( m_Map ) != null ? "a portal to the Dungeon Master's hall" : "the way out";
				gate.Hue = 0x21;
				gate.Light = LightType.Circle300;
				gate.MoveToWorld( p, m_Map );

				Effects.SendLocationParticles( EffectItem.Create( p, m_Map, EffectItem.DefaultDuration ), 0x376A, 9, 32, 0x21, 0, 5030, 0 );
				Effects.PlaySound( p, m_Map, 0x20E );
			}

			public bool CreditKill( BaseCreature bc )
			{
				if ( Object.ReferenceEquals( bc, m_Boss ) )
				{
					OnBossSlain( bc );
					return true;
				}

				int points;
				if ( !m_Monsters.TryGetValue( bc, out points ) )
					return false;

				m_Monsters.Remove( bc );
				m_KilledPoints += points;

				if ( points >= BigKill && Utility.RandomBool() )
					Remark( DungeonMaster.Remark.BigKill, false );

				CheckOmens();
				CheckBoss( bc.Location, true );
				return true;
			}

			public void OnPlayerDeath( Mobile m )
			{
				if ( Won )
					return;

				m_AnyDeaths = true;

				if ( m_Boss != null && Object.ReferenceEquals( m.LastKiller, m_Boss ) && DungeonInstanceType.Instance.GetDungeonMaster( m_Map ) != null )
					ExplicitAchievement.TryAward( ExplicitAchievementType.DungeonBossDeath, m as PlayerMobile );
			}

			// ONE OMEN PER THRESHOLD CROSSED, ONLY THE LATEST IF A KILL CROSSES SEVERAL
			private void CheckOmens()
			{
				if ( m_BossPhase != BossPhase.Dormant || m_Expired )
					return;

				int reached = OmensReached();
				if ( reached > m_Omens )
				{
					m_Omens = reached;
					Broadcast( 0x22, Omens[m_Omens - 1] );
				}
			}

			private int OmensReached()
			{
				int percent = ProgressPercent;
				int reached = 0;

				while ( reached < OmenPercents.Length && percent >= OmenPercents[reached] )
					reached++;

				return reached;
			}

			// DELETED OR LOST MONSTERS LEAVE THE TOTAL
			private void PruneMonsters()
			{
				List<Mobile> gone = new List<Mobile>();
				foreach ( Mobile m in m_Monsters.Keys )
				{
					if ( !IsCountedMonster( m as BaseCreature ) || !Object.ReferenceEquals( m.Map, m_Map ) )
						gone.Add( m );
				}

				foreach ( Mobile m in gone )
					m_Monsters.Remove( m );
			}

			// THE BOSS IS ONE OF THE STRONGER KINDS THAT LIVE HERE, NOT ALWAYS THE STRONGEST
			private void ChooseBossType()
			{
				List<Type> kinds = StrongestKinds( m_Monsters );
				if ( kinds.Count > 0 )
					m_BossType = kinds[Utility.Random( kinds.Count )];
			}

			private static List<Type> StrongestKinds( Dictionary<Mobile, int> monsters )
			{
				Dictionary<Type, int> worth = new Dictionary<Type, int>();
				foreach ( KeyValuePair<Mobile, int> kvp in monsters )
				{
					BaseCreature bc = (BaseCreature)kvp.Key;
					Type type = bc.GetType();
					int best;

					if ( !bc.NoWalker && type.GetConstructor( Type.EmptyTypes ) != null && ( !worth.TryGetValue( type, out best ) || kvp.Value > best ) )
						worth[type] = kvp.Value;
				}

				List<Type> kinds = new List<Type>( worth.Keys );
				kinds.Sort( delegate( Type a, Type b ) { return worth[b].CompareTo( worth[a] ); } );

				return kinds.GetRange( 0, Math.Min( StrongKinds, kinds.Count ) );
			}

			private void CheckBoss( Point3D near, bool hasNear )
			{
				if ( m_Deleted || m_Expired || m_BossPending )
					return;

				if ( m_BossPhase == BossPhase.Dormant && m_RequiredPoints > 0 && m_KilledPoints >= m_RequiredPoints )
					WakeBoss( near, hasNear );
				else if ( m_BossPhase == BossPhase.Awake && ( m_Boss == null || m_Boss.Deleted ) )
					ScheduleBoss( near, hasNear, TimeSpan.Zero );
			}

			public bool ForceBoss( Point3D near )
			{
				if ( m_Deleted || m_Expired || m_BossPending || m_BossPhase != BossPhase.Dormant )
					return false;

				WakeBoss( near, true );
				return true;
			}

			private void WakeBoss( Point3D near, bool hasNear )
			{
				m_BossPhase = BossPhase.Awake;
				Broadcast( 0x22, WakeOmen );
				Remark( DungeonMaster.Remark.BossRises, true );

				if ( hasNear )
					Effects.PlaySound( near, m_Map, 0x2F3 );

				ScheduleBoss( near, hasNear, TimeSpan.FromSeconds( 3.0 ) );
			}

			private void ScheduleBoss( Point3D near, bool hasNear, TimeSpan delay )
			{
				m_BossPending = true;

				Timer.DelayCall( delay, delegate
				{
					m_BossPending = false;

					if ( !m_Deleted && !m_Expired && m_BossPhase == BossPhase.Awake && ( m_Boss == null || m_Boss.Deleted ) )
						SpawnBoss( hasNear ? near : PickBossOrigin( near ) );
				} );
			}

			// WHERE THE NEAREST LIVING PLAYER STANDS
			private Point3D PickBossOrigin( Point3D near )
			{
				Mobile nearest = null;
				foreach ( Mobile m in GetAllConnectedPlayers( m_Map ) )
				{
					if ( m.Alive && m.AccessLevel == AccessLevel.Player && ( nearest == null || m.GetDistanceToSqrt( near ) < nearest.GetDistanceToSqrt( near ) ) )
						nearest = m;
				}

				if ( nearest != null )
					return nearest.Location;

				Point3D p;
				return m_Run.Definition.TryGetRandomStandable( m_Map, out p ) ? p : m_Run.Definition.Landing;
			}

			// A FREE SPOT A FEW STEPS AWAY, IN SIGHT OF THE KILL THAT WOKE IT
			private Point3D FindBossSpot( Point3D near )
			{
				// THE BOSS CANNOT SWIM, SO AFTER A KILL IN THE WATER IT RISES BY THE NEAREST PLAYER INSTEAD
				if ( !m_Map.CanFit( near.X, near.Y, near.Z, 16, false, false ) )
					near = PickBossOrigin( near );

				for ( int i = 0; i < 30; i++ )
				{
					int x = near.X + Utility.RandomMinMax( -4, 4 );
					int y = near.Y + Utility.RandomMinMax( -4, 4 );
					int z = near.Z;

					if ( ( x == near.X && y == near.Y ) || !m_Run.Definition.Contains( new Point3D( x, y, z ) ) )
						continue;

					if ( !m_Map.CanFit( x, y, z, 16, false, false ) )
					{
						z = m_Map.GetAverageZ( x, y );
						if ( Math.Abs( z - near.Z ) > 8 || !m_Map.CanFit( x, y, z, 16, false, false ) )
							continue;
					}

					if ( m_Map.LineOfSight( new Point3D( near.X, near.Y, near.Z + 10 ), new Point3D( x, y, z + 10 ) ) )
						return new Point3D( x, y, z );
				}

				return near;
			}

			// A REAL MONSTER OF ITS KIND, SPAWNED LIKE THE REST SO IT STARTS OUT AS STRONG AS THEY ARE
			private BaseCreature CreateBoss( Point3D p )
			{
				BaseCreature boss = null;

				try
				{
					if ( m_BossType != null )
						boss = Settle( m_BossType, p );
				}
				catch
				{
				}

				return boss ?? Settle( typeof( Daemon ), p ) ?? new Daemon();
			}

			// SOME KINDS FLEE, WAIT TO BE STRUCK, LURK OUT OF SIGHT, KEEP TO THE WATER OR ARE INNOCENT. A BOSS STANDS ON SOLID GROUND AND FIGHTS
			private static void MakeHostile( BaseCreature boss )
			{
				if ( boss.AI != AIType.AI_Mage && boss.AI != AIType.AI_Archer )
					boss.AI = AIType.AI_Melee;

				boss.FightMode = FightMode.Closest;
				boss.Karma = -Math.Abs( boss.Karma );
				boss.Kills = Math.Max( 1, boss.Kills );

				boss.WhisperHue = 0;
				boss.CanHearGhosts = false;
				boss.CantWalk = false;
				boss.CanSwim = false;
				boss.Hidden = false;
			}

			private void Empower( BaseCreature boss )
			{
				int d = Level;

				string name = NameList.RandomName( "demonic" );
				if ( !String.IsNullOrEmpty( name ) )
					boss.Name = name;

				boss.Title = RandomThings.RandomEvilTitle();
				boss.NameHue = 0x22;
				boss.Tamable = false;

				int statFloor = 150 + 50 * d;
				boss.RawStr = Math.Max( (int)( boss.RawStr * 1.5 ), statFloor );
				boss.RawDex = Math.Max( (int)( boss.RawDex * 1.5 ), statFloor );
				boss.RawInt = Math.Max( (int)( boss.RawInt * 1.5 ), statFloor );
				boss.HitsMaxSeed = Math.Min( 15000, Math.Max( boss.HitsMax * 3, 300 + 150 * d ) );

				double skillFloor = Math.Min( 120.0, 75.0 + 9.0 * d );
				for ( int i = 0; i < boss.Skills.Length; i++ )
				{
					if ( boss.Skills[i].Base > 0.0 && boss.Skills[i].Base < skillFloor )
						boss.Skills[i].Base = skillFloor;
				}

				boss.DamageMin = Math.Max( boss.DamageMin, 8 + 3 * d );
				boss.DamageMax = Math.Max( boss.DamageMax, boss.DamageMin + 8 );
				boss.VirtualArmor = Math.Max( boss.VirtualArmor, 30 + 5 * d );

				boss.Hits = boss.HitsMax;
				boss.Stam = boss.StamMax;
				boss.Mana = boss.ManaMax;
			}

			private void SpawnBoss( Point3D near )
			{
				Point3D p = FindBossSpot( near );
				BaseCreature boss = CreateBoss( p );

				BaseCreature.BeefUp( boss, m_Run.Difficulty, false );
				Empower( boss );
				MakeHostile( boss );
				boss.Home = p;
				boss.RangeHome = 10;
				boss.MoveToWorld( p, m_Map );
				m_Scaled.Add( boss.Serial );
				m_Boss = boss;

				Effects.SendLocationParticles( EffectItem.Create( p, m_Map, EffectItem.DefaultDuration ), 0x3728, 10, 10, 2023 );
				Effects.SendLocationParticles( EffectItem.Create( p, m_Map, EffectItem.DefaultDuration ), 0x3709, 10, 30, 5052 );
				Effects.PlaySound( p, m_Map, 0x1FE );

				Mobile target = null;
				IPooledEnumerable eable = m_Map.GetMobilesInRange( p, 12 );
				foreach ( Mobile m in eable )
				{
					if ( m.Player && m.Alive && m.AccessLevel == AccessLevel.Player && ( target == null || m.GetDistanceToSqrt( p ) < target.GetDistanceToSqrt( p ) ) )
						target = m;
				}
				eable.Free();

				if ( target != null )
					boss.Combatant = target;

				Broadcast( 0x22, String.Format( "{0} {1} has risen to defend this place!", boss.Name, boss.Title ) );

				if ( ClearOnBoss )
					ClearMonsters();
			}

			// DEFERRED: AN AREA ATTACK MAY STILL BE WORKING THROUGH THEM
			private void ClearMonsters()
			{
				Timer.DelayCall( TimeSpan.Zero, delegate
				{
					if ( m_Deleted )
						return;

					List<BaseCreature> monsters = new List<BaseCreature>();
					foreach ( Mobile m in World.Mobiles.Values )
					{
						BaseCreature bc = m as BaseCreature;
						if ( bc != null && Object.ReferenceEquals( bc.Map, m_Map ) && !Object.ReferenceEquals( bc, m_Boss ) && IsMonster( bc ) )
							monsters.Add( bc );
					}

					foreach ( BaseCreature bc in monsters )
						bc.Delete();

					PruneMonsters();
				} );
			}

			private void OnBossSlain( BaseCreature boss )
			{
				m_StoppedAt = TimeRemaining();
				m_Boss = null;
				m_BossPhase = BossPhase.Slain;

				Difficulty difficulty = m_Run.Difficulty;
				DungeonComplexity tier = DungeonComplexity.Find( m_Run.Definition );
				Complexity complexity = tier != null ? tier.Complexity : Complexity.None;
				TimeSpan limit = m_Run.TimeLimit;
				int density = m_Run.SpawnDensity;
				DungeonBossChest chest = new DungeonBossChest( limit, difficulty, density, complexity );
				chest.SetOwner( boss );
				ChampionRewards.AddBossRewards( chest, boss, 0,
					DungeonRewards.GetBossItemDropChance( limit, difficulty, density, complexity ), DungeonRewards.GetArtifactDropChance( limit, difficulty, density, complexity ) );
				DungeonRewards.AddRareItem( chest, DungeonRewards.GetRareItemDropChance( limit, difficulty, density, complexity ) );

				Effects.SendLocationParticles( EffectItem.Create( boss.Location, m_Map, EffectItem.DefaultDuration ), 0x376A, 9, 32, 5008 );
				Effects.PlaySound( boss.Location, m_Map, 0x1F7 );

				// A RUN FROM THE DUNGEON MASTER'S HALL SENDS ITS TREASURE TO HIS VAULT; ANY OTHER LEAVES IT WHERE THE BOSS FELL
				DungeonMaster master = DungeonInstanceType.Instance.GetDungeonMaster( m_Map );
				string spoils;

				if ( master != null )
				{
					master.LockVault();
					DungeonLobbyInstanceType.PlaceVaultChest( master.Map, chest );
					spoils = "Its treasure awaits you in the Dungeon Master's vault.";
				}
				else
				{
					chest.MoveToWorld( boss.Location, m_Map );
					ShowerCoin( boss.Location, DungeonRewards.GetGoldPercent( limit, difficulty, density, complexity ) );
					spoils = "Its treasure is yours.";
				}

				if ( m_Run.Timed )
					Broadcast( 0x3B2, String.Format( "{0} {1} has fallen with {2} to spare! {3}", boss.Name, boss.Title, FormatTime( m_StoppedAt ), spoils ) );
				else
					Broadcast( 0x3B2, String.Format( "{0} {1} has fallen! {2}", boss.Name, boss.Title, spoils ) );

				OpenWayBack( boss.Location );
				Remark( DungeonMaster.Remark.BossFalls, true );
				ClearMonsters();

				if ( master != null )
				{
					CustomEventSink.InvokeDungeonRunCompleted( new DungeonRunCompletedArgs
					{
						Winners = master.GetOnlineVaultOwners(),
						DungeonName = m_Run.Definition.Name,
						Complexity = complexity,
						Difficulty = difficulty,
						SpawnDensity = density,
						TimeLimit = limit,
						TimeRemaining = m_StoppedAt,
						PlayersEntered = master.EnteredCount,
						AnyDeaths = m_AnyDeaths
					} );
				}
			}

			// THE QUEST VILLAIN'S SHOWER OF COINS AND GEMS, KEPT INSIDE THE DUNGEON AND THINNED BY THE GOLD PERCENT
			private void ShowerCoin( Point3D center, int goldPercent )
			{
				int radius = 7 + Level;
				for ( int x = -radius; x <= radius; x++ )
				{
					for ( int y = -radius; y <= radius; y++ )
					{
						Point3D p = new Point3D( center.X + x, center.Y + y, center.Z );
						if ( x * x + y * y <= radius * radius && m_Run.Definition.Contains( p ) && Utility.Random( 100 ) < goldPercent )
							new GoodiesTimer( m_Map, p.X, p.Y ).Start();
					}
				}
			}

			public void StartClock()
			{
				if ( m_Run.Timed )
					SetDeadline( m_Run.TimeLimit );
			}

			private void SetDeadline( TimeSpan remaining )
			{
				m_Deadline = DateTime.Now + remaining;
				m_NextWarning = 0;
				m_NextPace = 0;

				while ( m_NextPace < PaceChecks.Length && remaining.TotalSeconds <= m_Run.TimeLimit.TotalSeconds * ( 1 - PaceChecks[m_NextPace] ) )
					m_NextPace++;

				while ( m_NextWarning < ClockWarnings.Length && ClockWarnings[m_NextWarning] >= remaining )
					m_NextWarning++;
			}

			private TimeSpan TimeRemaining()
			{
				if ( !m_Run.Timed )
					return TimeSpan.Zero;

				if ( Won )
					return m_StoppedAt;

				TimeSpan left = m_Deadline - DateTime.Now;
				return left > TimeSpan.Zero ? left : TimeSpan.Zero;
			}

			public string ClockLabel
			{
				get
				{
					if ( !m_Run.Timed )
						return "untimed";

					return String.Format( Won ? "won with {0} left" : "{0} left", FormatTime( TimeRemaining() ) );
				}
			}

			public void SendTimeRemaining( Mobile m )
			{
				if ( m_Run.Timed && !Won && !m_Expired )
					m.SendMessage( 0x22, "You have {0} to defeat the master of this place.", FormatTime( TimeRemaining() ) );
			}

			private static string FormatTime( TimeSpan time )
			{
				int minutes = (int)time.TotalMinutes;
				int seconds = time.Seconds;

				if ( minutes > 0 && seconds == 0 )
					return String.Format( "{0} minute{1}", minutes, minutes == 1 ? "" : "s" );

				if ( minutes > 0 )
					return String.Format( "{0}:{1:00}", minutes, seconds );

				return String.Format( "{0} second{1}", seconds, seconds == 1 ? "" : "s" );
			}

			private void CheckClock()
			{
				if ( !m_Run.Timed || Won || m_Expired )
					return;

				TimeSpan left = TimeRemaining();

				if ( left <= TimeSpan.Zero )
				{
					m_Expired = true;
					Broadcast( 0x22, "Time has run out! The dungeon crumbles away around you." );

					DungeonMaster master = DungeonInstanceType.Instance.GetDungeonMaster( m_Map );
					if ( master != null )
					{
						foreach ( PlayerMobile pm in master.GetOnlineFinishers() )
							ExplicitAchievement.TryAward( ExplicitAchievementType.DungeonTimeout, pm );
					}

					Map map = m_Map;
					Timer.DelayCall( TimeSpan.Zero, delegate { DungeonInstanceType.Instance.ExpireInstance( map ); } );
				}
				else if ( m_NextPace < PaceChecks.Length && left.TotalSeconds <= m_Run.TimeLimit.TotalSeconds * ( 1 - PaceChecks[m_NextPace] ) )
				{
					int expected = (int)( PaceChecks[m_NextPace++] * 100 );
					if ( m_BossPhase != BossPhase.Dormant )
						return;

					if ( ProgressPercent + PaceMargin < expected )
						Remark( DungeonMaster.Remark.Hurry, true );
					else if ( ProgressPercent > expected + PaceMargin )
						Remark( DungeonMaster.Remark.Praise, true );
				}
				else if ( m_NextWarning < ClockWarnings.Length && left <= ClockWarnings[m_NextWarning] )
				{
					Broadcast( 0x22, String.Format( "{0} remain before this place crumbles away.", FormatTime( ClockWarnings[m_NextWarning] ) ) );

					while ( m_NextWarning < ClockWarnings.Length && left <= ClockWarnings[m_NextWarning] )
						m_NextWarning++;
				}
			}

			public void Serialize( GenericWriter writer )
			{
				writer.Write( (int) 0 ); // version

				writer.Write( (int) m_KilledPoints );
				writer.Write( (int) m_RequiredPoints );

				writer.Write( (int) m_Monsters.Count );
				foreach ( KeyValuePair<Mobile, int> kvp in m_Monsters )
				{
					writer.Write( (Mobile) kvp.Key );
					writer.Write( (int) kvp.Value );
				}

				writer.Write( (TimeSpan) TimeRemaining() );
				writer.Write( (string) ( m_BossType != null ? m_BossType.Name : "" ) );
				writer.Write( (int) m_BossPhase );
				writer.Write( (Mobile) m_Boss );
				writer.Write( (bool) m_AnyDeaths );
			}

			public void Deserialize( GenericReader reader )
			{
				int version = reader.ReadInt();

				m_KilledPoints = reader.ReadInt();
				m_RequiredPoints = reader.ReadInt();

				int count = reader.ReadInt();
				for ( int i = 0; i < count; i++ )
				{
					BaseCreature bc = reader.ReadMobile() as BaseCreature;
					int points = reader.ReadInt();

					if ( IsCountedMonster( bc ) && Object.ReferenceEquals( bc.Map, m_Map ) )
						m_Monsters[bc] = points;
				}

				TimeSpan remaining = reader.ReadTimeSpan();
				string bossType = reader.ReadString();
				m_BossType = String.IsNullOrEmpty( bossType ) ? null : ScriptCompiler.FindTypeByName( bossType );
				m_BossPhase = (BossPhase)reader.ReadInt();
				m_Boss = reader.ReadMobile() as BaseCreature;
				m_AnyDeaths = reader.ReadBool();

				if ( m_BossType == null )
					ChooseBossType();

				m_Omens = OmensReached();

				if ( Won )
					m_StoppedAt = remaining;
				else if ( m_Run.Timed )
					SetDeadline( remaining > MinimumRestoredTime ? remaining : MinimumRestoredTime ); // THE CLOCK STOOD STILL WHILE THE SERVER WAS DOWN
			}
		}
	}
}
