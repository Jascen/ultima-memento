using System;
using Server.Items;

namespace Server.Engines.MobileEnhancement
{
	/// <summary>
	/// An item worn only on the server, which lends its wearer attributes, resistances and skills for as long as a
	/// buff lasts. Players are never sent it, and it takes up no equipment slot.
	/// Fill in its bonuses, then <see cref="Mobile.AddItem"/> it, and delete it when the buff ends.
	/// </summary>
	public sealed class VolatileBuffItem : BaseTrinket
	{
		private const int NO_DRAW_ITEM_ID = 0x1;

		public override Catalogs DefaultCatalog { get { return Catalogs.None; } }
		public override CraftResource DefaultResource { get { return CraftResource.None; } }
		public override double DefaultWeight { get { return 0.0; } }
		public override bool IsVirtualItem { get { return true; } }

		/// <param name="buffName">Identifies the buff, see <see cref="Find"/>.</param>
		public VolatileBuffItem( string buffName ) : base( NO_DRAW_ITEM_ID, Layer.Invalid )
		{
			Name = buffName;
			Visible = false; // Keeps it out of the equipment packets
			Movable = false; // Stays worn on death
		}

		public VolatileBuffItem( Serial serial ) : base( serial )
		{
		}

		/// <summary>The item of the named buff that the mobile wears, or null.</summary>
		public static VolatileBuffItem Find( Mobile m, string buffName )
		{
			foreach ( Item item in m.Items )
			{
				var buff = item as VolatileBuffItem;
				if ( buff != null && buff.Name == buffName )
					return buff;
			}

			return null;
		}

		public override void OnAdded( object parent )
		{
			base.OnAdded( parent );
			RefreshStatus( parent );
		}

		public override void OnRemoved( object parent )
		{
			base.OnRemoved( parent );
			RefreshStatus( parent );
		}

		private static void RefreshStatus( object parent )
		{
			var m = parent as Mobile;
			if ( m != null )
				m.Delta( MobileDelta.Stat | MobileDelta.WeaponDamage | MobileDelta.Hits | MobileDelta.Stam | MobileDelta.Mana );
		}

		public override void Serialize( GenericWriter writer )
		{
			base.Serialize( writer );
			writer.Write( (int)0 ); // version
		}

		public override void Deserialize( GenericReader reader )
		{
			base.Deserialize( reader );
			int version = reader.ReadInt();

			// Buffs aren't saved, so nothing would ever remove this
			Timer.DelayCall( TimeSpan.Zero, new TimerCallback( Delete ) );
		}
	}
}
