using System;
using Server;
using Server.Mobiles;
using Server.Utilities;

namespace Server.Engines.Instancing
{
	// AN UNCOMMON DROP BOUND TO ONE DUNGEON; CARRIED THROUGH A DEMONIC RIFT, THE DUNGEON MASTER HURLS IT TO OPEN THE WAY THERE
	public class DemonicSigil : Item
	{
		private const int MasterRange = 18;
		public const int MAX_DAYS_AGE = 7;

		private static Timer m_CleanupTimer; // Keep track to make sure it's not GC'd

		public override string DefaultDescription
		{
			get
			{
				return "This sigil, torn from a demon, holds the way to a dungeon. Carry it through a demonic rift to the Dungeon Master's hall and place it upon the pedestal at his side, and he will open the way. The power within slowly fades, and the sigil will crumble to dust " + MAX_DAYS_AGE + " days after it was found.<br><br>Its remaining power indicates how much time is left:<br>Potent (5 to 7 days)<br>Fading (3 to 5 days)<br>Waning (1 to 3 days)<br>Faint (less than 1 day)";
			}
		}

		private DateTime m_Created;
		private DungeonInstanceType.DungeonInstanceDefinition m_Definition;
		private bool m_Chosen;
		private Difficulty m_Difficulty;
		private int m_SpawnDensity;
		private int m_TimeIndex;

		[CommandProperty( AccessLevel.GameMaster )]
		public string DungeonName
		{
			get { return m_Definition != null ? m_Definition.DisplayName : null; }
			set
			{
				DungeonInstanceType.DungeonInstanceDefinition def = DungeonInstanceType.Instance.FindDefinition( value );
				if ( def == null )
					return;

				m_Definition = def;
				InvalidateProperties();
			}
		}

		[CommandProperty( AccessLevel.GameMaster )]
		public DateTime Created { get { return m_Created; } set { m_Created = value; InvalidateProperties(); } }

		public bool Chosen { get { return m_Chosen; } }
		public Difficulty ChosenDifficulty { get { return m_Difficulty; } }
		public int ChosenDensity { get { return m_SpawnDensity; } }
		public TimeSpan ChosenTimeLimit { get { return DungeonMaster.TimeLimits[m_TimeIndex]; } }

		// NULL WHEN NO DUNGEON IS LOADED TO BIND IT TO
		public static DemonicSigil Create()
		{
			DungeonInstanceType.DungeonInstanceDefinition def = DungeonInstanceType.Instance.GetRandomDefinition();
			return def != null ? new DemonicSigil( def ) : null;
		}

		[Constructable]
		public DemonicSigil( string dungeonName ) : this( DungeonInstanceType.Instance.FindDefinition( dungeonName ) )
		{
		}

		[Constructable]
		public DemonicSigil() : this( DungeonInstanceType.Instance.GetRandomDefinition() )
		{
		}

		public DemonicSigil( DungeonInstanceType.DungeonInstanceDefinition def ) : base( DungeonMasterSigil.OrbItemID )
		{
			m_Definition = def;
			Name = "a demonic sigil";
			Hue = 0x21;
			Light = LightType.Circle150;
			Weight = 1.0;
			m_Created = DateTime.UtcNow;
		}

		public DemonicSigil( Serial serial ) : base( serial )
		{
		}

		public static void Initialize()
		{
			m_CleanupTimer = Timer.DelayCall( TimeSpan.Zero, TimeSpan.FromHours( 1 ), delegate
			{
				Console.WriteLine("[Instance System]: Cleaning up expired demonic sigils");
				DateTime expirationTimestamp = DateTime.UtcNow.AddDays( 0 - MAX_DAYS_AGE );
				foreach ( DemonicSigil sigil in WorldUtilities.ForEachItem<DemonicSigil>( item => !item.Deleted ) )
				{
					if ( sigil.m_Created < expirationTimestamp )
						sigil.Delete();
					else
						sigil.InvalidateProperties();
				}
			} );
		}

		private TimeSpan TimeRemaining { get { return m_Created.AddDays( MAX_DAYS_AGE ) - DateTime.UtcNow; } }

		public DungeonInstanceType.DungeonInstanceDefinition Definition
		{
			get { return m_Definition; }
		}

