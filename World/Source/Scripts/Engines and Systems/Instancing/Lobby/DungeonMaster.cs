using System;
using System.Collections.Generic;
using Server;
using Server.Gumps;
using Server.Items;
using Server.Mobiles;

namespace Server.Engines.Instancing
{
	public class DungeonMaster : BaseCreature
	{
		public static readonly TimeSpan[] TimeLimits = new TimeSpan[]
		{
			/*
			TimeSpan.FromMinutes( 30 ),
			TimeSpan.FromMinutes( 60 ),
			TimeSpan.FromMinutes( 90 ),
			TimeSpan.FromMinutes( 120 ),
			*/
			TimeSpan.Zero
		};

		private const int TalkRange = 4;
		private const int VoiceHue = 0x59;

		public enum Remark { BigKill, Hurry, Praise, BossRises, BossFalls, PlayerDied }

		private static readonly string[][] Remarks = new string[][]
		{
			new string[] { "Ha! That one will not be getting up again.", "Now THAT was worth watching.", "I had coin on that beast. No matter.", "Splendid. Do it again.", "The halls shudder at that one's fall." },
			new string[] { "The sand runs low and the master still sleeps. Move faster.", "You dawdle. The dungeon will not wait for you.", "At this pace you will be buried with the rest of them.", "Less sightseeing, more slaughter!" },
			new string[] { "You carve through them faster than I hoped.", "Impressive. The master will wake to find its house in ruins.", "Keep this pace and you will have time to spare.", "Oh, I like you. Keep going." },
			new string[] { "There it is. Show it what you showed its servants.", "The master is awake. Do not disappoint me.", "Now the real test begins." },
			new string[] { "Well fought! The way back to my hall stands open, and your spoils wait in my vault.", "Magnificent. Come, a portal waits to bring you home to your treasure.", "That is how it is done. Step through the portal; I have laid its hoard in my vault." },
			new string[] { "Back so soon? Kneel at the ankh and try again.", "Death is only a setback here. The ankh will see to you.", "I brought your bones along. You are welcome." }
		};

		private DungeonLobbyPortal m_Portal;
		private DungeonMasterSigil m_Sigil;
		private bool m_Spent;
		private bool m_Opening;
		private DungeonParty m_Party; // WHO OPENED THE LAST WAY; NULL IF IT WAS OPENED BEFORE THIS WAS KEPT
		private HashSet<string> m_VaultOwners; // WHO WON WHAT LIES IN THE VAULT; NULL IF IT IS FREE TO ALL

		public Serial HallKey { get; private set; }
		public Map ReturnMap { get; private set; }
		public Point3D ReturnPoint { get; private set; }

		public Item Portal { get { return m_Portal; } }
		public DungeonMasterSigil Sigil { get { return m_Sigil; } set { m_Sigil = value; } }

		private bool HasSigil { get { return m_Sigil != null && !m_Sigil.Deleted; } }

		// HE STANDS BY HIS SIGIL; WITHOUT THIS THE AI KEEPS TURNING HIM AS IT TRIES TO WANDER
		public override bool DisallowAllMoves { get { return true; } }

		[CommandProperty( AccessLevel.GameMaster )]
		public bool Spent { get { return m_Spent; } set { m_Spent = value; } }

		// THE HALL HE KEEPS, AND WHERE ITS GUESTS CAME FROM
		public void BindHall( Instance hall )
		{
			HallKey = hall.OwnerSerial;
			ReturnMap = hall.ReturnMap;
			ReturnPoint = hall.ReturnPoint;
		}

		public static int ClampTimeIndex( int timeIndex )
		{
			return Math.Max( 0, Math.Min( TimeLimits.Length - 1, timeIndex ) );
		}

		public static string GetTimeLimitLabel( TimeSpan limit )
		{
			return limit > TimeSpan.Zero ? String.Format( "{0} minutes", (int)limit.TotalMinutes ) : "Untimed";
		}

		public static string GetDensityLabel( int density )
		{
			return String.Format( "{0}x", density );
		}

