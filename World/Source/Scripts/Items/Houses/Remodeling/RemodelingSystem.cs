using System;
using System.Collections.Generic;
using Server.Items;
using Server.Mobiles;
using Server.Multis;

namespace Server.Remodeling
{
	/// <summary>
	/// House-wide upkeep for placed decorations: refunding those whose house is gone, removing a house's
	/// decorations at once, and sending away visitors gathered round a fire or pentagram when it goes.
	/// </summary>
	public static class RemodelingSystem
	{
		private static readonly List<Item> m_Orphans = new List<Item>();

		/// <summary>
		/// Decorations that had no house when saved, refunded by CleanOrphans.
		/// </summary>
		public static void AddOrphanedItem( Item item )
		{
			if ( item != null )
				m_Orphans.Add( item );
		}

		public static void StartTimer( WorldSaveEventArgs args )
		{
			Timer.DelayCall( TimeSpan.FromSeconds( Remodeling.SecondsToCleanup ), CleanOrphans );
		}

		public static void CleanOrphans()
		{
			foreach ( var orphan in m_Orphans )
			{
				var item = orphan as RemodelingItem;
				if ( item != null )
				{
					item.FindHouseOfPlacer();
					if ( item.House == null || !Remodeling.IsAllowed( item ) )
						item.Refund( item.Placer );

					continue;
				}

				var door = orphan as RemodelingDoor;
				if ( door != null )
				{
					door.FindHouseOfPlacer();
					if ( door.House == null || !Remodeling.IsAllowed( door ) )
						door.Refund( door.Placer );
				}
			}

			m_Orphans.Clear();
		}

		/// <summary>
		/// Sends away the visitors gathered round a fire or pentagram that is being removed.
		/// </summary>
		public static void RemoveVisitors( Item item )
		{
			if ( !IsGatheringPlace( item ) )
				return;

			var visitors = new List<Mobile>();
			foreach ( Mobile m in item.GetMobilesInRange( 2 ) )
			{
				if ( m is HouseVisitor && m.Karma != 1 && m.Map == item.Map )
					visitors.Add( m );
			}

			foreach ( var visitor in visitors )
				visitor.Delete();
		}

		/// <summary>
		/// Whether visitors gather round this decoration: a fire or a summoning pentagram.
		/// </summary>
		public static bool IsGatheringPlace( Item item )
		{
			return item is RemodelingItem && ( item.Name == "huge fire" || item.Name == "burning pit" || item.Name == "summoning pentagram" );
		}

		/// <summary>
		/// Removes every decoration placed for the house and pays their total back as a bank check.
		/// </summary>
		public static void RemoveAll( BaseHouse house, Mobile from )
		{
			var gold = 0;
			var placed = new List<Item>();
			foreach ( Item item in World.Items.Values )
			{
				var decoration = item as RemodelingItem;
				if ( decoration != null && decoration.House == house )
				{
					gold += decoration.Price;
					placed.Add( item );
					continue;
				}

				var door = item as RemodelingDoor;
				if ( door != null && door.House == house )
				{
					gold += door.Price;
					placed.Add( item );
				}
			}

			foreach ( var item in placed )
			{
				RemoveVisitors( item );
				item.Delete();
			}

			if ( gold <= 0 )
				return;

			var check = new BankCheck( gold );
			if ( from.BankBox.TryDropItem( from, check, false ) )
			{
				from.SendLocalizedMessage( 1060397, check.Worth.ToString() ); // ~1_AMOUNT~ gold has been deposited into your bank box.
			}
			else
			{
				from.AddToBackpack( check );
				from.SendMessage( "A check for " + gold + " gold was place in your backpack." );
			}
		}
	}
}
