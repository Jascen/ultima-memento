using System;
using Server;
using Server.Items;

namespace Server.Engines.Instancing
{
	// THE GLOWING ORB BESIDE THE DUNGEON MASTER; DOUBLE-CLICK IT TO CHOOSE A TRIAL. HE HURLS THE ORB AT THE DAIS TO OPEN THE WAY
	public class DungeonMasterSigil : BaseAddon
	{
		private const int PedestalHeight = 9;
		public const int OrbItemID = 0x1869;

		private DungeonMaster m_Master;
		private AddonComponent m_Orb;
		private AddonComponent m_Glow;

		public DungeonMaster Master { get { return m_Master; } set { m_Master = value; } }

		public DungeonMasterSigil()
		{
			AddComponent( new DungeonMasterSigilPart( 0x1223, "a sigil pedestal" ), 0, 0, 0 );

			m_Orb = new DungeonMasterSigilPart( OrbItemID, "a sigil stone" );
			AddComponent( m_Orb, 0, 0, PedestalHeight );

			m_Glow = new AddonComponent( 0x1647 );
			m_Glow.Light = LightType.Circle225;
			AddComponent( m_Glow, 0, 0, PedestalHeight );
		}

		public DungeonMasterSigil( Serial serial ) : base( serial )
		{
		}

		public Point3D OrbLocation { get { return new Point3D( X, Y, Z + PedestalHeight ); } }

		public void SetOrb( bool present )
		{
			if ( m_Orb != null )
				m_Orb.Visible = present;

			if ( m_Glow != null )
				m_Glow.Visible = present;
		}

		public override void OnComponentUsed( AddonComponent c, Mobile from )
		{
			if ( !from.InRange( c.GetWorldLocation(), 3 ) )
				from.SendLocalizedMessage( 500446 ); // That is too far away.
			else if ( m_Master == null || m_Master.Deleted )
				from.SendMessage( "The sigil is dark." );
			else
				m_Master.UseSigil( from );
		}

		public override void Serialize( GenericWriter writer )
		{
			base.Serialize( writer );
			writer.Write( (int) 0 ); // version

			writer.Write( (Mobile) m_Master );
			writer.Write( (Item) m_Orb );
			writer.Write( (Item) m_Glow );
		}

		public override void Deserialize( GenericReader reader )
		{
			base.Deserialize( reader );
			int version = reader.ReadInt();

			m_Master = reader.ReadMobile() as DungeonMaster;
			m_Orb = reader.ReadItem() as AddonComponent;
			m_Glow = reader.ReadItem() as AddonComponent;
		}
	}

	public class DungeonMasterSigilPart : AddonComponent
	{
		public DungeonMasterSigilPart( int itemID, string name ) : base( itemID )
		{
			Name = name;
		}

		public DungeonMasterSigilPart( Serial serial ) : base( serial )
		{
		}

		public override void AddNameProperties( ObjectPropertyList list )
		{
			base.AddNameProperties( list );
			list.Add( 1070722, "Double-click to choose your trial" );
		}

		public override void Serialize( GenericWriter writer )
		{
			base.Serialize( writer );
			writer.Write( (int) 0 ); // version
		}

		public override void Deserialize( GenericReader reader )
		{
			base.Deserialize( reader );
			int version = reader.ReadInt();
		}
	}
}
