using System;
using System.Collections.Generic;

namespace Server.Items
{
	// One end of the pair placed by Hat Trick. Hats do nothing by themselves: other tricks look for them.
	public class LinkedHat : Item
	{
		private static readonly TimeSpan Duration = TimeSpan.FromSeconds( 30.0 );
		private static readonly Dictionary<Mobile, LinkedHat> m_Active = new Dictionary<Mobile, LinkedHat>();

		private readonly Mobile m_Owner;
		private LinkedHat m_Partner;
		private readonly DateTime m_Placed;
		private Timer m_Timer;

		[CommandProperty( AccessLevel.GameMaster )]
		public Mobile Owner { get { return m_Owner; } }

		[CommandProperty( AccessLevel.GameMaster )]
		public LinkedHat Partner { get { return m_Partner; } }

		private LinkedHat( Mobile owner, int hue ) : base( 0x171C )
		{
			Name = "a trick hat";
			Hue = hue;
			Movable = false;

			m_Owner = owner;
			m_Placed = DateTime.Now;
		}

		public LinkedHat( Serial serial ) : base( serial )
		{
		}

		public static void PlacePair( Mobile owner, Point3D first, Point3D second, Map map )
		{
			LinkedHat old;
			if ( m_Active.TryGetValue( owner, out old ) )
				old.Delete();

			int hue = Utility.RandomColor( 0 ); // Shared, so that players can tell pairs apart
			LinkedHat a = new LinkedHat( owner, hue );
			LinkedHat b = new LinkedHat( owner, hue );

			a.m_Partner = b;
			b.m_Partner = a;

			a.MoveToWorld( first, map );
			b.MoveToWorld( second, map );

			m_Active[owner] = a;
			a.m_Timer = Timer.DelayCall( Duration, new TimerCallback( a.Delete ) );
		}

		// Finds the hat a player clicked, either directly or through its tile. Clicking a mobile never counts as clicking a hat.
		public static LinkedHat Find( Mobile caster, object targeted )
		{
			LinkedHat clicked = targeted as LinkedHat;
			if ( clicked != null )
				return clicked.IsLinked ? clicked : null;

			IPoint3D p = targeted as IPoint3D;
			if ( p == null || targeted is Mobile || caster.Map == null )
				return null;

			Item item = targeted as Item;
			if ( item != null && item.Parent != null )
				return null;

			Spells.SpellHelper.GetSurfaceTop( ref p );

			return FindNear( caster, new Point3D( p ), caster.Map, 0 );
		}

		// Finds the closest hat, then the caster's own, then the newest
		public static LinkedHat FindNear( Mobile caster, Point3D loc, Map map, int range )
		{
			if ( map == null || map == Map.Internal )
				return null;

			LinkedHat best = null;
			int bestDistance = 0;
			IPooledEnumerable eable = map.GetItemsInRange( loc, range );

			foreach ( Item found in eable )
			{
				LinkedHat hat = found as LinkedHat;

				if ( hat == null || !hat.IsLinked || Math.Abs( hat.Z - loc.Z ) >= 16 )
					continue;

				int distance = Math.Max( Math.Abs( hat.X - loc.X ), Math.Abs( hat.Y - loc.Y ) );

				if ( best == null || distance < bestDistance || ( distance == bestDistance && hat.IsBetterThan( best, caster ) ) )
				{
					best = hat;
					bestDistance = distance;
				}
			}

			eable.Free();

			return best;
		}

		public bool IsUnder( Mobile m )
		{
			return m.Map == Map && m.X == X && m.Y == Y && Math.Abs( m.Z - Z ) < 16;
		}

		public static bool IsOnHat( Mobile caster, Mobile m )
		{
			return FindNear( caster, m.Location, m.Map, 0 ) != null;
		}

		private bool IsLinked
		{
			get { return !Deleted && m_Partner != null && !m_Partner.Deleted && m_Partner.Map == Map; }
		}

		// The caster's own hat wins, then the newest one
		private bool IsBetterThan( LinkedHat other, Mobile caster )
		{
			bool mine = m_Owner == caster;

			if ( mine != ( other.m_Owner == caster ) )
				return mine;

			return m_Placed > other.m_Placed;
		}

		public override void OnAfterDelete()
		{
			base.OnAfterDelete();

			if ( m_Timer != null )
			{
				m_Timer.Stop();
				m_Timer = null;
			}

			LinkedHat active;
			if ( m_Owner != null && m_Active.TryGetValue( m_Owner, out active ) && active == this )
				m_Active.Remove( m_Owner );

			LinkedHat partner = m_Partner;
			m_Partner = null;

			if ( partner != null && !partner.Deleted )
				partner.Delete();
		}

		public override void Serialize( GenericWriter writer )
		{
			base.Serialize( writer );
			writer.Write( (int) 0 ); // version
		}

		public override void Deserialize( GenericReader reader )
		{
			base.Deserialize( reader );
			int version = reader.ReadInt();

			Delete(); // Hats do not survive a restart
		}
	}
}
