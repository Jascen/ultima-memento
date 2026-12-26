using System;
using System.Collections.Generic;
using Server.Items;

namespace Server.Timers
{
	// Lays goodies along a spiral into the centre of an area, then sends them all flying into a container
	public class SpiralGoodiesTimer : Timer
	{
		private static readonly TimeSpan StepDelay = TimeSpan.FromMilliseconds(100);
		private static readonly TimeSpan CollectDelay = TimeSpan.FromSeconds(1);

		private readonly Map m_Map;
		private readonly Container m_Target;
		private readonly int m_Piles;
		private readonly List<Point2D> m_Path;
		private readonly List<KeyValuePair<Item, Point3D>> m_Dropped = new List<KeyValuePair<Item, Point3D>>();
		private int m_Step;

		public SpiralGoodiesTimer(Container target, Rectangle2D area, int piles) : base(TimeSpan.Zero, StepDelay)
		{
			m_Target = target;
			m_Map = target.Map;
			m_Piles = piles;
			m_Path = GetInwardSpiral(area);
		}

		private static List<Point2D> GetInwardSpiral(Rectangle2D area)
		{
			List<Point2D> path = new List<Point2D>();
			int left = area.X, top = area.Y;
			int right = area.X + area.Width - 1, bottom = area.Y + area.Height - 1;

			while (left <= right && top <= bottom)
			{
				for (int x = left; x <= right; ++x)
					path.Add(new Point2D(x, top));

				for (int y = top + 1; y <= bottom; ++y)
					path.Add(new Point2D(right, y));

				if (top < bottom)
				{
					for (int x = right - 1; x >= left; --x)
						path.Add(new Point2D(x, bottom));
				}

				if (left < right)
				{
					for (int y = bottom - 1; y > top; --y)
						path.Add(new Point2D(left, y));
				}

				++left;
				++top;
				--right;
				--bottom;
			}

			return path;
		}

		protected override void OnTick()
		{
			if (m_Target.Deleted || m_Map == null || m_Map == Map.Internal || m_Step >= m_Path.Count)
			{
				Stop();
				return;
			}

			Point2D tile = m_Path[m_Step++];

			Point3D location;
			if (GoodiesTimer.TryGetDropLocation(m_Map, tile.X, tile.Y, out location))
			{
				Effects.SendLocationParticles(EffectItem.Create(location, m_Map, EffectItem.DefaultDuration), 0x376A, 9, 32, 5008);

				// Spread the piles evenly over the path; a tile that was blocked is made up for on the next open one
				int due = m_Piles * m_Step / m_Path.Count;
				if (m_Dropped.Count < due)
					Effects.PlaySound(location, m_Map, 0x2E6);

				while (m_Dropped.Count < due)
				{
					Item item = GoodiesTimer.CreateGoodie();
					item.MoveToWorld(location, m_Map);
					m_Dropped.Add(new KeyValuePair<Item, Point3D>(item, location));
				}
			}

			if (m_Step >= m_Path.Count)
			{
				Stop();
				Timer.DelayCall(CollectDelay, Collect);
			}
		}

		private void Collect()
		{
			if (m_Target.Deleted)
				return;

			bool collected = false;
			foreach (KeyValuePair<Item, Point3D> drop in m_Dropped)
			{
				Item item = drop.Key;

				// Leave alone anything a player has already picked up
				if (item.Deleted || item.Parent != null || item.Map != m_Map || item.Location != drop.Value)
					continue;

				Effects.SendMovingEffect(item, m_Target, item.ItemID, 7, 0, false, false, item.Hue > 0 ? item.Hue - 1 : 0, 0);

				if (!m_Target.TryStackItem(item, null))
					m_Target.DropItem(item);

				collected = true;
			}

			if (collected)
				Effects.PlaySound(m_Target.GetWorldLocation(), m_Map, 0x2E6);
		}
	}
}
