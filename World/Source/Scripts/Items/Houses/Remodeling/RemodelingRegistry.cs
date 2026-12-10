using System.Collections.Generic;

namespace Server.Remodeling
{
	/// <summary>
	/// The catalogue the remodeling tools show: every category from both
	/// registries, in alphabetical order. An item listed by both is shown once. Also looks up the extra
	/// tiles of multi-tile decorations and the facings of stairs, from whichever registry lists them.
	/// </summary>
	public static class RemodelingRegistry
	{
		/// <summary>
		/// The extra tiles to place around this ItemID's anchor, or null when this entry is a single tile.
		/// </summary>
		public static List<RemodelingMultiInfo> GetMultiPieces( int itemID, string title )
		{
			List<RemodelingMultiInfo> infos;
			if ( LawnRegistry.LawnMultiIDs.TryGetValue( itemID, out infos ) && infos != null && Remodeling.IsMultiEntry( LawnRegistry.Categories, itemID, title ) )
				return infos;

			if ( ShantyRegistry.ShantyMultiIDs.TryGetValue( itemID, out infos ) && infos != null && Remodeling.IsMultiEntry( ShantyRegistry.Categories, itemID, title ) )
				return infos;

			return null;
		}

		/// <summary>
		/// The catalogue entry a placed decoration, door or stair was placed from, and the category listing it,
		/// or null when the item was not placed with the remodeling tools.
		/// </summary>
		public static RemodelingGumpEntry FindPlacedEntry( Item placed, out string categoryName )
		{
			categoryName = null;

			var piece = placed as RemodelingPiece;
			if ( piece != null && piece.ParentItem != null )
				placed = piece.ParentItem;

			int entryID, currentID;
			string title;

			var stair = placed as RemodelingStair;
			var decoration = placed as RemodelingItem;
			var door = placed as RemodelingDoor;
			if ( stair != null )
			{
				// A stair's Title is always "stairs"; its entry's title is its Name
				entryID = currentID = stair.DefaultID;
				title = stair.Name;
			}
			else if ( decoration != null )
			{
				entryID = decoration.EntryID;
				currentID = decoration.ItemID;
				title = decoration.Title;
			}
			else if ( door != null )
			{
				entryID = currentID = door.ClosedID;
				title = door.Title;
			}
			else
			{
				return null;
			}

			if ( entryID > 0 )
			{
				foreach ( var category in Categories.Values )
				{
					var entry = category.GetEntry( entryID, title );
					if ( entry != null )
					{
						categoryName = category.Name;
						return entry;
					}
				}
			}

			return FindByTitle( title, currentID, out categoryName );
		}

		/// <summary>
		/// For decorations placed before their entry's ItemID was recorded: the entry with this title whose
		/// ItemID the placed graphic came from. Some entries place a random graphic from a range starting at
		/// their own ItemID, so the closest ItemID at or below the placed one is taken when none matches.
		/// </summary>
		private static RemodelingGumpEntry FindByTitle( string title, int placedID, out string categoryName )
		{
			categoryName = null;
			RemodelingGumpEntry best = null;
			string bestCategory = null;

			foreach ( var category in Categories.Values )
			{
				foreach ( var entry in category.Entries )
				{
					if ( entry.Title != title )
						continue;

					var graphic = entry.ItemID - Remodeling.GroundID( title );
					if ( graphic == placedID )
					{
						categoryName = category.Name;
						return entry;
					}

					var closer = best == null
						|| ( graphic <= placedID && ( best.ItemID > placedID || best.ItemID < graphic ) );
					if ( closer )
					{
						best = entry;
						bestCategory = category.Name;
					}
				}
			}

			categoryName = bestCategory;
			return best;
		}

		/// <summary>
		/// The ItemIDs a stair turns through, starting from the one it was placed as, or null when it is not a stair.
		/// </summary>
		public static int[] GetStairIDs( int defaultID )
		{
			int[] ids;
			if ( LawnRegistry.LawnStairIDGroups.TryGetValue( defaultID, out ids ) || ShantyRegistry.ShantyStairIDGroups.TryGetValue( defaultID, out ids ) )
				return ids;

			return null;
		}

		private static Dictionary<string, RemodelingGumpCategory> m_Categories;

		/// <summary>
		/// The combined categories, built on first use, after both registries are configured.
		/// </summary>
		public static Dictionary<string, RemodelingGumpCategory> Categories
		{
			get
			{
				if ( m_Categories == null )
					m_Categories = Combine( LawnRegistry.Categories, ShantyRegistry.Categories );

				return m_Categories;
			}
		}

		private static Dictionary<string, RemodelingGumpCategory> Combine( params Dictionary<string, RemodelingGumpCategory>[] registries )
		{
			Dictionary<string, RemodelingGumpCategory> merged = new Dictionary<string, RemodelingGumpCategory>();

			foreach ( Dictionary<string, RemodelingGumpCategory> registry in registries )
			{
				foreach ( RemodelingGumpCategory category in registry.Values )
				{
					string name = category.Name;

					RemodelingGumpCategory target;
					if ( !merged.TryGetValue( name, out target ) )
					{
						target = new RemodelingGumpCategory( name );
						merged.Add( name, target );
					}

					foreach ( RemodelingGumpEntry entry in category.Entries )
					{
						if ( target.GetEntry( entry.ItemID ) == null )
							target.AddEntry( entry );
					}
				}
			}

			// Dictionaries list in the order entries were added, so add them sorted
			List<string> names = new List<string>( merged.Keys );
			names.Sort();

			Dictionary<string, RemodelingGumpCategory> sorted = new Dictionary<string, RemodelingGumpCategory>();
			foreach ( string name in names )
				sorted.Add( name, merged[name] );

			return sorted;
		}
	}
}
