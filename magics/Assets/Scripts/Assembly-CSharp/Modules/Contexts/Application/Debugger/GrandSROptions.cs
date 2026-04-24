using System;
using System.ComponentModel;
using Modules.Contexts.Application.Ads.Scripts;
using Modules.Contexts.Application.Inventory.Scripts;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Contexts.Application.Vibration.Scripts;
using Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService;
using Modules.Contexts.Home.MagicStreakGAE.Scripts;

namespace Modules.Contexts.Application.Debugger
{
	// Token: 0x02000BFA RID: 3066
	public class GrandSROptions
	{
		// Token: 0x06006B64 RID: 27492 RVA: 0x00022A4B File Offset: 0x00020C4B
		public void CacheLevelServices(CheatLevelModelService cheatLevelModelService, IPlayerService playerService)
		{
		}

		// Token: 0x06006B65 RID: 27493 RVA: 0x00022A4D File Offset: 0x00020C4D
		public void CacheAdService(AdService adService)
		{
		}

		// Token: 0x06006B66 RID: 27494 RVA: 0x00022A4F File Offset: 0x00020C4F
		public void CacheInventoryService(InventoryService inventoryService)
		{
		}

		// Token: 0x06006B67 RID: 27495 RVA: 0x00022A51 File Offset: 0x00020C51
		public void CacheRewardServices(RewardService rewardService)
		{
		}

		// Token: 0x06006B68 RID: 27496 RVA: 0x00022A53 File Offset: 0x00020C53
		public void CacheVibrationService(VibrationService vibrationService)
		{
		}

		// Token: 0x06006B69 RID: 27497 RVA: 0x00022A55 File Offset: 0x00020C55
		public void CacheLevelModelService(LevelModelService levelModelService)
		{
		}

		// Token: 0x17001431 RID: 5169
		// (get) Token: 0x06006B6A RID: 27498 RVA: 0x00022A57 File Offset: 0x00020C57
		// (set) Token: 0x06006B6B RID: 27499 RVA: 0x00022A5A File Offset: 0x00020C5A
		[Category("General")]
		public int CurrentLevel
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		// Token: 0x06006B6C RID: 27500 RVA: 0x00022A5C File Offset: 0x00020C5C
		[Category("General")]
		public void ResetLevelLoading()
		{
		}

		// Token: 0x17001432 RID: 5170
		// (get) Token: 0x06006B6D RID: 27501 RVA: 0x00022A5E File Offset: 0x00020C5E
		// (set) Token: 0x06006B6E RID: 27502 RVA: 0x00022A61 File Offset: 0x00020C61
		[Category("General")]
		public int ForceSeedIndex
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		// Token: 0x06006B6F RID: 27503 RVA: 0x00022A63 File Offset: 0x00020C63
		[Category("General")]
		public void DeleteAllOnlyLocal()
		{
		}

		// Token: 0x06006B70 RID: 27504 RVA: 0x00022A65 File Offset: 0x00020C65
		[Category("General")]
		public void DeleteAllWithRemote()
		{
		}

		// Token: 0x06006B71 RID: 27505 RVA: 0x00022A67 File Offset: 0x00020C67
		[Category("General")]
		public void DeleteAllDataWithRemoteTestAndProd()
		{
		}

		// Token: 0x06006B72 RID: 27506 RVA: 0x00022A69 File Offset: 0x00020C69
		[Category("GamePlay")]
		public void RecalculateIsStuck()
		{
		}

		// Token: 0x17001433 RID: 5171
		// (get) Token: 0x06006B73 RID: 27507 RVA: 0x00022A6B File Offset: 0x00020C6B
		// (set) Token: 0x06006B74 RID: 27508 RVA: 0x00022A73 File Offset: 0x00020C73
		[Category("GamePlay")]
		public bool BulkShuffle { get; set; }

		// Token: 0x06006B75 RID: 27509 RVA: 0x00022A7C File Offset: 0x00020C7C
		[Category("GamePlay")]
		public void WinLevel()
		{
		}

		// Token: 0x06006B76 RID: 27510 RVA: 0x00022A7E File Offset: 0x00020C7E
		[Category("GamePlay")]
		public void LoseLevel()
		{
		}

		// Token: 0x06006B77 RID: 27511 RVA: 0x00022A80 File Offset: 0x00020C80
		[Category("GamePlay")]
		public void NextLevel()
		{
		}

		// Token: 0x06006B78 RID: 27512 RVA: 0x00022A82 File Offset: 0x00020C82
		[Category("GamePlay")]
		public void PreviousLevel()
		{
		}

		// Token: 0x06006B79 RID: 27513 RVA: 0x00022A84 File Offset: 0x00020C84
		[Category("GamePlay")]
		public void RestartLevel()
		{
		}

		// Token: 0x06006B7A RID: 27514 RVA: 0x00022A86 File Offset: 0x00020C86
		[Category("GamePlay")]
		public void ActivateSnitch()
		{
		}

		// Token: 0x06006B7B RID: 27515 RVA: 0x00022A88 File Offset: 0x00020C88
		[Category("GamePlay")]
		public void IncreaseSnitchProgress()
		{
		}

