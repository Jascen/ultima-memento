using System;
using System.Collections.Generic;

namespace Server.Engines.Instancing
{
	public enum Complexity
	{
		None = 0,
		Simple,
		Moderate,
		Complex,
		Labyrinthine
	}

	// HOW MUCH GROUND A DUNGEON COVERS, GROUPED FROM THE COMPLEXITY AUDIT: CAPS THE POINTS THAT WAKE ITS MASTER
	public sealed class DungeonComplexity
	{
		public readonly Complexity Complexity;
		public readonly int NormalCap; // MOST POINTS A RUN REQUIRES AT THE DEFAULT SPAWN DENSITY; SCALES WITH IT
		private readonly string[] m_Dungeons;

		// SIMPLEST FIRST; DUNGEONS BY REGION NAME, WHICH IS UNIQUE ACROSS THE FACETS
		private static readonly DungeonComplexity[] m_Tiers = new DungeonComplexity[]
		{
			new DungeonComplexity( Complexity.Simple, 35000,
				"the Tomb of the Fallen Wizard",
				"the Perinian Depths",
				"the Undersea Pass",
				"the Azure Castle",
				"the City of the Dead",
				"the Tomb of Kazibal",
				"Dungeon Exodus",
				"the Blood Temple",
				"Dungeon Doom",
				"the Ancient Pyramid",
				"Dardin's Pit",
				"the Volcanic Cave",
				"Dungeon Torment",
				"the Cave of Fire",
				"Dungeon Ankh",
				"Dungeon Bane",
				"the Cave of Souls",
				"Dungeon Scorn",
				"the Frozen Hells",
				"Dungeon Wicked",
				"Dungeon Hate",
				"the Ancient Prison",
				"Dungeon Vile",
				"the Gargoyle Crypts",
				"the Ratmen Mines",
				"the Flooded Temple",
				"Dungeon Wrath",
				"the Serpent Sanctum",
				"the Ratmen Lair",
				"the Pirate Cave" ),

			new DungeonComplexity( Complexity.Moderate, 80000,
				"the Tombs",
				"the Cave of Banished Mages",
				"the Dungeon of Time Awaits",
				"Dungeon Shame",
				"the Mausoleum",
				"the Storm Giant Lair",
				"the Fires of Hell",
				"the Mines of Morinia",
				"the Corrupt Pass",
				"Dungeon Deceit",
				"Dungeon Rock",
				"the City of Embers",
				"Dungeon Clues",
				"the Cave of the Zuluu",
				"Argentrock Castle",
				"Dungeon Covetous",
				"the Scurvy Reef",
				"Dungeon Hythloth",
				"Terathan Keep",
				"the Catacombs of Azerok",
				"the Caverns of Poseidon",
				"the Ice Queen Fortress",
				"the Valley of Dark Druids",
				"Dungeon Wrong" ),

			new DungeonComplexity( Complexity.Complex, 120000,
				"the Crypts of Dracula",
				"Dungeon Destard",
				"the Halls of Ogrimar",
				"the Dragon's Maw",
				"the Glacial Scar",
				"the Daemon's Crag",
				"the Forgotten Halls",
				"the Dungeon of the Mad Archmage",
				"the Lodoria Catacombs" ),

			new DungeonComplexity( Complexity.Labyrinthine, 200000,
				"the Ancient Sky Ship",
				"the Vault of the Black Knight",
				"the Hall of the Mountain King",
				"the Zealan Tombs",
				"Morgaelin's Inferno",
				"the Depths of Carthax Lake",
				"the Tower of Brass",
				"the Stygian Abyss",
				"Dungeon Despise",
				"the Temple of Osirus",
				"the Sanctum of Saltmarsh",
				"the Dungeon of the Lich King" )
		};

		private static Dictionary<string, DungeonComplexity> m_ByDungeon;

		private DungeonComplexity( Complexity complexity, int normalCap, params string[] dungeons )
		{
			Complexity = complexity;
			NormalCap = normalCap;
			m_Dungeons = dungeons;
		}

		public static DungeonComplexity[] Tiers { get { return m_Tiers; } }

		// NULL FOR A DUNGEON NO GROUP NAMES: ITS RUNS KEEP THE UNCAPPED THRESHOLD
		public static DungeonComplexity Find( DungeonInstanceType.DungeonInstanceDefinition def )
		{
			if ( def == null || def.Name == null )
				return null;

			if ( m_ByDungeon == null )
			{
				Dictionary<string, DungeonComplexity> byDungeon = new Dictionary<string, DungeonComplexity>( StringComparer.OrdinalIgnoreCase );
				foreach ( DungeonComplexity tier in m_Tiers )
				{
					foreach ( string dungeon in tier.m_Dungeons )
						byDungeon[dungeon] = tier;
				}
				m_ByDungeon = byDungeon;
			}

			DungeonComplexity found;
			return m_ByDungeon.TryGetValue( def.Name, out found ) ? found : null;
		}

		// THE CAP GROWS WITH THE SPAWN, SO A DENSER RUN STILL ASKS FOR THE SAME SHARE OF IT
		public int GetCap( int density )
		{
			long cap = (long)NormalCap * density / DungeonInstanceType.DefaultSpawnDensity;
			return (int)Math.Min( Int32.MaxValue, Math.Max( 1, cap ) );
		}
	}
}
