using System;
using System.Collections.Generic;
using Server.Gumps;

namespace Server.Utilities
{
	/// <summary>
	/// How many grid cells a card covers.
	/// </summary>
	public struct GridSpan
	{
		public readonly int Columns;
		public readonly int Rows;

		public GridSpan( int columns, int rows )
		{
			Columns = Math.Max( 1, columns );
			Rows = Math.Max( 1, rows );
		}
	}

	/// <summary>
	/// Building blocks for a master/detail gump. For the master list, loop over your rows and call
	/// GumpUtilities.AddClickableCard for each. For the detail list, use the paged grid and pager here.
	/// </summary>
	public static class MasterDetailGumpUtilities
	{
		/// <summary>
		/// A back button with a label beside it, e.g. "All Categories".
		/// </summary>
		/// <param name="color">RGB888, e.g. 0xcfc990.</param>
		public static void AddBackButton( Gump gump, int x, int y, int width, int buttonId, string label, int color )
		{
			gump.AddButton( x, y, 4014, 4016, buttonId, GumpButtonType.Reply, 0 );
			TextDefinition.AddHtmlText( gump, x + 35, y + 2, width - 35, 20, label, color );
		}

		public static int GetPageCount( int count, int perPage )
		{
			return Math.Max( 1, ( count + perPage - 1 ) / perPage );
		}

		/// <summary>
		/// Draws one page of items, filling each column top to bottom.
		/// </summary>
		/// <param name="addCell">Draws one item at the top left of its cell: item, x, y.</param>
		public static void AddPagedGrid<T>( Gump gump, IList<T> items, int page, int x, int y, int columns, int rows, int columnWidth, int rowHeight,
			Action<T, int, int> addCell )
		{
			int perPage = columns * rows;
			int start = page * perPage;

			for ( int i = 0; i < perPage && start + i < items.Count; i++ )
			{
				int cellX = x + ( ( i / rows ) * columnWidth );
				int cellY = y + ( ( i % rows ) * rowHeight );
				addCell( items[start + i], cellX, cellY );
			}
		}

		/// <summary>
		/// The grid cells an item graphic needs, with padding on every side.
		/// </summary>
		public static GridSpan GetItemSpan( int itemId, int cellWidth, int cellHeight, int padding )
		{
			if ( itemId < 0 || ItemBounds.Table.Length <= itemId )
				return new GridSpan( 1, 1 );

			Rectangle2D bounds = ItemBounds.Table[itemId];
			return GetSpan( bounds.Width, bounds.Height, cellWidth, cellHeight, padding );
		}

		/// <summary>
		/// The grid cells a graphic of this size needs, with padding on every side.
		/// </summary>
		public static GridSpan GetSpan( int width, int height, int cellWidth, int cellHeight, int padding )
		{
			int columns = ( width + ( 2 * padding ) + cellWidth - 1 ) / cellWidth;
			int rows = ( height + ( 2 * padding ) + cellHeight - 1 ) / cellHeight;
			return new GridSpan( columns, rows );
		}

		/// <summary>
		/// The index of the first item on each page of a shelf grid (see AddShelfGrid).
		/// </summary>
		public static List<int> GetShelfPageStarts<T>( IList<T> items, int columns, int rows, Func<T, GridSpan> getSpan )
		{
			var starts = new List<int>();
			int next = 0;
			do
			{
				starts.Add( next );
				next = LayoutShelfPage( items, next, columns, rows, getSpan, null );
			}
			while ( next < items.Count );

			return starts;
		}

		/// <summary>
		/// Draws one page of items whose cards span several cells. Cards go left to right in shelves;
		/// each shelf is as tall as its tallest card and stretches the others to match. An item wider
		/// or taller than the grid fills a page on its own.
		/// </summary>
		/// <param name="addCell">Draws one item in its card: item, x, y, width, height.</param>
		public static void AddShelfGrid<T>( IList<T> items, List<int> pageStarts, int page, int x, int y, int columns, int rows, int cellWidth, int cellHeight,
			Func<T, GridSpan> getSpan, Action<T, int, int, int, int> addCell )
		{
			LayoutShelfPage( items, pageStarts[page], columns, rows, getSpan,
				( item, column, row, spanColumns, spanRows ) => addCell( item, x + ( column * cellWidth ), y + ( row * cellHeight ), spanColumns * cellWidth, spanRows * cellHeight ) );
		}

		/// <summary>
		/// Places the items of the page that begins at start, and returns the index of the next page's first item.
		/// </summary>
		private static int LayoutShelfPage<T>( IList<T> items, int start, int columns, int rows, Func<T, GridSpan> getSpan, Action<T, int, int, int, int> place )
		{
			var shelf = new List<int>();
			var spans = new List<GridSpan>();
			int shelfColumns = 0;
			int shelfRows = 0;
			int row = 0;
			int next = start;

			while ( next < items.Count )
			{
				GridSpan span = getSpan( items[next] );
				span = new GridSpan( Math.Min( span.Columns, columns ), Math.Min( span.Rows, rows ) );

				if ( columns < shelfColumns + span.Columns )
				{
					PlaceShelf( items, shelf, spans, row, shelfRows, place );
					row += shelfRows;
					shelf.Clear();
					spans.Clear();
					shelfColumns = 0;
					shelfRows = 0;
				}

				if ( rows < row + Math.Max( shelfRows, span.Rows ) )
					break;

				shelf.Add( next );
				spans.Add( span );
				shelfColumns += span.Columns;
				shelfRows = Math.Max( shelfRows, span.Rows );
				next++;
			}

			PlaceShelf( items, shelf, spans, row, shelfRows, place );

			return next;
		}

		private static void PlaceShelf<T>( IList<T> items, List<int> shelf, List<GridSpan> spans, int row, int shelfRows, Action<T, int, int, int, int> place )
		{
			if ( place == null )
				return;

			int column = 0;
			for ( int i = 0; i < shelf.Count; i++ )
			{
				place( items[shelf[i]], column, row, spans[i].Columns, shelfRows );
				column += spans[i].Columns;
			}
		}
	}
}
