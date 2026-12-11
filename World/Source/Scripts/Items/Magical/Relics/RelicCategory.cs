using System;
using System.Collections.Generic;

namespace Server.Items
{
	public class RelicCategory
	{
		public readonly int Id; // Index into RelicTree.Categories
		public readonly string Name;
		public readonly RelicCategory[] Children;
		public RelicCategory Parent { get; private set; }

		/// <summary>
		/// Every relic under this category must pass this check, and its parents' checks. Null accepts any relic.
		/// </summary>
		public readonly Predicate<Item> Validator;

		private readonly RelicEntry[] m_OwnRelics;

		/// <summary>
		/// The category's relics and every descendant's that passed validation, sorted by name. Filled by Validate.
		/// </summary>
		public readonly List<RelicEntry> Relics = new List<RelicEntry>();

		public RelicCategory(int id, string name, Predicate<Item> validator, RelicCategory[] children, RelicEntry[] relics)
		{
			Id = id;
			Name = name;
			Validator = validator;
			Children = children;
			m_OwnRelics = relics;

			foreach (RelicCategory child in children)
				child.Parent = this;
		}

		public bool HasChildren { get { return 0 < Children.Length; } }

		/// <summary>
		/// "Weapons & Offhands > Fencing > One-Handed"
		/// </summary>
		public string Path
		{
			get { return Parent == null || Parent.Parent == null ? Name : Parent.Path + " > " + Name; }
		}

		/// <summary>
		/// Fills Relics for this category and its descendants. A relic that fails a check is left out, with a warning.
		/// </summary>
		public void Validate()
		{
			Relics.Clear();

			foreach (RelicCategory child in Children)
			{
				child.Validate();
				Relics.AddRange(child.Relics);
			}

			foreach (RelicEntry relic in m_OwnRelics)
			{
				if (IsValid(relic))
					Relics.Add(relic);
			}

			Relics.Sort((a, b) => string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase));
		}

		/// <summary>
		/// True when the item passes this category's check and every parent's.
		/// </summary>
		public bool Accepts(Item item)
		{
			for (RelicCategory category = this; category != null; category = category.Parent)
			{
				if (category.Validator != null && !category.Validator(item))
					return false;
			}

			return true;
		}

		private bool IsValid(RelicEntry relic)
		{
			Item item = null;
			try
			{
				item = (Item)Activator.CreateInstance(relic.Type);

				for (RelicCategory category = this; category != null; category = category.Parent)
				{
					if (category.Validator != null && !category.Validator(item))
					{
						Console.WriteLine("Warning: Relic {0} is not listed under {1} because it fails the {2} check.", relic.Type.Name, Path, category.Name);
						return false;
					}
				}

				return true;
			}
			catch (Exception e)
			{
				Console.WriteLine("Warning: Relic {0} is not listed under {1} because its item could not be created: {2}", relic.Type.Name, Path, e.Message);
				return false;
			}
			finally
			{
				if (item != null)
					item.Delete();
			}
		}
	}
}
