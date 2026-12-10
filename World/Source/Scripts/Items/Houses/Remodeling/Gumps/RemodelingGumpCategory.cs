using System.Collections.Generic;

namespace Server.Remodeling
{
	/// <summary>
	/// A named list of entries, shown in the order they were registered.
	/// </summary>
	public class RemodelingGumpCategory
    {
        public readonly string Name;

        private readonly List<RemodelingGumpEntry> m_Entries = new List<RemodelingGumpEntry>();
        public List<RemodelingGumpEntry> Entries
        {
            get { return m_Entries; }
        }

        public RemodelingGumpCategory(string name)
        {
            Name = name;
        }

        public void AddEntry(RemodelingGumpEntry entry)
        {
            Entries.Add(entry);
        }

        public RemodelingGumpEntry GetEntry(int itemID)
        {
            foreach (RemodelingGumpEntry entry in Entries)
            {
                if (entry.ItemID == itemID)
                {
                    return entry;
                }
            }

            return null;
        }

        /// <summary>
        /// The entry with this ItemID and title: entries can share an ItemID, such as tile 65, the stone well and the brick corner wall.
        /// </summary>
        public RemodelingGumpEntry GetEntry(int itemID, string title)
        {
            foreach (RemodelingGumpEntry entry in Entries)
            {
                if (entry.ItemID == itemID && entry.Title == title)
                {
                    return entry;
                }
            }

            return null;
        }
    }
}
