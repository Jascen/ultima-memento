using System;
using System.Collections.Generic;
using Server.Engines.MobileEnhancement;
using Server.Engines.PartySystem;
using Server.Mobiles;
using Server.Targeting;

namespace Server.Spells.Shinobi
{
	public class TigerStrength : ShinobiSpell
	{
		public static readonly SpellInfo SpellInfo = new SpellInfo(
				new SpellDefinition
				{
					SpellID = 297,
					IconGraphic = 10878,
					Name = "Tiger Strength",
					PowerWords = "Taigasutorengusu",
					Description = "Calls forth a mystical tiger from the realm of Durama to fight at the ninja's side. As it fights, the tiger may imbue nearby allies with its strength and spirit, increasing their attack speed and damage for a short time.",
					ManaCost = 70,
					TithingCost = 75,
					MinSkill = 90,
					TargetType = TargetFlags.None
				},
				-1,
				0
			);

		public override TimeSpan CastDelayBase { get { return TimeSpan.FromSeconds( 3.0 ); } }
		public override double RequiredSkill{ get{ return SpellInfo.SpellDefinition.MinSkill; } }
		public override int RequiredTithing{ get{ return SpellInfo.SpellDefinition.TithingCost; } }
		public override int RequiredMana{ get{ return SpellInfo.SpellDefinition.ManaCost; } }

		public TigerStrength( Mobile caster, Item scroll ) : base( caster, scroll, SpellInfo )
		{
		}

		public override bool CheckCast()
		{
			if ( !base.CheckCast() )
				return false;

			if ( (Caster.Followers + 2) > Caster.FollowersMax )
			{
				Caster.SendLocalizedMessage( 1049645 ); // You have too many followers to summon that creature.
				return false;
			}

			return true;
		}

		public override void OnCast()
		{
			if ( CheckSequence() )
			{
				TimeSpan duration = TimeSpan.FromSeconds( (Caster.Skills[SkillName.Ninjitsu].Value * 12) );
				SpellHelper.Summon( new SummonedTiger(), Caster, 0x217, duration, false, false );
			}

			FinishSequence();
		}

		/// <summary>Buffs a random nearby party member of the tiger's master (or the master) who doesn't already have the buff.</summary>
		public static void ImbueNearbyAlly( SummonedTiger tiger )
		{
			var master = tiger.ControlMaster;
			if ( master == null )
				return;

			var party = Party.Get( master );
			var targets = new List<Mobile>();
			var enumerable = tiger.GetMobilesInRange( 10 );

			foreach ( Mobile m in enumerable )
			{
				if ( m != master && ( party == null || !party.Contains( m ) ) )
					continue;

				if ( m.Alive && VolatileBuffItem.Find( m, SpellInfo.SpellDefinition.Name ) == null )
					targets.Add( m );
			}

			enumerable.Free();

			if ( targets.Count == 0 )
				return;

			var target = targets[Utility.Random( targets.Count )];
			var bonus = (int)( master.Skills[SkillName.Ninjitsu].Value / 5 );
			Engine.Instance.AddEnhancement( target, new TigerStrengthRecipient( target, bonus, TimeSpan.FromMinutes( 2 ) ) );
		}

		private class TigerStrengthRecipient : TimeDependentRecipient<TigerStrength>
		{
			private readonly int m_Bonus;
			private VolatileBuffItem m_Item;

			public TigerStrengthRecipient( Mobile targetMobile, int bonus, TimeSpan duration ) : base( targetMobile, duration )
			{
				m_Bonus = bonus;
			}

			protected override void RemoveInternal()
			{
				var m = TargetMobile;
				m_Item.Delete();

				BuffInfo.RemoveBuff( m, BuffIcon.TigerStrength );
				m.SendMessage( "The effect of {0} wears off.", SpellInfo.SpellDefinition.Name );
			}

			protected override bool TryApplyInternal()
			{
				var m = TargetMobile;

				m_Item = new VolatileBuffItem( SpellInfo.SpellDefinition.Name );
				m_Item.Attributes.WeaponSpeed = m_Bonus;
				m_Item.Attributes.WeaponDamage = m_Bonus;
				m.AddItem( m_Item );

				m.SendMessage( "The tiger's spirit lends you its strength." );

				// 1042971: ~1_NOTHING~, 1114773: ~1_VAL~<br>~2_VAL~
				// Avoid the words "weapon damage", which TazUO reformats as a min-max range
				string args = String.Format( "+{0}% swing speed\t+{0}% damage increase", m_Bonus );
				BuffInfo.RemoveBuff( m, BuffIcon.TigerStrength );
				BuffInfo.AddBuff( m, new BuffInfo( BuffIcon.TigerStrength, 1042971, 1114773, Duration, null, SpellInfo.SpellDefinition.Name ) { SecondaryArgs = args } );

				return true;
			}
		}
	}
}
