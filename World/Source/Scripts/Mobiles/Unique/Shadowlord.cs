using System;
using Server;
using System.Collections;
using System.Collections.Generic;
using Server.Items;
using Server.Misc;
using Server.Engines.PartySystem;

namespace Server.Mobiles
{
	[CorpseName( "an evil essence" )]
	public class Shadowlord : BaseCreature
	{
		[Constructable]
		public Shadowlord() : base( AIType.AI_Mage, FightMode.Closest, 10, 1, 0.2, 0.4 )
		{
			Title = "the shadowlord";

			Body = 0x190;
			Hue = 0x4001;
			BaseSoundID = 0x47D;
			NameHue = 0x22;
			EmoteHue = 123;

			Robe robe = new Robe();
				robe.ItemID = 0x2687;
			  	robe.Hue = 0x541;
				robe.LootType = LootType.Blessed;
				robe.Name = "shadowlord robe";
			  	AddItem( robe );

			SetStr( 986, 1185 );
			SetDex( 177, 255 );
			SetInt( 151, 250 );

			SetHits( 592, 711 );

			SetDamage( 22, 29 );

			SetDamageType( ResistanceType.Physical, 50 );
			SetDamageType( ResistanceType.Fire, 25 );
			SetDamageType( ResistanceType.Energy, 25 );

			SetResistance( ResistanceType.Physical, 65, 80 );
			SetResistance( ResistanceType.Fire, 60, 80 );
			SetResistance( ResistanceType.Cold, 50, 60 );
			SetResistance( ResistanceType.Poison, 100 );
			SetResistance( ResistanceType.Energy, 40, 50 );

			SetSkill( SkillName.Anatomy, 25.1, 50.0 );
			SetSkill( SkillName.Psychology, 90.1, 100.0 );
			SetSkill( SkillName.Magery, 95.5, 100.0 );
			SetSkill( SkillName.Meditation, 25.1, 50.0 );
			SetSkill( SkillName.MagicResist, 100.5, 150.0 );
			SetSkill( SkillName.Tactics, 90.1, 100.0 );
			SetSkill( SkillName.FistFighting, 90.1, 100.0 );

			Fame = 24000;
			Karma = -24000;

			VirtualArmor = 90;
		}

		public override void GenerateLoot()
		{
			AddLoot( LootPack.FilthyRich, 3 );
			AddLoot( LootPack.Rich );
		}

