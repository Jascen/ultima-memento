using System;
using System.Collections;
using System.Collections.Generic;
using Server;
using Server.Misc;
using Server.Prompts;
using Server.Mobiles;
using Server.ContextMenus;
using Server.Gumps;
using Server.Items;
using Server.Network;
using Server.Targeting;
using Server.Multis;
using Server.Regions;
using Server.Spells;
using Server.Remodeling;

namespace Server.Items
{
	public class DockingLantern : Item, ISecurable
	{
        public SecureLevel m_Level;

        [CommandProperty(AccessLevel.GameMaster)]
        public SecureLevel Level { get { return m_Level; } set { m_Level = value; } }

		[Constructable]
		public DockingLantern() : base( 0x40FF )
		{
			Name = "docking lantern";
			Weight = 2.0;
			Light = LightType.Circle300;
		}

        public override void AddNameProperties(ObjectPropertyList list)
		{
            base.AddNameProperties(list);
			list.Add( 1070722, "Helps One To Launch or Dock Ships");
        }

		public override void GetContextMenuEntries(Mobile from, List<ContextMenuEntry> list)
        {
            base.GetContextMenuEntries(from, list);
            SetSecureLevelEntry.AddTo(from, this, list);
        }

		public override void OnSingleClick( Mobile from )
		{
			base.OnSingleClick( from );
		}

		public bool CheckAccess(Mobile m)
		{
			BaseHouse house = BaseHouse.FindHouseAt(this);

			if (house != null && (house.Public ? house.IsBanned(m) : !house.HasAccess(m)))
				return false;

			return (house != null && house.HasSecureAccess(m, m_Level));
		}

		public DockingLantern( Serial serial ) : base( serial )
		{
		}

		public override void Serialize( GenericWriter writer )
		{
			base.Serialize( writer );
			writer.Write( (int) 0 ); // version
			writer.Write((int)m_Level);
		}

		public override void Deserialize( GenericReader reader )
		{
			base.Deserialize( reader );
			int version = reader.ReadInt();
			m_Level = (SecureLevel)reader.ReadInt();
		}
	}
}

namespace Server.Misc
{
    class DockSearch
    {
		public static bool NearDock( Mobile m )
		{
			bool IsNearDock = false;

			int DockRange = 30;

			Region reg = Region.Find( m.Location, m.Map );

			if ( m.Land == Land.Ambrosia )
			{
				IsNearDock = true;
			}
			else if ( Server.Misc.Worlds.IsSeaTown( m.Location, m.Map ) )
			{
				IsNearDock = true;
			}
			else if ( reg.IsPartOf( "the Isle of the Lich" ) )
			{
				IsNearDock = true;
			}
			else if ( reg.IsPartOf( "the Island of Poseidon" ) )
			{
				IsNearDock = true;
			}
			else if ( reg.IsPartOf( "the Buccaneer's Den" ) )
			{
				IsNearDock = true;
			}
			else if ( Server.Misc.Worlds.GetRegionName( m.Map, m.Location ) == "the Underworld" )
			{
				IsNearDock = true;
			}
			else if ( m.Skills[SkillName.Seafaring].Value >= 100 ) // GM FISHERMAN CAN DOCK AND LAUNCH ANYWHERE
			{
				IsNearDock = true;
			}
			else if ( reg.IsPartOf( "the Island of the Black Knight" ) )
			{
				IsNearDock = true;
			}
			else if ( reg.IsPartOf( "the Island of Stonegate" ) )
			{
				IsNearDock = true;
			}
			else
			{
				var eable = m.GetItemsInRange( DockRange );
				foreach ( Item lantern in eable )
				{
					if ( lantern is DockingLantern )
					{
						IsNearDock = true;
						DockingLantern light = (DockingLantern)lantern;
						BaseHouse house = BaseHouse.FindHouseAt(lantern);
						if ( lantern.Movable != false ){ IsNearDock = false; }
						if (house != null && (house.Public ? house.IsBanned(m) : !house.HasAccess(m))){ IsNearDock = false; }
						if (house != null && !house.HasSecureAccess(m, light.m_Level)){ IsNearDock = false; }
						if ( IsNearDock ) break;
					}
					else if ( lantern is RemodelingItem && ( lantern.ItemID == 942 || lantern.ItemID == 20403 || lantern.ItemID == 20404 ) )
					{
						RemodelingItem pier = (RemodelingItem)lantern;
						IsNearDock = true;
						BaseHouse house = pier.House;
						if (house != null && (house.Public ? house.IsBanned(m) : !house.HasAccess(m))){ IsNearDock = false; }
						if ( IsNearDock ) break;
					}
					else if ( lantern is RemodelingPiece && lantern.ItemID == 0x1AD0 && ((RemodelingPiece)lantern).ParentItem != null && ((RemodelingPiece)lantern).ParentItem.House != null )
					{
						IsNearDock = true;
						BaseHouse house = ((RemodelingPiece)lantern).ParentItem.House;
						if (house != null && (house.Public ? house.IsBanned(m) : !house.HasAccess(m))){ IsNearDock = false; }
						if ( IsNearDock ) break;
					}
				}

				eable.Free();
			}

			return IsNearDock;
		}
	}
}