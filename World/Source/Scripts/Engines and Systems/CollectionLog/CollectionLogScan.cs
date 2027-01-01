using System;
using System.Collections.Generic;
using Server.Engines.PartySystem;
using Server.Items;
using Server.Mobiles;
using Server.Multis;

namespace Server.Collectibles
{
	internal sealed class CollectionLogScan
	{
		private const string AlreadyCollected = "You have already collected that graphic.";

		private readonly Mobile m_From;
		private readonly Dictionary<int, DateTime?> m_Records;

		public CollectionLogScan( Mobile from, Dictionary<int, DateTime?> records )
		{
			m_From = from;
			m_Records = records;
		}

		public string Scan( Item item )
		{
			if ( item.Parent == null )
			{
				var component = item as AddonComponent;
				if ( component != null )
					return RecordInstallation( item, component.Addon );

				var storageComponent = item as AddonContainerComponent;
				if ( storageComponent != null )
					return RecordInstallation( item, storageComponent.Addon );

				if ( item is BaseAddon || item is BaseAddonContainer )
					return RecordInstallation( item, item );

				if ( !( item is Container ) )
					return RecordDecoration( item );
			}

			if ( !CanScanTarget( m_From, item ) )
				return "You cannot scan that target.";

			var container = item as Container;
			if ( container == null )
				return RecordItem( item );

			int before = m_Records.Count;
			ScanContents( container );
			int count = m_Records.Count - before;
			return string.Format( "Recorded {0} new {1} from this container.", count, count == 1 ? "find" : "finds" );
		}

		private string RecordInstallation( Item target, Item root )
		{
			if ( root == null || root.Deleted || root.Parent != null )
				return "You cannot scan that installation.";

			int id = CollectionLogCatalog.ResolveInstallation( root );
			if ( id < 0 )
				return "That installation is not tracked by the Collection Log.";

			var house = BaseHouse.FindHouseAt( root );
			if ( !CanScanHouse( m_From, house ) || BaseHouse.FindHouseAt( target ) != house ||
				house.Addons == null || !house.Addons.Contains( root ) || !root.IsAccessibleTo( m_From ) || root.IsSecure )
				return "You cannot scan that installation.";

			if ( m_Records.ContainsKey( id ) )
				return AlreadyCollected;
			if ( root.Items.Count > 0 )
				return "Empty the installation before scanning it.";

			return ConsumeFind( root, id, house );
		}

		private string RecordDecoration( Item item )
		{
			var house = BaseHouse.FindHouseAt( item );
			if ( !CanScanHouse( m_From, house ) || item.IsSecure )
				return "You cannot scan that target.";

			if ( house.LockDowns != null && house.LockDowns.Contains( item ) )
				return RecordItem( item, house );

			if ( !item.Movable || !item.IsAccessibleTo( m_From ) )
				return "You cannot scan that target.";

			return RecordItem( item );
		}

		// BaseHouse.IsCoOwner includes a staff override. Scanning requires an actual ownership relationship.
		private static bool CanScanHouse( Mobile from, BaseHouse house )
		{
			return house != null && house.IsActive && ( house.Owner == from || house.CheckAccount( from, house.Owner ) ||
				( house.CoOwners != null && house.CoOwners.Contains( from ) ) );
		}

		private static bool CanScanTarget( Mobile from, Item item )
		{
			if ( !item.IsAccessibleTo( from ) )
				return false;

			Item root = item;
			for ( Item part = item; part != null; part = part.Parent as Item )
			{
				root = part;
				var container = part as Container;
				if ( container != null && !CanScanContainer( from, container ) )
					return false;
			}

			if ( root.Parent is Mobile )
			{
				var pet = root.Parent as BaseCreature;
				if ( pet != null && pet.Controlled && pet.ControlMaster == from && root == pet.Backpack )
					return pet.CheckNonlocalLift( from, item );
				if ( root.Parent != from )
					return false;
				var bank = root as BankBox;
				return root == from.Backpack || ( bank != null && bank.Owner == from && bank.Opened ) ||
					( root == item && !( root is Container ) && root.Layer >= Layer.FirstValid && root.Layer <= Layer.LastUserValid );
			}

			if ( !( root is Container ) )
				return false;

			BaseHouse house = BaseHouse.FindHouseAt( root );
			return house == null || CanScanHouse( from, house );
		}