		public override bool OnBeforeDeath()
		{
			int CanDie = 0;
			Mobile winner = this;
			ArrayList targets = new ArrayList();

			foreach ( Mobile m in this.GetMobilesInRange( 30 ) )
			{
				if ( m is PlayerMobile && !m.Blessed )
				{
					if ( this.Name == "Astaroth" )
					{
						Item flame = m.Backpack.FindItemByType( typeof ( CandleOfLove ) );
						if ( flame != null && flame is CandleOfLove && ((CandleOfLove)flame).Owner == m )
						{
							targets.Add( flame );
							CanDie = 1;
							winner = m;
							m.SendMessage( "The Candle of Love has vanished after dispatching the Shadowlord." );
							Server.Items.QuestSouvenir.GiveReward( m, flame.Name, flame.Hue, flame.ItemID );
						}
					}
					else if ( this.Name == "Faulinei" )
					{
						Item flame = m.Backpack.FindItemByType( typeof ( BookOfTruth ) );
						if ( flame != null && flame is BookOfTruth && ((BookOfTruth)flame).Owner == m )
						{
							targets.Add( flame );
							CanDie = 1;
							winner = m;
							m.SendMessage( "The Book of Truth has vanished after dispatching the Shadowlord." );
							Server.Items.QuestSouvenir.GiveReward( m, flame.Name, flame.Hue, flame.ItemID );
						}
					}
					else
					{
						Item flame = m.Backpack.FindItemByType( typeof ( BellOfCourage ) );
						if ( flame != null && flame is BellOfCourage && ((BellOfCourage)flame).Owner == m )
						{
							targets.Add( flame );
							CanDie = 1;
							winner = m;
							m.SendMessage( "The Bell of Courage has vanished after dispatching the Shadowlord." );
							Server.Items.QuestSouvenir.GiveReward( m, flame.Name, flame.Hue, flame.ItemID );
						}
					}
				}
			}

			if ( CanDie == 0 )
			{
				Say("Foolish mortal! You cannot defeat me!");
				this.Hits = this.HitsMax;
				this.FixedParticles( 0x376A, 9, 32, 5030, EffectLayer.Waist );
				this.PlaySound( 0x202 );
				return false;
			}
			else
			{
				this.Body = 13;
				this.Hue = 0x497;

				string Iam = this.Name + " the Shadowlord";
				PlayerMobile killer = MobileUtilities.TryGetKillingPlayer( this );
				Server.Misc.LoggingFunctions.LogSlayingLord( killer, Iam );

				for ( int i = 0; i < targets.Count; ++i )
				{
					Item item = ( Item )targets[ i ];
					item.Delete();
				}

				if ( this.Name == "Astaroth" && winner is PlayerMobile )
				{
					winner.AddToBackpack( new ShardOfHatred() );
					winner.SendMessage( "You have obtained the Shard of Hatred!" );
					LoggingFunctions.LogGenericQuest( winner, "has obtained the shard of hatred" );
				}
				else if ( this.Name == "Faulinei" && winner is PlayerMobile )
				{
					winner.AddToBackpack( new ShardOfFalsehood() );
					winner.SendMessage( "You have obtained the Shard of Falsehood!" );
					LoggingFunctions.LogGenericQuest( winner, "has obtained the shard of falsehood" );
				}
				else if ( this.Name == "Nosfentor" && winner is PlayerMobile )
				{
					winner.AddToBackpack( new ShardOfCowardice() );
					winner.SendMessage( "You have obtained the Shard of Cowardice!" );
					LoggingFunctions.LogGenericQuest( winner, "has obtained the shard of cowardice" );
				}

				if ( winner != null )
				{
					if ( winner is BaseCreature )
						winner = ((BaseCreature)winner).GetMaster();

					if ( winner is PlayerMobile && !winner.Blessed )
					{
						Party p = Engines.PartySystem.Party.Get( winner );
						if ( p != null )
						{
							foreach ( PartyMemberInfo pmi in p.Members )
							{
								if ( pmi.Mobile is PlayerMobile && pmi.Mobile.InRange(this.Location, 20) && pmi.Mobile.Map == this.Map && !pmi.Mobile.Blessed && !Server.Misc.PlayerSettings.GetSpecialsKilled( pmi.Mobile, this.Name ) )
								{
									Server.Misc.PlayerSettings.SetSpecialsKilled( pmi.Mobile, this.Name, true );
									ManualOfItems book = new ManualOfItems();
										book.Hue = 0x541;
										book.Name = "Chest of Shadowlord Relics";
										book.m_Charges = 1;
										book.SetItemBonus( new RelicModInfo
										{
											ItemSkillVal = 10,
											Skill2 = SkillName.MagicResist, Skill2Val = 10,
											Slayer = SlayerName.Repond,
										} );
										book.Owner = pmi.Mobile;
										book.Extra = "of the Shadows";
										book.FromWho = "Spawned from the Shadowlords";
										book.HowGiven = "Acquired by";
										book.Points = 200;
										pmi.Mobile.AddToBackpack( book );

									pmi.Mobile.SendMessage("An item has appeared in your backpack!");
								}
							}
						}
						else if ( !Server.Misc.PlayerSettings.GetSpecialsKilled( winner, this.Name ) )
						{
							Server.Misc.PlayerSettings.SetSpecialsKilled( winner, this.Name, true );
							ManualOfItems book = new ManualOfItems();
								book.Hue = 0x541;
								book.Name = "Chest of Shadowlord Relics";
								book.m_Charges = 1;
								book.SetItemBonus( new RelicModInfo
								{
									ItemSkillVal = 10,
									Skill2 = SkillName.MagicResist, Skill2Val = 10,
									Slayer = SlayerName.Repond,
								} );
								book.Owner = winner;
								book.Extra = "of the Shadows";
								book.FromWho = "Spawned from the Shadowlords";
								book.HowGiven = "Acquired by";
								book.Points = 200;
								winner.AddToBackpack( book );

							winner.SendMessage("An item has appeared in your backpack!");
						}
					}
				}
			}
			return base.OnBeforeDeath();
		}

        public override void OnAfterSpawn()
        {
			base.OnAfterSpawn();

			if ( this.Home.X == 6124 && this.Home.Y == 2639 ){ this.Name = "Nosfentor"; }
			else if ( this.Home.X == 6159 && this.Home.Y == 2845 ){ this.Name = "Faulinei"; }
			else if ( this.Home.X == 6537 && this.Home.Y == 2616 ){ this.Name = "Astaroth"; }

			Effects.SendLocationParticles( EffectItem.Create( this.Location, this.Map, EffectItem.DefaultDuration ), 0x3728, 10, 10, 2023 );
			this.PlaySound( 0x1FE );
		}

		public override bool CanRummageCorpses{ get{ return true; } }
		public override int TreasureMapLevel{ get{ return 6; } }
		public override bool BleedImmune{ get{ return true; } }
		public override bool BardImmune { get { return true; } }
		public override Poison PoisonImmune{ get{ return Poison.Deadly; } }
		public override bool IsScaredOfScaryThings{ get{ return false; } }
		public override bool IsScaryToPets{ get{ return true; } }
		public override bool ClickTitle{ get{ return false; } }
		public override bool ShowFameTitle{ get{ return false; } }
		public override bool AlwaysAttackable{ get{ return true; } }

		public Shadowlord( Serial serial ) : base( serial )
		{
		}

		public override void Serialize( GenericWriter writer )
		{
			base.Serialize( writer );
			writer.Write( (int) 0 );
		}

		public override void Deserialize( GenericReader reader )
		{
			base.Deserialize( reader );
			int version = reader.ReadInt();
		}
	}
}