using Server.Multis;
using Server.Targeting;

namespace Server.Remodeling
{
	/// <summary>
	/// Refunds one placed decoration, inside or outside, and stays armed for the next.
	/// </summary>
	public class HouseRemodelingRemoveTarget : Target
	{
		private readonly BaseHouse m_House;

		public HouseRemodelingRemoveTarget( BaseHouse house ) : base( -1, true, TargetFlags.None )
		{
			m_House = house;
			CheckLOS = false;
		}

		protected override void OnTarget( Mobile from, object targeted )
		{
			var piece = targeted as RemodelingPiece;
			var item = piece != null ? piece.ParentItem : null;
			var door = targeted as RemodelingDoor;
			var house = item != null ? item.House : door != null ? door.House : null;

			if ( item == null && door == null )
				from.SendMessage( "You cannot refund that item." );
			else if ( house != m_House )
				from.SendMessage( "That item does not belong to this house." );
			else if ( item != null )
				item.Refund( from );
			else
				door.Refund( from );

			from.SendMessage( "Please target the item to remove." );
			from.Target = new HouseRemodelingRemoveTarget( m_House );
		}
	}
}
