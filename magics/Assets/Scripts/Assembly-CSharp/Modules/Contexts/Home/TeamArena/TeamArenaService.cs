using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService;
using Modules.Contexts.Home.MagicStreakTournament.Scripts;
using Modules.Contexts.Home.Teams.Scripts.UI;
using Modules.Contexts.Home.UI.Common.Scripts.LobbyEventController;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.TeamArena
{
	// Token: 0x020005E8 RID: 1512
	public class TeamArenaService : IRestartableService, IService, IInitializable, IDisposable, IIntervalUpdate, IDataInitializable, ILobbyShownService
	{
		// Token: 0x1700080E RID: 2062
		// (get) Token: 0x06002DB7 RID: 11703 RVA: 0x0000F395 File Offset: 0x0000D595
		public TeamArenaStateService StateService
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700080F RID: 2063
		// (get) Token: 0x06002DB8 RID: 11704 RVA: 0x0000F398 File Offset: 0x0000D598
		public TeamArenaDataService DataService
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06002DB9 RID: 11705 RVA: 0x0000F39B File Offset: 0x0000D59B
		public TeamArenaService(CustomUpdater customUpdater, TeamsService teamsService, TeamArenaStateService stateService, TeamArenaDataService dataService, TeamArenaRemoteService remoteService, RemoteConfigs remoteConfig, LobbyEventsService lobbyEventsService, ProfileSpriteCacheService profileSpriteCacheService)
		{
		}

		// Token: 0x06002DBA RID: 11706 RVA: 0x0000F3A3 File Offset: 0x0000D5A3
		public void Initialize()
		{
		}

		// Token: 0x06002DBB RID: 11707 RVA: 0x0000F3A5 File Offset: 0x0000D5A5
		public void Dispose()
		{
		}

		// Token: 0x06002DBC RID: 11708 RVA: 0x0000F3A7 File Offset: 0x0000D5A7
		public void IntervalUpdate()
		{
		}

		// Token: 0x06002DBD RID: 11709 RVA: 0x0000F3A9 File Offset: 0x0000D5A9
		public void InitializeData()
		{
		}

		// Token: 0x06002DBE RID: 11710 RVA: 0x0000F3AB File Offset: 0x0000D5AB
		private void TryFetchCurrentEvent()
		{
		}

		// Token: 0x06002DBF RID: 11711 RVA: 0x0000F3AD File Offset: 0x0000D5AD
		private void OnUserTeamDataUpdated()
		{
		}

		// Token: 0x06002DC0 RID: 11712 RVA: 0x0000F3AF File Offset: 0x0000D5AF
		private void GetEvent()
		{
		}

		// Token: 0x06002DC1 RID: 11713 RVA: 0x0000F3B1 File Offset: 0x0000D5B1
		public Task<int> TryJoinEvent()
		{
			return null;
		}

		// Token: 0x06002DC2 RID: 11714 RVA: 0x0000F3B4 File Offset: 0x0000D5B4
		public Task<int> TryClaimEvent()
		{
			return null;
		}

		// Token: 0x06002DC3 RID: 11715 RVA: 0x0000F3B7 File Offset: 0x0000D5B7
		private int ProcessEventData(ApiResponse<TeamArenaEventResponse> response)
		{
			return 0;
		}

		// Token: 0x06002DC4 RID: 11716 RVA: 0x0000F3BA File Offset: 0x0000D5BA
		private void RequestProfileImages()
		{
		}

		// Token: 0x06002DC5 RID: 11717 RVA: 0x0000F3BC File Offset: 0x0000D5BC
		public int GetRemainingTime()
		{
			return 0;
		}

		// Token: 0x06002DC6 RID: 11718 RVA: 0x000295BC File Offset: 0x000277BC
		public DateTime GetEndDate()
		{
			return default(DateTime);
		}

		// Token: 0x06002DC7 RID: 11719 RVA: 0x0000F3BF File Offset: 0x0000D5BF
		public long GetStartTimeAsUnixTime()
		{
			return 0L;
		}

		// Token: 0x06002DC8 RID: 11720 RVA: 0x0000F3C3 File Offset: 0x0000D5C3
		public bool IsEventIntroducedEver()
		{
			return false;
		}

		// Token: 0x06002DC9 RID: 11721 RVA: 0x0000F3C6 File Offset: 0x0000D5C6
		public void SetIsEventIntroducedEver(bool value)
		{
		}

		// Token: 0x06002DCA RID: 11722 RVA: 0x000295D4 File Offset: 0x000277D4
		public TeamArenaLobbyIconViewModel GetTeamArenaIconButtonViewModel()
		{
			return default(TeamArenaLobbyIconViewModel);
		}

		// Token: 0x06002DCB RID: 11723 RVA: 0x0000F3C8 File Offset: 0x0000D5C8
		public List<TeamArenaProgressStepViewModel> GetSteps()
		{
			return null;
		}

		// Token: 0x06002DCC RID: 11724 RVA: 0x0000F3CB File Offset: 0x0000D5CB
		public bool AllStepsAreCompleted()
		{
			return false;
		}

		// Token: 0x06002DCD RID: 11725 RVA: 0x0000F3CE File Offset: 0x0000D5CE
		public List<RewardModel> GetClaimableProgressRewards()
		{
			return null;
		}

		// Token: 0x06002DCE RID: 11726 RVA: 0x0000F3D1 File Offset: 0x0000D5D1
		public List<ITeamArenaLeaderboardViewModel> GetTeamLeaderboard(bool selectable = true)
		{
			return null;
		}

		// Token: 0x06002DCF RID: 11727 RVA: 0x0000F3D4 File Offset: 0x0000D5D4
		public List<ITeamArenaLeaderboardViewModel> GetPlayerLeaderboard(bool selectable = true)
		{
			return null;
		}

		// Token: 0x06002DD0 RID: 11728 RVA: 0x0000F3D7 File Offset: 0x0000D5D7
		public List<TeamArenaStepRewardViewModel> GetStepRewards()
		{
			return null;
		}

		// Token: 0x06002DD1 RID: 11729 RVA: 0x0000F3DA File Offset: 0x0000D5DA
		public TeamArenaEventResultViewModel TryGetEventResult()
		{
			return null;
		}

		// Token: 0x06002DD2 RID: 11730 RVA: 0x0000F3DD File Offset: 0x0000D5DD
		public int GetTotalStepsCount()
		{
			return 0;
		}

		// Token: 0x06002DD3 RID: 11731 RVA: 0x0000F3E0 File Offset: 0x0000D5E0
		public void ProgressSeen()
		{
		}

		// Token: 0x06002DD4 RID: 11732 RVA: 0x0000F3E2 File Offset: 0x0000D5E2
		public void ProgressRewardsClaimed()
		{
		}

		// Token: 0x06002DD5 RID: 11733 RVA: 0x0000F3E4 File Offset: 0x0000D5E4
		public void SetEventJoinPopupIntroduced()
		{
		}

		// Token: 0x06002DD6 RID: 11734 RVA: 0x0000F3E6 File Offset: 0x0000D5E6
		public bool ShouldShowCollectibleEarnAnimationOnLobbyReturn()
		{
			return false;
		}

		// Token: 0x06002DD7 RID: 11735 RVA: 0x0000F3E9 File Offset: 0x0000D5E9
		public int GetLobbyProgress()
		{
			return 0;
		}

		// Token: 0x06002DD8 RID: 11736 RVA: 0x0000F3EC File Offset: 0x0000D5EC
		public void TrySetLastSeenLobbyButtonProgress()
		{
		}

		// Token: 0x06002DD9 RID: 11737 RVA: 0x0000F3EE File Offset: 0x0000D5EE
		public void TryIncreaseProgress(LevelDifficultyType difficulty)
		{
		}

		// Token: 0x06002DDA RID: 11738 RVA: 0x0000F3F0 File Offset: 0x0000D5F0
		public bool UserTeamHasEnoughMemberToJoin()
		{
			return false;
		}

		// Token: 0x06002DDB RID: 11739 RVA: 0x0000F3F3 File Offset: 0x0000D5F3
		public TeamArenaInfoViewModel GetTeamArenaInfoViewModel()
		{
			return null;
		}

		// Token: 0x06002DDC RID: 11740 RVA: 0x0000F3F6 File Offset: 0x0000D5F6
		public void SetInfoViewExpanded(bool expanded)
		{
		}

		// Token: 0x06002DDD RID: 11741 RVA: 0x000295EC File Offset: 0x000277EC
		private ValueTuple<int, int> GetUserTeamProgress()
		{
			return default(ValueTuple<int, int>);
		}

		// Token: 0x06002DDE RID: 11742 RVA: 0x0000F3F8 File Offset: 0x0000D5F8
		public int GetCurrentStep()
		{
			return 0;
		}

		// Token: 0x06002DDF RID: 11743 RVA: 0x0000F3FB File Offset: 0x0000D5FB
		public int GetEligibility()
		{
			return 0;
		}

		// Token: 0x06002DE0 RID: 11744 RVA: 0x0000F3FE File Offset: 0x0000D5FE
		public string GetTournamentId()
		{
			return null;
		}

		// Token: 0x06002DE1 RID: 11745 RVA: 0x0000F401 File Offset: 0x0000D601
		public long GetPreviousTeamElo()
		{
			return 0L;
		}

		// Token: 0x06002DE2 RID: 11746 RVA: 0x0000F405 File Offset: 0x0000D605
		public long GetCurrentTeamElo()
		{
			return 0L;
		}

		// Token: 0x06002DE3 RID: 11747 RVA: 0x0000F409 File Offset: 0x0000D609
		public bool IsLobbyShown()
		{
			return false;
		}

		// Token: 0x06002DE4 RID: 11748 RVA: 0x0000F40C File Offset: 0x0000D60C
		public bool IsLobbyGoingToBeShown()
		{
			return false;
		}

		// Token: 0x06002DE5 RID: 11749 RVA: 0x0000F40F File Offset: 0x0000D60F
		public int GetMinMemberCountToJoinEvent()
		{
			return 0;
		}

		// Token: 0x0400197A RID: 6522
		private readonly CustomUpdater _customUpdater;

		// Token: 0x0400197B RID: 6523
		private readonly TeamsService _teamsService;

		// Token: 0x0400197C RID: 6524
		private readonly TeamArenaStateService _stateService;

		// Token: 0x0400197D RID: 6525
		private readonly TeamArenaDataService _dataService;

		// Token: 0x0400197E RID: 6526
		private readonly TeamArenaRemoteService _remoteService;

		// Token: 0x0400197F RID: 6527
		private readonly RemoteConfigs _remoteConfig;

		// Token: 0x04001980 RID: 6528
		private readonly LobbyEventsService _lobbyEventsService;

		// Token: 0x04001981 RID: 6529
		private readonly ProfileSpriteCacheService _profileSpriteCacheService;
	}
}
