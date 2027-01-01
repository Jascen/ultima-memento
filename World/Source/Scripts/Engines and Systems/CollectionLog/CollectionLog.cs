using Server.Accounting;
using Server.Commands;
using Server.Collectibles;
using Server.Gumps;
using Server.Targeting;

namespace Server.Items
{
	public class CollectionLog : Item
	{
		private const int ScanRange = 2;

		public override string DefaultName { get { return "Collection Log"; } }

		[Constructable]
		public CollectionLog() : base( 0x2253 )
		{
			Weight = 1.0;
			LootType = LootType.Blessed;
			Hue = 0x47E;
		}

		public CollectionLog( Serial serial ) : base( serial )
		{
		}

		internal bool CanOpen( Mobile from )
		{
			return !Deleted && ( Parent == from || IsChildOf( from.Backpack ) );
		}

		public override void OnDoubleClick( Mobile from )
		{
			if ( from == null )
				return;

			if ( !CanOpen( from ) )
			{
				from.SendMessage( "The Collection Log must be in your backpack to open." );
				return;
			}

			if ( !( from.Account is Account ) )
			{
				from.SendMessage( "Your account could not be located." );
				return;
			}

			from.CloseGump( typeof( CollectionLogGump ) );
			from.SendGump( new CollectionLogGump( from, this, CollectionLogCatalog.Categories[0].ID ) );
		}

		public static void Initialize()
		{
			CommandSystem.Register( "Scan", AccessLevel.Player, OnScanCommand );
		}

		[Usage( "Scan" )]
		[Description( "Scan an item or the contents of a container, consuming one item for each new Collection Log find." )]
		private static void OnScanCommand( CommandEventArgs e )
		{
			BeginScanTarget( e.Mobile, e.Mobile.FindGump( typeof( CollectionLogGump ) ) as CollectionLogGump );
		}

		internal static void BeginScanTarget( Mobile from, CollectionLogGump gump )
		{
			from.SendMessage( "Select an item, container, or house decoration. Each new find permanently consumes the item or its whole installation." );
			from.BeginTarget<CollectionLogGump>( ScanRange, false, TargetFlags.None, OnScanTarget, gump );
		}

		private static void OnScanTarget( Mobile from, object target, CollectionLogGump gump )
		{
			from.SendMessage( RecordFind( from, target as Item ) );
			if ( gump != null )
				gump.RefreshAfterScan( from );
		}

		internal static string RecordFind( Mobile from, Item item )
		{
			if ( item == null || item.Deleted || !from.Alive || from.Map != item.Map ||
				!from.InRange( item.GetWorldLocation(), ScanRange ) || !from.InLOS( item ) || !from.CanSee( item ) )
				return "You cannot scan that target.";

			var account = from.Account as Account;
			if ( account == null )
				return "Your account could not be located.";

			var records = CollectionLogStorage.GetRecords( account );
			int before = records.Count;
			try
			{
				return new CollectionLogScan( from, records ).Scan( item );
			}
			finally
			{
				// Persist consumed items even if a later container item interrupts the scan.
				if ( records.Count != before )
					CollectionLogStorage.SaveRecords( account, records );
			}
		}

		public override void Serialize( GenericWriter writer )
		{
			base.Serialize( writer );
			writer.Write( (int) 0 );
		}

		public override void Deserialize( GenericReader reader )
		{
			base.Deserialize( reader );
			reader.ReadInt(); // version
		}
	}
}
