using System;
using Server.Items;

namespace Server.Timers
{
	public class GoodiesTimer : Timer
	{
		private readonly Map m_Map;
		private readonly int m_X, m_Y;

		public GoodiesTimer(Map map, int x, int y) : base(TimeSpan.FromSeconds(Utility.RandomDouble() * 5.0))
		{
			m_Map = map;
			m_X = x;
			m_Y = y;
		}

		public static void Create(IEntity m)
		{
			Create(m.Map, m.X, m.Y);
		}

		public static void Create(Map map, int fromX, int fromY, int radius = 12)
		{
			if ( map == null ) return;

			for ( int x = 0 - radius; x <= radius; ++x )
			{
				for ( int y = 0 - radius; y <= radius; ++y )
				{
					double dist = Math.Sqrt(x*x+y*y);
					if ( dist <= radius )
						new GoodiesTimer( map, fromX + x, fromY + y ).Start();
				}
			}
		}

		public static bool TryGetDropLocation(Map map, int x, int y, out Point3D location)
		{
			int z = map.GetAverageZ(x, y);
			bool canFit = map.CanFit(x, y, z, 6, false, false);
			for (int i = -3; !canFit && i <= 3; ++i)
			{
				canFit = map.CanFit(x, y, z + i, 6, false, false);

				if (canFit)
					z += i;
			}

			location = new Point3D(x, y, z);
			return canFit;
		}

		public static Item CreateGoodie()
		{
			int r1 = (int)(Utility.RandomMinMax(80, 160) * (MyServerSettings.GetGoldCutRate() * .01));
			int r2 = (int)(Utility.RandomMinMax(200, 400) * (MyServerSettings.GetGoldCutRate() * .01));
			int r3 = (int)(Utility.RandomMinMax(400, 800) * (MyServerSettings.GetGoldCutRate() * .01));
			int r4 = (int)(Utility.RandomMinMax(800, 1200) * (MyServerSettings.GetGoldCutRate() * .01));
			int r5 = (int)(Utility.RandomMinMax(1200, 1600) * (MyServerSettings.GetGoldCutRate() * .01));

			switch (Utility.Random(21))
			{
				case 0: return new Crystals(r1);
				case 1: return new DDGemstones(r2);
				case 2: return new DDJewels(r2);
				case 3: return new DDGoldNuggets(r3);
				case 4:
				case 5:
				case 6: return new Gold(r3);
				case 7:
				case 8:
				case 9:
				case 10:
				case 11:
				case 12: return new DDSilver(r4);
				case 13:
				case 14:
				case 15:
				case 16:
				case 17:
				case 18:
				case 19:
				case 20:
				default: return new DDCopper(r5);
			}
		}

		protected override void OnTick()
		{
			Point3D location;
			if (!TryGetDropLocation(m_Map, m_X, m_Y, out location))
				return;

			Item g = CreateGoodie();
			g.MoveToWorld(location, m_Map);

			if (0.5 >= Utility.RandomDouble())
			{
				switch (Utility.Random(3))
				{
					case 0: // Fire column
						{
							Effects.SendLocationParticles(EffectItem.Create(g.Location, g.Map, EffectItem.DefaultDuration), 0x3709, 10, 30, 5052);
							Effects.PlaySound(g, g.Map, 0x208);

							break;
						}
					case 1: // Explosion
						{
							Effects.SendLocationParticles(EffectItem.Create(g.Location, g.Map, EffectItem.DefaultDuration), 0x36BD, 20, 10, 5044);
							Effects.PlaySound(g, g.Map, 0x307);

							break;
						}
					case 2: // Ball of fire
						{
							Effects.SendLocationParticles(EffectItem.Create(g.Location, g.Map, EffectItem.DefaultDuration), 0x36FE, 10, 10, 5052);

							break;
						}
				}
			}
		}
	}

}