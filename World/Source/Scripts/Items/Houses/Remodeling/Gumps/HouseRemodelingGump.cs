using System;
using System.Collections.Generic;
using Server.ClientData;
using Server.Items;
using Server.Mobiles;
using Server.Multis;
using Server.Network;
using Server.Prompts;
using Server.Targeting;
using Server.Utilities;
using Server.Gumps;

namespace Server.Remodeling
{
	public partial class HouseRemodelingGump
	{
		private const int TEXT_COLOR = HtmlColors.LIGHT_GREEN;
		private const int SELECTED_COLOR = HtmlColors.WHITE;
		private const int CARD_BACKGROUND = 2620;
		private const int RADIO_OFF = 2447;
		private const int RADIO_ON = 2448;

		private const string RECENT_CATEGORY = "RECENT";

		// Background and content edges
		private const int BACKGROUND_WIDTH = 980;
		private const int CONTENT_X = 18;
		private const int CONTENT_RIGHT = BACKGROUND_WIDTH - 13;
		private const int CONTENT_WIDTH = CONTENT_RIGHT - CONTENT_X;

		// Top row: Search, Copy, Toggle Grid, Remove and Remove All on the left, Settings and Help on the right
		private const int TITLE_Y = 13;
		private const int SEARCH_X = CONTENT_X;
		private const int SEARCH_ICON = 13006;
		private const int SEARCH_ICON_SIZE = 21;
		private const int COPY_X = SEARCH_X + 100;
		private const int TOGGLE_GRID_X = COPY_X + 90;
		private const int REMOVE_X = TOGGLE_GRID_X + 130;
		private const int REMOVE_ALL_X = REMOVE_X + 110;
		private const int SETTINGS_WIDTH = BUTTON_LABEL_OFFSET + 55; // Icon and "Settings"
		private const int SETTINGS_X = BUTTON_ART_RIGHT - HELP_ICON_WIDTH - 20 - SETTINGS_WIDTH;
		private const int ARROW_ICON = 4005;
		private const int PAGE_ICON = 4011;
		private const int BUTTON_LABEL_OFFSET = 35;
		private const int HELP_ICON = 3610;
		private const int HELP_ICON_WIDTH = 51;
		private const int CLOSE_ICON = 4017;

		// Master (category cards), filling a row before the next
		private const int MASTER_Y = 40;
		private const int MASTER_COLUMNS = 9;
		private const int MASTER_CARD_GAP = 4;
		private const int MASTER_COLUMN_WIDTH = (CONTENT_WIDTH + MASTER_CARD_GAP) / MASTER_COLUMNS;
		private const int MASTER_CARD_WIDTH = MASTER_COLUMN_WIDTH - MASTER_CARD_GAP;
		private const int MASTER_CARD_HEIGHT = 29; // No shorter than a hit area tile
		private const int MASTER_ROW_HEIGHT = MASTER_CARD_HEIGHT + MASTER_CARD_GAP;
		private const int CARDS_RIGHT = CONTENT_X + (MASTER_COLUMNS * MASTER_COLUMN_WIDTH) - MASTER_CARD_GAP;
		private const int BUTTON_ART_RIGHT = CARDS_RIGHT + 3; // Button art has a transparent margin

		// Detail (entry cards)
		private const int DETAIL_GAP = 12; // Between the categories and the grid
		private const int DETAIL_COLUMNS = 15;
		private const int DETAIL_ROWS = 7;
		private const int DETAIL_CELL_WIDTH = CONTENT_WIDTH / DETAIL_COLUMNS;
		private const int DETAIL_CELL_HEIGHT = 67;
		private const int DETAIL_WIDTH = DETAIL_COLUMNS * DETAIL_CELL_WIDTH;
		private const int DETAIL_HEIGHT = DETAIL_ROWS * DETAIL_CELL_HEIGHT;
		private const int DETAIL_CARD_GAP = 3;
		private const int DETAIL_GRAPHIC_PADDING = 6;

