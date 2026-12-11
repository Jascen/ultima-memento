using System;

namespace Server.Items
{
	public class ManualOfItems : Item
	{
		[Constructable]
		public ManualOfItems() : base( 0x1C0E )
		{
			Weight = 5.0;
			ItemID = Utility.RandomList( 0x1C0E, 0x1C0F );
			Name = "Mystical Relic Chest";

			m_Charges = 1;
			m_Owner = null;
			m_Extra = null;
			m_FromWho = "";
			m_HowGiven = "";
			Points = 100;
		}

		public override void GetProperties( ObjectPropertyList list )
		{
			base.GetProperties( list );
			list.Add( 1060741, m_Charges.ToString() );
		}

        public override void AddNameProperties(ObjectPropertyList list)
		{
            base.AddNameProperties(list);
			if ( m_FromWho != "" && m_FromWho != null ){ list.Add( 1070722, m_FromWho); }
			if ( m_Owner != null ){ list.Add( 1049644, "Belongs to " + m_Owner.Name + "" ); }
        }

		public override void OnDoubleClick( Mobile from )
		{
			if ( m_AnyoneCanUse || m_Owner == from )
			{
				from.SendSound( 0x02D );
				from.CloseGump( typeof( RelicBoxGump ) );
				from.SendGump( new RelicBoxGump( from, this ) );
			}
			else
			{
				from.SendMessage( "You cannot seem to get the chest to open. Is it yours?" );
			}
		}

		public void SetItemBonus( RelicModInfo info )
		{
			Skill_1 = info.Skill1 ?? default( SkillName ); Value_1 = GetSlotValue( 1, info.Skill1, info.Skill1Val );
			Skill_2 = info.Skill2 ?? default( SkillName ); Value_2 = GetSlotValue( 2, info.Skill2, info.Skill2Val );
			Skill_3 = info.Skill3 ?? default( SkillName ); Value_3 = GetSlotValue( 3, info.Skill3, info.Skill3Val );
			Skill_4 = info.Skill4 ?? default( SkillName ); Value_4 = GetSlotValue( 4, info.Skill4, info.Skill4Val );
			Skill_5 = info.Skill5 ?? default( SkillName ); Value_5 = GetSlotValue( 5, info.Skill5, info.Skill5Val );
			ItemSkillValue = info.ItemSkillVal;
			EnhancePotions = info.EnhancePotions;
			Slayer1 = info.Slayer;
			Slayer2 = info.Slayer2;

			// The item skill bonus uses the first skill bonus slot
			if ( ItemSkillValue != 0 && Value_1 != 0 )
				throw new ArgumentException( "A relic chest cannot have both an item skill bonus and Skill1." );
		}

		private static double GetSlotValue( int slot, SkillName? skill, double value )
		{
			if ( value != 0 && !skill.HasValue )
				throw new ArgumentException( "Relic skill slot " + slot + " has a value but no skill." );

			return skill.HasValue ? value : 0;
		}

		public void ApplyBonuses( Item item )
		{
			AosSkillBonuses skills;
			AosAttributes attributes;

			if ( item is BaseWeapon )
			{
				BaseWeapon weapon = (BaseWeapon)item;
				skills = weapon.SkillBonuses;
				attributes = weapon.Attributes;
				if ( Slayer1 != SlayerName.None ){ weapon.Slayer = Slayer1; }
				if ( Slayer2 != SlayerName.None ){ weapon.Slayer2 = Slayer2; }
			}
			else if ( item is BaseArmor ){ skills = ((BaseArmor)item).SkillBonuses; attributes = ((BaseArmor)item).Attributes; }
			else if ( item is BaseClothing ){ skills = ((BaseClothing)item).SkillBonuses; attributes = ((BaseClothing)item).Attributes; }
			else if ( item is BaseTrinket ){ skills = ((BaseTrinket)item).SkillBonuses; attributes = ((BaseTrinket)item).Attributes; }
			else { return; }

			// Each chest slot maps to the same item slot, so empty slots leave a hole
			if ( ItemSkillValue != 0 )
			{
				if ( item is BaseWeapon ){ skills.SetValues( 0, ((BaseWeapon)item).Skill, ItemSkillValue ); }
				else if ( item is BaseShield ){ skills.SetValues( 0, SkillName.Parry, ItemSkillValue ); }
			}

			if ( Value_1 != 0 ){ skills.SetValues( 0, Skill_1, Value_1 ); }
			if ( Value_2 != 0 ){ skills.SetValues( 1, Skill_2, Value_2 ); }
			if ( Value_3 != 0 ){ skills.SetValues( 2, Skill_3, Value_3 ); }
			if ( Value_4 != 0 ){ skills.SetValues( 3, Skill_4, Value_4 ); }
			if ( Value_5 != 0 ){ skills.SetValues( 4, Skill_5, Value_5 ); }

			if ( EnhancePotions != 0 ){ attributes.EnhancePotions = EnhancePotions; }
		}

