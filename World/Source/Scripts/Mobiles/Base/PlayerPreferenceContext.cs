using Server.Engines.Instancing;
using Server.Gumps;

namespace Server.Mobiles
{
	[PropertyObject]
	public class PlayerPreferenceContext
	{
		private const int DefaultDungeonTimeIndex = 1;

		private Difficulty _dungeonDifficulty;
		private int _dungeonSpawnDensity;
		private int _dungeonTimeIndex;

		public PlayerPreferenceContext()
		{
			CharacterWepAbNames = true;
			ColorlessFabricBreakdown = true;
			DungeonDifficulty = Difficulty.Normal;
			DungeonSpawnDensity = DungeonInstanceType.DefaultSpawnDensity;
			DungeonTimeIndex = DefaultDungeonTimeIndex;
			ModernLockpickingEnabled = true;
			ModernRemoveTrapEnabled = true;
			ModernTrackingEnabled = true;
			VendorContainerSellCompactItemsPerPage = VendorContainerSellConfigGump.DefaultVendorContainerSellCompactItemsPerPage;
			VendorContainerSellLargeItemsPerPage = VendorContainerSellConfigGump.DefaultVendorContainerSellLargeItemsPerPage;
			VendorContainerSellSelectionBehavior = VendorContainerSellSelectionBehavior.AsManyAsPossible;
		}

		public PlayerPreferenceContext(GenericReader reader)
		{
			int version = reader.ReadInt();

			DoubleClickID = reader.ReadBool();
			SuppressVendorTooltip = reader.ReadBool();
			SingleAttemptID = reader.ReadBool();
			ColorlessFabricBreakdown = reader.ReadBool();
			CharacterSheath = reader.ReadBool();
			CharacterWepAbNames = reader.ReadBool();
			CharMusical = reader.ReadString();
			WeaponBarOpen = reader.ReadBool();
			IgnoreVendorGoldSafeguard = reader.ReadBool();
			ClassicPoisoning = reader.ReadBool();

			if (1 < version)
			{
				CharacterBarbaric = reader.ReadInt();
				CharacterEvil = reader.ReadBool();
				CharacterLoot = reader.ReadString();
				CharacterOriental = reader.ReadBool();
				ShowGumpImages = version < 8 ? reader.ReadInt() == 1 : reader.ReadBool();
				MagerySpellHue = reader.ReadInt();
				MessageOfTheDay = reader.ReadBool();
				MusicPlaylist = reader.ReadString();
				MyChat = reader.ReadString();
				MyLibrary = reader.ReadString();
				QuickBar = reader.ReadString();
				RegBar = reader.ReadString();
				UsingAncientBook = reader.ReadBool();
			}

			DefaultRunebookSpellType = 2 < version ? (RunebookGump.SpellType)reader.ReadInt() : RunebookGump.SpellType.None;

			DoubleClickToTalk = 3 < version ? reader.ReadBool() : false;

			if (4 < version)
			{
				VendorContainerSellEnabled = reader.ReadBool();
				VendorContainerSellShowItemImages = reader.ReadBool();
				VendorContainerSellCompactItemsPerPage = reader.ReadInt();
				VendorContainerSellLargeItemsPerPage = reader.ReadInt();
				VendorContainerSellSelectionBehavior = (VendorContainerSellSelectionBehavior)reader.ReadInt();
			}
			else
			{
				VendorContainerSellCompactItemsPerPage = VendorContainerSellConfigGump.DefaultVendorContainerSellCompactItemsPerPage;
				VendorContainerSellLargeItemsPerPage = VendorContainerSellConfigGump.DefaultVendorContainerSellLargeItemsPerPage;
				VendorContainerSellSelectionBehavior = VendorContainerSellSelectionBehavior.AsManyAsPossible;
			}

			LegacyCarve = 5 < version ? reader.ReadBool() : false;

			if (6 < version)
			{
				ModernLockpickingEnabled = reader.ReadBool();
				ModernRemoveTrapEnabled = reader.ReadBool();
				ModernLockpickingAutoRetryEnabled = reader.ReadBool();
				ModernRemoveTrapsAutoRetryEnabled = reader.ReadBool();
			}
			else
			{
				ModernLockpickingEnabled = true;
				ModernRemoveTrapEnabled = true;
			}

			SuppressSystemMessages = 8 < version ? reader.ReadBool() : false;
			ModernTrackingEnabled = 9 < version ? reader.ReadBool() : true;
			ItemPreviewUseTooltip = 10 < version ? reader.ReadBool() : true;
			DoubleClickRemoveDecorations = 11 < version ? reader.ReadBool() : false;

			if (12 < version)
			{
				RemodelingAutoCollapseGrid = reader.ReadBool();
				RemodelingShowNames = reader.ReadBool();
			}

			if (13 < version)
			{
				DungeonDifficulty = (Difficulty)reader.ReadInt();
				DungeonSpawnDensity = reader.ReadInt();
				DungeonTimeIndex = reader.ReadInt();
			}
			else
			{
				DungeonDifficulty = Difficulty.Normal;
				DungeonSpawnDensity = DungeonInstanceType.DefaultSpawnDensity;
				DungeonTimeIndex = DefaultDungeonTimeIndex;
			}
		}

