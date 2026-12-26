using System;
using Server;
using Server.Items;

namespace Server.Engines.Instancing
{
	// ITS SERIAL KEYS THE DUNGEON INSTANCE, SO EVERYONE WHO STEPS THROUGH SHARES ONE RUN
	public class DungeonLobbyPortal : InstancePortal
	{
		private DungeonMaster m_Master;
		private DungeonInstanceType.DungeonInstanceDefinition m_Definition;
		private Difficulty m_Difficulty;
		private int m_SpawnDensity;
		private TimeSpan m_TimeLimit;
		private bool m_Used;
		private Timer m_Timer;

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

		public DungeonMaster Master { get { return m_Master; } }

		[CommandProperty( AccessLevel.GameMaster )]
		public new Difficulty Difficulty { get { return m_Difficulty; } }

		[CommandProperty( AccessLevel.GameMaster )]
		public int SpawnDensity { get { return m_SpawnDensity; } }

		[CommandProperty( AccessLevel.GameMaster )]
		public TimeSpan TimeLimit { get { return m_TimeLimit; } }

		[CommandProperty( AccessLevel.GameMaster )]
		public string InstanceStatus { get { return DungeonInstanceType.Instance.GetInstanceStatus( Serial ); } }

		private const int OpeningItemID = 0x1AF3;
		private const int OpenItemID = 0xF6C;

		public DungeonLobbyPortal( DungeonMaster master, DungeonInstanceType.DungeonInstanceDefinition def, Difficulty difficulty, int density, TimeSpan timeLimit ) : base( OpeningItemID )
		{
			m_Master = master;
			m_Definition = def;
			m_Difficulty = difficulty;
			m_SpawnDensity = density;
			m_TimeLimit = timeLimit;

			Name = "a portal to " + def.Name;
			Hue = 0x21;
			Light = LightType.Circle300;

			StartTimer();
		}

		public DungeonLobbyPortal( Serial serial ) : base( serial )
		{
		}

		// THE GATE TEARS OPEN, THEN SETTLES INTO A STEADY MOONGATE
		public void PlayOpening()
		{
			Timer.DelayCall( TimeSpan.FromSeconds( 2 ), delegate { ItemID = OpenItemID; } );
		}

		protected override bool Use( Mobile from )
		{
			if ( !from.Alive )
			{
				from.SendMessage( "The portal will not carry the dead." );
				return false;
			}

			// ONE SIGIL, ONE RUN: UNTIL THE NEXT CHECK REMOVES IT, A SPENT PORTAL WOULD OTHERWISE START ANOTHER
			if ( IsSpent )
			{
				from.SendMessage( "The portal flickers; the dungeon beyond it is gone." );
				return false;
			}

			DungeonInstanceType.DungeonInstanceDefinition def = m_Definition;
			if ( def == null || m_Master == null || m_Master.Deleted )
			{
				from.SendMessage( "The portal flickers; whatever lay beyond it is gone." );
				return false;
			}

			if ( !DungeonInstanceType.Instance.SendToConfiguredInstance( from, Serial, def, m_Difficulty, m_SpawnDensity, m_Master.ReturnMap, m_Master.ReturnPoint, m_TimeLimit ) )
				return false;

			m_Used = true;
			m_Master.OnPortalUsed( from );
			return true;
		}

		private bool IsSpent { get { return m_Used && !DungeonInstanceType.Instance.HasInstance( Serial ); } }

		private void StartTimer()
		{
			m_Timer = Timer.DelayCall( TimeSpan.FromSeconds( 5.0 ), TimeSpan.FromSeconds( 5.0 ), new TimerCallback( Check ) );
		}

		// ONCE THE DUNGEON BEHIND IT IS GONE, THE PORTAL GOES TOO
		private void Check()
		{
			if ( !IsSpent )
				return;

			Effects.SendLocationParticles( EffectItem.Create( Location, Map, EffectItem.DefaultDuration ), 0x3728, 8, 20, 0x21, 0, 5042, 0 );
			Effects.PlaySound( Location, Map, 0x1FE );

			if ( m_Master != null && !m_Master.Deleted )
				m_Master.OnPortalSpent( this );

			Delete();
		}

		public override void AddNameProperties( ObjectPropertyList list )
		{
			base.AddNameProperties( list );
			list.Add( 1070722, String.Format( "Difficulty: {0}", m_Difficulty ) );
			DungeonComplexity complexity = DungeonComplexity.Find( m_Definition );
				list.Add( 1070722, "Complexity: " + ( complexity != null ? complexity.Complexity.ToString() : "unknown" ) );
			list.Add( 1070722, String.Format( "Density: {0}", DungeonMaster.GetDensityLabel( m_SpawnDensity ) ) );
			list.Add( 1070722, String.Format( "Time limit: {0}", DungeonMaster.GetTimeLimitLabel( m_TimeLimit ) ) );
		}

		public override void OnAfterDelete()
		{
			base.OnAfterDelete();

			if ( m_Timer != null )
				m_Timer.Stop();

			DungeonInstanceType.Instance.CleanupInstance( Serial );
		}

		public override void Serialize( GenericWriter writer )
		{
			base.Serialize( writer );
			writer.Write( (int) 0 ); // version

			writer.Write( (Mobile) m_Master );
			writer.Write( (string) DungeonName );
			writer.Write( (int) m_Difficulty );
			writer.Write( (int) m_SpawnDensity );
			writer.Write( (TimeSpan) m_TimeLimit );
			writer.Write( (bool) m_Used );
		}

		public override void Deserialize( GenericReader reader )
		{
			base.Deserialize( reader );
			int version = reader.ReadInt();

			m_Master = reader.ReadMobile() as DungeonMaster;
			m_Definition = DungeonInstanceType.Instance.FindDefinition( reader.ReadString() );
			m_Difficulty = (Difficulty)reader.ReadInt();
			m_SpawnDensity = reader.ReadInt();
			m_TimeLimit = reader.ReadTimeSpan();
			m_Used = reader.ReadBool();

			// A SAVE TAKEN WHILE THE GATE WAS STILL OPENING WOULD OTHERWISE LEAVE IT OPENING FOREVER
			ItemID = OpenItemID;

			StartTimer();
		}
	}
}
