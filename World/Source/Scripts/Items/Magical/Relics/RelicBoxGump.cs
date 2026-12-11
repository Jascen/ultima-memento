using System;
using Server.Network;
using Server.Mobiles;
using System.Collections.Generic;
using Server.Utilities;
using Server.Gumps;

namespace Server.Items
{
	public class RelicBoxGump : Gump
	{
		public enum RelicView
		{
			Intro,
			Contents
		}

		private const int TEXT_COLOR = HtmlColors.PALE_GOLD;
		private const int SELECTED_COLOR = HtmlColors.WHITE;
		private const int RADIO_OFF = 2447;
		private const int RADIO_ON = 2448; // Green

		// Master (category tree) column
		private const int MASTER_X = 20;
		private const int MASTER_Y = 52;
		private const int MASTER_WIDTH = 185;
		private const int MASTER_INDENT = 15;
		private const int MASTER_ROW_HEIGHT = 40; // Card plus gap
		private const int MASTER_CARD_GAP = 4;
		private const int MASTER_CARD_BACKGROUND = 2620;

		// Detail (item list) column
		private const int DETAIL_X = 225;
		private const int DETAIL_Y = 60;
		private const int DETAIL_COLUMNS = 2;
		private const int DETAIL_ROWS = 10;
		private const int DETAIL_COLUMN_WIDTH = 235;
		private const int DETAIL_ROW_HEIGHT = 35;
		private const int ITEMS_PER_PAGE = DETAIL_COLUMNS * DETAIL_ROWS;

		private const int BUTTON_INTRO = 1;
		private const int BUTTON_CONTENTS = 2;
		private const int BUTTON_PREV_PAGE = 3;
		private const int BUTTON_NEXT_PAGE = 4;
		private const int BUTTON_CATEGORY_BASE = 1000; // + RelicCategory.Id
		private const int BUTTON_RELIC_BASE = 2000; // + RelicEntry.Id

		private readonly ManualOfItems m_Book;
		private readonly RelicView m_View;
		private readonly RelicCategory m_Selected; // null when nothing is selected
		private readonly int m_Page;

		public RelicBoxGump(Mobile from, ManualOfItems relicBox) : this(from, relicBox, RelicView.Intro, null, 0)
		{
		}

		public RelicBoxGump(Mobile from, ManualOfItems relicBox, RelicView view, RelicCategory selected, int page) : base(50, 50)
		{
			m_Book = relicBox;
			m_View = view;
			m_Selected = selected;
			m_Page = page;

			this.Closable = true;
			this.Disposable = true;
			this.Dragable = true;
			this.Resizable = false;

			AddPage(0);
			AddImage(0, 0, 7055, Server.Misc.PlayerSettings.GetGumpHue(from));

			TextDefinition.AddHtmlText(this, 61, 12, 579, 20, "<CENTER>MAGICAL RELIC CHEST</CENTER>", TEXT_COLOR);
			switch (view)
			{
				case RelicView.Contents: AddContents(); break;
				default: AddIntro(); break;
			}
		}

		private void AddText(int x, int y, int width, string text)
		{
			TextDefinition.AddHtmlText(this, x, y, width, 20, text, TEXT_COLOR);
		}

		private void AddIntro()
		{
			TextDefinition.AddHtmlText(this, 13, 52, 681, 364, "You have obtained a chest with powerful items of your choice. You are able to select as many items as the chest has charges. Once the charges are used up, the chest will vanish. When you make a selection, the item will appear in your pack. Some chests provide additional attributes to items such as slayer properties or skill enhancements. Each item will appear with a number of points you can spend to enhance your item. This allows you to tailor the item to suit your style. To begin, single click the items and select 'Enchant'. A menu will appear that you can choose which attributes you want the item to have. Be careful, as you cannot change an attribute once you select it.", TEXT_COLOR);
			AddButton(668, 425, 4005, 4005, BUTTON_CONTENTS, GumpButtonType.Reply, 0);
		}

