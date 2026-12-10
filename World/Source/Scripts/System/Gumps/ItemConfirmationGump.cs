using System;
using Server.Mobiles;
using Server.Network;
using Server.Utilities;

namespace Server.Gumps
{
	public class ItemConfirmationGump : Gump
	{
		// ConfirmationGump is 475 x 280. This gump is half as wide and twice as tall.
		private const int REFERENCE_WIDTH = 475;
		private const int REFERENCE_YES_X = 100;
		private const int REFERENCE_NO_RIGHT = 145;
		private const int DEFAULT_GUMP_WIDTH = 238;
		private const int PADDING = 20;
		private const int ITEM_BACKGROUND_PADDING = 20; // GumpUtilities.AddItemBackground default
		private const int ITEM_SLOT_HEIGHT_IMAGE = 80;
		private const int ITEM_SLOT_HEIGHT_PROPERTIES = 200;
		private const int DEFAULT_MESSAGE_HEIGHT = 35;
		private const int MESSAGE_LINE_HEIGHT = 18;
		private const int MESSAGE_CHAR_WIDTH = 7;

		private readonly Action _onConfirmed;
		private readonly Action _onDeclined;

		public ItemConfirmationGump(PlayerMobile player, Item item, bool showProperties, string message, Action onConfirmed = null, Action onDeclined = null)
			: this(player, item, showProperties, null, message, onConfirmed, onDeclined)
		{
		}

		public ItemConfirmationGump(PlayerMobile player, Item item, bool showProperties, string title, string message, Action onConfirmed = null, Action onDeclined = null)
			: this(player, item, item.ItemID, showProperties, title, message, onConfirmed, onDeclined,
				DEFAULT_GUMP_WIDTH,
				ShowsItemImage(player, showProperties) ? ITEM_SLOT_HEIGHT_IMAGE : ITEM_SLOT_HEIGHT_PROPERTIES,
				DEFAULT_MESSAGE_HEIGHT)
		{
		}

		private ItemConfirmationGump(PlayerMobile player, Item item, int displayID, bool showProperties, string title, string message, Action onConfirmed, Action onDeclined, int gumpWidth, int itemSlotHeight, int messageHeight) : base(25, 25)
		{
			player.CloseGump(typeof(ItemConfirmationGump));

			_onConfirmed = onConfirmed;
			_onDeclined = onDeclined;

			const int BUTTON_ROW_HEIGHT = 50;
			int bodyWidth = gumpWidth - (PADDING * 2);
			bool hasTitle = !string.IsNullOrWhiteSpace(title);

			int itemY = hasTitle ? PADDING + 80 : PADDING;
			int messageY = itemY + itemSlotHeight + 10;
			int buttonY = messageY + messageHeight + 15;
			int gumpHeight = buttonY + BUTTON_ROW_HEIGHT;

			AddPage(0);
			AddBackground(0, 0, gumpWidth, gumpHeight, 2620);

			if (hasTitle)
			{
				AddBackground(0, 0, gumpWidth, 50, 2620);
				AddHtml(0, PADDING, gumpWidth, 20,
					string.Format("<CENTER>{0}</CENTER>", TextDefinition.GetColorizedText(title, HtmlColors.WHITE)),
					false, false);
			}

			if (ShowsItemImage(player, showProperties))
			{
				GumpUtilities.AddItemBackground(this, displayID, PADDING, itemY, bodyWidth, itemSlotHeight, 2620, ITEM_BACKGROUND_PADDING);
				GumpUtilities.AddCenteredItemToGump(this, displayID, PADDING, itemY, bodyWidth, itemSlotHeight, item.Hue);

				if (showProperties)
				{
					item.SendPropertiesTo(player);
					AddItemProperty(item.Serial);
				}
			}
			else
			{
				string properties = PropertyListUtilities.GetPropertyHtml(item, HtmlColors.ORANGE, HtmlColors.OFFWHITE);
				AddHtml(PADDING, itemY, bodyWidth, itemSlotHeight, properties, false, true);
			}

			AddHtml(PADDING, messageY, bodyWidth, messageHeight, TextDefinition.GetColorizedText(message, HtmlColors.WHITE), false, false);

			var yesX = REFERENCE_YES_X * gumpWidth / REFERENCE_WIDTH;
			AddButton(yesX, buttonY, 4005, 4005, 1, GumpButtonType.Reply, 0);
			AddHtml(yesX + 30, buttonY + 3, 40, 20, TextDefinition.GetColorizedText("Yes", HtmlColors.WHITE), false, false);

			var noX = gumpWidth - (REFERENCE_NO_RIGHT * gumpWidth / REFERENCE_WIDTH);
			AddButton(noX, buttonY, 4020, 4020, 2, GumpButtonType.Reply, 0);
			AddHtml(noX + 30, buttonY + 3, 40, 20, TextDefinition.GetColorizedText("No", HtmlColors.WHITE), false, false);
		}

		/// <summary>
		/// Creates a confirmation gump whose width and item slot fit the item's art, and whose message area fits the message.
		/// </summary>
		public static ItemConfirmationGump Create(PlayerMobile player, Item item, bool showProperties, string title, string message, Action onConfirmed = null, Action onDeclined = null)
		{
			return Create(player, item, item.ItemID, showProperties, title, message, onConfirmed, onDeclined);
		}

		/// <summary>
		/// As Create, but showing displayID instead of the item's own graphic, e.g. a later frame of an animated item
		/// whose first frame is empty.
		/// </summary>
		public static ItemConfirmationGump Create(PlayerMobile player, Item item, int displayID, bool showProperties, string title, string message, Action onConfirmed = null, Action onDeclined = null)
		{
			int gumpWidth = DEFAULT_GUMP_WIDTH;
			int itemSlotHeight = ITEM_SLOT_HEIGHT_PROPERTIES;

			if (ShowsItemImage(player, showProperties))
			{
				itemSlotHeight = ITEM_SLOT_HEIGHT_IMAGE;

				if (0 <= displayID && displayID < ItemBounds.Table.Length)
				{
					Rectangle2D bounds = ItemBounds.Table[displayID];
					itemSlotHeight = Math.Max(itemSlotHeight, bounds.Height + (ITEM_BACKGROUND_PADDING * 2));
					gumpWidth = Math.Max(gumpWidth, bounds.Width + (ITEM_BACKGROUND_PADDING * 2) + (PADDING * 2));
				}
			}

			int messageHeight = EstimateMessageHeight(message, gumpWidth - (PADDING * 2));

			return new ItemConfirmationGump(player, item, displayID, showProperties, title, message, onConfirmed, onDeclined, gumpWidth, itemSlotHeight, messageHeight);
		}

		private static bool ShowsItemImage(PlayerMobile player, bool showProperties)
		{
			return !showProperties || player.Preferences.ItemPreviewUseTooltip;
		}

		private static int EstimateMessageHeight(string message, int width)
		{
			if (string.IsNullOrEmpty(message)) return MESSAGE_LINE_HEIGHT;

			int charsPerLine = Math.Max(1, width / MESSAGE_CHAR_WIDTH);
			int lines = (message.Length + charsPerLine - 1) / charsPerLine;

			return Math.Max(1, lines) * MESSAGE_LINE_HEIGHT;
		}

		public override void OnResponse(NetState sender, RelayInfo info)
		{
			if (info.ButtonID == 1)
			{
				if (_onConfirmed != null) _onConfirmed();
			}
			else if (_onDeclined != null)
			{
				_onDeclined();
			}
		}
	}
}
