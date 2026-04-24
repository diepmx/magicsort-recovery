using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Ads.Scripts.ConfigService;
using Modules.Contexts.Application.Notification.Scripts;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Contexts.Home.Collection.Scripts;
using Modules.Contexts.Home.MagicLab.Scripts;
using Modules.Contexts.Home.UI.Common.Scripts.LobbyEventController;
using Modules.Contexts.Home.WheelOfFortune.Scripts.UI;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;
using UnityEngine;

namespace Modules.Contexts.Home.WheelOfFortune
{
	// Token: 0x020004A4 RID: 1188
	public class WheelOfFortuneService : IService, IInitializable, IDisposable, IIntervalUpdate, IDataInitializable, ILobbyShownService
	{
		// Token: 0x170005AB RID: 1451
		// (get) Token: 0x0600212A RID: 8490 RVA: 0x0000B506 File Offset: 0x00009706
		public WheelOfFortuneDataService DataService
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170005AC RID: 1452
		// (get) Token: 0x0600212B RID: 8491 RVA: 0x0000B509 File Offset: 0x00009709
		public WheelOfFortuneStateService StateService
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600212C RID: 8492 RVA: 0x0000B50C File Offset: 0x0000970C
		public WheelOfFortuneService(CustomUpdater customUpdater, WheelOfFortuneDataService dataService, IPlayerService playerService, AdConfigService adConfigService, WheelOfFortuneStateService stateService, WheelOfFortuneRemoteService remoteService, RewardService rewardService, CollectionService collectionService, NotificationService notificationService, RemoteConfigs remoteConfigs, LobbyEventsService lobbyEventsService, MagicLabService magicLabService)
		{
		}

		// Token: 0x0600212D RID: 8493 RVA: 0x0000B514 File Offset: 0x00009714
		public void Initialize()
		{
		}

		// Token: 0x0600212E RID: 8494 RVA: 0x0000B516 File Offset: 0x00009716
		public void Dispose()
		{
		}

		// Token: 0x0600212F RID: 8495 RVA: 0x0000B518 File Offset: 0x00009718
		public void IntervalUpdate()
		{
		}

		// Token: 0x06002130 RID: 8496 RVA: 0x0000B51A File Offset: 0x0000971A
		public void InitializeData()
		{
		}

		// Token: 0x06002131 RID: 8497 RVA: 0x0000B51C File Offset: 0x0000971C
		public bool ShouldForceShowPopup()
		{
			return false;
		}

		// Token: 0x06002132 RID: 8498 RVA: 0x0000B51F File Offset: 0x0000971F
		private void ScheduleNotification()
		{
		}

		// Token: 0x06002133 RID: 8499 RVA: 0x0000B521 File Offset: 0x00009721
		public int GetRemainingSeconds()
		{
			return 0;
		}

		// Token: 0x06002134 RID: 8500 RVA: 0x0000B524 File Offset: 0x00009724
		public bool IsLobbyIconVisible()
		{
			return false;
		}

		// Token: 0x06002135 RID: 8501 RVA: 0x00029034 File Offset: 0x00027234
		public DateTime GetEndDate()
		{
			return default(DateTime);
		}

		// Token: 0x06002136 RID: 8502 RVA: 0x0000B527 File Offset: 0x00009727
		public bool TryClaimStageAndSetSpinResultIndex(int stageId, int spinResultIndex, WheelOfFortuneSpinStrategy spinStrategy)
		{
			return false;
		}

		// Token: 0x06002137 RID: 8503 RVA: 0x0000B52A File Offset: 0x0000972A
		private List<int> GetClaimableStageIndexes()
		{
			return null;
		}

		// Token: 0x06002138 RID: 8504 RVA: 0x0000B52D File Offset: 0x0000972D
		public bool ShouldShowSpinAlert()
		{
			return false;
		}

		// Token: 0x06002139 RID: 8505 RVA: 0x0000B530 File Offset: 0x00009730
		private List<WheelOfFortuneRewardProbability> GetRewardProbabilitiesFromConfig()
		{
			return null;
		}

		// Token: 0x0600213A RID: 8506 RVA: 0x0000B533 File Offset: 0x00009733
		public void ClaimEvent()
		{
		}

		// Token: 0x0600213B RID: 8507 RVA: 0x0000B535 File Offset: 0x00009735
		private void OnStateChanged()
		{
		}