		public void Choose( Difficulty difficulty, int density, int timeIndex )
		{
			m_Chosen = true;
			m_Difficulty = DungeonInstanceType.ClampDifficulty( difficulty );
			m_SpawnDensity = DungeonInstanceType.ClampSpawnDensity( density );
			m_TimeIndex = Math.Max( 0, Math.Min( DungeonMaster.TimeLimits.Length - 1, timeIndex ) );
			InvalidateProperties();
		}

		public override void AddNameProperties( ObjectPropertyList list )
		{
			base.AddNameProperties( list );

			if ( m_Chosen )
				list.Add( 1049644, String.Format( "{0}, {1} density, {2}", m_Difficulty, DungeonMaster.GetDensityLabel( m_SpawnDensity ), DungeonMaster.GetTimeLimitLabel( ChosenTimeLimit ).ToLower() ) );
			else
				list.Add( 1049644, "Bring it through a demonic rift" );

			DungeonInstanceType.DungeonInstanceDefinition def = Definition;
			list.Add( 1070722, def != null ? String.Format( "Opens the way to: {0}", def.Name ) : "Its power has faded" );

			DungeonComplexity complexity = DungeonComplexity.Find( def );
			if ( complexity != null )
				list.Add( 1060658, "Complexity\t{0}", complexity.Complexity ); // ~1_val~: ~2_val~
		}

		public override void GetProperties( ObjectPropertyList list )
		{
			base.GetProperties( list );

			TimeSpan timeRemaining = TimeRemaining;
			if ( timeRemaining.TotalDays < 1 )
				list.Add( "Power: Faint" ); // < 1 day
			else if ( timeRemaining.TotalDays < 3 )
				list.Add( "Power: Waning" ); // 1-3 days
			else if ( timeRemaining.TotalDays < 5 )
				list.Add( "Power: Fading" ); // 3-5 days
			else
				list.Add( "Power: Potent" ); // 5-7 days
		}

		// THE DUNGEON MASTER WHOSE HALL THE BEARER STANDS IN, IF ANY
		public static DungeonMaster FindMaster( Mobile from )
		{
			if ( from.Map == null || from.Map == Map.Internal )
				return null;

			foreach ( Mobile m in from.GetMobilesInRange( MasterRange ) )
			{
				DungeonMaster master = m as DungeonMaster;
				if ( master != null && !master.Deleted )
					return master;
			}

			return null;
		}

		public override void OnDoubleClick( Mobile from )
		{
			if ( !IsChildOf( from.Backpack ) )
			{
				from.SendLocalizedMessage( 1042001 ); // That must be in your pack for you to use it.
				return;
			}

			if ( Definition == null )
			{
				from.SendMessage( "The sigil is dark; whatever it led to is gone." );
				return;
			}

			if ( FindMaster( from ) == null )
			{
				from.SendMessage( 0x22, "The sigil throbs with demonic power. It must be returned through a demonic rift." );
				return;
			}

			from.CloseGump( typeof( DemonicSigilGump ) );
			from.SendGump( new DemonicSigilGump( from, this, m_Chosen ? m_Difficulty : Difficulty.Normal, m_Chosen ? m_SpawnDensity : DungeonInstanceType.DefaultSpawnDensity, m_Chosen ? m_TimeIndex : 1 ) );
		}

		public override void Serialize( GenericWriter writer )
		{
			base.Serialize( writer );
			writer.Write( (int) 1 ); // version

			writer.Write( (string) DungeonName );
			writer.Write( (bool) m_Chosen );
			writer.Write( (int) m_Difficulty );
			writer.Write( (int) m_SpawnDensity );
			writer.Write( (int) m_TimeIndex );
			writer.Write( (DateTime) m_Created );
		}

		public override void Deserialize( GenericReader reader )
		{
			base.Deserialize( reader );
			int version = reader.ReadInt();

			string dungeonName = reader.ReadString();
			m_Definition = dungeonName != null ? DungeonInstanceType.Instance.FindDefinition( dungeonName ) : null;
			m_Chosen = reader.ReadBool();
			m_Difficulty = (Difficulty)reader.ReadInt();
			m_SpawnDensity = reader.ReadInt();
			m_TimeIndex = reader.ReadInt();
			m_Created = reader.ReadDateTime();
		}
	}
}
