using System;
using System.Collections.Generic;
using Server.Gumps;
using Server.Gumps.Elements;
using Server.Network;
using Server.Utilities;

namespace Server.Items
{
	/// <summary>
	/// The graphics an item can take, from the relic categories it belongs in. Click one to preview it
	/// on a paperdoll, then Apply to change the item.
	/// </summary>
	public class TransmogrificationGump : Gump
	{
		private const int TEXT_COLOR = HtmlColors.PALE_GOLD;
		private const int SELECTED_COLOR = HtmlColors.WHITE;
		private const int CARD_BACKGROUND = 2620;
		private const int RADIO_OFF = 2447;
		private const int RADIO_ON = 2448; // Green

		private const int GRID_X = 20;
		private const int GRID_Y = 65;
		private const int GRID_COLUMNS = 5;
		private const int GRID_ROWS = 5;
		private const int CELL_WIDTH = 80;
		private const int CELL_HEIGHT = 70;
		private const int CARD_GAP = 3;
		private const int GRAPHIC_PADDING = 6;
		private const int FOOTER_Y = 425;

		// Paperdoll preview, right of the grid
		private const int CONTENT_RIGHT = 692; // Inside the background's border
		private const int GRID_RIGHT = GRID_X + (GRID_COLUMNS * CELL_WIDTH) - CARD_GAP; // Right edge of the last card
		private const int PREVIEW_X = GRID_RIGHT + CARD_GAP; // Same gap as between cards
		private const int PREVIEW_WIDTH = CONTENT_RIGHT - PREVIEW_X; // Fills the space right of the grid

		// Footer right: the Apply button lines up with the preview's right edge, its text just before it
		private const int APPLY_BUTTON_WIDTH = 30;
		private const int APPLY_BUTTON_X = CONTENT_RIGHT - APPLY_BUTTON_WIDTH;
		private const int FOOTER_TEXT_X = 330;
		private const int PREVIEW_Y = GRID_Y;
		private const int PREVIEW_HEIGHT = GRID_ROWS * CELL_HEIGHT - CARD_GAP;

		private const int BUTTON_APPLY = 1;
		private const int BUTTON_PREV_PAGE = 2;
		private const int BUTTON_NEXT_PAGE = 3;
		private const int BUTTON_REVERT = 4;
		private const int BUTTON_RELIC_BASE = 1000; // + RelicEntry.Id

		private readonly TransmogrificationKit m_Kit;
		private readonly Item m_Item;
		private readonly RelicEntry m_Selected; // null when nothing is selected
		private readonly int m_Page;
		private readonly List<RelicEntry> m_Looks;
		private readonly List<int> m_PageStarts;

		public TransmogrificationGump( Mobile from, TransmogrificationKit kit, Item item ) : this( from, kit, item, null, 0 )
		{
		}

		public TransmogrificationGump( Mobile from, TransmogrificationKit kit, Item item, RelicEntry selected, int page ) : base( 50, 50 )
		{
			m_Kit = kit;
			m_Item = item;
			m_Selected = selected;
			m_Looks = TransmogrificationKit.GetLooks( item );
			m_PageStarts = MasterDetailGumpUtilities.GetShelfPageStarts( m_Looks, GRID_COLUMNS, GRID_ROWS, GetSpan );
			m_Page = Math.Min( page, m_PageStarts.Count - 1 );

			Closable = true;
			Disposable = true;
			Dragable = true;
			Resizable = false;

			AddPage( 0 );
			AddImage( 0, 0, 7055, Server.Misc.PlayerSettings.GetGumpHue( from ) );

			string name = string.IsNullOrEmpty( item.Name ) ? "ITEM" : item.Name.ToUpper();
			TextDefinition.AddHtmlText( this, 61, 12, 579, 20, "<CENTER>TRANSMOGRIFY - " + name + "</CENTER>", TEXT_COLOR );
			TextDefinition.AddHtmlText( this, GRID_X, 40, GRID_COLUMNS * CELL_WIDTH, 20, GetCategoryText( item ), TEXT_COLOR );

			MasterDetailGumpUtilities.AddShelfGrid( m_Looks, m_PageStarts, m_Page, GRID_X, GRID_Y, GRID_COLUMNS, GRID_ROWS, CELL_WIDTH, CELL_HEIGHT, GetSpan, AddLookCard );
			// Revert, or else the prompt to choose, sits bottom left, with the pager after it
			int pagerX = GRID_X;
			if ( item.IsTransmogrified )
			{
				AddButton( GRID_X, FOOTER_Y, 4005, 4007, BUTTON_REVERT, GumpButtonType.Reply, 0 );
				TextDefinition.AddHtmlText( this, GRID_X + 35, FOOTER_Y + 2, 115, 20, "Revert to original", TEXT_COLOR );
				pagerX = GRID_X + 155;
			}
			else if ( m_Selected == null )
			{
				TextDefinition.AddHtmlText( this, GRID_X, FOOTER_Y + 2, 150, 20, "Select an appearance.", TEXT_COLOR );
				pagerX = GRID_X + 155;
			}

			GumpUtilities.AddPager( this, m_Page, m_PageStarts.Count, pagerX, pagerX + 145, FOOTER_Y, BUTTON_PREV_PAGE, BUTTON_NEXT_PAGE, TEXT_COLOR );

			AddPreview( from );
			AddPreviewName();

			AddFooter();
		}

