using System;
using Server;

namespace Server.Engines.Instancing
{
	// STAFF PICK THE DUNGEON, DIFFICULTY AND SPAWN DENSITY; EVERYONE WHO USES THE GATE SHARES ITS INSTANCE
	public class DungeonInstanceGate : InstancePortal
	{
		private DungeonInstanceType.DungeonInstanceDefinition m_Definition;
		private Difficulty m_Difficulty = Difficulty.Normal;
		private int m_SpawnDensity = DungeonInstanceType.DefaultSpawnDensity;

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
		public new Difficulty Difficulty
		{
			get { return m_Difficulty; }
			set { m_Difficulty = DungeonInstanceType.ClampDifficulty( value ); InvalidateProperties(); }
		}

		[CommandProperty( AccessLevel.GameMaster )]
		public int SpawnDensity
		{
			get { return m_SpawnDensity; }
			set { m_SpawnDensity = DungeonInstanceType.ClampSpawnDensity( value ); InvalidateProperties(); }
		}

		[CommandProperty( AccessLevel.GameMaster )]
		public string InstanceStatus { get { return DungeonInstanceType.Instance.GetInstanceStatus( Serial ); } }

		[Constructable]
		public DungeonInstanceGate() : base( 0xF6C )
		{
			Name = "a dungeon instance gate";
			Hue = 0x455;
			Light = LightType.Circle300;
			DungeonName = "0";
		}

		public DungeonInstanceGate( Serial serial ) : base( serial )
		{
		}

		protected override bool Use( Mobile from )
		{
			return DungeonInstanceType.Instance.SendToConfiguredInstance( from, Serial, m_Definition, m_Difficulty, m_SpawnDensity, Map, GetWorldLocation(), TimeSpan.Zero );
		}

		public override void AddNameProperties( ObjectPropertyList list )
		{
			base.AddNameProperties( list );

			list.Add( 1070722, "Dungeon: " + ( m_Definition != null ? m_Definition.DisplayName : "unresolved" ) );
			if ( m_Definition != null )
			{
				list.Add( 1070722, "Difficulty: " + m_Difficulty );
				DungeonComplexity complexity = DungeonComplexity.Find( m_Definition );
				list.Add( 1070722, "Complexity: " + ( complexity != null ? complexity.Complexity.ToString() : "unknown" ) );
				list.Add( 1070722, "Density: " + DungeonMaster.GetDensityLabel( m_SpawnDensity ) );
				list.Add( 1070722, "Instance: " + InstanceStatus );
			}
		}

		public override void OnAfterDelete()
		{
			DungeonInstanceType.Instance.CleanupInstance( Serial );
			base.OnAfterDelete();
		}

		public override void Serialize( GenericWriter writer )
		{
			base.Serialize( writer );
			writer.Write( (int) 1 ); // version

			writer.Write( (string) DungeonName );
			writer.Write( (int) m_Difficulty );
			writer.Write( (int) m_SpawnDensity );
		}

		public override void Deserialize( GenericReader reader )
		{
			base.Deserialize( reader );
			int version = reader.ReadInt();

			m_Definition = DungeonInstanceType.Instance.FindDefinition( reader.ReadString() );
			m_Difficulty = DungeonInstanceType.ClampDifficulty( (Difficulty)reader.ReadInt() );
			m_SpawnDensity = DungeonInstanceType.ClampSpawnDensity( reader.ReadInt() );
		}
	}
}
