using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Server.Accounting;
using Server.Collectibles;
using Server.Items;
using Server.Network;
using Server.Utilities;

namespace Server.Gumps
{
	public class CollectionLogGump : Gump
	{
		public enum ItemFilter { All, Missing, Collected }

		private const int ScanButton = 1;
		private const int PreviousPage = 2;
		private const int NextPage = 3;
		private const int FilterButton = 10;
		private const int CategoryButton = 100;
		private const int GoldFrame = 2620;
		private const int SilverFrame = 0xF100;
		private const int MissingItemHue = 0x481;
		private const int CardButtonArt = 10800; // 109 x 29 pixels in gumpart.mul
		private const int CardButtonWidth = 109;
		private const int CategoryColumns = 4;
		private const int GridColumns = 12;
		private const int GridRows = 5;
		private const int CellSize = 72;

		private readonly CollectionLog m_Log;
		private readonly CollectionCategory m_Category;
		private readonly ItemFilter m_Filter;
		private readonly int m_Page;
		private readonly Dictionary<int, DateTime?> m_Collected;

		public CollectionLogGump( Mobile from, CollectionLog log, int categoryID, ItemFilter filter = ItemFilter.All, int page = 0 ) : base( 50, 50 )
		{
			m_Log = log;
			m_Category = CollectionLogCatalog.FindCategory( categoryID ) ?? CollectionLogCatalog.Categories[0];
			m_Filter = filter;
			m_Collected = CollectionLogStorage.GetRecords( from.Account as Account );

			var categories = CollectionLogCatalog.Categories;
			int filtersY = 52 + 34 * MasterDetailGumpUtilities.GetPageCount( categories.Count, CategoryColumns );
			int gridY = filtersY + 40;
			int footerY = gridY + GridRows * CellSize + 6;

			AddPage( 1 );
			AddBackground( 0, 0, 900, footerY + 40, GoldFrame );
			AddText( 18, 16, 160, "Collection Log", true );
			AddButton( 766, 14, 4005, 4006, ScanButton, GumpButtonType.Reply, 0 );
			AddText( 802, 16, 82, "Scan Item", false );

			int total = CollectionLogCatalog.TotalCount;
			int count = 0;
			for ( int i = 0; i < categories.Count; ++i )
			{
				var category = categories[i];
				int found = category.Entries.Count( e => m_Collected.ContainsKey( e.ItemID ) );
				count += found;
				int x = 18 + ( i % CategoryColumns ) * 216;
				int y = 46 + ( i / CategoryColumns ) * 34;
				bool selected = category == m_Category;
				AddCard( x, y, 212, category.Name, CategoryButton + category.ID, selected, Percent( found, category.Entries.Count ) + "%" );
			}

			AddText( 180, 16, 400, string.Format( "{0} / {1} collected ({2}%)", count, total, Percent( count, total ) ), false );
			AddText( 18, filtersY + 5, 260, m_Category.Name, true );
			foreach ( ItemFilter option in Enum.GetValues( typeof( ItemFilter ) ) )
				AddCard( 548 + (int) option * 112, filtersY, CardButtonWidth, option.ToString(), FilterButton + (int) option, option == filter, null );

			var entries = m_Category.Entries.Where( MatchesFilter ).ToList();
			var starts = MasterDetailGumpUtilities.GetShelfPageStarts( entries, GridColumns, GridRows, GetSpan );
			m_Page = Math.Max( 0, Math.Min( page, starts.Count - 1 ) );
			MasterDetailGumpUtilities.AddShelfGrid( entries, starts, m_Page, 18, gridY, GridColumns, GridRows, CellSize, CellSize, GetSpan, DrawCell );
			if ( entries.Count == 0 )
				AddText( 24, gridY + 8, 500, "No items match this filter.", false );
			AddText( 18, footerY, 200, entries.Count + ( entries.Count == 1 ? " item" : " items" ), false );
			if ( starts.Count > 1 )
			{
				if ( m_Page > 0 )
					AddButton( 708, footerY, 4014, 4015, PreviousPage, GumpButtonType.Reply, 0 );
				AddText( 752, footerY, 88, string.Format( "{0} / {1}", m_Page + 1, starts.Count ), false );
				if ( m_Page + 1 < starts.Count )
					AddButton( 848, footerY, 4005, 4006, NextPage, GumpButtonType.Reply, 0 );
			}
		}

		private static int Percent( int count, int total )
		{
			return total == 0 ? 0 : 100 * count / total;
		}

		private bool MatchesFilter( CollectionEntry entry )
		{
			return m_Filter == ItemFilter.All || m_Collected.ContainsKey( entry.ItemID ) == ( m_Filter == ItemFilter.Collected );
		}

