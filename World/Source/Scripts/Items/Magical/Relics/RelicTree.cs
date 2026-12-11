using System;
using System.Collections.Generic;

namespace Server.Items
{
	/// <summary>
	/// Every relic a relic chest can produce, in the category tree its gump shows.
	/// Categories and relics appear in the order they are written here.
	/// </summary>
	public static class RelicTree
	{
		public static readonly List<RelicCategory> Categories = new List<RelicCategory>();
		public static readonly List<RelicEntry> Relics = new List<RelicEntry>();

		public static readonly RelicCategory Root = Category("Relics",
			Category("Armor", IsArmor,
				Category(Layer.Helm,
					Relic(typeof(GiftBascinet)),
					Relic(typeof(GiftBoneHelm)),
					Relic(typeof(GiftChainCoif)),
					Relic(typeof(GiftChainHatsuburi)),
					Relic(typeof(GiftCirclet)),
					Relic(typeof(GiftCloseHelm)),
					Relic(typeof(GiftDecorativePlateKabuto)),
					Relic(typeof(GiftDreadHelm)),
					Relic(typeof(GiftHeavyPlateJingasa)),
					Relic(typeof(GiftHelmet)),
					Relic(typeof(GiftOrcHelm)),
					Relic(typeof(GiftLeatherCap)),
					Relic(typeof(GiftLeatherJingasa)),
					Relic(typeof(GiftLeatherNinjaHood)),
					Relic(typeof(GiftShinobiCowl)),
					Relic(typeof(GiftShinobiHood)),
					Relic(typeof(GiftShinobiMask)),
					Relic(typeof(GiftLightPlateJingasa)),
					Relic(typeof(GiftNorseHelm)),
					Relic(typeof(GiftOniwabanHood)),
					Relic(typeof(GiftPlateBattleKabuto)),
					Relic(typeof(GiftPlateHatsuburi)),
					Relic(typeof(GiftPlateHelm)),
					Relic(typeof(GiftRoyalHelm)),
					Relic(typeof(GiftDragonHelm)),
					Relic(typeof(GiftSmallPlateJingasa)),
					Relic(typeof(GiftStandardPlateKabuto)),
					Relic(typeof(GiftWoodenPlateHelm))),
				Category(Layer.Neck,
					Relic(typeof(GiftLeatherGorget)),
					Relic(typeof(GiftLeatherMempo)),
					Relic(typeof(GiftPlateGorget)),
					Relic(typeof(GiftPlateMempo)),
					Relic(typeof(GiftRoyalGorget)),
					Relic(typeof(GiftStuddedGorget)),
					Relic(typeof(GiftStuddedMempo)),
					Relic(typeof(GiftWoodenPlateGorget))),
				Category("Torso",
					Category(Layer.InnerTorso,
						Relic(typeof(GiftBoneChest)),
						Relic(typeof(GiftChainChest)),
						Relic(typeof(GiftFemaleLeatherChest)),
						Relic(typeof(GiftFemalePlateChest)),
						Relic(typeof(GiftFemaleStuddedChest)),
						Relic(typeof(GiftLeatherBustierArms)),
						Relic(typeof(GiftLeatherChest)),
						Relic(typeof(GiftLeatherDo)),
						Relic(typeof(GiftLeatherNinjaJacket)),
						Relic(typeof(GiftOniwabanTunic)),
						Relic(typeof(GiftPlateChest)),
						Relic(typeof(GiftPlateDo)),
						Relic(typeof(GiftRingmailChest)),
						Relic(typeof(GiftRoyalChest)),
						Relic(typeof(GiftDragonChest)),
						Relic(typeof(GiftStuddedBustierArms)),
						Relic(typeof(GiftStuddedChest)),
						Relic(typeof(GiftStuddedDo)),
						Relic(typeof(GiftWoodenPlateChest))),
					Category(Layer.OuterTorso,
						Relic(typeof(GiftLeatherRobe)),
						Relic(typeof(GiftShinobiRobe)))),
				Category(Layer.Arms,
					Relic(typeof(GiftBoneArms)),
					Relic(typeof(GiftLeatherArms)),
					Relic(typeof(GiftLeatherHiroSode)),
					Relic(typeof(GiftPlateArms)),
					Relic(typeof(GiftPlateHiroSode)),
					Relic(typeof(GiftRingmailArms)),
					Relic(typeof(GiftRoyalArms)),
					Relic(typeof(GiftDragonArms)),
					Relic(typeof(GiftStuddedArms)),
					Relic(typeof(GiftStuddedHiroSode)),
					Relic(typeof(GiftWoodenPlateArms))),
				Category(Layer.Gloves,
					Relic(typeof(GiftBoneGloves)),
					Relic(typeof(GiftLeatherGloves)),
					Relic(typeof(GiftLeatherNinjaMitts)),
					Relic(typeof(GiftOniwabanGloves)),
					Relic(typeof(GiftPlateGloves)),
					Relic(typeof(GiftRingmailGloves)),
					Relic(typeof(GiftRoyalGloves)),
					Relic(typeof(GiftDragonGloves)),
					Relic(typeof(GiftStuddedGloves)),
					Relic(typeof(GiftWoodenPlateGloves))),
				Category("Legs", IsLayer(Layer.Pants),
					Relic(typeof(GiftBoneLegs)),
					Relic(typeof(GiftChainLegs)),
					Relic(typeof(GiftLeatherHaidate)),
					Relic(typeof(GiftLeatherLegs)),
					Relic(typeof(GiftLeatherNinjaPants)),
					Relic(typeof(GiftLeatherShorts)),
					Relic(typeof(GiftLeatherSkirt)),
					Relic(typeof(GiftLeatherSuneate)),
					Relic(typeof(GiftOniwabanLeggings)),
					Relic(typeof(GiftPlateHaidate)),
					Relic(typeof(GiftPlateLegs)),
					Relic(typeof(GiftPlateSuneate)),
					Relic(typeof(GiftRingmailLegs)),
					Relic(typeof(GiftRoyalsLegs)),
					Relic(typeof(GiftDragonLegs)),
					Relic(typeof(GiftStuddedHaidate)),
					Relic(typeof(GiftStuddedLegs)),
					Relic(typeof(GiftStuddedSuneate)),
					Relic(typeof(GiftWoodenPlateLegs))),
				Category(Layer.Shoes,
					Relic(typeof(GiftOniwabanBoots)),
					Relic(typeof(GiftRoyalBoots))),
				Category(Layer.Cloak,
					Relic(typeof(GiftLeatherCloak)))),
			Category("Clothing", IsClothing,
				Category(Layer.Helm,
					Relic(typeof(GiftBandana)),
					Relic(typeof(GiftBearMask)),
					Relic(typeof(GiftBonnet)),
					Relic(typeof(GiftCap)),
					Relic(typeof(GiftClothNinjaHood)),
					Relic(typeof(GiftCowl)),
					Relic(typeof(GiftDeerMask)),
					Relic(typeof(GiftFeatheredHat)),
					Relic(typeof(GiftFloppyHat)),
					Relic(typeof(GiftHood)),
					Relic(typeof(GiftHornedTribalMask)),
					Relic(typeof(GiftJesterHat)),
					Relic(typeof(GiftKasa)),
					Relic(typeof(GiftPirateHat)),
					Relic(typeof(GiftSkullCap)),
					Relic(typeof(GiftStrawHat)),
					Relic(typeof(GiftTallStrawHat)),
					Relic(typeof(GiftTribalMask)),
					Relic(typeof(GiftTricorneHat)),
					Relic(typeof(GiftWideBrimHat)),
					Relic(typeof(GiftWitchHat)),
					Relic(typeof(GiftWizardsHat)),
					Relic(typeof(GiftWolfMask))),
				Category("Torso",
					Category(Layer.Shirt,
						Relic(typeof(GiftFancyShirt)),
						Relic(typeof(GiftShirt))),
					Category(Layer.InnerTorso,
						Relic(typeof(GiftClothNinjaJacket))),
					Category(Layer.MiddleTorso,
						Relic(typeof(GiftBodySash)),
						Relic(typeof(GiftDoublet)),
						Relic(typeof(GiftFormalShirt)),
						Relic(typeof(GiftFullApron)),
						Relic(typeof(GiftJesterSuit)),
						Relic(typeof(GiftJinBaori)),
						Relic(typeof(GiftSash)),
						Relic(typeof(GiftSurcoat)),
						Relic(typeof(GiftTunic))),
					Category(Layer.OuterTorso,
						Relic(typeof(GiftFancyDress)),
						Relic(typeof(GiftFemaleKimono)),
						Relic(typeof(GiftGildedDress)),
						Relic(typeof(GiftHakamaShita)),
						Relic(typeof(GiftKamishimo)),
						Relic(typeof(GiftMaleKimono)),
						Relic(typeof(GiftPlainDress)),
						Relic(typeof(GiftRobe)))),
				Category(Layer.Waist,
					Relic(typeof(GiftBelt)),
					Relic(typeof(GiftHalfApron)),
					Relic(typeof(GiftLoinCloth)),
					Relic(typeof(GiftObi))),
				Category("Legs",
					Category(Layer.Pants,
						Relic(typeof(GiftLongPants)),
						Relic(typeof(GiftShortPants)),
						Relic(typeof(GiftTattsukeHakama))),
					Category(Layer.OuterLegs,
						Relic(typeof(GiftFurSarong)),
						Relic(typeof(GiftHakama)),
						Relic(typeof(GiftKilt)),
						Relic(typeof(GiftSkirt)))),
				Category(Layer.Shoes,
					Relic(typeof(GiftBoots)),
					Relic(typeof(GiftElvenBoots)),
					Relic(typeof(GiftFurBoots)),
					Relic(typeof(GiftNinjaTabi)),
					Relic(typeof(GiftSamuraiTabi), "Samurai Tabi"),
					Relic(typeof(GiftSandals)),
					Relic(typeof(GiftShoes)),
					Relic(typeof(GiftThighBoots)),
					Relic(typeof(GiftWaraji), "Waraji")),
				Category(Layer.Cloak,
					Relic(typeof(GiftCloak)),
					Relic(typeof(GiftFurCape)),
					Relic(typeof(GiftRoyalCape)))),
			Category("Jewelry", IsJewelry,
				Category(Layer.Neck,
					Relic(typeof(GiftNecklace), "Amulet"),
					Relic(typeof(GiftGoldBeadNecklace), "Bead Necklace"),
					Relic(typeof(GiftGoldNecklace), "Gold Amulet"),
					Relic(typeof(GiftSilverNecklace), "Silver Amulet"),
					Relic(typeof(GiftSilverBeadNecklace), "Silver Bead Necklace")),
				Category(Layer.Ring,
					Relic(typeof(GiftGoldRing), "Gold Ring"),
					Relic(typeof(GiftSilverRing), "Silver Ring")),
				Category(Layer.Bracelet,
					Relic(typeof(GiftGoldBracelet), "Gold Bracelet"),
					Relic(typeof(GiftSilverBracelet), "Silver Bracelet")),
				Category(Layer.Earrings,
					Relic(typeof(GiftGoldEarrings), "Gold Earrings"),
					Relic(typeof(GiftSilverEarrings), "Silver Earrings")),
				Category(Layer.Trinket,
					Relic(typeof(GiftTalismanSnake), "Trinket, Idol"),
					Relic(typeof(GiftTalismanHoly), "Trinket, Symbol"),
					Relic(typeof(GiftTalismanLeather), "Trinket, Talisman"),
					Relic(typeof(GiftTalismanTotem), "Trinket, Totem"))),
			Category("Weapons",
				Category(SkillName.Bludgeoning,
					Category(Layer.OneHanded,
						Relic(typeof(GiftDiamondMace)),
						Relic(typeof(GiftClub)),
						Relic(typeof(GiftHammers)),
						Relic(typeof(GiftHammerPick)),
						Relic(typeof(GiftMace)),
						Relic(typeof(GiftMaul)),
						Relic(typeof(GiftScepter)),
						Relic(typeof(GiftSpikedClub)),
						Relic(typeof(GiftWarAxe)),
						Relic(typeof(GiftWarMace)),
						Relic(typeof(GiftWhips))),
					Category(Layer.TwoHanded,
						Relic(typeof(GiftWildStaff)),
						Relic(typeof(GiftGnarledStaff)),
						Relic(typeof(GiftNunchaku)),
						Relic(typeof(GiftQuarterStaff)),
						Relic(typeof(GiftShepherdsCrook)),
						Relic(typeof(GiftTessen)),
						Relic(typeof(GiftTetsubo)),
						Relic(typeof(GiftWarHammer)),
						Relic(typeof(GiftBlackStaff)))),
				Category(SkillName.Fencing,
					Category(Layer.OneHanded,
						Relic(typeof(GiftAssassinSpike)),
						Relic(typeof(GiftDagger)),
						Relic(typeof(GiftKryss)),
						Relic(typeof(GiftLance)),
						Relic(typeof(GiftShortSpear)),
						Relic(typeof(GiftWarCleaver)),
						Relic(typeof(GiftWarFork))),
					Category(Layer.TwoHanded,
						Relic(typeof(GiftDoubleBladedStaff)),
						Relic(typeof(GiftKama)),
						Relic(typeof(GiftLajatang)),
						Relic(typeof(GiftPike)),
						Relic(typeof(GiftSai)),
						Relic(typeof(GiftSpear)),
						Relic(typeof(GiftTekagi)),
						Relic(typeof(GiftTribalSpear), "Tribal Spear"),
						Relic(typeof(GiftPitchfork)))),
				Category(SkillName.FistFighting, Layer.OneHanded,
					Relic(typeof(GiftPugilistGloves))),
				Category(SkillName.Marksmanship,
					Category(Layer.OneHanded,
						Relic(typeof(GiftSceptre)),
						Relic(typeof(GiftThrowingGloves))),
					Category(Layer.TwoHanded,
						Relic(typeof(GiftBow)),
						Relic(typeof(GiftCompositeBow)),
						Relic(typeof(GiftCrossbow)),
						Relic(typeof(GiftHarpoon)),
						Relic(typeof(GiftHeavyCrossbow)),
						Relic(typeof(GiftRepeatingCrossbow)),
						Relic(typeof(GiftStave)),
						Relic(typeof(GiftElvenCompositeLongbow)),
						Relic(typeof(GiftMagicalShortbow)),
						Relic(typeof(GiftYumi)))),
				Category(SkillName.Swords,
					Category(Layer.OneHanded,
						Relic(typeof(GiftElvenSpellblade)),
						Relic(typeof(GiftOrnateAxe)),
						Relic(typeof(GiftVikingSword)),
						Relic(typeof(GiftBokuto)),
						Relic(typeof(GiftBroadsword)),
						Relic(typeof(GiftButcherKnife)),
						Relic(typeof(GiftCleaver)),
						Relic(typeof(GiftCutlass)),
						Relic(typeof(GiftRadiantScimitar)),
						Relic(typeof(GiftKatana)),
						Relic(typeof(GiftLargeKnife)),
						Relic(typeof(GiftLongsword)),
						Relic(typeof(GiftElvenMachete)),
						Relic(typeof(GiftPickaxe)),
						Relic(typeof(GiftRoyalSword)),
						Relic(typeof(GiftScimitar)),
						Relic(typeof(GiftShortSword)),
						Relic(typeof(GiftBoneHarvester)),
						Relic(typeof(GiftThinLongsword)),
						Relic(typeof(GiftWakizashi)),
						Relic(typeof(GiftLeafblade))),
					Category(Layer.TwoHanded,
						Relic(typeof(GiftAxe)),
						Relic(typeof(GiftBardiche)),
						Relic(typeof(GiftBattleAxe)),
						Relic(typeof(GiftBladedStaff)),
						Relic(typeof(GiftClaymore)),
						Relic(typeof(GiftCrescentBlade)),
						Relic(typeof(GiftDaisho)),
						Relic(typeof(GiftDoubleAxe)),
						Relic(typeof(GiftExecutionersAxe)),
						Relic(typeof(GiftHalberd)),
						Relic(typeof(GiftHatchet)),
						Relic(typeof(GiftLargeBattleAxe)),
						Relic(typeof(GiftNoDachi)),
						Relic(typeof(GiftScythe)),
						Relic(typeof(GiftTwoHandedAxe)),
						Relic(typeof(GiftRuneBlade))))),
			Category("Offhands",
				Category("Shield", All(IsShield, IsLayer(Layer.TwoHanded)),
					Relic(typeof(GiftBuckler)),
					Relic(typeof(GiftChampionShield)),
					Relic(typeof(GiftChaosShield)),
					Relic(typeof(GiftCrestedShield)),
					Relic(typeof(GiftDarkShield)),
					Relic(typeof(GiftElvenShield)),
					Relic(typeof(GiftGuardsmanShield)),
					Relic(typeof(GiftHeaterShield)),
					Relic(typeof(GiftJeweledShield)),
					Relic(typeof(GiftBronzeShield)),
					Relic(typeof(GiftMetalKiteShield)),
					Relic(typeof(GiftMetalShield)),
					Relic(typeof(GiftOrderShield)),
					Relic(typeof(GiftRoyalShield)),
					Relic(typeof(GiftScalemailShield)),
					Relic(typeof(GiftSunShield)),
					Relic(typeof(GiftVirtueShield)),
					Relic(typeof(GiftWoodenKiteShield)),
					Relic(typeof(GiftWoodenShield))),
				Category("Other", IsOtherOffhand,
					Relic(typeof(GiftCandle)),
					Relic(typeof(GiftLantern)),
					Relic(typeof(GiftTorch))))
		);