		// Token: 0x06006B7C RID: 27516 RVA: 0x00022A8A File Offset: 0x00020C8A
		[Category("GamePlay")]
		public void ResetSnitchProgress()
		{
		}

		// Token: 0x06006B7D RID: 27517 RVA: 0x00022A8C File Offset: 0x00020C8C
		[Category("GamePlay")]
		public void ResetMegaShuffleIntroduction()
		{
		}

		// Token: 0x06006B7E RID: 27518 RVA: 0x00022A8E File Offset: 0x00020C8E
		[Category("GamePlay")]
		public void ResetRevealIntroduction()
		{
		}

		// Token: 0x06006B7F RID: 27519 RVA: 0x00022A90 File Offset: 0x00020C90
		[Category("ChampionsLeague")]
		public void PreJoin()
		{
		}

		// Token: 0x06006B80 RID: 27520 RVA: 0x00022A92 File Offset: 0x00020C92
		[Category("ChampionsLeague")]
		public void ResetLeaderboard()
		{
		}

		// Token: 0x06006B81 RID: 27521 RVA: 0x00022A94 File Offset: 0x00020C94
		[Category("ChampionsLeague")]
		public void IncreaseLeaderboardProgress()
		{
		}

		// Token: 0x06006B82 RID: 27522 RVA: 0x00022A96 File Offset: 0x00020C96
		[Category("ChampionsLeague")]
		public void IncreaseProgressBy10()
		{
		}

		// Token: 0x06006B83 RID: 27523 RVA: 0x00022A98 File Offset: 0x00020C98
		[Category("Mini Game")]
		public void AddMiniGame10Trident()
		{
		}

		// Token: 0x06006B84 RID: 27524 RVA: 0x00022A9A File Offset: 0x00020C9A
		[Category("Mini Game")]
		public void AddMiniGame100Trident()
		{
		}

		// Token: 0x06006B85 RID: 27525 RVA: 0x00022A9C File Offset: 0x00020C9C
		[Category("Mini Game")]
		public void ResetMiniGameIntroduction()
		{
		}

		// Token: 0x17001434 RID: 5172
		// (get) Token: 0x06006B86 RID: 27526 RVA: 0x00022A9E File Offset: 0x00020C9E
		// (set) Token: 0x06006B87 RID: 27527 RVA: 0x00022AA1 File Offset: 0x00020CA1
		[Category("Mini Game")]
		public int MiniGameStage
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		// Token: 0x17001435 RID: 5173
		// (get) Token: 0x06006B88 RID: 27528 RVA: 0x00022AA3 File Offset: 0x00020CA3
		// (set) Token: 0x06006B89 RID: 27529 RVA: 0x00022AA6 File Offset: 0x00020CA6
		[Category("Mini Game")]
		public int MiniGameSeedIndex
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		// Token: 0x06006B8A RID: 27530 RVA: 0x00022AA8 File Offset: 0x00020CA8
		private void UpdateMiniGameLobbyButton()
		{
		}

		// Token: 0x06006B8B RID: 27531 RVA: 0x00022AAA File Offset: 0x00020CAA
		[Category("DuckFestival")]
		public void TryIncreaseScore()
		{
		}

		// Token: 0x06006B8C RID: 27532 RVA: 0x00022AAC File Offset: 0x00020CAC
		[Category("DuckFestival")]
		public void TryIncreaseScoreBy10()
		{
		}

		// Token: 0x17001436 RID: 5174
		// (get) Token: 0x06006B8D RID: 27533 RVA: 0x00022AAE File Offset: 0x00020CAE
		// (set) Token: 0x06006B8E RID: 27534 RVA: 0x00022AB1 File Offset: 0x00020CB1
		[Category("MagicStreak")]
		public int RewardIndex
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		// Token: 0x17001437 RID: 5175
		// (get) Token: 0x06006B8F RID: 27535 RVA: 0x00022AB3 File Offset: 0x00020CB3
		// (set) Token: 0x06006B90 RID: 27536 RVA: 0x00022AB6 File Offset: 0x00020CB6
		[Category("MagicStreak")]
		public int RewardScore
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		// Token: 0x06006B91 RID: 27537 RVA: 0x00022AB8 File Offset: 0x00020CB8
		[Category("TreasureDrill")]
		public void IncreaseTreasureDrillProgress()
		{
		}

		// Token: 0x06006B92 RID: 27538 RVA: 0x00022ABA File Offset: 0x00020CBA
		[Category("TreasureDrill")]
		public void IncreaseTreasureDrillProgressBy10()
		{
		}

		// Token: 0x06006B93 RID: 27539 RVA: 0x00022ABC File Offset: 0x00020CBC
		[Category("TreasureDrill")]
		public void SetUnPurchased()
		{
		}

		// Token: 0x06006B94 RID: 27540 RVA: 0x00022ABE File Offset: 0x00020CBE
		[Category("WheelOfFortune")]
		public void IncreaseWheelOfFortuneProgress()
		{
		}

