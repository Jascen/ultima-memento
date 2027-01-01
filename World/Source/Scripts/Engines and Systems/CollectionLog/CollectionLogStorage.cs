using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Server.Accounting;

namespace Server.Collectibles
{
	internal static class CollectionLogStorage
	{
		private const string TagName = "CollectionLog";
		internal const string DateFormat = "yyyy-MM-dd";

		public static Dictionary<int, DateTime?> GetRecords( Account account )
		{
			var records = new Dictionary<int, DateTime?>();
			string raw = account == null ? null : account.GetTag( TagName );
			if ( string.IsNullOrEmpty( raw ) )
				return records;

			foreach ( string piece in raw.Split( ',' ) )
			{
				string[] fields = piece.Split( '|' );
				int id;
				if ( !int.TryParse( fields[0], out id ) )
					continue;

				int canonical = CollectionLogCatalog.Resolve( id );
				if ( canonical >= 0 )
					id = canonical;

				DateTime date;
				DateTime? previous;
				bool known = records.TryGetValue( id, out previous );
				if ( fields.Length == 2 && DateTime.TryParseExact( fields[1], DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out date ) )
				{
					if ( !previous.HasValue || date < previous.Value )
						records[id] = date;
				}
				else if ( !known )
					records[id] = null; // Legacy credit without a recorded date.
			}

			return records;
		}

		internal static void SaveRecords( Account account, Dictionary<int, DateTime?> records )
		{
			account.SetTag( TagName, string.Join( ",", records.Select( FormatRecord ) ) );
		}

		private static string FormatRecord( KeyValuePair<int, DateTime?> record )
		{
			string id = record.Key.ToString( CultureInfo.InvariantCulture );
			if ( !record.Value.HasValue )
				return id;

			return id + "|" + record.Value.Value.ToString( DateFormat, CultureInfo.InvariantCulture );
		}
	}
}