		// With RemodelingShowNames, the grid lists names in cards like the categories'
		private const int NAME_COLUMNS = 5;
		private const int NAME_CELL_WIDTH = (CONTENT_WIDTH + MASTER_CARD_GAP) / NAME_COLUMNS;
		private const int NAME_CELL_HEIGHT = MASTER_ROW_HEIGHT;
		private const int NAME_ROWS = (DETAIL_HEIGHT + MASTER_CARD_GAP) / NAME_CELL_HEIGHT;

		// Preview art without a GumpBounds size gets a fixed card
		private const int PREVIEW_IMAGE_COLUMNS = 2;
		private const int PREVIEW_IMAGE_ROWS = 2;
		private const int PREVIEW_IMAGE_INSET = 18; // Clears the radio

		// Where a showcase entry's layout starts inside its card
		private const int SHOWCASE_INSET_X = 47;
		private const int SHOWCASE_INSET_Y = 20;

		// Footer: gold and the selected entry's price on the left, the pager on the right
		private const int FOOTER_GAP = 13;
		private const int GOLD_ICON = 5150;
		private const int GOLD_ICON_Y = -7; // From the footer's text
		private const int FOOTER_MARGIN = GOLD_ICON_Y + 33 + CONTENT_X; // From the footer's text to the bottom of the background
		private const int GOLD_TEXT_OFFSET = 50;
		private const int GOLD_TEXT_WIDTH = 115;
		private const int COST_X = CONTENT_X + GOLD_TEXT_OFFSET + GOLD_TEXT_WIDTH + 10;
		private const int INFO_ICON = 22153; // Round "?", shown before the cost when the entry has a description
		private const int INFO_ICON_SIZE = 16;
		private const int INFO_ICON_Y = 1; // From the footer's text
		private const int PAGER_RIGHT_X = BUTTON_ART_RIGHT - 30;
		private const int PAGER_LEFT_X = PAGER_RIGHT_X - 150;

		private const int BUTTON_SEARCH = 1;
		private const int BUTTON_TOGGLE_GRID = 2;
		private const int BUTTON_REMOVE = 3;
		private const int BUTTON_REMOVE_ALL = 4;
		private const int BUTTON_SETTINGS = 5;
		private const int BUTTON_HELP = 6;
		private const int BUTTON_CLOSE_HELP = 7;
		private const int BUTTON_PREV_PAGE = 8;
		private const int BUTTON_NEXT_PAGE = 9;
		private const int BUTTON_COPY = 10;
		private const int BUTTON_CATEGORY_BASE = 100;
		private const int BUTTON_ENTRY_BASE = 1000; // + the entry's place in the drawn list, since entries can share an ItemID
	}

	public partial class HouseRemodelingGump : Gump
	{
		/// <summary>
		/// What a player last looked at, so the gump reopens the same way after placing or reopening the tools.
		/// </summary>
		private class ViewState
		{
			public string Category = RECENT_CATEGORY;
			public string SearchText; // Set while showing search results instead of a category
			public int Page;
			public RemodelingGumpEntry Selected;
			public bool GridHidden;
			public bool ShowHelp;
		}

		private static readonly Dictionary<Mobile, ViewState> s_States = new Dictionary<Mobile, ViewState>();

		private readonly ViewState m_State;
		private readonly bool m_ShowNames;
		private readonly List<string> m_Categories;
		private readonly List<RemodelingGumpEntry> m_Entries;
		private readonly List<int> m_PageStarts;

		/// <summary>
		/// Shows the gump as the player last left it.
		/// </summary>
		public static void Open(Mobile from)
		{
			from.CloseGump(typeof(HouseRemodelingGump));
			from.SendGump(new HouseRemodelingGump(from));
		}

		private static ViewState GetState(Mobile from)
		{
			ViewState state;
			if (!s_States.TryGetValue(from, out state))
				s_States[from] = state = new ViewState();

			return state;
		}

		private static PlayerPreferenceContext GetPreferences(Mobile from)
		{
			var player = from as PlayerMobile;
			return player == null ? null : player.Preferences;
		}

