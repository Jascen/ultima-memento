using Server.Items;
using Server.Mobiles;
using Server.Multis;
using Server.Regions;
using Server.Targeting;

namespace Server.Remodeling
{
	/// <summary>
	/// Places the selected entry: inside the house as a remodeling item, or outside it as a lawn item.
	/// Stays armed after a placement so another can be placed.
	/// </summary>
	public class HouseRemodelingTarget : Target
	{
		private readonly RemodelingGumpEntry m_Entry;

		public HouseRemodelingTarget( RemodelingGumpEntry entry ) : base( -1, true, TargetFlags.None )
		{
			m_Entry = entry;
			CheckLOS = false;
		}

		protected override void OnTarget( Mobile from, object targeted )
		{
			IPoint3D t = targeted as IPoint3D;
			if ( t == null || from.Map == null )
				return;

			Point3D loc = new Point3D( t );
			if ( t is StaticTarget )
			{
				loc.Z -= TileData.ItemTable[((StaticTarget)t).ItemID & 0x3FFF].CalcHeight;
			}
			else if ( targeted is Item )
			{
				Item item = (Item)targeted;
				loc.Z = item.ItemData.Foliage ? item.Z : item.Z + item.ItemData.Height;
			}

			HouseRegion houseRegion = Region.Find( loc, from.Map ) as HouseRegion;
			bool inside = houseRegion != null;
			BaseHouse house = inside ? ValidateInside( from, houseRegion ) : ValidateOutside( from, loc );

			if ( house != null && Pay( from ) )
			{
				if ( inside )
					Remodeling.EndPlacement( m_Entry.ItemID, from, m_Entry.Price, m_Entry.Title, house, loc );
				else
					Remodeling.EndPut( m_Entry.ItemID, from, m_Entry.Price, m_Entry.Title, house, loc );

				RemodelingHistory.Record( from, m_Entry );

				from.Target = new HouseRemodelingTarget( m_Entry );
				from.PlaySound( Utility.RandomList( 0x13E, 0x23D, 0x125, 0x126, 0x55, 0x541 ) );
			}

			HouseRemodelingGump.Open( from );
		}

		/// <summary>
		/// The house to place in, or null with a message saying why not.
		/// </summary>
		private static BaseHouse ValidateInside( Mobile from, HouseRegion targetRegion )
		{
			BaseHouse house = BaseHouse.FindHouseAt( from.Location, from.Map, 1 );
			if ( house == null || !house.IsOwner( from ) )
			{
				from.SendMessage( "You must be standing in your house to place this!" );
				return null;
			}

			if ( targetRegion.House != house )
			{
				from.SendMessage( "You can only place this within your own house!" );
				return null;
			}

			return house;
		}

		/// <summary>
		/// The house whose lawn this is, or null with a message saying why not.
		/// </summary>
		private static BaseHouse ValidateOutside( Mobile from, Point3D loc )
		{
			BaseHouse house = BaseHouse.FindHouseAt( from.Location, from.Map, 20 );
			if ( house == null || !house.IsOwner( from ) )
			{
				from.SendMessage( "You must be standing in your house to place this!" );
				return null;
			}

			Region reg = Region.Find( loc, from.Map );
			bool regionAllowed = reg.IsDefault || string.IsNullOrEmpty( reg.Name ) || reg.AllowHousing( from, loc );

			bool inReach = loc.Y <= from.Location.Y + Remodeling.Front && loc.Y >= from.Location.Y - Remodeling.Back
				&& loc.X <= from.Location.X + Remodeling.Right && loc.X >= from.Location.X - Remodeling.Left;

			if ( !inReach || !regionAllowed )
			{
				from.SendMessage( "You will have to get closer and place within your land!" );
				return null;
			}

			return house;
		}

		/// <summary>
		/// Takes the price from the backpack, or else the bank.
		/// </summary>
		private bool Pay( Mobile from )
		{
			Container pack = from.Backpack;
			if ( ( pack != null && pack.ConsumeTotal( typeof( Gold ), m_Entry.Price ) ) || Banker.Withdraw( from, m_Entry.Price ) )
				return true;

			from.SendMessage( "You do not have enough gold for that" );
			return false;
		}
	}
}
