using Server;
using Server.Mobiles;
using System;

namespace Scripts.Mythik.Systems.Achievements
{
	/// <summary>
	/// Counts the dungeon runs won that match a condition
	/// </summary>
	public class DungeonRunAchievement : BaseAchievement
	{
		private readonly Func<DungeonRunCompletedArgs, bool> m_Predicate;

		public DungeonRunAchievement(int id, int catid, int itemIcon, bool hiddenTillComplete, BaseAchievement prereq, int total, string title, string desc, short rewardPoints, Func<DungeonRunCompletedArgs, bool> predicate, Func<PlayerMobile, Item> createReward = null)
			: base(id, catid, itemIcon, hiddenTillComplete, prereq, title, desc, rewardPoints, total, createReward)
		{
			m_Predicate = predicate;
			CustomEventSink.DungeonRunCompleted += CustomEventSink_DungeonRunCompleted;
		}

		private void CustomEventSink_DungeonRunCompleted(DungeonRunCompletedArgs e)
		{
			if (!m_Predicate(e)) return;

			foreach (var player in e.Winners)
				AchievementSystem.SetAchievementStatus(player, this, 1);
		}
	}

	/// <summary>
	/// The first win in one particular dungeon
	/// </summary>
	public class DungeonConquestAchievement : DungeonRunAchievement
	{
		public readonly string DungeonName;

		public DungeonConquestAchievement(int id, int catid, int itemIcon, string dungeonName, string title, string desc, short rewardPoints)
			: base(id, catid, itemIcon, false, null, 1, title, desc, rewardPoints, e => string.Equals(e.DungeonName, dungeonName, StringComparison.OrdinalIgnoreCase))
		{
			DungeonName = dungeonName;
		}
	}

	/// <summary>
	/// Counts the different dungeons won, by the conquest achievements earned
	/// </summary>
	public class DungeonConquestCountAchievement : BaseAchievement
	{
		public DungeonConquestCountAchievement(int id, int catid, int itemIcon, BaseAchievement prereq, int total, string title, string desc, short rewardPoints, Func<PlayerMobile, Item> createReward = null)
			: base(id, catid, itemIcon, false, prereq, title, desc, rewardPoints, total, createReward)
		{
			CustomEventSink.AchievementObtained += CustomEventSink_AchievementObtained;
		}

		private void CustomEventSink_AchievementObtained(AchievementObtainedArgs e)
		{
			if (e.Achievement is DungeonConquestAchievement)
				AchievementSystem.SetAchievementStatus(e.Mobile, this, 1);
		}
	}
}
