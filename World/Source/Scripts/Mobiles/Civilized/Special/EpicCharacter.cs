using System;
using System.Collections;
using Server.ContextMenus;
using System.Collections.Generic;
using Server.Misc;
using Server.Network;
using Server;
using Server.Items;
using Server.Gumps;
using Server.Mobiles;
using Server.Commands;
using System.Globalization;

namespace Server.Mobiles
{
	public class EpicCharacter : BasePerson
	{
		public override bool InitialInnocent{ get{ return true; } }
		public static Mobile m_Mobile;
		public static Mobile m_Giver;

		public string MyAlignment;
		public string MyItemText;
		public int MyItemHue;
		public int MyItemPower;
		public Map MyWorld;
		public int MyX;
		public int MyY;

		[CommandProperty(AccessLevel.Owner)]
		public string My_Alignment { get { return MyAlignment; } set { MyAlignment = value; InvalidateProperties(); } }

		[CommandProperty(AccessLevel.Owner)]
		public string My_ItemText { get { return MyItemText; } set { MyItemText = value; InvalidateProperties(); } }

		[CommandProperty(AccessLevel.Owner)]
		public int My_ItemHue { get { return MyItemHue; } set { MyItemHue = value; InvalidateProperties(); } }

		[CommandProperty(AccessLevel.Owner)]
		public int My_ItemPower { get { return MyItemPower; } set { MyItemPower = value; InvalidateProperties(); } }

		[CommandProperty(AccessLevel.Owner)]
		public Map My_World { get { return MyWorld; } set { MyWorld = value; InvalidateProperties(); } }

		[CommandProperty(AccessLevel.Owner)]
		public int My_X { get { return MyX; } set { MyX = value; InvalidateProperties(); } }

		[CommandProperty(AccessLevel.Owner)]
		public int My_Y { get { return MyY; } set { MyY = value; InvalidateProperties(); } }

		[Constructable]
		public EpicCharacter() : base( )
		{
			SpeechHue = Utility.RandomTalkHue();
			NameHue = 0xB0C;
			CantWalk = true;
			Name = "a stranger";
			Body = 400;
			MyItemText = "";
			MyItemHue = 0;
			MyItemPower = 150;
			MyAlignment = "neutral";
			AI = AIType.AI_Citizen;
			FightMode = FightMode.None;

			SetStr( 200 );
			SetDex( 200 );
			SetInt( 200 );

			SetDamage( 15, 20 );
			SetDamageType( ResistanceType.Physical, 100 );

			SetResistance( ResistanceType.Physical, 35, 45 );
			SetResistance( ResistanceType.Fire, 25, 30 );
			SetResistance( ResistanceType.Cold, 25, 30 );
			SetResistance( ResistanceType.Poison, 10, 20 );
			SetResistance( ResistanceType.Energy, 10, 20 );

			SetSkill( SkillName.FistFighting, 100 );
			VirtualArmor = 100;
		}

		public override void GetContextMenuEntries( Mobile from, List<ContextMenuEntry> list )
		{
			base.GetContextMenuEntries( from, list );
			if ( !from.Blessed )
			{
				list.Add( new SpeechGumpEntry( from, this ) );
				list.Add( new GiftGumpEntry( from, this ) );
			}
		}

		public override bool TryTalk( PlayerMobile from )
		{
			if ( from == null )
				return false;

			SpeechGumpEntry entry = new SpeechGumpEntry( from, this );

			if ( !from.CanSee( this ) || !from.InRange( this, entry.Range ) )
				return false;

			entry.OnClick();
			return true;
		}

		public override bool OnBeforeDeath()
		{
			Say("In Vas Mani");
			this.Hits = this.HitsMax;
			this.FixedParticles( 0x376A, 9, 32, 5030, EffectLayer.Waist );
			this.PlaySound( 0x202 );
			return false;
		}

		public override bool IsEnemy( Mobile m )
		{
			return false;
		}

		public override void OnMovement( Mobile m, Point3D oldLocation )
		{
			if ( !m.Frozen && m is PlayerMobile && InRange( m, 6 ) && this.Name == "Lord British" && m.Karma >= 0 && this.CanSee( m ) && this.InLOS( m ) )
			{
				if ( m.Hits < m.HitsMax && m is PlayerMobile )
				{
					OfferHeal( (PlayerMobile) m );
				}
			}
		}

		public virtual void OfferHeal( PlayerMobile m )
		{
			if ( m.CheckYoungHealTime() )
			{
				Say( "You look as though you have some wounds." );
				m.PlaySound( 0x1F2 );
				m.FixedEffect( 0x376A, 9, 32 );
				m.Hits = m.HitsMax;
			}
			else
			{
				Say( "Sorry, but I am tired and cannot heal you now." );
			}
		}

		public static void SetSpecialItemRequirement( Mobile m )
		{
			var player = (PlayerMobile)m;

			string epicName = player.Quests.EpicQuestName;
			int epicNumber = player.Quests.EpicQuestNumber;

			if ( epicName == "NEW" || epicName == "" || epicName == null )
			{
				int choice = Utility.RandomMinMax( 1, 59 );

				string KeepTrack = "_" + epicNumber.ToString() + "_";

				while ( Server.Items.SummonPrison.UsedNumberCheck( KeepTrack, choice ) == true ){ choice = Utility.RandomMinMax( 1, 59 ); }
					player.Quests.EpicQuestName = Server.Items.SummonPrison.GetItemNeeded( choice, 3 );
					player.Quests.EpicQuestNumber = choice;
			}
		}

		public static string GetSpecialItemRequirement( Mobile m )
		{
			return ((PlayerMobile)m).Quests.EpicQuestName;
		}

		public static void ClearSpecialItemRequirement( Mobile m )
		{
			string rare = ((PlayerMobile)m).Quests.EpicQuestName;

			ArrayList targets = new ArrayList();
			foreach ( Item item in World.Items.Values )
			if ( item is SummonItems && item.Name == rare )
			{
				if ( ((SummonItems)item).owner == m )
					targets.Add( item );
			}
			for ( int i = 0; i < targets.Count; ++i )
			{
				Item item = ( Item )targets[ i ];
				item.Delete();
			}
			((PlayerMobile)m).Quests.EpicQuestName = "NEW";
		}

		public static bool HaveSpecialItemRequirement( Mobile m )
		{
			string item = ((PlayerMobile)m).Quests.EpicQuestName;

			bool HasItem = false;

			if ( m != null && m.Backpack != null )
			{
				List<Item> list = new List<Item>();
				(m.Backpack).RecurseItems( list );
				foreach ( Item i in list )
				{
					if ( i is SummonItems && i.Name == item && ((SummonItems)i).Owner == m )
						HasItem = true;
				}
			}

			return HasItem;
		}

