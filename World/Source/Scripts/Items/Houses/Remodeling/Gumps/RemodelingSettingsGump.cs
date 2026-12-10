using System;
using Server.Engines.Help;
using Server.Mobiles;
using Server.Network;
using Server.Gumps;

namespace Server.Remodeling
{
	/// <summary>
	/// A small window of the player's saved settings for the lawn and remodeling tools. It opens from the
	/// tools' gump, beside it, or from the help page's preferences. Changing a setting shows it in the
	/// tools' gump straight away, if it is open.
	/// </summary>
	public class RemodelingSettingsGump : Gump
	{
		private const int WIDTH = 380;
		private const int PADDING = 10;
		private const int ROWS_Y = 50;
		private const int ROW_HEIGHT = 30;
		private const int ROWS = 3;

		private const int BUTTON_AUTO_COLLAPSE = 1;
		private const int BUTTON_SHOW_NAMES = 2;
		private const int BUTTON_DOUBLE_CLICK_REMOVE = 3;

		private const int NO_RETURN_PAGE = -1;

		private readonly int m_ReturnPage;

		/// <param name="returnPage">The help page to go back to when this closes, or -1 for none.</param>
		public RemodelingSettingsGump( Mobile from, int returnPage = NO_RETURN_PAGE ) : base( 100, 100 )
		{
			m_ReturnPage = returnPage;

			Closable = true;
			Disposable = true;
			Dragable = true;

			int height = ROWS_Y + ( ROWS * ROW_HEIGHT ) + PADDING;

			AddPage( 0 );
			AddBackground( 0, 0, WIDTH, height, 0x1453 ); // Tan box
			AddImageTiled( PADDING, PADDING, WIDTH - ( PADDING * 2 ), height - ( PADDING * 2 ), 2624 ); // Black box
			AddAlphaRegion( PADDING, PADDING, WIDTH - ( PADDING * 2 ), height - ( PADDING * 2 ) );

			AddHtml( 0, PADDING, WIDTH, 20, String.Format( "<CENTER>{0}</CENTER>", TextDefinition.GetColorizedText( "REMODELING SETTINGS", HtmlColors.WHITE ) ), false, false );

			PlayerMobile player = from as PlayerMobile;
			PlayerPreferenceContext prefs = player == null ? null : player.Preferences;
			if ( prefs == null )
				return;

			int x = 2 * PADDING;
			AddToggleRow( x, ROWS_Y, BUTTON_AUTO_COLLAPSE, prefs.RemodelingAutoCollapseGrid, "Auto-collapse grid after selecting an item" );
			AddToggleRow( x, ROWS_Y + ROW_HEIGHT, BUTTON_SHOW_NAMES, prefs.RemodelingShowNames, "Display names instead of images" );
			AddToggleRow( x, ROWS_Y + ( 2 * ROW_HEIGHT ), BUTTON_DOUBLE_CLICK_REMOVE, prefs.DoubleClickRemoveDecorations, "Double click a decoration to remove it" );
		}

		private void AddToggleRow( int x, int y, int button, bool on, string label )
		{
			int graphic = on ? 4018 : 3609;
			AddButton( x, y, graphic, graphic, button, GumpButtonType.Reply, 0 );
			AddHtml( x + 35, y + 3, WIDTH - x - 35 - ( 2 * PADDING ), 20, TextDefinition.GetColorizedText( label, HtmlColors.WHITE ), false, false );
		}

		public override void OnResponse( NetState state, RelayInfo info )
		{
			Mobile from = state.Mobile;
			from.SendSound( 0x4A );

			PlayerMobile player = from as PlayerMobile;
			PlayerPreferenceContext prefs = player == null ? null : player.Preferences;
			if ( info.ButtonID == 0 || prefs == null )
			{
				ReturnToHelp( from );
				return;
			}

			if ( info.ButtonID == BUTTON_AUTO_COLLAPSE )
				prefs.RemodelingAutoCollapseGrid = !prefs.RemodelingAutoCollapseGrid;
			else if ( info.ButtonID == BUTTON_SHOW_NAMES )
				prefs.RemodelingShowNames = !prefs.RemodelingShowNames;
			else if ( info.ButtonID == BUTTON_DOUBLE_CLICK_REMOVE )
				prefs.DoubleClickRemoveDecorations = !prefs.DoubleClickRemoveDecorations;
			else
				return;

			if ( from.FindGump( typeof( HouseRemodelingGump ) ) != null )
				HouseRemodelingGump.Open( from );

			from.SendGump( new RemodelingSettingsGump( from, m_ReturnPage ) );
		}

		private void ReturnToHelp( Mobile from )
		{
			if ( m_ReturnPage == NO_RETURN_PAGE )
				return;

			from.CloseGump( typeof( HelpGump ) );
			from.SendGump( new HelpGump( from, m_ReturnPage ) );
		}
	}
}
