using System;
using System.Collections.Generic;
using Server.Engines.Plants;

namespace Server.Collectibles
{
	internal static partial class CollectionLogCatalog
	{
		private static List<CollectionEntry> GetFlowersAndPlants()
		{
			var flowers = new List<CollectionEntry>
			{
				new CollectionEntry(
					name: "Wild Flower",
					itemID: 0x18D9,
					aliases: new[] { 0x18DA } ),

				new CollectionEntry(
					name: "Rose of Trinsic",
					itemID: 0x234B,
					aliases: new[] { 0x234C, 0x234D } ),
			};
			foreach ( PlantType type in Enum.GetValues( typeof( PlantType ) ) )
			{
				if ( type == PlantType.HopsSouth )
					continue;

				var info = PlantTypeInfo.GetInfo( type );
				if ( type == PlantType.HopsEast )
				{
					flowers.Add( new CollectionEntry(
						name: "Hops",
						itemID: info.ItemID,
						aliases: new[] { PlantTypeInfo.GetInfo( PlantType.HopsSouth ).ItemID } ) );
					continue;
				}
				string name = Utility.AddSpaces( type.ToString() );
				flowers.Add( new CollectionEntry(
					name: name,
					itemID: info.ItemID ) );
			}
			return flowers;
		}
	}
}