		[CommandProperty(AccessLevel.GameMaster)]
		public int CharacterBarbaric { get; set; }

		[CommandProperty(AccessLevel.GameMaster)]
		public bool CharacterEvil { get; set; }

		[CommandProperty(AccessLevel.GameMaster)]
		public string CharacterLoot { get; set; }

		[CommandProperty(AccessLevel.GameMaster)]
		public bool CharacterOriental { get; set; }

		[CommandProperty(AccessLevel.GameMaster)]
		public bool CharacterSheath { get; set; }

		[CommandProperty(AccessLevel.GameMaster)]
		public bool CharacterWepAbNames { get; set; }

		[CommandProperty(AccessLevel.GameMaster)]
		public string CharMusical { get; set; }

		[CommandProperty(AccessLevel.GameMaster)]
		public bool ClassicPoisoning { get; set; }

		[CommandProperty(AccessLevel.GameMaster)]
		public bool ColorlessFabricBreakdown { get; set; }

		[CommandProperty(AccessLevel.GameMaster)]
		public RunebookGump.SpellType DefaultRunebookSpellType { get; set; }

		[CommandProperty(AccessLevel.GameMaster)]
		public bool DoubleClickID { get; set; }

		[CommandProperty(AccessLevel.GameMaster)]
		public bool DoubleClickRemoveDecorations { get; set; }

		[CommandProperty(AccessLevel.GameMaster)]
		public bool DoubleClickToTalk { get; set; }

		[CommandProperty(AccessLevel.GameMaster)]
		public Difficulty DungeonDifficulty
		{
			get { return _dungeonDifficulty; }
			set { _dungeonDifficulty = DungeonInstanceType.ClampDifficulty(value); }
		}

		[CommandProperty(AccessLevel.GameMaster)]
		public int DungeonSpawnDensity
		{
			get { return _dungeonSpawnDensity; }
			set { _dungeonSpawnDensity = DungeonInstanceType.ClampSpawnDensity(value); }
		}

		[CommandProperty(AccessLevel.GameMaster)]
		public int DungeonTimeIndex
		{
			get { return _dungeonTimeIndex; }
			set { _dungeonTimeIndex = DungeonMaster.ClampTimeIndex(value); }
		}

		[CommandProperty(AccessLevel.GameMaster)]
		public bool IgnoreVendorGoldSafeguard { get; set; }

		[CommandProperty(AccessLevel.GameMaster)]
		public bool ItemPreviewUseTooltip { get; set; }

		[CommandProperty(AccessLevel.GameMaster)]
		public bool LegacyCarve { get; set; }

		[CommandProperty(AccessLevel.GameMaster)]
		public int MagerySpellHue { get; set; }

		[CommandProperty(AccessLevel.GameMaster)]
		public bool MessageOfTheDay { get; set; }

		[CommandProperty(AccessLevel.GameMaster)]
		public bool ModernLockpickingAutoRetryEnabled { get; set; }

		[CommandProperty(AccessLevel.GameMaster)]
		public bool ModernLockpickingEnabled { get; set; }

		[CommandProperty(AccessLevel.GameMaster)]
		public bool ModernRemoveTrapEnabled { get; set; }

		[CommandProperty(AccessLevel.GameMaster)]
		public bool ModernRemoveTrapsAutoRetryEnabled { get; set; }

		[CommandProperty(AccessLevel.GameMaster)]
		public bool ModernTrackingEnabled { get; set; }

