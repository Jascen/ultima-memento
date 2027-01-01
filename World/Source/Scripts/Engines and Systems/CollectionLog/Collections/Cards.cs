using System.Collections.Generic;

namespace Server.Collectibles
{
	internal static partial class CollectionLogCatalog
	{
		private static List<CollectionEntry> GetCards()
		{
			return new List<CollectionEntry>
			{
				new CollectionEntry(
					name: "Fan of Tarot Cards",
					itemID: 0x12A5,
					aliases: new[] { 0x12A6 } ),

				new CollectionEntry(
					name: "Spread of Tarot Cards",
					itemID: 0x12A7,
					aliases: new[] { 0x12A8 } ),

				new CollectionEntry(
					name: "Hand of Tarot Cards",
					itemID: 0x12A9,
					aliases: new[] { 0x12AA } ),

				new CollectionEntry(
					name: "Deck of Tarot",
					itemID: 0x12AB,
					aliases: new[] { 0x12AC } ),

				new CollectionEntry(
					name: "Playing Cards I",
					itemID: 0x0E15,
					aliases: new[] { 0x0E19 } ),

				new CollectionEntry(
					name: "Playing Cards II",
					itemID: 0x0E16,
					aliases: new[] { 0x0E18 } ),

				new CollectionEntry(
					name: "Single Playing Card",
					itemID: 0x0E17 ),

				new CollectionEntry(
					name: "Playing Cards Deck",
					itemID: 0x0FA2,
					aliases: new[] { 0x0FA3 } ),
			};
		}
	}
}
