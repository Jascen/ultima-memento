using System.Collections.Generic;

namespace Server.Remodeling
{
	/// <summary>
	/// The catalogue both the lawn tools and the remodeling tools show: every category from both
	/// registries, in alphabetical order. An item listed by both is shown once. Each tool still places
	/// with its own rules, inside or outside the house.
	/// </summary>
	public static class RemodelingRegistry
	{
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
