using System;
using System.Collections.Generic;
using Server.Mobiles;
using Server.Targeting;

namespace Server.Items
{
	/// <summary>
	/// Changes the look of a piece of armor, clothing, jewelry or a weapon to another graphic of the same kind,
	/// chosen from the relic tree (see RelicTree). Each change costs gold.
	/// </summary>
	public class TransmogrificationKit : Item
	{
		public override string DefaultDescription{ get{ return "This kit can change the appearance of armor, clothing, jewelry or weapons into another item of the same kind. A helm will look like another helm, and a one-handed sword like another one-handed sword. The item keeps all of its properties. Each change costs 5,000 gold."; } }

		public const int COST = 5000; // Gold per change

		[Constructable]
		public TransmogrificationKit() : base( 0x1EB8 )
		{
			Name = "transmogrification kit";
			Hue = 0x48D;
			Weight = 2.0;
		}

		public override void OnDoubleClick( Mobile from )
		{
			if ( !IsChildOf( from.Backpack ) )
			{
				from.SendLocalizedMessage( 1042001 ); // That must be in your pack for you to use it.
				return;
			}

			from.SendMessage( "Select the item whose appearance you wish to change." );
			from.BeginTarget( -1, false, TargetFlags.None, new TargetCallback( OnTarget ) );
		}

		private void OnTarget( Mobile from, object targeted )
		{
			Item item = targeted as Item;
			string error = GetError( from, item );

			if ( error != null )
			{
				from.SendMessage( error );
				return;
			}

			from.CloseGump( typeof( TransmogrificationGump ) );
			from.SendGump( new TransmogrificationGump( from, this, item ) );
		}

		/// <summary>
		/// Why the kit cannot change the item right now, or null when it can.
		/// </summary>
		public string GetError( Mobile from, Item item )
		{
			if ( Deleted || !IsChildOf( from.Backpack ) )
				return "The kit must be in your pack to use it.";

			if ( item == null || item.Deleted || !IsTransmogrifiable( item ) )
				return "You cannot change the appearance of that.";

			if ( !item.IsChildOf( from.Backpack ) )
				return "The item must be in your pack.";

			if ( !item.IsTransmogrified && GetLooks( item ).Count == 0 )
				return "There are no other appearances for that item.";

			return null;
		}

		/// <summary>
		/// Armor, clothing, jewelry and weapons. Torches and other held lights change their own graphic when equipped, so they are left out.
		/// </summary>
		public static bool IsTransmogrifiable( Item item )
		{
			if ( item.Layer == Layer.TwoHanded && !( item is BaseWeapon ) && !( item is BaseShield ) )
				return false;

			return item is BaseArmor || item is BaseClothing || item is BaseTrinket || item is BaseWeapon;
		}

		/// <summary>
		/// The relics whose graphic the item may take, one per graphic, from every category the item belongs in.
		/// </summary>
		public static List<RelicEntry> GetLooks( Item item )
		{
			var looks = new List<RelicEntry>();
			var itemIds = new HashSet<int>();

			foreach ( RelicCategory category in RelicTree.GetLeafCategories( item ) )
			{
				foreach ( RelicEntry relic in category.Relics )
				{
					int itemId = GetItemID( relic );
					if ( 0 < itemId && itemIds.Add( itemId ) )
						looks.Add( relic );
				}
			}

			return looks;
		}

		public static int GetItemID( RelicEntry relic )
		{
			var snapshot = Server.Misc.Cache.ItemSnapshotCache.GetOrCreate( relic.Type );
			return snapshot != null ? snapshot.ItemID : 0;
		}

		/// <summary>
		/// Takes the cost from the backpack, or else the bank.
		/// </summary>
		private static bool Pay( Mobile from )
		{
			Container pack = from.Backpack;
			if ( ( pack != null && pack.ConsumeTotal( typeof( Gold ), COST ) ) || Banker.Withdraw( from, COST ) )
				return true;

			from.SendMessage( "You need {0:N0} gold in your pack or bank to change the item's appearance.", COST );
			return false;
		}

		/// <summary>
		/// Takes the cost and gives the item the relic's graphic.
		/// </summary>
		public void Transmogrify( Mobile from, Item item, RelicEntry look )
		{
			if ( !Pay( from ) )
				return;

			// Keep the first original, so changing the item again still reverts to how it began
			if ( !item.IsTransmogrified )
				item.OriginalItemID = item.ItemID;

			SetGraphic( item, GetItemID( look ) );

			from.SendMessage( "The item now looks like {0}.", look.Name.ToLower() );
			from.PlaySound( 0x1FA );
		}

		/// <summary>
		/// Gives the item back its original graphic, free of charge.
		/// </summary>
		public void Revert( Mobile from, Item item )
		{
			if ( !item.IsTransmogrified )
				return;

			SetGraphic( item, item.OriginalItemID );

			from.SendMessage( "The item has its original appearance again." );
			from.PlaySound( 0x1FA );
		}

		/// <summary>
		/// Changes the item's graphic, and clears its original once it is back to it.
		/// </summary>
		private static void SetGraphic( Item item, int itemId )
		{
			// GraphicID is the item's real graphic; ItemID can be swapped for a placeholder while worn (see Item.doMod)
			item.ItemID = item.GraphicID = itemId;

			if ( item.OriginalItemID == itemId )
				item.OriginalItemID = 0;
		}

		public TransmogrificationKit( Serial serial ) : base( serial )
		{
		}

		public override void Serialize( GenericWriter writer )
		{
			base.Serialize( writer );
			writer.Write( (int)1 ); // version
		}

		public override void Deserialize( GenericReader reader )
		{
			base.Deserialize( reader );
			int version = reader.ReadInt();

			if ( version < 1 )
				reader.ReadInt(); // Charges, no longer used
		}
	}
}
