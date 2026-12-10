using System.Collections.Generic;
using Server.Gumps;
using Server.Items;
using Server.Mobiles;
using Server.Multis;

namespace Server.Remodeling
{
	/// <summary>
	/// One extra tile of a multi-tile decoration, at an offset from its anchor.
	/// </summary>
	public class RemodelingMultiInfo
	{
		public readonly int ItemID;
		public readonly Point3D Offset;

		public RemodelingMultiInfo( int itemID, Point3D offset )
		{
			ItemID = itemID;
			Offset = offset;
		}
	}

	/// <summary>
	/// A decoration placed with the remodeling tools, inside or outside the house. It owns the extra tiles
	/// of a multi-tile decoration, and refunds its price when removed.
	/// Replaces LawnItem and ShantyItem, whose saves load as this type.
	/// </summary>
	[TypeAlias( "Server.Items.LawnItem", "Server.Items.ShantyItem" )]
	public class RemodelingItem : RemodelingPiece
	{
		#region Properties
		private Mobile m_Placer;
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
		[CommandProperty( AccessLevel.GameMaster )]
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

		private int m_EntryID;
		/// <summary>
		/// The ItemID of the registry entry this was placed from, which its own ItemID can differ from, or 0
		/// for decorations placed before it was recorded.
		/// </summary>
		[CommandProperty( AccessLevel.GameMaster )]
		public int EntryID
		{
			get { return m_EntryID; }
			set { m_EntryID = value; }
		}

		private List<RemodelingPiece> m_Pieces;
		public List<RemodelingPiece> Pieces
		{
			get
			{
				if ( m_Pieces == null )
					m_Pieces = new List<RemodelingPiece>();

				return m_Pieces;
			}
			set { m_Pieces = value; }
		}
		#endregion

		#region Constructors
		public RemodelingItem( int itemID, Mobile from, string itemName, Point3D location, int price, string title, BaseHouse house ) : base( itemID, itemName )
		{
			Price = price;
			Title = title;
			Placer = from;

			Movable = false;
			HasMoved = true;
			MoveToWorld( location, from.Map );

			if ( house == null )
				FindHouseOfPlacer();
			else
				House = house;

			Pieces = new List<RemodelingPiece>();
			ParentItem = this;
			Pieces.Add( this );
			Remodeling.SetID( itemID, this, title );

			var infos = RemodelingRegistry.GetMultiPieces( ItemID, title );
			if ( infos != null )
			{
				foreach ( var info in infos )
				{
					var piece = new RemodelingPiece( info.ItemID, title, this );
					piece.HasMoved = true;
					piece.MoveToWorld( new Point3D( Location.X + info.Offset.X, Location.Y + info.Offset.Y, Location.Z + info.Offset.Z ), from.Map );
					Pieces.Add( piece );
				}
			}

			for ( int i = 0; i < Pieces.Count; i++ )
				Pieces[i].HasMoved = false;

			Name = title;
			Hue = Remodeling.ItemColor( Name, ItemID );
		}

		public RemodelingItem( Serial serial ) : base( serial )
		{
		}
		#endregion

		#region Overrides
		public override void OnAfterDelete()
		{
			for ( int i = 0; i < Pieces.Count; ++i )
			{
				RemodelingSystem.RemoveVisitors( Pieces[i] );
				Pieces[i].Delete();
			}
		}

		public override void OnDoubleClick( Mobile from )
		{
			PlayerMobile player = from as PlayerMobile;
			if ( player == null || !player.Preferences.DoubleClickRemoveDecorations )
			{
				base.OnDoubleClick( from );
				return;
			}

			if ( !CanRemove( from ) )
				return;

			player.SendGump( ItemConfirmationGump.Create( player, this, Remodeling.DisplayID( ItemID ), false, "Remove Decoration",
				string.Format( "Remove {0}? {1} gold will be refunded to your bank box.", Title, Price ),
				() => {
					if ( !Deleted && CanRemove( from ) )
						Refund( from );
				}
			) );
		}

		private bool CanRemove( Mobile from )
		{
			return House != null && ( House.IsCoOwner( from ) || House.IsOwner( from ) || from.AccessLevel >= AccessLevel.GameMaster );
		}

