using System;
using System.Collections.Generic;
using Server.Targeting;
using Server.Items;

namespace Server.Spells.Jester
{
	public class FlowerPower : JesterSpell
	{
		public static readonly SpellInfo SpellInfo = new SpellInfo(
				new SpellDefinition
				{
					SpellID = 262,
					IconGraphic = 20748,
					Name = "Flower Power",
					PowerWords = "Want to smell the flower?",
					Description = "Offer a foe a flower that sprays poisonous slime. The better your jester skills, the more damage is dealt. A foe standing on a trick hat takes double damage.<br><br>Hat: aim at a trick hat to spray from the other hat. A foe standing there takes double damage. If nobody is there, slime covers the ground around it and harms foes who step in it.",
					ManaCost = 20,
					TithingCost = 50,
					MinSkill = 10,
					TargetType = TargetFlags.Harmful
				},
				-1,
				0
			);

		public override TimeSpan CastDelayBase { get { return TimeSpan.FromSeconds( 2.0 ); } }
		public override int RequiredTithing{ get{ return SpellInfo.SpellDefinition.TithingCost; } }
		public override double RequiredSkill{ get{ return SpellInfo.SpellDefinition.MinSkill; } }
		public override int RequiredMana{ get{ return SpellInfo.SpellDefinition.ManaCost; } }

		public FlowerPower( Mobile caster, Item scroll ) : base( caster, scroll, SpellInfo )
		{
		}

		public override void OnCast()
		{
			switch ( Utility.Random( 3 ))
			{
				case 0: Caster.PlaySound( Caster.Female ? 794 : 1066 ); break;
				case 1: Caster.PlaySound( Caster.Female ? 801 : 1073 ); break;
			}

			Caster.Target = new TrickTarget( this, 10, TargetFlags.Harmful, Target, TargetHat );
		}

		public override bool DelayedDamage{ get{ return true; } }

		private void Target( Mobile m )
		{
			if ( CheckFoe( m ) && CheckHSequence( m ) )
			{
				SpellHelper.Turn( Caster, m );
				Squirt( m );
				Splash( m, LinkedHat.IsOnHat( Caster, m ) );
			}
		}

		private void TargetHat( LinkedHat hat )
		{
			if ( !CheckSequence() )
				return;

			LinkedHat exit = hat.Partner;
			List<Mobile> targets = GetEnemies( Caster, exit, 0, false );
			targets.RemoveAll( m => !exit.IsUnder( m ) );

			SpellHelper.Turn( Caster, hat );
			Squirt( hat );

			if ( targets.Count == 0 )
			{
				PoisonousPuddle.Spray( Caster, exit.Location, exit.Map );
				return;
			}

			foreach ( Mobile m in targets )
			{
				Caster.DoHarmful( m, true );
				Splash( m, true );
			}
		}

		private void Squirt( IEntity to )
		{
			Effects.SendMovingParticles( Caster, to, 0x3818, 7, 0, false, false, 0xB44, 0, 0, 0, 0, 0 );
			Caster.PlaySound( 0x025 );
		}

		private void Splash( Mobile m, bool doubled )
		{
			int damage = GetHitDamage();

			Effects.SendLocationEffect( m.Location, m.Map, 0x23B2, 20, 0xB50, 0 );
			AOS.Damage( m, Caster, doubled ? damage * 2 : damage, 0, 0, 0, 100, 0 );
		}
	}
}

namespace Server.Items
{
	// Slime that only harms the jester's enemies
	public class PoisonousPuddle : MonsterSplatter
	{
		private PoisonousPuddle( Mobile source ) : base( source )
		{
			Name = "poisonous slime"; // MonsterSplatter picks its damage by name
			Hue = 1167;
		}

		public PoisonousPuddle( Serial serial ) : base( serial )
		{
		}

		// Covers a tile and the 8 around it, replacing any puddles the caster already has there
		public static void Spray( Mobile caster, Point3D center, Map map )
		{
			List<Item> old = new List<Item>();
			IPooledEnumerable eable = map.GetItemsInRange( center, 1 );

			foreach ( Item item in eable )
			{
				PoisonousPuddle puddle = item as PoisonousPuddle;

				if ( puddle != null && puddle.Owner == caster )
					old.Add( puddle );
			}

			eable.Free();

			foreach ( Item item in old )
				item.Delete();

			Effects.PlaySound( center, map, 0x026 );

			for ( int x = center.X - 1; x <= center.X + 1; ++x )
			{
				for ( int y = center.Y - 1; y <= center.Y + 1; ++y )
				{
					int z = center.Z;

					if ( ( x != center.X || y != center.Y ) && !map.CanFit( x, y, z, 16, false, false ) )
					{
						z = map.GetAverageZ( x, y );

						if ( Math.Abs( z - center.Z ) >= 16 || !map.CanFit( x, y, z, 16, false, false ) )
							continue;
					}

					new PoisonousPuddle( caster ).MoveToWorld( new Point3D( x, y, z ), map );
				}
			}
		}

		public override bool OnMoveOver( Mobile m )
		{
			if ( Owner == null || !Spells.Jester.JesterSpell.IsEnemy( Owner, m ) )
				return true;

			return base.OnMoveOver( m );
		}

		public override void Serialize( GenericWriter writer )
		{
			base.Serialize( writer );
			writer.Write( (int) 0 ); // version
		}

		public override void Deserialize( GenericReader reader )
		{
			base.Deserialize( reader ); // Also deletes it
			int version = reader.ReadInt();
		}
	}
}
