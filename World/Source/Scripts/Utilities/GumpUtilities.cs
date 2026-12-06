using System;
using Server.Gumps;

namespace Server.Utilities
{
	public static class GumpUtilities
	{
		/// <summary>
		/// Tiles buttons over an area so clicking anywhere in it replies with buttonId. Add the card's
		/// background after this so it hides them.
		/// </summary>
		public static void AddCardHitArea(Gump gump, int x, int y, int width, int height, int buttonId)
		{
			const int TILE_GRAPHIC = 2151;
			const int TILE_SIZE = 29;

			for (int ty = 0; ty < height; ty += TILE_SIZE)
			{
				int tileY = y + Math.Max(0, Math.Min(ty, height - TILE_SIZE));

				for (int tx = 0; tx < width; tx += TILE_SIZE)
				{
					int tileX = x + Math.Max(0, Math.Min(tx, width - TILE_SIZE));
					gump.AddButton(tileX, tileY, TILE_GRAPHIC, TILE_GRAPHIC, buttonId, GumpButtonType.Reply, 0);
				}
			}
		}

		/// <summary>
		/// A background that replies with buttonId when clicked anywhere on it.
		/// </summary>
		public static void AddClickableCard(Gump gump, int x, int y, int width, int height, int background, int buttonId)
		{
			AddCardHitArea(gump, x, y, width, height, buttonId);
			gump.AddBackground(x, y, width, height, background);
		}

		public static void AddItemBackground(Gump gump, int itemId, int x, int y, int slotWidth, int slotHeight, int background, int padding = 20)
		{
			var halfGraphicSlotWidth = slotWidth / 2;
			var halfGraphicSlotHeight = slotHeight / 2;
			AddItemBackground(gump, itemId, x + halfGraphicSlotWidth, y + halfGraphicSlotHeight, background, padding);
		}

		public static void AddItemBackground(Gump gump, int itemId, int x, int y, int background, int padding = 20)
		{
			if (ItemBounds.Table.Length <= itemId)
			{
				Console.WriteLine("Attempted to look up item bounds for itemId {0}, but ItemBounds.Table.Length is {1}", itemId, ItemBounds.Table.Length);
				return;
			}

			Rectangle2D bounds = ItemBounds.Table[itemId];
			gump.AddBackground(
				x - (bounds.Width / 2) - padding,
				y - (bounds.Height / 2) - padding,
				bounds.Width + 2 * padding,
				bounds.Height + 2 * padding,
				background
			);
		}

		public static void AddCenteredItemToGump(Gump gump, int itemId, int x, int y, int slotWidth, int slotHeight, int hue = 0)
		{
			var halfGraphicSlotWidth = slotWidth / 2;
			var halfGraphicSlotHeight = slotHeight / 2;
			AddCenteredItemToGump(gump, itemId, x + halfGraphicSlotWidth, y + halfGraphicSlotHeight, hue);
		}

		public static void AddCenteredItemToGump(Gump gump, int itemId, int x, int y, int hue = 0)
		{
			if (ItemBounds.Table.Length <= itemId)
			{
				Console.WriteLine("Attempted to look up item bounds for itemId {0}, but ItemBounds.Table.Length is {1}", itemId, ItemBounds.Table.Length);
				return;
			}

			Rectangle2D bounds = ItemBounds.Table[itemId];
			gump.AddItem(
				x - bounds.X - (bounds.Width / 2),
				y - bounds.Y - (bounds.Height / 2),
				itemId,
				hue
			);
		}

		public static void AddRightAlignedItemToGump(Gump gump, int itemId, int x, int y, int hue = 0)
		{
			if (ItemBounds.Table.Length <= itemId)
			{
				Console.WriteLine("Attempted to look up item bounds for itemId {0}, but ItemBounds.Table.Length is {1}", itemId, ItemBounds.Table.Length);
				return;
			}

			Rectangle2D bounds = ItemBounds.Table[itemId];
			gump.AddItem(
				x - bounds.X - bounds.Width,
				y - bounds.Y,
				itemId,
				hue
			);
		}

		/// <summary>
		/// Wraps text in a BASEFONT tag so gump HTML draws it in color (<see cref="HtmlColors"/>).
		/// </summary>
		/// <param name="color">RGB888, e.g. 0xcfc990.</param>
		public static string GetColorizedText(string text, int color)
		{
			return string.Format("<BASEFONT COLOR=#{0:X6}>{1}</BASEFONT>", color, text);
		}
	}
}