		public HouseRemodelingGump(Mobile from) : base(50, 50)
		{
			m_State = GetState(from);

			var prefs = GetPreferences(from);
			m_ShowNames = prefs != null && prefs.RemodelingShowNames;

			m_Categories = new List<string>();
			m_Categories.Add(RECENT_CATEGORY);
			m_Categories.AddRange(RemodelingRegistry.Categories.Keys);

			m_Entries = GetEntries(from, m_State);
			m_PageStarts = m_ShowNames
				? MasterDetailGumpUtilities.GetShelfPageStarts(m_Entries, NAME_COLUMNS, NAME_ROWS, GetNameSpan)
				: MasterDetailGumpUtilities.GetShelfPageStarts(m_Entries, DETAIL_COLUMNS, DETAIL_ROWS, GetSpan);

			if (m_State.Page < 0 || m_PageStarts.Count <= m_State.Page)
				m_State.Page = 0;

			var masterRows = (m_Categories.Count + MASTER_COLUMNS - 1) / MASTER_COLUMNS;
			var detailY = MASTER_Y + (masterRows * MASTER_ROW_HEIGHT) - MASTER_CARD_GAP + DETAIL_GAP;
			var gridShown = !m_State.GridHidden || m_State.ShowHelp;
			var footerY = gridShown ? detailY + DETAIL_HEIGHT + FOOTER_GAP : detailY;

			AddPage(0);
			AddBackground(0, 0, BACKGROUND_WIDTH, footerY + FOOTER_MARGIN, CARD_BACKGROUND);

			if (m_State.ShowHelp)
			{
				AddHelp(footerY + FOOTER_MARGIN);
				return;
			}

			AddButtonRow();
			AddMaster();
			AddFooter(from, footerY);

			if (gridShown)
				AddDetail(detailY, footerY);
		}

		private void AddText(int x, int y, int width, string text, int color)
		{
			TextDefinition.AddHtmlText(this, x, y, width, 20, text, color);
		}

		private void AddHelp(int height)
		{
			AddText(CONTENT_X, TITLE_Y, 300, "HOUSE REMODELING - Help", TEXT_COLOR);
			AddButton(BUTTON_ART_RIGHT - 30, TITLE_Y, CLOSE_ICON, CLOSE_ICON, BUTTON_CLOSE_HELP, GumpButtonType.Reply, 0);
			AddHtml(CONTENT_X, MASTER_Y, CONTENT_WIDTH, height - MASTER_Y - CONTENT_X, GumpUtilities.GetColorizedText(HELP_TEXT, TEXT_COLOR), false, true);
		}

		private void AddButtonRow()
		{
			AddSearchIconButton(SEARCH_X, BUTTON_SEARCH, "Search", m_State.SearchText != null ? SELECTED_COLOR : TEXT_COLOR);
			AddSearchIconButton(COPY_X, BUTTON_COPY, "Copy", TEXT_COLOR);

			AddLabeledButton(TOGGLE_GRID_X, ARROW_ICON, BUTTON_TOGGLE_GRID, "Toggle Grid", TEXT_COLOR);
			AddLabeledButton(REMOVE_X, ARROW_ICON, BUTTON_REMOVE, "Remove", TEXT_COLOR);
			AddLabeledButton(REMOVE_ALL_X, ARROW_ICON, BUTTON_REMOVE_ALL, "Remove All", HtmlColors.RED);
			AddLabeledButton(SETTINGS_X, PAGE_ICON, BUTTON_SETTINGS, "Settings", TEXT_COLOR);

			AddButton(BUTTON_ART_RIGHT - HELP_ICON_WIDTH, 12, HELP_ICON, HELP_ICON, BUTTON_HELP, GumpButtonType.Reply, 0);
		}