		[Constructable]
		public DungeonMaster() : base( AIType.AI_Vendor, FightMode.None, 10, 1, 0.2, 0.4 )
		{
			Name = NameList.RandomName( "male" );
			Title = "the Dungeon Master";
			Body = 0x190;
			Hue = Utility.RandomSkinColor();
			SpeechHue = 0x22;
			NameHue = 0x22;

			Blessed = true;

			SetStr( 100 );
			SetDex( 100 );
			SetInt( 100 );
			SetHits( 100 );

			HairItemID = 0x203C;
			HairHue = 0x497;
			FacialHairItemID = 0x204C;
			FacialHairHue = 0x497;

			Dress( new Robe( 0x497 ) );
			Dress( new WizardsHat( 0x497 ) );
			Dress( new Sandals( 0x455 ) );
			Dress( new GnarledStaff() );
		}

		public DungeonMaster( Serial serial ) : base( serial )
		{
		}

		private void Dress( Item item )
		{
			item.Movable = false;
			item.LootType = LootType.Blessed;
			AddItem( item );
		}

		public override bool ClickTitle { get { return true; } }
		public override bool ShowFameTitle { get { return false; } }

		public override bool HandlesOnSpeech( Mobile from )
		{
			return from.Player && from.InRange( this, TalkRange );
		}

		public override void OnSpeech( SpeechEventArgs e )
		{
			if ( e.Handled || !e.Mobile.Player || !e.Mobile.InRange( this, TalkRange ) )
				return;

			e.Handled = true;
			Interact( e.Mobile, false );
		}

		public override void OnDoubleClick( Mobile from )
		{
			if ( from.InRange( this, TalkRange ) && InLOS( from ) )
				Interact( from, false );
			else
				from.SendMessage( "He is too far away to hear you." );
		}

		private bool PortalIsOpen { get { return m_Portal != null && !m_Portal.Deleted; } }

		// THE PEDESTAL BESIDE HIM WAITS EMPTY FOR A DEMONIC SIGIL
		public void UseSigil( Mobile from )
		{
			Interact( from, true );
		}

		private void Interact( Mobile from, bool atSigil )
		{
			Direction = GetDirectionTo( from );

			if ( m_Opening )
			{
				SayTo( from, "Patience. The way is opening." );
			}
			else if ( PortalIsOpen )
			{
				DungeonInstanceType.DungeonInstanceDefinition def = DungeonInstanceType.Instance.FindDefinition( m_Portal.DungeonName );
				SayTo( from, String.Format( "The way is open to {0}: {1}, {2} density, {3}. Climb the dais and step through.",
					def != null ? def.Name : m_Portal.DungeonName, m_Portal.Difficulty, GetDensityLabel( m_Portal.SpawnDensity ), GetTimeLimitLabel( m_Portal.TimeLimit ).ToLower() ) );
			}
			else if ( m_Spent && !atSigil )
			{
				SayTo( from, VaultHasSpoils ? SpentVaultLine : SpentLine );
			}
			else if ( atSigil )
			{
				from.SendMessage( "The pedestal is empty. A demonic sigil belongs here." );
			}
			else
			{
				AskForSigil( from );
			}
		}

		public void AskForSigil( Mobile from )
		{
			Direction = GetDirectionTo( from );
			SayTo( from, "Place the sigil upon the pedestal at my side, and I will open the way." );
		}

		private static readonly string[] Greetings = new string[]
		{
			"Ah, a visitor! You carry a sigil? Place it upon the pedestal at my side.",
			"Welcome to my hall. Lay your sigil upon the pedestal beside me when you are ready to be tested.",
			"Another soul through the rift. Place your sigil upon the pedestal at my side, and I will open the way."
		};

