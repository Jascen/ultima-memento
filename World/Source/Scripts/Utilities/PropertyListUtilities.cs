using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Server.Utilities
{
	public static class PropertyListUtilities
	{
		// Matches cliloc argument placeholders such as ~1_val~ or ~2_NAME~
		private static readonly Regex m_Placeholder = new Regex(@"~(\d+)_[^~]*~", RegexOptions.Compiled);

		/// <summary>
		/// Builds the same lines the client shows in the item's tooltip, as plain text. The first line is the name.
		/// </summary>
		public static List<string> GetPropertyLines(Item item)
		{
			var lines = new List<string>();
			if (item == null || item.Deleted) return lines;

			var list = new ObjectPropertyList(item, true);
			item.GetProperties(list);
			item.AppendChildProperties(list);

			foreach (var entry in list.Entries)
			{
				string line = FormatEntry(entry.Key, entry.Value);
				if (!string.IsNullOrEmpty(line))
					lines.Add(line);
			}

			return lines;
		}

		/// <summary>
		/// Builds an HTML block of the item's tooltip lines: the name in titleColor, the rest in textColor.
		/// </summary>
		public static string GetPropertyHtml(Item item, int titleColor, int textColor)
		{
			var lines = GetPropertyLines(item);
			var sb = new StringBuilder();

			for (int i = 0; i < lines.Count; ++i)
			{
				if (i > 0) sb.Append("<BR>");
				sb.Append(TextDefinition.GetColorizedText(lines[i], i == 0 ? titleColor : textColor));
			}

			return sb.ToString();
		}

		private static string FormatEntry(int number, string arguments)
		{
			string template = CliLocTable.Lookup(number);
			string[] args = string.IsNullOrEmpty(arguments) ? new string[0] : arguments.Split('\t');

			// Unknown cliloc: show the arguments rather than nothing at all
			if (template == null)
				return Capitalize(string.Join(" ", Array.ConvertAll(args, ResolveArgument)));

			string text = m_Placeholder.Replace(template, match =>
			{
				int index = int.Parse(match.Groups[1].Value) - 1;
				return index < args.Length ? ResolveArgument(args[index]) : string.Empty;
			});

			return Capitalize(text.Trim());
		}

		// Arguments starting with '#' are themselves cliloc numbers, e.g. "#1044092"
		private static string ResolveArgument(string arg)
		{
			int number;
			if (arg.Length > 1 && arg[0] == '#' && int.TryParse(arg.Substring(1), out number))
				return CliLocTable.Lookup(number) ?? string.Empty;

			return arg;
		}

		private static string Capitalize(string text)
		{
			if (string.IsNullOrEmpty(text) || text[0] == '<') return text;

			return char.ToUpper(text[0]) + text.Substring(1);
		}
	}
}
