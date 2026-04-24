using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Modules.Contexts.Application.Notification.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Contexts.Home.JetpackRaceWithStage.Scripts.UI;
using Modules.Contexts.Home.MagicLab.Scripts;
using Modules.Contexts.Home.MagicStreakTournament.Scripts;
using Modules.Contexts.Home.UI.Common.Scripts.LobbyEventController;
using Modules.Infrastructure.Common.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.JetpackRaceWithStage.Scripts
{
	// Token: 0x02000986 RID: 2438
	public class JetpackRaceWithStageService : IRestartableService, IService, IInitializable, IDisposable, IIntervalUpdate, IDataInitializable, ILobbyShownService
	{
		// Token: 0x17000F2D RID: 3885
		// (get) Token: 0x06005179 RID: 20857 RVA: 0x0001A9BB File Offset: 0x00018BBB
		public JetpackRaceWithStageStateService StateService
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000F2E RID: 3886
		// (get) Token: 0x0600517A RID: 20858 RVA: 0x0001A9BE File Offset: 0x00018BBE
		// (set) Token: 0x0600517B RID: 20859 RVA: 0x0001A9C6 File Offset: 0x00018BC6
		public bool IsSynced { get; set; }

		// Token: 0x17000F2F RID: 3887
		// (get) Token: 0x0600517C RID: 20860 RVA: 0x0001A9CF File Offset: 0x00018BCF
		// (set) Token: 0x0600517D RID: 20861 RVA: 0x0001A9D7 File Offset: 0x00018BD7
		public JetpackRaceWithStageGetNextRaceEndTimeResponseModel JetpackRaceWithStageGetNextRaceEndTimeResponseModel { get; set; }

		// Token: 0x17000F30 RID: 3888
		// (get) Token: 0x0600517E RID: 20862 RVA: 0x0001A9E0 File Offset: 0x00018BE0
		// (set) Token: 0x0600517F RID: 20863 RVA: 0x0001A9E8 File Offset: 0x00018BE8
		public bool ForceShowedJoinPopUpForThisSession { get; private set; }

		// Token: 0x06005180 RID: 20864 RVA: 0x0001A9F1 File Offset: 0x00018BF1
		public JetpackRaceWithStageService(JetpackRaceWithStageDataService jetpackRaceWithStageDataService, JetpackRaceWithStageRemoteService jetpackRaceWithStageRemoteService, JetpackRaceWithStageStateService jetpackRaceWithStageStateService, CustomUpdater customUpdater, RemoteConfigs remoteConfigs, NotificationService notificationService, ProfileSpriteCacheService profileSpriteCacheService, MagicLabService magicLabService, LobbyEventsService lobbyEventsService)
		{
		}

		// Token: 0x06005181 RID: 20865 RVA: 0x0001A9F9 File Offset: 0x00018BF9
		public void Initialize()
		{
		}

		// Token: 0x06005182 RID: 20866 RVA: 0x0001A9FB File Offset: 0x00018BFB
		public void Dispose()
		{
		}

		// Token: 0x06005183 RID: 20867 RVA: 0x0001A9FD File Offset: 0x00018BFD
		public void IntervalUpdate()
		{
		}

		// Token: 0x06005184 RID: 20868 RVA: 0x0001A9FF File Offset: 0x00018BFF
		public void InitializeData()
		{
		}

		// Token: 0x06005185 RID: 20869 RVA: 0x0001AA01 File Offset: 0x00018C01
		private void TryFetchCurrentEvent()
		{
		}

		// Token: 0x06005186 RID: 20870 RVA: 0x0001AA03 File Offset: 0x00018C03
		public Task<JoinResult> Join()
		{
			return null;
		}

		// Token: 0x06005187 RID: 20871 RVA: 0x0001AA06 File Offset: 0x00018C06
		public void SendGetRequest()
		{
		}

		// Token: 0x06005188 RID: 20872 RVA: 0x0001AA08 File Offset: 0x00018C08
		private Task GetRequest()
		{
			return null;
		}

		// Token: 0x06005189 RID: 20873 RVA: 0x0001AA0B File Offset: 0x00018C0B
		private Task SendGetNextRaceFinishTimeRequest()
		{
			return null;
		}

		// Token: 0x0600518A RID: 20874 RVA: 0x0001AA0E File Offset: 0x00018C0E
		public Task SendClaimRequest()
		{
			return null;
		}

		// Token: 0x0600518B RID: 20875 RVA: 0x0001AA11 File Offset: 0x00018C11
		private void TryIncreaseLastStageWinCount()
		{
		}

		// Token: 0x0600518C RID: 20876 RVA: 0x0001AA13 File Offset: 0x00018C13
		private void ChangeTournamentCache(JetpackRaceWithStageResponseModel response)
		{
		}

		// Token: 0x0600518D RID: 20877 RVA: 0x0001AA15 File Offset: 0x00018C15
		public bool IsEligibleForLimitlessLife()
		{
			return false;
		}

		// Token: 0x0600518E RID: 20878 RVA: 0x0001AA18 File Offset: 0x00018C18
		private void CacheProfileImages()
		{
		}

		// Token: 0x0600518F RID: 20879 RVA: 0x0001AA1A File Offset: 0x00018C1A
		public List<JetpackRaceWithStageLeaderboardPlayerViewModel> GetViewModels()
		{
			return null;
		}

		// Token: 0x06005190 RID: 20880 RVA: 0x0001AA1D File Offset: 0x00018C1D
		public int GetCurrentStage()
		{
			return 0;
		}

		// Token: 0x06005191 RID: 20881 RVA: 0x0001AA20 File Offset: 0x00018C20
		public List<JetpackRaceWithStageLeaderboardPlayerViewModel> GetLastSeenViewModels()
		{
			return null;
		}

		// Token: 0x06005192 RID: 20882 RVA: 0x0001AA23 File Offset: 0x00018C23
		public List<JetpackRaceWithStageLeaderboardPlayerViewModel> GetLastSeenBannerViewModels()
		{
			return null;
		}

		// Token: 0x06005193 RID: 20883 RVA: 0x0001AA26 File Offset: 0x00018C26
		public int GetRemainingSeconds()
		{
			return 0;
		}

		// Token: 0x06005194 RID: 20884 RVA: 0x0002A294 File Offset: 0x00028494
		public DateTime GetEndDate()
		{
			return default(DateTime);
		}

		// Token: 0x06005195 RID: 20885 RVA: 0x0001AA29 File Offset: 0x00018C29
		public long GetStartTimeAsUnix()
		{
			return 0L;
		}

		// Token: 0x06005196 RID: 20886 RVA: 0x0002A2AC File Offset: 0x000284AC
		public DateTime GetNextRaceEndDate()
		{
			return default(DateTime);
		}

		// Token: 0x06005197 RID: 20887 RVA: 0x0001AA2D File Offset: 0x00018C2D
		private void ScheduleLeaderboardFetchOnTimerEnd()
		{
		}

		// Token: 0x06005198 RID: 20888 RVA: 0x0001AA2F File Offset: 0x00018C2F
		public bool TryResetScore()
		{
			return false;
		}

		// Token: 0x06005199 RID: 20889 RVA: 0x0001AA32 File Offset: 0x00018C32
		public bool IsStreakDisabled()
		{
			return false;
		}

		// Token: 0x0600519A RID: 20890 RVA: 0x0001AA35 File Offset: 0x00018C35
		public bool ShouldShowStreakDisabledPopup()
		{
			return false;
		}

		// Token: 0x0600519B RID: 20891 RVA: 0x0001AA38 File Offset: 0x00018C38
		public bool TryIncreaseScore()
		{
			return false;
		}

		// Token: 0x0600519C RID: 20892 RVA: 0x0001AA3B File Offset: 0x00018C3B
		public int GetScore()
		{
			return 0;
		}

		// Token: 0x0600519D RID: 20893 RVA: 0x0001AA3E File Offset: 0x00018C3E
		public int GetLastSeenScore()
		{
			return 0;
		}

		// Token: 0x0600519E RID: 20894 RVA: 0x0001AA41 File Offset: 0x00018C41
		public bool IsScoreIncreasedSinceLastSeen()
		{
			return false;
		}

		// Token: 0x0600519F RID: 20895 RVA: 0x0001AA44 File Offset: 0x00018C44
		public bool ArePlayersScoreChanged()
		{
			return false;
		}

		// Token: 0x060051A0 RID: 20896 RVA: 0x0001AA47 File Offset: 0x00018C47
		public void UpdateLastSeen()
		{
		}

		// Token: 0x060051A1 RID: 20897 RVA: 0x0001AA49 File Offset: 0x00018C49
		public void UpdateLastSeenBanner()
		{
		}

		// Token: 0x060051A2 RID: 20898 RVA: 0x0001AA4B File Offset: 0x00018C4B
		public bool IsPlayerReachedMaxScore()
		{
			return false;
		}

		// Token: 0x060051A3 RID: 20899 RVA: 0x0001AA4E File Offset: 0x00018C4E
		public int GetMaxReachableScore()
		{
			return 0;
		}

		// Token: 0x060051A4 RID: 20900 RVA: 0x0001AA51 File Offset: 0x00018C51
		public void MarkEventIntroduced()
		{
		}

		// Token: 0x060051A5 RID: 20901 RVA: 0x0001AA53 File Offset: 0x00018C53
		public void ClaimLocally()
		{
		}

		// Token: 0x060051A6 RID: 20902 RVA: 0x0001AA55 File Offset: 0x00018C55
		public List<RewardModel> GetPlayerRewards()
		{
			return null;
		}

		// Token: 0x060051A7 RID: 20903 RVA: 0x0001AA58 File Offset: 0x00018C58
		public RewardModel GetRaceRewards()
		{
			return null;
		}

		// Token: 0x060051A8 RID: 20904 RVA: 0x0001AA5B File Offset: 0x00018C5B
		public bool CheckLastStageWinLimitExceeded()
		{
			return false;
		}

		// Token: 0x060051A9 RID: 20905 RVA: 0x0001AA5E File Offset: 0x00018C5E
		public RewardModel GetRewardModelByStage(int stage)
		{
			return null;
		}

		// Token: 0x060051AA RID: 20906 RVA: 0x0001AA61 File Offset: 0x00018C61
		private List<RewardModel> GetRewardsByStage(int stage)
		{
			return null;
		}

		// Token: 0x060051AB RID: 20907 RVA: 0x0001AA64 File Offset: 0x00018C64
		public void TryMarkForceShowedJoinPopUpForSession()
		{
		}

		// Token: 0x060051AC RID: 20908 RVA: 0x0001AA66 File Offset: 0x00018C66
		public string GetTournamentId()
		{
			return null;
		}

		// Token: 0x060051AD RID: 20909 RVA: 0x0001AA69 File Offset: 0x00018C69
		public string GetLeaderboardId()
		{
			return null;
		}

		// Token: 0x060051AE RID: 20910 RVA: 0x0001AA6C File Offset: 0x00018C6C
		public int GetRank()
		{
			return 0;
		}

		// Token: 0x060051AF RID: 20911 RVA: 0x0001AA6F File Offset: 0x00018C6F
		public bool DidPlayerWin()
		{
			return false;
		}

		// Token: 0x060051B0 RID: 20912 RVA: 0x0001AA72 File Offset: 0x00018C72
		public int GetMaxScore()
		{
			return 0;
		}

		// Token: 0x060051B1 RID: 20913 RVA: 0x0001AA75 File Offset: 0x00018C75
		public void IncreaseWinRecord()
		{
		}

		// Token: 0x060051B2 RID: 20914 RVA: 0x0001AA77 File Offset: 0x00018C77
		public int GetWinRecord()
		{
			return 0;
		}

		// Token: 0x060051B3 RID: 20915 RVA: 0x0001AA7A File Offset: 0x00018C7A
		public bool IsPlayerFallDown()
		{
			return false;
		}

		// Token: 0x060051B4 RID: 20916 RVA: 0x0001AA7D File Offset: 0x00018C7D
		public int LastScoreBeforeFallDown()
		{
			return 0;
		}

		// Token: 0x060051B5 RID: 20917 RVA: 0x0001AA80 File Offset: 0x00018C80
		public void OnJoinPopupOpened()
		{
		}

		// Token: 0x060051B6 RID: 20918 RVA: 0x0001AA82 File Offset: 0x00018C82
		public int GetLiveOpsStateForLevelEvent()
		{
			return 0;
		}

		// Token: 0x060051B7 RID: 20919 RVA: 0x0001AA85 File Offset: 0x00018C85
		public int GetMagicLabEventType()
		{
			return 0;
		}

		// Token: 0x060051B8 RID: 20920 RVA: 0x0001AA88 File Offset: 0x00018C88
		public bool IsLobbyShown()
		{
			return false;
		}

		// Token: 0x060051B9 RID: 20921 RVA: 0x0001AA8B File Offset: 0x00018C8B
		public bool IsLobbyGoingToBeShown()
		{
			return false;
		}

		// Token: 0x060051BA RID: 20922 RVA: 0x0001AA8E File Offset: 0x00018C8E
		private void ResetLastStageWinCount()
		{
		}

		// Token: 0x060051BB RID: 20923 RVA: 0x0001AA90 File Offset: 0x00018C90
		public void MarkStreakDisabledIntroduced()
		{
		}

		// Token: 0x060051BC RID: 20924 RVA: 0x0001AA92 File Offset: 0x00018C92
		public bool CanCloseJoinPopup()
		{
			return false;
		}

		// Token: 0x060051BD RID: 20925 RVA: 0x0001AA95 File Offset: 0x00018C95
		public string GetEventId()
		{
			return null;
		}

		// Token: 0x060051BE RID: 20926 RVA: 0x0002A2C4 File Offset: 0x000284C4
		private DateTime ConvertToUtc(long time)
		{
			return default(DateTime);
		}

		// Token: 0x060051BF RID: 20927 RVA: 0x0001AA98 File Offset: 0x00018C98
		public bool IsJoinPopupIntroduced()
		{
			return false;
		}

		// Token: 0x04002ED7 RID: 11991
		private JetpackRaceWithStageDataService _dataService;

		// Token: 0x04002ED8 RID: 11992
		private JetpackRaceWithStageRemoteService _remoteService;

		// Token: 0x04002ED9 RID: 11993
		private JetpackRaceWithStageStateService _stateService;

		// Token: 0x04002EDA RID: 11994
		private LobbyEventsService _lobbyEventsService;

		// Token: 0x04002EDB RID: 11995
		private MagicLabService _magicLabService;

		// Token: 0x04002EDC RID: 11996
		private CustomUpdater _customUpdater;

		// Token: 0x04002EDD RID: 11997
		private RemoteConfigs _remoteConfigs;

		// Token: 0x04002EDE RID: 11998
		private NotificationService _notificationService;

		// Token: 0x04002EDF RID: 11999
		private SecondTimer _secondTimer;

		// Token: 0x04002EE0 RID: 12000
		private ProfileSpriteCacheService _profileSpriteCacheService;

		// Token: 0x04002EE1 RID: 12001
		private bool _isClaimInProgress;

		// Token: 0x04002EE3 RID: 12003
		private const int NotActiveStatusCode = 425;
	}
}
