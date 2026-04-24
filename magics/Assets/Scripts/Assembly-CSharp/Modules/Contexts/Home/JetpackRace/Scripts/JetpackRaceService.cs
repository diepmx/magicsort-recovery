using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Modules.Contexts.Application.Notification.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Contexts.Home.JetpackRace.Scripts.UI;
using Modules.Contexts.Home.MagicLab.Scripts;
using Modules.Contexts.Home.MagicStreakTournament.Scripts;
using Modules.Contexts.Home.UI.Common.Scripts.LobbyEventController;
using Modules.Infrastructure.Common.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.JetpackRace.Scripts
{
	// Token: 0x020009B6 RID: 2486
	public class JetpackRaceService : IRestartableService, IService, IInitializable, IDisposable, IIntervalUpdate, IDataInitializable, ILobbyShownService
	{
		// Token: 0x17000FAD RID: 4013
		// (get) Token: 0x060053B5 RID: 21429 RVA: 0x0001B5F7 File Offset: 0x000197F7
		public JetpackRaceStateService StateService
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000FAE RID: 4014
		// (get) Token: 0x060053B6 RID: 21430 RVA: 0x0001B5FA File Offset: 0x000197FA
		// (set) Token: 0x060053B7 RID: 21431 RVA: 0x0001B602 File Offset: 0x00019802
		public bool IsSynced { get; set; }

		// Token: 0x17000FAF RID: 4015
		// (get) Token: 0x060053B8 RID: 21432 RVA: 0x0001B60B File Offset: 0x0001980B
		// (set) Token: 0x060053B9 RID: 21433 RVA: 0x0001B613 File Offset: 0x00019813
		public int NotActiveStatusCode { get; set; }

		// Token: 0x17000FB0 RID: 4016
		// (get) Token: 0x060053BA RID: 21434 RVA: 0x0001B61C File Offset: 0x0001981C
		// (set) Token: 0x060053BB RID: 21435 RVA: 0x0001B624 File Offset: 0x00019824
		public bool IsNextRaceIsAvailable { get; set; }

		// Token: 0x17000FB1 RID: 4017
		// (get) Token: 0x060053BC RID: 21436 RVA: 0x0001B62D File Offset: 0x0001982D
		// (set) Token: 0x060053BD RID: 21437 RVA: 0x0001B635 File Offset: 0x00019835
		public JetpackRaceGetNextRaceEndTimeResponseModel JetpackRaceGetNextRaceEndTimeResponseModel { get; set; }

		// Token: 0x17000FB2 RID: 4018
		// (get) Token: 0x060053BE RID: 21438 RVA: 0x0001B63E File Offset: 0x0001983E
		// (set) Token: 0x060053BF RID: 21439 RVA: 0x0001B646 File Offset: 0x00019846
		public bool ForceShowedJoinPopUpForThisSession { get; private set; }

		// Token: 0x060053C0 RID: 21440 RVA: 0x0001B64F File Offset: 0x0001984F
		public JetpackRaceService(JetpackRaceDataService jetpackRaceDataService, JetpackRaceRemoteService jetpackRaceRemoteService, JetpackRaceStateService jetpackRaceStateService, CustomUpdater customUpdater, RemoteConfigs remoteConfigs, NotificationService notificationService, ProfileSpriteCacheService profileSpriteCacheService, MagicLabService magicLabService)
		{
		}

		// Token: 0x060053C1 RID: 21441 RVA: 0x0001B657 File Offset: 0x00019857
		public void Initialize()
		{
		}

		// Token: 0x060053C2 RID: 21442 RVA: 0x0001B659 File Offset: 0x00019859
		public void Dispose()
		{
		}

		// Token: 0x060053C3 RID: 21443 RVA: 0x0001B65B File Offset: 0x0001985B
		public void IntervalUpdate()
		{
		}

		// Token: 0x060053C4 RID: 21444 RVA: 0x0001B65D File Offset: 0x0001985D
		public void InitializeData()
		{
		}

		// Token: 0x060053C5 RID: 21445 RVA: 0x0001B65F File Offset: 0x0001985F
		private void TryFetchCurrentEvent()
		{
		}

		// Token: 0x060053C6 RID: 21446 RVA: 0x0001B661 File Offset: 0x00019861
		public Task<bool> Join()
		{
			return null;
		}

		// Token: 0x060053C7 RID: 21447 RVA: 0x0001B664 File Offset: 0x00019864
		public void SendGetRequest()
		{
		}

		// Token: 0x060053C8 RID: 21448 RVA: 0x0001B666 File Offset: 0x00019866
		private void GetRequest()
		{
		}

		// Token: 0x060053C9 RID: 21449 RVA: 0x0001B668 File Offset: 0x00019868
		private void SendGetNextRaceFinishTimeRequest()
		{
		}

		// Token: 0x060053CA RID: 21450 RVA: 0x0001B66A File Offset: 0x0001986A
		public void SendClaimRequest()
		{
		}

		// Token: 0x060053CB RID: 21451 RVA: 0x0001B66C File Offset: 0x0001986C
		private void ChangeTournamentCache(JetPackRaceResponseModel response)
		{
		}

		// Token: 0x060053CC RID: 21452 RVA: 0x0001B66E File Offset: 0x0001986E
		public bool IsEligibleForLimitlessLife()
		{
			return false;
		}

		// Token: 0x060053CD RID: 21453 RVA: 0x0001B671 File Offset: 0x00019871
		private void CacheProfileImages()
		{
		}

		// Token: 0x060053CE RID: 21454 RVA: 0x0001B673 File Offset: 0x00019873
		public List<JetpackRaceLeaderboardPlayerViewModel> GetViewModels()
		{
			return null;
		}

		// Token: 0x060053CF RID: 21455 RVA: 0x0001B676 File Offset: 0x00019876
		public List<JetpackRaceLeaderboardPlayerViewModel> GetLastSeenViewModels()
		{
			return null;
		}

		// Token: 0x060053D0 RID: 21456 RVA: 0x0001B679 File Offset: 0x00019879
		public List<JetpackRaceLeaderboardPlayerViewModel> GetLastSeenBannerViewModels()
		{
			return null;
		}

		// Token: 0x060053D1 RID: 21457 RVA: 0x0001B67C File Offset: 0x0001987C
		public int GetRemainingSeconds()
		{
			return 0;
		}

		// Token: 0x060053D2 RID: 21458 RVA: 0x0002A36C File Offset: 0x0002856C
		public DateTime GetEndDate()
		{
			return default(DateTime);
		}

		// Token: 0x060053D3 RID: 21459 RVA: 0x0001B67F File Offset: 0x0001987F
		public long GetStartTimeAsUnix()
		{
			return 0L;
		}

		// Token: 0x060053D4 RID: 21460 RVA: 0x0002A384 File Offset: 0x00028584
		public DateTime GetNextRaceEndDate()
		{
			return default(DateTime);
		}

		// Token: 0x060053D5 RID: 21461 RVA: 0x0001B683 File Offset: 0x00019883
		private void ScheduleLeaderboardFetchOnTimerEnd()
		{
		}

		// Token: 0x060053D6 RID: 21462 RVA: 0x0001B685 File Offset: 0x00019885
		public bool TryResetScore()
		{
			return false;
		}

		// Token: 0x060053D7 RID: 21463 RVA: 0x0001B688 File Offset: 0x00019888
		public bool TryIncreaseScore()
		{
			return false;
		}

		// Token: 0x060053D8 RID: 21464 RVA: 0x0001B68B File Offset: 0x0001988B
		public int GetScore()
		{
			return 0;
		}

		// Token: 0x060053D9 RID: 21465 RVA: 0x0001B68E File Offset: 0x0001988E
		public int GetLastSeenScore()
		{
			return 0;
		}

		// Token: 0x060053DA RID: 21466 RVA: 0x0001B691 File Offset: 0x00019891
		public bool IsScoreIncreasedSinceLastSeen()
		{
			return false;
		}

		// Token: 0x060053DB RID: 21467 RVA: 0x0001B694 File Offset: 0x00019894
		public bool ArePlayersScoreChanged()
		{
			return false;
		}

		// Token: 0x060053DC RID: 21468 RVA: 0x0001B697 File Offset: 0x00019897
		public void UpdateLastSeen()
		{
		}

		// Token: 0x060053DD RID: 21469 RVA: 0x0001B699 File Offset: 0x00019899
		public void UpdateLastSeenBanner()
		{
		}

		// Token: 0x060053DE RID: 21470 RVA: 0x0001B69B File Offset: 0x0001989B
		public bool IsPlayerReachedMaxScore()
		{
			return false;
		}

		// Token: 0x060053DF RID: 21471 RVA: 0x0001B69E File Offset: 0x0001989E
		public int GetMaxReachableScore()
		{
			return 0;
		}

		// Token: 0x060053E0 RID: 21472 RVA: 0x0001B6A1 File Offset: 0x000198A1
		public void MarkEventIntroduced()
		{
		}

		// Token: 0x060053E1 RID: 21473 RVA: 0x0001B6A3 File Offset: 0x000198A3
		public void ClaimLocally()
		{
		}

		// Token: 0x060053E2 RID: 21474 RVA: 0x0001B6A5 File Offset: 0x000198A5
		public List<RewardModel> GetPlayerRewards()
		{
			return null;
		}

		// Token: 0x060053E3 RID: 21475 RVA: 0x0001B6A8 File Offset: 0x000198A8
		public RewardModel GetRaceRewards()
		{
			return null;
		}

		// Token: 0x060053E4 RID: 21476 RVA: 0x0001B6AB File Offset: 0x000198AB
		public void TryMarkForceShowedJoinPopUpForSession()
		{
		}

		// Token: 0x060053E5 RID: 21477 RVA: 0x0001B6AD File Offset: 0x000198AD
		public string GetTournamentId()
		{
			return null;
		}

		// Token: 0x060053E6 RID: 21478 RVA: 0x0001B6B0 File Offset: 0x000198B0
		public int GetRank()
		{
			return 0;
		}

		// Token: 0x060053E7 RID: 21479 RVA: 0x0001B6B3 File Offset: 0x000198B3
		public bool DidPlayerWin()
		{
			return false;
		}

		// Token: 0x060053E8 RID: 21480 RVA: 0x0001B6B6 File Offset: 0x000198B6
		public int GetMaxScore()
		{
			return 0;
		}

		// Token: 0x060053E9 RID: 21481 RVA: 0x0001B6B9 File Offset: 0x000198B9
		public void IncreaseWinRecord()
		{
		}

		// Token: 0x060053EA RID: 21482 RVA: 0x0001B6BB File Offset: 0x000198BB
		public int GetWinRecord()
		{
			return 0;
		}

		// Token: 0x060053EB RID: 21483 RVA: 0x0001B6BE File Offset: 0x000198BE
		public bool IsPlayerFallDown()
		{
			return false;
		}

		// Token: 0x060053EC RID: 21484 RVA: 0x0001B6C1 File Offset: 0x000198C1
		public int LastScoreBeforeFallDown()
		{
			return 0;
		}

		// Token: 0x060053ED RID: 21485 RVA: 0x0001B6C4 File Offset: 0x000198C4
		public void OnJoinPopupOpened()
		{
		}

		// Token: 0x060053EE RID: 21486 RVA: 0x0001B6C6 File Offset: 0x000198C6
		public int GetLiveOpsStateForLevelEvent()
		{
			return 0;
		}

		// Token: 0x060053EF RID: 21487 RVA: 0x0001B6C9 File Offset: 0x000198C9
		public bool IsLobbyShown()
		{
			return false;
		}

		// Token: 0x060053F0 RID: 21488 RVA: 0x0001B6CC File Offset: 0x000198CC
		public bool IsLobbyGoingToBeShown()
		{
			return false;
		}

		// Token: 0x04003012 RID: 12306
		private JetpackRaceDataService _dataService;

		// Token: 0x04003013 RID: 12307
		private JetpackRaceRemoteService _remoteService;

		// Token: 0x04003014 RID: 12308
		private JetpackRaceStateService _stateService;

		// Token: 0x04003015 RID: 12309
		private MagicLabService _magicLabService;

		// Token: 0x04003016 RID: 12310
		private CustomUpdater _customUpdater;

		// Token: 0x04003017 RID: 12311
		private RemoteConfigs _remoteConfigs;

		// Token: 0x04003018 RID: 12312
		private NotificationService _notificationService;

		// Token: 0x04003019 RID: 12313
		private SecondTimer _secondTimer;

		// Token: 0x0400301A RID: 12314
		private ProfileSpriteCacheService _profileSpriteCacheService;

		// Token: 0x0400301B RID: 12315
		private bool _claimRequestedManuallyByUser;
	}
}
