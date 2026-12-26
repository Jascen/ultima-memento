using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Server;
using Server.Commands;
using Server.Items;
using Server.Misc;
using Server.Mobiles;
using Server.Regions;

namespace Server.Engines.Instancing
{
	public partial class DungeonInstanceType
	{
		private int m_NextRuntimeSpawnId = -100000000;

		private List<BaseRegion> CopyRegions( DungeonRun run, Map map, List<SpawnEntry> spawns )
		{
			DungeonInstanceDefinition definition = run.Definition;
			List<BaseRegion> regions = new List<BaseRegion>();

			foreach ( BaseRegion source in definition.ConnectedRegions )
			{
				BaseRegion copy = CopyRegion( source, map, (Rectangle3D[])source.Area.Clone() );
				if ( copy == null )
					continue;

				copy.Register();

				if ( spawns != null )
					copy.Spawns = CopySpawns( source, copy, spawns, run.SpawnDensity );

				regions.Add( copy );
			}

			return regions;
		}

		// SAME TYPE, NAME AND SETTINGS AS THE REAL REGION, SO LIGHT, MUSIC AND REGION CHECKS MATCH
		private static BaseRegion CopyRegion( BaseRegion source, Map map, Rectangle3D[] area )
		{
			BaseRegion copy;
			DungeonRegion dungeon = source as DungeonRegion;

			if ( dungeon != null )
			{
				DungeonRegion d = new DungeonRegion( source.Name, map, source.Priority, area );
				d.EntranceLocation = dungeon.EntranceLocation;
				d.EntranceMap = dungeon.EntranceMap;
				copy = d;
			}
			else if ( source is CaveRegion )
				copy = new CaveRegion( source.Name, map, source.Priority, area );
			else if ( source is DeadRegion )
				copy = new DeadRegion( source.Name, map, source.Priority, area );
			else if ( source is BardDungeonRegion )
				copy = new BardDungeonRegion( source.Name, map, source.Priority, area );
			else if ( source is PublicRegion )
				copy = new PublicRegion( source.Name, map, source.Priority, area );
			else
				return null;

			copy.RuneName = source.RuneName;
			copy.GoLocation = source.GoLocation;
			copy.Music = source.Music;
			copy.SpawnZLevel = source.SpawnZLevel;
			copy.NoLogoutDelay = source.NoLogoutDelay;
			copy.ExcludeFromParentSpawns = source.ExcludeFromParentSpawns;
			return copy;
		}

		private SpawnEntry[] CopySpawns( BaseRegion source, BaseRegion copy, List<SpawnEntry> all, int density )
		{
			if ( source.Spawns == null )
				return null;

			List<SpawnEntry> list = new List<SpawnEntry>();

			foreach ( SpawnEntry e in source.Spawns )
			{
				if ( e == null || e.Definition == null || e.Max <= 0 || SpawnsTreasure( e.Definition ) )
					continue;

				while ( SpawnEntry.Table.Contains( m_NextRuntimeSpawnId ) )
					m_NextRuntimeSpawnId--;

				SpawnEntry entry = new SpawnEntry( m_NextRuntimeSpawnId--, copy, e.HomeLocation, e.HomeRange, e.Direction, e.Definition, SpawnsItems( e.Definition ) ? e.Max : e.Max * density, e.MinSpawnTime, e.MaxSpawnTime );
				list.Add( entry );
				all.Add( entry );
			}

			return list.ToArray();
		}

		// DENSITY IS FOR MONSTERS; TRAPS AND ANYTHING ELSE THAT IS NOT ALIVE KEEP THEIR OVERWORLD COUNT
		private static bool SpawnsItems( SpawnDefinition definition )
		{
			SpawnGroup group = definition as SpawnGroup;
			if ( group == null )
				return definition is SpawnItem;

			foreach ( SpawnGroupElement element in group.Elements )
			{
				if ( SpawnsItems( element.SpawnDefinition ) )
					return true;
			}

			return false;
		}

		// INSTANCES HOLD NO CHESTS, TRAP-DOOR STASHES OR TREASURE HOARDS
		private static bool IsTreasureType( Type type )
		{
			return typeof( Container ).IsAssignableFrom( type ) || typeof( HiddenChest ).IsAssignableFrom( type ) || typeof( DungeonChestSpawner ).IsAssignableFrom( type )
				|| typeof( HoardTile ).IsAssignableFrom( type ) || typeof( HoardPiles ).IsAssignableFrom( type );
		}

