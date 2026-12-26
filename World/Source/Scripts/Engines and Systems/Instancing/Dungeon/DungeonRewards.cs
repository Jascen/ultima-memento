using System;
using Server.Items;
using Server.Mobiles;

namespace Server.Engines.Instancing
{
	public class DungeonRewards
	{
		private const int MAX_ENCHANT_POWER = 600; // Enchant exceeds 6 properties and 100% intensity beyond this
		private const int EXCESS_POWER_PER_ITEM = 50;

		// HOW HARD THE TIME LIMIT PUSHES: UNTIMED IS 0, TWO HOURS IS 1, 30 MINUTES IS 4
		private static int GetTimeTier( TimeSpan timeLimit )
		{
			return timeLimit > TimeSpan.Zero ? Math.Max( 1, 5 - (int)timeLimit.TotalMinutes / 30 ) : 0;
		}

		public static int GetBossItemDropChance( TimeSpan timeLimit, Difficulty difficulty, int density, Complexity complexity )
		{
			// 10% per Difficulty -- up to 60%
			int difficultyBonus = 10 * (int)difficulty;

			// 20% per Time Tier -- up to 80%
			int timeBonus = 20 * GetTimeTier( timeLimit );

			return Math.Min( 100, difficultyBonus + timeBonus );
		}

		public static int GetGoldPercent( TimeSpan timeLimit, Difficulty difficulty, int density, Complexity complexity )
		{
			// 25% per Complexity -- up to 100%
			int complexityBonus = 25 * (int)complexity;

			// 10% per Difficulty -- up to 60%
			int difficultyBonus = 10 * (int)difficulty;

			// 10% per Time Tier -- up to 40%
			int timeBonus = 10 * GetTimeTier( timeLimit );

			return Math.Min( 100, complexityBonus + difficultyBonus + timeBonus );
		}

		public static int GetArtifactDropChance( TimeSpan timeLimit, Difficulty difficulty, int density, Complexity complexity )
		{
			const int FLAT_BONUS = 20;

			// 5% per Complexity -- up to 20%
			int complexityBonus = 5 * (int)complexity;
			// Doubled for Complex and above, now up to 40%
			if ( Complexity.Complex <= complexity ) complexityBonus *= 2;

			// 10% per Difficulty -- up to 60%
			int difficultyBonus = 10 * (int)difficulty;

			// 10% per Time Tier -- up to 40%
			int timeBonus = 10 * GetTimeTier( timeLimit );

			return Math.Min( 100, FLAT_BONUS + complexityBonus + difficultyBonus + timeBonus );
		}

		public static int GetRareItemDropChance( TimeSpan timeLimit, Difficulty difficulty, int density, Complexity complexity )
		{
			// 1% per Difficulty (up to 5%) OR 10% for Epic
			return difficulty < Difficulty.Epic ? (int)difficulty : 10;
		}

		public static void AddRareItem( Container container, int chance )
		{
			if ( Utility.Random( 100 ) < chance )
				container.DropItem( new TransmogrificationKit() );
		}

		public static int GetMagicItemCount( TimeSpan timeLimit, Difficulty difficulty, int density, Complexity complexity )
		{
			// 1 per Complexity, up to 4
			int complexityBonus = (int)complexity;
			// Doubled for Complex and above, now up to 8
			if ( Complexity.Complex <= complexity ) complexityBonus *= 2;

			// 0.5 per Difficulty, up to 3
			int difficultyBonus = (int)difficulty / 2;
			// Increased by 2 for Epic, now up to 5
			if ( Difficulty.Epic <= difficulty ) difficultyBonus += 2 * (1 + difficulty - Difficulty.Epic);

			// 1 per 50 power the items cannot hold, up to 3
			int excessPower = Math.Max( 0, GetUncappedEnchantPower( difficulty, density, complexity ) - MAX_ENCHANT_POWER );

			return complexityBonus + difficultyBonus + excessPower / EXCESS_POWER_PER_ITEM;
		}

		public static int GetMagicItemEnchantPower( TimeSpan timeLimit, Difficulty difficulty, int density, Complexity complexity )
		{
			return Math.Min( MAX_ENCHANT_POWER, GetUncappedEnchantPower( difficulty, density, complexity ) );
		}

		private static int GetUncappedEnchantPower( Difficulty difficulty, int density, Complexity complexity )
		{
			// Hoard piles and named bosses pay 500
			const int FLAT_BONUS = 150;

			// 25 per Complexity -- up to 100
			int complexityBonus = 25 * (int)complexity;

			// 50 per Difficulty -- up to 300
			int difficultyBonus = 50 * (int)difficulty;

			// 50 per Density -- up to 200
			int densityBonus = 50 * density;

			return FLAT_BONUS + complexityBonus + difficultyBonus + densityBonus;
		}

		public static void AddMagicItems( BaseContainer container, PlayerMobile player, TimeSpan timeLimit, Difficulty difficulty, int density, Complexity complexity )
		{
			var itemCount = GetMagicItemCount( timeLimit, difficulty, density, complexity );
			var itemPower = GetMagicItemEnchantPower( timeLimit, difficulty, density, complexity );

			// Diagnostic details
			// container.Name = string.Format("{0} - D: {1} / C: {2} / T: {3}", itemPower, difficulty, complexity, timeLimit.TotalMinutes.ToString("n0"));
			// var hue = itemPower / 5;
			// if ( container.Hue != hue ) container.Hue = hue;

			var i = 0;
			var retry = 0;
			const int MAX_RETRIES = 100;
			while ( i < itemCount && retry < MAX_RETRIES )
			{
				var item = Loot.RandomMagicalItem(LootPackEntry.playOrient(player));
				if ( item == null )
				{
					retry++;
					continue;
				}

				item = LootPackEntry.Enchant(player, itemPower, item);
				ResourceMods.SetRandomResource( true, false, item, item.Resource, false, null, i % 3 == 0 ); // Force resource
				NotIdentified.ConfigureItem(item, container, player);
				retry = 0;
				i++;
			}

			if ( i < itemCount )
			{
				Console.WriteLine("[Dungeon Rewards] Failed to generate reward item");
			}
		}
	}
}
