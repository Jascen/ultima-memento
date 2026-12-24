using System;
using System.Collections.Generic;
using Server;
using Server.Items;

namespace Server.Mobiles
{
	// MADE FOR ITS DUNGEON: IT TAKES THE LOOKS, STRENGTH AND BREATH OF A KIND THAT LIVES THERE, AND NOTHING THAT KIND IS SCRIPTED TO DO.
	// NO QUEST, TRANSFORMATION OR SECOND LIFE OF THE ORIGINAL CAN KEEP IT FROM DYING
	[CorpseName( "a dungeon master's corpse" )]
	public class DungeonBoss : BaseCreature
	{
		private sealed class BreathInfo
		{
			public double DamageScalar;
			public int Physical, Fire, Cold, Poison, Energy;
			public int ItemID, Hue, Sound;
		}

		private Type m_Kind;
		private int m_IdleSound, m_AngerSound, m_AttackSound, m_HurtSound, m_DeathSound;
		private BreathInfo m_Breath;
		private Poison m_HitPoison, m_PoisonImmune;
		private double m_HitPoisonChance;
		private bool m_BardImmune, m_BleedImmune, m_AutoDispel;

		// THE KIND IT WAS MODELLED ON, WHICH DECIDES WHAT SLAYS IT
		[CommandProperty( AccessLevel.GameMaster )]
		public Type Kind { get { return m_Kind; } }

		public override int GetIdleSound() { return m_IdleSound; }
		public override int GetAngerSound() { return m_AngerSound; }
		public override int GetAttackSound() { return m_AttackSound; }
		public override int GetHurtSound() { return m_HurtSound; }
		public override int GetDeathSound() { return m_DeathSound; }

		public override bool AlwaysMurderer { get { return true; } }
		public override bool ReacquireOnMovement { get { return true; } }
		public override bool ShowFameTitle { get { return false; } }

		public override bool BardImmune { get { return m_BardImmune; } }
		public override bool BleedImmune { get { return m_BleedImmune; } }
		public override bool AutoDispel { get { return m_AutoDispel; } }
		public override Poison HitPoison { get { return m_HitPoison; } }
		public override double HitPoisonChance { get { return m_HitPoisonChance; } }
		public override Poison PoisonImmune { get { return m_PoisonImmune; } }

		public override bool HasBreath { get { return m_Breath != null; } }
		public override double BreathDamageScalar { get { return m_Breath != null ? m_Breath.DamageScalar : base.BreathDamageScalar; } }
		public override int BreathPhysicalDamage { get { return m_Breath != null ? m_Breath.Physical : base.BreathPhysicalDamage; } }
		public override int BreathFireDamage { get { return m_Breath != null ? m_Breath.Fire : base.BreathFireDamage; } }
		public override int BreathColdDamage { get { return m_Breath != null ? m_Breath.Cold : base.BreathColdDamage; } }
		public override int BreathPoisonDamage { get { return m_Breath != null ? m_Breath.Poison : base.BreathPoisonDamage; } }
		public override int BreathEnergyDamage { get { return m_Breath != null ? m_Breath.Energy : base.BreathEnergyDamage; } }
		public override int BreathEffectItemID { get { return m_Breath != null ? m_Breath.ItemID : base.BreathEffectItemID; } }
		public override int BreathEffectHue { get { return m_Breath != null ? m_Breath.Hue : base.BreathEffectHue; } }
		public override int BreathEffectSound { get { return m_Breath != null ? m_Breath.Sound : base.BreathEffectSound; } }

		// TAKES WHAT IT NEEDS FROM THE MODEL, INCLUDING WHAT IT WEARS, AND DELETES IT
		public static DungeonBoss CreateFrom( BaseCreature model )
		{
			DungeonBoss boss = new DungeonBoss( model );

			Mobile mount = model.Mount as Mobile;
			if ( mount != null )
				mount.Delete();

			model.Delete();
			return boss;
		}

		// AN AI THAT WILL STAND AND FIGHT
		private static AIType GetFightingAI( BaseCreature model )
		{
			return model.AI == AIType.AI_Mage || model.AI == AIType.AI_Archer ? model.AI : AIType.AI_Melee;
		}