		// Token: 0x0600213C RID: 8508 RVA: 0x0000B537 File Offset: 0x00009737
		private WheelOfFortuneRewardProbability GetStageRewardProbabilitiesFromConfig(int stageId)
		{
			return null;
		}

		// Token: 0x0600213D RID: 8509 RVA: 0x0002904C File Offset: 0x0002724C
		private WheelOfFortuneSpinStrategy DecideSpinStrategy()
		{
			return WheelOfFortuneSpinStrategy.Fallback;
		}

		// Token: 0x0600213E RID: 8510 RVA: 0x00029064 File Offset: 0x00027264
		private WheelOfFortuneSpinStrategy GetRandomSpinStrategy()
		{
			return WheelOfFortuneSpinStrategy.Fallback;
		}

		// Token: 0x0600213F RID: 8511 RVA: 0x0000B53A File Offset: 0x0000973A
		private bool IsThereConsecutiveStrategyOccured(out WheelOfFortuneSpinStrategy consecutiveStrategy)
		{
			consecutiveStrategy = WheelOfFortuneSpinStrategy.Fallback;
			return false;
		}

		// Token: 0x06002140 RID: 8512 RVA: 0x0000B544 File Offset: 0x00009744
		private bool TryGetSpinResult(int stageId, out WheelOfFortuneRewardType rewardType)
		{
			rewardType = WheelOfFortuneRewardType.Premium;
			return false;
		}

		// Token: 0x06002141 RID: 8513 RVA: 0x0000B54E File Offset: 0x0000974E
		private bool TryGetStageRewardProbabilities(int stageId, out Dictionary<WheelOfFortuneRewardType, float> probabilities)
		{
			probabilities = null;
			return false;
		}

		// Token: 0x06002142 RID: 8514 RVA: 0x0002907C File Offset: 0x0002727C
		private WheelOfFortuneRewardType SelectRewardTypeByProbability(Dictionary<WheelOfFortuneRewardType, float> probabilities)
		{
			return WheelOfFortuneRewardType.Premium;
		}

		// Token: 0x06002143 RID: 8515 RVA: 0x0000B554 File Offset: 0x00009754
		private void SetSpinAlertSeenOnLobbyButton()
		{
		}

		// Token: 0x06002144 RID: 8516 RVA: 0x0000B556 File Offset: 0x00009756
		public bool IsPreviouslyClosedByCollectionReward()
		{
			return false;
		}

		// Token: 0x06002145 RID: 8517 RVA: 0x0000B559 File Offset: 0x00009759
		public bool HasUnseenClaimableStage()
		{
			return false;
		}

		// Token: 0x06002146 RID: 8518 RVA: 0x0000B55C File Offset: 0x0000975C
		public bool IsThereAnyClaimableStage()
		{
			return false;
		}

		// Token: 0x06002147 RID: 8519 RVA: 0x0000B55F File Offset: 0x0000975F
		public string GetSegment()
		{
			return null;
		}

		// Token: 0x06002148 RID: 8520 RVA: 0x0000B562 File Offset: 0x00009762
		public void GiveStageReward(int stageIndex, int spinResultIndex)
		{
		}

		// Token: 0x06002149 RID: 8521 RVA: 0x00029094 File Offset: 0x00027294
		private DateTime ConvertToUtc(long time)
		{
			return default(DateTime);
		}

		// Token: 0x0600214A RID: 8522 RVA: 0x0000B564 File Offset: 0x00009764
		private void FetchCurrentEvent()
		{
		}

		// Token: 0x0600214B RID: 8523 RVA: 0x0000B566 File Offset: 0x00009766
		private void TryStartNewEvent(WheelOfFortuneInfoResponse wheelOfFortuneInfoResponse)
		{
		}

		// Token: 0x0600214C RID: 8524 RVA: 0x0000B568 File Offset: 0x00009768
		private void TryFetchCurrentEvent()
		{
		}

		// Token: 0x0600214D RID: 8525 RVA: 0x0000B56A File Offset: 0x0000976A
		public void MarkEventIntroducedEverInLifeTime()
		{
		}

		// Token: 0x0600214E RID: 8526 RVA: 0x0000B56C File Offset: 0x0000976C
		public bool ShouldShowAlertView()
		{
			return false;
		}

		// Token: 0x0600214F RID: 8527 RVA: 0x0000B56F File Offset: 0x0000976F
		public int GetStageIndexToShowOnLobbyButtonForIapUser()
		{
			return 0;
		}

		// Token: 0x06002150 RID: 8528 RVA: 0x0000B572 File Offset: 0x00009772
		public int GetStageIndexToShowOnLobbyButtonForAdRoasUser()
		{
			return 0;
		}

