using Server.Mobiles;
using Server.Multis;
using Server.Gumps;
using System;

namespace Server.Items
{
	public abstract class BaseStorageUpgradeDeed : Item
	{
		public const double StorageIncrement = 0.05;

		public BaseStorageUpgradeDeed(int hue) : base(0x14F0)
		{
			Weight = 1.0;
			Hue = hue;
			Name = string.Format("{0} house upgrade", Theme);
		}

		public BaseStorageUpgradeDeed(Serial serial) : base(serial)
		{
		}

		public override string DefaultDescription
		{
			get
			{
				string requirement = Tier > 1 ? string.Format(" The house must already have {0}% storage.", RequiredStoragePercent) : "";
				return string.Format("Use this deed inside a house you own to increase its storage by 5%. It cannot raise the house above {0}% storage.{2} Filing the proper documents requires a fee of {1}% of the house's worth, withdrawn from your bank box.", StorageCapPercent, FilingFeePercent, requirement);
			}
		}

		public int FilingFeePercent
		{ get { return 5 * Tier; } }

		public double RequiredStorage
		{ get { return StorageCap - 0.25; } }

		public int RequiredStoragePercent
		{ get { return (int)Math.Round(RequiredStorage * 100); } }

		public double StorageCap
		{ get { return 1.0 + (0.25 * Tier); } }

		public int StorageCapPercent
		{ get { return (int)Math.Round(StorageCap * 100); } }

		public abstract string Theme { get; }
		public abstract int Tier { get; }

		public override void AddNameProperties(ObjectPropertyList list)
		{
			base.AddNameProperties(list);
			list.Add(1070722, "+5% House Storage");
			list.Add(1049644, string.Format("Minimum Storage Requirement: {0}%", RequiredStoragePercent)); // ~1_stuff~
			list.Add(1049644, string.Format("Maximum Storage Limit: {0}%", StorageCapPercent)); // ~1_stuff~
			list.Add(1049644, string.Format("Filing Fee: {0}% of House Worth", FilingFeePercent)); // ~1_stuff~
		}

		public override void Deserialize(GenericReader reader)
		{
			base.Deserialize(reader);
			int version = reader.ReadInt();
		}

		public int GetFilingFee(BaseHouse house)
		{
			return Math.Max(0, (int)((long)house.Price * FilingFeePercent / 100));
		}

		public override void OnDoubleClick(Mobile from)
		{
			BaseHouse house;
			if (!CanApplyTo(from, out house))
				return;

			int fee = GetFilingFee(house);
			string message = string.Format("Filing the documents for this upgrade will withdraw {0:n0} gold from your bank box and raise this house's storage by 5%. The deed will be consumed.<br><br>Do you wish to continue?", fee);

			from.SendGump(new ConfirmationGump(from, "File House Upgrade?", message, () => ConfirmUpgrade(from, house)));
		}

		private bool CanApplyTo(Mobile from, out BaseHouse house)
		{
			house = null;

			if (Deleted || !IsChildOf(from.Backpack))
			{
				from.SendLocalizedMessage(1042001); // That must be in your pack for you to use it.
				return false;
			}

			house = BaseHouse.FindHouseAt(from);
			if (house == null || !house.IsOwner(from))
			{
				from.SendMessage("You must be inside a house you own to use this.");
				return false;
			}

			if (StorageCap - house.BonusStorageScalar < 0.001)
			{
				from.SendMessage("This house already has {0}% storage or more. A higher tier upgrade is needed.", StorageCapPercent);
				return false;
			}

			if (Tier > 1 && RequiredStorage - house.BonusStorageScalar >= 0.001)
			{
				from.SendMessage("This house must reach {0}% storage with lower tier upgrades before this one can be used.", RequiredStoragePercent);
				return false;
			}

			return true;
		}

