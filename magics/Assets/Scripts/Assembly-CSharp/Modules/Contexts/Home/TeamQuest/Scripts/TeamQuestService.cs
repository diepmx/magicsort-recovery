using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService;
using Modules.Contexts.Home.TeamQuest.Scripts.UI;
using Modules.Contexts.Home.TeamQuest.Scripts.UI.Leaderboard;
using Modules.Contexts.Home.Teams.Scripts.UI;
using Modules.Contexts.Home.UI.Common.Scripts.LobbyEventController;
using Modules.Infrastructure.AssetManagement;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.TeamQuest.Scripts
{
	// Token: 0x020005B2 RID: 1458
	public class TeamQuestService : IRestartableService, IService, IInitializable, IDisposable, IIntervalUpdate, ILobbyShownService, IDataInitializable
	{
		// Token: 0x170007AA RID: 1962
		// (get) Token: 0x06002BE2 RID: 11234 RVA: 0x0000E9D7 File Offset: 0x0000CBD7
		public TeamQuestStateService StateService
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170007AB RID: 1963
		// (get) Token: 0x06002BE3 RID: 11235 RVA: 0x0000E9DA File Offset: 0x0000CBDA
		public TeamQuestDataService DataService
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06002BE4 RID: 11236 RVA: 0x0000E9DD File Offset: 0x0000CBDD
		public TeamQuestService(TeamQuestStateService stateService, TeamQuestDataService teamQuestDataService, CustomUpdater customUpdater, TeamQuestRemoteService remoteService, RemoteConfigs remoteConfigs, TeamsService teamsService, RewardService rewardService, LobbyEventsService lobbyEventsService, AssetManager assetManager)
		{
		}

		// Token: 0x06002BE5 RID: 11237 RVA: 0x0000E9E5 File Offset: 0x0000CBE5
		public void Initialize()
		{
		}

		// Token: 0x06002BE6 RID: 11238 RVA: 0x0000E9E7 File Offset: 0x0000CBE7
		public void Dispose()
		{
		}

		// Token: 0x06002BE7 RID: 11239 RVA: 0x0000E9E9 File Offset: 0x0000CBE9
		public void IntervalUpdate()
		{
		}

		// Token: 0x06002BE8 RID: 11240 RVA: 0x0000E9EB File Offset: 0x0000CBEB
		public void InitializeData()
		{
		}

		// Token: 0x06002BE9 RID: 11241 RVA: 0x0000E9ED File Offset: 0x0000CBED
		public void TryFetchCurrentEvent()
		{
		}

		// Token: 0x06002BEA RID: 11242 RVA: 0x0000E9EF File Offset: 0x0000CBEF
		private void FetchCurrentEvent()
		{
		}

		// Token: 0x06002BEB RID: 11243 RVA: 0x0000E9F1 File Offset: 0x0000CBF1
		public Task<bool> SendClaimRequest()
		{
			return null;
		}

		// Token: 0x06002BEC RID: 11244 RVA: 0x0000E9F4 File Offset: 0x0000CBF4
		public Task<bool> TryJoin()
		{
			return null;
		}

		// Token: 0x06002BED RID: 11245 RVA: 0x0000E9F7 File Offset: 0x0000CBF7
		private void DeleteCacheIfTeamChanged()
		{
		}

		// Token: 0x06002BEE RID: 11246 RVA: 0x0000E9F9 File Offset: 0x0000CBF9
		private bool IsLobbyButtonVisible()
		{
			return false;
		}

		// Token: 0x06002BEF RID: 11247 RVA: 0x0000E9FC File Offset: 0x0000CBFC
		public int GetTotalProgress()
		{
			return 0;
		}

		// Token: 0x06002BF0 RID: 11248 RVA: 0x0000E9FF File Offset: 0x0000CBFF
		public void IncreaseProgress(int scoreIncrement)
		{
		}

		// Token: 0x06002BF1 RID: 11249 RVA: 0x0000EA01 File Offset: 0x0000CC01
		public void TryIncreaseTaskProgress(LevelDifficultyType difficultyType)
		{
		}

		// Token: 0x06002BF2 RID: 11250 RVA: 0x0000EA03 File Offset: 0x0000CC03
		private bool ChangeTournamentCache(ApiResponse<TeamQuestResponseModel> response)
		{
			return false;
		}

		// Token: 0x06002BF3 RID: 11251 RVA: 0x0000EA06 File Offset: 0x0000CC06
		public int GetRemainingSeconds()
		{
			return 0;
		}

		// Token: 0x06002BF4 RID: 11252 RVA: 0x000294FC File Offset: 0x000276FC
		public DateTime GetEndDate()
		{
			return default(DateTime);
		}

		// Token: 0x06002BF5 RID: 11253 RVA: 0x0000EA09 File Offset: 0x0000CC09
		public int GetStartDateAsUnix()
		{
			return 0;
		}

		// Token: 0x06002BF6 RID: 11254 RVA: 0x0000EA0C File Offset: 0x0000CC0C
		public string GetTeamID()
		{
			return null;
		}

		// Token: 0x06002BF7 RID: 11255 RVA: 0x0000EA0F File Offset: 0x0000CC0F
		private void DeleteLeaderboardCache()
		{
		}

		// Token: 0x06002BF8 RID: 11256 RVA: 0x0000EA11 File Offset: 0x0000CC11
		public bool IsUserEligibleToJoin()
		{
			return false;
		}

		// Token: 0x06002BF9 RID: 11257 RVA: 0x0000EA14 File Offset: 0x0000CC14
		public bool ShouldShowPopupAfterJoin()
		{
			return false;
		}

		// Token: 0x06002BFA RID: 11258 RVA: 0x0000EA17 File Offset: 0x0000CC17
		public void SetShouldShowPopupAfterJoin(bool value)
		{
		}

		// Token: 0x06002BFB RID: 11259 RVA: 0x0000EA19 File Offset: 0x0000CC19
		public bool HasBulkRewardInQueue()
		{
			return false;
		}

		// Token: 0x06002BFC RID: 11260 RVA: 0x0000EA1C File Offset: 0x0000CC1C
		public Task GiveBulkRewardInQueue()
		{
			return null;
		}

		// Token: 0x06002BFD RID: 11261 RVA: 0x0000EA1F File Offset: 0x0000CC1F
		public bool ShouldShowCollectableEarnAnimationOnLobbyReturn()
		{
			return false;
		}

		// Token: 0x06002BFE RID: 11262 RVA: 0x0000EA22 File Offset: 0x0000CC22
		public int GetLobbyProgress()
		{
			return 0;
		}

		// Token: 0x06002BFF RID: 11263 RVA: 0x0000EA25 File Offset: 0x0000CC25
		public void TrySetLastSeenLobbyButtonProgress()
		{
		}

		// Token: 0x06002C00 RID: 11264 RVA: 0x0000EA27 File Offset: 0x0000CC27
		public void SetIntroduceEvent(bool introduced)
		{
		}

		// Token: 0x06002C01 RID: 11265 RVA: 0x0000EA29 File Offset: 0x0000CC29
		public int GetStepForProgress(int progress)
		{
			return 0;
		}

		// Token: 0x06002C02 RID: 11266 RVA: 0x0000EA2C File Offset: 0x0000CC2C
		private bool HasUnseenProgress()
		{
			return false;
		}

		// Token: 0x06002C03 RID: 11267 RVA: 0x0000EA2F File Offset: 0x0000CC2F
		public bool HasUnseenCompletedStep()
		{
			return false;
		}

		// Token: 0x06002C04 RID: 11268 RVA: 0x0000EA32 File Offset: 0x0000CC32
		private int GetClaimableStepCountForTeamProgress(int progress)
		{
			return 0;
		}

		// Token: 0x06002C05 RID: 11269 RVA: 0x0000EA35 File Offset: 0x0000CC35
		public TeamQuestViewModel GetViewModel()
		{
			return null;
		}

		// Token: 0x06002C06 RID: 11270 RVA: 0x0000EA38 File Offset: 0x0000CC38
		public int GetClaimableStepsCount()
		{
			return 0;
		}

		// Token: 0x06002C07 RID: 11271 RVA: 0x0000EA3B File Offset: 0x0000CC3B
		public TeamQuestLobbyButtonViewModel GetLobbyButtonViewModel()
		{
			return null;
		}

		// Token: 0x06002C08 RID: 11272 RVA: 0x0000EA3E File Offset: 0x0000CC3E
		public TeamQuestLeaderboardViewModel GetLeaderboardViewModel()
		{
			return null;
		}

		// Token: 0x06002C09 RID: 11273 RVA: 0x0000EA41 File Offset: 0x0000CC41
		private List<TeamQuestLeaderboardPlayerViewModel> GetLeaderboard(bool selectable)
		{
			return null;
		}

		// Token: 0x06002C0A RID: 11274 RVA: 0x0000EA44 File Offset: 0x0000CC44
		private int GetUserScore()
		{
			return 0;
		}

		// Token: 0x06002C0B RID: 11275 RVA: 0x00029514 File Offset: 0x00027714
		private TeamQuestStepChestState GetChestState(TeamQuestStepModel step, int index)
		{
			return TeamQuestStepChestState.Claimed;
		}

		// Token: 0x06002C0C RID: 11276 RVA: 0x0000EA47 File Offset: 0x0000CC47
		private bool IsStepClaimed(int stepIndex)
		{
			return false;
		}

		// Token: 0x06002C0D RID: 11277 RVA: 0x0000EA4A File Offset: 0x0000CC4A
		private bool IsStepClaimable(int stepIndex)
		{
			return false;
		}

		// Token: 0x06002C0E RID: 11278 RVA: 0x0000EA4D File Offset: 0x0000CC4D
		private bool IsTeamProgressEnoughForStep(int stepIndex)
		{
			return false;
		}

		// Token: 0x06002C0F RID: 11279 RVA: 0x0000EA50 File Offset: 0x0000CC50
		public int RemainingScoreForStep(int stepIndex)
		{
			return 0;
		}

		// Token: 0x06002C10 RID: 11280 RVA: 0x0000EA53 File Offset: 0x0000CC53
		private int GetLastSeenProgressForStep(int stepIndex)
		{
			return 0;
		}

		// Token: 0x06002C11 RID: 11281 RVA: 0x0000EA56 File Offset: 0x0000CC56
		private int GetProgressForStep(int stepIndex)
		{
			return 0;
		}

		// Token: 0x06002C12 RID: 11282 RVA: 0x0000EA59 File Offset: 0x0000CC59
		private int GetProgressForStep(int stepIndex, int totalProgress)
		{
			return 0;
		}

		// Token: 0x06002C13 RID: 11283 RVA: 0x0000EA5C File Offset: 0x0000CC5C
		public List<ValueTuple<int, TeamQuestStepModel>> GetClaimableSteps(List<TeamQuestStepModel> steps)
		{
			return null;
		}

		// Token: 0x06002C14 RID: 11284 RVA: 0x0000EA5F File Offset: 0x0000CC5F
		public bool TryClaimStep(int stepIndex)
		{
			return false;
		}

		// Token: 0x06002C15 RID: 11285 RVA: 0x0000EA62 File Offset: 0x0000CC62
		public bool UserHasProgress()
		{
			return false;
		}

		// Token: 0x06002C16 RID: 11286 RVA: 0x0000EA65 File Offset: 0x0000CC65
		private void GiveStepRewards(TeamQuestStepModel stepModel)
		{
		}

		// Token: 0x06002C17 RID: 11287 RVA: 0x0002952C File Offset: 0x0002772C
		private TeamQuestAlertMessageType GetAlertMessageType()
		{
			return TeamQuestAlertMessageType.None;
		}

		// Token: 0x06002C18 RID: 11288 RVA: 0x00029544 File Offset: 0x00027744
		private TeamQuestAlertMessageType GetAlertMessageType(int stepIndex)
		{
			return TeamQuestAlertMessageType.None;
		}

		// Token: 0x06002C19 RID: 11289 RVA: 0x0000EA67 File Offset: 0x0000CC67
		private bool IsMaxProgressReached()
		{
			return false;
		}

		// Token: 0x06002C1A RID: 11290 RVA: 0x0000EA6A File Offset: 0x0000CC6A
		public List<ValueTuple<int, TeamQuestStepModel>> GetUnclaimedSteps()
		{
			return null;
		}

		// Token: 0x06002C1B RID: 11291 RVA: 0x0000EA6D File Offset: 0x0000CC6D
		public TeamQuestTeamChatElementViewModel GetTeamChatElementViewModel()
		{
			return null;
		}

		// Token: 0x06002C1C RID: 11292 RVA: 0x0000EA70 File Offset: 0x0000CC70
		public bool IsLobbyShown()
		{
			return false;
		}

		// Token: 0x06002C1D RID: 11293 RVA: 0x0000EA73 File Offset: 0x0000CC73
		public bool IsLobbyGoingToBeShown()
		{
			return false;
		}

		// Token: 0x06002C1E RID: 11294 RVA: 0x0000EA76 File Offset: 0x0000CC76
		public bool NeedToDownloadAssets()
		{
			return false;
		}

		// Token: 0x06002C1F RID: 11295 RVA: 0x0000EA79 File Offset: 0x0000CC79
		private void CheckAndResolveAssetDependency()
		{
		}

		// Token: 0x04001827 RID: 6183
		private readonly CustomUpdater _customUpdater;

		// Token: 0x04001828 RID: 6184
		private readonly TeamQuestStateService _stateService;

		// Token: 0x04001829 RID: 6185
		private readonly TeamQuestDataService _dataService;

		// Token: 0x0400182A RID: 6186
		private readonly TeamQuestRemoteService _remoteService;

		// Token: 0x0400182B RID: 6187
		private readonly TeamsService _teamsService;

		// Token: 0x0400182C RID: 6188
		private readonly RewardService _rewardService;

		// Token: 0x0400182D RID: 6189
		private readonly RemoteConfigs _remoteConfigs;

		// Token: 0x0400182E RID: 6190
		private readonly LobbyEventsService _lobbyEventsService;

		// Token: 0x0400182F RID: 6191
		private readonly AssetManager _assetManager;

		// Token: 0x04001830 RID: 6192
		private const int NotActiveStatusCode = 425;

		// Token: 0x04001831 RID: 6193
		private string _teamQuestBundleId;

		// Token: 0x04001832 RID: 6194
		private bool _shouldShowPopupAfterJoin;
	}
}