		// Token: 0x06002151 RID: 8529 RVA: 0x0000B575 File Offset: 0x00009775
		public bool ShouldShowNearCompletionReminder()
		{
			return false;
		}

		// Token: 0x06002152 RID: 8530 RVA: 0x0000B578 File Offset: 0x00009778
		public int GetRemainingProgressInCurrentStage()
		{
			return 0;
		}

		// Token: 0x06002153 RID: 8531 RVA: 0x0000B57B File Offset: 0x0000977B
		public void TrySetLastSeenLobbyButtonProgress()
		{
		}

		// Token: 0x06002154 RID: 8532 RVA: 0x0000B57D File Offset: 0x0000977D
		public void TrySetSpinAlertSeenOnLobbyButton()
		{
		}

		// Token: 0x06002155 RID: 8533 RVA: 0x0000B57F File Offset: 0x0000977F
		public bool ShouldShowCollectibleEarnAnimationOnLobbyReturn()
		{
			return false;
		}

		// Token: 0x06002156 RID: 8534 RVA: 0x0000B582 File Offset: 0x00009782
		private int GetLastSeenProgress()
		{
			return 0;
		}

		// Token: 0x06002157 RID: 8535 RVA: 0x0000B585 File Offset: 0x00009785
		private int GetFirstShownStageIndex()
		{
			return 0;
		}

		// Token: 0x06002158 RID: 8536 RVA: 0x0000B588 File Offset: 0x00009788
		private int GetFirstClaimableStageIndex()
		{
			return 0;
		}

		// Token: 0x06002159 RID: 8537 RVA: 0x0000B58B File Offset: 0x0000978B
		private int GetCurrentProgress()
		{
			return 0;
		}

		// Token: 0x0600215A RID: 8538 RVA: 0x0000B58E File Offset: 0x0000978E
		private bool IsProgressed()
		{
			return false;
		}

		// Token: 0x0600215B RID: 8539 RVA: 0x0000B591 File Offset: 0x00009791
		private int GetMaxProgress()
		{
			return 0;
		}

		// Token: 0x0600215C RID: 8540 RVA: 0x0000B594 File Offset: 0x00009794
		public int GetCurrentStageIndex()
		{
			return 0;
		}

		// Token: 0x0600215D RID: 8541 RVA: 0x0000B597 File Offset: 0x00009797
		private int GetStageByProgress(int progress)
		{
			return 0;
		}

		// Token: 0x0600215E RID: 8542 RVA: 0x0000B59A File Offset: 0x0000979A
		public int GetCurrentStageProgress()
		{
			return 0;
		}

		// Token: 0x0600215F RID: 8543 RVA: 0x0000B59D File Offset: 0x0000979D
		private int GetLastSeenStageProgress()
		{
			return 0;
		}

		// Token: 0x06002160 RID: 8544 RVA: 0x0000B5A0 File Offset: 0x000097A0
		public int GetLastSeenLobbyButtonProgress()
		{
			return 0;
		}

		// Token: 0x06002161 RID: 8545 RVA: 0x0000B5A3 File Offset: 0x000097A3
		private int CalculateStageProgress(int totalProgress)
		{
			return 0;
		}

		// Token: 0x06002162 RID: 8546 RVA: 0x0000B5A6 File Offset: 0x000097A6
		public int GetCurrentStageMaxProgress()
		{
			return 0;
		}

		// Token: 0x06002163 RID: 8547 RVA: 0x0000B5A9 File Offset: 0x000097A9
		public int GetLastSeenStageMaxProgress()
		{
			return 0;
		}

		// Token: 0x06002164 RID: 8548 RVA: 0x0000B5AC File Offset: 0x000097AC
		private List<WheelOfFortuneStageModel> GetStages()
		{
			return null;
		}

		// Token: 0x06002165 RID: 8549 RVA: 0x0000B5AF File Offset: 0x000097AF
		private WheelOfFortuneStageModel GetStageModel(int stageIndex)
		{
			return null;
		}

		// Token: 0x06002166 RID: 8550 RVA: 0x0000B5B2 File Offset: 0x000097B2
		public bool IsStageChanged()
		{
			return false;
		}

		// Token: 0x06002167 RID: 8551 RVA: 0x0000B5B5 File Offset: 0x000097B5
		private int GetLastSeenStageIndex()
		{
			return 0;
		}