		static RelicTree()
		{
			Root.Validate();
		}

		/// <summary>
		/// The categories without children that accept the item, e.g. Armor > Head for a plate helm.
		/// </summary>
		public static List<RelicCategory> GetLeafCategories(Item item)
		{
			var result = new List<RelicCategory>();
			foreach (RelicCategory category in Categories)
			{
				if (!category.HasChildren && category.Accepts(item))
					result.Add(category);
			}

			return result;
		}

		private static RelicCategory Category(string name, params RelicCategory[] children)
		{
			return Category(name, null, children);
		}

		/// <summary>
		/// A category whose relics, at any depth, must pass the validator.
		/// </summary>
		private static RelicCategory Category(string name, Predicate<Item> validator, params RelicCategory[] children)
		{
			return Add(new RelicCategory(Categories.Count, name, validator, children, new RelicEntry[0]));
		}

		private static RelicCategory Category(string name, Predicate<Item> validator, params RelicEntry[] relics)
		{
			return Add(new RelicCategory(Categories.Count, name, validator, new RelicCategory[0], relics));
		}

		/// <summary>
		/// Weapons of one skill, named after the skill.
		/// </summary>
		private static RelicCategory Category(SkillName skill, params RelicCategory[] children)
		{
			return Category(SkillInfo.Table[(int)skill].Name, IsSkill(skill), children);
		}

