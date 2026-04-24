using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Modules.Contexts.Application.Notification.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Contexts.Home.MagicStreakTournament.Scripts;
using Modules.Contexts.Home.SkyJumpWithStage.Scripts.UI;
using Modules.Infrastructure.Common.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.SkyJumpWithStage.Scripts
{
	// Token: 0x0200067B RID: 1659
	public class SkyJumpWithStageService : IRestartableService, IService, IInitializable, IDisposable, IIntervalUpdate, IDataInitializable
	{
		// Token: 0x170008C7 RID: 2247
		// (get) Token: 0x060031DC RID: 12764 RVA: 0x00010778 File Offset: 0x0000E978
		public SkyJumpWithStageStateService StateService
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170008C8 RID: 2248
		// (get) Token: 0x060031DD RID: 12765 RVA: 0x0001077B File Offset: 0x0000E97B
		// (set) Token: 0x060031DE RID: 12766 RVA: 0x00010783 File Offset: 0x0000E983
		public int NotActiveStatusCode { get; set; }

		// Token: 0x170008C9 RID: 2249
		// (get) Token: 0x060031DF RID: 12767 RVA: 0x0001078C File Offset: 0x0000E98C
		// (set) Token: 0x060031E0 RID: 12768 RVA: 0x00010794 File Offset: 0x0000E994
		public bool IsNextRaceIsAvailable { get; set; }

		// Token: 0x170008CA RID: 2250
		// (get) Token: 0x060031E1 RID: 12769 RVA: 0x0001079D File Offset: 0x0000E99D
		// (set) Token: 0x060031E2 RID: 12770 RVA: 0x000107A5 File Offset: 0x0000E9A5
		public SkyJumpWithStageGetNextTournamentStartTimeResponseModel SkyJumpWithStageGetNextTournamentStartTimeResponseModel { get; set; }

		// Token: 0x170008CB RID: 2251
		// (get) Token: 0x060031E3 RID: 12771 RVA: 0x000107AE File Offset: 0x0000E9AE
		// (set) Token: 0x060031E4 RID: 12772 RVA: 0x000107B6 File Offset: 0x0000E9B6
		public bool ForceShowedJoinPopUpForThisSession { get; private set; }

		// Token: 0x060031E5 RID: 12773 RVA: 0x000107BF File Offset: 0x0000E9BF
		public SkyJumpWithStageService(SkyJumpWithStageDataService dataService, SkyJumpWithStageRemoteService remoteService, SkyJumpWithStageStateService stateService, CustomUpdater customUpdater, RemoteConfigs remoteConfigs, NotificationService notificationService, ProfileSpriteCacheService profileSpriteCacheService)
		{
		}

		// Token: 0x060031E6 RID: 12774 RVA: 0x000107C7 File Offset: 0x0000E9C7
		public void Initialize()
		{
		}

		// Token: 0x060031E7 RID: 12775 RVA: 0x000107C9 File Offset: 0x0000E9C9
		public void Dispose()
		{
		}

		// Token: 0x060031E8 RID: 12776 RVA: 0x000107CB File Offset: 0x0000E9CB
		public void IntervalUpdate()
		{
		}

		// Token: 0x060031E9 RID: 12777 RVA: 0x000107CD File Offset: 0x0000E9CD
		public void InitializeData()
		{
		}

		// Token: 0x060031EA RID: 12778 RVA: 0x000107CF File Offset: 0x0000E9CF
		private void TryFetchCurrentEvent()
		{
		}

		// Token: 0x060031EB RID: 12779 RVA: 0x000107D1 File Offset: 0x0000E9D1
		public Task<bool> Join()
		{
			return null;
		}

		// Token: 0x060031EC RID: 12780 RVA: 0x000107D4 File Offset: 0x0000E9D4
		public void SendGetRequest()
		{
		}

		// Token: 0x060031ED RID: 12781 RVA: 0x000107D6 File Offset: 0x0000E9D6
		private void GetRequest()
		{
		}

		// Token: 0x060031EE RID: 12782 RVA: 0x000107D8 File Offset: 0x0000E9D8
		private void SendGetNextTournamentStartTimeRequest()
		{
		}

		// Token: 0x060031EF RID: 12783 RVA: 0x000107DA File Offset: 0x0000E9DA
		public void SendClaimRequest()
		{
		}

		// Token: 0x060031F0 RID: 12784 RVA: 0x000107DC File Offset: 0x0000E9DC
		private void ChangeTournamentCache(SkyJumpWithStageResponseModel response)
		{
		}

		// Token: 0x060031F1 RID: 12785 RVA: 0x000107DE File Offset: 0x0000E9DE
		private void CacheProfileImages()
		{
		}

		// Token: 0x060031F2 RID: 12786 RVA: 0x000107E0 File Offset: 0x0000E9E0
		public List<SkyJumpWithStageLeaderboardPlayerViewModel> GetViewModelsForSearchAnimation()
		{
			return null;
		}

		// Token: 0x060031F3 RID: 12787 RVA: 0x000297E4 File Offset: 0x000279E4
		public ValueTuple<List<SkyJumpWithStageLeaderboardPlayerViewModel>, List<SkyJumpWithStageLeaderboardPlayerViewModel>> GetViewModelsInCurrentScore()
		{
			return default(ValueTuple<List<SkyJumpWithStageLeaderboardPlayerViewModel>, List<SkyJumpWithStageLeaderboardPlayerViewModel>>);
		}

		// Token: 0x060031F4 RID: 12788 RVA: 0x000297FC File Offset: 0x000279FC
		public ValueTuple<List<SkyJumpWithStageLeaderboardPlayerViewModel>, List<SkyJumpWithStageLeaderboardPlayerViewModel>> GetViewModelsInMaxScore()
		{
			return default(ValueTuple<List<SkyJumpWithStageLeaderboardPlayerViewModel>, List<SkyJumpWithStageLeaderboardPlayerViewModel>>);
		}

		// Token: 0x060031F5 RID: 12789 RVA: 0x00029814 File Offset: 0x00027A14
		public ValueTuple<List<SkyJumpWithStageLeaderboardPlayerViewModel>, List<SkyJumpWithStageLeaderboardPlayerViewModel>> GetViewModelsInPreviousScore()
		{
			return default(ValueTuple<List<SkyJumpWithStageLeaderboardPlayerViewModel>, List<SkyJumpWithStageLeaderboardPlayerViewModel>>);
		}

		// Token: 0x060031F6 RID: 12790 RVA: 0x000107E3 File Offset: 0x0000E9E3
		public List<SkyJumpWithStageLeaderboardPlayerViewModel> GetSharingRewardsWith()
		{
			return null;
		}

		// Token: 0x060031F7 RID: 12791 RVA: 0x0002982C File Offset: 0x00027A2C
		private ValueTuple<List<SkyJumpWithStageLeaderboardPlayerViewModel>, List<SkyJumpWithStageLeaderboardPlayerViewModel>> GetUsersInThisStep(int step)
		{
			return default(ValueTuple<List<SkyJumpWithStageLeaderboardPlayerViewModel>, List<SkyJumpWithStageLeaderboardPlayerViewModel>>);
		}

		// Token: 0x060031F8 RID: 12792 RVA: 0x000107E6 File Offset: 0x0000E9E6
		private SkyJumpWithStageLeaderboardPlayerViewModel GetViewModel(Dictionary<string, string> playerImages, string userId)
		{
			return null;
		}

		// Token: 0x060031F9 RID: 12793 RVA: 0x000107E9 File Offset: 0x0000E9E9
		public int GetRemainingSeconds()
		{
			return 0;
		}

		// Token: 0x060031FA RID: 12794 RVA: 0x00029844 File Offset: 0x00027A44
		public DateTime GetEndDate()
		{
			return default(DateTime);
		}

		// Token: 0x060031FB RID: 12795 RVA: 0x000107EC File Offset: 0x0000E9EC
		public long GetStartTimeAsUnix()
		{
			return 0L;
		}

		// Token: 0x060031FC RID: 12796 RVA: 0x000107F0 File Offset: 0x0000E9F0
		public long GetEndTimeAsUnix()
		{
			return 0L;
		}

		// Token: 0x060031FD RID: 12797 RVA: 0x0002985C File Offset: 0x00027A5C
		public DateTime GetNextTournamentStartTime()
		{
			return default(DateTime);
		}

		// Token: 0x060031FE RID: 12798 RVA: 0x00029874 File Offset: 0x00027A74
		public DateTime GetNextTournamentEndTime()
		{
			return default(DateTime);
		}

		// Token: 0x060031FF RID: 12799 RVA: 0x000107F4 File Offset: 0x0000E9F4
		private void ScheduleLeaderboardFetchOnTimerEnd()
		{
		}

		// Token: 0x06003200 RID: 12800 RVA: 0x000107F6 File Offset: 0x0000E9F6
		public bool TryFall()
		{
			return false;
		}

		// Token: 0x06003201 RID: 12801 RVA: 0x000107F9 File Offset: 0x0000E9F9
		public bool TryIncreaseScore()
		{
			return false;
		}

		// Token: 0x06003202 RID: 12802 RVA: 0x000107FC File Offset: 0x0000E9FC
		public int GetScore()
		{
			return 0;
		}

		// Token: 0x06003203 RID: 12803 RVA: 0x000107FF File Offset: 0x0000E9FF
		public int GetLastSeenScore()
		{
			return 0;
		}

		// Token: 0x06003204 RID: 12804 RVA: 0x00010802 File Offset: 0x0000EA02
		public bool IsScoreIncreasedSinceLastSeen()
		{
			return false;
		}

		// Token: 0x06003205 RID: 12805 RVA: 0x00010805 File Offset: 0x0000EA05
		public void UpdateLastSeen()
		{
		}

		// Token: 0x06003206 RID: 12806 RVA: 0x00010807 File Offset: 0x0000EA07
		public bool IsPlayerReachedMaxScore()
		{
			return false;
		}

		// Token: 0x06003207 RID: 12807 RVA: 0x0001080A File Offset: 0x0000EA0A
		public int GetMaxReachableScore()
		{
			return 0;
		}

		// Token: 0x06003208 RID: 12808 RVA: 0x0001080D File Offset: 0x0000EA0D
		public void MarkEventIntroduced()
		{
		}

		// Token: 0x06003209 RID: 12809 RVA: 0x0001080F File Offset: 0x0000EA0F
		public void ClaimLocally(bool didWin)
		{
		}

		// Token: 0x0600320A RID: 12810 RVA: 0x00010811 File Offset: 0x0000EA11
		public int GetWinnerCount()
		{
			return 0;
		}

		// Token: 0x0600320B RID: 12811 RVA: 0x00010814 File Offset: 0x0000EA14
		public int GetSharingRewardsWithUserCount()
		{
			return 0;
		}

		// Token: 0x0600320C RID: 12812 RVA: 0x00010817 File Offset: 0x0000EA17
		public RewardModel GetPlayerReward()
		{
			return null;
		}

		// Token: 0x0600320D RID: 12813 RVA: 0x0001081A File Offset: 0x0000EA1A
		public int GetCurrentStageRewardAmount()
		{
			return 0;
		}

		// Token: 0x0600320E RID: 12814 RVA: 0x0001081D File Offset: 0x0000EA1D
		public int GetStageRewardAmount(int stageIndex)
		{
			return 0;
		}

		// Token: 0x0600320F RID: 12815 RVA: 0x00010820 File Offset: 0x0000EA20
		public int GetCurrentStage()
		{
			return 0;
		}

		// Token: 0x06003210 RID: 12816 RVA: 0x00010823 File Offset: 0x0000EA23
		public int GetStageStepCount(int stageIndex)
		{
			return 0;
		}

		// Token: 0x06003211 RID: 12817 RVA: 0x00010826 File Offset: 0x0000EA26
		public int GetCurrentStageStepCount()
		{
			return 0;
		}

		// Token: 0x06003212 RID: 12818 RVA: 0x00010829 File Offset: 0x0000EA29
		public void TryMarkForceShowedJoinPopUpForSession()
		{
		}

		// Token: 0x06003213 RID: 12819 RVA: 0x0001082B File Offset: 0x0000EA2B
		public string GetTournamentId()
		{
			return null;
		}

		// Token: 0x06003214 RID: 12820 RVA: 0x0001082E File Offset: 0x0000EA2E
		public bool DidPlayerWin()
		{
			return false;
		}

		// Token: 0x06003215 RID: 12821 RVA: 0x00010831 File Offset: 0x0000EA31
		public bool DidPlayerLost()
		{
			return false;
		}

		// Token: 0x06003216 RID: 12822 RVA: 0x00010834 File Offset: 0x0000EA34
		public bool DidPlayerFallDown()
		{
			return false;
		}

		// Token: 0x06003217 RID: 12823 RVA: 0x00010837 File Offset: 0x0000EA37
		public int GetUserCountInStep(int step)
		{
			return 0;
		}

		// Token: 0x06003218 RID: 12824 RVA: 0x0001083A File Offset: 0x0000EA3A
		public int GetMaxScoreReached()
		{
			return 0;
		}

		// Token: 0x06003219 RID: 12825 RVA: 0x0001083D File Offset: 0x0000EA3D
		public void IncreaseWinRecord()
		{
		}

		// Token: 0x0600321A RID: 12826 RVA: 0x0001083F File Offset: 0x0000EA3F
		public int GetWinRecord()
		{
			return 0;
		}

		// Token: 0x0600321B RID: 12827 RVA: 0x00010842 File Offset: 0x0000EA42
		public void OnJoinPopupOpened()
		{
		}

		// Token: 0x0600321C RID: 12828 RVA: 0x00010844 File Offset: 0x0000EA44
		public int GetLiveOpsStateForLevelEvent()
		{
			return 0;
		}

		// Token: 0x0600321D RID: 12829 RVA: 0x00010847 File Offset: 0x0000EA47
		private bool IsNextStageIsAvailable(SkyJumpWithStageResponseModel response)
		{
			return false;
		}

		// Token: 0x04001C2E RID: 7214
		private SkyJumpWithStageDataService _dataService;

		// Token: 0x04001C2F RID: 7215
		private SkyJumpWithStageRemoteService _remoteService;

		// Token: 0x04001C30 RID: 7216
		private SkyJumpWithStageStateService _stateService;

		// Token: 0x04001C31 RID: 7217
		private CustomUpdater _customUpdater;

		// Token: 0x04001C32 RID: 7218
		private RemoteConfigs _remoteConfigs;

		// Token: 0x04001C33 RID: 7219
		private NotificationService _notificationService;

		// Token: 0x04001C34 RID: 7220
		private SecondTimer _secondTimer;

		// Token: 0x04001C35 RID: 7221
		private ProfileSpriteCacheService _profileSpriteCacheService;

		// Token: 0x04001C36 RID: 7222
		private bool _claimRequestedManuallyByUser;
	}
}