		/// <summary>
		/// A button with the crosshair icon, for the actions that find an item.
		/// </summary>
		private void AddSearchIconButton(int x, int button, string label, int color)
		{
			AddButton(x, TITLE_Y - ((SEARCH_ICON_SIZE - 18) / 2), SEARCH_ICON, SEARCH_ICON, button, GumpButtonType.Reply, 0);
			AddText(x + SEARCH_ICON_SIZE + 6, TITLE_Y, 70, label, color);
		}

		private void AddLabeledButton(int x, int icon, int button, string label, int color)
		{
			AddButton(x, TITLE_Y - 2, icon, icon, button, GumpButtonType.Reply, 0);
			AddText(x + BUTTON_LABEL_OFFSET, TITLE_Y, 100, label, color);
		}

		private void AddMaster()
		{
			for (var i = 0; i < m_Categories.Count; i++)
			{
				var x = CONTENT_X + ((i % MASTER_COLUMNS) * MASTER_COLUMN_WIDTH);
				var y = MASTER_Y + ((i / MASTER_COLUMNS) * MASTER_ROW_HEIGHT);
				var selected = m_State.SearchText == null && m_Categories[i] == m_State.Category;

				AddNameCard(x, y, MASTER_CARD_WIDTH, m_Categories[i], BUTTON_CATEGORY_BASE + i, selected);
			}
		}

		/// <summary>
		/// A clickable card with a radio and a name, for the categories and, with RemodelingShowNames, the entries.
		/// </summary>
		private void AddNameCard(int x, int y, int width, string name, int button, bool selected)
		{
			var textOffset = (MASTER_CARD_HEIGHT - 18) / 2;
			var radio = selected ? RADIO_ON : RADIO_OFF;

			if (selected)
			{
				AddBackground(x, y, width, MASTER_CARD_HEIGHT, CARD_BACKGROUND);
				AddImage(x + 6, y + textOffset + 3, radio);
			}
			else
			{
				GumpUtilities.AddClickableCard(this, x, y, width, MASTER_CARD_HEIGHT, CARD_BACKGROUND, button);
				AddButton(x + 6, y + textOffset + 3, radio, radio, button, GumpButtonType.Reply, 0);
			}

			AddText(x + 22, y + textOffset, width - 24, name, selected ? SELECTED_COLOR : TEXT_COLOR);
		}

		private void AddDetail(int detailY, int footerY)
		{
			if (m_Entries.Count == 0)
			{
				string message;
				if (m_State.SearchText != null)
					message = "Nothing matches \"" + m_State.SearchText + "\".";
				else if (m_State.Category == RECENT_CATEGORY)
					message = "Items you place will be listed here, the most recent first.";
				else
					message = "There is nothing in this category.";

				AddText(CONTENT_X, detailY, DETAIL_WIDTH, message, TEXT_COLOR);
				return;
			}

			GumpUtilities.AddPager(this, m_State.Page, m_PageStarts.Count, PAGER_LEFT_X, PAGER_RIGHT_X, footerY - 2, BUTTON_PREV_PAGE, BUTTON_NEXT_PAGE, TEXT_COLOR);

			if (m_ShowNames)
				MasterDetailGumpUtilities.AddShelfGrid(m_Entries, m_PageStarts, m_State.Page, CONTENT_X, detailY, NAME_COLUMNS, NAME_ROWS, NAME_CELL_WIDTH, NAME_CELL_HEIGHT,
					GetNameSpan, AddEntryNameCard);
			else
				MasterDetailGumpUtilities.AddShelfGrid(m_Entries, m_PageStarts, m_State.Page, CONTENT_X, detailY, DETAIL_COLUMNS, DETAIL_ROWS, DETAIL_CELL_WIDTH, DETAIL_CELL_HEIGHT,
					GetSpan, AddEntryCard);
		}

		private void AddEntryNameCard(RemodelingGumpEntry entry, int x, int y, int width, int height)
		{
			AddNameCard(x, y, width - MASTER_CARD_GAP, entry.Name, BUTTON_ENTRY_BASE + m_Entries.IndexOf(entry), entry == m_State.Selected);
		}

