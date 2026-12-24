using System;
using System.Collections.Generic;
using Server;
using Server.Items;
using Server.Mobiles;
using Server.Timers;

namespace Server.Engines.Instancing
{
	// A STONE HALL BUILT FROM ITEMS ON A BLACK STRETCH OF SERPENT ISLAND, ONE PER RIFT
	public class DungeonLobbyInstanceType : InstanceType
	{
		public static readonly DungeonLobbyInstanceType Instance = new DungeonLobbyInstanceType();

		public const int CenterX = 2424;
		public const int CenterY = 1800;
		public const int FloorZ = 0;

		private const int HalfSize = 8;
		private const int DaisOffsetY = -5;
		private const int DaisHeight = 5;
		private const int DaisHue = 0x497;
		private const int SigilOffsetX = 2;

		// THE VAULT LEANS ON THE EAST WALL: ITS DOORWAY IS IN THAT WALL, ITS OWN WALLS RUN OUT TO VaultEast
		private const int VaultWest = HalfSize + 1;
		private const int VaultEast = HalfSize + 9;
		private const int VaultHalf = 4;

		// WHERE THE RUN'S CHEST STANDS, AS AN OFFSET FROM THE CENTRE
		private const int VaultChestX = 13;

		private const int WallEastWest = 0x241;
		private const int WallNorthSouth = 0x242;
		private const int WallSoutheastPost = 0x243;
		private const int WallNorthwestCorner = 0x244;

		// FURNISHINGS ALONG THE TWO BACK WALLS: ITEM ID AND OFFSET FROM THE CENTRE
		private static readonly int[,] Decor = new int[,]
		{
			{ 0xA99, -8, -6 }, { 0xA9A, -8, -5 }, { 0x1709, -8, -3 }, { 0x1709, -8, 2 }, { 0xA99, -8, 4 }, { 0xA9A, -8, 5 },
			{ 0xA97, -6, -8 }, { 0xA98, -5, -8 }, { 0x170A, 3, -8 }, { 0xA97, 5, -8 }, { 0xA98, 6, -8 },
			{ 0xB26, -4, -7 }, { 0xB26, 4, -7 }, { 0x1B09, -6, 6 }, { 0x1B0B, 6, 1 }
		};

		private DungeonLobbyInstanceType()
		{
		}

		public override string Key { get { return "DungeonLobby"; } }
		public override int PoolBaseIndex { get { return 128; } }
		public override int PoolSize { get { return 16; } }
		public override Point3D Landing { get { return new Point3D( CenterX, CenterY + HalfSize - 3, FloorZ ); } }
		public override string RegionName { get { return "the Dungeon Master's Hall"; } }
		public override TimeSpan UnloadAfter { get { return TimeSpan.FromMinutes( 10 ); } }

		public override Rectangle3D RegionFootprint()
		{
			int size = HalfSize + 2;
			return new Rectangle3D( new Point3D( CenterX - size, CenterY - size, sbyte.MinValue ), new Point3D( CenterX + VaultEast + 3, CenterY + size + 1, sbyte.MaxValue ) );
		}

		public static Point3D DaisTop { get { return new Point3D( CenterX, CenterY + DaisOffsetY, FloorZ + DaisHeight ); } }

		// A FALLEN BOSS'S CHEST AND ITS SHOWER OF COIN LAND IN THE HALL'S VAULT
		public static void StockVault( Map map, Item chest, int piles )
		{
			chest.MoveToWorld( new Point3D( CenterX + VaultChestX, CenterY, FloorZ ), map );

			for ( int i = 0; i < piles; i++ )
				new GoodiesTimer( map, CenterX + Utility.RandomMinMax( VaultWest + 1, VaultEast - 1 ), CenterY + Utility.RandomMinMax( 1 - VaultHalf, VaultHalf - 1 ) ).Start();
		}

		// THE CHEST AND ANYTHING LEFT LYING LOOSE; THE ROOM'S OWN FIXTURES STAY
		private static bool IsVaultLoot( Item item )
		{
			return item is DungeonBossChest || item.Movable;
		}

		private static Rectangle2D VaultArea
		{
			get { return new Rectangle2D( new Point2D( CenterX + VaultWest + 1, CenterY - VaultHalf + 1 ), new Point2D( CenterX + VaultEast, CenterY + VaultHalf ) ); }
		}

		private static List<Item> GetVaultLoot( Map map )
		{
			List<Item> loot = new List<Item>();
			if ( map == null )
				return loot;

			IPooledEnumerable eable = map.GetItemsInBounds( VaultArea );
			foreach ( Item item in eable )
			{
				if ( item.Parent == null && IsVaultLoot( item ) )
					loot.Add( item );
			}
			eable.Free();

			return loot;
		}

		public static bool VaultHasLoot( Map map )
		{
			foreach ( Item item in GetVaultLoot( map ) )
			{
				DungeonBossChest chest = item as DungeonBossChest;
				if ( chest == null || chest.HasTreasure )
					return true;
			}

			return false;
		}

