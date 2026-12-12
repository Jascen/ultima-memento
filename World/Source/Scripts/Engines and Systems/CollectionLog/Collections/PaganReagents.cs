using System.Collections.Generic;

namespace Server.Collectibles
{
	internal static partial class CollectionLogCatalog
	{
		private static List<CollectionEntry> GetPaganReagents()
		{
			return new List<CollectionEntry>
			{
				new CollectionEntry(
					name: "Blackmoor",
					itemID: 0x0F79 ),

				new CollectionEntry(
					name: "Bloodspawn",
					itemID: 0x0F7C ),

				new CollectionEntry(
					name: "Brimstone",
					itemID: 0x0F7F ),

				new CollectionEntry(
					name: "Dragon's Blood I",
					itemID: 0x4077 ),

				new CollectionEntry(
					name: "Dragon's Blood II",
					itemID: 0x0F82 ),

				new CollectionEntry(
					name: "Eye of Newt",
					itemID: 0x0F87 ),

				new CollectionEntry(
					name: "Garlic",
					itemID: 0x18E1,
					aliases: new[] { 0x18E2 } ),

				new CollectionEntry(
					name: "Garlic Bulb",
					itemID: 0x18E3,
					aliases: new[] { 0x18E4 } ),

				new CollectionEntry(
					name: "Ginseng",
					itemID: 0x18E9,
					aliases: new[] { 0x18EA } ),

				new CollectionEntry(
					name: "Ginseng Root",
					itemID: 0x18EB,
					aliases: new[] { 0x18EC } ),

				new CollectionEntry(
					name: "Mandrake",
					itemID: 0x18DF,
					aliases: new[] { 0x18E0 } ),

				new CollectionEntry(
					name: "Mandrake Root",
					itemID: 0x18DD,
					aliases: new[] { 0x18DE } ),

				new CollectionEntry(
					name: "Nightshade",
					itemID: 0x18E5,
					aliases: new[] { 0x18E6, 0x18E7 } ),

				new CollectionEntry(
					name: "Obsidian",
					itemID: 0x0F89 ),

				new CollectionEntry(
					name: "Pumice",
					itemID: 0x0F8B ),

				new CollectionEntry(
					name: "Wyrm's Heart",
					itemID: 0x0F91 ),
			};
		}
	}
}