		// A WORD FOR EACH ARRIVAL THROUGH THE RIFT, ONCE THEY HAVE HAD A MOMENT TO SEE THE HALL
		public void Greet( Mobile from )
		{
			Timer.DelayCall( TimeSpan.FromSeconds( 1.0 ), delegate
			{
				if ( Deleted || from.Deleted || !Object.ReferenceEquals( from.Map, Map ) )
					return;

				Direction = GetDirectionTo( from );

				if ( m_Opening )
					SayTo( from, "You arrive just in time. The way is opening." );
				else if ( PortalIsOpen )
					SayTo( from, "Your companions have already chosen. Climb the dais and step through." );
				else if ( m_Spent )
					SayTo( from, VaultHasSpoils ? SpentVaultLine : SpentLine );
				else
					SayTo( from, Greetings[Utility.Random( Greetings.Length )] );
			} );
		}

		private const string SpentLine = "Your trial here is done. Lay another sigil upon the pedestal, or take the gate behind you home.";
		private const string SpentVaultLine = "Your trial here is done, and your spoils lie in my vault to the west. Lay another sigil upon the pedestal, or take the gate behind you home.";

		private bool VaultHasSpoils { get { return DungeonLobbyInstanceType.VaultHasLoot( Map ); } }

		// HIS VOICE CARRIES TO EVERYONE IN THE GIVEN MAP, OR TO ONE PLAYER
		public void Speak( Remark remark, Map map )
		{
			string line = RemarkLine( remark );
			foreach ( Mobile m in InstanceType.GetAllConnectedPlayers( map ) )
				m.SendMessage( VoiceHue, line );
		}

		public void Speak( Remark remark, Mobile to )
		{
			to.SendMessage( VoiceHue, RemarkLine( remark ) );
		}

		private string RemarkLine( Remark remark )
		{
			string[] lines = Remarks[(int)remark];
			return String.Format( "{0} whispers, \"{1}\"", Name, lines[Utility.Random( lines.Length )] );
		}

		private bool MayClose( Mobile from )
		{
			return from.AccessLevel > AccessLevel.Player || m_Party == null || m_Party.Contains( from );
		}

		public bool MayLoot( Mobile from )
		{
			return from.AccessLevel > AccessLevel.Player || m_VaultOwners == null || DungeonParty.Has( m_VaultOwners, from );
		}

		// A NEW DUNGEON EMPTIES THE VAULT, SO IT WAITS UNTIL THE WINNERS HAVE TAKEN THEIR SPOILS OR AGREE TO LOSE THEM
		private bool MayClearVault( Mobile from )
		{
			return MayLoot( from ) || m_VaultOwners.Count == 0 || !VaultHasSpoils;
		}

		public void OnPortalUsed( Mobile from )
		{
			if ( m_Party != null )
				m_Party.Enter( from );
		}

		public void OnPartyJoined( Mobile leader, Mobile joined )
		{
			if ( m_Party != null && ( m_Opening || PortalIsOpen ) && m_Party.Contains( leader ) )
				m_Party.Join( joined );
		}

		// THE BOSS HAS FALLEN: ITS TREASURE GOES TO THE PARTY MEMBERS WHO WENT IN, AND NOBODY WHO JOINS LATER
		public void LockVault()
		{
			m_VaultOwners = m_Party != null ? m_Party.GetFinishers() : null;
		}

		public int EnteredCount { get { return m_Party != null ? m_Party.EnteredCount : 0; } }

		// THOSE THE VAULT IS LOCKED FOR WHO ARE ONLINE NOW
		public List<PlayerMobile> GetOnlineVaultOwners()
		{
			return m_VaultOwners != null ? DungeonParty.GetOnline( m_VaultOwners ) : new List<PlayerMobile>();
		}

		// THOSE THE VAULT WOULD BE LOCKED FOR IF THE BOSS FELL NOW WHO ARE ONLINE
		public List<PlayerMobile> GetOnlineFinishers()
		{
			return m_Party != null ? DungeonParty.GetOnline( m_Party.GetFinishers() ) : new List<PlayerMobile>();
		}

		public bool CanOpenFor( Mobile from )
		{
			return !Deleted && HasSigil && !m_Opening && !PortalIsOpen && Object.ReferenceEquals( from.Map, Map ) && from.InRange( this, 12 );
		}