		// Token: 0x06006B95 RID: 27541 RVA: 0x00022AC0 File Offset: 0x00020CC0
		[Category("WheelOfFortune")]
		public void IncreaseWheelOfFortuneProgressBy10()
		{
		}

		// Token: 0x06006B96 RID: 27542 RVA: 0x00022AC2 File Offset: 0x00020CC2
		[Category("WheelOfFortune")]
		public void IncreaseWheelOfFortuneProgressBy20()
		{
		}

		// Token: 0x06006B97 RID: 27543 RVA: 0x00022AC4 File Offset: 0x00020CC4
		[Category("WheelOfFortune")]
		public void IncreaseWheelOfFortuneProgressBy50()
		{
		}

		// Token: 0x06006B98 RID: 27544 RVA: 0x00022AC6 File Offset: 0x00020CC6
		[Category("TeamQuest")]
		public void IncreaseTeamProgressBy10()
		{
		}

		// Token: 0x06006B99 RID: 27545 RVA: 0x00022AC8 File Offset: 0x00020CC8
		[Category("TeamQuest")]
		public void IncreaseTeamProgressBy100()
		{
		}

		// Token: 0x06006B9A RID: 27546 RVA: 0x00022ACA File Offset: 0x00020CCA
		[Category("Reward")]
		public void PlayLevelWinCauldronRewardAnimation()
		{
		}

		// Token: 0x17001438 RID: 5176
		// (get) Token: 0x06006B9B RID: 27547 RVA: 0x00022ACC File Offset: 0x00020CCC
		// (set) Token: 0x06006B9C RID: 27548 RVA: 0x00022ACF File Offset: 0x00020CCF
		[Category("General")]
		public bool IsLogEnabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x06006B9D RID: 27549 RVA: 0x00022AD1 File Offset: 0x00020CD1
		[Category("General")]
		public void RestartGame()
		{
		}

		// Token: 0x17001439 RID: 5177
		// (get) Token: 0x06006B9E RID: 27550 RVA: 0x00022AD3 File Offset: 0x00020CD3
		// (set) Token: 0x06006B9F RID: 27551 RVA: 0x00022AD6 File Offset: 0x00020CD6
		[Category("Inventory")]
		public int Life
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		// Token: 0x06006BA0 RID: 27552 RVA: 0x00022AD8 File Offset: 0x00020CD8
		[Category("Inventory")]
		public void ResetLimitlessLife()
		{
		}

		// Token: 0x1700143A RID: 5178
		// (get) Token: 0x06006BA1 RID: 27553 RVA: 0x00022ADA File Offset: 0x00020CDA
		// (set) Token: 0x06006BA2 RID: 27554 RVA: 0x00022ADD File Offset: 0x00020CDD
		[Category("Inventory")]
		public int Coin
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		// Token: 0x06006BA3 RID: 27555 RVA: 0x00022ADF File Offset: 0x00020CDF
		[Category("Inventory")]
		public void ResetCoin()
		{
		}

		// Token: 0x1700143B RID: 5179
		// (get) Token: 0x06006BA4 RID: 27556 RVA: 0x00022AE1 File Offset: 0x00020CE1
		// (set) Token: 0x06006BA5 RID: 27557 RVA: 0x00022AE4 File Offset: 0x00020CE4
		[Category("Inventory")]
		public int ExtraBottle
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		// Token: 0x06006BA6 RID: 27558 RVA: 0x00022AE6 File Offset: 0x00020CE6
		[Category("Inventory")]
		public void ResetBottle()
		{
		}

		// Token: 0x1700143C RID: 5180
		// (get) Token: 0x06006BA7 RID: 27559 RVA: 0x00022AE8 File Offset: 0x00020CE8
		// (set) Token: 0x06006BA8 RID: 27560 RVA: 0x00022AEB File Offset: 0x00020CEB
		[Category("Inventory")]
		public int Shuffle
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		// Token: 0x06006BA9 RID: 27561 RVA: 0x00022AED File Offset: 0x00020CED
		[Category("Inventory")]
		public void ResetShuffle()
		{
		}

		// Token: 0x1700143D RID: 5181
		// (get) Token: 0x06006BAA RID: 27562 RVA: 0x00022AEF File Offset: 0x00020CEF
		// (set) Token: 0x06006BAB RID: 27563 RVA: 0x00022AF2 File Offset: 0x00020CF2
		[Category("Inventory")]
		public int Undo
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		// Token: 0x06006BAC RID: 27564 RVA: 0x00022AF4 File Offset: 0x00020CF4
		[Category("Inventory")]
		public void ResetUndo()
		{
		}

		// Token: 0x06006BAD RID: 27565 RVA: 0x00022AF6 File Offset: 0x00020CF6
		[Category("Inventory")]
		public void GiveDuckMultiplier()
		{
		}

		// Token: 0x06006BAE RID: 27566 RVA: 0x00022AF8 File Offset: 0x00020CF8
		[Category("Inventory")]
		public void ResetDuckMultiplier()
		{
		}

		// Token: 0x06006BAF RID: 27567 RVA: 0x00022AFA File Offset: 0x00020CFA
		[Category("Inventory")]
		public void ResetInventory()
		{
		}

