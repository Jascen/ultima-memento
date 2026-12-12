using System.Collections.Generic;
using Server.Items;

namespace Server.Collectibles
{
	internal static partial class CollectionLogCatalog
	{
		private static List<CollectionEntry> GetWallTrophies()
		{
			return new List<CollectionEntry>
			{
				new CollectionEntry(
					name: "Decorative Shield I",
					itemID: 0x156C,
					aliases: new[] { 0x156D } ),

				new CollectionEntry(
					name: "Decorative Shield II",
					itemID: 0x156E,
					aliases: new[] { 0x156F } ),

				new CollectionEntry(
					name: "Decorative Shield III",
					itemID: 0x1570,
					aliases: new[] { 0x1571 } ),

				new CollectionEntry(
					name: "Decorative Shield IV",
					itemID: 0x1572,
					aliases: new[] { 0x1573 } ),

				new CollectionEntry(
					name: "Decorative Shield V",
					itemID: 0x1574,
					aliases: new[] { 0x1575 } ),

				new CollectionEntry(
					name: "Decorative Shield VI",
					itemID: 0x1576,
					aliases: new[] { 0x1577 } ),

				new CollectionEntry(
					name: "Decorative Shield VII",
					itemID: 0x1578,
					aliases: new[] { 0x1579 } ),

				new CollectionEntry(
					name: "Decorative Shield VIII",
					itemID: 0x157A,
					aliases: new[] { 0x157B } ),

				new CollectionEntry(
					name: "Decorative Shield IX",
					itemID: 0x157C,
					aliases: new[] { 0x157D } ),

				new CollectionEntry(
					name: "Decorative Shield X",
					itemID: 0x157E,
					aliases: new[] { 0x157F } ),

				new CollectionEntry(
					name: "Decorative Shield XI",
					itemID: 0x1580,
					aliases: new[] { 0x1581 } ),

				new CollectionEntry(
					name: "Shield with Swords I",
					itemID: 0x1582,
					aliases: new[] { 0x1583, 0x1634, 0x1635 } ),

				new CollectionEntry(
					name: "Shield with Swords II",
					itemID: 0x1584,
					aliases: new[] { 0x1585, 0x1636, 0x1637 } ),

				new CollectionEntry(
					name: "Wall Bow",
					itemID: 0x155C,
					aliases: new[] { 0x155D, 0x155E, 0x155F } ),

				new CollectionEntry(
					name: "Wall Axe",
					itemID: 0x1560,
					aliases: new[] { 0x1561, 0x1562, 0x1563 } ),

				new CollectionEntry(
					name: "Wall Sword",
					itemID: 0x1564,
					aliases: new[] { 0x1565, 0x1566, 0x1567 },
					preview: new[]
					{
						Tile( graphic: 0x1564 ),
						Tile( graphic: 0x1565, x: 22, y: 11 )
					} ),

				new CollectionEntry(
					name: "Wall Double Axe",
					itemID: 0x1568,
					aliases: new[] { 0x1569, 0x156A, 0x156B },
					preview: new[]
					{
						Tile( graphic: 0x1568 ),
						Tile( graphic: 0x1569, x: 22, y: 7 )
					} ),

				new CollectionEntry(
					name: "Mounted Pixie (Green)",
					itemID: 0x2A71,
					aliases: new[] { 0x2A72 } )
				{
					InstallationTypes = new[] { typeof( MountedPixieGreenDeed ), typeof( MountedPixieGreenAddon ) }
				},

				new CollectionEntry(
					name: "Mounted Pixie (Orange)",
					itemID: 0x2A73,
					aliases: new[] { 0x2A74 } )
				{
					InstallationTypes = new[] { typeof( MountedPixieOrangeDeed ), typeof( MountedPixieOrangeAddon ) }
				},

				new CollectionEntry(
					name: "Mounted Pixie (Blue)",
					itemID: 0x2A75,
					aliases: new[] { 0x2A76 } )
				{
					InstallationTypes = new[] { typeof( MountedPixieBlueDeed ), typeof( MountedPixieBlueAddon ) }
				},

				new CollectionEntry(
					name: "Mounted Pixie (Lime)",
					itemID: 0x2A77,
					aliases: new[] { 0x2A78 } )
				{
					InstallationTypes = new[] { typeof( MountedPixieLimeDeed ), typeof( MountedPixieLimeAddon ) }
				},

				new CollectionEntry(
					name: "Mounted Pixie (White)",
					itemID: 0x2A79,
					aliases: new[] { 0x2A7A } )
				{
					InstallationTypes = new[] { typeof( MountedPixieWhiteDeed ), typeof( MountedPixieWhiteAddon ) }
				},

				new CollectionEntry(
					name: "Haunted Mirror",
					itemID: 0x2A7B,
					aliases: new[] { 0x2A7D } )
				{
					InstallationTypes = new[] { typeof( HaunterMirrorDeed ), typeof( HaunterMirrorAddon ) }
				},
			};
		}
	}
}
