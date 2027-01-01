using System.Collections.Generic;
using Server.Items;

namespace Server.Collectibles
{
	internal static partial class CollectionLogCatalog
	{
		private static List<CollectionEntry> GetDecorations()
		{
			return new List<CollectionEntry>
			{
				new CollectionEntry(
					name: "Broken Armoire",
					itemID: 0x3F21,
					aliases: new[] { 0x0C12, 0x0C13 },
					preview: new[] { Tile( graphic: 0x0C12 ) } )
				{
					InstallationTypes = new[] { typeof( BrokenArmoireDeed ), typeof( BrokenArmoireAddon ) }
				},

				new CollectionEntry(
					name: "Broken Bed",
					itemID: 0x3F1E,
					aliases: new[] { 0x1894, 0x1895, 0x1896, 0x1897, 0x1898, 0x1899, 0x189A, 0x189B },
					preview: new[]
					{
						Tile( graphic: 0x1895 ),
						Tile( graphic: 0x1894, x: -22, y: 36 ),
						Tile( graphic: 0x1897, x: 22, y: 41 ),
						Tile( graphic: 0x1896, x: -2, y: 77 )
					} )
				{
					InstallationTypes = new[] { typeof( BrokenBedDeed ), typeof( BrokenBedAddon ) }
				},

				new CollectionEntry(
					name: "Broken Bookcase",
					itemID: 0x3F22,
					aliases: new[] { 0x0C14, 0x0C15 },
					preview: new[] { Tile( graphic: 0x0C14 ) } )
				{
					InstallationTypes = new[] { typeof( BrokenBookcaseDeed ), typeof( BrokenBookcaseAddon ) }
				},

				new CollectionEntry(
					name: "Broken Chest of Drawers",
					itemID: 0x3F23,
					aliases: new[] { 0x0C24, 0x0C25 },
					preview: new[] { Tile( graphic: 0x0C24 ) } )
				{
					InstallationTypes = new[] { typeof( BrokenChestOfDrawersDeed ), typeof( BrokenChestOfDrawersAddon ) }
				},

				new CollectionEntry(
					name: "Broken Covered Chair",
					itemID: 0x3F26,
					aliases: new[] { 0x0C17, 0x0C18 },
					preview: new[] { Tile( graphic: 0x0C17 ) } )
				{
					InstallationTypes = new[] { typeof( BrokenCoveredChairDeed ), typeof( BrokenCoveredChairAddon ) }
				},

				new CollectionEntry(
					name: "Broken Vanity",
					itemID: 0x3F20,
					aliases: new[] { 0x0C20, 0x0C21, 0x0C22, 0x0C23 },
					preview: new[]
					{
						Tile( graphic: 0x0C21 ),
						Tile( graphic: 0x0C20, x: -22, y: 0 )
					} )
				{
					InstallationTypes = new[] { typeof( BrokenVanityDeed ), typeof( BrokenVanityAddon ) }
				},

				new CollectionEntry(
					name: "Broken Fallen / Standing Chair",
					itemID: 0x3F24,
					aliases: new[] { 0x0C1B, 0x0C1C, 0x0C1D, 0x0C1E },
					preview: new[] { Tile( graphic: 0x0C1B ) } )
				{
					InstallationTypes = new[]
					{
						typeof( BrokenFallenChairDeed ), typeof( BrokenFallenChairAddon ),
						typeof( StandingBrokenChairDeed ), typeof( StandingBrokenChairAddon )
					}
				},

				new CollectionEntry(
					name: "Broken Chair (sitting)",
					itemID: 0x0C19,
					aliases: new[] { 0x0C1A } ),

				new CollectionEntry(
					name: "Futon",
					itemID: 0x295C,
					aliases: new[] { 0x295D, 0x295E, 0x295F } ),

				new CollectionEntry(
					name: "Bone Throne",
					itemID: 0x2A58,
					aliases: new[] { 0x2A59 } )
				{
					InstallationTypes = new[] { typeof( BoneThroneDeed ), typeof( BoneThroneAddon ) }
				},

				new CollectionEntry(
					name: "Bone Table",
					itemID: 0x2A5C )
				{
					InstallationTypes = new[] { typeof( BoneTableDeed ), typeof( BoneTableAddon ) }
				},

				new CollectionEntry(
					name: "Bone Couch",
					itemID: 0x2A5A,
					aliases: new[] { 0x2A5B, 0x2A7F, 0x2A80 },
					preview: new[]
					{
						Tile( graphic: 0x2A5B ),
						Tile( graphic: 0x2A5A, x: 19, y: 24 )
					} )
				{
					InstallationTypes = new[] { typeof( BoneCouchDeed ), typeof( BoneCouchAddon ) }
				},

				new CollectionEntry(
					name: "Bed of Nails",
					itemID: 0x2A81,
					aliases: new[] { 0x2A82, 0x2A89, 0x2A8A },
					preview: new[]
					{
						Tile( graphic: 0x2A82 ),
						Tile( graphic: 0x2A81, x: -24, y: 39 )
					} )
				{
					InstallationTypes = new[] { typeof( BedOfNailsDeed ), typeof( BedOfNailsAddon ) }
				},

				new CollectionEntry(
					name: "Spike Column",
					itemID: 0x364C )
				{
					InstallationTypes = new[] { typeof( ESpikeColumnDeed ), typeof( ESpikeColumnAddon ) }
				},

				new CollectionEntry(
					name: "Spike Post",
					itemID: 0x364D,
					aliases: new[] { 0x369C } )
				{
					InstallationTypes = new[]
					{
						typeof( ESpikePostSouthDeed ), typeof( ESpikePostSouthAddon ),
						typeof( ESpikePostEastDeed ), typeof( ESpikePostEastAddon )
					}
				},

				new CollectionEntry(
					name: "Obsidian Rock",
					itemID: 0x364E )
				{
					InstallationTypes = new[] { typeof( EObsidianRockDeed ), typeof( EObsidianRockAddon ) }
				},

				new CollectionEntry(
					name: "Obsidian Pillar",
					itemID: 0x364F )
				{
					InstallationTypes = new[] { typeof( EObsidianPillarDeed ), typeof( EObsidianPillarAddon ) }
				},

				new CollectionEntry(
					name: "Shadow Pillar",
					itemID: 0x3650 )
				{
					InstallationTypes = new[] { typeof( EShadowPillarDeed ), typeof( EShadowPillarAddon ) }
				},

				new CollectionEntry(
					name: "Shadow Altar",
					itemID: 0x365A,
					aliases: new[] { 0x365B, 0x369D, 0x369E },
					preview: new[]
					{
						Tile( graphic: 0x365B ),
						Tile( graphic: 0x365A, x: 22, y: 2 )
					} )
				{
					InstallationTypes = new[] { typeof( EShadowAltarDeed ), typeof( EShadowAltarAddon ) }
				},

				new CollectionEntry(
					name: "Shadow Fire Pit",
					itemID: 0x3654,
					aliases: new[] { 0x3655, 0x3656 },
					preview: new[]
					{
						Tile( graphic: 0x3655 ),
						Tile( graphic: 0x3656, x: 45, y: -1 ),
						Tile( graphic: 0x3654, x: 16, y: -1 )
					} )
				{
					InstallationTypes = new[] { typeof( EShadowFirePitDeed ), typeof( EShadowFirePitAddon ) }
				},

				new CollectionEntry(
					name: "Crossed Shadow Fire Pit",
					itemID: 0x3651,
					aliases: new[] { 0x3652, 0x3653 },
					preview: new[]
					{
						Tile( graphic: 0x3652 ),
						Tile( graphic: 0x3653, x: 45, y: -1 ),
						Tile( graphic: 0x3651, x: 16, y: -1 )
					} )
				{
					InstallationTypes = new[] { typeof( EShadowFirePitCrossDeed ), typeof( EShadowFirePitCrossAddon ) }
				},

				new CollectionEntry(
					name: "Sacrificial Altar",
					itemID: 0x2A9B,
					aliases: new[] { 0x2A9A, 0x2A9C, 0x2A9D },
					preview: new[]
					{
						Tile( graphic: 0x2A9B ),
						Tile( graphic: 0x2A9A, x: 23, y: 32 )
					} )
				{
					InstallationTypes = new[] { typeof( SacrificialAltarDeed ), typeof( SacrificialAltarAddon ) }
				},

				new CollectionEntry(
					name: "Crystal Ball",
					itemID: 0x0E2E ),

				new CollectionEntry(
					name: "Magical Crystal",
					itemID: 0x1F19 ),

				new CollectionEntry(
					name: "Empty Tool Kit",
					itemID: 0x1EB6,
					aliases: new[] { 0x1EB7 } ),

				new CollectionEntry(
					name: "Crossbow Bolts",
					itemID: 0x1BFC ),

				new CollectionEntry(
					name: "Evil Idol Skull",
					itemID: 0x1F18 ),

				new CollectionEntry(
					name: "Skull Pole",
					itemID: 0x2204 ),

				new CollectionEntry(
					name: "Wall of Blood",
					itemID: 0x1D94,
					aliases: new[] { 0x1D95 } ),

				new CollectionEntry(
					name: "Demon Skull",
					itemID: 0x224E,
					aliases: new[] { 0x224F, 0x2250, 0x2251 } ),

				new CollectionEntry(
					name: "Tattered Ancient Mummy Wrapping",
					itemID: 0x0E21 ),

				new CollectionEntry(
					name: "Web",
					itemID: 0x10D7,
					aliases: new[] { 0x10D8, 0x10DD } ),

				new CollectionEntry(
					name: "Dirt Patch",
					itemID: 0x0913 ),

				new CollectionEntry(
					name: "Pier",
					itemID: 0x3486,
					aliases: new[] { 0x348B, 0x03AE } ),

				new CollectionEntry(
					name: "Small Rock",
					itemID: 0x1778 ),

				new CollectionEntry(
					name: "Stone",
					itemID: 0x1363 ),

				new CollectionEntry(
					name: "Stones",
					itemID: 0x1367 ),

				new CollectionEntry(
					name: "Stone Pile",
					itemID: 0x136D ),

				new CollectionEntry(
					name: "Shrine of Skulls",
					itemID: 0x6548 ),

				new CollectionEntry(
					name: "Skull with Candle",
					itemID: 0x1858,
					aliases: new[] { 0x1853, 0x1854, 0x1855, 0x1856, 0x1857, 0x1859, 0x185A } ),

				new CollectionEntry(
					name: "Gothic Candelabra",
					itemID: 0x052D,
					aliases: new[] { 0x052E, 0x1CC0, 0x1CC1, 0x1CC2, 0x1CC3, 0x1CC4, 0x1CC5 } ),

				new CollectionEntry(
					name: "Broken Chair (fallen)",
					itemID: 0x0C10,
					aliases: new[] { 0x0C11 } ),

				new CollectionEntry(
					name: "Gruesome Standard",
					itemID: 0x0428,
					aliases: new[] { 0x0429 } ),

				new CollectionEntry(
					name: "Table Candelabra",
					itemID: 0x0A27,
					aliases: new[] { 0x0B1D, 0x0B1E, 0x0B1F } ),

				new CollectionEntry(
					name: "Standing Candelabra",
					itemID: 0x0A29,
					aliases: new[] { 0x0B26, 0x0B27, 0x0B28 } ),

				new CollectionEntry(
					name: "Winter Beacon",
					itemID: 0x0A18,
					aliases: new[] { 0x0A15, 0x0A16, 0x0A17 } )
				{
					AcceptsItem = item => item is Artifact_ArcticBeacon
				},

				new CollectionEntry(
					name: "Gothic Lamp Post",
					itemID: 0x0B24,
					aliases: new[] { 0x0B25 } ),

				new CollectionEntry(
					name: "Damaged Books",
					itemID: 0x0C16 ),

				new CollectionEntry(
					name: "Broken Clock",
					itemID: 0x0C1F ),

				new CollectionEntry(
					name: "Checkers",
					itemID: 0x0E1A,
					aliases: new[] { 0x0FA4 } ),

				new CollectionEntry(
					name: "Horse Barding",
					itemID: 0x040A ),

				new CollectionEntry(
					name: "Stone Column",
					itemID: 0x0077 ),

				new CollectionEntry(
					name: "Sandstone Column",
					itemID: 0x0196,
					aliases: new[] { 0x0194, 0x0195 } ),

				new CollectionEntry(
					name: "Skull of Baron Almric",
					itemID: 0x0224,
					aliases: new[] { 0x0225 } )
				{
					AcceptsItem = item => item is SkullOfBaronAlmric
				},

				new CollectionEntry(
					name: "Salvaged Anchor",
					itemID: 0x0897,
					aliases: new[] { 0x0898, 0x14F7, 0x14F9 } ),
			};
		}
	}
}