		private void AddText( int x, int y, int width, string text, bool selected )
		{
			TextDefinition.AddHtmlText( this, x, y, width, 22, text, selected ? HtmlColors.WHITE : HtmlColors.LIGHT_GREEN );
		}

		private void AddCard( int x, int y, int width, string name, int button, bool selected, string percent )
		{
			// ClassicUO uses the bounds of standard reply buttons. Cover their art
			// with the card face and keep the full-card hitbox for TazUO.
			if ( !selected )
			{
				AddButton( x, y, CardButtonArt, CardButtonArt, button, GumpButtonType.Reply, 0 );
				if ( width > CardButtonWidth )
					AddButton( x + width - CardButtonWidth, y, CardButtonArt, CardButtonArt, button, GumpButtonType.Reply, 0 );
			}
			GumpUtilities.AddClickableCard( this, x, y, width, 29, GoldFrame, button, selected );
			AddImage( x + 6, y + 8, selected ? 2448 : 2447 );
			AddText( x + 24, y + 5, width - 24 - ( percent == null ? 0 : 45 ), name, selected );
			if ( percent != null )
				AddText( x + width - 45, y + 5, 44, percent, selected );
		}

		private static GridSpan GetSpan( CollectionEntry entry )
		{
			var bounds = entry.PreviewBounds;
			return MasterDetailGumpUtilities.GetSpan( bounds.Width, bounds.Height, CellSize, CellSize, 8 );
		}

		private void DrawCell( CollectionEntry entry, int x, int y, int width, int height )
		{
			DateTime? date;
			bool found = m_Collected.TryGetValue( entry.ItemID, out date );
			string tooltip;
			if ( date.HasValue )
				tooltip = entry.Name + " (recorded " + date.Value.ToString( CollectionLogStorage.DateFormat, CultureInfo.InvariantCulture ) + " UTC)";
			else
				tooltip = entry.Name + ( found ? " (collected, date unknown)" : " (missing)" );

			width -= 4;
			height -= 4;
			AddBackground( x, y, width, height, found ? GoldFrame : SilverFrame );
			AddTooltip( tooltip );

			int hue = found ? 0 : MissingItemHue;
			if ( entry.DisplayTiles.Length == 1 )
			{
				GumpUtilities.AddCenteredItemToGump( this, entry.DisplayTiles[0].ItemID, x, y, width, height, hue );
				AddTooltip( tooltip );
			}
			else
			{
				// Multipart art must be centered as a unit.
				var bounds = entry.PreviewBounds;
				int left = x + width / 2 - bounds.X - bounds.Width / 2;
				int top = y + height / 2 - bounds.Y - bounds.Height / 2;
				foreach ( var tile in entry.DisplayTiles )
				{
					AddItem( left + tile.PixelX, top + tile.PixelY, tile.ItemID, hue );
					AddTooltip( tooltip );
				}
			}

			if ( !found )
			{
				// Isolate checkertrans on page zero so ClassicUO keeps the frame opaque.
				AddPage( 0 );
				AddAlphaRegion( x + 3, y + 3, width - 6, height - 6 );
				AddPage( 1 );
			}
		}

		internal void RefreshAfterScan( Mobile from )
		{
			if ( !m_Log.CanOpen( from ) )
				return;

			from.CloseGump( typeof( CollectionLogGump ) );
			from.SendGump( new CollectionLogGump( from, m_Log, m_Category.ID, m_Filter, m_Page ) );
		}

		public override void OnResponse( NetState sender, RelayInfo info )
		{
			if ( sender == null || sender.Mobile == null || info == null || m_Log == null || !m_Log.CanOpen( sender.Mobile ) )
				return;

			var from = sender.Mobile;
			int id = info.ButtonID;
			if ( id == ScanButton )
				CollectionLog.BeginScanTarget( from, this );
			else if ( id == PreviousPage || id == NextPage )
				from.SendGump( new CollectionLogGump( from, m_Log, m_Category.ID, m_Filter, m_Page + ( id == NextPage ? 1 : -1 ) ) );
			else if ( id >= CategoryButton && CollectionLogCatalog.FindCategory( id - CategoryButton ) != null )
				from.SendGump( new CollectionLogGump( from, m_Log, id - CategoryButton, m_Filter ) );
			else if ( id >= FilterButton && id <= FilterButton + (int) ItemFilter.Collected )
				from.SendGump( new CollectionLogGump( from, m_Log, m_Category.ID, (ItemFilter)( id - FilterButton ) ) );
		}
	}
}
