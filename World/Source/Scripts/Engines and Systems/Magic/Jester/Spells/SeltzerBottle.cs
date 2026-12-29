using System;
using Server.Targeting;
using Server.Items;
using Server.Mobiles;
using Server.Network;

namespace Server.Spells.Jester
{
	public class SeltzerBottle : JesterSpell
	{
		private const int HatRange = 2;

		public static readonly SpellInfo SpellInfo = new SpellInfo(
				new SpellDefinition
				{
					SpellID = 268,
					IconGraphic = 20755,
					Name = "Seltzer Bottle",
					PowerWords = "Are you thirsty?",
					Description = "Offer a refreshing drink that heals yourself, another player, or a pet. The better your jester skills, the more they are healed. It cannot help those who are poisoned or mortally wounded.<br><br>Hat: aim at a trick hat to spray from the other hat, healing every friend within 2 tiles of it for half as much.",
					ManaCost = 20,
					TithingCost = 50,
					MinSkill = 10,
					TargetType = TargetFlags.Beneficial
				},
				-1,
				0
			);

		public override TimeSpan CastDelayBase { get { return TimeSpan.FromSeconds( 2.0 ); } }
		public override int RequiredTithing{ get{ return SpellInfo.SpellDefinition.TithingCost; } }
		public override double RequiredSkill{ get{ return SpellInfo.SpellDefinition.MinSkill; } }
		public override int RequiredMana{ get{ return SpellInfo.SpellDefinition.ManaCost; } }

		public SeltzerBottle( Mobile caster, Item scroll ) : base( caster, scroll, SpellInfo )
		{
		}

		public override void OnCast()
		{
			switch ( Utility.Random( 3 ))
			{
				case 0: Caster.PlaySound( Caster.Female ? 794 : 1066 ); break;
				case 1: Caster.PlaySound( Caster.Female ? 801 : 1073 ); break;
			}

			Caster.Target = new TrickTarget( this, 10, TargetFlags.Beneficial, Target, TargetHat );
		}

		private void Target( Mobile m )
		{
			if ( !IsFriend( m ) )
			{
				Caster.SendMessage( "That trick is only for your friends." );
			}
			else if ( m is Golem )
			{
				Caster.LocalOverheadMessage( MessageType.Regular, 0x3B2, 500951 ); // You cannot heal that.
			}
			else if ( m.IsDeadBondedPet )
			{
				Caster.SendLocalizedMessage( 1060177 ); // You cannot heal a creature that is already dead!
			}
			else if ( m.Poisoned || MortalStrike.IsWounded( m ) )
			{
				Caster.LocalOverheadMessage( MessageType.Regular, 0x22, ( Caster == m ) ? 1005000 : 1010398 );
			}
			else if ( CheckBSequence( m ) )
			{
				SpellHelper.Turn( Caster, m );
				Squirt( m );
				Refresh( m, GetHealing() );
			}
		}

		private void TargetHat( LinkedHat hat )
		{
			if ( !CheckSequence() )
				return;

			LinkedHat exit = hat.Partner;

			SpellHelper.Turn( Caster, hat );
			Squirt( hat );
			Effects.SendLocationEffect( exit.Location, exit.Map, 0x23B2, 20 );

			foreach ( Mobile m in GetMobiles( exit, HatRange, true, CanRefresh ) )
			{
				Caster.DoBeneficial( m );
				Refresh( m, GetHealing() / 2 );
			}
		}

		private bool CanRefresh( Mobile m )
		{
			return IsFriend( m )
				&& !( m is Golem )
				&& !m.IsDeadBondedPet
				&& !m.Poisoned
				&& !MortalStrike.IsWounded( m )
				&& Caster.CanBeBeneficial( m, false );
		}

		private int GetHealing()
		{
			int healing = 1 + (int)( (Caster.Skills[SkillName.Begging].Value / 5) + (Caster.Skills[SkillName.Psychology].Value / 5) );

			return MyServerSettings.PlayerLevelMod( healing, Caster );
		}

		private void Squirt( IEntity to )
		{
			Effects.SendMovingParticles( Caster, to, 0x3818, 7, 0, false, false, 0x84B, 0, 0, 0, 0, 0 );
			Caster.PlaySound( 0x025 );
		}

		private void Refresh( Mobile m, int amount )
		{
			SpellHelper.Heal( amount, m, Caster );
			m.FixedParticles( 0x376A, 9, 32, 5030, EffectLayer.Waist );
			m.PlaySound( 0x202 );
		}
	}
}