		private static bool SpawnsTreasure( SpawnDefinition definition )
		{
			SpawnType single = definition as SpawnType;
			if ( single != null )
				return single.Type != null && IsTreasureType( single.Type );

			return definition.CanSpawn( typeof( HiddenChest ), typeof( DungeonChest ), typeof( DungeonChestSpawner ), typeof( HoardTile ), typeof( HoardPiles ) );
		}

		// EACH BELONGS TO A QUEST OR GIVES EACH PLAYER ITS REWARD ONLY ONCE. SOME CANNOT DIE WITHOUT THEIR QUEST'S ITEM, AND SOME MOVE THEMSELVES
		// TO THE REAL WORLD AS THEY SPAWN, SO A RUN NEVER CREATES ONE: SOMETHING STRONG THAT LIVES THERE STANDS IN ITS PLACE
		private static readonly Type[] QuestVillains = new Type[]
		{
			typeof( TitanStratos ), typeof( TitanLithos ), typeof( TitanPyros ), typeof( TitanHydros ),
			typeof( BaneOfAnarchy ), typeof( BaneOfInsanity ), typeof( BaneOfWantoness ),
			typeof( SerpentOfChaos ), typeof( SerpentOfOrder ), typeof( Shadowlord ), typeof( Exodus ), typeof( Vordo ),
			typeof( Arachnar ), typeof( CaddelliteDragon ), typeof( Surtaz ), typeof( Vulcrum ), typeof( Xurtzar ),
			typeof( Mangar ), typeof( Tarjan ), typeof( GrayDragon ), typeof( Spectres ), typeof( BlackKnight ),
			typeof( CodexGargoyleA ), typeof( CodexGargoyleB ), typeof( KhumashGor ), typeof( SlasherOfVoid ), typeof( RuneGuardian ), typeof( BaronAlmric ),
			typeof( BlackGateDemon ), typeof( BloodDemigod ), typeof( DragonKing ), typeof( OrkDemigod ), typeof( LichKing ),
			typeof( Dracula ), typeof( Satan ), typeof( Jormungandr )
		};

		private static bool IsQuestVillain( Type type )
		{
			return Array.IndexOf( QuestVillains, type ) >= 0;
		}

		// WHAT CALLS A QUEST VILLAIN FORTH WHEN USED
		private static readonly Type[] VillainSummoners = new Type[]
		{
			typeof( SerpentSpawnerOrder ), typeof( SerpentSpawnerChaos ), typeof( TarjanStatue ), typeof( RunesBase )
		};

		// PORTALS THAT SEND PLAYERS TO ANOTHER MAP OR A RANDOM SPOT IN THE REAL WORLD
		private static readonly Type[] UncopiedPortalTypes = new Type[]
		{
			typeof(MagicMirror), typeof(RandomExit), typeof(PrisonExit), typeof(SkullGate), typeof(SerpentPillars), typeof(GateMoon),
			typeof(RaceTeleporter), typeof(BasementDoor), typeof(ElementalExit)
		};

		// SETTING MAP OR LOCATION WOULD PUT THE COPY ON THE REAL MAP
		private static readonly string[] UncopiedProperties = new string[]
		{
			"Map", "Location", "X", "Y", "Z", "Parent", "Spawner"
		};

		// EVERYTHING FIXED IN PLACE, WITH ITEM REFERENCES REMAPPED TO THE COPIES. VACANCIES ARE WHERE QUEST VILLAINS WOULD HAVE SPAWNED
		private static void CloneWorldContent( Map map, DungeonInstanceDefinition definition, int density, HashSet<Mobile> extras, List<Point3D> vacancies )
		{
			Dictionary<Item, Item> clones = new Dictionary<Item, Item>();
			List<Item> sources = new List<Item>();

			foreach ( Item item in World.Items.Values )
			{
				if ( item.Parent == null && Object.ReferenceEquals( item.Map, definition.Map ) && ShouldCloneWorldItem( item, definition ) )
					sources.Add( item );
			}

			foreach ( Item source in sources )
			{
				Item clone = CloneWorldItem( source, definition, density, vacancies );
				if ( clone != null )
					clones[source] = clone;
			}

			foreach ( KeyValuePair<Item, Item> kvp in clones )
			{
				RemapItemReferences( kvp.Value, clones );
				Item clone = ApplyDestinationRule( kvp.Value, map, definition );
				clone.MoveToWorld( kvp.Key.Location, map );

				if ( clone is PremiumSpawner )
				{
					PremiumSpawner source = (PremiumSpawner)kvp.Key;
					int[] counts = new int[] { source.Count, source.CountA, source.CountB, source.CountC, source.CountD, source.CountE };

					((PremiumSpawner)clone).Respawn();

					List<IEntity>[] spawned = ((PremiumSpawner)clone).SpawnedByList;
					for ( int i = 0; i < spawned.Length; i++ )
						AddExtras( spawned[i], counts[i], extras );
				}
				else if ( clone is Spawner )
				{
					((Spawner)clone).Respawn();
					AddExtras( ((Spawner)clone).Spawned, ((Spawner)kvp.Key).Count, extras );
				}
			}

			CloneDecoratedTeleporters( map, definition );
		}