		/// <summary>
		/// Weapons of one skill held on one layer, named after the skill.
		/// </summary>
		private static RelicCategory Category(SkillName skill, Layer layer, params RelicEntry[] relics)
		{
			return Category(SkillInfo.Table[(int)skill].Name, All(IsSkill(skill), IsLayer(layer)), relics);
		}

		/// <summary>
		/// Relics worn on one layer, named after the layer.
		/// </summary>
		private static RelicCategory Category(Layer layer, params RelicEntry[] relics)
		{
			return Category(GetLayerName(layer), IsLayer(layer), relics);
		}

		private static Predicate<Item> IsLayer(Layer layer)
		{
			return item => item.Layer == layer;
		}

		private static Predicate<Item> IsSkill(SkillName skill)
		{
			return item => item is BaseWeapon && ((BaseWeapon)item).Skill == skill;
		}

		private static Predicate<Item> All(params Predicate<Item>[] validators)
		{
			return item => Array.TrueForAll(validators, validator => validator(item));
		}

		private static bool IsArmor(Item item)
		{
			return item is BaseArmor && false == (item is BaseShield);
		}

		/// <summary>
		/// Clothing, or a trinket worn like clothing, such as a belt.
		/// </summary>
		private static bool IsClothing(Item item)
		{
			return item is BaseClothing || item is GiftGoldRing; // Guesing a longstanding bug got copied forward
		}

