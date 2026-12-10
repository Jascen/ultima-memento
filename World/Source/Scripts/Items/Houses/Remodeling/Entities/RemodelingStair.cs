using System.Collections.Generic;
using Server.ContextMenus;
using Server.Multis;

namespace Server.Remodeling
{
	/// <summary>
	/// A stair placed with the remodeling tools. Owners double click it to turn it to the next facing.
	/// Replaces LawnStair and ShantyStair, whose saves load as this type.
	/// </summary>
	[TypeAlias( "Server.Items.LawnStair", "Server.Items.ShantyStair" )]
	public class RemodelingStair : RemodelingItem
	{
		private int m_DefaultID;
		public int DefaultID
		{
			get { return m_DefaultID; }
			set { m_DefaultID = value; }
		}

		[Constructable]
		public RemodelingStair( Mobile placer, int defaultID, Point3D loc, int price, string title, BaseHouse house ) : base( defaultID, placer, "Stairs", loc, price, "stairs", house )
		{
			DefaultID = defaultID;
			Name = title;
			if ( defaultID > 40000 ){ ItemID = defaultID - Remodeling.GroundID( title ); }
		}

		public RemodelingStair( Serial serial ) : base( serial )
		{
		}

		public override void Serialize( GenericWriter writer )
		{
			base.Serialize( writer );
			writer.Write( (int)0 ); // version

			writer.Write( (int)DefaultID );
		}

		public override void Deserialize( GenericReader reader )
		{
			base.Deserialize( reader );
			int version = reader.ReadInt();

			DefaultID = reader.ReadInt();
		}

		public override void GetContextMenuEntries( Mobile from, List<ContextMenuEntry> list )
		{
			base.GetContextMenuEntries( from, list );
			if ( CanTurn( from ) )
				list.Add( new RefundEntry( from, this ) );
		}

		public override void OnDoubleClick( Mobile from )
		{
			if ( !from.InRange( GetWorldLocation(), 10 ) )
			{
				from.SendMessage( "The item is too far away" );
				return;
			}

			if ( !CanTurn( from ) )
				return;

			var facings = RemodelingRegistry.GetStairIDs( DefaultID );
			if ( facings == null || facings.Length == 0 )
				return;

			var index = System.Array.IndexOf( facings, ItemID );
			ItemID = facings[( index + 1 ) % facings.Length];
		}

		private bool CanTurn( Mobile from )
		{
			return from.AccessLevel >= AccessLevel.GameMaster || ( House != null && ( House.IsCoOwner( from ) || House.IsOwner( from ) ) );
		}
	}
}