		// WHAT A SPAWNER PUT OUT BEYOND ITS OVERWORLD COUNT IS THERE ONLY FOR THE DENSITY
		private static void AddExtras<T>( List<T> spawned, int overworldCount, HashSet<Mobile> extras )
		{
			for ( int i = Math.Max( 0, overworldCount ); i < spawned.Count; i++ )
			{
				Mobile m = spawned[i] as Mobile;
				if ( m != null )
					extras.Add( m );
			}
		}

		private static bool ShouldCloneWorldItem( Item item, DungeonInstanceDefinition definition )
		{
			if ( IsTreasureType( item.GetType() ) )
				return false;

			// THE COPIED SPAWNER MAKES ITS OWN POOL, AND A PREMIUM SPAWNER NEVER MARKS WHAT IT SPAWNED
			if ( item is MagicPool )
				return false;

			if ( item is Spawner || item is PremiumSpawner )
				return definition.Contains( item.Location );

			if ( item is BaseDoor || IsTeleportItem( item ) )
				return definition.ContainsFunctionalItem( item.Location );

			if ( !definition.Contains( item.Location ) || item.Movable || item.Spawner != null )
				return false;

			if ( item is Corpse || item is BaseMulti || item is DungeonInstanceGate || item is DungeonInstanceExitTeleporter || Array.IndexOf( UncopiedPortalTypes, item.GetType() ) >= 0
				|| Array.IndexOf( VillainSummoners, item.GetType() ) >= 0 )
				return false;

			// COMPONENTS COME WITH THEIR ADDON WHEN IT CAN BE COPIED
			AddonComponent component = item as AddonComponent;
			return component == null || component.Addon == null || !IsCloneableAddon( component.Addon, definition );
		}

		private static bool IsTeleportItem( Item item )
		{
			return item is Teleporter || item is moongates || item is QuestTeleporter || item is ThruDoor;
		}

		private static bool IsCloneableAddon( BaseAddon addon, DungeonInstanceDefinition definition )
		{
			return Object.ReferenceEquals( addon.Map, definition.Map ) && addon.Parent == null && definition.Contains( addon.Location )
				&& addon.GetType().GetConstructor( Type.EmptyTypes ) != null;
		}

		private static Item CloneWorldItem( Item source, DungeonInstanceDefinition definition, int density, List<Point3D> vacancies )
		{
			if ( source is BaseDoor )
				return CloneDoor( (BaseDoor)source );

			PremiumSpawner premium = source as PremiumSpawner;
			if ( premium != null )
			{
				int[] counts = new int[] { premium.Count, premium.CountA, premium.CountB, premium.CountC, premium.CountD, premium.CountE };
				List<string>[] names = new List<string>[] { premium.CreaturesName, premium.SubSpawnerA, premium.SubSpawnerB, premium.SubSpawnerC, premium.SubSpawnerD, premium.SubSpawnerE };

				for ( int i = 0; i < names.Length; i++ )
				{
					names[i] = WithoutVillains( names[i], ref counts[i], source.Location, vacancies );
					counts[i] = Densify( counts[i], names[i], density );
				}

				PremiumSpawner clone = new PremiumSpawner( counts[0], counts[1], counts[2], counts[3], counts[4], counts[5],
					premium.SpawnID, premium.MinDelay, premium.MaxDelay, premium.Team, premium.HomeRange, premium.WalkingRange,
					names[0], names[1], names[2], names[3], names[4], names[5] );

				clone.Group = premium.Group;
				clone.Running = false;
				return clone;
			}

			Spawner classic = source as Spawner;
			if ( classic != null )
			{
				int count = classic.Count;
				List<string> names = WithoutVillains( classic.SpawnNames, ref count, source.Location, vacancies );
				Spawner clone = new Spawner( Densify( count, names, density ), classic.MinDelay, classic.MaxDelay, classic.Team, classic.HomeRange, names );
				clone.WalkingRange = classic.WalkingRange;
				clone.Group = classic.Group;
				clone.Running = false;
				return clone;
			}

			BaseAddon addon = source as BaseAddon;
			if ( addon != null )
				return IsCloneableAddon( addon, definition ) ? CloneItem( addon ) : null;

			Item copy = source is AddonComponent ? null : CloneItem( source );
			return copy ?? CloneAsStatic( source );
		}