		// Token: 0x06002168 RID: 8552 RVA: 0x0000B5B8 File Offset: 0x000097B8
		private int GetSpinResultIndex(int stageIndex)
		{
			return 0;
		}

		// Token: 0x06002169 RID: 8553 RVA: 0x000290AC File Offset: 0x000272AC
		private WheelOfFortuneSpinStrategy GetSpinStrategy(int stageIndex)
		{
			return WheelOfFortuneSpinStrategy.Fallback;
		}

		// Token: 0x0600216A RID: 8554 RVA: 0x0000B5BB File Offset: 0x000097BB
		private bool IsStageClaimed(int stageIndex)
		{
			return false;
		}

		// Token: 0x0600216B RID: 8555 RVA: 0x0000B5BE File Offset: 0x000097BE
		private bool IsLastStage(int stageIndex)
		{
			return false;
		}

		// Token: 0x0600216C RID: 8556 RVA: 0x0000B5C1 File Offset: 0x000097C1
		public void SetClosedByCollectionReward()
		{
		}

		// Token: 0x0600216D RID: 8557 RVA: 0x0000B5C3 File Offset: 0x000097C3
		public void ResetClosedByCollectionRewardValue()
		{
		}

		// Token: 0x0600216E RID: 8558 RVA: 0x0000B5C5 File Offset: 0x000097C5
		private bool IsStageLocked(WheelOfFortuneStageModel stageModel)
		{
			return false;
		}

		// Token: 0x0600216F RID: 8559 RVA: 0x0000B5C8 File Offset: 0x000097C8
		private bool IsStageClaimable(int stageIndex)
		{
			return false;
		}

		// Token: 0x06002170 RID: 8560 RVA: 0x0000B5CB File Offset: 0x000097CB
		private WheelOfFortuneConfigModel GetConfig()
		{
			return null;
		}

		// Token: 0x06002171 RID: 8561 RVA: 0x0000B5CE File Offset: 0x000097CE
		private List<RewardModel> GetStageRewards(WheelOfFortuneStageModel stageModel)
		{
			return null;
		}

		// Token: 0x06002172 RID: 8562 RVA: 0x0000B5D1 File Offset: 0x000097D1
		private RewardModel GetStageRewardAt(WheelOfFortuneStageModel stageModel, int index)
		{
			return null;
		}

		// Token: 0x06002173 RID: 8563 RVA: 0x0000B5D4 File Offset: 0x000097D4
		public void TryIncreaseProgress()
		{
		}

		// Token: 0x06002174 RID: 8564 RVA: 0x0000B5D6 File Offset: 0x000097D6
		public void TryIncreaseProgressWithLevel()
		{
		}

		// Token: 0x06002175 RID: 8565 RVA: 0x0000B5D8 File Offset: 0x000097D8
		public void TryIncreaseProgressWithAd()
		{
		}

		// Token: 0x06002176 RID: 8566 RVA: 0x0000B5DA File Offset: 0x000097DA
		public bool IsAdRoasUser()
		{
			return false;
		}

		// Token: 0x06002177 RID: 8567 RVA: 0x0000B5DD File Offset: 0x000097DD
		public bool IsIAPUser()
		{
			return false;
		}

		// Token: 0x06002178 RID: 8568 RVA: 0x0000B5E0 File Offset: 0x000097E0
		private bool IsEventActive()
		{
			return false;
		}

		// Token: 0x06002179 RID: 8569 RVA: 0x0000B5E3 File Offset: 0x000097E3
		private bool IsEligible()
		{
			return false;
		}

		// Token: 0x0600217A RID: 8570 RVA: 0x0000B5E6 File Offset: 0x000097E6
		public void TrySetLastSeenProgress()
		{
		}

		// Token: 0x0600217B RID: 8571 RVA: 0x0000B5E8 File Offset: 0x000097E8
		private void ResetSpinAlertSeenValue()
		{
		}

		// Token: 0x0600217C RID: 8572 RVA: 0x0000B5EA File Offset: 0x000097EA
		public bool ShouldShowFinishedClaimPopUp()
		{
			return false;
		}

		// Token: 0x0600217D RID: 8573 RVA: 0x0000B5ED File Offset: 0x000097ED
		public bool ShouldEventFinish()
		{
			return false;
		}

		// Token: 0x0600217E RID: 8574 RVA: 0x0000B5F0 File Offset: 0x000097F0
		public bool IsClaimedAndTimeIsUp()
		{
			return false;
		}

