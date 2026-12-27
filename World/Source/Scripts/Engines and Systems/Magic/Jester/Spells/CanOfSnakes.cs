using System;
using System.Collections.Generic;
using Server.Targeting;

namespace Server.Spells.Jester
{
	public class CanOfSnakes : JesterSpell
	{
		private static readonly Dictionary<Mobile, Timer> m_Table = new Dictionary<Mobile, Timer>();

		public static readonly SpellInfo SpellInfo = new SpellInfo(
				new SpellDefinition
				{
					SpellID = 260,
					IconGraphic = 20749,
					Name = "Can of Snakes",
					PowerWords = "How about some nuts?",
					Description = "Offer your foe a can of nuts, only for venomous snakes to burst out instead. The target is struck with poison damage, and the snakes will continue to bite them for another 10 seconds. The better your jester skills, the more damage is dealt. Opening another can on the same target will restart the biting.",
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
			Caster.Target = new InternalTarget( this );
		}

		public void Target( Mobile m )
		{
			if ( !Caster.CanSee( m ) )
			{
				Caster.SendLocalizedMessage( 500237 ); // Target can not be seen.
			}
			else if ( CheckHSequence( m ) )
			{
				m.FixedParticles( 0x374A, 10, 15, 5021, EffectLayer.Waist );
				m.PlaySound( 0x205 );

				double begging = Caster.Skills[SkillName.Begging].Value;
				double psychology = Caster.Skills[SkillName.Psychology].Value;

				int damage = 1 + (int)( (begging / 5) + (psychology / 4) );
				int biteDamage = 2 + (int)( (begging + psychology) / 15 );

				AOS.Damage( m, Caster, damage, 0, 0, 0, 100, 0 );

				if ( m.Alive && !m.Deleted )
				{
					RemoveEffect( m );

					Timer t = new BiteTimer( Caster, m, biteDamage );
					m_Table[m] = t;
					t.Start();

					m.SendMessage( "Venomous snakes are biting you!" );
				}

				Caster.PlaySound( Caster.Female ? 793 : 1065 );
				Caster.Say( "*gasp!*" );
			}

			FinishSequence();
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

			public BiteTimer( Mobile from, Mobile target, int damage ) : base( TimeSpan.FromSeconds( 1 ), TimeSpan.FromSeconds( 1 ), 5 )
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

				if ( m_From.Deleted || m_Target.Deleted || !m_Target.Alive || m_Target.Blessed || m_Target.Map == null || m_Target.Map == Map.Internal )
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

		private class InternalTarget : Target
		{
			private readonly CanOfSnakes m_Owner;

			public InternalTarget( CanOfSnakes owner ) : base( Core.ML ? 10 : 12, false, TargetFlags.Harmful )
			{
				m_Owner = owner;
			}

			protected override void OnTarget( Mobile from, object o )
			{
				if ( o is Mobile )
					m_Owner.Target( (Mobile)o );
			}

			protected override void OnTargetFinish( Mobile from )
			{
				m_Owner.FinishSequence();
			}
		}
	}
}