		// THE CHEST AND THE COIN AROUND IT ARE ONLY FOR THOSE WHO WON THEM
		public override bool CheckAccessibility( Item item, Mobile from )
		{
			if ( item.Parent != null || !VaultArea.Contains( item.Location ) || !IsVaultLoot( item ) )
				return true;

			Instance inst = GetLiveInstance( item.Map );
			DungeonMaster master = inst != null ? inst.Data as DungeonMaster : null;
			return master == null || master.MayLoot( from );
		}

		// WHOEVER A MEMBER BRINGS INTO THEIR PARTY SHARES THE RUN FROM THEN ON
		public void OnPartyJoined( Mobile leader, Mobile joined )
		{
			foreach ( Instance inst in LiveInstances )
			{
				DungeonMaster master = inst.Data as DungeonMaster;
				if ( master != null )
					master.OnPartyJoined( leader, joined );
			}
		}

		// A NEW DUNGEON TAKES THE PLACE OF THE LAST ONE'S SPOILS
		public static void ClearVault( Map map )
		{
			List<Item> loot = GetVaultLoot( map );
			for ( int i = 0; i < loot.Count; i++ )
				loot[i].Delete();
		}

		public bool HasHall( DemonRiftPortal rift )
		{
			return GetByKey( rift.Serial ) != null;
		}

		// A HALL IS KEPT WHILE THE DUNGEON BEHIND ITS PORTAL RUNS
		protected override bool IsInUse( Instance inst )
		{
			DungeonMaster master = inst.Data as DungeonMaster;
			Item portal = master != null ? master.Portal : null;
			return HasPlayersInside( inst ) || ( portal != null && !portal.Deleted && DungeonInstanceType.Instance.HasInstance( portal.Serial ) );
		}

		// THE HALL BELONGS TO THE RIFT, NOT TO WHOEVER ENTERED IT: A CHARACTER REBORN UNDER A NEW SERIAL STILL FINDS THE SAME ONE
		public bool Enter( Mobile from, DemonRiftPortal rift )
		{
			Instance inst = GetByKey( rift.Serial );
			bool created = inst == null;

			if ( created )
			{
				inst = GetOrCreateByKey( rift.Serial );
				inst.SetReturn( rift.Map, rift.Location );
			}

			if ( !SendToInstance( from, inst ) )
			{
				if ( created )
					FreeInstance( inst );

				return false;
			}

			from.SendMessage( 0x22, "The rift pulls you through into a silent hall of black stone." );

			DungeonMaster master = inst.Data as DungeonMaster;
			if ( master != null )
				master.Greet( from );

			return true;
		}

		protected override Map PoolBaseMapFor( int slot )
		{
			return Map.SerpentIsland;
		}

		protected override void OnFreeInstance( Instance inst, Map liveMap )
		{
			if ( liveMap != null )
				ClearMap( liveMap, inst );
		}

		// HALLS ARE REBUILT FROM THEIR DUNGEON MASTERS; ANY OTHER HALL MAP IS CLEARED
		public override void OnLoad()
		{
			HashSet<int> kept = new HashSet<int>();

			foreach ( Mobile m in World.Mobiles.Values )
			{
				DungeonMaster master = m as DungeonMaster;
				if ( master == null || !IsPoolMap( master.Map ) || GetByKey( master.HallKey ) != null )
					continue;

				Instance inst = GetOrCreateByKey( master.HallKey );
				inst.SetReturn( master.ReturnMap, master.ReturnPoint );
				inst.Data = master;

				if ( RestoreLive( inst, master.Map.MapIndex ) )
					kept.Add( master.Map.MapIndex );
				else
					FreeInstance( inst );
			}

			ClearPoolMaps( kept );
		}

		public override void OnSave()
		{
		}

		protected override void BuildContents( Instance inst, Map map )
		{
			ClearMap( map, null );

			int cx = CenterX, cy = CenterY, z = FloorZ;
			int dx = cx, dy = cy + DaisOffsetY;

			for ( int x = cx - HalfSize; x <= cx + HalfSize; x++ )
				for ( int y = cy - HalfSize; y <= cy + HalfSize; y++ )
					Place( map, new Static( 0x500 + Utility.Random( 4 ) ), x, y, z, 0 );

			BuildWalls( map, cx, cy, z );
			BuildVault( map, cx, cy, z );
			BuildDais( map, dx, dy, z );
			BuildPentagram( map, cx, cy, z );

			for ( int i = 0; i < Decor.GetLength( 0 ); i++ )
				Place( map, new Static( Decor[i, 0] ), cx + Decor[i, 1], cy + Decor[i, 2], z, 0 );

			Place( map, new AnkhWest(), cx - HalfSize, cy - 1, z, -1 );

			for ( int i = 0; i < 4; i++ )
				Place( map, new BrazierTall(), cx + ( i % 2 == 0 ? -1 : 1 ) * ( HalfSize - 1 ), cy + ( i < 2 ? -1 : 1 ) * ( HalfSize - 1 ), z, -1 );

			Place( map, new Brazier(), dx - 3, dy, z, -1 );
			Place( map, new Brazier(), dx + 3, dy, z, -1 );
			Place( map, new DungeonLobbyExit(), cx, cy + HalfSize, z, -1 );

			DungeonMaster master = new DungeonMaster();
			master.BindHall( inst );
			master.Direction = Direction.South;
			master.MoveToWorld( new Point3D( cx, cy, z ), map );
			inst.Data = master;

			DungeonMasterSigil sigil = new DungeonMasterSigil();
			sigil.Master = master;
			sigil.MoveToWorld( new Point3D( cx + SigilOffsetX, cy, z ), map );
			master.Sigil = sigil;
		}

