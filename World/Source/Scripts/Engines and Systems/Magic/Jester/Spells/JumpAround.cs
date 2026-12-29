using System;
using Server.Targeting;
using Server.Items;
using Server.Mobiles;
using Server.SkillHandlers;

namespace Server.Spells.Jester
{
	public class JumpAround : JesterSpell
	{
		private const int MaxRange = 6;
		private const double MinHidingToStealth = 30.0; // Same requirement as using the Stealth skill
		private static readonly TimeSpan IdleTimeout = TimeSpan.FromSeconds( 5.0 );

		public static readonly SpellInfo SpellInfo = new SpellInfo(
				new SpellDefinition
				{
					SpellID = 265,
					IconGraphic = 20754,
					Name = "Jump Around",
					PowerWords = "Now you see me...",
					Description = "Leap up to 6 tiles away. You can keep jumping without performing the trick again, until you cancel, wait 5 seconds, fumble a jump, or run out of mana or pranks. Each jump has its own cost.<br><br>Hat: aim at a trick hat, or the ground it is on, to come out of the other hat. You will then try to hide and move stealthily.",
					ManaCost = 20,
					TithingCost = 20,
					MinSkill = 10,
					TargetType = TargetFlags.Beneficial
				},
				-1,
				0
			);

		public override TimeSpan CastDelayBase { get { return TimeSpan.FromSeconds( 0.5 ); } }
		public override int RequiredTithing{ get{ return SpellInfo.SpellDefinition.TithingCost; } }
		public override double RequiredSkill{ get{ return SpellInfo.SpellDefinition.MinSkill; } }
		public override int RequiredMana{ get{ return SpellInfo.SpellDefinition.ManaCost; } }

		private bool m_StopJumping;
		private bool m_UsedHat;

		public JumpAround( Mobile caster, Item scroll ) : base( caster, scroll, SpellInfo )
		{
		}

		public override bool CheckCast()
		{
			if ( !base.CheckCast() )
				return false;

			if ( Server.Misc.WeightOverloading.IsOverloaded( Caster ) )
			{
				Caster.SendLocalizedMessage( 502359, "", 0x22 ); // Thou art too encumbered to move.
				return false;
			}

			return SpellHelper.CheckTravel( Caster, TravelCheckType.TeleportFrom );
		}

		public override void OnCast()
		{
			Caster.Target = new InternalTarget( this );
		}

		public void Target( object targeted )
		{
			IPoint3D orig = targeted as IPoint3D;
			Map map = Caster.Map;

			if ( orig == null || map == null )
				return;

			Item item = targeted as Item;
			LinkedHat hat = LinkedHat.Find( Caster, targeted );
			IPoint3D p = hat != null ? hat.Partner : orig;

			if ( hat == null )
				SpellHelper.GetSurfaceTop( ref p );

			Point3D to = new Point3D( p );

			if ( Server.Misc.WeightOverloading.IsOverloaded( Caster ) )
			{
				Caster.SendLocalizedMessage( 502359, "", 0x22 ); // Thou art too encumbered to move.
				m_StopJumping = true;
			}
			else if ( !SpellHelper.CheckTravel( Caster, TravelCheckType.TeleportFrom ) )
			{
				m_StopJumping = true;
			}
			else if ( item != null && item.Parent != null )
			{
				// The coordinates of a contained item are relative to its container
				Caster.SendLocalizedMessage( 501942 ); // That location is blocked.
			}
			else if ( !SpellHelper.CheckTravel( Caster, map, to, TravelCheckType.TeleportTo ) )
			{
			}
			else if ( !map.CanSpawnMobile( to.X, to.Y, to.Z, hat == null ) ) // Someone standing on a hat does not block it
			{
				Caster.SendLocalizedMessage( 501942 ); // That location is blocked.
			}
			else if ( SpellHelper.CheckMulti( to, map ) )
			{
				Caster.SendLocalizedMessage( 501942 ); // That location is blocked.
			}
			else if ( CheckSequence() )
			{
				if ( Caster is PlayerMobile )
					BaseCreature.TeleportPets( Caster, to, map, false );

				SpellHelper.Turn( Caster, orig );

				ShowPuff( Caster.Location, map );

				Caster.Location = to;
				Caster.ProcessDelta();

				ShowPuff( to, map );

				Caster.PlaySound( Caster.Female ? 779 : 1050 );
				Caster.Say( "*ah ha!*" );

				m_UsedHat = hat != null;
			}
			else
			{
				m_StopJumping = true;
			}
		}

		private void OnTargetFinished()
		{
			FinishSequence();

			// Hiding is refused while a spell is active, so this has to wait for the sequence to end
			if ( m_UsedHat )
				TryToVanish();

			if ( !m_StopJumping )
				JumpAgain();
		}

		private void TryToVanish()
		{
			bool stealthAttempted = false;

			if ( !Caster.Hidden )
			{
				Hiding.OnUse( Caster );
				stealthAttempted = Caster.Skills[SkillName.Hiding].Value >= 100.0; // Hiding already attempts it at this skill
			}

			if ( Caster.Hidden && !stealthAttempted && Caster.Skills[SkillName.Hiding].Value >= MinHidingToStealth )
				Stealth.TryStealth( Caster, false );
		}

		// Reopens the cursor directly, since casting normally would reveal the caster
		private void JumpAgain()
		{
			if ( Caster.Deleted || !Caster.Alive || Caster.NetState == null || Caster.Spell != null || Caster.Target != null )
				return;

			JumpAround next = new JumpAround( Caster, Scroll );

			if ( !next.CheckCast() )
				return;

			next.State = SpellState.Sequencing;
			Caster.Spell = next;

			next.OnCast();

			if ( Caster.Target != null )
				Caster.Target.BeginTimeout( Caster, IdleTimeout );
		}

		private class InternalTarget : Target
		{
			private JumpAround m_Owner;

			public InternalTarget( JumpAround owner ) : base( MaxRange, true, TargetFlags.None )
			{
				m_Owner = owner;
			}

			protected override void OnTarget( Mobile from, object o )
			{
				m_Owner.Target( o );
			}

			protected override void OnTargetCancel( Mobile from, TargetCancelType cancelType )
			{
				m_Owner.m_StopJumping = true;
			}

			protected override void OnTargetFinish( Mobile from )
			{
				m_Owner.OnTargetFinished();
			}
		}
	}
}