		// Token: 0x1700143E RID: 5182
		// (get) Token: 0x06006BB0 RID: 27568 RVA: 0x00022AFC File Offset: 0x00020CFC
		// (set) Token: 0x06006BB1 RID: 27569 RVA: 0x00022AFF File Offset: 0x00020CFF
		[Category("Inventory")]
		public int MegaShuffle
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		// Token: 0x06006BB2 RID: 27570 RVA: 0x00022B01 File Offset: 0x00020D01
		[Category("Inventory")]
		public void ResetMegaShuffle()
		{
		}

		// Token: 0x1700143F RID: 5183
		// (get) Token: 0x06006BB3 RID: 27571 RVA: 0x00022B03 File Offset: 0x00020D03
		// (set) Token: 0x06006BB4 RID: 27572 RVA: 0x00022B06 File Offset: 0x00020D06
		[Category("Inventory")]
		public int Reveal
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		// Token: 0x17001440 RID: 5184
		// (get) Token: 0x06006BB5 RID: 27573 RVA: 0x00022B08 File Offset: 0x00020D08
		// (set) Token: 0x06006BB6 RID: 27574 RVA: 0x00022B0B File Offset: 0x00020D0B
		[Category("Store")]
		public int SpecialOfferRank
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		// Token: 0x06006BB7 RID: 27575 RVA: 0x00022B0D File Offset: 0x00020D0D
		[Category("Player")]
		public void CopyUserID()
		{
		}

		// Token: 0x06006BB8 RID: 27576 RVA: 0x00022B0F File Offset: 0x00020D0F
		[Category("Player")]
		public void SetUserTypeAsBldRoas()
		{
		}

		// Token: 0x06006BB9 RID: 27577 RVA: 0x00022B11 File Offset: 0x00020D11
		[Category("Player")]
		public void SetUserTypeIAP()
		{
		}

		// Token: 0x06006BBA RID: 27578 RVA: 0x00022B13 File Offset: 0x00020D13
		[Category("Player")]
		public void SetUserSegmentNonPurchaser()
		{
		}

		// Token: 0x06006BBB RID: 27579 RVA: 0x00022B15 File Offset: 0x00020D15
		[Category("Player")]
		public void SetUserSegmentPoor()
		{
		}

		// Token: 0x06006BBC RID: 27580 RVA: 0x00022B17 File Offset: 0x00020D17
		[Category("Player")]
		public void SetUserSegmentHamsi()
		{
		}

		// Token: 0x06006BBD RID: 27581 RVA: 0x00022B19 File Offset: 0x00020D19
		[Category("Player")]
		public void SetUserSegmentDolphin()
		{
		}

		// Token: 0x06006BBE RID: 27582 RVA: 0x00022B1B File Offset: 0x00020D1B
		[Category("Player")]
		public void SetUserSegmentWhale()
		{
		}

		// Token: 0x06006BBF RID: 27583 RVA: 0x00022B1D File Offset: 0x00020D1D
		[Category("Ads")]
		public void ShowMaxDebugger()
		{
		}

		// Token: 0x06006BC0 RID: 27584 RVA: 0x00022B1F File Offset: 0x00020D1F
		[Category("Ads")]
		public void ShowInterstitial()
		{
		}

		// Token: 0x06006BC1 RID: 27585 RVA: 0x00022B21 File Offset: 0x00020D21
		[Category("Ads")]
		public void ShowRewarded()
		{
		}

		// Token: 0x06006BC2 RID: 27586 RVA: 0x00022B23 File Offset: 0x00020D23
		[Category("Ads")]
		public void ShowBanner()
		{
		}

		// Token: 0x06006BC3 RID: 27587 RVA: 0x00022B25 File Offset: 0x00020D25
		[Category("Ads")]
		public void HideBanner()
		{
		}

		// Token: 0x06006BC4 RID: 27588 RVA: 0x00022B27 File Offset: 0x00020D27
		[Category("TestingException")]
		public void SendHandledExceptionToCrashlytics()
		{
		}

		// Token: 0x06006BC5 RID: 27589 RVA: 0x00022B29 File Offset: 0x00020D29
		public void CheckHasNotification()
		{
		}

		// Token: 0x06006BC6 RID: 27590 RVA: 0x00022B2B File Offset: 0x00020D2B
		[Category("TowerWinStreak")]
		public void OpenTowerWinStreak()
		{
		}

		// Token: 0x06006BC7 RID: 27591 RVA: 0x00022B2D File Offset: 0x00020D2D
		[Category("TowerWinStreak")]
		public void IncreaseTowerWinStreak()
		{
		}

		// Token: 0x06006BC8 RID: 27592 RVA: 0x00022B2F File Offset: 0x00020D2F
		[Category("JetpackRace")]
		public void OpenJetpackRacePopUp()
		{
		}

		// Token: 0x06006BC9 RID: 27593 RVA: 0x00022B31 File Offset: 0x00020D31
		[Category("SkyJump")]
		public void OpenSkyJumpPopUp()
		{
		}

		// Token: 0x06006BCA RID: 27594 RVA: 0x00022B33 File Offset: 0x00020D33
		[Category("SkyJump")]
		public void OpenSkyJumpWinPopUp()
		{
		}

