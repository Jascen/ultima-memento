using System.Collections.Generic;
using Server.ContextMenus;
using Server.Items;
using Server.Multis;

namespace Server.Remodeling
{
	/// <summary>
	/// A door, gate, ladder or trapdoor placed with the remodeling tools. Owners can lock it so only the
	/// house's friends, co-owners, owners and guild members can use it. Ladders and trapdoors move the user
	/// up or down a level instead of opening.
	/// Replaces LawnGate and ShantyDoor, whose saves load as this type.
	/// </summary>
	[TypeAlias( "Server.Items.LawnGate", "Server.Items.ShantyDoor")]
	public class RemodelingDoor : BaseDoor
	{
		#region Properties
		private Mobile m_Placer;
		[CommandProperty( AccessLevel.GameMaster )]
		public Mobile Placer
		{
			get { return m_Placer; }
			set { m_Placer = value; }
		}

		private int m_Price;
		[CommandProperty( AccessLevel.GameMaster )]
		public int Price
		{
			get { return m_Price; }
			set { m_Price = value; }
		}

		private string m_Title;
		public string Title
		{
			get { return m_Title; }
			set { m_Title = value; }
		}

		private BaseHouse m_House;
		[CommandProperty( AccessLevel.GameMaster )]
		public BaseHouse House
		{
			get { return m_House; }
			set { m_House = value; }
		}
		#endregion

		#region Constructors
		public RemodelingDoor( int itemID, Mobile placer, int price, string title, BaseHouse house, Point3D location, DoorFacing facing ) : base( itemID, itemID + 1, GetOpenedSound( itemID ), GetClosedSound( itemID ), BaseDoor.GetOffset( facing ) )
		{
			Placer = placer;
			Price = price;
			Title = title;

			Movable = false;
			MoveToWorld( location, placer.Map );

			if ( house == null )
				FindHouseOfPlacer();
			else
				House = house;

			Name = title;
			if ( itemID > 40000 ){ ItemID = itemID - Remodeling.GroundID( title ); }
		}

		public RemodelingDoor( Serial serial ) : base( serial )
		{
		}
		#endregion

		#region Overrides
		public override void Use( Mobile from )
		{
			if ( Locked && !HasAccess( from ) )
			{
				from.SendMessage( "That is locked!" );
				return;
			}

			if ( Name == "ladder" )
			{
				from.Location = new Point3D( X, Y, Z + 20 );
				from.SendSound( 0x24C );
			}
			else if ( Name == "trapdoor" )
			{
				if ( Map.CanSpawnMobile( X, Y, Z - 20 ) )
				{
					from.Location = new Point3D( X, Y, Z - 20 );
					from.SendSound( 234 );
				}
			}
			else if ( Locked )
			{
				Locked = false;
				from.SendMessage( "You unlock it and lock again." );
				base.Use( from );
				Locked = true;
			}
			else
			{
				base.Use( from );
			}
		}

		private bool HasAccess( Mobile from )
		{
			return from.AccessLevel >= AccessLevel.GameMaster || ( House != null && ( House.IsFriend( from ) || House.IsCoOwner( from ) || House.IsOwner( from ) || House.IsGuildMember( from ) ) );
		}

		public override void GetContextMenuEntries( Mobile from, List<ContextMenuEntry> list )
		{
			base.GetContextMenuEntries( from, list );
			if ( from.AccessLevel >= AccessLevel.GameMaster || ( House != null && ( House.IsCoOwner( from ) || House.IsOwner( from ) ) ) )
			{
				list.Add( new RemodelingSecurityEntry( from, this ) );
				list.Add( new RefundEntry( from, this ) );
			}
		}

		public override void Serialize( GenericWriter writer )
		{
			base.Serialize( writer );
			writer.Write( (int)0 ); // version

			if ( House == null || House.Deleted || !Remodeling.IsAllowed( this ) )
			{
				writer.Write( false );
				RemodelingSystem.AddOrphanedItem( this );
			}
			else
			{
				writer.Write( true );
				writer.Write( House );
			}

			writer.WriteMobile( Placer );
			writer.Write( Price );
			writer.Write( Title );
		}