		private void ConfirmUpgrade(Mobile from, BaseHouse expectedHouse)
		{
			// Re-validate, since the player may have moved or the house may have changed while the gump was open
			BaseHouse house;
			if (!CanApplyTo(from, out house))
				return;

			if (house != expectedHouse)
			{
				from.SendMessage("You must use this in the same house you started the upgrade in.");
				return;
			}

			int fee = GetFilingFee(house);

			if (from.AccessLevel >= AccessLevel.GameMaster)
			{
				from.SendMessage("{0:n0} gold would have been withdrawn from your bank for filing fees if you were not a GM.", fee);
			}
			else if (fee <= 0 || Banker.Withdraw(from, fee))
			{
				if (fee > 0)
					from.SendMessage("{0:n0} gold has been withdrawn from your bank box to file the proper documents.", fee);
			}
			else
			{
				from.SendMessage("You need {0:n0} gold in your bank box to file the proper documents for this upgrade.", fee);
				return;
			}

			house.ApplyStorageUpgrade(StorageIncrement, StorageCap);

			from.PlaySound(0x23D);
			from.SendMessage("Your house now has {0}% storage.", (int)Math.Round(house.BonusStorageScalar * 100));

			Delete();
		}

		public override void Serialize(GenericWriter writer)
		{
			base.Serialize(writer);
			writer.Write((int)0); // version
		}
	}

	public class CellarExpansionDeed : BaseStorageUpgradeDeed
	{
		public const string THEME = "cellar expansion";

		[Constructable]
		public CellarExpansionDeed() : base(0x4E9)
		{
		}

		public CellarExpansionDeed(Serial serial) : base(serial)
		{
		}

		public override string Theme
		{ get { return THEME; } }

		public override int Tier
		{ get { return 4; } }

		public override void Deserialize(GenericReader reader)
		{
			base.Deserialize(reader);
			int version = reader.ReadInt();
		}

		public override void Serialize(GenericWriter writer)
		{
			base.Serialize(writer);
			writer.Write((int)0); // version
		}
	}

	public class EnchantedStoreroomDeed : BaseStorageUpgradeDeed
	{
		public const string THEME = "enchanted storeroom";

		[Constructable]
		public EnchantedStoreroomDeed() : base(0x490)
		{
		}

		public EnchantedStoreroomDeed(Serial serial) : base(serial)
		{
		}

		public override string Theme
		{ get { return THEME; } }

		public override int Tier
		{ get { return 3; } }

		public override void Deserialize(GenericReader reader)
		{
			base.Deserialize(reader);
			int version = reader.ReadInt();
		}

		public override void Serialize(GenericWriter writer)
		{
			base.Serialize(writer);
			writer.Write((int)0); // version
		}
	}

	public class HiddenCubbiesDeed : BaseStorageUpgradeDeed
	{
		public const string THEME = "hidden cubbies";

		[Constructable]
		public HiddenCubbiesDeed() : base(0x5E6)
		{
		}

		public HiddenCubbiesDeed(Serial serial) : base(serial)
		{
		}

		public override string Theme
		{ get { return THEME; } }

		public override int Tier
		{ get { return 2; } }

		public override void Deserialize(GenericReader reader)
		{
			base.Deserialize(reader);
			int version = reader.ReadInt();
		}

		public override void Serialize(GenericWriter writer)
		{
			base.Serialize(writer);
			writer.Write((int)0); // version
		}
	}

	public class ReinforcedShelvingDeed : BaseStorageUpgradeDeed
	{
		public const string THEME = "reinforced shelving";

		[Constructable]
		public ReinforcedShelvingDeed() : base(0x5E4)
		{
		}

		public ReinforcedShelvingDeed(Serial serial) : base(serial)
		{
		}

		public override string Theme
		{ get { return THEME; } }

		public override int Tier
		{ get { return 1; } }

		public override void Deserialize(GenericReader reader)
		{
			base.Deserialize(reader);
			int version = reader.ReadInt();
		}

		public override void Serialize(GenericWriter writer)
		{
			base.Serialize(writer);
			writer.Write((int)0); // version
		}
	}
}