		// Token: 0x06006BCB RID: 27595 RVA: 0x00022B35 File Offset: 0x00020D35
		[Category("SkyJump")]
		public void OpenSkyJumpSearchPopUp()
		{
		}

		// Token: 0x06006BCC RID: 27596 RVA: 0x00022B37 File Offset: 0x00020D37
		[Category("BulkRewards")]
		public void GiveInAppBulkRewards()
		{
		}

		// Token: 0x06006BCD RID: 27597 RVA: 0x00022B39 File Offset: 0x00020D39
		[Category("BulkRewards")]
		public void GiveJetpackRaceBulkRewards()
		{
		}

		// Token: 0x06006BCE RID: 27598 RVA: 0x00022B3B File Offset: 0x00020D3B
		[Category("Daily")]
		public void OpenDailyScene()
		{
		}

		// Token: 0x06006BCF RID: 27599 RVA: 0x00022B3D File Offset: 0x00020D3D
		[Category("Daily")]
		public void UnlockAllDailyLevels()
		{
		}

		// Token: 0x06006BD0 RID: 27600 RVA: 0x00022B3F File Offset: 0x00020D3F
		[Category("Daily")]
		public void Claim6MonthDays()
		{
		}

		// Token: 0x06006BD1 RID: 27601 RVA: 0x00022B41 File Offset: 0x00020D41
		[Category("Daily")]
		public void ClaimFirst23MonthDays()
		{
		}

		// Token: 0x06006BD2 RID: 27602 RVA: 0x00022B43 File Offset: 0x00020D43
		[Category("Daily")]
		public void Claim13MonthDays()
		{
		}

		// Token: 0x06006BD3 RID: 27603 RVA: 0x00022B45 File Offset: 0x00020D45
		[Category("Daily")]
		public void Claim28MonthDays()
		{
		}

		// Token: 0x06006BD4 RID: 27604 RVA: 0x00022B47 File Offset: 0x00020D47
		[Category("Daily")]
		public void Claim28MonthDaysOfPreviousMonth()
		{
		}

		// Token: 0x06006BD5 RID: 27605 RVA: 0x00022B49 File Offset: 0x00020D49
		[Category("Daily")]
		public void RemoveClaimedDays()
		{
		}

		// Token: 0x06006BD6 RID: 27606 RVA: 0x00022B4B File Offset: 0x00020D4B
		[Category("Daily")]
		public void ByPassRemoteTimeCheck()
		{
		}

		// Token: 0x06006BD7 RID: 27607 RVA: 0x00022B4D File Offset: 0x00020D4D
		[Category("MagicBottle")]
		public void PlayMagicBottleCongratsAnimation()
		{
		}

		// Token: 0x06006BD8 RID: 27608 RVA: 0x00022B4F File Offset: 0x00020D4F
		[Category("MagicBottle")]
		public void ResetMagicBottleProgress()
		{
		}

		// Token: 0x06006BD9 RID: 27609 RVA: 0x00022B51 File Offset: 0x00020D51
		[Category("MagicBottle")]
		public void GainMagicBottle()
		{
		}

		// Token: 0x06006BDA RID: 27610 RVA: 0x00022B53 File Offset: 0x00020D53
		[Category("Performance")]
		public void LogTargetFrameRate()
		{
		}

		// Token: 0x06006BDB RID: 27611 RVA: 0x00022B55 File Offset: 0x00020D55
		[Category("Performance")]
		public void LogScreenResolution()
		{
		}

		// Token: 0x06006BDC RID: 27612 RVA: 0x00022B57 File Offset: 0x00020D57
		[Category("Performance")]
		public void SetScreenResolutionToHalf()
		{
		}

		// Token: 0x06006BDD RID: 27613 RVA: 0x00022B59 File Offset: 0x00020D59
		[Category("Performance")]
		public void SetScreenResolutionTo3div4()
		{
		}

		// Token: 0x06006BDE RID: 27614 RVA: 0x00022B5B File Offset: 0x00020D5B
		[Category("Performance")]
		public void SetScreenResolutionTo4div5()
		{
		}

		// Token: 0x06006BDF RID: 27615 RVA: 0x00022B5D File Offset: 0x00020D5D
		[Category("Performance")]
		public void LogScreenDpi()
		{
		}

		// Token: 0x06006BE0 RID: 27616 RVA: 0x00022B5F File Offset: 0x00020D5F
		[Category("Performance")]
		public void SetScreenResolutionTo1div4()
		{
		}

		// Token: 0x06006BE1 RID: 27617 RVA: 0x00022B61 File Offset: 0x00020D61
		[Category("Language")]
		public void SetLanguageEnglish()
		{
		}

		// Token: 0x06006BE2 RID: 27618 RVA: 0x00022B63 File Offset: 0x00020D63
		[Category("Language")]
		public void SetLanguageTurkish()
		{
		}

		// Token: 0x06006BE3 RID: 27619 RVA: 0x00022B65 File Offset: 0x00020D65
		[Category("Language")]
		public void SetLanguageDutch()
		{
		}

