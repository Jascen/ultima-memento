using System;
using System.Collections.Generic;
using Server;
using Server.Mobiles;
using Server.Movement;

namespace Server.Engines.Instancing
{
	public partial class DungeonInstanceType
	{
		// MOVES THE EXTRA MONSTERS OFF EACH OTHER, ONTO TILES THEY COULD HAVE WALKED TO FROM THEIR SPAWNER
		private sealed class SpawnSpreader
		{
			private const int MaxSteps = 8;

			private struct SpreadKey : IEquatable<SpreadKey>
			{
				private readonly Point3D m_Origin;
				private readonly bool m_Swims;
				private readonly bool m_NoWalker;

				public SpreadKey( Point3D origin, BaseCreature bc )
				{
					m_Origin = origin;
					m_Swims = bc.CanSwim;
					m_NoWalker = IsWaterBound( bc );
				}

				public bool Equals( SpreadKey other )
				{
					return m_Origin == other.m_Origin && m_Swims == other.m_Swims && m_NoWalker == other.m_NoWalker;
				}

				public override bool Equals( object obj )
				{
					return obj is SpreadKey && Equals( (SpreadKey)obj );
				}

				public override int GetHashCode()
				{
					return ( m_Origin.X << 16 ) ^ ( m_Origin.Y << 2 ) ^ ( m_Origin.Z << 24 ) ^ ( m_Swims ? 1 : 0 ) ^ ( m_NoWalker ? 2 : 0 );
				}
			}

			// EVERY COPY OF A DUNGEON HAS THE SAME LAYOUT, SO THE TILES AROUND A SPAWNER ARE WORKED OUT ONCE UNTIL THE SERVER RESTARTS
			private static readonly Dictionary<DungeonInstanceDefinition, Dictionary<SpreadKey, Point3D[]>> m_Cache = new Dictionary<DungeonInstanceDefinition, Dictionary<SpreadKey, Point3D[]>>();

			private readonly DungeonInstanceDefinition m_Definition;
			private readonly Map m_Map;
			private readonly Dictionary<SpreadKey, Point3D[]> m_Tiles;
			private readonly Dictionary<int, int> m_Occupied = new Dictionary<int, int>(); // MOBILES ON EACH TILE

			public static void Spread( DungeonInstanceDefinition definition, Map map, List<BaseCreature> extras )
			{
				new SpawnSpreader( definition, map ).Run( extras );
			}

			public SpawnSpreader( DungeonInstanceDefinition definition, Map map )
			{
				m_Definition = definition;
				m_Map = map;

				if ( !m_Cache.TryGetValue( definition, out m_Tiles ) )
					m_Cache[definition] = m_Tiles = new Dictionary<SpreadKey, Point3D[]>();
			}

			private void Run( List<BaseCreature> extras )
			{
				foreach ( Mobile m in World.Mobiles.Values )
				{
					if ( Object.ReferenceEquals( m.Map, m_Map ) )
						Occupy( m.Location, 1 );
				}

				foreach ( BaseCreature bc in extras )
				{
					// ONE THAT SPAWNED FARTHER OUT HAS A WIDE HOME RANGE AND IS SPREAD ALREADY
					if ( !bc.InRange( bc.Home, MaxSteps ) )
						continue;

					Occupy( bc.Location, -1 );

					Point3D p;
					if ( !HasSpace( bc.Location ) && TryFindTile( bc, out p ) )
					{
						bc.MoveToWorld( p, m_Map );
						bc.Home = p;
					}

					Occupy( bc.Location, 1 );
				}
			}

			// AMBUSHERS CANNOT WALK ONLY UNTIL THEY ARE REVEALED, AND SOME DUNGEONS PUT SEA CREATURES ON LAND
			private static bool IsWaterBound( BaseCreature bc )
			{
				return bc.CantWalk && bc.NoWalker;
			}

			private static int TileKey( int x, int y )
			{
				return ( x << 16 ) | ( y & 0xFFFF );
			}

			// POINT3D HASHES X, Y AND Z TOGETHER SO CLOSELY THAT NEIGHBOURING TILES COLLIDE
			private static long PointKey( Point3D p )
			{
				return ( (long)TileKey( p.X, p.Y ) << 8 ) | (byte)( p.Z + 128 );
			}

