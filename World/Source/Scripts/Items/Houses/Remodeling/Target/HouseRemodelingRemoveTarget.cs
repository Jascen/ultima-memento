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
			LawnItem lawn = targeted as LawnItem;
			ShantyItem shanty = targeted as ShantyItem;
			BaseHouse house = lawn != null ? lawn.House : shanty != null ? shanty.House : null;

			if ( lawn == null && shanty == null )
				from.SendMessage( "You cannot refund that item." );
			else if ( house != m_House )
				from.SendMessage( "That item does not belong to this house." );
			else if ( lawn != null )
				lawn.Refund( from );
			else
				shanty.Refund( from );

			from.SendMessage( "Please target the item to remove." );
			from.Target = new HouseRemodelingRemoveTarget( m_House );
		}
	}
}
