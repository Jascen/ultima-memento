using System;
using System.Collections.Generic;
using Server;
using Server.Engines.PartySystem;
using Server.Mobiles;
using Server.Network;

namespace Server.Engines.Instancing
{
	// WHO A RUN BELONGS TO. PLAYERS ARE KNOWN BY ACCOUNT, SO AN AVATAR REBORN AS A NEW CHARACTER KEEPS ITS PLACE
	public class DungeonParty
	{
		private readonly HashSet<string> m_Members;
		private readonly HashSet<string> m_Entered;

		// THE BEARER OF THE SIGIL AND THEIR PARTY
		public DungeonParty( Mobile from )
		{
			m_Members = new HashSet<string>();
			m_Entered = new HashSet<string>();

			Join( from );

			Party party = Party.Get( from );
			if ( party != null )
			{
				foreach ( PartyMemberInfo info in party.Members )
					Join( info.Mobile );
			}
		}

		public DungeonParty( GenericReader reader )
		{
			m_Members = ReadPlayers( reader );
			m_Entered = ReadPlayers( reader );
		}

		public void Serialize( GenericWriter writer )
		{
			WritePlayers( writer, m_Members );
			WritePlayers( writer, m_Entered );
		}

		public static bool Has( HashSet<string> players, Mobile m )
		{
			return m.Account != null && players.Contains( m.Account.Username );
		}

		private static void Add( HashSet<string> players, Mobile m )
		{
			if ( m.Account != null )
				players.Add( m.Account.Username );
		}

		public bool Contains( Mobile m )
		{
			return Has( m_Members, m );
		}

		public void Join( Mobile m )
		{
			Add( m_Members, m );
		}

		public void Enter( Mobile m )
		{
			Add( m_Entered, m );
		}

		// EVERYONE WHO WENT IN, MEMBER OR NOT
		public int EnteredCount { get { return m_Entered.Count; } }

		// THE CHARACTERS THESE PLAYERS ARE LOGGED IN WITH, WHEREVER THEY ARE
		public static List<PlayerMobile> GetOnline( HashSet<string> players )
		{
			List<PlayerMobile> online = new List<PlayerMobile>();
			foreach ( NetState ns in NetState.Instances )
			{
				PlayerMobile pm = ns.Mobile as PlayerMobile;
				if ( pm != null && Has( players, pm ) )
					online.Add( pm );
			}

			return online;
		}

		// THE MEMBERS WHO WENT INTO THE DUNGEON; ITS TREASURE IS THEIRS
		public HashSet<string> GetFinishers()
		{
			HashSet<string> finishers = new HashSet<string>( m_Members );
			finishers.IntersectWith( m_Entered );
			return finishers;
		}

		public static void WritePlayers( GenericWriter writer, HashSet<string> players )
		{
			writer.Write( (int) players.Count );
			foreach ( string player in players )
				writer.Write( (string) player );
		}

		public static HashSet<string> ReadPlayers( GenericReader reader )
		{
			HashSet<string> players = new HashSet<string>();
			int count = reader.ReadInt();
			for ( int i = 0; i < count; i++ )
				players.Add( reader.ReadString() );

			return players;
		}
	}
}