		private static bool IsJewelry(Item item)
		{
			return item is BaseTrinket;
		}

		private static bool IsShield(Item item)
		{
			return item is BaseShield;
		}

		/// <summary>
		/// Something held in the off hand that is neither a weapon nor a shield, such as a torch.
		/// </summary>
		private static bool IsOtherOffhand(Item item)
		{
			return item.Layer == Layer.TwoHanded && !(item is BaseWeapon) && !(item is BaseShield);
		}

		private static string GetLayerName(Layer layer)
		{
			switch (layer)
			{
				case Layer.Helm: return "Head";
				case Layer.Gloves: return "Hands";
				case Layer.Shoes: return "Feet";
				case Layer.OneHanded: return "One-Handed";
				case Layer.TwoHanded: return "Two-Handed";
				case Layer.InnerTorso: return "Inner Torso";
				case Layer.MiddleTorso: return "Middle Torso";
				case Layer.OuterTorso: return "Outer Torso";
				case Layer.OuterLegs: return "Outer Legs";
				case Layer.InnerLegs: return "Inner Legs";
				default: return layer.ToString();
			}
		}

		private static RelicCategory Add(RelicCategory category)
		{
			Categories.Add(category);
			return category;
		}

		/// <summary>
		/// A relic named after its item.
		/// </summary>
		private static RelicEntry Relic(Type type)
		{
			return Relic(type, null);
		}

		/// <summary>
		/// A relic with its own name, for items whose name doesn't tell them apart (e.g. gold and silver rings are both "ring").
		/// </summary>
		private static RelicEntry Relic(Type type, string nameOverride)
		{
			var relic = new RelicEntry(Relics.Count, type, nameOverride);
			Relics.Add(relic);
			return relic;
		}
	}
}
