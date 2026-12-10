namespace Server.Remodeling
{
	/// <summary>
	/// Opens the house remodeling gump, to place decorations inside the house or on its lawn.
	/// Replaces LawnTools and ShantyTools, whose saves load as this type.
	/// </summary>
	[TypeAlias( "Server.Items.LawnTools", "Server.Items.ShantyTools" )]
	public class RemodelingTools : Item
	{
		[Constructable]
		public RemodelingTools() : base( 0x63E8 )
		{
			Movable = true;
			Weight = 5.0;
			Name = "remodeling tools";
			ItemID = Utility.RandomList( 0x63E8, 0x63E9 );
		}

		public RemodelingTools( Serial serial ) : base( serial )
		{
		}

		/// <summary>
		/// Whether the server allows remodeling at all, inside or outside the house.
		/// </summary>
		public static bool IsEnabled()
		{
			return MySettings.S_LawnsAllowed || MySettings.S_ShantysAllowed;
		}

		public override void OnDoubleClick( Mobile from )
		{
			if ( !Server.Items.InteriorDecorator.InHouse( from ) )
			{
				from.SendLocalizedMessage( 502092 ); // You must be in your house to do this.
				return;
			}

			HouseRemodelingGump.Open( from );
			from.SendSound( 0x4A );
		}

		public override void Serialize( GenericWriter writer )
		{
			base.Serialize( writer );
			writer.Write( (int)1 ); // version
		}

		public override void Deserialize( GenericReader reader )
		{
			base.Deserialize( reader );
			int version = reader.ReadInt();

			if ( version < 1 )
			{
				reader.ReadString(); // Category, no longer used
				reader.ReadInt(); // Page, no longer used

				if ( ItemID == 0x63E6 || ItemID == 0x63E7 )
				{
					Name = "remodeling tools";
					ItemID = Utility.RandomList( 0x63E8, 0x63E9 );
				}
			}

			if ( !IsEnabled() )
				Delete();
		}
	}
}
