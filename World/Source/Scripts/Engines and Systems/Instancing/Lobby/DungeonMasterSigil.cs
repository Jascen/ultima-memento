using System;
using Server;
using Server.Items;

namespace Server.Engines.Instancing
{
	// THE PEDESTAL BESIDE THE DUNGEON MASTER; A DEMONIC SIGIL LAID ON IT SHOWS AS THE ORB UNTIL HE HURLS IT AT THE DAIS TO OPEN THE WAY
	public class DungeonMasterSigil : BaseAddon
	{
		private const int PedestalHeight = 9;
		public const int OrbItemID = 0x1869;

		private DungeonMaster m_Master;
		private Item m_Orb;

		public DungeonMaster Master { get { return m_Master; } set { m_Master = value; } }

		public DungeonMasterSigil()
		{
			AddComponent( new DungeonMasterSigilPart( 0x1223, "a sigil pedestal" ), 0, 0, 0 );
		}

		public DungeonMasterSigil( Serial serial ) : base( serial )
		{
		}

		public Point3D OrbLocation { get { return new Point3D( X, Y, Z + PedestalHeight ); } }

		// THE PEDESTAL STANDS EMPTY; A PLACED SIGIL SITS ON IT AS ITS OWN ITEM UNTIL HE TAKES IT UP
		public void SetOrb( bool present )
		{
			if ( m_Orb != null )
			{
				m_Orb.Delete();
				m_Orb = null;
			}

			if ( !present || Map == null || Map == Map.Internal )
				return;

			m_Orb = new Item( OrbItemID );
			m_Orb.Name = "a demonic sigil";
			m_Orb.Hue = 0x21;
			m_Orb.Light = LightType.Circle225;
			m_Orb.Movable = false;
			m_Orb.MoveToWorld( OrbLocation, Map );
		}

		public override void OnAfterDelete()
		{
			base.OnAfterDelete();

			if ( m_Orb != null )
				m_Orb.Delete();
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

		public bool OnSigilDropped( AddonComponent c, Mobile from, Item dropped )
		{
			DemonicSigil sigil = dropped as DemonicSigil;

			if ( sigil == null )
				from.SendMessage( "Only a demonic sigil belongs on the pedestal." );
			else if ( !from.InRange( c.GetWorldLocation(), 3 ) )
				from.SendLocalizedMessage( 500446 ); // That is too far away.
			else if ( m_Master == null || m_Master.Deleted )
				from.SendMessage( "The pedestal is cold." );
			else
				return m_Master.PlaceSigil( from, sigil );

			return false;
		}

		public override void Serialize( GenericWriter writer )
		{
			base.Serialize( writer );
			writer.Write( (int) 1 ); // version

			writer.Write( (Mobile) m_Master );
			writer.Write( (Item) m_Orb );
		}

		public override void Deserialize( GenericReader reader )
		{
			base.Deserialize( reader );
			int version = reader.ReadInt();

			m_Master = reader.ReadMobile() as DungeonMaster;
			Item orb = reader.ReadItem();

			// A RESTART CUTS ANY OPENING SHORT, SO A SIGIL LEFT ON THE PEDESTAL GOES
			if ( orb != null )
				Timer.DelayCall( TimeSpan.Zero, delegate { orb.Delete(); } );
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
			list.Add( 1070722, "Target with a demonic sigil" );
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
