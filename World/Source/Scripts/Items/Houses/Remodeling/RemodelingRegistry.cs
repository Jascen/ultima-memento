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