		/// <summary>
		/// One entry's graphic centered in a clickable card. An entry too big for the grid gets a page of its
		/// own, laid out with its description.
		/// </summary>
		private void AddEntryCard(RemodelingGumpEntry entry, int x, int y, int width, int height)
		{
			width -= DETAIL_CARD_GAP;
			height -= DETAIL_CARD_GAP;
			var selected = entry == m_State.Selected;
			var button = BUTTON_ENTRY_BASE + m_Entries.IndexOf(entry);

			GumpUtilities.AddClickableCard(this, x, y, width, height, CARD_BACKGROUND, button);

			var itemId = GetGraphicID(entry);
			if (IsShowcase(entry))
			{
				Remodeling.ItemLayout(entry.ItemID, entry.Title, entry.PreviewImage, entry.GetDescription(), this, x + SHOWCASE_INSET_X, y + SHOWCASE_INSET_Y);
				AddText(x + 24, y + height - 24, width - 30, entry.Name, selected ? SELECTED_COLOR : TEXT_COLOR);
			}
			else if (entry.PreviewImage > 0)
				AddPreviewImage(entry.PreviewImage, x, y, width, height);
			else
				GumpUtilities.AddCenteredItemToGump(this, Remodeling.DisplayID(itemId), x, y, width, height, Remodeling.ItemColor(entry.Title, itemId));

			var radio = selected ? RADIO_ON : RADIO_OFF;
			AddButton(x + 4, y + 4, radio, radio, button, GumpButtonType.Reply, 0);
		}

		private void AddPreviewImage(int image, int x, int y, int width, int height)
		{
			int imageWidth, imageHeight;
			if (GumpBounds.TryGetSize(image, out imageWidth, out imageHeight))
				AddImage(x + ((width - imageWidth) / 2), y + ((height - imageHeight) / 2), image);
			else
				AddImage(x + PREVIEW_IMAGE_INSET, y + PREVIEW_IMAGE_INSET, image);
		}

		private void AddFooter(Mobile from, int footerY)
		{
			AddItem(CONTENT_X, footerY + GOLD_ICON_Y, GOLD_ICON);
			AddText(CONTENT_X + GOLD_TEXT_OFFSET, footerY, GOLD_TEXT_WIDTH, String.Format("{0:N0} Gold", GetGold(from)), TEXT_COLOR);

			var selected = m_State.Selected;
			if (selected != null)
			{
				var costX = COST_X;
				var description = selected.GetDescription();
				if (!String.IsNullOrEmpty(description))
				{
					AddImage(COST_X, footerY + INFO_ICON_Y, INFO_ICON);
					AddTooltip(description);
					costX += INFO_ICON_SIZE + 6;
				}

				var cost = String.Format("Each {0} costs {1}", selected.Name, GumpUtilities.GetColorizedText(String.Format("{0:N0} gold", selected.Price), HtmlColors.LIGHT_GOLD));
				AddText(costX, footerY, PAGER_LEFT_X - 10 - costX, cost, TEXT_COLOR);
			}
		}

		/// <summary>
		/// Bank and backpack gold, since placing pays from the backpack first, then the bank.
		/// </summary>
		private static int GetGold(Mobile from)
		{
			var amount = Banker.GetBalance(from);
			if (from.Backpack != null)
			{
				foreach (var gold in from.Backpack.FindItemsByType<Gold>(true))
					amount += gold.Amount;
			}

			return amount;
		}

		private static GridSpan GetNameSpan(RemodelingGumpEntry entry)
		{
			return new GridSpan(1, 1);
		}

		/// <summary>
		/// The cells an entry's card covers: enough for its graphic, or the whole grid for a showcase entry.
		/// </summary>
		private static GridSpan GetSpan(RemodelingGumpEntry entry)
		{
			return IsShowcase(entry) ? new GridSpan(DETAIL_COLUMNS, DETAIL_ROWS) : GetCardSpan(entry);
		}