		// A SIGIL LAID ON THE PEDESTAL: HE TAKES IT UP A MOMENT LATER AND HURLS IT AT THE DAIS. FALSE LEAVES THE SIGIL WITH ITS BEARER
		public bool PlaceSigil( Mobile from, DemonicSigil sigil )
		{
			return PlaceSigil( from, sigil, false );
		}

		// VAULTCONFIRMED: THE BEARER HAS ALREADY AGREED TO LOSE WHATEVER IS LEFT IN THE VAULT
		private bool PlaceSigil( Mobile from, DemonicSigil sigil, bool vaultConfirmed )
		{
			Direction = GetDirectionTo( from );

			if ( m_Opening )
			{
				Interact( from, false );
				return false;
			}

			DungeonInstanceType.DungeonInstanceDefinition def = sigil.Definition;
			if ( def == null )
			{
				SayTo( from, "That sigil is dark. Whatever it led to is gone." );
				return false;
			}

			PlayerMobile player = from as PlayerMobile;
			if ( player == null )
				return false;

			if ( !MayClearVault( from ) )
			{
				SayTo( from, "Others won the spoils in my vault and have yet to claim them. I will open no new way until they do." );
				return false;
			}

			if ( PortalIsOpen )
			{
				if ( MayClose( from ) )
					ConfirmAbort( from, sigil );
				else
					SayTo( from, "The way already stands open, and only those who opened it may have me close it." );

				return false;
			}

			if ( !CanOpenFor( from ) )
				return false;

			if ( !vaultConfirmed && VaultHasSpoils )
			{
				ConfirmClearVault( from, sigil );
				return false;
			}

			DungeonLobbyInstanceType.ClearVault( Map );
			m_VaultOwners = null;
			m_Party = new DungeonParty( from );

			Difficulty difficulty = player.Preferences.DungeonDifficulty;
			int density = player.Preferences.DungeonSpawnDensity;
			TimeSpan timeLimit = TimeLimits[player.Preferences.DungeonTimeIndex];
			sigil.Delete();

			// A HALL TAKES ANOTHER SIGIL ONCE ITS LAST DUNGEON IS GONE; THAT DUNGEON WAS CLEANED UP BEFORE IT WAS MARKED SPENT
			m_Spent = false;
			m_Opening = true;
			m_Sigil.SetOrb( true );
			Effects.PlaySound( m_Sigil.OrbLocation, m_Sigil.Map, 0x1F5 );

			Map map = Map;
			Point3D top = DungeonLobbyInstanceType.DaisTop;

			Timer.DelayCall( TimeSpan.FromSeconds( 1.5 ), delegate
			{
				if ( Deleted || !HasSigil )
				{
					m_Opening = false;
					return;
				}

				Say( String.Format( "{0}{1}! So be it. Stand back...", Char.ToUpper( def.Name[0] ), def.Name.Substring( 1 ) ) );
				PlayOpening( map, top, delegate { FinishOpening( map, top, def, difficulty, density, timeLimit ); } );
			} );

			return true;
		}

		// ONLY ONE WAY STANDS OPEN AT A TIME; A NEW SIGIL CLOSES THE OLD ONE, FINISHED OR NOT, ONCE ITS BEARER AGREES
		private void ConfirmAbort( Mobile from, DemonicSigil sigil )
		{
			DungeonLobbyPortal portal = m_Portal;
			DungeonInstanceType.DungeonInstanceDefinition old = DungeonInstanceType.Instance.FindDefinition( portal.DungeonName );
			bool warned = VaultHasSpoils;

			SayTo( from, "The way already stands open. Shall I close it?" );
			from.SendGump( new ConfirmationGump( from, "Close the Open Way?",
				String.Format( "The way to {0} still stands open. Closing it ends that dungeon: anyone still inside is pulled back to this hall, and whatever remains there is lost.{1} Close it and open the way with your new sigil?",
					old != null ? old.Name : portal.DungeonName, warned ? VaultWarning : "" ),
				delegate
				{
					if ( Deleted || sigil.Deleted || !sigil.IsChildOf( from.Backpack ) )
						return;

					// THE QUESTION MAY BE ANSWERED LONG AFTER IT WAS ASKED
					if ( !from.Alive || !Object.ReferenceEquals( from.Map, Map ) || !from.InRange( this, 12 ) )
					{
						from.SendMessage( "You must stand before the Dungeon Master to have him close the way." );
						return;
					}

					// THE BOSS MAY HAVE FALLEN SINCE, LEAVING SPOILS NOBODY WAS WARNED ABOUT
					if ( m_Portal == portal && PortalIsOpen && MayClose( from ) && MayClearVault( from ) && ( warned || !VaultHasSpoils ) )
						AbortPortal();

					PlaceSigil( from, sigil, warned );
				} ) );
		}

