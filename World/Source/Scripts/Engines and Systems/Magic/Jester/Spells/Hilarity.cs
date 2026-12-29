using System;
using Server.Items;
using Server.Targeting;
using Server.Mobiles;
using Server.Spells.Chivalry;

namespace Server.Spells.Jester
{
	public class Hilarity : JesterSpell
	{
		private const double MinAreaSeconds = 2.0;

		public static readonly SpellInfo SpellInfo = new SpellInfo(
				new SpellDefinition
				{
					SpellID = 263,
					IconGraphic = 20750,
					Name = "Hilarity",
					PowerWords = "Have you heard this one?",
					Description = "Tell a joke and leave your target frozen in laughter. Others within earshot are frozen for a quarter as long. Any damage ends the laughter. Your jester skills improve the duration and range, while tougher audiences recover sooner.<br><br>Hat: aim at a trick hat to be heard from the other hat, freezing everyone near it for a quarter as long.",
					ManaCost = 50,
					TithingCost = 40,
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

		public Hilarity( Mobile caster, Item scroll ) : base( caster, scroll, SpellInfo )
		{
		}

		public override void OnCast()
		{
			Caster.Target = new TrickTarget( this, 10, TargetFlags.Harmful, Target, TargetHat );
		}

		private void Target( Mobile m )
		{
			if ( m.Frozen || m.Paralyzed || (m.Spell != null && m.Spell.IsCasting && !(m.Spell is PaladinSpell)) )
			{
				Caster.SendLocalizedMessage( 1061923 ); // The target is already frozen.
			}
			else if ( CheckHSequence( m ) )
			{
				Laugh( m, Timed( m, Caster ) );
				LaughAround( Caster );
				ChucklesJester.DoJokes( Caster );
			}
		}

		private void TargetHat( LinkedHat hat )
		{
			if ( CheckSequence() )
			{
				LaughAround( hat.Partner );
				ChucklesJester.DoJokes( Caster );
			}
		}

		private void LaughAround( IEntity center )
		{
			foreach ( Mobile m in GetEnemies( Caster, center, Buff( Caster, "range" ), true ) )
			{
				if ( m.Frozen || m.Paralyzed )
					continue;

				Caster.DoHarmful( m, true );
				Laugh( m, Math.Max( MinAreaSeconds, Timed( m, Caster ) / 4 ) );
			}
		}

		private void Laugh( Mobile m, double seconds )
		{
			TimeSpan duration = TimeSpan.FromSeconds( seconds );

			m.Paralyze( duration );
			BuffInfo.RemoveBuff( m, BuffIcon.Hilarity );
			BuffInfo.AddBuff( m, new BuffInfo( BuffIcon.Hilarity, 1063520, duration, m ) );
			DoReaction( m );
			HarmfulSpell( m );
		}

		public static void DoReaction( Mobile m )
		{
			switch ( Utility.Random( 3 ))
			{
				case 0: Effects.PlaySound( m.Location, m.Map, m.Female ? 780 : 1051 ); m.Say( "*claps*" ); break;
				case 1: Effects.PlaySound( m.Location, m.Map, m.Female ? 794 : 1066 ); m.Say( "*giggles*" ); break;
				case 2: Effects.PlaySound( m.Location, m.Map, m.Female ? 801 : 1073 ); m.Say( "*laughs*" ); break;
			}
		}

		public static double Timed( Mobile m, Mobile caster )
		{
			double duration;

			int secs = (int)( caster.Skills[SkillName.Psychology].Value + ( ( caster.Skills[SkillName.Psychology].Value + caster.Skills[SkillName.Begging].Value ) / 8 ) );

			int level = 0;
				if ( m is BaseCreature ){ level = Server.Misc.IntelligentAction.GetCreatureLevel( m ); }
				else if ( m is PlayerMobile ){ level = Server.Misc.GetPlayerInfo.GetPlayerLevel( m ); }

			secs = secs - level;

			if ( secs < 5 )
				secs = 5;

			duration = secs;

			return duration;
		}
	}
}
