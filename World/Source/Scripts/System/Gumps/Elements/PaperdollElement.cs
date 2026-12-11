using System;
using System.Collections.Generic;
using Server.ClientData;
using Server.Items;
using Server.Utilities;

namespace Server.Gumps.Elements
{
	/// <summary>
	/// A paperdoll figure for a gump: a body and what it wears, drawn the way the TazUO client's paperdoll does
	/// (PaperDollInteractable and MobileView.IsCovered). Create one from a mobile, change any layers with SetLayer
	/// (e.g. to try on an item), then AddTo a gump.
	/// </summary>
	public class PaperdollElement
	{
		private const int LAYER_COUNT = (int)Layer.LastValid + 1;
		private const int BODY_CENTER_X = 90; // Middle of the body's pixels in gumps 12 and 13
		private const int BODY_CENTER_Y = 138;
		private const int MALE_BODY = 12;
		private const int FEMALE_BODY = 13;
		private const int MALE_PAPERDOLL_BASE = 50000; // + tiledata Animation
		private const int FEMALE_PAPERDOLL_BASE = 60000;

		// Innermost first. Layers not listed, such as the backpack, bank and mount, are not drawn on the body.
		private static readonly Layer[] m_LayerOrder = new Layer[]
		{
			Layer.Cloak, Layer.Shirt, Layer.Pants, Layer.Shoes, Layer.InnerLegs, Layer.Arms, Layer.InnerTorso,
			Layer.MiddleTorso, Layer.Ring, Layer.Bracelet, Layer.Special, Layer.Gloves, Layer.OuterLegs,
			Layer.OuterTorso, Layer.Waist, Layer.Neck, Layer.Hair, Layer.FacialHair, Layer.Earrings, Layer.Helm,
			Layer.OneHanded, Layer.TwoHanded, Layer.Trinket
		};

		// A quiver worn as a cloak goes over the robe
		private static readonly Layer[] m_LayerOrderQuiverFix = new Layer[]
		{
			Layer.Shirt, Layer.Pants, Layer.Shoes, Layer.InnerLegs, Layer.Arms, Layer.InnerTorso, Layer.MiddleTorso,
			Layer.Ring, Layer.Bracelet, Layer.Special, Layer.Gloves, Layer.OuterLegs, Layer.OuterTorso, Layer.Cloak,
			Layer.Waist, Layer.Neck, Layer.Hair, Layer.FacialHair, Layer.Earrings, Layer.Helm, Layer.OneHanded,
			Layer.TwoHanded, Layer.Trinket
		};

		// A parrot robe goes over everything
		private static readonly Layer[] m_LayerOrderParrotFix = new Layer[]
		{
			Layer.Shirt, Layer.Pants, Layer.Shoes, Layer.InnerLegs, Layer.Arms, Layer.InnerTorso, Layer.MiddleTorso,
			Layer.Cloak, Layer.Ring, Layer.Bracelet, Layer.Special, Layer.Gloves, Layer.OuterLegs, Layer.Waist,
			Layer.Neck, Layer.Hair, Layer.FacialHair, Layer.Earrings, Layer.Helm, Layer.OneHanded, Layer.TwoHanded,
			Layer.Trinket, Layer.OuterTorso
		};

		private readonly int[] m_ItemIds = new int[LAYER_COUNT]; // By layer, 0 where nothing is worn
		private readonly int[] m_Hues = new int[LAYER_COUNT];

		public bool Female { get; set; }
		public int SkinHue { get; set; } // An item or mobile hue

		/// <summary>
		/// A bare body.
		/// </summary>
		public PaperdollElement( bool female, int skinHue )
		{
			Female = female;
			SkinHue = skinHue;
		}

		/// <summary>
		/// The mobile's body, skin and what it wears. Hair and beard come from the mobile's hair properties, even
		/// while a hat or robe hides them: whether they show depends on what the paperdoll wears (see IsCovered).
		/// </summary>
		public PaperdollElement( Mobile m ) : this( m.Female, m.Hue )
		{
			foreach ( Item item in m.Items )
			{
				if ( !( item is BaseRace ) )
					SetLayer( item.Layer, item.ItemID, item.Hue );
			}

			SetLayer( Layer.Hair, m.RealHairItemID, m.HairHue );
			SetLayer( Layer.FacialHair, m.RealFacialHairItemID, m.FacialHairHue );
		}