		// Token: 0x06006BE4 RID: 27620 RVA: 0x00022B67 File Offset: 0x00020D67
		[Category("Language")]
		public void SetLanguageGerman()
		{
		}

		// Token: 0x06006BE5 RID: 27621 RVA: 0x00022B69 File Offset: 0x00020D69
		[Category("Language")]
		public void SetLanguageFrench()
		{
		}

		// Token: 0x06006BE6 RID: 27622 RVA: 0x00022B6B File Offset: 0x00020D6B
		[Category("Language")]
		public void SetLanguageItalian()
		{
		}

		// Token: 0x06006BE7 RID: 27623 RVA: 0x00022B6D File Offset: 0x00020D6D
		[Category("Language")]
		public void SetLanguagePortuguese()
		{
		}

		// Token: 0x06006BE8 RID: 27624 RVA: 0x00022B6F File Offset: 0x00020D6F
		[Category("Language")]
		public void SetLanguageSpanish()
		{
		}

		// Token: 0x06006BE9 RID: 27625 RVA: 0x00022B71 File Offset: 0x00020D71
		[Category("Language")]
		public void SetLanguageRussian()
		{
		}

		// Token: 0x06006BEA RID: 27626 RVA: 0x00022B73 File Offset: 0x00020D73
		[Category("Language")]
		public void SetLanguageJapanese()
		{
		}

		// Token: 0x06006BEB RID: 27627 RVA: 0x00022B75 File Offset: 0x00020D75
		[Category("Language")]
		public void SetLanguageKorean()
		{
		}

		// Token: 0x06006BEC RID: 27628 RVA: 0x00022B77 File Offset: 0x00020D77
		[Category("TestingReward")]
		public void Queue5MinutesLifeReward()
		{
		}

		// Token: 0x06006BED RID: 27629 RVA: 0x00022B79 File Offset: 0x00020D79
		[Category("TestingReward")]
		public void Queue5MinutesLifeReward100Times()
		{
		}

		// Token: 0x06006BEE RID: 27630 RVA: 0x00022B7B File Offset: 0x00020D7B
		[Category("TestingReward")]
		public void QueueCoinReward()
		{
		}

		// Token: 0x06006BEF RID: 27631 RVA: 0x00022B7D File Offset: 0x00020D7D
		[Category("TestingReward")]
		public void Queue15ShuffleReward100Times()
		{
		}

		// Token: 0x06006BF0 RID: 27632 RVA: 0x00022B7F File Offset: 0x00020D7F
		[Category("TestingReward")]
		public void Queue1ShuffleReward100Times()
		{
		}

		// Token: 0x06006BF1 RID: 27633 RVA: 0x00022B81 File Offset: 0x00020D81
		[Category("TestingReward")]
		public void GiveQueuedRewards()
		{
		}

		// Token: 0x06006BF2 RID: 27634 RVA: 0x00022B83 File Offset: 0x00020D83
		public void CacheMagicStreakGaeService(MagicStreakGaeService MagicStreakGaeService)
		{
		}

		// Token: 0x06006BF3 RID: 27635 RVA: 0x00022B85 File Offset: 0x00020D85
		public void OpenMagicLabPopUp()
		{
		}

		// Token: 0x06006BF4 RID: 27636 RVA: 0x00022B87 File Offset: 0x00020D87
		public void CompleteMagicLabStage1()
		{
		}

		// Token: 0x06006BF5 RID: 27637 RVA: 0x00022B89 File Offset: 0x00020D89
		public void CompleteMagicLabStage1_SuperHardLevel()
		{
		}

		// Token: 0x06006BF6 RID: 27638 RVA: 0x00022B8B File Offset: 0x00020D8B
		public void CompleteMagicLabStage1_JetpackRace()
		{
		}

		// Token: 0x06006BF7 RID: 27639 RVA: 0x00022B8D File Offset: 0x00020D8D
		public void CompleteMagicLabStage1_MagicStreak()
		{
		}

		// Token: 0x06006BF8 RID: 27640 RVA: 0x00022B8F File Offset: 0x00020D8F
		public void CompleteMagicLabStage1_BroomStreak()
		{
		}

		// Token: 0x06006BF9 RID: 27641 RVA: 0x00022B91 File Offset: 0x00020D91
		public void CompleteMagicLabStage2()
		{
		}

		// Token: 0x06006BFA RID: 27642 RVA: 0x00022B93 File Offset: 0x00020D93
		public void CompleteMagicLabStage2_SuperHardLevel()
		{
		}

		// Token: 0x06006BFB RID: 27643 RVA: 0x00022B95 File Offset: 0x00020D95
		public void CompleteMagicLabStage2_JetpackRace()
		{
		}

		// Token: 0x06006BFC RID: 27644 RVA: 0x00022B97 File Offset: 0x00020D97
		public void CompleteMagicLabStage2_MagicStreak()
		{
		}

		// Token: 0x06006BFD RID: 27645 RVA: 0x00022B99 File Offset: 0x00020D99
		public void CompleteMagicLabStage2_BroomStreak()
		{
		}