		private void AddContents()
		{
			AddButton(668, 9, 4017, 4017, BUTTON_INTRO, GumpButtonType.Reply, 0);

			AddMaster();
			AddDetail();
		}

		/// <summary>
		/// Category tree, narrowed to one level. With nothing selected it lists the top categories.
		/// Otherwise it lists the selection's parents for navigating back, then the selection's
		/// children, or its siblings when it has none. "All Categories" returns to the top.
		/// </summary>
		private void AddMaster()
		{
			RelicCategory listed = RelicTree.Root;
			var parents = new List<RelicCategory>();
			int y = MASTER_Y;

			if (m_Selected != null)
			{
				MasterDetailGumpUtilities.AddBackButton(this, MASTER_X, MASTER_Y - 5, MASTER_WIDTH, BUTTON_CONTENTS, "All Categories", TEXT_COLOR);
				y += 28;

				listed = m_Selected.HasChildren ? m_Selected : m_Selected.Parent;
				for (RelicCategory category = listed; category != RelicTree.Root; category = category.Parent)
					parents.Insert(0, category);
			}

			for (int depth = 0; depth < parents.Count; depth++)
			{
				AddCategoryCard(parents[depth], depth, y);
				y += MASTER_ROW_HEIGHT;
			}

			foreach (RelicCategory child in listed.Children)
			{
				AddCategoryCard(child, parents.Count, y);
				y += MASTER_ROW_HEIGHT;
			}
		}

		private void AddCategoryCard(RelicCategory category, int depth, int y)
		{
			int x = MASTER_X + (depth * MASTER_INDENT);
			int width = MASTER_WIDTH - (depth * MASTER_INDENT);
			int cardHeight = MASTER_ROW_HEIGHT - MASTER_CARD_GAP;
			int textOffset = (cardHeight - 18) / 2;
			int button = BUTTON_CATEGORY_BASE + category.Id;
			bool selected = category == m_Selected;

			GumpUtilities.AddClickableCard(this, x, y, width, cardHeight, MASTER_CARD_BACKGROUND, button, true);
			if (!selected) AddOnClick(button, GumpButtonType.Reply, 0);

			if (selected) AddImage(x + 6, y + textOffset + 3, RADIO_ON);
			else AddButton(x + 6, y + textOffset + 3, RADIO_OFF, RADIO_OFF, button, GumpButtonType.Reply, 0);

			TextDefinition.AddHtmlText(this, x + 22, y + textOffset, width - 24, 20, category.Name + " (" + category.Relics.Count + ")", selected ? SELECTED_COLOR : TEXT_COLOR);
		}

		private void AddDetail()
		{
			if (m_Selected == null)
			{
				AddText(DETAIL_X, MASTER_Y, DETAIL_COLUMN_WIDTH * 2, "Select a category on the left to see its relics.");
				return;
			}

			List<RelicEntry> relics = m_Selected.Relics;
			int pages = MasterDetailGumpUtilities.GetPageCount(relics.Count, ITEMS_PER_PAGE);
			GumpUtilities.AddPager(this, m_Page, pages, DETAIL_X, 668, 425, BUTTON_PREV_PAGE, BUTTON_NEXT_PAGE, TEXT_COLOR);

			MasterDetailGumpUtilities.AddPagedGrid(this, relics, m_Page, DETAIL_X, DETAIL_Y, DETAIL_COLUMNS, DETAIL_ROWS, DETAIL_COLUMN_WIDTH, DETAIL_ROW_HEIGHT,
				(relic, x, y) =>
				{
					AddButton(x, y, 4005, 4005, BUTTON_RELIC_BASE + relic.Id, GumpButtonType.Reply, 0);
					AddText(x + 30, y + 3, DETAIL_COLUMN_WIDTH - 25, relic.Name);
				});
		}

