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

		// THE RESURRECTION ROOM LEANS ON THE EAST WALL: ITS DOORWAY IS IN THAT WALL, ITS OWN WALLS RUN OUT TO ResEast
		private const int ResWest = HalfSize + 1;
		private const int ResEast = HalfSize + 10;
		private const int ResNorth = -5;
		private const int ResSouth = 4;
		private const int ResArchY = -1;
		private const int ResAnkhX = ( ResWest + ResEast ) / 2;

		// THE TREASURE ROOM LEANS ON THE WEST WALL, ITS OWN WALLS RUNNING OUT TO TreasureWest AND BRINGING THE STRETCH OF HALL WALL IT SHARES
		private const int TreasureWest = -HalfSize - 10;
		private const int TreasureNorth = -5;
		private const int TreasureSouth = 4;

		// WHERE THE RUN'S CHEST STANDS IN THE TREASURE ROOM, AND THE OPEN FLOOR ITS COIN FALLS ON, AS OFFSETS FROM THE CENTRE
		private const int VaultChestX = -17;
		private const int VaultChestY = -1;
		private static readonly Rectangle2D VaultFloor = new Rectangle2D( -15, -3, 5, 5 );

		private const int WallEastWest = 0x241;
		private const int WallNorthSouth = 0x242;
		private const int WallSoutheastPost = 0x243;
		private const int WallNorthwestCorner = 0x244;

		// AN ARCH IN A NORTH-SOUTH WALL: THE OPENING, AND THE SOLID POST ON THE TILE SOUTH OF IT
		private const int ArchOpening = 0x246;
		private const int ArchPost = 0x24A;

		// FURNISHINGS ALONG THE TWO BACK WALLS: ITEM ID AND OFFSET FROM THE CENTRE
		private static readonly int[,] Decor = new int[,]
		{
			{ 0xA99, -8, -6 }, { 0xA9A, -8, -5 }, { 0x1709, -8, -3 }, { 0x1709, -8, 2 }, { 0xA99, -8, 4 }, { 0xA9A, -8, 5 },
			{ 0xA97, -6, -8 }, { 0xA98, -5, -8 }, { 0x170A, -3, -8 }, { 0x170A, 3, -8 }, { 0xA97, 5, -8 }, { 0xA98, 6, -8 },
			{ 0xB26, -4, -7 }, { 0xB26, 4, -7 }, { 0x1B09, -6, 6 }, { 0x1B0B, 6, 1 }
		};

		// THE TREASURE ROOM IN DRAWING ORDER, LOWEST FIRST: ITEM ID AND OFFSET FROM THE CENTRE, HEIGHT INCLUDED
		private static readonly int[,] TreasureRoom = new int[,]
		{
			{ 0x244, -18, -5, 0 }, { 0x4CF6, -18, -4, 0 }, { 0x31E, -18, -3, 0 }, { 0x4CF6, -18, -2, 0 }, { 0x31E, -18, -1, 0 }, { 0x21E5, -17, -5, 0 },
			{ 0x500, -17, -4, 0 }, { 0x502, -17, -4, 0 }, { 0x1B59, -17, -4, 0 }, { 0x500, -17, -3, 0 }, { 0x1B5C, -17, -3, 0 }, { 0x536B, -17, -3, 1 },
			{ 0x500, -17, -2, 0 }, { 0x3E4, -17, -2, 0 }, { 0x500, -17, -1, 0 }, { 0x501, -17, -1, 0 }, { 0x501, -17, -1, 0 }, { 0x7BA, -17, -1, 0 },
			{ 0x1223, -17, -1, 5 }, { 0x4CF6, -18, 0, 0 }, { 0x31C, -18, 0, 0 }, { 0x4CF6, -18, 1, 0 }, { 0x21E8, -18, 2, 0 }, { 0x31C, -18, 3, 0 },
			{ 0x242, -18, 4, 0 }, { 0x500, -17, 0, 0 }, { 0x503, -17, 0, 0 }, { 0x7BB, -17, 0, 0 }, { 0x500, -17, 1, 0 }, { 0x1B51, -17, 1, 0 },
			{ 0x500, -17, 2, 0 }, { 0x1B4E, -17, 2, 0 }, { 0x156A, -17, 2, 1 }, { 0x502, -17, 3, 0 }, { 0x501, -17, 3, 0 }, { 0x500, -17, 4, 0 },
			{ 0x4CF7, -17, 4, 0 }, { 0x31A, -16, -5, 0 }, { 0x500, -16, -4, 0 }, { 0x1B5A, -16, -4, 0 }, { 0x500, -16, -3, 0 }, { 0x1B5B, -16, -3, 0 },
			{ 0x500, -16, -2, 0 }, { 0x501, -16, -2, 0 }, { 0x7C8, -16, -2, 0 }, { 0x500, -16, -1, 0 }, { 0x502, -16, -1, 0 }, { 0x503, -16, -1, 0 },
			{ 0x7BC, -16, -1, 0 }, { 0x21E6, -15, -5, 0 }, { 0x500, -15, -4, 0 }, { 0x5011, -15, -4, 1 }, { 0x500, -15, -3, 0 }, { 0x503, -15, -3, 0 },
			{ 0x500, -15, -2, 0 }, { 0x500, -15, -1, 0 }, { 0x21E5, -14, -5, 0 }, { 0x500, -14, -4, 0 }, { 0x5067, -14, -4, 1 }, { 0x500, -14, -3, 0 },
			{ 0x500, -14, -2, 0 }, { 0x501, -14, -2, 0 }, { 0x500, -14, -1, 0 }, { 0x501, -14, -1, 0 }, { 0x502, -14, -1, 0 }, { 0x503, -14, -1, 0 },
			{ 0x21E6, -13, -5, 0 }, { 0x500, -13, -4, 0 }, { 0x5065, -13, -4, 1 }, { 0x500, -13, -3, 0 }, { 0x501, -13, -3, 0 }, { 0x500, -13, -2, 0 },
			{ 0x502, -13, -2, 0 }, { 0x500, -13, -1, 0 }, { 0x501, -13, -1, 0 }, { 0x502, -13, -1, 0 }, { 0x503, -13, -1, 0 }, { 0x21E5, -12, -5, 0 },
			{ 0x500, -12, -4, 0 }, { 0x501, -12, -4, 0 }, { 0x502, -12, -4, 0 }, { 0x5069, -12, -4, 1 }, { 0x1311, -12, -4, 11 }, { 0x500, -12, -3, 0 },
			{ 0x501, -12, -3, 0 }, { 0x501, -12, -3, 0 }, { 0x500, -12, -2, 0 }, { 0x501, -12, -2, 0 }, { 0x503, -12, -2, 0 }, { 0x500, -12, -2, 0 },
			{ 0x500, -12, -1, 0 }, { 0x21E6, -11, -5, 0 }, { 0x500, -11, -4, 0 }, { 0x3B49, -11, -4, 0 }, { 0x500, -11, -3, 0 }, { 0x501, -11, -3, 0 },
			{ 0x503, -11, -3, 0 }, { 0x500, -11, -2, 0 }, { 0x502, -11, -2, 0 }, { 0x500, -11, -1, 0 }, { 0x500, -10, -5, 0 }, { 0x31A, -10, -5, 0 },
			{ 0x500, -10, -4, 0 }, { 0x502, -10, -4, 0 }, { 0x5332, -10, -4, 4 }, { 0x500, -10, -3, 0 }, { 0x500, -10, -2, 0 }, { 0x501, -10, -2, 0 },
			{ 0x500, -10, -1, 0 }, { 0x503, -10, -1, 0 }, { 0x500, -9, -5, 0 }, { 0x242, -9, -5, 0 }, { 0x31A, -9, -5, 0 }, { 0x500, -9, -4, 0 },
			{ 0x242, -9, -4, 0 }, { 0x500, -9, -3, 0 }, { 0x242, -9, -3, 0 }, { 0x500, -9, -2, 0 }, { 0x242, -9, -2, 0 }, { 0x500, -9, -1, 0 },
			{ 0x500, -9, -1, 0 }, { 0x246, -9, -1, 0 }, { 0x500, -16, 0, 0 }, { 0x501, -16, 0, 0 }, { 0x7C7, -16, 0, 0 }, { 0x500, -16, 1, 0 },
			{ 0x501, -16, 1, 0 }, { 0x500, -16, 2, 0 }, { 0x502, -16, 3, 0 }, { 0x503, -16, 3, 0 }, { 0x500, -16, 4, 0 }, { 0x503, -16, 4, 0 },
			{ 0x21E5, -16, 4, 0 }, { 0x500, -15, 0, 0 }, { 0x502, -15, 0, 0 }, { 0x500, -15, 0, 0 }, { 0x500, -15, 1, 0 }, { 0x501, -15, 1, 0 },
			{ 0x500, -15, 2, 0 }, { 0x166A, -15, 2, 0 }, { 0x26BC, -15, 2, 6 }, { 0x502, -15, 3, 0 }, { 0x500, -15, 4, 0 }, { 0x21E6, -15, 4, 0 },
			{ 0x500, -14, 0, 0 }, { 0x501, -14, 0, 0 }, { 0x500, -14, 1, 0 }, { 0x501, -14, 1, 0 }, { 0x501, -14, 1, 0 }, { 0x502, -14, 1, 0 },
			{ 0x500, -14, 2, 0 }, { 0x501, -14, 2, 0 }, { 0x166B, -14, 2, 0 }, { 0x502, -14, 3, 0 }, { 0x500, -14, 3, 0 }, { 0x500, -14, 4, 0 },
			{ 0x502, -14, 4, 0 }, { 0x21E5, -14, 4, 0 }, { 0x500, -13, 0, 0 }, { 0x500, -13, 0, 0 }, { 0x500, -13, 1, 0 }, { 0x501, -13, 1, 0 },
			{ 0x500, -13, 2, 0 }, { 0x166C, -13, 2, 0 }, { 0x4073, -13, 2, 6 }, { 0x502, -13, 3, 0 }, { 0x500, -13, 4, 0 }, { 0x502, -13, 4, 0 },
			{ 0x501, -13, 4, 0 }, { 0x4CF7, -13, 4, 0 }, { 0x500, -12, 0, 0 }, { 0x501, -12, 0, 0 }, { 0x502, -12, 0, 0 }, { 0x503, -12, 0, 0 },
			{ 0x500, -12, 1, 0 }, { 0x501, -12, 1, 0 }, { 0x500, -12, 2, 0 }, { 0x502, -12, 2, 0 }, { 0x502, -12, 3, 0 }, { 0x503, -12, 3, 0 },
			{ 0x500, -12, 4, 0 }, { 0x503, -12, 4, 0 }, { 0x21E6, -12, 4, 0 }, { 0x500, -11, 0, 0 }, { 0x502, -11, 0, 0 }, { 0x500, -11, 1, 0 },
			{ 0x501, -11, 1, 0 }, { 0x500, -11, 2, 0 }, { 0x503, -11, 2, 0 }, { 0x1B0C, -11, 2, 0 }, { 0x502, -11, 3, 0 }, { 0x500, -11, 4, 0 },
			{ 0x502, -11, 4, 0 }, { 0x21E5, -11, 4, 0 }, { 0x500, -10, 0, 0 }, { 0x500, -10, 2, 0 }, { 0x500, -10, 4, 0 }, { 0x21E6, -10, 4, 0 },
			{ 0x500, -9, 0, 0 }, { 0x500, -9, 0, 0 }, { 0x24A, -9, 0, 0 }, { 0x500, -9, 1, 0 }, { 0x242, -9, 1, 0 }, { 0x500, -9, 2, 0 },
			{ 0x242, -9, 2, 0 }, { 0x502, -9, 3, 0 }, { 0x242, -9, 3, 0 }, { 0x500, -9, 4, 0 }, { 0x4CF7, -9, 4, 0 }, { 0x242, -9, 4, 0 }
		};

		// THE RESURRECTION ROOM'S FURNISHINGS, LOWEST FIRST: ITEM ID AND OFFSET FROM THE CENTRE, HEIGHT INCLUDED
		private static readonly int[,] ResDecor = new int[,]
		{
			{ 0xAC3, 12, -3, 0 }, { 0xAF7, 13, -3, 0 }, { 0xAF7, 14, -3, 0 }, { 0xAC5, 15, -3, 0 }, { 0xAF6, 12, -2, 0 }, { 0xABD, 13, -2, 0 },
			{ 0xABD, 14, -2, 0 }, { 0xAF8, 15, -2, 0 }, { 0xAC4, 12, -1, 0 }, { 0xAF9, 13, -1, 0 }, { 0xAF9, 14, -1, 0 }, { 0xAC2, 15, -1, 0 },
			{ 0x5015, 10, -4, 0 }, { 0x5065, 11, -4, 0 }, { 0x5069, 16, -4, 0 }, { 0x5015, 17, -4, 0 }, { 0xA5D, 10, -3, 0 }, { 0xA62, 11, -3, 0 },
			{ 0xA5D, 10, 1, 0 }, { 0xA62, 11, 1, 0 }, { 0xE21, 11, -3, 3 }, { 0x1914, 11, 1, 3 }, { 0xE23, 11, -2, 0 }, { 0x1DC5, 13, 1, 0 },
			{ 0x1DC6, 14, 1, 0 }, { 0x1DC6, 15, 1, 0 }, { 0x1DC4, 16, 1, 0 }, { 0x1008, 13, 1, 6 }, { 0xF0C, 14, 1, 6 }, { 0x185D, 15, 1, 6 },
			{ 0xE4A, 16, 1, 6 }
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
			return new Rectangle3D( new Point3D( CenterX + TreasureWest - 2, CenterY - size, sbyte.MinValue ), new Point3D( CenterX + ResEast + 3, CenterY + size + 1, sbyte.MaxValue ) );
		}

		// THE FALLEN ARRIVE ON THE CARPET BEFORE THE ANKH
		public static Point3D ResLanding { get { return new Point3D( CenterX + ResAnkhX, CenterY + ResNorth + 3, FloorZ ); } }

		public static Point3D DaisTop { get { return new Point3D( CenterX, CenterY + DaisOffsetY, FloorZ + DaisHeight ); } }

		// A FALLEN BOSS'S CHEST LANDS IN THE TREASURE ROOM, THE HALL'S VAULT
		public static void PlaceVaultChest( Map map, Item chest )
		{
			chest.MoveToWorld( new Point3D( CenterX + VaultChestX, CenterY + VaultChestY, VaultFloor.Height + 5 ), map );
		}

		// THE CHEST'S COIN SPIRALS OVER THE VAULT'S OPEN FLOOR, OR AROUND A CHEST OPENED ANYWHERE ELSE, BEFORE FLYING INTO IT
		public static void ShowerCoin( BaseContainer chest, int piles )
		{
			if ( piles <= 0 )
				return;

			Rectangle2D area = VaultArea.Contains( chest.Location )
				? new Rectangle2D( CenterX + VaultFloor.X, CenterY + VaultFloor.Y, VaultFloor.Width, VaultFloor.Height )
				: new Rectangle2D( chest.X - 2, chest.Y - 2, 5, 5 );

			new SpiralGoodiesTimer( chest, area, piles ).Start();
		}

		// THE CHEST AND ANYTHING LEFT LYING LOOSE; THE ROOM'S OWN FIXTURES STAY
		private static bool IsVaultLoot( Item item )
		{
			return item is DungeonBossChest || item.Movable;
		}

		private static Rectangle2D VaultArea
		{
			get { return new Rectangle2D( new Point2D( CenterX + TreasureWest + 1, CenterY + TreasureNorth + 1 ), new Point2D( CenterX - HalfSize - 1, CenterY + TreasureSouth + 1 ) ); }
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
			BuildResRoom( map, cx, cy, z );
			BuildTreasureRoom( map, cx, cy, z );
			BuildDais( map, dx, dy, z );
			BuildPentagram( map, cx, cy, z );

			for ( int i = 0; i < Decor.GetLength( 0 ); i++ )
				Place( map, new Static( Decor[i, 0] ), cx + Decor[i, 1], cy + Decor[i, 2], z, 0 );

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
				// THE TREASURE ROOM BRINGS ITS OWN STRETCH OF THIS WALL
				if ( y < cy + TreasureNorth || y > cy + TreasureSouth )
					Place( map, new Static( WallNorthSouth ), west, y, z, 0 );

				// THE RESURRECTION ROOM'S ARCH
				if ( y != cy + ResArchY && y != cy + ResArchY + 1 )
					Place( map, new Static( WallNorthSouth ), east, y, z, 0 );
			}

			Place( map, new Static( WallNorthwestCorner ), west, north, z, 0 );
			Place( map, new Static( WallEastWest ), east, north, z, 0 );
			Place( map, new Static( WallNorthSouth ), west, south, z, 0 );
			Place( map, new Static( WallSoutheastPost ), east, south, z, 0 );
		}

		// AN INFIRMARY OFF THE EAST WALL, ITS ANKH IN THE MIDDLE OF THE NORTH WALL
		private static void BuildResRoom( Map map, int cx, int cy, int z )
		{
			int west = cx + ResWest, east = cx + ResEast;
			int north = cy + ResNorth, south = cy + ResSouth;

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

			for ( int i = 0; i < ResDecor.GetLength( 0 ); i++ )
				Place( map, new Static( ResDecor[i, 0] ), cx + ResDecor[i, 1], cy + ResDecor[i, 2], z + ResDecor[i, 3], 0 );

			// THE ANKH IS TWO TILES WIDE, THIS ONE AND THE NEXT EAST
			int ankhX = cx + ResAnkhX;
			Place( map, new AnkhNorth(), ankhX, north + 1, z, -1 );
			Place( map, new BrazierTall(), ankhX - 1, north + 1, z, -1 );
			Place( map, new BrazierTall(), ankhX + 2, north + 1, z, -1 );
			Place( map, new BrazierTall(), west + 1, south - 1, z, -1 );
			Place( map, new BrazierTall(), east - 1, south - 1, z, -1 );

			// THE ARCH THROUGH THE HALL'S EAST WALL; ITS FLOOR RUNS UNDER THE WALL ON EITHER SIDE, WHERE THE GAP WOULD SHOW BLACK
			int archY = cy + ResArchY;
			for ( int y = archY - 1; y <= archY + 2; y++ )
				Place( map, new Static( 0x500 + Utility.Random( 4 ) ), west, y, z, 0 );

			Place( map, new Static( ArchOpening ), west, archY, z, 0 );
			Place( map, new Static( ArchPost ), west, archY + 1, z, 0 );
		}

		// A FURNISHED ROOM OFF THE WEST WALL WHERE EACH FALLEN BOSS'S TREASURE IS LAID
		private static void BuildTreasureRoom( Map map, int cx, int cy, int z )
		{
			for ( int i = 0; i < TreasureRoom.GetLength( 0 ); i++ )
				Place( map, new Static( TreasureRoom[i, 0] ), cx + TreasureRoom[i, 1], cy + TreasureRoom[i, 2], z + TreasureRoom[i, 3], 0 );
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