		private static bool IsShowcase(RemodelingGumpEntry entry)
		{
			var span = GetCardSpan(entry);
			return DETAIL_COLUMNS < span.Columns || DETAIL_ROWS < span.Rows;
		}

		private static GridSpan GetCardSpan(RemodelingGumpEntry entry)
		{
			var padding = DETAIL_GRAPHIC_PADDING + DETAIL_CARD_GAP;

			if (entry.PreviewImage > 0)
			{
				int width, height;
				if (GumpBounds.TryGetSize(entry.PreviewImage, out width, out height))
					return MasterDetailGumpUtilities.GetSpan(width, height, DETAIL_CELL_WIDTH, DETAIL_CELL_HEIGHT, padding);

				return new GridSpan(PREVIEW_IMAGE_COLUMNS, PREVIEW_IMAGE_ROWS);
			}

			// Measure the graphic that is drawn: animated effects show a later, larger frame than their ItemID
			return MasterDetailGumpUtilities.GetItemSpan(Remodeling.DisplayID(GetGraphicID(entry)), DETAIL_CELL_WIDTH, DETAIL_CELL_HEIGHT, padding);
		}

		/// <summary>
		/// The entry's item graphic: ground tiles carry their GroundID in the ItemID.
		/// </summary>
		private static int GetGraphicID(RemodelingGumpEntry entry)
		{
			return entry.ItemID - Remodeling.GroundID(entry.Title);
		}

		/// <summary>
		/// The entries to show: search results, the player's recent placements, or a category's entries.
		/// </summary>
		private static List<RemodelingGumpEntry> GetEntries(Mobile from, ViewState state)
		{
			var entries = new List<RemodelingGumpEntry>();

			if (state.SearchText != null)
			{
				foreach (var category in RemodelingRegistry.Categories.Values)
				{
					foreach (var entry in category.Entries)
					{
						if (entry.Name.IndexOf(state.SearchText, StringComparison.OrdinalIgnoreCase) >= 0 && !entries.Contains(entry))
							entries.Add(entry);
					}
				}
			}
			else if (state.Category == RECENT_CATEGORY)
			{
				entries.AddRange(RemodelingHistory.GetRecent(from));
			}
			else
			{
				RemodelingGumpCategory category;
				if (RemodelingRegistry.Categories.TryGetValue(state.Category, out category))
					entries.AddRange(category.Entries);
			}

			return entries;
		}

		public override void OnResponse(NetState state, RelayInfo info)
		{
			var from = state.Mobile;
			var button = info.ButtonID;

			if (button == 0)
				return;

			from.SendSound(0x4A);

			if (BUTTON_ENTRY_BASE <= button && button < BUTTON_ENTRY_BASE + m_Entries.Count)
			{
				SelectEntry(from, m_Entries[button - BUTTON_ENTRY_BASE]);
			}
			else if (BUTTON_CATEGORY_BASE <= button && button < BUTTON_CATEGORY_BASE + m_Categories.Count)
			{
				ChangeCategory(from, m_Categories[button - BUTTON_CATEGORY_BASE], null);
			}
			else if (button == BUTTON_PREV_PAGE || button == BUTTON_NEXT_PAGE)
			{
				m_State.Page = GumpUtilities.TurnPage(m_State.Page, m_PageStarts.Count, button == BUTTON_NEXT_PAGE);
				Open(from);
			}
			else if (button == BUTTON_TOGGLE_GRID)
			{
				m_State.GridHidden = !m_State.GridHidden;
				Open(from);
			}
			else if (button == BUTTON_HELP || button == BUTTON_CLOSE_HELP)
			{
				m_State.ShowHelp = button == BUTTON_HELP;
				Open(from);
			}
			else if (button == BUTTON_COPY)
			{
				from.SendMessage("Target a decoration to copy.");
				from.Target = new CopyTarget();
				Open(from);
			}
			else if (button == BUTTON_SEARCH)
			{
				from.SendMessage("Enter an item name to search for (ESC to cancel):");
				from.Prompt = new SearchPrompt();
			}
			else if (button == BUTTON_SETTINGS)
			{
				Open(from);
				from.CloseGump(typeof(RemodelingSettingsGump));
				from.SendGump(new RemodelingSettingsGump(from));
			}
			else if (button == BUTTON_REMOVE)
			{
				var house = FindOwnedHouse(from);
				if (house != null)
				{
					from.SendMessage("Please target the item to remove.");
					from.Target = new HouseRemodelingRemoveTarget(house);
				}

				Open(from);
			}
			else if (button == BUTTON_REMOVE_ALL)
			{
				ConfirmRemoveAll(from);
			}
		}

