using System.Collections.Generic;

namespace Server.Remodeling
{
	/// <summary>
	/// The entries each player most recently placed with the remodeling tools, newest first, for the
	/// gump's recent category. Kept in memory only, so the lists start empty after a restart.
	/// </summary>
	public static class RemodelingHistory
	{
		public const int MAX_ENTRIES = 50;

		private static readonly Dictionary<Mobile, List<RemodelingGumpEntry>> m_Recent = new Dictionary<Mobile, List<RemodelingGumpEntry>>();

		/// <summary>
		/// Moves an entry to the front of the player's list, dropping the oldest past MAX_ENTRIES.
		/// Entries are the registry's own instances, so the same entry is matched by reference.
		/// </summary>
		public static void Record( Mobile from, RemodelingGumpEntry entry )
		{
			List<RemodelingGumpEntry> recent;
			if ( !m_Recent.TryGetValue( from, out recent ) )
				m_Recent[from] = recent = new List<RemodelingGumpEntry>();

			recent.Remove( entry );
			recent.Insert( 0, entry );

			if ( recent.Count > MAX_ENTRIES )
				recent.RemoveRange( MAX_ENTRIES, recent.Count - MAX_ENTRIES );
		}

		/// <summary>
		/// The player's recently placed entries, newest first. Empty when they have placed nothing.
		/// </summary>
		public static List<RemodelingGumpEntry> GetRecent( Mobile from )
		{
			List<RemodelingGumpEntry> recent;
			if ( !m_Recent.TryGetValue( from, out recent ) )
				return new List<RemodelingGumpEntry>();

			return new List<RemodelingGumpEntry>( recent );
		}
	}
}