		private bool m_AnyoneCanUse;

		public int m_Charges;
		[CommandProperty( AccessLevel.GameMaster )]
		public int Charges { get{ return m_Charges; } set{ m_Charges = value; InvalidateProperties(); } }

		// A skill slot is empty when its value is 0.
		[CommandProperty( AccessLevel.GameMaster )]
		public SkillName Skill_1 { get; set; }

		[CommandProperty( AccessLevel.GameMaster )]
		public SkillName Skill_2 { get; set; }

		[CommandProperty( AccessLevel.GameMaster )]
		public SkillName Skill_3 { get; set; }

		[CommandProperty( AccessLevel.GameMaster )]
		public SkillName Skill_4 { get; set; }

		[CommandProperty( AccessLevel.GameMaster )]
		public SkillName Skill_5 { get; set; }

		[CommandProperty( AccessLevel.GameMaster )]
		public double Value_1 { get; set; }

		[CommandProperty( AccessLevel.GameMaster )]
		public double Value_2 { get; set; }

		[CommandProperty( AccessLevel.GameMaster )]
		public double Value_3 { get; set; }

		[CommandProperty( AccessLevel.GameMaster )]
		public double Value_4 { get; set; }

		[CommandProperty( AccessLevel.GameMaster )]
		public double Value_5 { get; set; }

		[CommandProperty( AccessLevel.GameMaster )]
		public double ItemSkillValue { get; set; }

		[CommandProperty( AccessLevel.GameMaster )]
		public int EnhancePotions { get; set; }

		[CommandProperty( AccessLevel.GameMaster )]
		public SlayerName Slayer1 { get; set; }

		[CommandProperty( AccessLevel.GameMaster )]
		public SlayerName Slayer2 { get; set; }

		public Mobile m_Owner;
		[CommandProperty( AccessLevel.GameMaster )]
		public Mobile Owner { get{ return m_Owner; } set{ m_Owner = value; InvalidateProperties(); } }

		public string m_Extra;
		[CommandProperty( AccessLevel.GameMaster )]
		public string Extra { get{ return m_Extra; } set{ m_Extra = value; InvalidateProperties(); } }

		public string m_FromWho;
		[CommandProperty( AccessLevel.GameMaster )]
		public string FromWho { get{ return m_FromWho; } set{ m_FromWho = value; InvalidateProperties(); } }

		public string m_HowGiven;
		[CommandProperty( AccessLevel.GameMaster )]
		public string HowGiven { get{ return m_HowGiven; } set{ m_HowGiven = value; InvalidateProperties(); } }

		[CommandProperty( AccessLevel.GameMaster )]
		public int Points { get; set; }

		public ManualOfItems( Serial serial ) : base( serial )
		{
		}