		// Token: 0x06006BFE RID: 27646 RVA: 0x00022B9B File Offset: 0x00020D9B
		public void CompleteMagicLabStage3()
		{
		}

		// Token: 0x06006BFF RID: 27647 RVA: 0x00022B9D File Offset: 0x00020D9D
		public void CompleteMagicLabStage3_SuperHardLevel()
		{
		}

		// Token: 0x06006C00 RID: 27648 RVA: 0x00022B9F File Offset: 0x00020D9F
		public void CompleteMagicLabStage3_JetpackRace()
		{
		}

		// Token: 0x06006C01 RID: 27649 RVA: 0x00022BA1 File Offset: 0x00020DA1
		public void CompleteMagicLabStage3_MagicStreak()
		{
		}

		// Token: 0x06006C02 RID: 27650 RVA: 0x00022BA3 File Offset: 0x00020DA3
		public void CompleteMagicLabStage3_BroomStreak()
		{
		}

		// Token: 0x06006C03 RID: 27651 RVA: 0x00022BA5 File Offset: 0x00020DA5
		public void CompleteMagicLabStage4()
		{
		}

		// Token: 0x06006C04 RID: 27652 RVA: 0x00022BA7 File Offset: 0x00020DA7
		public void CompleteMagicLabStage4_SuperHardLevel()
		{
		}

		// Token: 0x06006C05 RID: 27653 RVA: 0x00022BA9 File Offset: 0x00020DA9
		public void CompleteMagicLabStage4_JetpackRace()
		{
		}

		// Token: 0x06006C06 RID: 27654 RVA: 0x00022BAB File Offset: 0x00020DAB
		public void CompleteMagicLabStage4_MagicStreak()
		{
		}

		// Token: 0x06006C07 RID: 27655 RVA: 0x00022BAD File Offset: 0x00020DAD
		public void CompleteMagicLabStage4_BroomStreak()
		{
		}

		// Token: 0x06006C08 RID: 27656 RVA: 0x00022BAF File Offset: 0x00020DAF
		public void CompleteMagicLabStage5()
		{
		}

		// Token: 0x06006C09 RID: 27657 RVA: 0x00022BB1 File Offset: 0x00020DB1
		public void CompleteMagicLabStage5_SuperHardLevel()
		{
		}

		// Token: 0x06006C0A RID: 27658 RVA: 0x00022BB3 File Offset: 0x00020DB3
		public void CompleteMagicLabStage5_JetpackRace()
		{
		}

		// Token: 0x06006C0B RID: 27659 RVA: 0x00022BB5 File Offset: 0x00020DB5
		public void CompleteMagicLabStage5_MagicStreak()
		{
		}

		// Token: 0x06006C0C RID: 27660 RVA: 0x00022BB7 File Offset: 0x00020DB7
		public void CompleteMagicLabStage5_BroomStreak()
		{
		}

		// Token: 0x06006C0D RID: 27661 RVA: 0x00022BB9 File Offset: 0x00020DB9
		[Category("JetpackRace")]
		public void JetpackRaceWithStageWin()
		{
		}

		// Token: 0x06006C0E RID: 27662 RVA: 0x00022BBB File Offset: 0x00020DBB
		[Category("Collection Test")]
		public void OpenPack1()
		{
		}

		// Token: 0x06006C0F RID: 27663 RVA: 0x00022BBD File Offset: 0x00020DBD
		[Category("Collection Test")]
		public void OpenPack2()
		{
		}

		// Token: 0x06006C10 RID: 27664 RVA: 0x00022BBF File Offset: 0x00020DBF
		[Category("Collection Test")]
		public void OpenPack3()
		{
		}

		// Token: 0x06006C11 RID: 27665 RVA: 0x00022BC1 File Offset: 0x00020DC1
		[Category("Collection Test")]
		public void OpenPack4()
		{
		}

		// Token: 0x06006C12 RID: 27666 RVA: 0x00022BC3 File Offset: 0x00020DC3
		[Category("Collection Test")]
		public void OpenPack5()
		{
		}

		// Token: 0x06006C13 RID: 27667 RVA: 0x00022BC5 File Offset: 0x00020DC5
		[Category("Collection Test")]
		[DisplayName("OpenPacks 2,4")]
		public void OpenPack24()
		{
		}

		// Token: 0x06006C14 RID: 27668 RVA: 0x00022BC7 File Offset: 0x00020DC7
		[Category("Collection Test")]
		[DisplayName("OpenPacks 1,3,5")]
		public void OpenPack135()
		{
		}

		// Token: 0x06006C15 RID: 27669 RVA: 0x00022BC9 File Offset: 0x00020DC9
		[Category("Collection Test")]
		public void OpenPack5Silently()
		{
		}

		// Token: 0x06006C16 RID: 27670 RVA: 0x00022BCB File Offset: 0x00020DCB
		[Category("Collection Test")]
		public void CompleteNextTheme()
		{
		}

		// Token: 0x06006C17 RID: 27671 RVA: 0x00022BCD File Offset: 0x00020DCD
		[Category("Collection Test")]
		public void CompleteNextThemeUntilLastCard()
		{
		}