		public class SpeechGumpEntry : ContextMenuEntry
		{
			public SpeechGumpEntry( Mobile from, Mobile giver ) : base( 6146, 3 )
			{
				m_Mobile = from;
				m_Giver = giver;
			}

			public override void OnClick()
			{
			    if( !( m_Mobile is PlayerMobile ) )
				return;
				
				bool PassTest = false;

				SetSpecialItemRequirement( m_Mobile );

				if ( ((EpicCharacter)m_Giver).MyAlignment == "good" ){ if ( m_Mobile.Fame >= 4000 && m_Mobile.Karma >= 4000 ){ PassTest = true; } }
				else if ( ((EpicCharacter)m_Giver).MyAlignment == "evil" ){ if ( m_Mobile.Fame >= 4000 && m_Mobile.Karma <= -4000 ){ PassTest = true; } }
				else if ( ((EpicCharacter)m_Giver).MyAlignment == "neutral" ){ if ( m_Mobile.Fame >= 7000 ){ PassTest = true; } }

				PlayerMobile mobile = (PlayerMobile) m_Mobile;

				if ( ! mobile.HasGump( typeof( EpicGump ) ) )
				{
					mobile.SendGump( new EpicGump( m_Giver, m_Mobile, PassTest, ((EpicCharacter)m_Giver).MyAlignment ) );
				}
            }
        }

		public class GiftGumpEntry : ContextMenuEntry
		{
			private readonly Mobile m_From;
			private readonly EpicCharacter m_Epic;

			public GiftGumpEntry( Mobile from, EpicCharacter giver ) : base( 6163, 3 )
			{
				m_From = from;
				m_Epic = giver;
			}

			public override void OnClick()
			{
				PlayerMobile player = m_From as PlayerMobile;
				if ( player == null )
					return;

				SetSpecialItemRequirement( player );

				if ( !m_Epic.CheckTributeRequirements( player ) )
					return;

				EpicCharacter epic = m_Epic;
				string message = epic.Name + " will construct a relic of your choosing in exchange for 5,000 gold, " + epic.GetTributeDeedCost() + ", and your symbol of " + epic.GetTributeMerit() + " (" + GetSpecialItemRequirement( player ) + "). Do you wish to proceed?";

				player.SendGump( new ConfirmationGump( player, "Tribute Gift", message, () => epic.PayTribute( player ) ) );
			}
		}

