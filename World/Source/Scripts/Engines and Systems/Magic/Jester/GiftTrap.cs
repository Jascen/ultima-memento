using System;
using System.Collections.Generic;
using Server.Spells.Jester;

namespace Server.Items
{
	// A Surprise Gift waiting on the ground
	public class GiftTrap : Item
	{
		public const int MaxPerJester = 3;
		public const int NormalRange = 2;
		public const int DetonatedRange = 4;

		private const int TriggerRange = 1;
		private const int LifetimeSeconds = 60;

		private static readonly Dictionary<Mobile, List<GiftTrap>> m_Active = new Dictionary<Mobile, List<GiftTrap>>();

		private Mobile m_Owner;
		private int m_Damage;
		private bool m_Armed;
		private bool m_Triggered;
		private Timer m_Timer;

		[CommandProperty( AccessLevel.GameMaster )]
		public Mobile Owner { get { return m_Owner; } }

		public GiftTrap( Mobile owner, int damage ) : base( Utility.Random( 0x232A, 2 ) )
		{
			Name = "a present";
			Hue = Utility.RandomColor( 0 );
			Movable = false;

			m_Owner = owner;
			m_Damage = damage;

			List<GiftTrap> list;
			if ( !m_Active.TryGetValue( owner, out list ) )
				m_Active[owner] = list = new List<GiftTrap>();

			list.Add( this );

			m_Timer = new TrapTimer( this );
			m_Timer.Start();
		}

		public GiftTrap( Serial serial ) : base( serial )
		{
		}

		public static int CountFor( Mobile owner )
		{
			List<GiftTrap> list;
			return m_Active.TryGetValue( owner, out list ) ? list.Count : 0;
		}

		public static GiftTrap Find( Point3D loc, Map map )
		{
			if ( map == null || map == Map.Internal )
				return null;

			GiftTrap result = null;
			IPooledEnumerable eable = map.GetItemsInRange( loc, 0 );

			foreach ( Item item in eable )
			{
				GiftTrap trap = item as GiftTrap;

				if ( trap != null && !trap.Deleted && !trap.m_Triggered && Math.Abs( trap.Z - loc.Z ) < 16 )
				{
					result = trap;
					break;
				}
			}

			eable.Free();

			return result;
		}

		public override bool HandlesOnMovement { get { return true; } }

		public override void OnMovement( Mobile m, Point3D oldLocation )
		{
			// Exploding can delete whoever is still in the middle of moving, so wait until the move is over
			if ( CanTrigger( m ) )
				Timer.DelayCall( TimeSpan.Zero, new TimerCallback( Trigger ) );
		}

		private bool CanTrigger( Mobile m )
		{
			return m_Armed && !m_Triggered && !Deleted && Utility.InRange( Location, m.Location, TriggerRange ) && Map == m.Map && JesterSpell.IsEnemy( m_Owner, m ) && Map.LineOfSight( (object)this, (object)m );
		}

		private bool OwnerIsGone
		{
			// The internal map means logged out
			get { return m_Owner == null || m_Owner.Deleted || !m_Owner.Alive || m_Owner.Map == null || m_Owner.Map == Map.Internal; }
		}

		private void Trigger()
		{
			if ( Deleted || m_Triggered )
				return;

			if ( OwnerIsGone )
				Delete();
			else
				Explode( m_Owner, m_Damage, NormalRange );
		}

		// Whoever sets it off gets the credit
		public void Explode( Mobile from, int damage, int range )
		{
			if ( Deleted || m_Triggered )
				return;

			m_Triggered = true;
			Explode( from, this, damage, range );
			Delete();
		}

		public static void Explode( Mobile from, IEntity center, int damage, int range )
		{
			List<Mobile> targets = JesterSpell.GetEnemies( from, center, range, true );
			LinkedHat hat = LinkedHat.FindNear( from, center.Location, center.Map, 0 );

			Effects.SendLocationEffect( center.Location, center.Map, 0x36BD, 20, 10 );
			Effects.PlaySound( center.Location, center.Map, 0x307 );

			foreach ( Mobile m in targets )
			{
				from.DoHarmful( m, true );
				Hit( from, m, damage, hat != null && hat.IsUnder( m ) );
			}
		}

		public static void Hit( Mobile from, Mobile m, int damage, bool doubled )
		{
			Effects.SendLocationEffect( m.Location, m.Map, 0x3822, 60, 10, 0, 0 );
			AOS.Damage( m, from, doubled ? damage * 2 : damage, false, 0, 0, 0, 0, 0, 100, 0, false, false, false );
		}

		public override void OnAfterDelete()
		{
			base.OnAfterDelete();

			if ( m_Timer != null )
			{
				m_Timer.Stop();
				m_Timer = null;
			}

			List<GiftTrap> list;
			if ( m_Owner != null && m_Active.TryGetValue( m_Owner, out list ) )
			{
				list.Remove( this );

				if ( list.Count == 0 )
					m_Active.Remove( m_Owner );
			}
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

			Delete(); // Gifts do not survive a restart
		}

		// Arms the trap on the first tick, then looks for enemies that did not walk into it
		private class TrapTimer : Timer
		{
			private readonly GiftTrap m_Trap;
			private int m_Seconds;

			public TrapTimer( GiftTrap trap ) : base( TimeSpan.FromSeconds( 1.0 ), TimeSpan.FromSeconds( 1.0 ) )
			{
				m_Trap = trap;
			}

			protected override void OnTick()
			{
				if ( m_Trap.Deleted )
				{
					Stop();
					return;
				}

				if ( ++m_Seconds >= LifetimeSeconds || m_Trap.OwnerIsGone )
				{
					m_Trap.Delete();
					return;
				}

				m_Trap.m_Armed = true;

				if ( JesterSpell.GetEnemies( m_Trap.m_Owner, m_Trap, TriggerRange, true ).Count > 0 )
					m_Trap.Trigger();
			}
		}
	}
}
