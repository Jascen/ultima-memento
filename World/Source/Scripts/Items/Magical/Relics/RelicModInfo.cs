namespace Server.Items
{
	public struct RelicModInfo
	{
		/// <summary>
		/// Bonus to the chosen item's own skill: the weapon's skill, or Parry on a shield. Other items ignore it.
		/// </summary>
		public double ItemSkillVal { get; set; }
		public SkillName? Skill1 { get; set; }
		public double Skill1Val { get; set; }
		public SkillName? Skill2 { get; set; }
		public double Skill2Val { get; set; }
		public SkillName? Skill3 { get; set; }
		public double Skill3Val { get; set; }
		public SkillName? Skill4 { get; set; }
		public double Skill4Val { get; set; }
		public SkillName? Skill5 { get; set; }
		public double Skill5Val { get; set; }
		public int EnhancePotions { get; set; }
		public SlayerName Slayer { get; set; }
		public SlayerName Slayer2 { get; set; }
	}
}