		public override void OnAfterSpawn()
		{
			if ( this.X == 798 && this.Y == 1095 && this.Map == Map.SerpentIsland )
			{
				this.Body = Utility.RandomList(427,191); 
				this.Hue = 0;
				this.Name = "Lord Draxinusom";
				this.Title = "the Gargoyle King";
				this.MyAlignment = "neutral";
				this.Direction = Direction.East;
				this.MyItemText = "of the Gargoyles";
				this.MyItemHue = 0x846;
				this.MyWorld = this.Map;
				this.MyX = 882;
				this.MyY = 1134;
			}
			else if ( this.X == 2425 && this.Y == 627 && this.Map == Map.SerpentIsland )
			{
				this.Body = 21;
				this.Hue = 0x83F;
				this.Name = "the Great Earth Serpent";
				this.MyAlignment = "neutral";
				this.Direction = Direction.East;
				this.MyItemText = "of Balance";
				this.MyItemHue = 0x978;
				this.MyWorld = this.Map;
				this.MyX = 1453;
				this.MyY = 835;
			}
			else if ( this.X == 126 && this.Y == 2942 && this.Map == Map.SavagedEmpire )
			{
				this.Body = 24;
				this.Hue = 0x83B;
				this.Name = "Morphius";
				this.Title = "the Vile Lich";
				this.MyAlignment = "evil";
				this.Direction = Direction.South;
				this.MyItemText = "of the Necrotic";
				this.MyItemHue = 0xB9A;
				this.MyWorld = this.Map;
				this.MyX = 223;
				this.MyY = 1361;
			}
			else if ( this.X == 63 && this.Y == 2893 && this.Map == Map.SavagedEmpire )
			{
				this.Body = 400; 
				this.Hue = 0x83EA;
				this.FacialHairItemID = 0x204D;
				this.HairItemID = 0;
				this.FacialHairHue = 0x497;
				this.HairHue = 0x497;

				AddItem( new Boots() );
				Item cloth1 = new Robe();
					cloth1.Hue = 0x497;
					this.AddItem( cloth1 );

				this.Name = "Mondain";
				this.Title = "the Wizard";
				this.MyAlignment = "evil";
				this.Direction = Direction.South;
				this.MyItemText = "of Mondain";
				this.MyItemHue = 0x497;
				this.MyWorld = this.Map;
				this.MyX = 1128;
				this.MyY = 22;
			}
			else if ( this.X == 6067 && this.Y == 344 && this.Map == Map.Lodor )
			{
				this.Body = 400; 
				this.Hue = 0x83EA;
				this.FacialHairItemID = 0x2041;
				this.HairItemID = 0x203C;
				this.FacialHairHue = 0x497;
				this.HairHue = 0x497;

				AddItem( new Boots() );
				Item cloth1 = new Robe();
					cloth1.Hue = 0x845;
					this.AddItem( cloth1 );

				Item cloth2 = new WizardsHat();
					cloth2.Hue = 0x845;
					this.AddItem( cloth2 );

				this.Name = "Tyball";
				this.Title = "the Demonologist";
				this.MyAlignment = "evil";
				this.Direction = Direction.South;
				this.MyItemText = "of Demonic Souls";
				this.MyItemHue = 0x54D;
				this.MyWorld = this.Map;
				this.MyX = 1637;
				this.MyY = 2804;
			}
			else if ( this.X == 5415 && this.Y == 1160 && this.Map == Map.Lodor )
			{
				this.Body = 9; 
				this.Hue = 0x845;
				this.Name = "Arcadion";
				this.Title = "the Daemon";
				this.MyAlignment = "evil";
				this.Direction = Direction.South;
				this.MyItemText = "of Purgatory";
				this.MyItemHue = 0x550;
				this.MyWorld = this.Map;
				this.MyX = 3196;
				this.MyY = 3318;
			}
			else if ( this.X == 2142 && this.Y == 2754 && this.Map == Map.Lodor )
			{
				this.Body = 400; 
				this.Hue = 0x83EA;
				this.FacialHairItemID = 0;
				this.HairItemID = 0x203C;
				this.FacialHairHue = 0x8A5;
				this.HairHue = 0x8A5;

				AddItem( new Boots() );
				Item cloth1 = new FancyShirt();
					cloth1.Hue = Utility.RandomBlueHue();
					this.AddItem( cloth1 );

				Item cloth2 = new LongPants();
					cloth2.Hue = Utility.RandomNeutralHue();
					this.AddItem( cloth2 );

				this.Name = "Samhayne";
				this.Title = "the Master Sailor";
				this.MyAlignment = "good";
				this.Direction = Direction.East;
				this.MyItemText = "of Poseidon";
				this.MyItemHue = 0x542;
				this.MyWorld = this.Map;
				this.MyX = this.X;
				this.MyY = this.Y;
			}
			else if ( this.X == 5035 && this.Y == 3830 && this.Map == Map.Sosaria )
			{
				this.Body = 400; 
				this.Hue = 0x83EA;
				this.FacialHairItemID = 0x2041;
				this.HairItemID = 0x203B;
				this.FacialHairHue = 0x908;
				this.HairHue = 0x908;

				AddItem( new Boots() );
				Item cloth1 = new FancyShirt();
					cloth1.Hue = Utility.RandomYellowHue();
					this.AddItem( cloth1 );

				Item cloth2 = new LongPants();
					cloth2.Hue = Utility.RandomNeutralHue();
					this.AddItem( cloth2 );

				Item cloth3 = new TricorneHat();
					cloth3.Hue = Utility.RandomNeutralHue();
					this.AddItem( cloth3 );

				this.Name = "Seggallion";
				this.Title = "the Pirate Lord";
				this.MyAlignment = "evil";
				this.Direction = Direction.East;
				this.MyItemText = "of the Buccaneer";
				this.MyItemHue = 0x549;
				this.MyWorld = this.Map;
				this.MyX = 1878;
				this.MyY = 2215;
			}
			else if ( this.X == 4755 && this.Y == 3978 && this.Map == Map.Sosaria )
			{
				this.Body = 401; 
				this.Hue = 0x83EA;
				this.FacialHairItemID = 0;
				this.HairItemID = 0x203C;
				this.FacialHairHue = 0x497;
				this.HairHue = 0x497;

				AddItem( new Boots() );
				Item cloth1 = new FancyDress();
					cloth1.Hue = 0x497;
					this.AddItem( cloth1 );

				this.Name = "Minax";
				this.Title = "the Enchantress";
				this.MyAlignment = "evil";
				this.Direction = Direction.East;
				this.MyItemText = "of Minax";
				this.MyItemHue = 0x497;
				this.MyWorld = this.Map;
				this.MyX = 3832;
				this.MyY = 1494;
			}
			else if ( this.X == 3011 && this.Y == 951 && this.Map == Map.Sosaria )
			{
				this.Body = 400; 
				this.Hue = 0x83EA;
				this.FacialHairItemID = 0x204B;
				this.HairItemID = 0x203C;
				this.FacialHairHue = 0x370;
				this.HairHue = 0x370;

				AddItem( new Boots() );
				Item cloth1 = new Robe();
					cloth1.Hue = 0x907;
					this.AddItem( cloth1 );

				Item cloth2 = new WizardsHat();
					cloth2.Hue = 0x907;
					this.AddItem( cloth2 );

				this.Name = "Nystal";
				this.Title = "the Royal Wizard";
				this.MyAlignment = "good";
				this.Direction = Direction.East;
				this.MyItemText = "of Wizardry";
				this.MyItemHue = 0x48B;
				this.MyWorld = this.Map;
				this.MyX = this.X;
				this.MyY = this.Y;
			}
			else if ( this.X == 2990 && this.Y == 902 && this.Map == Map.Sosaria )
			{
				this.Body = 400; 
				this.Hue = 0x83EA;
				this.FacialHairItemID = 0x204B;
				this.HairItemID = 0x203C;
				this.FacialHairHue = 0x906;
				this.HairHue = 0x906;

				AddItem( new Boots() );

				Item cloth1 = new Robe();
					cloth1.Hue = 0xA47;
					this.AddItem( cloth1 );

				Item cloth2 = new JewelryCirclet();
					cloth2.Name = "royal crown";
					cloth2.Hue = 0x8A5;
					this.AddItem( cloth2 );

				Item cloth3 = new FancyShirt();
					cloth3.Hue = 0xA20;
					this.AddItem( cloth3 );

				this.Name = "Lord British";
				this.Title = "the King of Britain";
				this.MyAlignment = "good";
				this.Direction = Direction.South;
				this.MyItemText = "of Sosaria";
				this.MyItemHue = 0x430;
				this.MyWorld = this.Map;
				this.MyX = this.X;
				this.MyY = this.Y;
			}
			else if ( this.X == 6732 && this.Y == 1663 && this.Map == Map.Sosaria )
			{
				this.Body = 400; 

				AddItem( new Server.Items.Boots() );
				AddItem( new LordBlackthorneSuit()); 

				this.Name = "Lord Blackthorne";
				this.Title = "the Ruler of Kuldar";
				this.MyAlignment = "evil";
				this.Direction = Direction.East;
				this.MyItemText = "of Blackthorne";
				this.MyItemHue = 0x966;
				this.MyWorld = this.Map;
				this.MyX = this.X;
				this.MyY = this.Y;
			}
			else if ( this.X == 3025 && this.Y == 962 && this.Map == Map.Sosaria )
			{
				this.Body = 400; 
				this.Hue = 0x83EA;
				this.FacialHairItemID = 0x2041;
				this.HairItemID = 0;
				this.FacialHairHue = 0x45C;
				this.HairHue = 0x45C;

				AddItem( new Boots() );

				Item cloth1 = new Cloak();
					cloth1.Hue = Utility.RandomBlueHue();
					this.AddItem( cloth1 );

				Item cloth2 = new ChainChest();
					cloth2.Hue = 0x430;
					this.AddItem( cloth2 );

				Item cloth3 = new RingmailArms();
					cloth3.Hue = 0x430;
					this.AddItem( cloth3 );

				Item cloth4 = new ChainLegs();
					cloth4.Hue = 0x430;
					this.AddItem( cloth4 );

				Item cloth5 = new RingmailGloves();
					cloth5.Hue = 0x430;
					this.AddItem( cloth5 );

				Item cloth6 = new ChainCoif();
					cloth6.Hue = 0x430;
					this.AddItem( cloth6 );

				Item cloth7 = new OrderShield();
					cloth7.Hue = 0x430;
					this.AddItem( cloth7 );

				this.AddItem( new Longsword() );

				this.Name = "Geoffrey";
				this.Title = "the Knight";
				this.MyAlignment = "good";
				this.Direction = Direction.West;
				this.MyItemText = "of the Warrior";
				this.MyItemHue = 0;
				this.MyWorld = this.Map;
				this.MyX = this.X;
				this.MyY = this.Y;
			}
			else if ( this.X == 5615 && this.Y == 2888 && this.Map == Map.Sosaria )
			{
				this.Body = 400; 
				this.Hue = 0x83EA;
				this.FacialHairItemID = 0x2041;
				this.HairItemID = 0;
				this.FacialHairHue = 0x455;
				this.HairHue = 0x455;

				int ronin = 0x972;

				SamuraiTabi cloth1 = new SamuraiTabi( );
					cloth1.Hue = ronin;
					this.AddItem( cloth1 );

				LeatherHiroSode cloth2 = new LeatherHiroSode( );
					cloth2.Hue = ronin;
					this.AddItem( cloth2 );

				LeatherDo cloth3 = new LeatherDo( );
					cloth3.Hue = ronin;
					this.AddItem( cloth3 );

				Item glove = new LeatherGloves();
					glove.Hue = ronin;
					this.AddItem( glove );

				switch ( Utility.Random( 4 ) )
				{
					case 0: LightPlateJingasa cloth4 = new LightPlateJingasa( );	cloth4.Hue = ronin;	this.AddItem( cloth4 ); break;
					case 1: ChainHatsuburi cloth5 = new ChainHatsuburi( );	cloth5.Hue = ronin;	this.AddItem( cloth5 ); break;
					case 2: DecorativePlateKabuto cloth6 = new DecorativePlateKabuto( );	cloth6.Hue = ronin;	this.AddItem( cloth6 ); break;
					case 3: LeatherJingasa cloth7 = new LeatherJingasa( );	cloth7.Hue = ronin;	this.AddItem( cloth7 ); break;
				}

				switch ( Utility.Random( 3 ) )
				{
					case 0: StuddedHaidate cloth8 = new StuddedHaidate( );	cloth8.Hue = ronin;	this.AddItem( cloth8 ); break;
					case 1: LeatherSuneate cloth9 = new LeatherSuneate( );	cloth9.Hue = ronin;	this.AddItem( cloth9 ); break;
					case 2: PlateSuneate cloth0 = new PlateSuneate( );	cloth0.Hue = ronin;	this.AddItem( cloth0 ); break;
				}

				this.Name = "Shimazu";
				this.Title = "the Shogun Samurai";
				this.MyAlignment = "neutral";
				this.Direction = Direction.East;
				this.MyItemText = "of the Shogun";
				this.MyItemHue = 0;
				this.MyWorld = this.Map;
				this.MyX = 1328;
				this.MyY = 3589;
			}
			else if ( this.X == 313 && this.Y == 1040 && this.Map == Map.IslesDread )
			{
				this.Body = 0x190;
            	this.Hue = Utility.RandomSkinColor();

				this.FacialHairItemID = 0x204C; // BEARD
				this.HairItemID = 0x203C; // LONG HAIR
				this.FacialHairHue = 0x455;
				this.HairHue = 0x455;

				AddItem( new StuddedChest() );
				AddItem( new StuddedLegs() );
				AddItem( new Boots() );
				Item cloth2 = new JewelryCirclet();
					cloth2.Name = "circlet";
					cloth2.Hue = 0;
					this.AddItem( cloth2 );
				AddItem( new Cloak( Utility.RandomYellowHue() ) );
				AddItem( new StuddedGloves() );

				this.Name = "Gorn";
            	this.Title = "the King of Cimmeran";
				this.MyAlignment = "neutral";
				this.Direction = Direction.East;
				this.MyItemText = "of the Barbarian";
				this.MyItemHue = 0x972;
				this.MyWorld = this.Map;
				this.MyX = this.X;
				this.MyY = this.Y;
			}
			else if ( this.X == 2462 && this.Y == 865 && this.Map == Map.Sosaria )
			{
				this.Body = 401; 
				this.Hue = 0x83EA;
				this.FacialHairItemID = 0;
				this.HairItemID = 0x203C;
				this.FacialHairHue = 0x8A5;
				this.HairHue = 0x8A5;

				AddItem( new Boots() );
				Item cloth1 = new Robe();
					cloth1.Hue = 0x907;
					this.AddItem( cloth1 );

				this.Name = "Jaana";
				this.Title = "the Herb Healer";
				this.MyAlignment = "good";
				this.Direction = Direction.South;
				this.MyItemText = "of the Cleric";
				this.MyItemHue = 0x47E;
				this.MyWorld = this.Map;
				this.MyX = this.X;
				this.MyY = this.Y;
			}
			else if ( this.X == 1395 && this.Y == 3778 && this.Map == Map.Sosaria )
			{
				this.Name = "Dupre";
				this.MyAlignment = "good";
				this.Direction = Direction.South;
				this.Body = 400;

				AddItem( new Server.Items.Boots() );
				AddItem( new DupreSuit());

				this.Title = "the Paladin";
				this.MyItemText = "of the Paladin";
				this.MyItemHue = 0x430;
				this.MyWorld = this.Map;
				this.MyX = this.X;
				this.MyY = this.Y;
			}
			else if ( this.X == 2119 && this.Y == 247 && this.Map == Map.Sosaria )
			{
				this.Name = "Gwenno";
				this.MyAlignment = "good";
				this.Direction = Direction.South;

				this.Body = 401; 
				this.Hue = Utility.RandomSkinColor();
				this.HairItemID = 0x203C;
				this.HairHue = 0x45C;

				AddItem( new Boots() );
				Item cloth1 = new FancyDress();
					cloth1.Hue = 0x96F;
					this.AddItem( cloth1 );

				this.Title = "the Bard";
				this.MyItemText = "of the Minstrel";
				this.MyItemHue = 0;
				this.MyWorld = this.Map;
				this.MyX = this.X;
				this.MyY = this.Y;
			}
			else if ( this.X == 937 && this.Y == 2081 && this.Map == Map.Sosaria )
			{
				this.Name = "Iolo";
				this.MyAlignment = "good";
				this.Direction = Direction.South;

				this.Body = 0x190;
            	this.Hue = Utility.RandomSkinColor();

				this.FacialHairItemID = 0x204C;
				this.HairItemID = 0x2048;
				this.FacialHairHue = 0x430;
				this.HairHue = 0x430;

				AddItem( new FancyShirt( Utility.RandomYellowHue() ) );
				AddItem( new LongPants( Utility.RandomYellowHue() ) );
				AddItem( new Boots() );
				AddItem( new Crossbow() );
				AddItem( new Cloak( Utility.RandomYellowHue() ) );
				AddItem( new LeatherGloves() );

            	this.Title = "the Bowman";
				this.MyItemText = "of the Archer";
				this.MyItemHue = 0;
				this.MyWorld = this.Map;
				this.MyX = this.X;
				this.MyY = this.Y;
			}
			else if ( this.X == 3263 && this.Y == 2582 && this.Map == Map.Sosaria )
			{
				this.Name = "Shamino";
				this.MyAlignment = "good";
				this.Direction = Direction.East;

				this.Body = 0x190;
            	this.Hue = Utility.RandomSkinColor();

				this.FacialHairItemID = 0x2041;
				this.HairItemID = 0x203B;
				this.FacialHairHue = 0x8A5;
				this.HairHue = 0x8A5;

				AddItem( new FancyShirt( Utility.RandomYellowHue() ) );
				AddItem( new LongPants( Utility.RandomYellowHue() ) );
				AddItem( new Boots() );
				AddItem( new Hatchet() );
				AddItem( new Cloak( Utility.RandomRedHue() ) );
				AddItem( new LeatherGloves() );

            	this.Title = "the Woodsman";
				this.MyItemText = "of the Woodlands";
				this.MyItemHue = 0x840;
				this.MyWorld = this.Map;
				this.MyX = this.X;
				this.MyY = this.Y;
			}
			else if ( this.X == 3441 && this.Y == 3190 && this.Map == Map.Sosaria )
			{
				this.Name = "Stefano";
				this.MyAlignment = "neutral";
				this.Direction = Direction.West;

				this.Body = 0x190;
            	this.Hue = Utility.RandomSkinColor();

				this.FacialHairItemID = 0;
				this.HairItemID = 0x203C;
				this.FacialHairHue = 0x840;
				this.HairHue = 0x840;

				AddItem( new FancyShirt( Utility.RandomBlueHue() ) );
				AddItem( new LongPants( Utility.RandomBlueHue() ) );
				AddItem( new Boots() );
				AddItem( new Cloak( Utility.RandomBlueHue() ) );
				AddItem( new LeatherGloves() );

            	this.Title = "the Sneak";
				this.MyItemText = "of the Thief";
				this.MyItemHue = 0x83A;
				this.MyWorld = this.Map;
				this.MyX = 3317;
				this.MyY = 2064;
			}
			else if ( this.X == 1604 && this.Y == 1604 && this.Map == Map.Sosaria )
			{
				this.Body = 401; 
				this.Hue = 0x83EA;
				this.FacialHairItemID = 0;
				this.HairItemID = 0x2049;
				this.FacialHairHue = 0x5E3;
				this.HairHue = 0x5E3;

				AddItem( new Sandals() );
				Item cloth1 = new Skirt();
					cloth1.Hue = 0x907;
					this.AddItem( cloth1 );
				Item cloth2 = new FancyShirt();
					cloth2.Hue = 0x907;
					this.AddItem( cloth2 );

				this.Name = "Katrina";
				this.Title = "the Shepherd";
				this.MyAlignment = "good";
				this.Direction = Direction.East;
				this.MyItemText = "of the Beastmaster";
				this.MyItemHue = 0x840;
				this.MyWorld = this.Map;
				this.MyX = this.X;
				this.MyY = this.Y;
			}
			else if ( this.X == 4993 && this.Y == 3997 && this.Map == Map.Sosaria )
			{
				this.Body = 485; 
				this.Hue = 1461;
				this.Name = "the Guardian";
				this.MyAlignment = "evil";
				this.Direction = Direction.East;
				this.MyItemText = "of Pagan";
				this.MyItemHue = 1461;
				this.MyWorld = this.Map;
				this.MyX = 877;
				this.MyY = 2654;
			}
			else if ( this.X == 5033 && this.Y == 3750 && this.Map == Map.Sosaria )
			{
				this.Body = 400; 
				this.Hue = 0x83EA;
				this.FacialHairItemID = 0x204C;
				this.HairItemID = 0x203C;
				this.FacialHairHue = 0x370;
				this.HairHue = 0x370;

				AddItem( new Boots() );
				Item cloth1 = new Robe();
					cloth1.Hue = Utility.RandomBlueHue();
					this.AddItem( cloth1 );

				Item cloth2 = new WizardsHat();
					cloth2.Hue = Utility.RandomBlueHue();
					this.AddItem( cloth2 );

				this.Name = "Garamon";
				this.Title = "the Wizard";
				this.MyAlignment = "good";
				this.Direction = Direction.South;
				this.MyItemText = "of the Alchemist";
				this.MyItemHue = 0x6DF;
				this.MyWorld = this.Map;
				this.MyX = 6003;
				this.MyY = 3679;
			}
			else if ( this.X == 2648 && this.Y == 3306 && this.Map == Map.Sosaria )
			{
				this.Body = 401; 
				this.Hue = 0x83EA;
				this.FacialHairItemID = 0;
				this.HairItemID = 0x203D;
				this.FacialHairHue = 0x497;
				this.HairHue = 0x497;

				AddItem( new Boots() );

				Item cloth1 = new Cloak();
					cloth1.Hue = 0x497;
					this.AddItem( cloth1 );

				Item cloth2 = new ChainChest();
					cloth2.Hue = 0x963;
					this.AddItem( cloth2 );

				Item cloth3 = new RingmailArms();
					cloth3.Hue = 0x963;
					this.AddItem( cloth3 );

				Item cloth4 = new ChainLegs();
					cloth4.Hue = 0x963;
					this.AddItem( cloth4 );

				Item cloth5 = new RingmailGloves();
					cloth5.Hue = 0x963;
					this.AddItem( cloth5 );

				Item cloth6 = new NorseHelm();
					cloth6.Hue = 0x963;
					this.AddItem( cloth6 );

				Item cloth7 = new ChaosShield();
					cloth7.Hue = 0x497;
					this.AddItem( cloth7 );

				this.Name = "Mors Gotha";
				this.Title = "the Death Knight";
				this.MyAlignment = "evil";
				this.Direction = Direction.South;
				this.MyItemText = "of Death";
				this.MyItemHue = 0x963;
				this.MyWorld = this.Map;
				this.MyX = 3370;
				this.MyY = 1552;
			}
			else if ( this.X == 4136 && this.Y == 3424 && this.Map == Map.Sosaria )
			{
				this.Body = 24;
				this.Hue = 0x83B;
				this.Name = "Lethe";
				this.Title = "the Dreaded Lich";
				this.MyAlignment = "evil";
				this.Direction = Direction.South;
				this.MyItemText = "of the Undertaker";
				this.MyItemHue = 0x837;
				this.MyWorld = this.Map;
				this.MyX = 1528;
				this.MyY = 3599;
			}
		}