		private static Item CloneItem( Item source )
		{
			try
			{
				Item item = Activator.CreateInstance( source.GetType() ) as Item;
				if ( item != null )
					CopyItemProperties( item, source );

				return item;
			}
			catch
			{
				return null;
			}
		}

		private static Item CloneDoor( BaseDoor source )
		{
			Item clone = CloneItem( source );
			if ( clone != null )
				return clone;

			DoorFacing facing = DoorFacing.WestCW;
			foreach ( DoorFacing f in Enum.GetValues( typeof( DoorFacing ) ) )
			{
				if ( BaseDoor.GetOffset( f ) == source.Offset )
				{
					facing = f;
					break;
				}
			}

			try
			{
				BaseDoor door = Activator.CreateInstance( source.GetType(), facing ) as BaseDoor;
				if ( door != null )
					CopyItemProperties( door, source );

				return door;
			}
			catch
			{
				return null;
			}
		}

		private static void CopyItemProperties( Item dest, Item src )
		{
			foreach ( PropertyInfo prop in src.GetType().GetProperties() )
			{
				if ( !prop.CanRead || !prop.CanWrite || prop.GetIndexParameters().Length > 0 || Array.IndexOf( UncopiedProperties, prop.Name ) >= 0 )
					continue;

				try
				{
					prop.SetValue( dest, prop.GetValue( src, null ), null );
				}
				catch
				{
				}
			}
		}

		private static void RemapItemReferences( Item clone, Dictionary<Item, Item> clones )
		{
			foreach ( PropertyInfo prop in clone.GetType().GetProperties() )
			{
				if ( !prop.CanRead || !prop.CanWrite || !typeof( Item ).IsAssignableFrom( prop.PropertyType ) || prop.GetIndexParameters().Length > 0 )
					continue;

				try
				{
					Item value = prop.GetValue( clone, null ) as Item;
					Item mapped;

					if ( value != null && clones.TryGetValue( value, out mapped ) && prop.PropertyType.IsInstanceOfType( mapped ) )
						prop.SetValue( clone, mapped, null );
				}
				catch
				{
				}
			}
		}

		private static Item CloneAsStatic( Item source )
		{
			Static copy = new Static( source.ItemID );
			copy.Hue = source.Hue;
			copy.Name = source.Name;
			copy.Light = source.Light;
			copy.Visible = source.Visible;
			return copy;
		}

		// Spawn lists that place items (cauldrons, pools) keep their count; only creature lists get the extra density.
		private static int Densify( int count, List<string> names, int density )
		{
			if ( names != null )
			{
				foreach ( string name in names )
				{
					if ( String.IsNullOrEmpty( name ) )
						continue;

					Type type = FindSpawnType( name );
					if ( type != null && typeof( Item ).IsAssignableFrom( type ) )
						return count;
				}
			}

			return count * density;
		}

		private static Type FindSpawnType( string name )
		{
			return ScriptCompiler.FindTypeByName( name.Split( ' ' )[0] );
		}

		// A LIST THAT ALSO NAMES OTHER MONSTERS IS LEFT TO THEM; ONE OF NOTHING BUT VILLAINS LEAVES A VACANCY FOR EACH IT WOULD HAVE SPAWNED
		private static List<string> WithoutVillains( List<string> source, ref int count, Point3D location, List<Point3D> vacancies )
		{
			List<string> names = source != null ? new List<string>( source ) : new List<string>();
			int removed = names.RemoveAll( delegate( string name ) { return !String.IsNullOrEmpty( name ) && IsQuestVillain( FindSpawnType( name ) ); } );

			if ( removed > 0 && names.TrueForAll( String.IsNullOrEmpty ) )
			{
				for ( int i = 0; i < count; i++ )
					vacancies.Add( location );

				count = 0;
			}

			return names;
		}

