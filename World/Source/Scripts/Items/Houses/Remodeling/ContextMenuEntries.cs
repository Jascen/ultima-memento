using System;
using Server.ContextMenus;
using Server.Items;
using Server.Gumps;
using Server.Mobiles;
using Server.Multis;

namespace Server.Misc
{
    public class LawnSecurityEntry : ContextMenuEntry
    {
        private Mobile m_From;
        private BaseDoor m_Gate;

        public LawnSecurityEntry(Mobile from, LawnGate gate): base(6203, 9)
        {
            m_From = from;
            m_Gate = gate;
        }

        public override void OnClick()
        {
            m_From.SendGump(new LawnSecurityGump(m_From, m_Gate));
        }
    }

    public class RefundEntry : ContextMenuEntry
    {
        private Mobile m_From;
        private Item m_Item;

        public RefundEntry(Mobile from, Item item): base(6104, 9)
        {
            m_From = from;
            m_Item = item;
        }

        public override void OnClick()
        {
            PlayerMobile player = m_From as PlayerMobile;
            if ( player == null || m_Item == null || m_Item.Deleted )
                return;

            string title;
            int price;
            BaseHouse house;
            Action refund;

            if ( m_Item is LawnItem )
            {
                LawnItem item = (LawnItem)m_Item;
                title = item.Title; price = item.Price; house = item.House;
                refund = () => item.Refund( m_From );
            }
            else if ( m_Item is ShantyItem )
            {
                ShantyItem item = (ShantyItem)m_Item;
                title = item.Title; price = item.Price; house = item.House;
                refund = () => item.Refund( m_From );
            }
            else if ( m_Item is LawnGate )
            {
                LawnGate gate = (LawnGate)m_Item;
                title = gate.Title; price = gate.Price; house = gate.House;
                refund = () => gate.Refund( m_From );
            }
            else if ( m_Item is ShantyDoor )
            {
                ShantyDoor door = (ShantyDoor)m_Item;
                title = door.Title; price = door.Price; house = door.House;
                refund = () => door.Refund( m_From );
            }
            else
            {
                return;
            }

            player.SendGump( ItemConfirmationGump.Create( player, m_Item, false, "Remove Decoration",
                string.Format( "Remove {0}? {1} gold will be refunded to your bank box.", title, price ),
                () => {
                    if ( !m_Item.Deleted && CanRemove( m_From, house ) )
                        refund();
                }
            ) );
        }

        private static bool CanRemove( Mobile from, BaseHouse house )
        {
            return house != null && ( house.IsCoOwner( from ) || house.IsOwner( from ) || from.AccessLevel >= AccessLevel.GameMaster );
        }
    }

    public class ShantySecurityEntry : ContextMenuEntry
    {
        private Mobile m_From;
        private BaseDoor m_Gate;

        public ShantySecurityEntry(Mobile from, ShantyDoor gate): base(6203, 9)
        {
            m_From = from;
            m_Gate = gate;
        }

        public override void OnClick()
        {
            m_From.SendGump(new ShantySecurityGump(m_From, m_Gate));
        }
    }

}