		public EpicCharacter( Serial serial ) : base( serial )
		{
		}

		public override void Serialize( GenericWriter writer )
		{
			base.Serialize( writer );
			writer.Write( (int) 0 ); // version
            writer.Write( MyAlignment );
		    writer.Write( MyItemText );
		    writer.Write( MyItemHue );
		    writer.Write( MyItemPower );
		    writer.Write( MyWorld );
		    writer.Write( MyX );
		    writer.Write( MyY );
		}

		public override void Deserialize( GenericReader reader )
		{
			base.Deserialize( reader );
			int version = reader.ReadInt();
            MyAlignment = reader.ReadString();
			MyItemText = reader.ReadString();
			MyItemHue = reader.ReadInt();
		    MyItemPower = reader.ReadInt();
			MyWorld = reader.ReadMap();
			MyX = reader.ReadInt();
			MyY = reader.ReadInt();
		}

		public string GetTributeMerit()
		{
			if ( MyAlignment == "good" ){ return "valor"; }
			if ( MyAlignment == "evil" ){ return "tenacity"; }
			return "bravery";
		}

		public string GetTributeDeedCost()
		{
			if ( MyAlignment == "neutral" ){ return "7,000 fame"; }
			return "4,000 fame and karma";
		}

		private bool HasTributeDeeds( Mobile m )
		{
			if ( MyAlignment == "good" ){ return m.Fame >= 4000 && m.Karma >= 4000; }
			if ( MyAlignment == "evil" ){ return m.Fame >= 4000 && m.Karma <= -4000; }
			if ( MyAlignment == "neutral" ){ return m.Fame >= 7000; }
			return false;
		}