		// Token: 0x06006C18 RID: 27672 RVA: 0x00022BCF File Offset: 0x00020DCF
		[Category("Collection Test")]
		public void CompleteCollection()
		{
		}

		// Token: 0x06006C19 RID: 27673 RVA: 0x00022BD1 File Offset: 0x00020DD1
		[Category("Collection Test")]
		public void ResetCollection()
		{
		}

		// Token: 0x06006C1A RID: 27674 RVA: 0x00022BD3 File Offset: 0x00020DD3
		[Category("Collection Test")]
		public void ResetCardInventory()
		{
		}

		// Token: 0x06006C1B RID: 27675 RVA: 0x00022BD5 File Offset: 0x00020DD5
		[Category("Collection Test")]
		public void ResetPlayerTokens()
		{
		}

		// Token: 0x17001441 RID: 5185
		// (get) Token: 0x06006C1C RID: 27676 RVA: 0x00022BD7 File Offset: 0x00020DD7
		// (set) Token: 0x06006C1D RID: 27677 RVA: 0x00022BDF File Offset: 0x00020DDF
		[Category("Collection Test")]
		public int ReceivedCardCount { get; set; }

		// Token: 0x06006C1E RID: 27678 RVA: 0x00022BE8 File Offset: 0x00020DE8
		[Category("Collection Test")]
		public void OpenCardReceivedPopup()
		{
		}

		// Token: 0x06006C1F RID: 27679 RVA: 0x00022BEA File Offset: 0x00020DEA
		private void OpenPack(params int[] packIds)
		{
		}

		// Token: 0x06006C20 RID: 27680 RVA: 0x00022BEC File Offset: 0x00020DEC
		[Category("Game Center Test")]
		public void GameCenterLogin()
		{
		}

		// Token: 0x06006C21 RID: 27681 RVA: 0x00022BEE File Offset: 0x00020DEE
		[Category("Game Center Test")]
		public void OpenGameCenterDashboard()
		{
		}

		// Token: 0x06006C22 RID: 27682 RVA: 0x00022BF0 File Offset: 0x00020DF0
		[Category("Magic Pass")]
		public void ResetMagicPassProgress()
		{
		}

		// Token: 0x06006C23 RID: 27683 RVA: 0x00022BF2 File Offset: 0x00020DF2
		[Category("Magic Pass")]
		public void AddMagicPass5Progres()
		{
		}

		// Token: 0x06006C24 RID: 27684 RVA: 0x00022BF4 File Offset: 0x00020DF4
		[Category("Magic Pass")]
		public void AddMagicPass10Progress()
		{
		}

		// Token: 0x06006C25 RID: 27685 RVA: 0x00022BF6 File Offset: 0x00020DF6
		[Category("Magic Pass")]
		public void AddMagicPass20Progress()
		{
		}

		// Token: 0x06006C26 RID: 27686 RVA: 0x00022BF8 File Offset: 0x00020DF8
		public void AddMagicPassProgress(int progress)
		{
		}

		// Token: 0x06006C27 RID: 27687 RVA: 0x00022BFA File Offset: 0x00020DFA
		[Category("Magic Pass")]
		public void CompleteMagicPassDefaultSteps()
		{
		}

		// Token: 0x06006C28 RID: 27688 RVA: 0x00022BFC File Offset: 0x00020DFC
		[Category("Magic Pass")]
		public void CompleteMagicPassVaultSteps()
		{
		}

		// Token: 0x06006C29 RID: 27689 RVA: 0x00022BFE File Offset: 0x00020DFE
		private void UpdateMagicPassLobbyButton()
		{
		}

		// Token: 0x06006C2A RID: 27690 RVA: 0x00022C00 File Offset: 0x00020E00
		[Category("Magic Pass")]
		public void OpenMagicPassVaultPopUp()
		{
		}

		// Token: 0x06006C2B RID: 27691 RVA: 0x00022C02 File Offset: 0x00020E02
		[Category("Lobby Events Service")]
		public void DebugLobbyEvents()
		{
		}

		// Token: 0x06006C2C RID: 27692 RVA: 0x00022C04 File Offset: 0x00020E04
		[Category("Team Arena")]
		public void IncreaseEventScoreBy1()
		{
		}

		// Token: 0x06006C2D RID: 27693 RVA: 0x00022C06 File Offset: 0x00020E06
		[Category("Team Arena")]
		public void IncreaseEventScoreBy10()
		{
		}

		// Token: 0x04003DC3 RID: 15811
		public static readonly GrandSROptions Instance;

		// Token: 0x04003DC4 RID: 15812
		private CheatLevelModelService _cheatLevelModelService;

		// Token: 0x04003DC5 RID: 15813
		private IPlayerService _playerService;

		// Token: 0x04003DC6 RID: 15814
		private RewardService _rewardService;

		// Token: 0x04003DC7 RID: 15815
		private InventoryService _inventoryService;

		// Token: 0x04003DC8 RID: 15816
		private VibrationService _vibrationService;

		// Token: 0x04003DC9 RID: 15817
		private AdService _adService;

		// Token: 0x04003DCA RID: 15818
		private LevelModelService _levelModelService;
	}
}