		private const string VaultWarning = "<br><br>A new dungeon also empties my vault: the spoils of your last one, and anything else left in it, will be lost.";

		// THE LAST RUN'S SPOILS STILL LIE IN THE VAULT, AND A NEW DUNGEON CLEARS THEM
		private void ConfirmClearVault( Mobile from, DemonicSigil sigil )
		{
			SayTo( from, "Your spoils still lie in my vault. Shall I clear it for the new trial?" );
			from.SendGump( new ConfirmationGump( from, "Empty the Vault?",
				"Your spoils from the last dungeon still lie in my vault to the west." + VaultWarning + "<br><br>Open the way with your new sigil anyway?",
				delegate
				{
					if ( Deleted || sigil.Deleted || !sigil.IsChildOf( from.Backpack ) )
						return;

					PlaceSigil( from, sigil, true );
				} ) );
		}

		// THE DUNGEON IS FREED WHILE ITS PORTAL STILL STANDS, SO THOSE INSIDE ARE SENT BACK TO THIS HALL
		private void AbortPortal()
		{
			DungeonLobbyPortal portal = m_Portal;
			m_Portal = null;

			if ( portal == null || portal.Deleted )
				return;

			DungeonInstanceType.Instance.CleanupInstance( portal.Serial );

			Effects.SendLocationParticles( EffectItem.Create( portal.Location, portal.Map, EffectItem.DefaultDuration ), 0x3728, 8, 20, 0x21, 0, 5042, 0 );
			Effects.PlaySound( portal.Location, portal.Map, 0x1FE );
			portal.Delete();

			Say( "So be it. The old way closes." );
		}

		// THE GRAB, THE THROW AND THE BLASTS ON THE DAIS; FINISH RUNS WHEN THE LAST BLAST HAS SETTLED
		private void PlayOpening( Map map, Point3D top, TimerCallback finish )
		{
			Direction = GetDirectionTo( m_Sigil );
			Timer.DelayCall( TimeSpan.FromSeconds( 0.5 ), delegate { GrabOrb(); } );
			Timer.DelayCall( TimeSpan.FromSeconds( 0.75 ), delegate { Direction = GetDirectionTo( top ); } );
			Timer.DelayCall( TimeSpan.FromSeconds( 1 ), delegate { ThrowOrb( map, top ); } );
			Timer.DelayCall( TimeSpan.FromSeconds( 1.75 ), delegate { Animate( 17, 7, 4, true, true, 0 ); } );
			Timer.DelayCall( TimeSpan.FromSeconds( 2 ), delegate { Explode( map, top, 1 ); } );
			Timer.DelayCall( TimeSpan.FromSeconds( 2.75 ), delegate { Explode( map, top, 2 ); } );
			Timer.DelayCall( TimeSpan.FromSeconds( 3.5 ), finish );
		}

		private void GrabOrb()
		{
			if ( Deleted || !HasSigil )
				return;

			Animate( 33, 5, 1, true, false, 0 );
			m_Sigil.SetOrb( false );
			Effects.SendLocationParticles( EffectItem.Create( m_Sigil.OrbLocation, m_Sigil.Map, EffectItem.DefaultDuration ), 0x376A, 9, 16, 0x21, 0, 5030, 0 );
			PlaySound( 0x1F2 );
		}

