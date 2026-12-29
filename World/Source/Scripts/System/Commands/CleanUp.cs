using System;
using System.Collections.Generic;
using System.Linq;
using Server.Commands;
using Server.Engines.Instancing;
using Server.Items;
using Server.Mobiles;
using Server.Multis;

namespace Server.Gumps
{
	public class CleanUpCommand
	{
		// Players own plenty of these on the Internal map, so only delete them after checking that nothing has them
		private static readonly List<Type> TYPES_TO_DELETE = new List<Type>
		{
			// Shooting a ranged weapon usually created 5 orphaned Ammo every successful attack
			typeof(Arrow),
			typeof(Bolt),
			typeof(ThrowingWeapon),
			typeof(HarpoonRope),
			typeof(MageEye),

			// Dress up
			typeof(FancyShirt),
			typeof(Skirt),
			typeof(ShortPants),

			typeof(Gold),
			typeof(LoreBook),
			typeof(RustyJunk),

			// Reagents
			typeof(BlackPearl),
			typeof(Bloodmoss),
			typeof(Garlic),
			typeof(Ginseng),
			typeof(MandrakeRoot),
			typeof(Nightshade),
			typeof(SpidersSilk),
			typeof(SulfurousAsh),
		};

		public static void Initialize()
		{
			CommandSystem.Register("All-DeleteSafeOrphans", AccessLevel.Administrator, new CommandEventHandler(AllDeleteSafeOrphans_OnCommand));
			CommandSystem.Register("Internal-CountItems", AccessLevel.Administrator, new CommandEventHandler(InternalCountItems_OnCommand));
		}

		[Usage("All-DeleteSafeOrphans")]
		[Description("Deletes items known to have issues from the Internal map that nothing is wearing, holding or storing.")]
		public static void AllDeleteSafeOrphans_OnCommand(CommandEventArgs e)
		{
			var storedItems = GetStoredItems();
			var itemsToDelete = World.Items.Values
				.Where(item => IsLooseOrphan(item) && !storedItems.Contains(item))
				.ToList();

			foreach (var item in itemsToDelete)
			{
				item.Delete();
			}

			foreach (var group in itemsToDelete.GroupBy(item => item.GetType()).OrderByDescending(x => x.Count()))
			{
				e.Mobile.SendMessage("Deleted '{0}' of type '{1}'", group.Count(), group.Key.Name);
			}

			e.Mobile.SendMessage("Deleted {0} orphaned items in total.", itemsToDelete.Count);
		}

		private static bool IsOwnerless(Item item)
		{
			return !item.Deleted
				&& item.Parent == null
				&& item.HeldBy == null
				&& (item.Map == null || item.Map == Map.Internal);
		}

		private static bool IsLooseOrphan(Item item)
		{
			return IsOwnerless(item)
				&& item.Location == Point3D.Zero
				&& TYPES_TO_DELETE.Contains(item.GetType());
		}

		// Houses, parked instances and commodity deeds keep loose items on the Internal map until they are needed again
		private static HashSet<Item> GetStoredItems()
		{
			var stored = new HashSet<Item>();

			foreach (var deed in World.Items.Values.OfType<CommodityDeed>())
			{
				if (deed.Commodity != null) stored.Add(deed.Commodity);
			}

			foreach (var house in World.Items.Values.OfType<BaseHouse>())
			{
				foreach (RelocatedEntity relocated in house.RelocatedEntities)
				{
					var item = relocated.Entity as Item;
					if (item != null) stored.Add(item);
				}

				foreach (VendorInventory inventory in house.VendorInventories)
				{
					stored.UnionWith(inventory.Items);
				}
			}

			foreach (var type in InstanceManager.Types)
			{
				foreach (var instance in type.AllInstances)
				{
					stored.UnionWith(instance.Items.Select(x => x.Item).Where(item => item != null));
				}
			}

			return stored;
		}

		[Usage("Internal-CountItems")]
		[Description("Counts items of any type on the Internal map that nothing is wearing, holding or storing. Some are there on purpose, such as mount items.")]
		public static void InternalCountItems_OnCommand(CommandEventArgs e)
		{
			var storedItems = GetStoredItems();
			var countByType = new Dictionary<Type, int>();
			World.Items.Values
				.Where(x => IsOwnerless(x) && !storedItems.Contains(x))
				.ToList().ForEach(x =>
				{
					var typeName = x.GetType();
					if (countByType.ContainsKey(typeName)) countByType[typeName]++;
					else countByType[typeName] = 1;
				});

			const int MAX_WORRYSOME_VALUE = 50;
			Console.WriteLine("Items in the Internal map:");
			foreach (var kvp in countByType.Where(x => MAX_WORRYSOME_VALUE <= x.Value ).OrderByDescending(x => x.Value))
			{
				e.Mobile.SendMessage("{0}x {1}", kvp.Value, kvp.Key.Name);
			}
		}
	}
}