		// Token: 0x0600217F RID: 8575 RVA: 0x0000B5F3 File Offset: 0x000097F3
		private bool IsClaimed()
		{
			return false;
		}

		// Token: 0x06002180 RID: 8576 RVA: 0x000290C4 File Offset: 0x000272C4
		private WheelOfFortuneUserType GetUserTypeFromCache()
		{
			return (WheelOfFortuneUserType)0;
		}

		// Token: 0x06002181 RID: 8577 RVA: 0x0000B5F6 File Offset: 0x000097F6
		private void TryLoadBundleAssets()
		{
		}

		// Token: 0x06002182 RID: 8578 RVA: 0x0000B5F8 File Offset: 0x000097F8
		private bool IsPlayerLevelEnoughForBundleDownload()
		{
			return false;
		}

		// Token: 0x06002183 RID: 8579 RVA: 0x0000B5FB File Offset: 0x000097FB
		public void TryLoadBundles()
		{
		}

		// Token: 0x06002184 RID: 8580 RVA: 0x0000B5FD File Offset: 0x000097FD
		public bool IsAssetsAreLoaded()
		{
			return false;
		}

		// Token: 0x06002185 RID: 8581 RVA: 0x0000B600 File Offset: 0x00009800
		private bool IsAssetsDownloadedAndLoaded(string bundleName)
		{
			return false;
		}

		// Token: 0x06002186 RID: 8582 RVA: 0x0000B603 File Offset: 0x00009803
		public bool IsAssetsDownloaded()
		{
			return false;
		}

		// Token: 0x06002187 RID: 8583 RVA: 0x0000B606 File Offset: 0x00009806
		private void DownloadAndLoadAssets(string bundleName, int priority = 0)
		{
		}

		// Token: 0x06002188 RID: 8584 RVA: 0x0000B608 File Offset: 0x00009808
		private Sprite GetStageBackground(int stageIndex)
		{
			return null;
		}

		// Token: 0x06002189 RID: 8585 RVA: 0x0000B60B File Offset: 0x0000980B
		public WheelOfFortuneViewModel GetViewModel()
		{
			return null;
		}

		// Token: 0x0600218A RID: 8586 RVA: 0x0000B60E File Offset: 0x0000980E
		public bool IsLobbyShown()
		{
			return false;
		}

		// Token: 0x0600218B RID: 8587 RVA: 0x0000B611 File Offset: 0x00009811
		public bool IsLobbyGoingToBeShown()
		{
			return false;
		}

		// Token: 0x0600218C RID: 8588 RVA: 0x0000B614 File Offset: 0x00009814
		private void OnGrandAdConfigInitialized()
		{
		}

		// Token: 0x0600218D RID: 8589 RVA: 0x0000B616 File Offset: 0x00009816
		public bool CanGetScoreForMagicLab()
		{
			return false;
		}

		// Token: 0x040011B2 RID: 4530
		private const int downloadable_stage_count = 4;

		// Token: 0x040011B3 RID: 4531
		private WheelOfFortuneDataService _dataService;

		// Token: 0x040011B4 RID: 4532
		private WheelOfFortuneStateService _stateService;

		// Token: 0x040011B5 RID: 4533
		private WheelOfFortuneRemoteService _remoteService;

		// Token: 0x040011B6 RID: 4534
		private RemoteConfigs _remoteConfigs;

		// Token: 0x040011B7 RID: 4535
		private CustomUpdater _customUpdater;

		// Token: 0x040011B8 RID: 4536
		private IIntervalUpdate _intervalUpdateImplementation;

		// Token: 0x040011B9 RID: 4537
		private RewardService _rewardService;

		// Token: 0x040011BA RID: 4538
		private AdConfigService _adConfigService;

		// Token: 0x040011BB RID: 4539
		private IPlayerService _playerService;

		// Token: 0x040011BC RID: 4540
		private CollectionService _collectionService;

		// Token: 0x040011BD RID: 4541
		private NotificationService _notificationService;

		// Token: 0x040011BE RID: 4542
		private WheelOfFortuneViewModel _viewModel;

		// Token: 0x040011BF RID: 4543
		private LobbyEventsService _lobbyEventsService;

		// Token: 0x040011C0 RID: 4544
		private GameObject[] _loadedBundles;

		// Token: 0x040011C1 RID: 4545
		private Dictionary<string, Sprite> _loadedBackgroundSprites;

		// Token: 0x040011C2 RID: 4546
		private readonly MagicLabService _magicLabService;
	}
}
