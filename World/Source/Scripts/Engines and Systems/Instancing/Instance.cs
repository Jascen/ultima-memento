using System;
using System.Collections.Generic;
using Server;

namespace Server.Engines.Instancing
{
	public class InstanceItem
	{
		public readonly Item Item;
		public readonly Point3D Loc;

		public InstanceItem( Item item, Point3D loc )
		{
			Item = item;
			Loc = loc;
		}
	}

	public class Instance
	{
		public readonly Serial OwnerSerial;
		public readonly List<Serial> Members = new List<Serial>();
		public readonly List<InstanceItem> Items = new List<InstanceItem>();

		public DateTime LastTouched { get; private set; }
		public int LiveMapIndex { get; private set; }
		public bool Built { get; private set; }
		public bool Purchased { get; private set; }
		public bool Public { get; private set; }
		public Map ReturnMap { get; private set; }
		public Point3D ReturnPoint { get; private set; }
		public object Data;

		public bool IsLive { get { return LiveMapIndex >= 0; } }
		public Map LiveMap { get { return IsLive ? Map.Maps[LiveMapIndex] : null; } }

		public Instance( Serial owner )
		{
			OwnerSerial = owner;
			LastTouched = DateTime.Now;
			LiveMapIndex = -1;
		}

		public Instance( GenericReader reader, int version )
		{
			OwnerSerial = (Serial)reader.ReadInt();
			if ( version == 3 )
				reader.ReadInt();
			LastTouched = reader.ReadDateTime();
			Built = reader.ReadBool();
			if ( version >= 1 )
				Purchased = reader.ReadBool();
			if ( version >= 2 )
				Public = reader.ReadBool();
			LiveMapIndex = reader.ReadInt();

			int members = reader.ReadInt();
			for ( int i = 0; i < members; i++ )
				Members.Add( (Serial)reader.ReadInt() );

			int items = reader.ReadInt();
			for ( int i = 0; i < items; i++ )
			{
				Item item = reader.ReadItem();
				Point3D loc = reader.ReadPoint3D();
				if ( item != null )
					Items.Add( new InstanceItem( item, loc ) );
			}
		}

		public void Serialize( GenericWriter writer )
		{
			writer.Write( (int) OwnerSerial );
			writer.Write( (DateTime) LastTouched );
			writer.Write( (bool) Built );
			writer.Write( (bool) Purchased );
			writer.Write( (bool) Public );
			writer.Write( (int) LiveMapIndex );

			writer.Write( (int) Members.Count );
			for ( int i = 0; i < Members.Count; i++ )
				writer.Write( (int) Members[i] );

			writer.Write( (int) Items.Count );
			for ( int i = 0; i < Items.Count; i++ )
			{
				writer.Write( (Item) Items[i].Item );
				writer.Write( (Point3D) Items[i].Loc );
			}
		}

		public void Touch()
		{
			LastTouched = DateTime.Now;
		}

		public void TouchAt( DateTime time )
		{
			LastTouched = time;
		}

		public void MarkLive( int mapIndex )
		{
			LiveMapIndex = mapIndex;
		}

		public void MarkBuilt()
		{
			Built = true;
		}

		public void MarkUnloaded()
		{
			LiveMapIndex = -1;
		}

		public void MarkPurchased()
		{
			Purchased = true;
		}

		public void SetPublic( bool pub )
		{
			Public = pub;
		}

		public void SetReturn( Map map, Point3D point )
		{
			ReturnMap = map;
			ReturnPoint = point;
		}
	}
}
