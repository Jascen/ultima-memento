using System;
using Server;
using Server.Items;
using Server.Targeting;
using Server.Network;
using System.Collections.Generic;
using System.Collections;
using Server.Regions;
using Server.Multis;
using Server.Misc;
using Server.Spells;

namespace Server.Mobiles
{
	public class SummonedPrank : BaseCreature
	{
		public override bool DeleteCorpseOnDeath { get { return true; } }
		public override bool DeleteOnRelease{ get{ return true; } }

		public const int FollowerSlots = 3;
		private const int HatRange = 2;

		private SummonedPrank( Mobile owner, int time, int range, int slots ): base( AIType.AI_Melee, FightMode.Closest, 10, 1, 0.3, 0.6 )
		{
			Name = "a balloon";
			Body = 1026;
			Hue = Utility.RandomList( 0xB3D, 0xB3E, 0xB3F, 0xB40, 0xAD1, 0x9A2, 0x94C, 0x916, 0x947, 0x92E, 0x88E, 0x855 );
			NameHue = 0x3B2;

			Timer.DelayCall( TimeSpan.FromSeconds( (double)(time) ), new TimerCallback( Delete ) );

			int damage = Server.Spells.Jester.JesterSpell.Buff( owner, "hurts" );

			// Strength is the explosion's damage and dexterity its range
			SetStr( damage );
			SetDex( range );
			SetInt( 10 );

			SetHits( damage );
			SetMana( 0 );

			DamageMin = 0;
			DamageMax = 0;
			PhysicalDamage = 100;
			VirtualArmor = 0;

			Fame = 0;
			Karma = 0;
			ControlSlots = slots;
			ControlMaster = owner;
			Controlled = true;
		}

		public override bool IsScaredOfScaryThings{ get{ return false; } }
		public override bool BleedImmune{ get{ return true; } }
		public override bool BardImmune{ get{ return true; } }
		public override bool ShowFameTitle{ get{ return false; } }
		public override bool AlwaysAttackable{ get{ return true; } }
		public override Poison PoisonImmune{ get{ return Poison.Lethal; } }

		private bool m_Triggered;

		// Floats toward the target and explodes on its first attack
		public static void SendBalloon( Mobile from, Mobile target )
		{
			Map map = from.Map;
			Point3D loc = from.Location;

			int time = Server.Spells.Jester.JesterSpell.Buff( from, "time" );
			int range = Server.Spells.Jester.JesterSpell.Buff( from, "range" );

			SummonedPrank prank = new SummonedPrank( from, time, range, FollowerSlots );

			bool validLocation = false;

			for ( int j = 0; !validLocation && j < 10; ++j )
			{
				int x = from.X + Utility.Random( 3 ) - 1;
				int y = from.Y + Utility.Random( 3 ) - 1;
				int z = map.GetAverageZ( x, y );

				if ( validLocation = map.CanFit( x, y, from.Z, 16, false, false ) )
					loc = new Point3D( x, y, from.Z );
				else if ( validLocation = map.CanFit( x, y, z, 16, false, false ) )
					loc = new Point3D( x, y, z );
			}

			prank.MoveToWorld( loc, map );
			prank.ControlTarget = target;
			prank.ControlOrder = OrderType.Attack;
			prank.Combatant = target;
		}

		// Comes out of a trick hat and explodes there a moment later
		public static void PopBalloon( Mobile from, Item hat )
		{
			SummonedPrank prank = new SummonedPrank( from, 5, HatRange, 0 );

			prank.CantWalk = true;
			prank.ControlOrder = OrderType.Stay;
			prank.MoveToWorld( hat.Location, hat.Map );

			Timer.DelayCall( TimeSpan.FromSeconds( 1.0 ), delegate { BlowUp( prank ); } );
		}

		// Swings that miss have no event of their own, so being in reach of the target counts as the attack
		public override void OnThink()
		{
			base.OnThink();

			if ( !Deleted && ControlOrder == OrderType.Attack && ControlTarget != null && ControlTarget.Alive && InRange( ControlTarget, 1 ) && InLOS( ControlTarget ) )
				BlowUp( this );
		}

		public override void OnGaveMeleeAttack( Mobile defender )
		{
			base.OnGaveMeleeAttack( defender );
			BlowUp( this );
		}

		public override void OnGotMeleeAttack( Mobile attacker )
		{
			base.OnGotMeleeAttack( attacker );
			BlowUp( this );
		}

		public override bool OnBeforeDeath()
		{
			BlowUp( this );
			return base.OnBeforeDeath();
		}

		private static void BlowUp( SummonedPrank from )
		{
			if ( from.Deleted || from.m_Triggered )
				return;

			from.m_Triggered = true;

			Mobile master = from.GetMaster();

			// The internal map means that the jester logged out
			if ( master != null && master.Map != null && master.Map != Map.Internal )
			{
				Effects.SendLocationParticles( EffectItem.Create( from.Location, from.Map, EffectItem.DefaultDuration ), 0x3709, 10, 30, 5052 );
				Effects.PlaySound( from.Location, from.Map, 0x664 );

				List<Mobile> targets = Server.Spells.Jester.JesterSpell.GetEnemies( master, from, from.RawDex, true );
				Mobile chosen = from.ControlTarget;

				// The jester picked this one on purpose, so it is hit even if it would count as a bystander
				if ( from.ControlOrder == OrderType.Attack && chosen != null && !targets.Contains( chosen ) && from.InRange( chosen, from.RawDex ) && from.InLOS( chosen ) && master.CanBeHarmful( chosen, false ) )
					targets.Add( chosen );

				foreach ( Mobile m in targets )
				{
					master.DoHarmful( m, true );
					Effects.SendLocationParticles( EffectItem.Create( m.Location, m.Map, EffectItem.DefaultDuration ), 0x3728, 8, 20, 0, 0, 5042, 0 );
					AOS.Damage( m, master, from.RawStr, 0, 100, 0, 0, 0 );
				}
			}

			from.Delete();
		}

		public SummonedPrank( Serial serial ) : base( serial )
		{
		}

		public override void Serialize( GenericWriter writer )
		{
			base.Serialize( writer );
			writer.Write( (int) 0 );
		}

		public override void Deserialize( GenericReader reader )
		{
			base.Deserialize( reader );
			int version = reader.ReadInt();
			Timer.DelayCall( TimeSpan.FromSeconds( 10.0 ), new TimerCallback( Delete ) );
		}
	}
}