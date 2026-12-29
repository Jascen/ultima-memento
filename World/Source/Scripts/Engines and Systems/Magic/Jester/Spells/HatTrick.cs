using System;
using Server.Items;
using Server.Targeting;

namespace Server.Spells.Jester
{
	public class HatTrick : JesterSpell
	{
		private const int MaxRange = 11;

		public static readonly SpellInfo SpellInfo = new SpellInfo(
				new SpellDefinition
				{
					SpellID = 267,
					IconGraphic = 20753,
					Name = "Hat Trick",
					PowerWords = "What's in the hat?",
					Description = "Place two linked hats for 30 seconds: one at your feet, and one at the spot or creature you choose. The hats do nothing by themselves, but aiming most tricks at one hat, or the ground it is on, makes them come out of the other. Any jester can use your hats. Performing this trick again replaces both hats.",
					ManaCost = 30,
					TithingCost = 150,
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

		public HatTrick( Mobile caster, Item scroll ) : base( caster, scroll, SpellInfo )
		{
		}

		public override void OnCast()
		{
			Caster.Target = new InternalTarget( this );
		}

		public void Target( object targeted )
		{
			Map map = Caster.Map;
			Mobile mobile = targeted as Mobile;
			Item item = targeted as Item;
			IPoint3D p = targeted as IPoint3D;

			if ( p == null || map == null )
				return;

			if ( mobile == null )
				SpellHelper.GetSurfaceTop( ref p );

			Point3D loc = new Point3D( p );

			if ( item != null && item.Parent != null )
			{
				Caster.SendLocalizedMessage( 501942 ); // That location is blocked.
			}
			else if ( loc.X == Caster.X && loc.Y == Caster.Y )
			{
				Caster.SendMessage( "The second hat must be placed away from your feet." );
			}
			else if ( mobile == null && !map.CanSpawnMobile( loc.X, loc.Y, loc.Z, false ) )
			{
				Caster.SendLocalizedMessage( 501942 ); // That location is blocked.
			}
			else if ( CheckSequence() )
			{
				SpellHelper.Turn( Caster, p );

				LinkedHat.PlacePair( Caster, Caster.Location, loc, map );

				ShowPuff( Caster.Location, map );
				ShowPuff( loc, map );

				Caster.PlaySound( Caster.Female ? 811 : 1085 );
				Caster.Say( "*oooh*" );
			}
		}

		private class InternalTarget : Target
		{
			private HatTrick m_Owner;

			public InternalTarget( HatTrick owner ) : base( MaxRange, true, TargetFlags.None )
			{
				m_Owner = owner;
			}

			protected override void OnTarget( Mobile from, object o )
			{
				m_Owner.Target( o );
			}

			protected override void OnTargetFinish( Mobile from )
			{
				m_Owner.FinishSequence();
			}
		}
	}
}