		public override void Serialize( GenericWriter writer )
		{
			base.Serialize( writer );
			writer.Write( (int)2 ); // version

			// Version 2
			writer.Write( EntryID );

			// Version 1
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

			// Version 0
			writer.WriteMobile( Placer );
			writer.Write( Price );
			writer.Write( Title );
			writer.WriteItemList( Pieces );
		}

		public override void Deserialize( GenericReader reader )
		{
			base.Deserialize( reader );
			int version = reader.ReadInt();

			switch ( version )
			{
				case 2:
					{
						EntryID = reader.ReadInt();
						goto case 1;
					}
				case 1:
					{
						if ( reader.ReadBool() )
							House = reader.ReadItem() as BaseHouse;

						goto case 0;
					}
				case 0:
					{
						Placer = reader.ReadMobile();
						Price = reader.ReadInt();
						Title = reader.ReadString();

						Pieces = new List<RemodelingPiece>();
						foreach ( RemodelingPiece item in reader.ReadItemList() )
							Pieces.Add( item );

						break;
					}
			}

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
				RemodelingSystem.RemoveVisitors( this );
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
	}

	/// <summary>
	/// One tile of a placed decoration. Moving or deleting any tile moves or deletes the whole decoration.
	/// Replaces LawnPiece and ShantyPiece, whose saves load as this type.
	/// </summary>
	[TypeAlias( "Server.Items.LawnPiece", "Server.Items.ShantyPiece" )]
	public class RemodelingPiece : Item
	{
		private RemodelingItem m_ParentItem;
		public RemodelingItem ParentItem
		{
			get { return m_ParentItem; }
			set { m_ParentItem = value; }
		}

		private bool m_HasMoved;
		public bool HasMoved
		{
			get { return m_HasMoved; }
			set { m_HasMoved = value; }
		}

		public RemodelingPiece( int itemID, string name ) : this( itemID, name, null )
		{
		}

		public RemodelingPiece( int itemID, string name, RemodelingItem multiParent ) : base( itemID )
		{
			Movable = false;
			Name = name;
			if ( itemID > 40000 ){ itemID = itemID - Remodeling.GroundID( name ); }
			ItemID = itemID;

			if ( multiParent != null )
				ParentItem = multiParent;

			if ( ItemID == 0x373A || ItemID == 0x3039 || ItemID == 0x374A || ItemID == 0x375A || ItemID == 0x376A || ItemID == 0x5469 || ItemID == 0x54E1 || ItemID == 0x17F3 ){ Light = LightType.Circle225; }
			else if ( ItemID == 6864 ){ Light = LightType.Circle300; }
		}

		public RemodelingPiece( Serial serial ) : base( serial )
		{
		}

		public override void OnAfterDelete()
		{
			if ( ParentItem != null )
				ParentItem.OnAfterDelete();
			else
				base.OnAfterDelete();
		}

		public override void OnDoubleClick( Mobile from )
		{
			if ( ParentItem != null && ParentItem != this )
				ParentItem.OnDoubleClick( from );
			else
				base.OnDoubleClick( from );
		}

		public override void OnLocationChange( Point3D oldLocation )
		{
			if ( HasMoved )
			{
				base.OnLocationChange( oldLocation );
				return;
			}

			int xOff = Location.X - oldLocation.X;
			int yOff = Location.Y - oldLocation.Y;
			int zOff = Location.Z - oldLocation.Z;

			if ( ParentItem == null || ParentItem.Pieces == null )
				return;

			HasMoved = true;

			var pieces = ParentItem.Pieces;
			for ( int i = 0; i < pieces.Count; i++ )
			{
				if ( !pieces[i].HasMoved )
				{
					pieces[i].HasMoved = true;
					pieces[i].MoveToWorld( new Point3D( pieces[i].Location.X + xOff, pieces[i].Location.Y + yOff, pieces[i].Location.Z + zOff ), Map );
				}
			}

			for ( int i = 0; i < pieces.Count; i++ )
				pieces[i].HasMoved = false;
		}

		public override void Serialize( GenericWriter writer )
		{
			base.Serialize( writer );
			writer.Write( (int)0 ); // version
			writer.Write( ParentItem );
		}

		public override void Deserialize( GenericReader reader )
		{
			base.Deserialize( reader );
			int version = reader.ReadInt();
			switch ( version )
			{
				case 0:
					{
						ParentItem = reader.ReadItem() as RemodelingItem;
						break;
					}
			}
		}
	}
}
