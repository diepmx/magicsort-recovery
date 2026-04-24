using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Modules.Contexts.Application.Inventory.Scripts;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Contexts.Home.MagicPass.Scripts;
using Modules.Contexts.Home.Teams.Scripts.UI.FreeLives;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Network.Socketv2;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x0200053B RID: 1339
	public class TeamsService : IDataInitializable, IRestartableService, IService, IInitializable, IDisposable, IIntervalUpdate, ILateLoginService
	{
		// Token: 0x1700074D RID: 1869
		// (get) Token: 0x06002851 RID: 10321 RVA: 0x0000DBCC File Offset: 0x0000BDCC
		public bool IsUserInTeam
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700074E RID: 1870
		// (get) Token: 0x06002852 RID: 10322 RVA: 0x0000DBCF File Offset: 0x0000BDCF
		// (set) Token: 0x06002853 RID: 10323 RVA: 0x0000DBD7 File Offset: 0x0000BDD7
		public TeamViewModel UserTeamModel { get; private set; }

		// Token: 0x1700074F RID: 1871
		// (get) Token: 0x06002854 RID: 10324 RVA: 0x0000DBE0 File Offset: 0x0000BDE0
		// (set) Token: 0x06002855 RID: 10325 RVA: 0x0000DBE8 File Offset: 0x0000BDE8
		public TeamServiceState State { get; private set; }

		// Token: 0x17000750 RID: 1872
		// (get) Token: 0x06002856 RID: 10326 RVA: 0x0000DBF1 File Offset: 0x0000BDF1
		public bool CanRequestHelp
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000751 RID: 1873
		// (get) Token: 0x06002857 RID: 10327 RVA: 0x0000DBF4 File Offset: 0x0000BDF4
		public long HelpRequestRemainingTime
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x17000752 RID: 1874
		// (get) Token: 0x06002858 RID: 10328 RVA: 0x0000DBF8 File Offset: 0x0000BDF8
		// (set) Token: 0x06002859 RID: 10329 RVA: 0x0000DC00 File Offset: 0x0000BE00
		public string UserImageUrl { get; private set; }

		// Token: 0x17000753 RID: 1875
		// (get) Token: 0x0600285A RID: 10330 RVA: 0x0000DC09 File Offset: 0x0000BE09
		// (set) Token: 0x0600285B RID: 10331 RVA: 0x0000DC11 File Offset: 0x0000BE11
		public MemberRole UserRole { get; private set; }

		// Token: 0x17000754 RID: 1876
		// (get) Token: 0x0600285C RID: 10332 RVA: 0x0000DC1A File Offset: 0x0000BE1A
		// (set) Token: 0x0600285D RID: 10333 RVA: 0x0000DC22 File Offset: 0x0000BE22
		public long RequestCount { get; private set; }

		// Token: 0x17000755 RID: 1877
		// (get) Token: 0x0600285E RID: 10334 RVA: 0x0000DC2B File Offset: 0x0000BE2B
		public long CardRequestRemainingTime
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x17000756 RID: 1878
		// (get) Token: 0x0600285F RID: 10335 RVA: 0x0000DC2F File Offset: 0x0000BE2F
		// (set) Token: 0x06002860 RID: 10336 RVA: 0x0000DC37 File Offset: 0x0000BE37
		public DateTime CardRequestCooldownEndDate { get; private set; }

		// Token: 0x17000757 RID: 1879
		// (get) Token: 0x06002861 RID: 10337 RVA: 0x0000DC40 File Offset: 0x0000BE40
		public bool CanRequestCard
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000758 RID: 1880
		// (get) Token: 0x06002862 RID: 10338 RVA: 0x0000DC43 File Offset: 0x0000BE43
		// (set) Token: 0x06002863 RID: 10339 RVA: 0x0000DC4B File Offset: 0x0000BE4B
		public long SentCardCount { get; private set; }

		// Token: 0x17000759 RID: 1881
		// (get) Token: 0x06002864 RID: 10340 RVA: 0x0000DC54 File Offset: 0x0000BE54
		// (set) Token: 0x06002865 RID: 10341 RVA: 0x0000DC5C File Offset: 0x0000BE5C
		public List<TeamViewModel> SuggestedTeams { get; private set; }

		// Token: 0x1700075A RID: 1882
		// (get) Token: 0x06002866 RID: 10342 RVA: 0x0000DC65 File Offset: 0x0000BE65
		// (set) Token: 0x06002867 RID: 10343 RVA: 0x0000DC6D File Offset: 0x0000BE6D
		public int MinLevelDeltaStep { get; private set; }

		// Token: 0x14000044 RID: 68
		// (add) Token: 0x06002868 RID: 10344 RVA: 0x0000DC76 File Offset: 0x0000BE76
		// (remove) Token: 0x06002869 RID: 10345 RVA: 0x0000DC78 File Offset: 0x0000BE78
		public event Action OnTeamServiceStateUpdated
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x14000045 RID: 69
		// (add) Token: 0x0600286A RID: 10346 RVA: 0x0000DC7A File Offset: 0x0000BE7A
		// (remove) Token: 0x0600286B RID: 10347 RVA: 0x0000DC7C File Offset: 0x0000BE7C
		public event Action OnUserTeamDataUpdated
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x14000046 RID: 70
		// (add) Token: 0x0600286C RID: 10348 RVA: 0x0000DC7E File Offset: 0x0000BE7E
		// (remove) Token: 0x0600286D RID: 10349 RVA: 0x0000DC80 File Offset: 0x0000BE80
		public event Action OnUserHelpRequestUpdated
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x14000047 RID: 71
		// (add) Token: 0x0600286E RID: 10350 RVA: 0x0000DC82 File Offset: 0x0000BE82
		// (remove) Token: 0x0600286F RID: 10351 RVA: 0x0000DC84 File Offset: 0x0000BE84
		public event Action OnUserJoinedTeams
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x14000048 RID: 72
		// (add) Token: 0x06002870 RID: 10352 RVA: 0x0000DC86 File Offset: 0x0000BE86
		// (remove) Token: 0x06002871 RID: 10353 RVA: 0x0000DC88 File Offset: 0x0000BE88
		public event Action OnRequestCountUpdated
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x14000049 RID: 73
		// (add) Token: 0x06002872 RID: 10354 RVA: 0x0000DC8A File Offset: 0x0000BE8A
		// (remove) Token: 0x06002873 RID: 10355 RVA: 0x0000DC8C File Offset: 0x0000BE8C
		public event Action OnFreeLivesUpdated
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x1400004A RID: 74
		// (add) Token: 0x06002874 RID: 10356 RVA: 0x0000DC8E File Offset: 0x0000BE8E
		// (remove) Token: 0x06002875 RID: 10357 RVA: 0x0000DC90 File Offset: 0x0000BE90
		public event Action<string, string> OnLifeClaimed
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x1400004B RID: 75
		// (add) Token: 0x06002876 RID: 10358 RVA: 0x0000DC92 File Offset: 0x0000BE92
		// (remove) Token: 0x06002877 RID: 10359 RVA: 0x0000DC94 File Offset: 0x0000BE94
		public event Action OnCardRequestCooldownUpdated
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x1400004C RID: 76
		// (add) Token: 0x06002878 RID: 10360 RVA: 0x0000DC96 File Offset: 0x0000BE96
		// (remove) Token: 0x06002879 RID: 10361 RVA: 0x0000DC98 File Offset: 0x0000BE98
		public event Action OnSentCardCountUpdated
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x0600287A RID: 10362 RVA: 0x0000DC9A File Offset: 0x0000BE9A
		public TeamsService(RemoteConfigs remoteConfigs, IPlayerService playerService, TeamsRemoteService remoteService, InventoryService inventoryService, TeamsDataService dataService, CustomUpdater customUpdater, WebSocketManager webSocketManager, MagicPassService magicPassService)
		{
		}

		// Token: 0x0600287B RID: 10363 RVA: 0x0000DCA2 File Offset: 0x0000BEA2
		public void TryFetchCurrentState()
		{
		}

		// Token: 0x0600287C RID: 10364 RVA: 0x0000DCA4 File Offset: 0x0000BEA4
		public Task RefreshUserTeamData()
		{
			return null;
		}

		// Token: 0x0600287D RID: 10365 RVA: 0x0000DCA7 File Offset: 0x0000BEA7
		public void Initialize()
		{
		}

		// Token: 0x0600287E RID: 10366 RVA: 0x0000DCA9 File Offset: 0x0000BEA9
		public void InitializeData()
		{
		}

		// Token: 0x0600287F RID: 10367 RVA: 0x0000DCAB File Offset: 0x0000BEAB
		public void Dispose()
		{
		}

		// Token: 0x06002880 RID: 10368 RVA: 0x0000DCAD File Offset: 0x0000BEAD
		private void OnLevelWin()
		{
		}

		// Token: 0x06002881 RID: 10369 RVA: 0x0000DCAF File Offset: 0x0000BEAF
		public bool IsEnabled()
		{
			return false;
		}

		// Token: 0x06002882 RID: 10370 RVA: 0x0000DCB2 File Offset: 0x0000BEB2
		public int GetTeamsUnlockLevel()
		{
			return 0;
		}

		// Token: 0x06002883 RID: 10371 RVA: 0x0000DCB5 File Offset: 0x0000BEB5
		public int GetTeamCapacity()
		{
			return 0;
		}

		// Token: 0x06002884 RID: 10372 RVA: 0x0000DCB8 File Offset: 0x0000BEB8
		public int GetTeamCreateCost()
		{
			return 0;
		}

		// Token: 0x06002885 RID: 10373 RVA: 0x0000DCBB File Offset: 0x0000BEBB
		public int GetMaxHelpCount()
		{
			return 0;
		}

		// Token: 0x06002886 RID: 10374 RVA: 0x0000DCBE File Offset: 0x0000BEBE
		public int GetHelpMaxCooldown()
		{
			return 0;
		}

		// Token: 0x06002887 RID: 10375 RVA: 0x0000DCC1 File Offset: 0x0000BEC1
		public int GetHelpSupportReward()
		{
			return 0;
		}

		// Token: 0x06002888 RID: 10376 RVA: 0x0000DCC4 File Offset: 0x0000BEC4
		public int GetMaxColeaderCount()
		{
			return 0;
		}

		// Token: 0x06002889 RID: 10377 RVA: 0x0000DCC7 File Offset: 0x0000BEC7
		public long GetCardMaxCooldown()
		{
			return 0L;
		}

		// Token: 0x0600288A RID: 10378 RVA: 0x0000DCCB File Offset: 0x0000BECB
		public long GetCardNumberUserCansSendPerDay()
		{
			return 0L;
		}

		// Token: 0x0600288B RID: 10379 RVA: 0x0000DCCF File Offset: 0x0000BECF
		public bool IsTeamsUnlocked()
		{
			return false;
		}

		// Token: 0x0600288C RID: 10380 RVA: 0x0000DCD2 File Offset: 0x0000BED2
		public void RefreshRequestsCooldowns()
		{
		}

		// Token: 0x0600288D RID: 10381 RVA: 0x0000DCD4 File Offset: 0x0000BED4
		public void StartHelpCooldown()
		{
		}

		// Token: 0x0600288E RID: 10382 RVA: 0x0000DCD6 File Offset: 0x0000BED6
		public void StartCardRequestCooldown()
		{
		}

		// Token: 0x0600288F RID: 10383 RVA: 0x0000DCD8 File Offset: 0x0000BED8
		private Task TryFetchSuggestedTeams()
		{
			return null;
		}

		// Token: 0x06002890 RID: 10384 RVA: 0x0000DCDB File Offset: 0x0000BEDB
		public Task<List<TeamViewModel>> SearchTeam(string keyword)
		{
			return null;
		}

		// Token: 0x06002891 RID: 10385 RVA: 0x0000DCDE File Offset: 0x0000BEDE
		public Task<TeamsWebResponse> LeaveTeam()
		{
			return null;
		}

		// Token: 0x06002892 RID: 10386 RVA: 0x0000DCE1 File Offset: 0x0000BEE1
		public Task<List<TeamJoinRequestInfo>> GetJoinRequests()
		{
			return null;
		}

		// Token: 0x06002893 RID: 10387 RVA: 0x0000DCE4 File Offset: 0x0000BEE4
		public Task<TeamsWebResponse> KickUser(TeamKickMemberRequestModel request)
		{
			return null;
		}

		// Token: 0x06002894 RID: 10388 RVA: 0x0000DCE7 File Offset: 0x0000BEE7
		public Task<TeamsWebResponse> UpdateMemberRole(TeamUpdateMemberRoleRequestModel request)
		{
			return null;
		}

		// Token: 0x06002895 RID: 10389 RVA: 0x0000DCEA File Offset: 0x0000BEEA
		public Task<TeamsWebResponse> EditTeam(EditTeamRequestModel request)
		{
			return null;
		}

		// Token: 0x06002896 RID: 10390 RVA: 0x0000DCED File Offset: 0x0000BEED
		private void UserJoinedTeam(TeamDetailsViewModel viewModel)
		{
		}

		// Token: 0x06002897 RID: 10391 RVA: 0x0000DCEF File Offset: 0x0000BEEF
		public Task<TeamsWebResponse> SendJoinTeamRequest(string teamDataId)
		{
			return null;
		}

		// Token: 0x06002898 RID: 10392 RVA: 0x0000DCF2 File Offset: 0x0000BEF2
		public Task<TeamsWebResponse> ReplyJoinRequest(string requestId, bool accepted)
		{
			return null;
		}

		// Token: 0x06002899 RID: 10393 RVA: 0x0000DCF5 File Offset: 0x0000BEF5
		public Task<TeamDetailsViewModel> GetTeamDetails(string teamId)
		{
			return null;
		}

		// Token: 0x0600289A RID: 10394 RVA: 0x0000DCF8 File Offset: 0x0000BEF8
		private void CheckTeamDetailsForUserRoleUpdates(TeamDetailsViewModel viewModel)
		{
		}

		// Token: 0x0600289B RID: 10395 RVA: 0x0000DCFA File Offset: 0x0000BEFA
		public Task<int> CreateTeam(TeamCreateRequestModel requestModel)
		{
			return null;
		}

		// Token: 0x0600289C RID: 10396 RVA: 0x0000DCFD File Offset: 0x0000BEFD
		public Task<TeamDetailsViewModel> JoinTeam(string teamId)
		{
			return null;
		}

		// Token: 0x0600289D RID: 10397 RVA: 0x0000DD00 File Offset: 0x0000BF00
		public Task<TeamDetailsViewModel> ChangeTeam(string newTeamId)
		{
			return null;
		}

		// Token: 0x0600289E RID: 10398 RVA: 0x0000DD03 File Offset: 0x0000BF03
		public bool GetTeamsIntroduced()
		{
			return false;
		}

		// Token: 0x0600289F RID: 10399 RVA: 0x0000DD06 File Offset: 0x0000BF06
		public void SetTeamsIntroduced(bool isIntroduced)
		{
		}

		// Token: 0x060028A0 RID: 10400 RVA: 0x0000DD08 File Offset: 0x0000BF08
		public bool GetUserJoinedTeam()
		{
			return false;
		}

		// Token: 0x060028A1 RID: 10401 RVA: 0x0000DD0B File Offset: 0x0000BF0B
		public void SetUserJoinedTeam(bool isJoined)
		{
		}

		// Token: 0x060028A2 RID: 10402 RVA: 0x0000DD0D File Offset: 0x0000BF0D
		public void UserKicked()
		{
		}

		// Token: 0x060028A3 RID: 10403 RVA: 0x0000DD0F File Offset: 0x0000BF0F
		public void UserPromoted()
		{
		}

		// Token: 0x060028A4 RID: 10404 RVA: 0x0000DD11 File Offset: 0x0000BF11
		public void Demoted()
		{
		}

		// Token: 0x060028A5 RID: 10405 RVA: 0x0000DD13 File Offset: 0x0000BF13
		public List<FreeLiveViewModel> GetFreeLives()
		{
			return null;
		}

		// Token: 0x060028A6 RID: 10406 RVA: 0x0000DD16 File Offset: 0x0000BF16
		public void InitializeFreeLives(bool putDelay = false)
		{
		}

		// Token: 0x060028A7 RID: 10407 RVA: 0x0000DD18 File Offset: 0x0000BF18
		private Task SyncClaimedHelps(List<TeamFreeLifeModel> localClaimedHelps, List<TeamHelpData> remoteLives)
		{
			return null;
		}

		// Token: 0x060028A8 RID: 10408 RVA: 0x0000DD1B File Offset: 0x0000BF1B
		private TeamFreeLifeModel GetFreeLifeModel(List<TeamFreeLifeModel> freeLives, TeamHelpData helpData)
		{
			return null;
		}

		// Token: 0x060028A9 RID: 10409 RVA: 0x0000DD1E File Offset: 0x0000BF1E
		public void ClaimFreeLive(string messageId, string userId)
		{
		}

		// Token: 0x060028AA RID: 10410 RVA: 0x0000DD20 File Offset: 0x0000BF20
		private void UpdateLeaderboard()
		{
		}

		// Token: 0x060028AB RID: 10411 RVA: 0x0000DD22 File Offset: 0x0000BF22
		public List<LeaderboardTeam> GetCountryLeaderboard()
		{
			return null;
		}

		// Token: 0x060028AC RID: 10412 RVA: 0x0000DD25 File Offset: 0x0000BF25
		public List<LeaderboardTeam> GetGlobalLeaderboard()
		{
			return null;
		}

		// Token: 0x060028AD RID: 10413 RVA: 0x0000DD28 File Offset: 0x0000BF28
		public void IntervalUpdate()
		{
		}

		// Token: 0x060028AE RID: 10414 RVA: 0x0000DD2A File Offset: 0x0000BF2A
		public void SetRequestCount(long count)
		{
		}

		// Token: 0x060028AF RID: 10415 RVA: 0x0000DD2C File Offset: 0x0000BF2C
		public long GetRequestCount()
		{
			return 0L;
		}

		// Token: 0x060028B0 RID: 10416 RVA: 0x0000DD30 File Offset: 0x0000BF30
		private void OnReconnected()
		{
		}

		// Token: 0x060028B1 RID: 10417 RVA: 0x0000DD32 File Offset: 0x0000BF32
		public bool DailyCardSentLimitReached()
		{
			return false;
		}

		// Token: 0x060028B2 RID: 10418 RVA: 0x0000DD35 File Offset: 0x0000BF35
		public long GetDailySentCardsCount()
		{
			return 0L;
		}

		// Token: 0x060028B3 RID: 10419 RVA: 0x0000DD39 File Offset: 0x0000BF39
		public void IncreaseSentCardCount()
		{
		}

		// Token: 0x060028B4 RID: 10420 RVA: 0x0000DD3B File Offset: 0x0000BF3B
		public bool ShouldShowUserKickedNotification()
		{
			return false;
		}

		// Token: 0x060028B5 RID: 10421 RVA: 0x0000DD3E File Offset: 0x0000BF3E
		public void SetKickNotificationSeen()
		{
		}

		// Token: 0x060028B6 RID: 10422 RVA: 0x0000DD40 File Offset: 0x0000BF40
		public void UpdateUserTeamMemberCount(int memberCount)
		{
		}

		// Token: 0x060028B7 RID: 10423 RVA: 0x0000DD42 File Offset: 0x0000BF42
		private void SendUserTeamInfoEvent()
		{
		}

		// Token: 0x04001597 RID: 5527
		private DateTime _helpRequestActivationTime;

		// Token: 0x0400159F RID: 5535
		private bool _needToRefresh;

		// Token: 0x040015A0 RID: 5536
		private bool _shouldUpdateLeaderboard;

		// Token: 0x040015A1 RID: 5537
		private RemoteConfigs _remoteConfigs;

		// Token: 0x040015A2 RID: 5538
		private IPlayerService _playerService;

		// Token: 0x040015A3 RID: 5539
		private TeamsRemoteService _remoteService;

		// Token: 0x040015A4 RID: 5540
		private SyncService _syncService;

		// Token: 0x040015A5 RID: 5541
		private InventoryService _inventoryService;

		// Token: 0x040015A6 RID: 5542
		private TeamsDataService _dataService;

		// Token: 0x040015A7 RID: 5543
		private CustomUpdater _customUpdater;

		// Token: 0x040015A8 RID: 5544
		private WebSocketManager _webSocketManager;

		// Token: 0x040015A9 RID: 5545
		private MagicPassService _magicPassService;

		// Token: 0x040015B3 RID: 5555
		private bool _freeLivesInitializing;
	}
}