		/// <summary>
		/// "Armor > Head", or several paths joined when the item belongs in more than one category.
		/// </summary>
		private static string GetCategoryText( Item item )
		{
			var paths = new List<string>();
			foreach ( RelicCategory category in RelicTree.GetLeafCategories( item ) )
				paths.Add( category.Path );

			return string.Join( ", ", paths.ToArray() );
		}

		private static GridSpan GetSpan( RelicEntry relic )
		{
			return MasterDetailGumpUtilities.GetItemSpan( TransmogrificationKit.GetItemID( relic ), CELL_WIDTH - CARD_GAP, CELL_HEIGHT - CARD_GAP, GRAPHIC_PADDING );
		}

		private void AddLookCard( RelicEntry relic, int x, int y, int width, int height )
		{
			width -= CARD_GAP;
			height -= CARD_GAP;
			int button = BUTTON_RELIC_BASE + relic.Id;
			bool selected = relic == m_Selected;

			GumpUtilities.AddClickableCard( this, x, y, width, height, CARD_BACKGROUND, button, selected );
			GumpUtilities.AddCenteredItemToGump( this, TransmogrificationKit.GetItemID( relic ), x, y, width, height, m_Item.Hue );

			if ( selected ) AddImage( x + 4, y + 4, RADIO_ON );
			else AddButton( x + 4, y + 4, RADIO_OFF, RADIO_OFF, button, GumpButtonType.Reply, 0 );
		}

		/// <summary>
		/// The selected look, or else the item's current one, worn on the player's body. A look without
		/// paperdoll art (e.g. most jewelry) shows its item graphic instead.
		/// </summary>
		private void AddPreview( Mobile from )
		{
			AddBackground( PREVIEW_X, PREVIEW_Y, PREVIEW_WIDTH, PREVIEW_HEIGHT, CARD_BACKGROUND );

			int itemId = m_Selected != null ? TransmogrificationKit.GetItemID( m_Selected ) : m_Item.ItemID;

			if ( PaperdollElement.GetPaperdollGump( itemId, from.Female ) == 0 )
			{
				GumpUtilities.AddCenteredItemToGump( this, itemId, PREVIEW_X, PREVIEW_Y, PREVIEW_WIDTH, PREVIEW_HEIGHT, m_Item.Hue );
				return;
			}

			// What the player wears, with the look in place of whatever is on its layer
			var paperdoll = new PaperdollElement( from );
			paperdoll.SetLayer( m_Item.Layer, itemId, m_Item.Hue );
			paperdoll.AddTo( this, PREVIEW_X, PREVIEW_Y, PREVIEW_WIDTH, PREVIEW_HEIGHT );
		}

		/// <summary>
		/// The name of the look in the preview, centered above it, marked when it is the item's current look.
		/// Nothing when the current look is not one of the relic looks.
		/// </summary>
		private void AddPreviewName()
		{
			RelicEntry look = m_Selected ?? m_Looks.Find( relic => TransmogrificationKit.GetItemID( relic ) == m_Item.ItemID );
			if ( look == null )
				return;

			string name = look.Name;
			if ( TransmogrificationKit.GetItemID( look ) == m_Item.ItemID )
				name += " (current)";

			TextDefinition.AddHtmlText( this, PREVIEW_X, 40, PREVIEW_WIDTH, 20, "<CENTER>" + name + "</CENTER>", SELECTED_COLOR );
		}

		/// <summary>
		/// Apply, at the bottom right, once a look other than the current one is selected.
		/// </summary>
		private void AddFooter()
		{
			if ( m_Selected == null || TransmogrificationKit.GetItemID( m_Selected ) == m_Item.ItemID )
				return;

			TextDefinition.AddHtmlText( this, FOOTER_TEXT_X, FOOTER_Y + 2, APPLY_BUTTON_X - 8 - FOOTER_TEXT_X, 20, string.Format( "<RIGHT>Apply ({0:N0} gold)</RIGHT>", TransmogrificationKit.COST ), SELECTED_COLOR );
			AddButton( APPLY_BUTTON_X, FOOTER_Y, 4023, 4025, BUTTON_APPLY, GumpButtonType.Reply, 0 );
		}

		private void SendView( Mobile from, RelicEntry selected, int page )
		{
			from.SendGump( new TransmogrificationGump( from, m_Kit, m_Item, selected, page ) );
		}

		public override void OnResponse( NetState state, RelayInfo info )
		{
			Mobile from = state.Mobile;
			int button = info.ButtonID;

			if ( button == 0 )
				return;

			string error = m_Kit.GetError( from, m_Item );
			if ( error != null )
			{
				from.SendMessage( error );
				return;
			}

			from.SendSound( 0x4A );

			int relicId = button - BUTTON_RELIC_BASE;

			if ( button == BUTTON_PREV_PAGE || button == BUTTON_NEXT_PAGE )
			{
				SendView( from, m_Selected, GumpUtilities.TurnPage( m_Page, m_PageStarts.Count, button == BUTTON_NEXT_PAGE ) );
			}
			else if ( button == BUTTON_REVERT )
			{
				m_Kit.Revert( from, m_Item );
			}
			else if ( button == BUTTON_APPLY )
			{
				// The item may have changed since the gump was sent, so check the choice again
				if ( m_Selected != null && m_Looks.Contains( m_Selected ) && TransmogrificationKit.GetItemID( m_Selected ) != m_Item.ItemID )
					m_Kit.Transmogrify( from, m_Item, m_Selected );
			}
			else if ( 0 <= relicId && relicId < RelicTree.Relics.Count && m_Looks.Contains( RelicTree.Relics[relicId] ) )
			{
				SendView( from, RelicTree.Relics[relicId], m_Page );
			}
		}
	}
}