		public override void Serialize( GenericWriter writer )
		{
			base.Serialize( writer );
			writer.Write( (int)3 ); // version
			writer.Write(m_Charges);
			writer.Write( (int)Skill_1 );
			writer.Write( (int)Skill_2 );
			writer.Write( (int)Skill_3 );
			writer.Write( (int)Skill_4 );
			writer.Write( (int)Skill_5 );
			writer.Write( Value_1 );
			writer.Write( Value_2 );
			writer.Write( Value_3 );
			writer.Write( Value_4 );
			writer.Write( Value_5 );
			writer.Write( (int)Slayer1 );
			writer.Write( (int)Slayer2 );
			writer.Write(m_Owner);
			writer.Write(m_Extra);
			writer.Write(m_FromWho);
			writer.Write(m_HowGiven);
			writer.Write(Points);
			writer.Write(m_AnyoneCanUse);
			writer.Write(ItemSkillValue);
			writer.Write(EnhancePotions);
		}

		public override void Deserialize( GenericReader reader )
		{
			base.Deserialize( reader );
			int version = reader.ReadInt();
			m_Charges = reader.ReadInt();
			// Before version 3 these hold ResourceMods.GetSkill ids until MigrateLegacySkills converts them
			Skill_1 = (SkillName)reader.ReadInt();
			Skill_2 = (SkillName)reader.ReadInt();
			Skill_3 = (SkillName)reader.ReadInt();
			Skill_4 = (SkillName)reader.ReadInt();
			Skill_5 = (SkillName)reader.ReadInt();
			Value_1 = reader.ReadDouble();
			Value_2 = reader.ReadDouble();
			Value_3 = reader.ReadDouble();
			Value_4 = reader.ReadDouble();
			Value_5 = reader.ReadDouble();
			Slayer1 = ResourceMods.GetSlayer( reader.ReadInt() );
			Slayer2 = ResourceMods.GetSlayer( reader.ReadInt() );
			m_Owner = reader.ReadMobile();
			m_Extra = reader.ReadString();
			m_FromWho = reader.ReadString();
			m_HowGiven = reader.ReadString();
			Points = reader.ReadInt();
			if (version < 3) Hue = reader.ReadInt();
			m_AnyoneCanUse = 1 < version ? reader.ReadBool() : m_Owner == null;

			if ( 3 <= version )
			{
				ItemSkillValue = reader.ReadDouble();
				EnhancePotions = reader.ReadInt();
			}
			else
			{
				MigrateLegacySkills();
			}

			if ( Name.Contains("Tome ") ){ Name = Name.Replace("Tome ", "Chest "); }
		}

		/// <summary>
		/// Before version 3, skills were saved as ResourceMods.GetSkill ids: 0 = empty slot,
		/// 99 in slot 1 = the item's own skill, 100 in slot 1 = Marksmanship, 100 in slot 5 = Enhance Potions.
		/// Any other id (including 99 or 100 in other slots) resolved through GetSkill.
		/// </summary>
		private void MigrateLegacySkills()
		{
			// The skill properties hold GetSkill ids here, not SkillName values
			if ( (int)Skill_1 == 99 )
			{
				ItemSkillValue = Value_1;
				Skill_1 = default( SkillName );
				Value_1 = 0;
			}
			else if ( (int)Skill_1 == 100 )
			{
				Skill_1 = SkillName.Marksmanship;
			}
			else
			{
				if ( (int)Skill_1 <= 0 ){ Value_1 = 0; }
				Skill_1 = MigrateLegacySkill( Skill_1 );
			}

			if ( (int)Skill_2 <= 0 ){ Value_2 = 0; }
			Skill_2 = MigrateLegacySkill( Skill_2 );

			if ( (int)Skill_3 <= 0 ){ Value_3 = 0; }
			Skill_3 = MigrateLegacySkill( Skill_3 );

			if ( (int)Skill_4 <= 0 ){ Value_4 = 0; }
			Skill_4 = MigrateLegacySkill( Skill_4 );

			if ( (int)Skill_5 == 100 )
			{
				EnhancePotions = (int)Value_5;
				Skill_5 = default( SkillName );
				Value_5 = 0;
			}
			else
			{
				if ( (int)Skill_5 <= 0 ){ Value_5 = 0; }
				Skill_5 = MigrateLegacySkill( Skill_5 );
			}
		}

		private static SkillName MigrateLegacySkill( SkillName legacy )
		{
			int id = (int)legacy;
			return id <= 0 ? default( SkillName ) : ResourceMods.GetSkill( id );
		}
	}
}