		private void SendView(Mobile from, RelicView view, RelicCategory selected, int page)
		{
			from.SendGump(new RelicBoxGump(from, m_Book, view, selected, page));
		}

		public override void OnResponse(NetState state, RelayInfo info)
		{
			Mobile from = state.Mobile;
			int button = info.ButtonID;

			from.SendSound(0x4A);

			if (button == 0 || m_Book.Deleted)
				return;

			int categoryId = button - BUTTON_CATEGORY_BASE;
			int relicId = button - BUTTON_RELIC_BASE;

			if (button == BUTTON_INTRO)
			{
				SendView(from, RelicView.Intro, null, 0);
			}
			else if (button == BUTTON_CONTENTS)
			{
				SendView(from, RelicView.Contents, null, 0);
			}
			else if (m_View != RelicView.Contents)
			{
				return;
			}
			else if (0 <= categoryId && categoryId < RelicTree.Categories.Count)
			{
				SendView(from, RelicView.Contents, RelicTree.Categories[categoryId], 0);
			}
			else if (m_Selected == null)
			{
				return;
			}
			else if (button == BUTTON_PREV_PAGE || button == BUTTON_NEXT_PAGE)
			{
				int pages = MasterDetailGumpUtilities.GetPageCount(m_Selected.Relics.Count, ITEMS_PER_PAGE);
				SendView(from, RelicView.Contents, m_Selected, GumpUtilities.TurnPage(m_Page, pages, button == BUTTON_NEXT_PAGE));
			}
			else if (0 <= relicId && relicId < RelicTree.Relics.Count && m_Selected.Relics.Contains(RelicTree.Relics[relicId]))
			{
				SelectItem(from, RelicTree.Relics[relicId]);
			}
		}

		private void SelectItem(Mobile from, RelicEntry entry)
		{
			string sArty = entry.Name;
			if (m_Book.m_Extra != "" && m_Book.m_Extra != null) { sArty = sArty + " " + m_Book.m_Extra; }

			var tempItem = GenerateItem(entry.Type, sArty, from);
			if (tempItem == null)
			{
				from.SendMessage("You cannot generate this item.");
				return;
			}

			tempItem.Delete();

			var gump = new ItemConfirmationGump((PlayerMobile)from, tempItem, true,
				"Is this the item you would like to choose?",
				() =>
				{
					if (0 < m_Book.m_Charges)
					{
						var reward = GenerateItem(entry.Type, sArty, from);
						if (reward is IGiftable)
						{
							var gift = (IGiftable)reward;
							gift.Owner = m_Book.m_Owner ?? from;
							gift.Gifter = m_Book.m_FromWho;
							gift.How = m_Book.m_HowGiven;
							gift.Points = m_Book.Points;
						}

						from.AddToBackpack(reward);
						string sMessage = "You now have the " + sArty + ".";
						from.SendMessage(sMessage);
						from.PlaySound(0x1FA);

						m_Book.m_Charges--;
						m_Book.InvalidateProperties();
					}

					if (m_Book.m_Charges < 1)
					{
						m_Book.Delete();
					}
				},
				() =>
				{
					if (m_Book.Deleted) return;

					SendView(from, RelicView.Contents, m_Selected, m_Page);
				}
			);
			from.CloseGump(typeof(ItemConfirmationGump));
			from.SendGump(gump);
		}

		private Item GenerateItem(Type type, string sArty, Mobile from)
		{
			Item reward = null;
			try
			{
				reward = Activator.CreateInstance(type) as Item;

				reward.Name = sArty;
				reward.Hue = m_Book.Hue > 0 ? m_Book.Hue : Utility.RandomColor(0);

				m_Book.ApplyBonuses(reward);

				return reward;
			}
			catch (Exception e)
			{
				if (reward != null) reward.Delete();

				Console.WriteLine("Failed to generate relic item. Type ({0}) for Arty ({1}).", type, sArty);
				return null;
			}
		}
	}
}