		public bool CheckTributeRequirements( Mobile m )
		{
			if ( m.TotalGold < 5000 )
			{
				m.SendMessage( Name + " needs at least 5,000 gold to construct the item for you." );
				return false;
			}

			if ( !HaveSpecialItemRequirement( m ) )
			{
				m.SendMessage( Name + " will need the a symbol of your " + GetTributeMerit() + " (" + GetSpecialItemRequirement( m ) + ")." );
				return false;
			}

			if ( !HasTributeDeeds( m ) )
			{
				m.SendMessage( "Your deeds do not grant you a gift of tribute." );
				return false;
			}

			return true;
		}

		public void PayTribute( Mobile m )
		{
			// Re-check: the player may have spent gold, lost fame or dropped the symbol while the confirmation was open
			if ( Deleted || !CheckTributeRequirements( m ) )
				return;

			if ( !m.Backpack.ConsumeTotal( typeof( Gold ), 5000 ) )
			{
				m.SendMessage( Name + " needs at least 5,000 gold to construct the item for you." );
				return;
			}

			if ( MyAlignment == "good" ){ m.Fame -= 4000; m.Karma -= 4000; }
			else if ( MyAlignment == "evil" ){ m.Fame -= 4000; m.Karma += 4000; }
			else { m.Fame -= 7000; }

			ClearSpecialItemRequirement( m );
			LoggingFunctions.LogGenericQuest( m, "has received a relic from " + Name + " " + Title );
			GiveRewardChest( m );
		}