		private static bool CanScanContainer( Mobile from, Container container )
		{
			var corpse = container as Corpse;
			if ( corpse != null )
				return ( !from.Blessed || corpse.Owner == from ) && corpse.CanLoot( from, corpse );

			var treasure = container as TreasureMapChest;
			if ( treasure != null && treasure.Owner != null && treasure.Owner != from )
			{
				Party party = Party.Get( treasure.Owner );
				if ( party == null || !party.Contains( from ) )
					return false;
			}

			var trapped = container as TrapableContainer;
			var strongBox = container as StrongBox;
			return ( trapped == null || !trapped.IsActive || !trapped.TrapOnOpen ) &&
				( strongBox == null || strongBox.Owner == from ) && ( container is DecayedCorpse || container.CheckContentDisplay( from ) ) &&
				container.CheckItemUse( from );
		}

		private void ScanContents( Container container )
		{
			// Consuming a find changes the container's item list.
			foreach ( Item child in container.Items.ToArray() )
			{
				if ( child.Deleted || child.Parent != container || !m_From.CanSee( child ) || !child.IsAccessibleTo( m_From ) )
					continue;

				var nested = child as Container;
				if ( nested == null )
					RecordItem( child );
				else if ( CanScanContainer( m_From, nested ) )
					ScanContents( nested );
			}
		}

		private string RecordItem( Item item, BaseHouse lockdown = null )
		{
			int id = CollectionLogCatalog.Resolve( item );
			if ( id < 0 )
				return "That item's graphic is not tracked by the Collection Log.";
			if ( m_Records.ContainsKey( id ) )
				return AlreadyCollected;
			if ( item.Items.Count > 0 || item.IsSecure )
				return "You cannot take that item.";

			// A remaining stack must stay locked down.
			if ( lockdown != null && item.Stackable && item.Amount > 1 )
				return ConsumeFind( item, id );

			if ( lockdown != null )
				lockdown.Release( m_From, item );
			try
			{
				if ( item.IsLockedDown || !item.VerifyMove( m_From ) || !item.CheckLift( m_From ) ||
					!m_From.OnDragLift( item ) || !item.OnDragLift( m_From ) || item.Deleted )
					return "You cannot take that item.";

				NotifyLift( item );
				return ConsumeFind( item, id );
			}
			finally
			{
				if ( lockdown != null && !item.Deleted && !item.IsLockedDown )
					lockdown.LockDown( m_From, item );
			}
		}

		private void NotifyLift( Item item )
		{
			var corpse = item.RootParent as Corpse;
			if ( corpse == null || !item.Stackable || item.Amount <= 1 )
			{
				item.OnItemLifted( m_From, item );
				return;
			}

			// Corpse.OnItemLifted would remove the loot assignment for the remaining stack.
			if ( !corpse.Looters.Contains( m_From ) )
				corpse.Looters.Add( m_From );
			if ( m_From != corpse.Owner )
				m_From.RevealingAction();
		}

		private string ConsumeFind( Item item, int id, BaseHouse installationHouse = null )
		{
			if ( installationHouse == null && item.Stackable && item.Amount > 1 )
			{
				int before = item.Amount;
				item.Consume( 1 );
				if ( !item.Deleted && item.Amount != before - 1 )
					return "That item could not be consumed.";
			}
			else
			{
				item.Delete();
				if ( !item.Deleted )
					return "That item could not be consumed.";
			}

			m_Records.Add( id, DateTime.UtcNow.Date );
			if ( installationHouse != null )
			{
				installationHouse.Addons.Remove( item );
				return "Installation consumed and recorded in your Collection Log.";
			}
			return "Item consumed and recorded in your Collection Log.";
		}
	}
}
