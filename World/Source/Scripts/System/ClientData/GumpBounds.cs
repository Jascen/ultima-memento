using System;
using System.IO;
using Server.Commands;

namespace Server.ClientData
{
	/// <summary>
	/// Width and height of each gump art image, which the server cannot otherwise know. Like
	/// Data/Bounds.bin for item graphics, the table is built from the client's files and shipped with
	/// the server: put the client's Gumpidx.mul in the `Data Files` folder (beside Info) and run
	/// [GenGumpBounds to write Data/GumpBounds.bin.
	/// </summary>
	public static class GumpBounds
	{
		private const string TABLE_PATH = "Data/GumpBounds.bin";
		private const string CLIENT_DATA_FOLDER = "Data Files";
		private const string GUMP_INDEX_FILE = "Gumpidx.mul";
		private const int INDEX_ENTRY_SIZE = 12; // lookup, length, extra (width << 16 | height)

		private static short[] m_Widths;
		private static short[] m_Heights;
		private static bool m_Loaded;

		public static void Initialize()
		{
			CommandSystem.Register( "GenGumpBounds", AccessLevel.Administrator, new CommandEventHandler( GenGumpBounds_OnCommand ) );
		}

		/// <summary>
		/// The size of a gump image, or false when the table is missing or has no such image.
		/// </summary>
		public static bool TryGetSize( int gumpId, out int width, out int height )
		{
			EnsureLoaded();

			width = 0;
			height = 0;

			if ( m_Widths == null || gumpId < 0 || m_Widths.Length <= gumpId )
				return false;

			width = m_Widths[gumpId];
			height = m_Heights[gumpId];
			return 0 < width && 0 < height;
		}

		private static void EnsureLoaded()
		{
			if ( m_Loaded )
				return;

			m_Loaded = true;

			string path = Path.Combine( Core.BaseDirectory, TABLE_PATH );
			if ( !File.Exists( path ) )
				return;

			try
			{
				using ( BinaryReader reader = new BinaryReader( File.OpenRead( path ) ) )
				{
					int count = (int)( reader.BaseStream.Length / 4 );
					short[] widths = new short[count];
					short[] heights = new short[count];

					for ( int i = 0; i < count; i++ )
					{
						widths[i] = reader.ReadInt16();
						heights[i] = reader.ReadInt16();
					}

					m_Widths = widths;
					m_Heights = heights;
				}
			}
			catch ( Exception e )
			{
				Console.WriteLine( "GumpBounds: could not read {0}: {1}", path, e.Message );
			}
		}

		[Usage( "GenGumpBounds" )]
		[Description( "Reads gump image sizes from the client's Gumpidx.mul in the `Data Files` folder and writes Data/GumpBounds.bin." )]
		private static void GenGumpBounds_OnCommand( CommandEventArgs e )
		{
			string folder = Path.Combine( Core.BaseDirectory, CLIENT_DATA_FOLDER );
			string indexPath = FindFile( folder, GUMP_INDEX_FILE );
			if ( indexPath == null )
			{
				e.Mobile.SendMessage( "{0} was not found in {1}.", GUMP_INDEX_FILE, folder );
				return;
			}

			string tablePath = Path.Combine( Core.BaseDirectory, TABLE_PATH );
			int images;
			try
			{
				images = WriteTable( indexPath, tablePath );
			}
			catch ( Exception ex )
			{
				e.Mobile.SendMessage( "Could not build gump bounds: {0}", ex.Message );
				return;
			}

			m_Loaded = false;
			m_Widths = null;
			m_Heights = null;

			e.Mobile.SendMessage( "Wrote the sizes of {0} gump images to {1}.", images, TABLE_PATH );
		}

		/// <summary>
		/// Copies each image's size out of the gump index. Returns how many images it has.
		/// </summary>
		private static int WriteTable( string indexPath, string tablePath )
		{
			int images = 0;

			using ( BinaryReader index = new BinaryReader( File.OpenRead( indexPath ) ) )
			using ( BinaryWriter table = new BinaryWriter( File.Create( tablePath ) ) )
			{
				long count = index.BaseStream.Length / INDEX_ENTRY_SIZE;
				for ( long i = 0; i < count; i++ )
				{
					int lookup = index.ReadInt32();
					int length = index.ReadInt32();
					int extra = index.ReadInt32();

					short width = 0;
					short height = 0;
					if ( 0 <= lookup && 0 < length )
					{
						width = (short)( ( extra >> 16 ) & 0xFFFF );
						height = (short)( extra & 0xFFFF );
						images++;
					}

					table.Write( width );
					table.Write( height );
				}
			}

			return images;
		}

		/// <summary>
		/// A file in the folder whose name matches, ignoring case, or null.
		/// </summary>
		private static string FindFile( string folder, string name )
		{
			if ( !Directory.Exists( folder ) )
				return null;

			foreach ( string path in Directory.GetFiles( folder ) )
			{
				if ( String.Equals( Path.GetFileName( path ), name, StringComparison.OrdinalIgnoreCase ) )
					return path;
			}

			return null;
		}
	}
}
