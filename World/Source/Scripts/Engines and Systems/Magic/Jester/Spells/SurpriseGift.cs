using System;
using System.Collections.Generic;
using Server.Items;
using Server.Mobiles;
using Server.Targeting;

namespace Server.Spells.Jester
{
	public class SurpriseGift : JesterSpell
	{
		public static readonly SpellInfo SpellInfo = new SpellInfo(
				new SpellDefinition
				{
					SpellID = 269,
					IconGraphic = 20752,
					Name = "Surprise Gift",
					PowerWords = "Here is a gift for you!",
					Description = "Friend: a random buff for 60 seconds, one at a time.<br>Foe: chaos damage, doubled if they stand on a trick hat.<br>Ground: a trap for 60 seconds that explodes when a foe comes near. You can have 3. Aim at a gift on the ground to set off a larger explosion.<br>Hat: explodes at the other hat, dealing double to a foe standing on it, or leaves a trap there if no foe is near.",
					ManaCost = 20,
					TithingCost = 80,
					MinSkill = 10,
					TargetType = TargetFlags.None
				},
				-1,
				0
			);

		public override TimeSpan CastDelayBase { get { return TimeSpan.FromSeconds( 3.0 ); } }
		public override int RequiredTithing{ get{ return SpellInfo.SpellDefinition.TithingCost; } }
		public override double RequiredSkill{ get{ return SpellInfo.SpellDefinition.MinSkill; } }
		public override int RequiredMana{ get{ return SpellInfo.SpellDefinition.ManaCost; } }

		public SurpriseGift( Mobile caster, Item scroll ) : base( caster, scroll, SpellInfo )
		{
		}

		public override void OnCast()
		{
			Caster.Target = new TrickTarget( this, 10, TargetFlags.None, Target, TargetHat, TargetGround );
		}

		private void Target( Mobile m )
		{
			if ( IsFriend( m ) )
			{
				if ( GiftBuff.IsActive( m ) )
				{
					Caster.SendMessage( "They are still enjoying their last gift." );
				}
				else if ( CheckBSequence( m ) )
				{
					Throw( m );
					GiftBuff.Apply( m );
				}
			}
			else if ( CheckHSequence( m ) )
			{
				Throw( m );
				GiftTrap.Hit( Caster, m, GetHitDamage(), LinkedHat.IsOnHat( Caster, m ) );
			}
		}

		private void TargetHat( LinkedHat hat )
		{
			LinkedHat exit = hat.Partner;
			GiftTrap trap = GiftTrap.Find( exit.Location, exit.Map );

			if ( trap != null )
			{
				if ( CheckSequence() )
				{
					Throw( hat );
					trap.Explode( Caster, GetHitDamage(), GiftTrap.DetonatedRange );
				}
			}
			else if ( GetEnemies( Caster, exit, GiftTrap.NormalRange, true ).Count > 0 )
			{
				if ( CheckSequence() )
				{
					Throw( hat );
					GiftTrap.Explode( Caster, exit, GetHitDamage(), GiftTrap.NormalRange );
				}
			}
			else
			{
				PlaceTrap( hat, exit.Location );
			}
		}

		private void TargetGround( IPoint3D p )
		{
			Item item = p as Item;

			if ( item != null && item.Parent != null )
			{
				// The coordinates of a contained item are relative to its container
				Caster.SendLocalizedMessage( 501942 ); // That location is blocked.
				return;
			}

			GiftTrap trap = item as GiftTrap;

			if ( trap == null )
			{
				SpellHelper.GetSurfaceTop( ref p );
				trap = GiftTrap.Find( new Point3D( p ), Caster.Map );
			}

			if ( trap != null )
			{
				if ( CheckSequence() )
				{
					Throw( trap );
					trap.Explode( Caster, GetHitDamage(), GiftTrap.DetonatedRange );
				}

				return;
			}

			Point3D loc = new Point3D( p );

			if ( !Caster.Map.CanFit( loc, 16, false, false ) )
				Caster.SendLocalizedMessage( 501942 ); // That location is blocked.
			else
				PlaceTrap( null, loc );
		}

		private void PlaceTrap( LinkedHat entrance, Point3D loc )
		{
			if ( !SpellHelper.CheckTown( loc, Caster ) )
				return;

			if ( GiftTrap.CountFor( Caster ) >= GiftTrap.MaxPerJester )
			{
				Caster.SendMessage( "You already have {0} gifts waiting to be opened.", GiftTrap.MaxPerJester );
			}
			else if ( CheckSequence() )
			{
				GiftTrap trap = new GiftTrap( Caster, GetHitDamage() );
				trap.MoveToWorld( loc, Caster.Map );

				if ( entrance != null )
				{
					Throw( entrance );
					ShowPuff( loc, Caster.Map );
				}
				else
				{
					Giggle();
				}
			}
		}

		private void Throw( IEntity to )
		{
			SpellHelper.Turn( Caster, to );
			Effects.SendMovingEffect( Caster, to, 0x232A, 7, 0, false, false );
			Giggle();
		}

		private void Giggle()
		{
			Caster.PlaySound( Caster.Female ? 794 : 1066 );
			Caster.Say( "*giggles*" );
		}
	}

	// The random buff that friends get. It is never refreshed, and there is one per target no matter who gave it
	public static class GiftBuff
	{
		private const int Bonus = 10;
		private const string StatModName = "[Jester] Surprise Gift";
		private static readonly TimeSpan Duration = TimeSpan.FromSeconds( 60.0 );
		private static readonly HashSet<Mobile> m_Active = new HashSet<Mobile>();

		public static bool IsActive( Mobile m )
		{
			return m_Active.Contains( m );
		}

		public static void Apply( Mobile m )
		{
			List<ResistanceMod> resists = new List<ResistanceMod>();
			string text;

			switch ( Utility.Random( 4 ) )
			{
				case 0: AddStat( m, StatType.Str ); text = "strength"; break;
				case 1: AddStat( m, StatType.Dex ); text = "dexterity"; break;
				case 2: AddStat( m, StatType.Int ); text = "intelligence"; break;
				default:
				{
					for ( int i = 0; i < 5; ++i )
					{
						ResistanceMod mod = new ResistanceMod( (ResistanceType)i, Bonus );
						resists.Add( mod );
						m.AddResistanceMod( mod );
					}

					text = "to all resistances";
					break;
				}
			}

			text = String.Format( "+{0} {1}", Bonus, text );

			m_Active.Add( m );
			Timer.DelayCall( Duration, delegate { Remove( m, resists ); } );

			m.FixedParticles( 0x373A, 10, 15, 5018, EffectLayer.Waist );
			m.PlaySound( 0x1EA );
			m.SendMessage( "Your gift grants you {0}!", text );

			// 1042971: ~1_NOTHING~
			BuffInfo.AddBuff( m, new BuffInfo( BuffIcon.SurpriseGift, 1042971, 1042971, Duration, m, "Surprise Gift" ) { SecondaryArgs = text } );
		}

		private static void AddStat( Mobile m, StatType stat )
		{
			m.AddStatMod( new StatMod( stat, StatModName, Bonus, Duration ) );
		}

		private static void Remove( Mobile m, List<ResistanceMod> resists )
		{
			m_Active.Remove( m );

			if ( m.Deleted )
				return;

			m.RemoveStatMod( StatModName );

			foreach ( ResistanceMod mod in resists )
				m.RemoveResistanceMod( mod );

			BuffInfo.RemoveBuff( m, BuffIcon.SurpriseGift );
			m.SendMessage( "The joy of your gift wears off." );
		}
	}
}
