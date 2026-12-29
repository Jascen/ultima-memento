using System;
using Server.Items;
using Server.Mobiles;
using Server.Targeting;

namespace Server.Spells.Jester
{
	public class PoppingBalloon : JesterSpell
	{
		public static readonly SpellInfo SpellInfo = new SpellInfo(
				new SpellDefinition
				{
					SpellID = 266,
					IconGraphic = 20746,
					Name = "Popping Balloon",
					PowerWords = "Would you like a balloon?",
					Description = "Everyone likes balloons, until they get one of yours. It floats toward the foe you choose and bursts into flame as soon as it attacks or is struck. Your jester skills improve the damage and the size of the explosion.<br><br>Hat: aim at a trick hat to send the balloon through it. It bursts at the other hat, burning foes within 2 tiles.",
					ManaCost = 20,
					TithingCost = 100,
					MinSkill = 10,
					TargetType = TargetFlags.Harmful
				},
				-1,
				0
			);

		public override TimeSpan CastDelayBase { get { return TimeSpan.FromSeconds( 3.0 ); } }
		public override int RequiredTithing{ get{ return SpellInfo.SpellDefinition.TithingCost; } }
		public override double RequiredSkill{ get{ return SpellInfo.SpellDefinition.MinSkill; } }
		public override int RequiredMana{ get{ return SpellInfo.SpellDefinition.ManaCost; } }

		public PoppingBalloon( Mobile caster, Item scroll ) : base( caster, scroll, SpellInfo )
		{
		}

		public override void OnCast()
		{
			Caster.Target = new TrickTarget( this, 10, TargetFlags.Harmful, Target, TargetHat );
		}

		private void Target( Mobile m )
		{
			if ( !CheckFoe( m ) || !SpellHelper.CheckTown( Caster, Caster ) )
				return;

			if ( Caster.Followers + SummonedPrank.FollowerSlots > Caster.FollowersMax )
			{
				Caster.SendMessage( "You have too many followers to blow up a balloon." );
			}
			else if ( CheckHSequence( m ) )
			{
				SpellHelper.Turn( Caster, m );
				SummonedPrank.SendBalloon( Caster, m );
				Giggle();
			}
		}

		private void TargetHat( LinkedHat hat )
		{
			if ( CheckSequence() )
			{
				SpellHelper.Turn( Caster, hat );
				ShowPuff( hat.Location, hat.Map );
				SummonedPrank.PopBalloon( Caster, hat.Partner );
				Giggle();
			}
		}

		private void Giggle()
		{
			Caster.PlaySound( Caster.Female ? 794 : 1066 );
			Caster.Say( "*giggles*" );
		}
	}
}