		internal static bool TryGetTeleportDestination( Item item, out Map map, out Point3D p )
		{
			if ( item is Teleporter )
			{
				map = ((Teleporter)item).MapDest;
				p = ((Teleporter)item).PointDest;
			}
			else if ( item is moongates )
			{
				map = ((moongates)item).MapDest;
				p = ((moongates)item).PointDest;
			}
			else if ( item is QuestTeleporter )
			{
				map = ((QuestTeleporter)item).TeleporterMapDest;
				p = ((QuestTeleporter)item).TeleporterPointDest;
			}
			else if ( item is ThruDoor )
			{
				map = ((ThruDoor)item).MapDest;
				p = ((ThruDoor)item).PointDest;
			}
			else
			{
				map = null;
				p = Point3D.Zero;
				return false;
			}

			return map != null || p != Point3D.Zero;
		}

		private static Map ResolveDestinationMap( Map sourceMap, Map destinationMap )
		{
			return destinationMap == null || destinationMap == Map.Internal ? sourceMap : destinationMap;
		}

		// INSIDE DESTINATIONS ARE RETARGETED TO THE INSTANCE; ANY OTHER BECOMES AN EXIT
		private static Item ApplyDestinationRule( Item clone, Map map, DungeonInstanceDefinition definition )
		{
			Map destinationMap;
			Point3D destination;

			if ( !TryGetTeleportDestination( clone, out destinationMap, out destination ) )
				return clone;

			if ( destination != Point3D.Zero && Object.ReferenceEquals( ResolveDestinationMap( definition.Map, destinationMap ), definition.Map ) && definition.Contains( destination ) )
			{
				if ( clone is Teleporter )
					((Teleporter)clone).MapDest = map;
				else if ( clone is moongates )
					((moongates)clone).MapDest = map;
				else if ( clone is QuestTeleporter )
					((QuestTeleporter)clone).TeleporterMapDest = map;
				else if ( clone is ThruDoor )
					((ThruDoor)clone).MapDest = map;

				return clone;
			}

			// A DOOR GRAPHIC IS IMPASSABLE, SO A MAGIC DOOR'S EXIT TAKES THE PLAIN EXIT TILE
			Item exit = clone is BaseDoor ? new DungeonInstanceExitTeleporter() : new DungeonInstanceExitTeleporter( clone.ItemID );
			clone.Delete();
			return exit;
		}

		private sealed class DecorationTeleporter
		{
			public DecorationList List;
			public Point3D Location;
			public Map DestMap;
			public Point3D Dest;
		}

		private static readonly Dictionary<Map, List<DecorationTeleporter>> m_DecorationTeleporters = new Dictionary<Map, List<DecorationTeleporter>>();

		private static List<DecorationTeleporter> GetDecorationTeleporters( Map map )
		{
			List<DecorationTeleporter> list;
			if ( m_DecorationTeleporters.TryGetValue( map, out list ) )
				return list;

			m_DecorationTeleporters[map] = list = new List<DecorationTeleporter>();

			string file = Object.ReferenceEquals( map, Map.IslesDread ) ? "IslesOfDread" : map.Name;
			string path = Path.Combine( Core.BaseDirectory, String.Format( "Data/Decoration/{0}.cfg", file ) );
			if ( !File.Exists( path ) )
				return list;

			foreach ( DecorationList decoration in DecorationList.ReadAll( path ) )
			{
				Item sample = decoration.Construct();
				if ( sample == null )
					continue;

				Map destMap;
				Point3D dest;
				bool teleports = TryGetTeleportDestination( sample, out destMap, out dest ) && dest != Point3D.Zero;
				sample.Delete();

				if ( !teleports )
					continue;

				foreach ( DecorationEntry entry in decoration.Entries )
				{
					DecorationTeleporter tp = new DecorationTeleporter();
					tp.List = decoration;
					tp.Location = entry.Location;
					tp.DestMap = destMap;
					tp.Dest = dest;
					list.Add( tp );
				}
			}

			return list;
		}

		private static void CloneDecoratedTeleporters( Map map, DungeonInstanceDefinition definition )
		{
			foreach ( DecorationTeleporter source in GetDecorationTeleporters( definition.Map ) )
			{
				if ( !definition.ContainsFunctionalItem( source.Location ) || HasTeleporterAt( map, source.Location ) )
					continue;

				Item clone = source.List.Construct();
				if ( clone != null )
					ApplyDestinationRule( clone, map, definition ).MoveToWorld( source.Location, map );
			}
		}

		private static bool HasTeleporterAt( Map map, Point3D p )
		{
			bool found = false;

			IPooledEnumerable eable = map.GetItemsInRange( p, 0 );
			foreach ( Item item in eable )
			{
				if ( item.Z == p.Z && ( IsTeleportItem( item ) || item is DungeonInstanceExitTeleporter ) )
					found = true;
			}
			eable.Free();

			return found;
		}
	}
}
