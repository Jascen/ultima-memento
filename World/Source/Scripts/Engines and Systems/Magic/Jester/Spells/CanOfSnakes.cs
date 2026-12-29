using System;
using System.Collections.Generic;
using Server.Items;
using Server.Targeting;

namespace Server.Spells.Jester
{
	public class CanOfSnakes : JesterSpell
	{
		private const int BiteCount = 6;
		private const int HatRange = 3;
		private const int LethalRange = 2;

		private static readonly Dictionary<Mobile, Timer> m_Table = new Dictionary<Mobile, Timer>();

		public static readonly SpellInfo SpellInfo = new SpellInfo(
				new SpellDefinition
				{
					SpellID = 260,
					IconGraphic = 20749,
					Name = "Can of Snakes",
					PowerWords = "How about some nuts?",
					Description = "Offer your foe a can of nuts, only for venomous snakes to burst out. The target is struck with poison damage, poisoned, and bitten every second for 6 seconds. Your jester skills improve all three, and Poisoning strengthens the poison, which is deadliest within 2 tiles of you. Another can restarts the biting.<br><br>Hat: aim at a trick hat to strike every foe within 3 tiles of the other hat once. Only a foe standing on that hat is poisoned.",
					ManaCost = 40,
					TithingCost = 200,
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

		public CanOfSnakes( Mobile caster, Item scroll ) : base( caster, scroll, SpellInfo )
		{
		}

		public override void OnCast()
		{
			Caster.Target = new TrickTarget( this, 10, TargetFlags.Harmful, Target, TargetHat );
		}

		private void Target( Mobile m )
		{
			if ( CheckFoe( m ) && CheckHSequence( m ) )
			{
				SpellHelper.Turn( Caster, m );
				Strike( m, true );

				if ( m.Alive && !m.Deleted )
				{
					int biteDamage = 2 + (int)( (Caster.Skills[SkillName.Begging].Value + Caster.Skills[SkillName.Psychology].Value) / 15 );

					RemoveEffect( m );

					Timer t = new BiteTimer( Caster, m, biteDamage );
					m_Table[m] = t;
					t.Start();

					m.SendMessage( "Venomous snakes are biting you!" );
				}

				Gasp();
			}
		}

		private void TargetHat( LinkedHat hat )
		{
			if ( !CheckSequence() )
				return;

			LinkedHat exit = hat.Partner;

			SpellHelper.Turn( Caster, hat );
			ShowPuff( hat.Location, hat.Map );
			ShowPuff( exit.Location, exit.Map );

			foreach ( Mobile m in GetEnemies( Caster, exit, HatRange, true ) )
			{
				Caster.DoHarmful( m, true );
				Strike( m, exit.IsUnder( m ) );
			}

			Gasp();
		}

		private void Strike( Mobile m, bool poison )
		{
			int damage = 1 + (int)( (Caster.Skills[SkillName.Begging].Value / 5) + (Caster.Skills[SkillName.Psychology].Value / 4) );

			m.FixedParticles( 0x374A, 10, 15, 5021, EffectLayer.Waist );
			m.PlaySound( 0x205 );
			AOS.Damage( m, Caster, damage, 0, 0, 0, 100, 0 );

			if ( poison && m.Alive && !m.Deleted )
				m.ApplyPoison( Caster, GetPoison( m ) );
		}

		// Same levels as the Poison spell, with the average jester skill in place of Magery
		private Poison GetPoison( Mobile m )
		{
			double jester = ( Caster.Skills[SkillName.Begging].Value + Caster.Skills[SkillName.Psychology].Value ) / 2;
			Poison poison = PoisonImpl.GetLevelFor( Caster, jester );

			// Lethal also needs the jester to be close, even when the snakes come out of a trick hat
			if ( poison == Poison.Lethal && !Caster.InRange( m, LethalRange ) )
				return Poison.Deadly;

			return poison;
		}

		private void Gasp()
		{
			Caster.PlaySound( Caster.Female ? 793 : 1065 );
			Caster.Say( "*gasp!*" );
		}

		public static void RemoveEffect( Mobile m )
		{
			Timer t;

			if ( m_Table.TryGetValue( m, out t ) )
			{
				t.Stop();
				m_Table.Remove( m );
			}
		}

		private class BiteTimer : Timer
		{
			private readonly Mobile m_From;
			private readonly Mobile m_Target;
			private readonly int m_Damage;

			public BiteTimer( Mobile from, Mobile target, int damage ) : base( TimeSpan.FromSeconds( 1 ), TimeSpan.FromSeconds( 1 ), BiteCount )
			{
				m_From = from;
				m_Target = target;
				m_Damage = damage;
			}

			protected override void OnTick()
			{
				// A recast can replace this timer while its bite is already queued
				Timer current;
				if ( !m_Table.TryGetValue( m_Target, out current ) || current != this )
					return;

				// CanBeHarmful covers either side being dead, deleted or blessed. The internal map means logged out
				if ( m_From.Map == null || m_From.Map == Map.Internal || m_Target.Map == null || m_Target.Map == Map.Internal || !m_From.CanBeHarmful( m_Target, false ) )
				{
					RemoveEffect( m_Target );
					return;
				}

				// The timer is already stopped on the last bite. Clean up first, as it may be the killing blow
				if ( !Running )
					RemoveEffect( m_Target );

				m_Target.FixedParticles( 0x374A, 10, 15, 5021, EffectLayer.Waist );
				m_Target.PlaySound( 0xDB );
				AOS.Damage( m_Target, m_From, m_Damage, 0, 0, 0, 100, 0 );
			}
		}
	}
}
