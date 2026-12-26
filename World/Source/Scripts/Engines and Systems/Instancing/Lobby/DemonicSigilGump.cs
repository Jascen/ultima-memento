using System;
using Server.Items;
using Server.Gumps;
using Server.Mobiles;
using Server.Network;
using Server.Targeting;

namespace Server.Engines.Instancing
{
	// THE CHAMPION SKULL GUMP'S LAYOUT: REWARDS ON TOP, THEN THE SLIDERS THAT IMPROVE THEM
	public class DemonicSigilGump : Gump
	{
		private enum Buttons
		{
			Open = 1,
			DifficultyBase = 100,
			TimeLimitBase = 200,
			DensityBase = 300
		}

		private const int SliderWidth = 425;
		private const int SliderLabelWidth = 125;
		private const int SliderSpacing = 60;

		private readonly DemonicSigil m_Sigil;
		private readonly Difficulty m_Difficulty;
		private readonly int m_SpawnDensity;
		private readonly int m_TimeIndex;

		// ALWAYS SHOWS THE PLAYER'S PREFERENCES; MOVING A SLIDER CHANGES THEM
		public DemonicSigilGump( PlayerMobile from, DemonicSigil sigil ) : base( 50, 50 )
		{
			m_Sigil = sigil;
			m_Difficulty = from.Preferences.DungeonDifficulty;
			m_SpawnDensity = from.Preferences.DungeonSpawnDensity;
			m_TimeIndex = from.Preferences.DungeonTimeIndex;

			from.CloseGump( typeof( DemonicSigilGump ) );

			AddImage( 0, 0, 9582, Server.Misc.PlayerSettings.GetGumpHue( from ) );

			int x = 10;
			int y = 10;

			TextDefinition.AddHtmlText( this, x, y, 540, 40, "Demonic Sigil", HtmlColors.COOL_BLUE );
			x += 10;
			y += 35;

			DungeonComplexity dungeonComplexity = DungeonComplexity.Find( sigil.Definition );
			TextDefinition.AddHtmlText( this, x, y, 540, 40, string.Format( "I will open the way to {0}. Defeat its master before your time runs out.",
				string.Format( "{0} ({1})", GetDungeonTitle( sigil ), dungeonComplexity != null ? dungeonComplexity.Complexity.ToString() : "unknown") ), HtmlColors.COOL_BLUE );
			y += 50;
			
			AddRewards( x, y, DungeonMaster.TimeLimits[m_TimeIndex] );
			y += 105;

			AddSlider( x, y, "Difficulty", "Increase the health and damage of every creature", Buttons.DifficultyBase, (int)Difficulty.Epic + 1, (int)m_Difficulty );
			y += SliderSpacing;

			AddSlider( x, y, "Density", "Increase how many creatures dwell in the dungeon, and how many must fall to wake its master", Buttons.DensityBase,
				DungeonInstanceType.MaxSpawnDensity - DungeonInstanceType.MinSpawnDensity + 1, m_SpawnDensity - DungeonInstanceType.MinSpawnDensity );
			y += SliderSpacing;

			AddSlider( x, y, "Time Limit", "How long you have to defeat its master before the dungeon crumbles", Buttons.TimeLimitBase, DungeonMaster.TimeLimits.Length, m_TimeIndex );
			y += SliderSpacing;

			x = 471;
			y = 360;
			AddButton( x, y, 4005, 4007, (int)Buttons.Open, GumpButtonType.Reply, 0 );
			TextDefinition.AddHtmlText( this, x + 33, y + 3, 100, 20, "I am ready", HtmlColors.COOL_BLUE );
		}

		private void AddRewards( int x, int y, TimeSpan limit )
		{
			TextDefinition.AddHtmlText( this, x, y, 300, 20, "Rewards", HtmlColors.COOL_BLUE );
			AddTooltip( "Improved by shortening the Time Limit and increasing Difficulty and Density" );
			x += 10;
			y += 25;

			DungeonComplexity tier = DungeonComplexity.Find( m_Sigil.Definition );
			Complexity complexity = tier != null ? tier.Complexity : Complexity.None;
			AddReward( x, y, 10329, "Gold", DungeonRewards.GetGoldPercent( limit, m_Difficulty, m_SpawnDensity, complexity ) );
			AddReward( x + 50, y, 10344, "A powerful item", DungeonRewards.GetBossItemDropChance( limit, m_Difficulty, m_SpawnDensity, complexity ) );
			AddReward( x + 100, y, 10339, "Artifact", DungeonRewards.GetArtifactDropChance( limit, m_Difficulty, m_SpawnDensity, complexity ) );
			AddReward( x + 150, y, 10350, "Rare item", DungeonRewards.GetRareItemDropChance( limit, m_Difficulty, m_SpawnDensity, complexity ) );
			AddReward( x + 200, y, 10331, "Magical items", DungeonRewards.GetMagicItemCount( limit, m_Difficulty, m_SpawnDensity, complexity ), false );
			AddReward( x + 250, y, 10349, "Maximum properties per magical item", LootPackEntry.GetMaxEnchantProperties( DungeonRewards.GetMagicItemEnchantPower( limit, m_Difficulty, m_SpawnDensity, complexity ) ), false );
		}