		public override void Deserialize( GenericReader reader )
		{
			base.Deserialize( reader );
			int version = reader.ReadInt();

			if ( reader.ReadBool() )
				House = reader.ReadItem() as BaseHouse;

			Placer = reader.ReadMobile();
			Price = reader.ReadInt();
			Title = reader.ReadString();

			if ( House == null )
			{
				FindHouseOfPlacer();
				if ( House == null || !Remodeling.IsAllowed( this ) )
					Refund( Placer );
			}
		}
		#endregion

		#region Methods
		public void Refund( Mobile from )
		{
			if ( from == null )
			{
				Delete();
				return;
			}

			Gold toGive = new Gold( Price );
			if ( from.BankBox.TryDropItem( from, toGive, false ) )
			{
				Delete();
				from.SendLocalizedMessage( 1060397, toGive.Amount.ToString() ); // ~1_AMOUNT~ gold has been deposited into your bank box.
			}
			else
			{
				toGive.Delete();
				from.SendMessage( "Your bank box is full!" );
			}
		}

		public void FindHouseOfPlacer()
		{
			House = Remodeling.FindHouseOfPlacer( this, Placer, House );
		}
		#endregion

		#region Static
		private static bool IsWoodenDoor( int itemID )
		{
			return itemID == 1679 || itemID == 1680 || itemID == 1677 || itemID == 1678 || itemID == 1671 || itemID == 1672 || itemID == 1669 || itemID == 1670 ||
				itemID == 8183 || itemID == 8184 || itemID == 8181 || itemID == 8182 || itemID == 8175 || itemID == 8176 || itemID == 8173 ||
				itemID == 8174 || itemID == 1743 || itemID == 1744 || itemID == 1741 || itemID == 1742 || itemID == 1735 || itemID == 1736 ||
				itemID == 1663 || itemID == 1664 || itemID == 1661 || itemID == 1662 || itemID == 1655 || itemID == 1656 || itemID == 1653 ||
				itemID == 1654 || itemID == 1733 || itemID == 1734;
		}

		private static bool IsBarredDoor( int itemID )
		{
			return itemID == 1695 || itemID == 1696 || itemID == 1693 || itemID == 1694 || itemID == 1687 || itemID == 1688 || itemID == 1685 || itemID == 1686;
		}

		private static bool IsMetalDoor( int itemID )
		{
			return itemID == 25667 || itemID == 25668 || itemID == 705 || itemID == 708 || itemID == 1701 || itemID == 1702 || itemID == 1703 || itemID == 1704 || itemID == 1711 || itemID == 1712 || itemID == 1709 || itemID == 1710 ||
				itemID == 1765 || itemID == 1766 || itemID == 1767 || itemID == 1768 || itemID == 1775 || itemID == 1776 || itemID == 1773 || itemID == 1774 ||
				itemID == 1717 || itemID == 1718 || itemID == 1719 || itemID == 1720 || itemID == 1727 || itemID == 1728 || itemID == 1725 || itemID == 1726 ||
				itemID == 0x6D5 || itemID == 0x6D6 || itemID == 0x6D7 || itemID == 0x6D8 || itemID == 0x6DF || itemID == 0x6E0 || itemID == 0x6DD || itemID == 0x6DE;
		}

		private static bool IsIronGate( int itemID )
		{
			return ( itemID >= 2084 && itemID <= 2098 ) || ( itemID >= 2124 && itemID <= 2138 );
		}

		private static bool IsWoodenGate( int itemID )
		{
			return ( itemID >= 2105 && itemID <= 2119 ) || ( itemID >= 2150 && itemID <= 2162 );
		}

		public static int GetClosedSound( int itemID )
		{
			if ( IsIronGate( itemID ) || IsWoodenDoor( itemID ) ) return 243;
			if ( IsWoodenGate( itemID ) || IsBarredDoor( itemID ) ) return 242;
			if ( IsMetalDoor( itemID ) ) return 241;
			return 243;
		}

		public static int GetOpenedSound( int itemID )
		{
			if ( IsIronGate( itemID ) || IsWoodenDoor( itemID ) ) return 236;
			if ( IsWoodenGate( itemID ) || IsBarredDoor( itemID ) ) return 235;
			if ( IsMetalDoor( itemID ) ) return 234;
			return 236;
		}
		#endregion
	}
}
