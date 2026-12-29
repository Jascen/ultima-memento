using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Server.Engines.Avatar
{
	/// <summary>
	/// Holds old death files in a single file, as every world save backs up each file in the Saves folder.
	/// The files are kept byte for byte, since the version a death was saved with is meaningful.
	/// </summary>
	public static class DeathArchive
	{
		private const string ARCHIVE_PATH = "Saves//Player//AvatarDeaths.bin";
		private const string DEATHS_PATH = "Saves//Player//AvatarDeaths//";
		private const string TEMP_PATH = ARCHIVE_PATH + ".tmp";

		/// <summary>
		/// Moves every death file into the archive. The files are only deleted once the new archive has been read back.
		/// </summary>
		public static int Compact(out int total)
		{
			var entries = Read();
			var paths = Directory.Exists(DEATHS_PATH) ? Directory.GetFiles(DEATHS_PATH, "*.bin") : new string[0];
			total = entries.Count;
			if (paths.Length == 0) return 0;

			foreach (var path in paths)
			{
				var entry = new Entry
				{
					FileName = Path.GetFileName(path),
					SavedOn = File.GetLastWriteTimeUtc(path),
					Data = File.ReadAllBytes(path),
				};

				// Already archived if a previous attempt was interrupted before the file was deleted
				if (!entries.Any(x => x.IsSame(entry))) entries.Add(entry);
			}

			// Persistence does not truncate an existing file
			File.Delete(TEMP_PATH);
			Persistence.Serialize(TEMP_PATH, writer => Write(writer, entries));

			var written = Read(TEMP_PATH);
			if (written.Count != entries.Count || !written.Zip(entries, (a, b) => a.IsSame(b)).All(same => same))
				throw new IOException("The new death archive does not match the death files.");

			if (File.Exists(ARCHIVE_PATH))
				File.Replace(TEMP_PATH, ARCHIVE_PATH, null);
			else
				File.Move(TEMP_PATH, ARCHIVE_PATH);

			total = entries.Count;

			foreach (var path in paths)
				File.Delete(path);

			return paths.Length;
		}

		/// <summary>
		/// Loads the archived deaths whose original file name passes the filter
		/// </summary>
		public static List<DeathContext> Load(Func<string, bool> filter)
		{
			var records = new List<DeathContext>();
			List<Entry> entries;

			try
			{
				entries = Read();
			}
			catch (Exception ex)
			{
				Console.WriteLine("Error loading death archive: {0}", ex);
				return records;
			}

			foreach (var entry in entries.Where(x => filter(x.FileName)))
			{
				try
				{
					using (var stream = new MemoryStream(entry.Data))
						records.Add(new DeathContext(new BinaryFileReader(new BinaryReader(stream))));
				}
				catch (Exception ex)
				{
					Console.WriteLine("Error loading archived death {0}: {1}", entry.FileName, ex);
				}
			}

			return records;
		}

		private static List<Entry> Read()
		{
			// Persistence creates files that do not exist
			return File.Exists(ARCHIVE_PATH) ? Read(ARCHIVE_PATH) : new List<Entry>();
		}

		private static List<Entry> Read(string path)
		{
			var entries = new List<Entry>();

			Persistence.Deserialize(path, reader =>
			{
				reader.ReadInt(); // version

				int count = reader.ReadInt();
				for (int i = 0; i < count; i++)
				{
					var entry = new Entry
					{
						FileName = reader.ReadString(),
						SavedOn = new DateTime(reader.ReadLong(), DateTimeKind.Utc),
						Data = new byte[reader.ReadInt()],
					};

					for (int j = 0; j < entry.Data.Length; j++)
						entry.Data[j] = reader.ReadByte();

					entries.Add(entry);
				}
			});

			return entries;
		}

		private static void Write(GenericWriter writer, List<Entry> entries)
		{
			writer.Write(0); // version

			writer.Write(entries.Count);
			foreach (var entry in entries)
			{
				writer.Write(entry.FileName);
				writer.Write(entry.SavedOn.Ticks);
				writer.Write(entry.Data.Length);

				foreach (var value in entry.Data)
					writer.Write(value);
			}
		}

		private class Entry
		{
			public byte[] Data { get; set; }
			public string FileName { get; set; }
			public DateTime SavedOn { get; set; }

			public bool IsSame(Entry other)
			{
				return FileName == other.FileName && SavedOn == other.SavedOn && Data.SequenceEqual(other.Data);
			}
		}
	}
}