		private static void BuildWalls( Map map, int cx, int cy, int z )
		{
			int west = cx - HalfSize - 1, east = cx + HalfSize + 1;
			int north = cy - HalfSize - 1, south = cy + HalfSize + 1;

			for ( int x = west + 1; x < east; x++ )
			{
				Place( map, new Static( WallEastWest ), x, north, z, 0 );
				Place( map, new Static( WallEastWest ), x, south, z, 0 );
			}

			for ( int y = north + 1; y < south; y++ )
			{
				Place( map, new Static( WallNorthSouth ), west, y, z, 0 );

				// THE VAULT'S DOORWAY
				if ( y != cy )
					Place( map, new Static( WallNorthSouth ), east, y, z, 0 );
			}

			Place( map, new Static( WallNorthwestCorner ), west, north, z, 0 );
			Place( map, new Static( WallEastWest ), east, north, z, 0 );
			Place( map, new Static( WallNorthSouth ), west, south, z, 0 );
			Place( map, new Static( WallSoutheastPost ), east, south, z, 0 );
		}

		// A SMALL ROOM OFF THE EAST WALL WHERE EACH FALLEN BOSS'S TREASURE IS LAID
		private static void BuildVault( Map map, int cx, int cy, int z )
		{
			int west = cx + VaultWest, east = cx + VaultEast;
			int north = cy - VaultHalf, south = cy + VaultHalf;

			for ( int x = west + 1; x < east; x++ )
				for ( int y = north + 1; y < south; y++ )
					Place( map, new Static( 0x500 + Utility.Random( 4 ) ), x, y, z, 0 );

			for ( int x = west + 1; x < east; x++ )
			{
				Place( map, new Static( WallEastWest ), x, north, z, 0 );
				Place( map, new Static( WallEastWest ), x, south, z, 0 );
			}

			for ( int y = north + 1; y < south; y++ )
				Place( map, new Static( WallNorthSouth ), east, y, z, 0 );

			Place( map, new Static( WallEastWest ), east, north, z, 0 );
			Place( map, new Static( WallSoutheastPost ), east, south, z, 0 );

			Place( map, new BrazierTall(), east - 1, north + 1, z, -1 );
			Place( map, new BrazierTall(), east - 1, south - 1, z, -1 );

			// THE DOORWAY THROUGH THE HALL'S EAST WALL
			Place( map, new Static( 0x500 + Utility.Random( 4 ) ), west, cy, z, 0 );
		}

		// THE CHAMPION PLATFORM: A 3X3 TOP WITH STAIRS ON EVERY SIDE
		private static void BuildDais( Map map, int dx, int dy, int z )
		{
			for ( int x = -1; x <= 1; x++ )
				for ( int y = -1; y <= 1; y++ )
					Place( map, new Static( 0x750 ), dx + x, dy + y, z, DaisHue );

			for ( int i = -1; i <= 1; i++ )
			{
				Place( map, new Static( 0x751 ), dx + i, dy + 2, z, DaisHue );
				Place( map, new Static( 0x752 ), dx + 2, dy + i, z, DaisHue );
				Place( map, new Static( 0x753 ), dx + i, dy - 2, z, DaisHue );
				Place( map, new Static( 0x754 ), dx - 2, dy + i, z, DaisHue );
			}

			Place( map, new Static( 0x759 ), dx - 2, dy - 2, z, DaisHue );
			Place( map, new Static( 0x75A ), dx + 2, dy + 2, z, DaisHue );
			Place( map, new Static( 0x75B ), dx - 2, dy + 2, z, DaisHue );
			Place( map, new Static( 0x75C ), dx + 2, dy - 2, z, DaisHue );
		}

		private static void BuildPentagram( Map map, int cx, int cy, int z )
		{
			int[,] parts = new int[,]
			{
				{ 0xFE7, -1, -1 }, { 0xFE8, 0, -1 }, { 0xFEB, 1, -1 },
				{ 0xFE6, -1, 0 }, { 0xFEA, 0, 0 }, { 0xFEE, 1, 0 },
				{ 0xFE9, -1, 1 }, { 0xFEC, 0, 1 }, { 0xFED, 1, 1 }
			};

			for ( int i = 0; i < parts.GetLength( 0 ); i++ )
				Place( map, new Static( parts[i, 0] ), cx + parts[i, 1], cy + parts[i, 2], z, 0 );
		}

		private static void Place( Map map, Item item, int x, int y, int z, int hue )
		{
			if ( hue >= 0 )
				item.Hue = hue;

			item.Movable = false;
			item.MoveToWorld( new Point3D( x, y, z ), map );
		}
	}
}