		/// <summary>
		/// Wears an item graphic on the layer in place of what was there, or clears the layer when itemId is 0.
		/// Graphics outside tiledata count as nothing.
		/// </summary>
		public void SetLayer( Layer layer, int itemId, int hue )
		{
			int index = (int)layer;
			if ( index <= 0 || LAYER_COUNT <= index )
				return;

			bool valid = 0 < itemId && itemId <= TileData.MaxItemValue;
			m_ItemIds[index] = valid ? itemId : 0;
			m_Hues[index] = valid ? hue : 0;
		}

		/// <summary>
		/// Draws the body centered in the area, then each worn layer in draw order. Body and paperdoll art share
		/// one 260 x 237 canvas with the body left of its middle, so the canvas is placed to put the body's
		/// middle in the area's.
		/// </summary>
		public void AddTo( Gump gump, int x, int y, int width, int height )
		{
			int canvasX = x + ( width / 2 ) - BODY_CENTER_X;
			int canvasY = y + ( height / 2 ) - BODY_CENTER_Y;

			gump.AddImage( canvasX, canvasY, Female ? FEMALE_BODY : MALE_BODY, GumpUtilities.ToGumpHue( SkinHue ) );

			foreach ( Layer layer in GetDrawOrder() )
			{
				int paperdoll = GetPaperdollGump( Get( layer ), Female );
				if ( paperdoll != 0 )
					gump.AddImage( canvasX, canvasY, paperdoll, GumpUtilities.ToGumpHue( m_Hues[(int)layer] ) );
			}
		}

		/// <summary>
		/// The worn layers to draw, innermost first, leaving out empty layers and those the client hides
		/// under others (see IsCovered).
		/// </summary>
		public List<Layer> GetDrawOrder()
		{
			var order = new List<Layer>( GetBaseOrder() );

			// Female leather, studded and plate armor goes beneath pants
			if ( Is( Layer.InnerTorso, 0x1C06, 0x1C02, 0x1C04 ) )
			{
				int pants = order.IndexOf( Layer.Pants );
				int torso = order.IndexOf( Layer.InnerTorso );
				if ( 0 <= pants && pants < torso )
				{
					order.RemoveAt( torso );
					order.Insert( pants, Layer.InnerTorso );
				}
			}

			// Leather and studded sleeves and ringmail arms go above chainmail
			if ( Is( Layer.Arms, 0x13CD, 0x13DC, 0x13EE ) )
			{
				int arms = order.IndexOf( Layer.Arms );
				int torso = order.IndexOf( Layer.InnerTorso );
				if ( 0 <= arms && arms < torso )
				{
					order.RemoveAt( arms );
					order.Insert( torso, Layer.Arms );
				}
			}

			// Plate arms swap places with the torso
			if ( Is( Layer.Arms, 0x1410, 0x1417 ) )
			{
				int arms = order.IndexOf( Layer.Arms );
				int torso = order.IndexOf( Layer.InnerTorso );
				order[arms] = Layer.InnerTorso;
				order[torso] = Layer.Arms;
			}

			order.RemoveAll( layer => Get( layer ) == 0 || IsCovered( layer ) );
			return order;
		}

		private Layer[] GetBaseOrder()
		{
			int cloak = Get( Layer.Cloak );
			if ( cloak == 0 )
				return m_LayerOrder;

			if ( Is( Layer.OuterTorso, 0xA2CA, 0xA2CB ) ) // Parrot
				return m_LayerOrderParrotFix;

			if ( ( TileData.ItemTable[cloak].Flags & TileFlag.Container ) != 0 ) // Quiver
				return m_LayerOrderQuiverFix;

			return m_LayerOrder;
		}

