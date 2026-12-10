namespace Server.Remodeling
{
    /// <summary>
    /// One item the lawn or remodeling tools can place, as listed in LawnRegistry or ShantyRegistry.
    /// Set once when the registry is built; the remodeling history matches entries by reference.
    /// </summary>
    public class RemodelingGumpEntry
    {
        public readonly int ItemID;
        public readonly string Name;
        public readonly int Price;
        public readonly string Title;

        /// <summary>
        /// Gump art that previews the item, such as one built from several pieces, or 0 when its item graphic does.
        /// </summary>
        public readonly int PreviewImage;
        public readonly RemodelingNotes Notes;

        /// <summary>
        /// A note for this entry alone; shared notes go in Notes instead.
        /// </summary>
        public readonly string Description;

        public RemodelingGumpEntry(int itemID, string name, int price, string title, int previewImage, RemodelingNotes notes, string description)
        {
            ItemID = itemID;
            Name = name;
            Price = price;
            Title = title;
            PreviewImage = previewImage;
            Notes = notes;
            Description = description;
        }

        /// <summary>
        /// The text to show for this entry: its description, or else its notes' text.
        /// </summary>
        public string GetDescription()
        {
            return string.IsNullOrEmpty(Description) ? Remodeling.GetNotesText(Notes) : Description;
        }
    }
}