		[CommandProperty(AccessLevel.GameMaster)]
		public string MusicPlaylist { get; set; }

		[CommandProperty(AccessLevel.GameMaster)]
		public string MyChat { get; set; }

		[CommandProperty(AccessLevel.GameMaster)]
		public string MyLibrary { get; set; }

		[CommandProperty(AccessLevel.GameMaster)]
		public string QuickBar { get; set; }

		[CommandProperty(AccessLevel.GameMaster)]
		public string RegBar { get; set; }

		[CommandProperty(AccessLevel.GameMaster)]
		public bool RemodelingAutoCollapseGrid { get; set; }

		[CommandProperty(AccessLevel.GameMaster)]
		public bool RemodelingShowNames { get; set; }

		[CommandProperty(AccessLevel.GameMaster)]
		public bool ShowGumpImages { get; set; }

		[CommandProperty(AccessLevel.GameMaster)]
		public bool SingleAttemptID { get; set; }

		[CommandProperty(AccessLevel.GameMaster)]
		public bool SuppressSystemMessages { get; set; }

		[CommandProperty(AccessLevel.GameMaster)]
		public bool SuppressVendorTooltip { get; set; }

		[CommandProperty(AccessLevel.GameMaster)]
		public bool UsingAncientBook { get; set; }

		[CommandProperty(AccessLevel.GameMaster)]
		public int VendorContainerSellCompactItemsPerPage { get; set; }

		[CommandProperty(AccessLevel.GameMaster)]
		public bool VendorContainerSellEnabled { get; set; }

		[CommandProperty(AccessLevel.GameMaster)]
		public int VendorContainerSellLargeItemsPerPage { get; set; }

		[CommandProperty(AccessLevel.GameMaster)]
		public VendorContainerSellSelectionBehavior VendorContainerSellSelectionBehavior { get; set; }

		[CommandProperty(AccessLevel.GameMaster)]
		public bool VendorContainerSellShowItemImages { get; set; }

		[CommandProperty(AccessLevel.GameMaster)]
		public bool WeaponBarOpen { get; set; }

		public void Serialize(GenericWriter writer)
		{
			writer.Write(14);

			writer.Write(DoubleClickID);
			writer.Write(SuppressVendorTooltip);
			writer.Write(SingleAttemptID);
			writer.Write(ColorlessFabricBreakdown);
			writer.Write(CharacterSheath);
			writer.Write(CharacterWepAbNames);
			writer.Write(CharMusical);
			writer.Write(WeaponBarOpen);
			writer.Write(IgnoreVendorGoldSafeguard);
			writer.Write(ClassicPoisoning);

			writer.Write(CharacterBarbaric);
			writer.Write(CharacterEvil);
			writer.Write(CharacterLoot);
			writer.Write(CharacterOriental);
			writer.Write(ShowGumpImages);
			writer.Write(MagerySpellHue);
			writer.Write(MessageOfTheDay);
			writer.Write(MusicPlaylist);
			writer.Write(MyChat);
			writer.Write(MyLibrary);
			writer.Write(QuickBar);
			writer.Write(RegBar);
			writer.Write(UsingAncientBook);
			writer.Write((int)DefaultRunebookSpellType);

			writer.Write(DoubleClickToTalk);

			writer.Write(VendorContainerSellEnabled);
			writer.Write(VendorContainerSellShowItemImages);
			writer.Write(VendorContainerSellCompactItemsPerPage);
			writer.Write(VendorContainerSellLargeItemsPerPage);
			writer.Write((int)VendorContainerSellSelectionBehavior);

			writer.Write(LegacyCarve);

			writer.Write(ModernLockpickingEnabled);
			writer.Write(ModernRemoveTrapEnabled);
			writer.Write(ModernLockpickingAutoRetryEnabled);
			writer.Write(ModernRemoveTrapsAutoRetryEnabled);

			writer.Write(SuppressSystemMessages);
			writer.Write(ModernTrackingEnabled);
			writer.Write(ItemPreviewUseTooltip);
			writer.Write(DoubleClickRemoveDecorations);

			writer.Write(RemodelingAutoCollapseGrid);
			writer.Write(RemodelingShowNames);

			writer.Write((int)DungeonDifficulty);
			writer.Write(DungeonSpawnDensity);
			writer.Write(DungeonTimeIndex);
		}
	}
}