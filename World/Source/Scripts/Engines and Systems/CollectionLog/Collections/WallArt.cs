using System.Collections.Generic;
using Server.Items;

namespace Server.Collectibles
{
	internal static partial class CollectionLogCatalog
	{
		private static List<CollectionEntry> GetWallArt()
		{
			return new List<CollectionEntry>
			{
				new CollectionEntry(
					name: "Tapestry I",
					itemID: 0x0EAA,
					aliases: new[] { 0x0EAB },
					preview: new[]
					{
						Tile( graphic: 0x0EAA ),
						Tile( graphic: 0x0EAB, x: 22, y: 22 )
					} ),

				new CollectionEntry(
					name: "Tapestry II",
					itemID: 0x0EAC,
					aliases: new[] { 0x0EAD, 0x0EAE, 0x0EAF },
					preview: new[]
					{
						Tile( graphic: 0x0EAC ),
						Tile( graphic: 0x0EAD, x: 22, y: 22 )
					} ),

				new CollectionEntry(
					name: "Tapestry III",
					itemID: 0x0FD6,
					aliases: new[] { 0x0FD5, 0x0FD7, 0x0FD8 },
					preview: new[]
					{
						Tile( graphic: 0x0FD5 ),
						Tile( graphic: 0x0FD6, x: 44, y: 17 )
					} ),

				new CollectionEntry(
					name: "Tapestry IV",
					itemID: 0x0FDA,
					aliases: new[] { 0x0FD9, 0x0FDB, 0x0FDC },
					preview: new[]
					{
						Tile( graphic: 0x0FD9 ),
						Tile( graphic: 0x0FDA, x: 22, y: 27 )
					} )
				{
					InstallationTypes = new[]
					{
						typeof( LightFlowerTapestryEastDeed ), typeof( LightFlowerTapestryEastAddon ),
						typeof( LightFlowerTapestrySouthDeed ), typeof( LightFlowerTapestrySouthAddon )
					}
				},

				new CollectionEntry(
					name: "Tapestry V",
					itemID: 0x0FDE,
					aliases: new[] { 0x0FDD, 0x0FDF, 0x0FE0 },
					preview: new[]
					{
						Tile( graphic: 0x0FDD ),
						Tile( graphic: 0x0FDE, x: 22, y: 25 )
					} )
				{
					InstallationTypes = new[]
					{
						typeof( DarkFlowerTapestryEastDeed ), typeof( DarkFlowerTapestryEastAddon ),
						typeof( DarkFlowerTapestrySouthDeed ), typeof( DarkFlowerTapestrySouthAddon )
					}
				},

				new CollectionEntry(
					name: "Tapestry VI",
					itemID: 0x0FE2,
					aliases: new[] { 0x0FE1, 0x0FE3, 0x0FE4 },
					preview: new[]
					{
						Tile( graphic: 0x0FE1 ),
						Tile( graphic: 0x0FE2, x: 22, y: 21 )
					} ),

				new CollectionEntry(
					name: "Large Painting",
					itemID: 0x0EA0,
					aliases: new[] { 0x03E8 } ),

				new CollectionEntry(
					name: "Woman Portrait",
					itemID: 0x0E9F,
					aliases: new[] { 0x0EC8, 0x0EE7, 0x0EC9, 0x0DDF, 0x03E9, 0x0E5A } ),

				new CollectionEntry(
					name: "Man Portrait",
					itemID: 0x0EA2,
					aliases: new[] { 0x0EA1, 0x0EA3, 0x0EA4 } ),

				new CollectionEntry(
					name: "Lady Portrait",
					itemID: 0x0EA6,
					aliases: new[] { 0x0EA5, 0x0EA7, 0x0EA8, 0x03EA, 0x03EB, 0x03EC, 0x03ED, 0x0DE0, 0x0E11, 0x0E54, 0x0E55 } ),

				new CollectionEntry(
					name: "Disturbing Portrait",
					itemID: 0x2A5D,
					aliases: new[] { 0x2A5E, 0x2A5F, 0x2A60, 0x2A61, 0x2A62, 0x2A63, 0x2A64 } )
				{
					InstallationTypes = new[]
					{
						typeof( AwesomeDisturbingPortraitDeed ), typeof( AwesomeDisturbingPortraitAddon ),
						typeof( DisturbingPortraitDeed ), typeof( DisturbingPortraitAddon )
					}
				},

				new CollectionEntry(
					name: "Unsettling Portrait",
					itemID: 0x2A65,
					aliases: new[] { 0x2A66, 0x2A67, 0x2A68 } )
				{
					InstallationTypes = new[] { typeof( UnsettlingPortraitDeed ), typeof( UnsettlingPortraitAddon ) }
				},

				new CollectionEntry(
					name: "Creepy Portrait",
					itemID: 0x2A69,
					aliases: new[] { 0x2A6A, 0x2A6B, 0x2A6C, 0x2A6D, 0x2A6E, 0x2A6F, 0x2A70 } )
				{
					InstallationTypes = new[] { typeof( CreepyPortraitDeed ), typeof( CreepyPortraitAddon ) }
				},

				new CollectionEntry(
					name: "Ruined Painting",
					itemID: 0x03E7,
					aliases: new[] { 0x0C2C } ),

				new CollectionEntry(
					name: "Virtue Tapestry (Chalice)",
					itemID: 0x1709,
					aliases: new[] { 0x170A } ),

				new CollectionEntry(
					name: "Virtue Tapestry (Scales) 1",
					itemID: 0x172F,
					aliases: new[] { 0x1730 } ),

				new CollectionEntry(
					name: "Virtue Tapestry (Hand)",
					itemID: 0x175B,
					aliases: new[] { 0x175C } ),

				new CollectionEntry(
					name: "Virtue Tapestry (Scales) 2",
					itemID: 0x1770,
					aliases: new[] { 0x1795 } ),

				new CollectionEntry(
					name: "Virtue Tapestry (Heart)",
					itemID: 0x1791,
					aliases: new[] { 0x1792 } ),

				new CollectionEntry(
					name: "Virtue Tapestry (Crook)",
					itemID: 0x1793,
					aliases: new[] { 0x1794 } ),

				new CollectionEntry(
					name: "Virtue Tapestry (Eye)",
					itemID: 0x17B7,
					aliases: new[] { 0x17B8 } ),

				new CollectionEntry(
					name: "Virtue Tapestry (Sword)",
					itemID: 0x17B9,
					aliases: new[] { 0x17BA } ),

				new CollectionEntry(
					name: "Tapestry of Sosaria",
					itemID: 0x234E,
					aliases: new[] { 0x234F } ),

				new CollectionEntry(
					name: "Relic Painting 2",
					itemID: 0x240D,
					aliases: new[] { 0x240E } ),

				new CollectionEntry(
					name: "Relic Painting 3",
					itemID: 0x240F,
					aliases: new[] { 0x2410 } ),

				new CollectionEntry(
					name: "Relic Painting 4",
					itemID: 0x2411,
					aliases: new[] { 0x2412 } ),

				new CollectionEntry(
					name: "Relic Painting 5",
					itemID: 0x2413,
					aliases: new[] { 0x2414 } ),

				new CollectionEntry(
					name: "Relic Painting 6",
					itemID: 0x2415,
					aliases: new[] { 0x2416 } ),

				new CollectionEntry(
					name: "Relic Painting 7",
					itemID: 0x2417,
					aliases: new[] { 0x2418 } ),

				new CollectionEntry(
					name: "Wall Painting",
					itemID: 0x2886,
					aliases: new[] { 0x2887 } ),

				new CollectionEntry(
					name: "Framed Portrait",
					itemID: 0x2A99 ),

				new CollectionEntry(
					name: "Tapestry 1",
					itemID: 0x2D6F,
					aliases: new[] { 0x2D70 } ),

				new CollectionEntry(
					name: "Tapestry 2",
					itemID: 0x2D71,
					aliases: new[] { 0x2D72 } ),

				new CollectionEntry(
					name: "Colorful Tapestry 1",
					itemID: 0x2FF2,
					aliases: new[] { 0x2FF3 } ),

				new CollectionEntry(
					name: "Relic Painting 8",
					itemID: 0x3308,
					aliases: new[] { 0x3E0C } ),

				new CollectionEntry(
					name: "Relic Painting 9",
					itemID: 0x3309,
					aliases: new[] { 0x3E0D } ),

				new CollectionEntry(
					name: "Relic Painting 10",
					itemID: 0x330A,
					aliases: new[] { 0x3E0E } ),

				new CollectionEntry(
					name: "Relic Painting 11",
					itemID: 0x330B,
					aliases: new[] { 0x3E0F } ),

				new CollectionEntry(
					name: "Relic Painting 12",
					itemID: 0x330C,
					aliases: new[] { 0x3E10 } ),

				new CollectionEntry(
					name: "Relic Painting 13",
					itemID: 0x330D,
					aliases: new[] { 0x3E11 } ),

				new CollectionEntry(
					name: "Relic Painting 14",
					itemID: 0x330E,
					aliases: new[] { 0x3E12 } ),

				new CollectionEntry(
					name: "Relic Painting 15",
					itemID: 0x330F,
					aliases: new[] { 0x3E13 } ),

				new CollectionEntry(
					name: "Relic Painting 16",
					itemID: 0x3310,
					aliases: new[] { 0x3E14 } ),

				new CollectionEntry(
					name: "Relic Painting 17",
					itemID: 0x3311,
					aliases: new[] { 0x3E15 } ),

				new CollectionEntry(
					name: "Relic Painting 18",
					itemID: 0x3312,
					aliases: new[] { 0x3E16 } ),

				new CollectionEntry(
					name: "Relic Painting 19",
					itemID: 0x3313,
					aliases: new[] { 0x3E17 } ),

				new CollectionEntry(
					name: "Relic Painting 20",
					itemID: 0x3314,
					aliases: new[] { 0x3E18 } ),

				new CollectionEntry(
					name: "Relic Painting 21",
					itemID: 0x3315,
					aliases: new[] { 0x3E19 } ),

				new CollectionEntry(
					name: "Relic Painting 22",
					itemID: 0x3316,
					aliases: new[] { 0x3E1A } ),

				new CollectionEntry(
					name: "Relic Painting 23",
					itemID: 0x3317,
					aliases: new[] { 0x3E1B } ),

				new CollectionEntry(
					name: "Relic Painting 24",
					itemID: 0x3318,
					aliases: new[] { 0x3E1C } ),

				new CollectionEntry(
					name: "Relic Painting 25",
					itemID: 0x3319,
					aliases: new[] { 0x3E1D } ),

				new CollectionEntry(
					name: "Relic Painting 26",
					itemID: 0x331A,
					aliases: new[] { 0x3E1E } ),

				new CollectionEntry(
					name: "Relic Painting 27",
					itemID: 0x331B,
					aliases: new[] { 0x3E1F } ),

				new CollectionEntry(
					name: "Relic Painting 28",
					itemID: 0x331C,
					aliases: new[] { 0x3E22 } ),

				new CollectionEntry(
					name: "Relic Painting 29",
					itemID: 0x331D,
					aliases: new[] { 0x3E23 } ),

				new CollectionEntry(
					name: "Relic Painting 30",
					itemID: 0x331E,
					aliases: new[] { 0x3E24 } ),

				new CollectionEntry(
					name: "Relic Painting 31",
					itemID: 0x331F,
					aliases: new[] { 0x3E25 } ),

				new CollectionEntry(
					name: "Relic Painting 32",
					itemID: 0x3320,
					aliases: new[] { 0x3E26 } ),

				new CollectionEntry(
					name: "Relic Painting 33",
					itemID: 0x3321,
					aliases: new[] { 0x3DEC } ),

				new CollectionEntry(
					name: "Relic Painting 34",
					itemID: 0x3322,
					aliases: new[] { 0x3DED } ),

				new CollectionEntry(
					name: "Relic Painting 35",
					itemID: 0x3323,
					aliases: new[] { 0x3DEE } ),

				new CollectionEntry(
					name: "Relic Painting 36",
					itemID: 0x3324,
					aliases: new[] { 0x3DEF } ),

				new CollectionEntry(
					name: "Relic Painting 37",
					itemID: 0x3325,
					aliases: new[] { 0x3DF0 } ),

				new CollectionEntry(
					name: "Relic Painting 38",
					itemID: 0x3326,
					aliases: new[] { 0x3DF1 } ),

				new CollectionEntry(
					name: "Relic Painting 39",
					itemID: 0x3327,
					aliases: new[] { 0x3DF2 } ),

				new CollectionEntry(
					name: "Relic Painting 40",
					itemID: 0x3328,
					aliases: new[] { 0x3DF3 } ),

				new CollectionEntry(
					name: "Relic Painting 41",
					itemID: 0x3329,
					aliases: new[] { 0x3DF4 } ),

				new CollectionEntry(
					name: "Relic Painting 42",
					itemID: 0x332A,
					aliases: new[] { 0x3DF5 } ),

				new CollectionEntry(
					name: "Relic Painting 43",
					itemID: 0x332B,
					aliases: new[] { 0x3DF6 } ),

				new CollectionEntry(
					name: "Relic Painting 44",
					itemID: 0x332C,
					aliases: new[] { 0x3DF7 } ),

				new CollectionEntry(
					name: "Relic Painting 45",
					itemID: 0x332D,
					aliases: new[] { 0x3DF8 } ),

				new CollectionEntry(
					name: "Relic Painting 46",
					itemID: 0x332E,
					aliases: new[] { 0x3DF9 } ),

				new CollectionEntry(
					name: "Relic Painting 47",
					itemID: 0x332F,
					aliases: new[] { 0x3DFA } ),

				new CollectionEntry(
					name: "Relic Painting 48",
					itemID: 0x3E20,
					aliases: new[] { 0x3E21 } ),

				new CollectionEntry(
					name: "Small Painting",
					itemID: 0x3F1D ),

				new CollectionEntry(
					name: "Framed Painting",
					itemID: 0x403D,
					aliases: new[] { 0x403E } ),

				new CollectionEntry(
					name: "Wax Painting",
					itemID: 0x42B6 ),

				new CollectionEntry(
					name: "Colorful Tapestry 2",
					itemID: 0x42C4 ),

				new CollectionEntry(
					name: "Shadow Banner",
					itemID: 0x365C,
					aliases: new[] { 0x365D, 0x365E, 0x365F },
					preview: new[]
					{
						Tile( graphic: 0x365D ),
						Tile( graphic: 0x365C, x: 22, y: 15 )
					} )
				{
					InstallationTypes = new[] { typeof( EShadowBannerDeed ), typeof( EShadowBannerAddon ) }
				},

				new CollectionEntry(
					name: "Odyssey Banner",
					itemID: 0x42C9,
					aliases: new[] { 0x42CA } ),

				new CollectionEntry(
					name: "Banner 1",
					itemID: 0x42CB,
					aliases: new[] { 0x42CC } ),

				new CollectionEntry(
					name: "Banner 2",
					itemID: 0x42CD,
					aliases: new[] { 0x42CE } ),

				new CollectionEntry(
					name: "Ruined Tapestry",
					itemID: 0x4699,
					aliases: new[] { 0x469A } ),

				new CollectionEntry(
					name: "Tapestry 3",
					itemID: 0x49A0,
					aliases: new[] { 0x49B4 } ),

				new CollectionEntry(
					name: "Tapestry 4",
					itemID: 0x49A1,
					aliases: new[] { 0x49B9 } ),

				new CollectionEntry(
					name: "Tapestry 5",
					itemID: 0x49A2,
					aliases: new[] { 0x49BF } ),

				new CollectionEntry(
					name: "Tapestry 6",
					itemID: 0x49A3,
					aliases: new[] { 0x49C0 } ),

				new CollectionEntry(
					name: "Tapestry 7",
					itemID: 0x49A7,
					aliases: new[] { 0x49BA } ),

				new CollectionEntry(
					name: "Tapestry 8",
					itemID: 0x49A8,
					aliases: new[] { 0x49B5 } ),

				new CollectionEntry(
					name: "Tapestry 9",
					itemID: 0x49B2,
					aliases: new[] { 0x49BE } ),

				new CollectionEntry(
					name: "Valor Tapestry",
					itemID: 0x49B3,
					aliases: new[] { 0x49BB } ),

				new CollectionEntry(
					name: "Mangar Poster",
					itemID: 0x52FE,
					aliases: new[] { 0x52FF } ),

				new CollectionEntry(
					name: "Ornate Painting 1",
					itemID: 0x532B,
					aliases: new[] { 0x532C } ),

				new CollectionEntry(
					name: "Ornate Painting 2",
					itemID: 0x532D,
					aliases: new[] { 0x532E } ),

				new CollectionEntry(
					name: "Ornate Painting 3",
					itemID: 0x532F,
					aliases: new[] { 0x5330 } ),

				new CollectionEntry(
					name: "Ornate Painting 4",
					itemID: 0x5331,
					aliases: new[] { 0x5332 } ),

				new CollectionEntry(
					name: "Ornate Painting 5",
					itemID: 0x5333,
					aliases: new[] { 0x5334 } ),

				new CollectionEntry(
					name: "Ornate Painting 6",
					itemID: 0x5335,
					aliases: new[] { 0x5336 } ),

				new CollectionEntry(
					name: "Ornate Painting 7",
					itemID: 0x5337,
					aliases: new[] { 0x5338 } ),

				new CollectionEntry(
					name: "Ornate Painting 8",
					itemID: 0x5339,
					aliases: new[] { 0x533A } ),

				new CollectionEntry(
					name: "Ornate Painting 9",
					itemID: 0x533B,
					aliases: new[] { 0x533C } ),

				new CollectionEntry(
					name: "Ornate Painting 10",
					itemID: 0x533D,
					aliases: new[] { 0x533E } ),

				new CollectionEntry(
					name: "Ornate Painting 11",
					itemID: 0x533F,
					aliases: new[] { 0x5340 } ),

				new CollectionEntry(
					name: "Ornate Painting 12",
					itemID: 0x5341,
					aliases: new[] { 0x5342 } ),

				new CollectionEntry(
					name: "Ornate Painting 13",
					itemID: 0x5343,
					aliases: new[] { 0x5344 } ),

				new CollectionEntry(
					name: "Ornate Painting 14",
					itemID: 0x5345,
					aliases: new[] { 0x5346 } ),

				new CollectionEntry(
					name: "Ornate Painting 15",
					itemID: 0x5347,
					aliases: new[] { 0x5348 } ),

				new CollectionEntry(
					name: "Ornate Painting 16",
					itemID: 0x5349,
					aliases: new[] { 0x534A } ),

				new CollectionEntry(
					name: "Relic Painting 49",
					itemID: 0x5377,
					aliases: new[] { 0x5378 } ),

				new CollectionEntry(
					name: "Relic Painting 50",
					itemID: 0x5379,
					aliases: new[] { 0x537A } ),

				new CollectionEntry(
					name: "Relic Painting 51",
					itemID: 0x537B,
					aliases: new[] { 0x537C } ),

				new CollectionEntry(
					name: "Relic Painting 52",
					itemID: 0x537D,
					aliases: new[] { 0x537E } ),

				new CollectionEntry(
					name: "Relic Painting 53",
					itemID: 0x537F,
					aliases: new[] { 0x5380 } ),

				new CollectionEntry(
					name: "Relic Painting 54",
					itemID: 0x5381,
					aliases: new[] { 0x5382 } ),

				new CollectionEntry(
					name: "Relic Painting 55",
					itemID: 0x5383,
					aliases: new[] { 0x5384 } ),

				new CollectionEntry(
					name: "Relic Painting 56",
					itemID: 0x5385,
					aliases: new[] { 0x5386 } ),

				new CollectionEntry(
					name: "Relic Painting 57",
					itemID: 0x5387,
					aliases: new[] { 0x5388 } ),

				new CollectionEntry(
					name: "Relic Painting 58",
					itemID: 0x5389,
					aliases: new[] { 0x538A } ),

				new CollectionEntry(
					name: "Relic Painting 59",
					itemID: 0x538B,
					aliases: new[] { 0x538C } ),

				new CollectionEntry(
					name: "Relic Painting 60",
					itemID: 0x538D,
					aliases: new[] { 0x538E } ),

				new CollectionEntry(
					name: "Relic Painting 61",
					itemID: 0x538F,
					aliases: new[] { 0x5390 } ),
			};
		}
	}
}