		private void GiveRewardChest( Mobile m )
		{
			ManualOfItems chest = CreateRewardChest( m );
			m.AddToBackpack( chest );
			m.SendMessage( "A relic chest has been placed in your pack. Open it to choose your reward." );
			m.PlaySound( 0x3D );
			m.CloseGump( typeof( ManualOfItems.RelicBoxGump ) );
			m.SendGump( new ManualOfItems.RelicBoxGump( m, chest, 999999 ) );
		}

		private ManualOfItems CreateRewardChest( Mobile owner )
		{
			ManualOfItems chest = new ManualOfItems();
			chest.Name = "Chest of Relics " + MyItemText;
			chest.m_Charges = 1;
			chest.Owner = owner;
			chest.Extra = MyItemText;
			chest.Hue = MyItemHue;
			chest.Points = MyItemPower;
			chest.FromWho = "From " + Name + " " + Title;
			chest.HowGiven = "Tribute To";

			switch ( Name )
			{
				case "Lord Draxinusom":
					chest.SetItemBonus( new RelicModInfo
					{
						Skill1 = SkillName.ArmsLore, Skill1Val = 8,
						Skill2 = SkillName.Blacksmith, Skill2Val = 8,
						Skill3 = SkillName.Mining, Skill3Val = 8,
						Slayer = SlayerName.EarthShatter,
						Slayer2 = SlayerName.Ophidian,
					} );
					break;
				case "the Great Earth Serpent":
					chest.SetItemBonus( new RelicModInfo
					{
						ItemSkillVal = 10,
						Skill2 = SkillName.MagicResist, Skill2Val = 10,
						Slayer = SlayerName.SnakesBane,
						Slayer2 = SlayerName.Ophidian,
					} );
					break;
				case "Morphius":
					chest.SetItemBonus( new RelicModInfo
					{
						Skill1 = SkillName.Necromancy, Skill1Val = 8,
						Skill2 = SkillName.Meditation, Skill2Val = 8,
						Skill3 = SkillName.Spiritualism, Skill3Val = 8,
						Slayer = SlayerName.Fey,
					} );
					break;
				case "Mondain":
					chest.SetItemBonus( new RelicModInfo
					{
						Skill1 = SkillName.Psychology, Skill1Val = 8,
						Skill2 = SkillName.Magery, Skill2Val = 8,
						Skill3 = SkillName.Meditation, Skill3Val = 8,
					} );
					break;
				case "Tyball":
					chest.SetItemBonus( new RelicModInfo
					{
						Skill1 = SkillName.Alchemy, Skill1Val = 8,
						Skill2 = SkillName.Cooking, Skill2Val = 8,
						Skill3 = SkillName.Tasting, Skill3Val = 8,
						EnhancePotions = 15,
					} );
					break;
				case "Arcadion":
					chest.SetItemBonus( new RelicModInfo
					{
						ItemSkillVal = 10,
						Slayer = SlayerName.Repond,
					} );
					break;
				case "Samhayne":
					chest.SetItemBonus( new RelicModInfo
					{
						ItemSkillVal = 10,
						Skill2 = SkillName.Seafaring, Skill2Val = 10,
						Skill3 = SkillName.Cartography, Skill3Val = 10,
						Slayer = SlayerName.NeptunesBane,
					} );
					break;
				case "Seggallion":
					chest.SetItemBonus( new RelicModInfo
					{
						ItemSkillVal = 10,
						Skill2 = SkillName.Seafaring, Skill2Val = 10,
						Skill3 = SkillName.Cartography, Skill3Val = 10,
						Slayer = SlayerName.NeptunesBane,
					} );
					break;
				case "Minax":
					chest.SetItemBonus( new RelicModInfo
					{
						Skill1 = SkillName.Psychology, Skill1Val = 8,
						Skill2 = SkillName.Magery, Skill2Val = 8,
						Skill3 = SkillName.Meditation, Skill3Val = 8,
					} );
					break;
				case "Nystal":
					chest.SetItemBonus( new RelicModInfo
					{
						Skill1 = SkillName.Psychology, Skill1Val = 8,
						Skill2 = SkillName.Magery, Skill2Val = 8,
						Skill3 = SkillName.Meditation, Skill3Val = 8,
					} );
					break;
				case "Lord British":
					chest.SetItemBonus( new RelicModInfo
					{
						ItemSkillVal = 5,
						Skill2 = SkillName.Tactics, Skill2Val = 5,
						Skill3 = SkillName.Parry, Skill3Val = 5,
						Skill4 = SkillName.Focus, Skill4Val = 5,
						Slayer = SlayerName.DaemonDismissal,
						Slayer2 = SlayerName.BalronDamnation,
					} );
					break;
				case "Lord Blackthorne":
					chest.SetItemBonus( new RelicModInfo
					{
						ItemSkillVal = 5,
						Skill2 = SkillName.Poisoning, Skill2Val = 5,
						Skill3 = SkillName.Hiding, Skill3Val = 5,
						Skill4 = SkillName.Stealth, Skill4Val = 5,
						Slayer = SlayerName.Repond,
					} );
					break;
				case "Geoffrey":
					chest.SetItemBonus( new RelicModInfo
					{
						ItemSkillVal = 5,
						Skill2 = SkillName.Tactics, Skill2Val = 5,
						Skill3 = SkillName.Parry, Skill3Val = 5,
						Skill4 = SkillName.Focus, Skill4Val = 5,
						Slayer = SlayerName.DragonSlaying,
						Slayer2 = SlayerName.GiantKiller,
					} );
					break;
				case "Shimazu":
					chest.SetItemBonus( new RelicModInfo
					{
						ItemSkillVal = 5,
						Skill2 = SkillName.Bushido, Skill2Val = 5,
						Skill3 = SkillName.Ninjitsu, Skill3Val = 5,
						Skill4 = SkillName.Parry, Skill4Val = 5,
						Skill5 = SkillName.Tactics, Skill5Val = 5,
					} );
					break;
				case "Gorn":
					chest.SetItemBonus( new RelicModInfo
					{
						ItemSkillVal = 5,
						Skill2 = SkillName.Camping, Skill2Val = 5,
						Skill3 = SkillName.Healing, Skill3Val = 5,
						Skill4 = SkillName.Tactics, Skill4Val = 5,
						Skill5 = SkillName.Tracking, Skill5Val = 5,
						Slayer = SlayerName.WizardSlayer,
					} );
					break;
				case "Jaana":
					chest.SetItemBonus( new RelicModInfo
					{
						Skill1 = SkillName.Anatomy, Skill1Val = 8,
						Skill2 = SkillName.Healing, Skill2Val = 8,
						Skill3 = SkillName.Veterinary, Skill3Val = 8,
						Slayer = SlayerName.Silver,
					} );
					break;
				case "Dupre":
					chest.SetItemBonus( new RelicModInfo
					{
						ItemSkillVal = 5,
						Skill2 = SkillName.Tactics, Skill2Val = 5,
						Skill3 = SkillName.Parry, Skill3Val = 5,
						Skill4 = SkillName.Knightship, Skill4Val = 5,
						Slayer = SlayerName.Silver,
					} );
					break;
				case "Gwenno":
					chest.SetItemBonus( new RelicModInfo
					{
						Skill1 = SkillName.Discordance, Skill1Val = 5,
						Skill2 = SkillName.Musicianship, Skill2Val = 5,
						Skill3 = SkillName.Peacemaking, Skill3Val = 5,
						Skill4 = SkillName.Provocation, Skill4Val = 5,
					} );
					break;
				case "Iolo":
					chest.SetItemBonus( new RelicModInfo
					{
						Skill1 = SkillName.Marksmanship, Skill1Val = 5,
						Skill2 = SkillName.Tactics, Skill2Val = 5,
						Skill3 = SkillName.Focus, Skill3Val = 5,
						Skill4 = SkillName.Lumberjacking, Skill4Val = 5,
					} );
					break;
				case "Shamino":
					chest.SetItemBonus( new RelicModInfo
					{
						ItemSkillVal = 5,
						Skill2 = SkillName.Carpentry, Skill2Val = 5,
						Skill3 = SkillName.Lumberjacking, Skill3Val = 5,
						Skill4 = SkillName.Tactics, Skill4Val = 5,
						Skill5 = SkillName.Tracking, Skill5Val = 5,
						Slayer = SlayerName.WeedRuin,
						Slayer2 = SlayerName.AnimalHunter,
					} );
					break;
				case "Stefano":
					chest.SetItemBonus( new RelicModInfo
					{
						Skill1 = SkillName.Searching, Skill1Val = 5,
						Skill2 = SkillName.Hiding, Skill2Val = 5,
						Skill3 = SkillName.RemoveTrap, Skill3Val = 5,
						Skill4 = SkillName.Snooping, Skill4Val = 5,
						Skill5 = SkillName.Stealing, Skill5Val = 5,
					} );
					break;
				case "Katrina":
					chest.SetItemBonus( new RelicModInfo
					{
						Skill1 = SkillName.Druidism, Skill1Val = 5,
						Skill2 = SkillName.Taming, Skill2Val = 5,
						Skill3 = SkillName.Herding, Skill3Val = 5,
						Skill4 = SkillName.Veterinary, Skill4Val = 5,
					} );
					break;
				case "the Guardian":
					chest.SetItemBonus( new RelicModInfo
					{
						ItemSkillVal = 10,
						Skill2 = SkillName.MagicResist, Skill2Val = 10,
					} );
					break;
				case "Garamon":
					chest.SetItemBonus( new RelicModInfo
					{
						Skill1 = SkillName.Alchemy, Skill1Val = 8,
						Skill2 = SkillName.Cooking, Skill2Val = 8,
						Skill3 = SkillName.Tasting, Skill3Val = 8,
						EnhancePotions = 15,
					} );
					break;
				case "Mors Gotha":
					chest.SetItemBonus( new RelicModInfo
					{
						ItemSkillVal = 5,
						Skill2 = SkillName.Tactics, Skill2Val = 5,
						Skill3 = SkillName.Parry, Skill3Val = 5,
						Skill4 = SkillName.Knightship, Skill4Val = 5,
						Slayer = SlayerName.Repond,
					} );
					break;
				case "Lethe":
					chest.SetItemBonus( new RelicModInfo
					{
						Skill1 = SkillName.Forensics, Skill1Val = 8,
						Skill2 = SkillName.Alchemy, Skill2Val = 8,
						Skill3 = SkillName.Necromancy, Skill3Val = 8,
					} );
					break;
			}

			chest.InvalidateProperties();
			return chest;
		}

