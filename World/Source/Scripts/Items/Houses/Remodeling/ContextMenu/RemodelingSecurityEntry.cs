using Server.ContextMenus;
using Server.Items;

namespace Server.Remodeling
{
	public class RemodelingSecurityEntry : ContextMenuEntry
    {
        private Mobile m_From;
        private BaseDoor m_Gate;

        public RemodelingSecurityEntry(Mobile from, RemodelingDoor gate): base(6203, 9)
        {
            m_From = from;
            m_Gate = gate;
        }

        public override void OnClick()
        {
            m_From.SendGump(new RemodelingSecurityGump(m_From, m_Gate));
        }
    }

}