		private void AddReward( int x, int y, int image, string tooltip, int value, bool isPercent = true )
		{
			AddImage( x, y, image );
			AddTooltip( tooltip );
			TextDefinition.AddHtmlText( this, x, y + 35, 32, 20, String.Format( "<CENTER>{0}{1}</CENTER>", value, isPercent ? "%" : "" ), HtmlColors.COOL_BLUE );
		}

		private void AddSlider( int x, int y, string label, string tooltip, Buttons baseValue, int ticks, int selected )
		{
			TextDefinition.AddHtmlText( this, x, y, SliderLabelWidth, 20, label, HtmlColors.COOL_BLUE );
			TextDefinition.AddHtmlText( this, x + 10, y + 20, SliderLabelWidth, 20, GetTickLabel( baseValue, selected ), HtmlColors.COOL_BLUE );
			AddTooltip( tooltip );
			x += SliderLabelWidth;

			int space = (int)( (double)( SliderWidth - 14 ) / ( ticks - 1 ) );
			AddImageTiled( x, y + 18, SliderWidth, 3, 2700 );

			const int UpArrow = 5600;
			const int DownArrow = 5602;

			for ( int i = 0; i < ticks; i++ )
			{
				if ( i == selected )
				{
					AddImage( x + ( i * space ), y, DownArrow );
					AddImage( x + ( i * space ), y + 24, UpArrow );
				}
				else
				{
					AddButton( x + ( i * space ), y + 24, UpArrow, UpArrow, (int)baseValue + i, GumpButtonType.Reply, 0 );
				}

				AddTooltip( String.Format( "{0}: {1}", label, GetTickLabel( baseValue, i ) ) );
			}
		}

		private static string GetDungeonTitle( DemonicSigil sigil )
		{
			if ( sigil.Definition == null )
				return "A Lost Dungeon";

			string name = sigil.Definition.Name;
			return name.StartsWith( "the " ) ? name.Substring( 4 ) : name;
		}

		private static string GetTickLabel( Buttons baseValue, int tick )
		{
			switch ( baseValue )
			{
				case Buttons.DifficultyBase: return ( (Difficulty)tick ).ToString();
				case Buttons.DensityBase: return DungeonMaster.GetDensityLabel( DungeonInstanceType.MinSpawnDensity + tick );
				default: return DungeonMaster.GetTimeLimitLabel( DungeonMaster.TimeLimits[tick] );
			}
		}

		public override void OnResponse( NetState state, RelayInfo info )
		{
			PlayerMobile from = state.Mobile as PlayerMobile;
			if ( from == null || info.ButtonID == 0 || m_Sigil == null || m_Sigil.Deleted || !m_Sigil.IsChildOf( from.Backpack ) )
				return;

			int id = info.ButtonID;

			if ( id == (int)Buttons.Open )
			{
				DungeonMaster master = DemonicSigil.FindMaster( from );
				if ( master == null )
				{
					from.SendMessage( 0x22, "The sigil throbs with demonic power. It must be returned through a demonic rift." );
					return;
				}

				from.SendMessage( "Target the pedestal to place the sigil upon it." );
				from.Target = new PedestalTarget( m_Sigil );
				return;
			}

			if ( id >= (int)Buttons.DensityBase )
				from.Preferences.DungeonSpawnDensity = DungeonInstanceType.MinSpawnDensity + id - (int)Buttons.DensityBase;
			else if ( id >= (int)Buttons.TimeLimitBase )
				from.Preferences.DungeonTimeIndex = id - (int)Buttons.TimeLimitBase;
			else if ( id >= (int)Buttons.DifficultyBase )
				from.Preferences.DungeonDifficulty = (Difficulty)( id - (int)Buttons.DifficultyBase );

			from.SendGump( new DemonicSigilGump( from, m_Sigil ) );
		}
	}

	public class PedestalTarget : Target
	{
		private readonly DemonicSigil m_Sigil;

		public PedestalTarget( DemonicSigil sigil ) : base( 3, false, TargetFlags.None )
		{
			m_Sigil = sigil;
		}

		protected override void OnTarget( Mobile from, object targeted )
		{
			if ( m_Sigil.Deleted || !m_Sigil.IsChildOf( from.Backpack ) )
				return;

			DungeonMasterSigilPart part = targeted as DungeonMasterSigilPart;
			DungeonMasterSigil pedestal = part != null ? part.Addon as DungeonMasterSigil : null;

			if ( pedestal == null )
				from.SendMessage( "The sigil belongs on the pedestal beside the Dungeon Master." );
			else
				pedestal.OnSigilDropped( part, from, m_Sigil );
		}
	}
}