		private void SelectEntry(Mobile from, RemodelingGumpEntry entry)
		{
			StartPlacing(from, m_State, entry);
			Open(from);
		}

		/// <summary>
		/// Selects an entry and gives the cursor to place it.
		/// </summary>
		private static void StartPlacing(Mobile from, ViewState state, RemodelingGumpEntry entry)
		{
			state.Selected = entry;

			from.SendMessage("Choose where to place the " + entry.Name + ".");

			var description = entry.GetDescription();
			if (!String.IsNullOrEmpty(description))
				from.SendMessage(description); // Most cards have no room for it

			from.Target = new HouseRemodelingTarget(entry);

			var prefs = GetPreferences(from);
			if (prefs != null && prefs.RemodelingAutoCollapseGrid)
				state.GridHidden = true;
		}

		/// <summary>
		/// Shows a category, or search results when searchText is set. The selection and its cursor go.
		/// </summary>
		private static void ChangeCategory(Mobile from, string category, string searchText)
		{
			ClearPlacingTarget(from);

			var state = GetState(from);
			state.Category = category;
			state.SearchText = searchText;
			state.Page = 0;
			state.Selected = null;

			Open(from);
		}

		/// <summary>
		/// Shows an entry's category on the page that holds it, with the entry selected and its placing cursor.
		/// </summary>
		private static void CopyEntry(Mobile from, string category, RemodelingGumpEntry entry)
		{
			var state = GetState(from);
			state.Category = category;
			state.SearchText = null;
			state.GridHidden = false;
			state.ShowHelp = false;

			var entries = GetEntries(from, state);
			var prefs = GetPreferences(from);
			var pageStarts = prefs != null && prefs.RemodelingShowNames
				? MasterDetailGumpUtilities.GetShelfPageStarts(entries, NAME_COLUMNS, NAME_ROWS, GetNameSpan)
				: MasterDetailGumpUtilities.GetShelfPageStarts(entries, DETAIL_COLUMNS, DETAIL_ROWS, GetSpan);

			var index = entries.IndexOf(entry);
			state.Page = 0;
			for (var page = 0; page < pageStarts.Count && pageStarts[page] <= index; page++)
				state.Page = page;

			StartPlacing(from, state, entry);
			Open(from);
		}

		/// <summary>
		/// Finds the catalogue entry a placed decoration, door or stair came from, and selects it to place again.
		/// </summary>
		private class CopyTarget : Target
		{
			public CopyTarget() : base(-1, false, TargetFlags.None)
			{
			}

			protected override void OnTarget(Mobile from, object targeted)
			{
				var item = targeted as Item;
				string category = null;
				var entry = item == null ? null : RemodelingRegistry.FindPlacedEntry(item, out category);

				if (entry == null)
				{
					from.SendMessage("That was not placed with remodeling tools.");
					Open(from);
					return;
				}

				CopyEntry(from, category, entry);
			}

			protected override void OnTargetCancel(Mobile from, TargetCancelType cancelType)
			{
				if (cancelType == TargetCancelType.Canceled)
					Open(from);
			}
		}

		private static void ClearPlacingTarget(Mobile from)
		{
			var target = from.Target;
			if (!(target is HouseRemodelingTarget))
				return;

			if (from.NetState != null)
				from.NetState.Send(CancelTarget.Instance);

			target.Cancel(from, TargetCancelType.Canceled);
		}