		public override bool OnDragDrop( Mobile from, Item dropped )
		{
			if (	( dropped is Artifact_DupresCollar && this.Name == "Dupre" ) || 
					( dropped is Artifact_DupresShield && this.Name == "Dupre" ) || 
					( dropped is Artifact_GwennosHarp && this.Name == "Gwenno" ) || 
					( dropped is Artifact_ShaMontorrossbow && this.Name == "Shamino" ) || 
					( dropped is Artifact_IolosLute && this.Name == "Iolo" )
				)
			{
				this.Say( "Thank you, " + from.Name + "! I lost that this years ago." );
				from.SendSound( 0x5B4 );
				dropped.Delete();
				int gold = Utility.RandomMinMax(5,10) * 1000;
				from.AddToBackpack ( new BankCheck( gold ) );
				from.SendMessage( this.Name + " gave you a check for " + gold + " gold!" );
				return true;
			}
			else if ( dropped is CourierMail && !from.Blessed )
			{
				CourierMail scroll = (CourierMail)dropped;
				string FullName = this.Name + " " + this.Title;

				if ( scroll.owner == from && scroll.MsgComplete > 0 && scroll.ForWho == FullName )
				{
					string success = "has found the " + scroll.SearchItem + " for " + FullName;
					LoggingFunctions.LogGenericQuest( from, success );

					int KarmaFame = ( scroll.MsgReward * 100 ) - 100;
						if ( KarmaFame < 100 ){ KarmaFame = 100; }

					Titles.AwardFame( from, KarmaFame, true );

					if ( scroll.ForAlignment == "evil" ){ Titles.AwardKarma( from, -KarmaFame, true ); }
					else if ( scroll.ForAlignment == "good" ){ Titles.AwardKarma( from, KarmaFame, true ); }

					int GoldReward = scroll.MsgReward * 1000;
						if ( scroll.ForAlignment == "neutral" ){ GoldReward = scroll.MsgReward * 1500; }

					CustomEventSink.InvokeCombatQuestCompleted( from, GoldReward );

					from.AddToBackpack( new Gold( GoldReward ) );

					string GoldText = GoldReward.ToString();

					string sMessage = "";

					if ( scroll.ForAlignment == "good" )
					{
						switch( Utility.RandomMinMax( 0, 5 ) )
						{
							case 0: sMessage = "Thank you for bringing this to me."; 			break;
							case 1: sMessage = "I knew you could do it."; 						break;
							case 2: sMessage = "This is a great help to us all."; 				break;
							case 3: sMessage = "Good work! I am glad to see you arrive well."; 	break;
							case 4: sMessage = "Your valor will be remembered."; 				break;
							case 5: sMessage = "You have done what most others could not."; 	break;
						}
					}
					else if ( scroll.ForAlignment == "evil" )
					{
						switch( Utility.RandomMinMax( 0, 5 ) )
						{
							case 0: sMessage = "It is good that you did not fail me."; 				break;
							case 1: sMessage = "I trust you eliminated any troubles for this?"; 	break;
							case 2: sMessage = "Ahhh...another step closer to my plan."; 			break;
							case 3: sMessage = "You may prove to be useful yet."; 					break;
							case 4: sMessage = "You took long enough."; 							break;
							case 5: sMessage = "I was about to send someone to deal with you."; 	break;
						}
					}
					else
					{
						switch( Utility.RandomMinMax( 0, 5 ) )
						{
							case 0: sMessage = "Hmmm...I see you found it."; 						break;
							case 1: sMessage = "I trust you had little difficulty?";			 	break;
							case 2: sMessage = "Good! I thought for sure you were lost."; 			break;
							case 3: sMessage = "I guess my trust was well placed."; 				break;
							case 4: sMessage = "I thought you perished in the attempt."; 			break;
							case 5: sMessage = "I wasn't sure it really existed."; 					break;
						}
					}

					from.SendSound( 0x3D );
					from.SendMessage( GoldText + " gold has been added to your pack." );
					this.PrivateOverheadMessage(MessageType.Regular, 1153, false, sMessage, from.NetState);
					dropped.Delete();
					return true;
				}
			}
			else if ( dropped is QuestTome && !from.Blessed )
			{
				QuestTome book = (QuestTome)dropped;
				string FullName = this.Name + " " + this.Title;
				if ( book.QuestTomeOwner == from && ( book.QuestTomeNPCGood == this.Name + " " + this.Title || book.QuestTomeNPCEvil == this.Name + " " + this.Title ) )
				{
					bool handled = book.QuestTomeGoals > 3;
					string sMessage = "";
					if ( handled )
					{
						string success = "has found " + book.GoalItem4 + " for " + FullName;
						LoggingFunctions.LogGenericQuest( from, success );

						int KarmaFame = 1000;

						Titles.AwardFame( from, KarmaFame, true );
						from.SendSound( 0x3D );

						if ( this.MyAlignment == "evil" ){ Titles.AwardKarma( from, -KarmaFame, true ); }
						else if ( this.MyAlignment == "good" ){ Titles.AwardKarma( from, KarmaFame, true ); }

						if ( this.MyAlignment == "good" )
						{
							sMessage = "Ahhh...you found it and perhaps saved us all! Choose your reward from this chest.";
						}
						else if ( this.MyAlignment == "evil" )
						{
							sMessage = "Good! Everything is going to plan. Choose your reward from this chest.";
						}

						dropped.Delete();

						GiveRewardChest( from );
					}
					else
					{
						if ( this.MyAlignment == "good" )
						{
							sMessage = "Return to me when you find it.";
						}
						else if ( this.MyAlignment == "evil" )
						{
							sMessage = "Do not fail me in this task.";
						}
					}

					this.PrivateOverheadMessage(MessageType.Regular, 1153, false, sMessage, from.NetState);
					return handled;
				}
			}

			return base.OnDragDrop( from, dropped );
		}
	}
}