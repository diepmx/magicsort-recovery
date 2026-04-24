using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Modules.Contexts.Application.Notification.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Contexts.Home.MagicStreakTournament.Scripts;
using Modules.Contexts.Home.SkyJump.Scripts.UI;
using Modules.Infrastructure.Common.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.SkyJump.Scripts
{
	// Token: 0x020006B2 RID: 1714
	public class SkyJumpService : IRestartableService, IService, IInitializable, IDisposable, IIntervalUpdate, IDataInitializable
	{
		// Token: 0x1700097F RID: 2431
		// (get) Token: 0x060034BB RID: 13499 RVA: 0x000117EC File Offset: 0x0000F9EC
		public SkyJumpStateService StateService
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000980 RID: 2432
		// (get) Token: 0x060034BC RID: 13500 RVA: 0x000117EF File Offset: 0x0000F9EF
		// (set) Token: 0x060034BD RID: 13501 RVA: 0x000117F7 File Offset: 0x0000F9F7
		public int NotActiveStatusCode { get; set; }

		// Token: 0x17000981 RID: 2433
		// (get) Token: 0x060034BE RID: 13502 RVA: 0x00011800 File Offset: 0x0000FA00
		// (set) Token: 0x060034BF RID: 13503 RVA: 0x00011808 File Offset: 0x0000FA08
		public bool IsNextRaceIsAvailable { get; set; }

		// Token: 0x17000982 RID: 2434
		// (get) Token: 0x060034C0 RID: 13504 RVA: 0x00011811 File Offset: 0x0000FA11
		// (set) Token: 0x060034C1 RID: 13505 RVA: 0x00011819 File Offset: 0x0000FA19
		public SkyJumpGetNextTournamentStartTimeResponseModel SkyJumpGetNextTournamentStartTimeResponseModel { get; set; }

		// Token: 0x17000983 RID: 2435
		// (get) Token: 0x060034C2 RID: 13506 RVA: 0x00011822 File Offset: 0x0000FA22
		// (set) Token: 0x060034C3 RID: 13507 RVA: 0x0001182A File Offset: 0x0000FA2A
		public bool ForceShowedJoinPopUpForThisSession { get; private set; }

		// Token: 0x060034C4 RID: 13508 RVA: 0x00011833 File Offset: 0x0000FA33
		public SkyJumpService(SkyJumpDataService dataService, SkyJumpRemoteService remoteService, SkyJumpStateService stateService, CustomUpdater customUpdater, RemoteConfigs remoteConfigs, NotificationService notificationService, ProfileSpriteCacheService profileSpriteCacheService)
		{
		}

		// Token: 0x060034C5 RID: 13509 RVA: 0x0001183B File Offset: 0x0000FA3B
		public void Initialize()
		{
		}

		// Token: 0x060034C6 RID: 13510 RVA: 0x0001183D File Offset: 0x0000FA3D
		public void Dispose()
		{
		}

		// Token: 0x060034C7 RID: 13511 RVA: 0x0001183F File Offset: 0x0000FA3F
		public void IntervalUpdate()
		{
		}

		// Token: 0x060034C8 RID: 13512 RVA: 0x00011841 File Offset: 0x0000FA41
		public void InitializeData()
		{
		}

		// Token: 0x060034C9 RID: 13513 RVA: 0x00011843 File Offset: 0x0000FA43
		private void TryFetchCurrentEvent()
		{
		}

		// Token: 0x060034CA RID: 13514 RVA: 0x00011845 File Offset: 0x0000FA45
		public Task<bool> Join()
		{
			return null;
		}

		// Token: 0x060034CB RID: 13515 RVA: 0x00011848 File Offset: 0x0000FA48
		public void SendGetRequest()
		{
		}

		// Token: 0x060034CC RID: 13516 RVA: 0x0001184A File Offset: 0x0000FA4A
		private void GetRequest()
		{
		}

		// Token: 0x060034CD RID: 13517 RVA: 0x0001184C File Offset: 0x0000FA4C
		private void SendGetNextTournamentStartTimeRequest()
		{
		}

		// Token: 0x060034CE RID: 13518 RVA: 0x0001184E File Offset: 0x0000FA4E
		public void SendClaimRequest()
		{
		}

		// Token: 0x060034CF RID: 13519 RVA: 0x00011850 File Offset: 0x0000FA50
		private void ChangeTournamentCache(SkyJumpResponseModel response)
		{
		}

		// Token: 0x060034D0 RID: 13520 RVA: 0x00011852 File Offset: 0x0000FA52
		private void CacheProfileImages()
		{
		}

		// Token: 0x060034D1 RID: 13521 RVA: 0x00011854 File Offset: 0x0000FA54
		public List<SkyJumpLeaderboardPlayerViewModel> GetViewModelsForSearchAnimation()
		{
			return null;
		}

		// Token: 0x060034D2 RID: 13522 RVA: 0x00029904 File Offset: 0x00027B04
		public ValueTuple<List<SkyJumpLeaderboardPlayerViewModel>, List<SkyJumpLeaderboardPlayerViewModel>> GetViewModelsInCurrentScore()
		{
			return default(ValueTuple<List<SkyJumpLeaderboardPlayerViewModel>, List<SkyJumpLeaderboardPlayerViewModel>>);
		}

		// Token: 0x060034D3 RID: 13523 RVA: 0x0002991C File Offset: 0x00027B1C
		public ValueTuple<List<SkyJumpLeaderboardPlayerViewModel>, List<SkyJumpLeaderboardPlayerViewModel>> GetViewModelsInMaxScore()
		{
			return default(ValueTuple<List<SkyJumpLeaderboardPlayerViewModel>, List<SkyJumpLeaderboardPlayerViewModel>>);
		}

		// Token: 0x060034D4 RID: 13524 RVA: 0x00029934 File Offset: 0x00027B34
		public ValueTuple<List<SkyJumpLeaderboardPlayerViewModel>, List<SkyJumpLeaderboardPlayerViewModel>> GetViewModelsInPreviousScore()
		{
			return default(ValueTuple<List<SkyJumpLeaderboardPlayerViewModel>, List<SkyJumpLeaderboardPlayerViewModel>>);
		}

		// Token: 0x060034D5 RID: 13525 RVA: 0x00011857 File Offset: 0x0000FA57
		public List<SkyJumpLeaderboardPlayerViewModel> GetSharingRewardsWith()
		{
			return null;
		}

		// Token: 0x060034D6 RID: 13526 RVA: 0x0002994C File Offset: 0x00027B4C
		private ValueTuple<List<SkyJumpLeaderboardPlayerViewModel>, List<SkyJumpLeaderboardPlayerViewModel>> GetUsersInThisStep(int step)
		{
			return default(ValueTuple<List<SkyJumpLeaderboardPlayerViewModel>, List<SkyJumpLeaderboardPlayerViewModel>>);
		}

		// Token: 0x060034D7 RID: 13527 RVA: 0x0001185A File Offset: 0x0000FA5A
		private SkyJumpLeaderboardPlayerViewModel GetViewModel(Dictionary<string, string> playerImages, string userId)
		{
			return null;
		}

		// Token: 0x060034D8 RID: 13528 RVA: 0x0001185D File Offset: 0x0000FA5D
		public SkyJumpCacheModel GetCachedModel()
		{
			return null;
		}

		// Token: 0x060034D9 RID: 13529 RVA: 0x00011860 File Offset: 0x0000FA60
		public int GetRemainingSeconds()
		{
			return 0;
		}

		// Token: 0x060034DA RID: 13530 RVA: 0x00029964 File Offset: 0x00027B64
		public DateTime GetEndDate()
		{
			return default(DateTime);
		}

		// Token: 0x060034DB RID: 13531 RVA: 0x00011863 File Offset: 0x0000FA63
		public long GetStartTimeAsUnix()
		{
			return 0L;
		}

		// Token: 0x060034DC RID: 13532 RVA: 0x00011867 File Offset: 0x0000FA67
		public long GetEndTimeAsUnix()
		{
			return 0L;
		}

		// Token: 0x060034DD RID: 13533 RVA: 0x0002997C File Offset: 0x00027B7C
		public DateTime GetNextTournamentStartTime()
		{
			return default(DateTime);
		}

		// Token: 0x060034DE RID: 13534 RVA: 0x00029994 File Offset: 0x00027B94
		public DateTime GetNextTournamentEndTime()
		{
			return default(DateTime);
		}

		// Token: 0x060034DF RID: 13535 RVA: 0x0001186B File Offset: 0x0000FA6B
		private void ScheduleLeaderboardFetchOnTimerEnd()
		{
		}

		// Token: 0x060034E0 RID: 13536 RVA: 0x0001186D File Offset: 0x0000FA6D
		public bool TryFall()
		{
			return false;
		}

		// Token: 0x060034E1 RID: 13537 RVA: 0x00011870 File Offset: 0x0000FA70
		public bool TryIncreaseScore()
		{
			return false;
		}

		// Token: 0x060034E2 RID: 13538 RVA: 0x00011873 File Offset: 0x0000FA73
		public int GetScore()
		{
			return 0;
		}

		// Token: 0x060034E3 RID: 13539 RVA: 0x00011876 File Offset: 0x0000FA76
		public int GetLastSeenScore()
		{
			return 0;
		}

		// Token: 0x060034E4 RID: 13540 RVA: 0x00011879 File Offset: 0x0000FA79
		public bool IsScoreIncreasedSinceLastSeen()
		{
			return false;
		}

		// Token: 0x060034E5 RID: 13541 RVA: 0x0001187C File Offset: 0x0000FA7C
		public void UpdateLastSeen()
		{
		}

		// Token: 0x060034E6 RID: 13542 RVA: 0x0001187E File Offset: 0x0000FA7E
		public bool IsPlayerReachedMaxScore()
		{
			return false;
		}

		// Token: 0x060034E7 RID: 13543 RVA: 0x00011881 File Offset: 0x0000FA81
		public int GetMaxReachableScore()
		{
			return 0;
		}

		// Token: 0x060034E8 RID: 13544 RVA: 0x00011884 File Offset: 0x0000FA84
		public void MarkEventIntroduced()
		{
		}

		// Token: 0x060034E9 RID: 13545 RVA: 0x00011886 File Offset: 0x0000FA86
		public void ClaimLocally(bool didWin)
		{
		}

		// Token: 0x060034EA RID: 13546 RVA: 0x00011888 File Offset: 0x0000FA88
		public int GetWinnerCount()
		{
			return 0;
		}

		// Token: 0x060034EB RID: 13547 RVA: 0x0001188B File Offset: 0x0000FA8B
		public int GetSharingRewardsWithUserCount()
		{
			return 0;
		}

		// Token: 0x060034EC RID: 13548 RVA: 0x0001188E File Offset: 0x0000FA8E
		public RewardModel GetPlayerReward()
		{
			return null;
		}

		// Token: 0x060034ED RID: 13549 RVA: 0x00011891 File Offset: 0x0000FA91
		public void TryMarkForceShowedJoinPopUpForSession()
		{
		}

		// Token: 0x060034EE RID: 13550 RVA: 0x00011893 File Offset: 0x0000FA93
		public string GetTournamentId()
		{
			return null;
		}

		// Token: 0x060034EF RID: 13551 RVA: 0x00011896 File Offset: 0x0000FA96
		public bool DidPlayerWin()
		{
			return false;
		}

		// Token: 0x060034F0 RID: 13552 RVA: 0x00011899 File Offset: 0x0000FA99
		public bool DidPlayerLost()
		{
			return false;
		}

		// Token: 0x060034F1 RID: 13553 RVA: 0x0001189C File Offset: 0x0000FA9C
		public bool DidPlayerFallDown()
		{
			return false;
		}

		// Token: 0x060034F2 RID: 13554 RVA: 0x0001189F File Offset: 0x0000FA9F
		public int GetUserCountInStep(int step)
		{
			return 0;
		}

		// Token: 0x060034F3 RID: 13555 RVA: 0x000118A2 File Offset: 0x0000FAA2
		public int GetMaxScoreReached()
		{
			return 0;
		}

		// Token: 0x060034F4 RID: 13556 RVA: 0x000118A5 File Offset: 0x0000FAA5
		public void IncreaseWinRecord()
		{
		}

		// Token: 0x060034F5 RID: 13557 RVA: 0x000118A7 File Offset: 0x0000FAA7
		public int GetWinRecord()
		{
			return 0;
		}

		// Token: 0x060034F6 RID: 13558 RVA: 0x000118AA File Offset: 0x0000FAAA
		public void OnJoinPopupOpened()
		{
		}

		// Token: 0x060034F7 RID: 13559 RVA: 0x000118AC File Offset: 0x0000FAAC
		public int GetLiveOpsStateForLevelEvent()
		{
			return 0;
		}

		// Token: 0x04001DB8 RID: 7608
		private SkyJumpDataService _dataService;

		// Token: 0x04001DB9 RID: 7609
		private SkyJumpRemoteService _remoteService;

		// Token: 0x04001DBA RID: 7610
		private SkyJumpStateService _stateService;

		// Token: 0x04001DBB RID: 7611
		private CustomUpdater _customUpdater;

		// Token: 0x04001DBC RID: 7612
		private RemoteConfigs _remoteConfigs;

		// Token: 0x04001DBD RID: 7613
		private NotificationService _notificationService;

		// Token: 0x04001DBE RID: 7614
		private SecondTimer _secondTimer;

		// Token: 0x04001DBF RID: 7615
		private ProfileSpriteCacheService _profileSpriteCacheService;

		// Token: 0x04001DC0 RID: 7616
		private bool _claimRequestedManuallyByUser;
	}
}
