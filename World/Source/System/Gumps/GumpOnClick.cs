using System;
using Server.Network;

namespace Server.Gumps
{
	/// <summary>
	///  Makes the previous Gump object behave as a button, so any image, text, background etc can be clicked.
	///  Requires a client that supports the "onclick" command (TazUO and eventually MobileUO).
	/// </summary>
	public class GumpOnClick : GumpEntry
	{
		private int m_ButtonID;
		private GumpButtonType m_Type;
		private int m_Param;

		public GumpOnClick( int buttonID, GumpButtonType type, int param )
		{
			m_ButtonID = buttonID;
			m_Type = type;
			m_Param = param;
		}

		public int ButtonID
		{
			get { return m_ButtonID; }
			set { Delta( ref m_ButtonID, value ); }
		}

		public GumpButtonType Type
		{
			get { return m_Type; }
			set
			{
				if ( m_Type != value )
				{
					m_Type = value;

					Gump parent = Parent;

					if ( parent != null )
						parent.Invalidate();
				}
			}
		}

		public int Param
		{
			get { return m_Param; }
			set { Delta( ref m_Param, value ); }
		}

		public override string Compile()
		{
			return String.Format( "{{ onclick {0} {1} {2} }}", m_ButtonID, (int)m_Type, m_Param );
		}

		private static byte[] m_LayoutName = Gump.StringToBuffer( "onclick" );

		public override void AppendTo( IGumpWriter disp )
		{
			disp.AppendLayout( m_LayoutName );
			disp.AppendLayout( m_ButtonID );
			disp.AppendLayout( (int)m_Type );
			disp.AppendLayout( m_Param );
		}
	}
}
