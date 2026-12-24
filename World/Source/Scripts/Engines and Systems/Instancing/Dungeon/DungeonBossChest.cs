using System;
using Server.Items;
using Server.Mobiles;

namespace Server.Engines.Instancing
{
	// A DUNGEON BOSS'S HOARD: UNLOCKED, UNTRAPPED
	public class DungeonBossChest : LockableContainer
	{
		private bool m_Opened;
		private TimeSpan m_TimeLimit;
		private Difficulty m_Difficulty;
		private int m_SpawnDensity;
		private Complexity m_Complexity;

		[CommandProperty( AccessLevel.GameMaster )]
		public bool Filled { get { return m_Opened; } set { m_Opened = value; InvalidateProperties(); } }

		[CommandProperty( AccessLevel.GameMaster )]
		public TimeSpan TimeLimit { get { return m_TimeLimit; } set { m_TimeLimit = value; } }

		[CommandProperty( AccessLevel.GameMaster )]
		public Difficulty DungeonDifficulty { get { return m_Difficulty; } set { m_Difficulty = value; } }

		[CommandProperty( AccessLevel.GameMaster )]
		public int SpawnDensity { get { return m_SpawnDensity; } set { m_SpawnDensity = DungeonInstanceType.ClampSpawnDensity( value ); } }

		[CommandProperty( AccessLevel.GameMaster )]
		public Complexity Complexity { get { return m_Complexity; } set { m_Complexity = value; } }

		// ONCE OPENED AND EMPTIED THERE IS NOTHING LEFT TO CLAIM
		public bool HasTreasure { get { return !m_Opened || Items.Count > 0; } }

		[Constructable]
		public DungeonBossChest() : this( TimeSpan.FromMinutes(30), Difficulty.Easy, DungeonInstanceType.MinSpawnDensity, Complexity.Simple )
		{
		}

		[Constructable]
		public DungeonBossChest( TimeSpan timeLimit, Difficulty difficulty, int density, Complexity complexity ) : base( 0x281F )
		{
			m_TimeLimit = timeLimit;
			m_Difficulty = difficulty;
			m_SpawnDensity = DungeonInstanceType.ClampSpawnDensity( density );
			m_Complexity = complexity;

			Name = "treasure chest";
			Movable = false;
			Weight = 5.0;
			ItemID = Utility.RandomList( 0x281F, 0x2820, 0x4FE6, 0x4FE7 );
			GumpID = 0x975;
			Resource = CraftResource.Iron;
		}

		public void SetOwner( Mobile boss )
		{
			if ( boss == null )
				return;

			string owner = boss.Name;
			if ( !String.IsNullOrEmpty( boss.Title ) )
				owner = boss.Name + " " + boss.Title;

			Name = "treasure chest of " + owner;
			Hue = boss.Hue;
		}

		public override void Open( Mobile from )
		{
			if ( false == from is PlayerMobile ) return;

			if ( !m_Opened )
			{
				m_Opened = true;
				DungeonRewards.AddMagicItems( this, (PlayerMobile)from, TimeLimit, DungeonDifficulty, SpawnDensity, Complexity );
				InvalidateProperties();
			}

			from.SendSound( 0x48, GetWorldLocation() );
			base.Open( from );
		}

		public override bool DisplaysContent { get { return m_Opened; } }

		// IT CANNOT BE MOVED, WHICH WOULD OTHERWISE MAKE IT SCENERY NO PLAYER CAN TAKE ANYTHING FROM
		public override bool IsDecoContainer { get { return false; } }

		public override void AddNameProperties( ObjectPropertyList list )
		{
			base.AddNameProperties( list );

			if ( !m_Opened )
				list.Add( "Filled with treasure" );
		}

		public DungeonBossChest( Serial serial ) : base( serial )
		{
		}

		public override void Serialize( GenericWriter writer )
		{
			base.Serialize( writer );
			writer.Write( (int) 0 ); // version
			writer.Write( (bool) m_Opened );
			writer.Write( (TimeSpan) m_TimeLimit );
			writer.Write( (int) m_Difficulty );
			writer.Write( (int) m_SpawnDensity );
			writer.Write( (int) m_Complexity );
		}

		public override void Deserialize( GenericReader reader )
		{
			base.Deserialize( reader );
			int version = reader.ReadInt();
			m_Opened = reader.ReadBool();
			m_TimeLimit = reader.ReadTimeSpan();
			m_Difficulty = (Difficulty) reader.ReadInt();
			m_SpawnDensity = reader.ReadInt();
			m_Complexity = (Complexity) reader.ReadInt();
		}
	}
}
