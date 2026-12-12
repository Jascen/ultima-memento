using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace Server.Collectibles
{
	internal sealed class TileComponent
	{
		public int ItemID { get; private set; }
		public int PixelX { get; private set; }
		public int PixelY { get; private set; }

		public TileComponent( int itemID, int dx, int dy )
		{
			ItemID = itemID;
			PixelX = dx;
			PixelY = dy;
		}
	}

	internal sealed class CollectionEntry
	{
		public int ItemID { get; private set; }
		public string Name { get; private set; }
		internal Type[] InstallationTypes { get; set; }
		internal Predicate<Item> AcceptsItem { get; set; }
		public int[] Aliases { get; private set; }
		public Rectangle2D PreviewBounds { get; private set; }
		public TileComponent[] DisplayTiles { get; private set; }

		// The account stores itemID. Aliases share its credit, and preview tiles only control display.
		public CollectionEntry( string name, int itemID, int[] aliases = null, TileComponent[] preview = null )
		{
			ItemID = itemID;
			Name = name;
			Aliases = aliases ?? new int[0];
			DisplayTiles = preview ?? new[] { new TileComponent( itemID, 0, 0 ) };
			PreviewBounds = GetPreviewBounds();
		}

		private Rectangle2D GetPreviewBounds()
		{
			// Offsets align the top-left corners of the individual art.mul sprites.
			Rectangle2D bounds = new Rectangle2D();
			bool first = true;
			foreach ( var tile in DisplayTiles )
			{
				if ( tile.ItemID <= 0 || tile.ItemID >= ItemBounds.Table.Length )
					continue;

				var art = ItemBounds.Table[tile.ItemID];
				var placed = new Rectangle2D( art.X + tile.PixelX, art.Y + tile.PixelY, art.Width, art.Height );
				if ( first )
					bounds = placed;
				else
					bounds.MakeHold( placed );
				first = false;
			}
			return first ? new Rectangle2D( 0, 0, 44, 44 ) : bounds;
		}
	}

	internal sealed class CollectionCategory
	{
		public int ID { get; private set; }
		public string Name { get; private set; }
		public ReadOnlyCollection<CollectionEntry> Entries { get; private set; }

		public CollectionCategory( int id, string name, List<CollectionEntry> entries )
		{
			ID = id;
			Name = name;
			Entries = entries.AsReadOnly();
		}
	}

	internal static partial class CollectionLogCatalog
	{
		private static TileComponent Tile( int graphic, int x = 0, int y = 0 )
		{
			return new TileComponent( graphic, x, y );
		}

		public static readonly ReadOnlyCollection<CollectionCategory> Categories = new List<CollectionCategory>
		{
			new CollectionCategory( id: 1, name: "Wall Art", entries: GetWallArt() ),
			new CollectionCategory( id: 3, name: "Statues", entries: GetStatues() ),
			new CollectionCategory( id: 4, name: "Wall Trophies", entries: GetWallTrophies() ),
			new CollectionCategory( id: 6, name: "Decorations", entries: GetDecorations() ),
			new CollectionCategory( id: 8, name: "Containers & Vessels", entries: GetContainersAndVessels() ),
			new CollectionCategory( id: 9, name: "Pagan Reagents", entries: GetPaganReagents() ),
			new CollectionCategory( id: 10, name: "Flowers & Plants", entries: GetFlowersAndPlants() ),
			new CollectionCategory( id: 11, name: "Cards", entries: GetCards() ),
		}.Where( category => category.Entries.Count > 0 ).ToList().AsReadOnly();

		public static void Initialize()
		{
			// Prepare catalog artwork during shard startup, before the first player opens the log.
			TotalCount = Categories.Sum( category => category.Entries.Count );
		}

		internal static int ResolveInstallation( Item item )
		{
			int id;
			return InstallationIDs.TryGetValue( item.GetType(), out id ) ? id : -1;
		}

		public static int Resolve( Item item )
		{
			int installation = ResolveInstallation( item );
			if ( installation >= 0 )
				return installation;

			CollectionEntry entry;
			if ( !Graphics.TryGetValue( item.ItemID, out entry ) || ( entry.AcceptsItem != null && !entry.AcceptsItem( item ) ) )
				return -1;
			return entry.ItemID;
		}

		private static readonly Dictionary<int, CollectionEntry> Graphics = new Dictionary<int, CollectionEntry>();
		private static readonly Dictionary<Type, int> InstallationIDs = new Dictionary<Type, int>();

		static CollectionLogCatalog()
		{
			var categoryIDs = new HashSet<int>();
			foreach ( var category in Categories )
			{
				if ( category.ID <= 0 || !categoryIDs.Add( category.ID ) )
					throw new InvalidOperationException( "Invalid or duplicate Collection Log category ID for " + category.Name );

				foreach ( var entry in category.Entries )
				{
					RegisterGraphic( entry.ItemID, entry );
					foreach ( int alternate in entry.Aliases )
						RegisterGraphic( alternate, entry );
					if ( entry.InstallationTypes != null )
					{
						foreach ( Type type in entry.InstallationTypes )
						{
							if ( InstallationIDs.ContainsKey( type ) )
								throw new InvalidOperationException( "Duplicate Collection Log installation " + type.Name + " on " + entry.Name );
							InstallationIDs.Add( type, entry.ItemID );
						}
					}
				}
			}
		}

		private static void RegisterGraphic( int graphic, CollectionEntry entry )
		{
			CollectionEntry existing;
			if ( Graphics.TryGetValue( graphic, out existing ) )
				throw new InvalidOperationException( string.Format( "Collection Log graphic 0x{0:X4} occurs on {1} and {2}.", graphic, existing.Name, entry.Name ) );
			Graphics.Add( graphic, entry );
		}

		public static int Resolve( int scannedID )
		{
			CollectionEntry entry;
			return Graphics.TryGetValue( scannedID, out entry ) ? entry.ItemID : -1;
		}

		public static int TotalCount { get; private set; }

		public static CollectionCategory FindCategory( int id )
		{
			return Categories.FirstOrDefault( c => c.ID == id );
		}
	}
}