		private static BaseHouse FindOwnedHouse(Mobile from)
		{
			var house = BaseHouse.FindHouseAt(from);
			if (house == null || !house.IsOwner(from))
			{
				from.SendLocalizedMessage(502092); // You must be in your house to do this.
				return null;
			}

			return house;
		}

		private static void ConfirmRemoveAll(Mobile from)
		{
			if (FindOwnedHouse(from) == null)
			{
				Open(from);
				return;
			}

			from.SendGump(new ConfirmationGump(
				from,
				"Remove All Decorations?",
				"Are you sure you want to remove all decorations from this house and its lawn? The gold will be refunded to your bank box.",
				() =>
				{
					var house = FindOwnedHouse(from);
					if (house != null)
					{
						RemodelingSystem.RemoveAll(house, from);
					}

					Open(from);
				},
				() => Open(from)
			));
		}

		/// <summary>
		/// Asks for the search text, then shows every entry whose name contains it.
		/// </summary>
		private class SearchPrompt : Prompt
		{
			public override void OnResponse(Mobile from, string text)
			{
				text = text == null ? "" : text.Trim();
				if (text.Length == 0)
					Open(from);
				else
				{
					var state = GetState(from);
					ChangeCategory(from, state.Category, text);
				}
			}

			public override void OnCancel(Mobile from)
			{
				Open(from);
			}
		}

		private const string HELP_TEXT =
			"These tools, with the additional use of homeowner tools, can be used to decorate your house and the land around it. Each item placed costs gold, taken from your backpack first and then your bank box. The gold you have is shown at the bottom left, and the price of the selected item beside it. You must always be standing in your home to add items or maneuver them using the homeowner tools."
			+ "<br><br>"
			+ "Choose a category at the top, and pictures of its choices will appear below it. Page through them with the arrow buttons at the bottom right. Very large items are shown on a page of their own. To find something by name, press Search and type part of its name. To place more of something already placed, press Copy and target it: its category opens on the page that shows it, with it selected and the target cursor ready to place it. The RECENT category lists the last 50 things you placed, the most recent first. Toggle Grid hides or shows the pictures, and Settings lets you show names instead of pictures or hide the pictures each time you select an item."
			+ "<br><br>"
			+ "Select an item by clicking its picture, and a target cursor will appear so you can choose where it is placed. If you successfully place the item, the target cursor will remain so you can quickly place another. Press ESC to clear the target cursor, or select a different item to place that instead. Choosing a different category clears your selection and the target cursor."
			+ "<br><br>"
			+ "Items placed inside your house stay within it. Items placed outside can be no more than 15 tiles from your home's border, so stand in the closest part of your home to the spot you want. You may have issues placing items on the very east or south boundary of your home. If you do, add the item 1 tile over and move it next to your home using the homeowner tools."
			+ "<br><br>"
			+ "Once items are placed, the homeowner tools can move them up, down, north, south, east, or west. Outside items cannot be moved below the ground or higher than 15 units off the ground. Some items may be hard to select like the magical sparkles. Pressing the CONTROL and SHIFT key at the same time will display the name of the item and then you can select that. Items are placed directly on the surface of the world rather than on top of other items; use the homeowner tools to raise them to the elevation you want."
			+ "<br><br>"
			+ "To sell an item, double click it and the full price is refunded to your bank box. Doors, gates and stairs are the exception, since double clicking them opens or turns them: single click them and choose SELL instead. Single clicking a door or gate also lets you set it locked or unlocked. Only friends, owners, co-owners, and guild members can open a locked door or gate. Only owners and co-owners can sell items, turn stairs, or set security. Remove gives you a target cursor to refund single items, and Remove All refunds every decoration at your house."
			+ "<br><br>"
			+ "When you demolish a home, its decorations are removed and a check for their total value is placed in your bank box. If your house deteriorates by any other means, the items will be removed shortly after and their value placed in the owner's bank box. Keep in mind that the lawn around your home is not a safe haven as your house is. You can slay others in your yard as well as be slain.";
	}
}