		/// <summary>
		/// Whether the layer is hidden under another one: the server's hair rule (Mobile.GetHairCover), then the
		/// client's, e.g. shoes under leg armor or hair under a hooded robe.
		/// </summary>
		/// <remarks>
		/// Follows TazUO's MobileView.IsCovered, except that the values TazUO compares with item graphics but which
		/// are animation ids (e.g. 0x01EB, the leather haidate) are compared with the item's animation here, so they
		/// take effect. Those values are marked "anim".
		/// </remarks>
		public bool IsCovered( Layer layer )
		{
			int robe = Get( Layer.OuterTorso );
			int pants = Get( Layer.Pants );
			int robeAnim = GetAnimation( robe );
			int pantsAnim = GetAnimation( pants );

			if ( layer == Layer.Hair || layer == Layer.FacialHair )
			{
				HairCover cover = Mobile.GetHairCover( Get( Layer.Helm ), robe, Get( Layer.Special ) );
				if ( cover == HairCover.HairAndBeard || ( cover == HairCover.Hair && layer == Layer.Hair ) )
					return true;
			}

			switch ( layer )
			{
				case Layer.Shoes:
					return Get( Layer.InnerLegs ) != 0
						|| pants == 0x1411
						|| pantsAnim == 0x0513 || pantsAnim == 0x0514 // anim
						|| robeAnim == 0x0504; // anim

				case Layer.Pants:
					if ( Get( Layer.InnerLegs ) != 0 || robeAnim == 0x0504 ) // anim
						return true;

					if ( pantsAnim == 0x01EB || pantsAnim == 0x03E5 || pantsAnim == 0x03EB ) // anim
					{
						int skirt = Get( Layer.OuterLegs );
						int skirtAnim = GetAnimation( skirt );
						if ( skirt != 0 && skirtAnim != 0x01C7 && skirtAnim != 0x01E4 ) // anim
							return true;

						if ( robe != 0 && robeAnim != 0x0229 && ( robeAnim <= 0x04E7 || robeAnim > 0x04EB ) ) // anim
							return true;
					}

					return false;

				case Layer.MiddleTorso:
					return GetAnimation( Get( Layer.MiddleTorso ) ) == 0x0238 && robe != 0 && !IsOpenRobe( robe ); // anim

				case Layer.InnerTorso:
					if ( robe != 0 && !IsOpenRobe( robe ) )
						return true;

					int tunic = Get( Layer.MiddleTorso );
					return tunic != 0 && tunic != 0x1541 && tunic != 0x1542 && Is( Layer.InnerTorso, 0x782A, 0x782B );

				case Layer.Arms:
					return robe != 0 && !IsOpenRobe( robe );

				case Layer.Helm:
				case Layer.Hair:
					if ( robe == 0 )
						return false;

					if ( robe > 0x3173 )
						return robe == 0x4B9D || robe == 0x7816;

					if ( robe <= 0x2687 )
						return robe >= 0x2683 || ( robe >= 0x204E && robe <= 0x204F );

					return robe == 0x2FB9 || robe == 0x3173;
			}

			return false;
		}

		/// <summary>
		/// Robes that leave the torso and arms beneath them showing.
		/// </summary>
		private static bool IsOpenRobe( int robe )
		{
			return robe == 0x9985 || robe == 0x9986 || robe == 0xA412 || robe == 0xA2CB || robe == 0xA2CA;
		}

		private int Get( Layer layer )
		{
			return m_ItemIds[(int)layer];
		}

		private bool Is( Layer layer, params int[] itemIds )
		{
			return Array.IndexOf( itemIds, Get( layer ) ) >= 0;
		}

		/// <summary>
		/// The tiledata animation of an item graphic, or 0 for none.
		/// </summary>
		private static int GetAnimation( int itemId )
		{
			return 0 < itemId && itemId <= TileData.MaxItemValue ? TileData.ItemTable[itemId].Animation : 0;
		}

		/// <summary>
		/// The paperdoll art for an item graphic, or 0 when it has none (e.g. most jewelry). Like the client, art
		/// missing for the body's gender falls back to the other gender's.
		/// </summary>
		public static int GetPaperdollGump( int itemId, bool female )
		{
			int animation = GetAnimation( itemId );
			if ( animation == 0 )
				return 0;

			int first = ( female ? FEMALE_PAPERDOLL_BASE : MALE_PAPERDOLL_BASE ) + animation;
			int other = ( female ? MALE_PAPERDOLL_BASE : FEMALE_PAPERDOLL_BASE ) + animation;

			int width, height;
			if ( GumpBounds.TryGetSize( first, out width, out height ) )
				return first;

			if ( GumpBounds.TryGetSize( other, out width, out height ) )
				return other;

			return 0;
		}
	}
}