		private void ThrowOrb( Map map, Point3D top )
		{
			if ( Deleted )
				return;

			Animate( 11, 7, 1, true, false, 0 );
			FixedParticles( 0x376A, 9, 32, 5030, 0x21, 0, EffectLayer.Waist );

			Effects.SendMovingEffect( this, EffectItem.Create( top, map, EffectItem.DefaultDuration ), DungeonMasterSigil.OrbItemID, 7, 0, false, true, 0, 0 ); // bursts where it lands
			PlaySound( 0x15E );
		}

		private void Explode( Map map, Point3D top, int ring )
		{
			if ( Deleted )
				return;

			for ( int i = 0; i < 4; i++ )
				Effects.SendLocationEffect( new Point3D( top.X + ( i % 2 == 0 ? -ring : ring ), top.Y + ( i < 2 ? -ring : ring ), top.Z ), map, 0x36BD, 20, 10, 0, 0 );

			Effects.PlaySound( top, map, 0x307 );
		}

		private static void OpeningFlash( Map map, Point3D top )
		{
		}

		private void FinishOpening( Map map, Point3D top, DungeonInstanceType.DungeonInstanceDefinition def, Difficulty difficulty, int density, TimeSpan timeLimit )
		{
			m_Opening = false;

			if ( Deleted || m_Spent || PortalIsOpen )
				return;

			m_Portal = new DungeonLobbyPortal( this, def, difficulty, density, timeLimit );
			m_Portal.MoveToWorld( top, map );
			m_Portal.PlayOpening();

			Effects.SendLocationParticles( EffectItem.Create( top, map, EffectItem.DefaultDuration ), 0x375A, 9, 20, 0x21, 0, 5016, 0 );
			Effects.SendLocationParticles( EffectItem.Create( top, map, EffectItem.DefaultDuration ), 0x376A, 9, 32, 0, 0, 5030, 0 );
			Effects.PlaySound( top, map, 0x20E );

			Direction = Direction.South;
			Say( String.Format( "The way is open. {0}{1} awaits you{2}.", Char.ToUpper( def.Name[0] ), def.Name.Substring( 1 ),
				timeLimit > TimeSpan.Zero ? String.Format( ", and you have {0} minutes to defeat its master", (int)timeLimit.TotalMinutes ) : "" ) );
		}

		public void OnPortalSpent( DungeonLobbyPortal portal )
		{
			if ( portal != m_Portal )
				return;

			m_Portal = null;
			m_Spent = true;
			Say( "The way has closed. Bring me another sigil if you hunger for more." );
		}

		public override void Serialize( GenericWriter writer )
		{
			base.Serialize( writer );
			writer.Write( (int) 3 ); // version

			writer.Write( (bool) ( m_Party != null ) );
			if ( m_Party != null )
				m_Party.Serialize( writer );

			writer.Write( (bool) ( m_VaultOwners != null ) );
			if ( m_VaultOwners != null )
				DungeonParty.WritePlayers( writer, m_VaultOwners );

			writer.Write( (Item) m_Sigil );

			writer.Write( (int) HallKey );
			writer.Write( (Map) ReturnMap );
			writer.Write( (Point3D) ReturnPoint );
			writer.Write( (Item) m_Portal );
			writer.Write( (bool) m_Spent );
		}

		public override void Deserialize( GenericReader reader )
		{
			base.Deserialize( reader );
			int version = reader.ReadInt();

			if ( version >= 3 )
			{
				if ( reader.ReadBool() )
					m_Party = new DungeonParty( reader );

				if ( reader.ReadBool() )
					m_VaultOwners = DungeonParty.ReadPlayers( reader );
			}

			m_Sigil = reader.ReadItem() as DungeonMasterSigil;
			HallKey = (Serial)reader.ReadInt();
			ReturnMap = reader.ReadMap();
			ReturnPoint = reader.ReadPoint3D();

			m_Portal = reader.ReadItem() as DungeonLobbyPortal;
			m_Spent = reader.ReadBool();
		}
	}
}
