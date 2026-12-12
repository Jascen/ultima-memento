using System.Collections.Generic;
using Server.Items;

namespace Server.Collectibles
{
	internal static partial class CollectionLogCatalog
	{
		private static List<CollectionEntry> GetContainersAndVessels()
		{
			return new List<CollectionEntry>
			{
				new CollectionEntry(
					name: "Closed Barrel",
					itemID: 0x0FAE ),

				new CollectionEntry(
					name: "Unfinished Barrel",
					itemID: 0x1EB5 ),

				new CollectionEntry(
					name: "Water Barrel",
					itemID: 0x0E77,
					aliases: new[] { 0x154D } ),

				new CollectionEntry(
					name: "Bucket",
					itemID: 0x14E0,
					aliases: new[] { 0x2004 } ),

				new CollectionEntry(
					name: "Water Tub",
					itemID: 0x0E83,
					aliases: new[] { 0x0E7B } ),

				new CollectionEntry(
					name: "Huge Water Tub",
					itemID: 0x1519,
					aliases: new[] { 0x1534 } ),

				new CollectionEntry(
					name: "Boxed Evil Decor (bone table shown)",
					itemID: 0x3420,
					aliases: new[] { 0x3425 },
					preview: new[] { Tile( graphic: 0x2A5C ) } )
				{
					InstallationTypes = new[]
					{
						typeof( BoneTableDeed ), typeof( BoneTableAddon ),
						typeof( BoneCouchDeed ), typeof( BoneCouchAddon ),
						typeof( BedOfNailsDeed ), typeof( BedOfNailsAddon ),
						typeof( ESpikeColumnDeed ), typeof( ESpikeColumnAddon ),
						typeof( ESpikePostEastDeed ), typeof( ESpikePostEastAddon ),
						typeof( ESpikePostSouthDeed ), typeof( ESpikePostSouthAddon ),
						typeof( EObsidianPillarDeed ), typeof( EObsidianPillarAddon ),
						typeof( EObsidianRockDeed ), typeof( EObsidianRockAddon ),
						typeof( EShadowAltarDeed ), typeof( EShadowAltarAddon ),
						typeof( EShadowBannerDeed ), typeof( EShadowBannerAddon ),
						typeof( EShadowFirePitDeed ), typeof( EShadowFirePitAddon ),
						typeof( EShadowFirePitCrossDeed ), typeof( EShadowFirePitCrossAddon ),
						typeof( EShadowPillarDeed ), typeof( EShadowPillarAddon )
					}
				},

				new CollectionEntry(
					name: "Artifact Large Vase",
					itemID: 0x0B47 ),

				new CollectionEntry(
					name: "Artifact Vase",
					itemID: 0x0B48 ),

				new CollectionEntry(
					name: "Spittoon",
					itemID: 0x1003 ),

				new CollectionEntry(
					name: "Empty Jar (group)",
					itemID: 0x1005,
					aliases: new[] { 0x0E44, 0x0E45, 0x0E46, 0x0E47 } ),

				new CollectionEntry(
					name: "Full Jar (group)",
					itemID: 0x1006,
					aliases: new[] { 0x0E4A, 0x0E4B } ),

				new CollectionEntry(
					name: "Half-Empty Jar (group)",
					itemID: 0x1007,
					aliases: new[] { 0x0E4C, 0x0E4D, 0x0E4E, 0x0E4F } ),

				new CollectionEntry(
					name: "Candle in a Bottle",
					itemID: 0x657B,
					aliases: new[] { 0x657C, 0x657D } ),

				new CollectionEntry(
					name: "Fireflies",
					itemID: 0x657E,
					aliases: new[] { 0x657F, 0x6580, 0x6581, 0x6582 } ),

				new CollectionEntry(
					name: "Bottled Flowers I",
					itemID: 0x6583 ),

				new CollectionEntry(
					name: "Bottled Flowers II",
					itemID: 0x6584 ),

				new CollectionEntry(
					name: "Bottled Flowers III",
					itemID: 0x6585 ),

				new CollectionEntry(
					name: "Bottled Flowers IV",
					itemID: 0x6586 ),

				new CollectionEntry(
					name: "Skull in a Jar",
					itemID: 0x6587 ),

				new CollectionEntry(
					name: "Vase",
					itemID: 0x0B46 ),

				new CollectionEntry(
					name: "Large Vase",
					itemID: 0x0B45 ),

				new CollectionEntry(
					name: "Stone Planter",
					itemID: 0x44EF ),

				new CollectionEntry(
					name: "Crystalline Flask",
					itemID: 0x2828 ),

				new CollectionEntry(
					name: "Bottle of Liquor",
					itemID: 0x099B,
					aliases: new[] { 0x099C, 0x099D, 0x099E } ),

				new CollectionEntry(
					name: "Gold Goblet",
					itemID: 0x09B3,
					aliases: new[] { 0x09BF } ),

				new CollectionEntry(
					name: "Bloody Water",
					itemID: 0x0E23 )
				{
					AcceptsItem = item => !( item is BloodyPentagramDeed )
				},

				new CollectionEntry(
					name: "Amber Bottle",
					itemID: 0x0E25,
					aliases: new[] { 0x0EFD } ),

				new CollectionEntry(
					name: "Green Square Bottle",
					itemID: 0x0E26,
					aliases: new[] { 0x0EFE } ),

				new CollectionEntry(
					name: "Violet Round Bottle",
					itemID: 0x0E28,
					aliases: new[] { 0x0F00 } ),

				new CollectionEntry(
					name: "Teal Bottle",
					itemID: 0x0E29,
					aliases: new[] { 0x0F01 } ),

				new CollectionEntry(
					name: "Violet Flask",
					itemID: 0x0E2A,
					aliases: new[] { 0x0F02 } ),

				new CollectionEntry(
					name: "Tall Green Bottle",
					itemID: 0x0E2B,
					aliases: new[] { 0x0F03, 0x318E } ),

				new CollectionEntry(
					name: "Small Glass Bottle",
					itemID: 0x0E2C,
					aliases: new[] { 0x0F04, 0x4515 } ),
			};
		}
	}
}