		private DungeonBoss( BaseCreature model ) : base( GetFightingAI( model ), FightMode.Closest, model.RangePerception, model.RangeFight, model.ActiveSpeed, model.PassiveSpeed )
		{
			m_Kind = model.GetType();

			Name = model.Name;
			Body = model.Body;
			Hue = model.Hue;
			Female = model.Female;
			HairItemID = model.HairItemID;
			HairHue = model.HairHue;
			FacialHairItemID = model.FacialHairItemID;
			FacialHairHue = model.FacialHairHue;
			CanSwim = model.CanSwim;

			BaseSoundID = model.BaseSoundID;
			m_IdleSound = model.GetIdleSound();
			m_AngerSound = model.GetAngerSound();
			m_AttackSound = model.GetAttackSound();
			m_HurtSound = model.GetHurtSound();
			m_DeathSound = model.GetDeathSound();

			InitStats( model.RawStr, model.RawDex, model.RawInt );
			HitsMaxSeed = model.HitsMaxSeed;
			StamMaxSeed = model.StamMaxSeed;
			ManaMaxSeed = model.ManaMaxSeed;

			DamageMin = model.DamageMin;
			DamageMax = model.DamageMax;
			PhysicalDamage = model.PhysicalDamage;
			FireDamage = model.FireDamage;
			ColdDamage = model.ColdDamage;
			PoisonDamage = model.PoisonDamage;
			EnergyDamage = model.EnergyDamage;

			PhysicalResistanceSeed = model.PhysicalResistanceSeed;
			FireResistSeed = model.FireResistSeed;
			ColdResistSeed = model.ColdResistSeed;
			PoisonResistSeed = model.PoisonResistSeed;
			EnergyResistSeed = model.EnergyResistSeed;
			VirtualArmor = model.VirtualArmor;

			for ( int i = 0; i < model.Skills.Length; i++ )
			{
				if ( model.Skills[i].Base > 0.0 )
					SetSkill( (SkillName)i, model.Skills[i].Base );
			}

			Fame = model.Fame;
			Karma = -Math.Abs( model.Karma );

			m_HitPoison = model.HitPoison;
			m_HitPoisonChance = model.HitPoisonChance;
			m_PoisonImmune = model.PoisonImmune;
			m_BardImmune = model.BardImmune;
			m_BleedImmune = model.BleedImmune;
			m_AutoDispel = model.AutoDispel;

			if ( model.HasBreath )
			{
				m_Breath = new BreathInfo();
				m_Breath.DamageScalar = model.BreathDamageScalar;
				m_Breath.Physical = model.BreathPhysicalDamage;
				m_Breath.Fire = model.BreathFireDamage;
				m_Breath.Cold = model.BreathColdDamage;
				m_Breath.Poison = model.BreathPoisonDamage;
				m_Breath.Energy = model.BreathEnergyDamage;
				m_Breath.ItemID = model.BreathEffectItemID;
				m_Breath.Hue = model.BreathEffectHue;
				m_Breath.Sound = model.BreathEffectSound;
			}

			foreach ( Item item in new List<Item>( model.Items ) )
			{
				if ( item.Layer != Layer.Backpack && item.Layer != Layer.Bank && item.Layer != Layer.Mount )
					AddItem( item );
			}
		}

		public DungeonBoss( Serial serial ) : base( serial )
		{
		}

		public override void Serialize( GenericWriter writer )
		{
			base.Serialize( writer );
			writer.Write( (int) 0 ); // version

			writer.Write( (string) ( m_Kind != null ? m_Kind.FullName : "" ) );
			writer.Write( (int) m_IdleSound );
			writer.Write( (int) m_AngerSound );
			writer.Write( (int) m_AttackSound );
			writer.Write( (int) m_HurtSound );
			writer.Write( (int) m_DeathSound );

			Poison.Serialize( m_HitPoison, writer );
			writer.Write( (double) m_HitPoisonChance );
			Poison.Serialize( m_PoisonImmune, writer );
			writer.Write( (bool) m_BardImmune );
			writer.Write( (bool) m_BleedImmune );
			writer.Write( (bool) m_AutoDispel );

			writer.Write( (bool) ( m_Breath != null ) );
			if ( m_Breath != null )
			{
				writer.Write( (double) m_Breath.DamageScalar );
				writer.Write( (int) m_Breath.Physical );
				writer.Write( (int) m_Breath.Fire );
				writer.Write( (int) m_Breath.Cold );
				writer.Write( (int) m_Breath.Poison );
				writer.Write( (int) m_Breath.Energy );
				writer.Write( (int) m_Breath.ItemID );
				writer.Write( (int) m_Breath.Hue );
				writer.Write( (int) m_Breath.Sound );
			}
		}

		public override void Deserialize( GenericReader reader )
		{
			base.Deserialize( reader );
			int version = reader.ReadInt();

			string kind = reader.ReadString();
			m_Kind = String.IsNullOrEmpty( kind ) ? null : ScriptCompiler.FindTypeByFullName( kind );
			m_IdleSound = reader.ReadInt();
			m_AngerSound = reader.ReadInt();
			m_AttackSound = reader.ReadInt();
			m_HurtSound = reader.ReadInt();
			m_DeathSound = reader.ReadInt();

			m_HitPoison = Poison.Deserialize( reader );
			m_HitPoisonChance = reader.ReadDouble();
			m_PoisonImmune = Poison.Deserialize( reader );
			m_BardImmune = reader.ReadBool();
			m_BleedImmune = reader.ReadBool();
			m_AutoDispel = reader.ReadBool();

			if ( reader.ReadBool() )
			{
				m_Breath = new BreathInfo();
				m_Breath.DamageScalar = reader.ReadDouble();
				m_Breath.Physical = reader.ReadInt();
				m_Breath.Fire = reader.ReadInt();
				m_Breath.Cold = reader.ReadInt();
				m_Breath.Poison = reader.ReadInt();
				m_Breath.Energy = reader.ReadInt();
				m_Breath.ItemID = reader.ReadInt();
				m_Breath.Hue = reader.ReadInt();
				m_Breath.Sound = reader.ReadInt();
			}
		}
	}
}
