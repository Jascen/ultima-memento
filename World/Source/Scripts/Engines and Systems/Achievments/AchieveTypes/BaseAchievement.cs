using Server;
using Server.Mobiles;
using System;

namespace Scripts.Mythik.Systems.Achievements
{
    /// <summary>
    /// Base Achievement Class.
    /// </summary>
    public abstract class BaseAchievement
    {
        public BaseAchievement(int id, int catid, int itemIcon, bool hiddenTillComplete, BaseAchievement prereq, string title, string desc, short rewardPoints, int total, Func<PlayerMobile, Item> createReward = null)
        {
            ID = id;
            CategoryID = catid;
            Title = title;
            Desc = desc;
            RewardPoints = rewardPoints;
            CompletionTotal = total;
            CreateReward = createReward;
            HiddenTillComplete = hiddenTillComplete;
            ItemIcon = itemIcon;
            PreReq = prereq;
            HiddenDesc = "???";
        }

        /// <summary>
        /// Achievement ID must be Unique
        /// </summary>
        public int ID { get; set; }
        /// <summary>
        /// ID of this acheivments category
        /// </summary>
        public int CategoryID { get; set; }
        public string Title { get; set; }
        public string Desc { get; set; }
        public string HiddenDesc { get; set; }
        /// <summary>
        /// Hide the Title until completed
        /// </summary>
        public bool HideTitle { get; set; }
        /// <summary>
        /// Hide the Desc until completed
        /// </summary>
        public bool HideDesc { get; set; }
        public int ItemIcon { get; set; }
        /// <summary>
        /// Number of Points rewarded for completion
        /// </summary>
        public short RewardPoints { get; set; }
        /// <summary>
        /// Creates the item given to the player on completion, or null when there is none
        /// </summary>
        public Func<PlayerMobile, Item> CreateReward { get; set; }
        public int CompletionTotal { get; set; }
        public bool HiddenTillComplete { get; set; }
        public BaseAchievement PreReq { get; set; }
    }
}
