using System;
using System.Globalization;
using Server.Misc.Cache;

namespace Server.Items
{
	public class RelicEntry
	{
		private static readonly TextInfo m_TextInfo = new CultureInfo("en-US", false).TextInfo;

		public readonly int Id; // Index into RelicTree.Relics
		public readonly Type Type;
		private readonly string m_NameOverride;
		private string m_Name;

		public RelicEntry(int id, Type type, string nameOverride)
		{
			Id = id;
			Type = type;
			m_NameOverride = nameOverride;
		}

		/// <summary>
		/// The name override, or else the item's own name in title case.
		/// </summary>
		public string Name
		{
			get
			{
				if (m_Name == null)
				{
					ItemSnapshot snapshot = m_NameOverride == null ? ItemSnapshotCache.GetOrCreate(Type) : null;
					m_Name = m_NameOverride ?? (snapshot != null ? m_TextInfo.ToTitleCase(snapshot.Name) : Type.Name);
				}

				return m_Name;
			}
		}
	}
}