			private void Occupy( Point3D p, int change )
			{
				int tile = TileKey( p.X, p.Y );
				int count;
				m_Occupied.TryGetValue( tile, out count );
				m_Occupied[tile] = count + change;
			}

			private bool IsFree( int x, int y )
			{
				int count;
				return !m_Occupied.TryGetValue( TileKey( x, y ), out count ) || count <= 0;
			}

			// NOBODY ON THE TILE OR RIGHT NEXT TO IT
			private bool HasSpace( Point3D p )
			{
				for ( int x = p.X - 1; x <= p.X + 1; x++ )
				{
					for ( int y = p.Y - 1; y <= p.Y + 1; y++ )
					{
						if ( !IsFree( x, y ) )
							return false;
					}
				}

				return true;
			}

			// A RANDOM TILE WITH SPACE AROUND IT; FAILING THAT, ANY FREE TILE, BUT ONLY FOR ONE THAT SHARES ITS OWN
			private bool TryFindTile( BaseCreature bc, out Point3D p )
			{
				Point3D[] tiles = GetTiles( bc.Home, bc );

				// THE SPAWNER ITSELF MAY SIT INSIDE A WALL OR ON FURNITURE
				if ( tiles.Length == 0 )
					tiles = GetTiles( bc.Location, bc );

				List<Point3D> spaced = new List<Point3D>();
				List<Point3D> free = new List<Point3D>();

				foreach ( Point3D tile in tiles )
				{
					if ( !IsFree( tile.X, tile.Y ) )
						continue;

					free.Add( tile );

					if ( HasSpace( tile ) )
						spaced.Add( tile );
				}

				List<Point3D> choices = spaced;
				if ( choices.Count == 0 && !IsFree( bc.X, bc.Y ) )
					choices = free;

				p = choices.Count > 0 ? choices[Utility.Random( choices.Count )] : Point3D.Zero;
				return choices.Count > 0;
			}

			private Point3D[] GetTiles( Point3D origin, BaseCreature bc )
			{
				SpreadKey key = new SpreadKey( origin, bc );
				Point3D[] tiles;

				if ( !m_Tiles.TryGetValue( key, out tiles ) )
					m_Tiles[key] = tiles = FindTiles( origin, bc );

				return tiles;
			}

			// EVERY TILE WITHIN REACH ON FOOT, WITH CLOSED DOORS AS WALLS
			private Point3D[] FindTiles( Point3D origin, BaseCreature bc )
			{
				List<Point3D> found = new List<Point3D>();
				HashSet<long> visited = new HashSet<long>();
				List<Point3D> edge = new List<Point3D>();

				visited.Add( PointKey( origin ) );
				edge.Add( origin );

				// THE AUDIT WALKS THROUGH DOORS
				bool cantWalk = bc.CantWalk;
				bool ignoreDoors = MovementImpl.AlwaysIgnoreDoors;
				bc.CantWalk = IsWaterBound( bc );
				MovementImpl.AlwaysIgnoreDoors = false;

				try
				{
					for ( int step = 0; step < MaxSteps && edge.Count > 0; step++ )
					{
						List<Point3D> next = new List<Point3D>();

						foreach ( Point3D from in edge )
						{
							for ( int i = 0; i < 8; i++ )
							{
								int z;
								if ( !Server.Movement.Movement.CheckMovement( bc, m_Map, from, (Direction)i, out z ) )
									continue;

								int x = from.X, y = from.Y;
								Server.Movement.Movement.Offset( (Direction)i, ref x, ref y );
								Point3D to = new Point3D( x, y, z );

								if ( !m_Definition.Contains( to ) || !visited.Add( PointKey( to ) ) )
									continue;

								found.Add( to );
								next.Add( to );
							}
						}

						edge = next;
					}
				}
				finally
				{
					bc.CantWalk = cantWalk;
					MovementImpl.AlwaysIgnoreDoors = ignoreDoors;
				}

				return found.ToArray();
			}
		}
	}
}
