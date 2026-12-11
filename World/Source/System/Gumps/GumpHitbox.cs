using System;
using Server.Network;

namespace Server.Gumps
{
	/// <summary>
	///  An invisible button: draws nothing but acts as a button over its rectangle.
	///  Add it after the elements it should cover, since later elements win hit testing.
	///  Requires a client that supports the "hitbox" command (TazUO and eventually MobileUO).
	/// </summary>
	public class GumpHitbox : GumpEntry
	{
		private int m_X, m_Y;
		private int m_Width, m_Height;
		private int m_ButtonID;
		private GumpButtonType m_Type;
		private int m_Param;

		public GumpHitbox( int x, int y, int width, int height, int buttonID, GumpButtonType type, int param )
		{
			m_X = x;
			m_Y = y;
			m_Width = width;
			m_Height = height;
			m_ButtonID = buttonID;
			m_Type = type;
			m_Param = param;
		}

		public int X
		{
			get { return m_X; }
			set { Delta( ref m_X, value ); }
		}

		public int Y
		{
			get { return m_Y; }
			set { Delta( ref m_Y, value ); }
		}

		public int Width
		{
			get { return m_Width; }
			set { Delta( ref m_Width, value ); }
		}

		public int Height
		{
			get { return m_Height; }
			set { Delta( ref m_Height, value ); }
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
			return String.Format( "{{ hitbox {0} {1} {2} {3} {4} {5} {6} }}", m_X, m_Y, m_Width, m_Height, (int)m_Type, m_Param, m_ButtonID );
		}

		private static byte[] m_LayoutName = Gump.StringToBuffer( "hitbox" );

		public override void AppendTo( IGumpWriter disp )
		{
			disp.AppendLayout( m_LayoutName );
			disp.AppendLayout( m_X );
			disp.AppendLayout( m_Y );
			disp.AppendLayout( m_Width );
			disp.AppendLayout( m_Height );
			disp.AppendLayout( (int)m_Type );
			disp.AppendLayout( m_Param );
			disp.AppendLayout( m_ButtonID );
		}
	}
}
