using System;
using Server.Mobiles;
using Server.Network;
using Server.Utilities;

namespace Server.Gumps
{
	public class ItemConfirmationGump : Gump
	{
		private readonly Action _onConfirmed;
		private readonly Action _onDeclined;

		public ItemConfirmationGump(PlayerMobile player, Item item, string message, Action onConfirmed = null, Action onDeclined = null)
			: this(player, item, null, message, onConfirmed, onDeclined)
		{
		}

		public ItemConfirmationGump(PlayerMobile player, Item item, string title, string message, Action onConfirmed = null, Action onDeclined = null) : base(25, 25)
		{
			player.CloseGump(typeof(ItemConfirmationGump));

			_onConfirmed = onConfirmed;
			_onDeclined = onDeclined;

			// ConfirmationGump is 475 x 280. This gump is half as wide and twice as tall.
			const int REFERENCE_WIDTH = 475;
			const int REFERENCE_YES_X = 100;
			const int REFERENCE_NO_RIGHT = 145;
			const int GUMP_WIDTH = 238;
			const int PADDING = 20;
			const int BUTTON_BOTTOM_INSET = 50;
			const int BODY_WIDTH = GUMP_WIDTH - (PADDING * 2);

			int ITEM_SLOT_HEIGHT = player.Preferences.ItemPreviewUseTooltip ? 80 : 200;
			int GUMP_HEIGHT = 130;
			GUMP_HEIGHT += ITEM_SLOT_HEIGHT;

			AddPage(0);
			AddBackground(0, 0, GUMP_WIDTH, GUMP_HEIGHT, 2620);

			int y = PADDING;
			if (!string.IsNullOrWhiteSpace(title))
			{
				AddBackground(0, 0, GUMP_WIDTH, 50, 2620);
				AddHtml(0, y, GUMP_WIDTH, 20,
					string.Format("<CENTER>{0}</CENTER>", TextDefinition.GetColorizedText(title, HtmlColors.WHITE)),
					false, false);
				y += 80;
			}

			if (player.Preferences.ItemPreviewUseTooltip)
			{
				item.SendPropertiesTo(player);
				GumpUtilities.AddItemBackground(this, item.ItemID, PADDING, y, BODY_WIDTH, ITEM_SLOT_HEIGHT, 2620);
				GumpUtilities.AddCenteredItemToGump(this, item.ItemID, PADDING, y, BODY_WIDTH, ITEM_SLOT_HEIGHT, item.Hue);
				AddItemProperty(item.Serial);
			}
			else
			{
				string properties = PropertyListUtilities.GetPropertyHtml(item, HtmlColors.ORANGE, HtmlColors.OFFWHITE);
				AddHtml(PADDING, y, BODY_WIDTH, ITEM_SLOT_HEIGHT, properties, false, true);
			}

			y += ITEM_SLOT_HEIGHT + 10;

			var buttonY = GUMP_HEIGHT - BUTTON_BOTTOM_INSET;
			var messageHeight = buttonY - y - 15;
			if (messageHeight < 20) messageHeight = 20;

			AddHtml(PADDING, y, BODY_WIDTH, messageHeight, TextDefinition.GetColorizedText(message, HtmlColors.WHITE), false, false);

			var yesX = REFERENCE_YES_X * GUMP_WIDTH / REFERENCE_WIDTH;
			AddButton(yesX, buttonY, 4005, 4005, 1, GumpButtonType.Reply, 0);
			AddHtml(yesX + 30, buttonY + 3, 40, 20, TextDefinition.GetColorizedText("Yes", HtmlColors.WHITE), false, false);

			var noX = GUMP_WIDTH - (REFERENCE_NO_RIGHT * GUMP_WIDTH / REFERENCE_WIDTH);
			AddButton(noX, buttonY, 4020, 4020, 2, GumpButtonType.Reply, 0);
			AddHtml(noX + 30, buttonY + 3, 40, 20, TextDefinition.GetColorizedText("No", HtmlColors.WHITE), false, false);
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
