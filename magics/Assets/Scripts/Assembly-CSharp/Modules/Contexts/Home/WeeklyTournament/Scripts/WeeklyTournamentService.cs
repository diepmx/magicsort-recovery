using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using JetBrains.Annotations;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Contexts.Home.MagicStreakTournament.Scripts;
using Modules.Contexts.Home.WeeklyTournament.Scripts.UI;
using Modules.Infrastructure.Common.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.WeeklyTournament.Scripts
{
	// Token: 0x020004D9 RID: 1241
	public class WeeklyTournamentService : IRestartableService, IService, IInitializable, IDisposable, IDataInitializable, IIntervalUpdate, IDeletable, ILateLoginService
	{
		// Token: 0x1700061C RID: 1564
		// (get) Token: 0x060023BD RID: 9149 RVA: 0x0000C18E File Offset: 0x0000A38E
		// (set) Token: 0x060023BE RID: 9150 RVA: 0x0000C196 File Offset: 0x0000A396
		public RemoteConfigs RemoteConfigs { get; private set; }

		// Token: 0x1700061D RID: 1565
		// (get) Token: 0x060023BF RID: 9151 RVA: 0x0000C19F File Offset: 0x0000A39F
		// (set) Token: 0x060023C0 RID: 9152 RVA: 0x0000C1A7 File Offset: 0x0000A3A7
		public WeeklyTournamentStateService StateService { get; private set; }

		// Token: 0x1700061E RID: 1566
		// (get) Token: 0x060023C1 RID: 9153 RVA: 0x0000C1B0 File Offset: 0x0000A3B0
		public WeeklyTournamentDataService WeeklyTournamentDataService
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060023C2 RID: 9154 RVA: 0x0000C1B3 File Offset: 0x0000A3B3
		public WeeklyTournamentService(RemoteConfigs remoteConfigs, WeeklyTournamentDataService weeklyTournamentDataService, WeeklyTournamentRemoteService remoteService, WeeklyTournamentStateService weeklyTournamentStateService, IPlayerService playerService, CustomUpdater customUpdater, ProfileSpriteCacheService profileSpriteCacheService, RemoteConfigs remoteConfig)
		{
		}

		// Token: 0x060023C3 RID: 9155 RVA: 0x0000C1BB File Offset: 0x0000A3BB
		public void Initialize()
		{
		}

		// Token: 0x060023C4 RID: 9156 RVA: 0x0000C1BD File Offset: 0x0000A3BD
		public void InitializeData()
		{
		}

		// Token: 0x060023C5 RID: 9157 RVA: 0x0000C1BF File Offset: 0x0000A3BF
		public void Dispose()
		{
		}

		// Token: 0x060023C6 RID: 9158 RVA: 0x0000C1C1 File Offset: 0x0000A3C1
		public void IntervalUpdate()
		{
		}

		// Token: 0x060023C7 RID: 9159 RVA: 0x0000C1C3 File Offset: 0x0000A3C3
		public void TryIncreaseScore()
		{
		}

		// Token: 0x060023C8 RID: 9160 RVA: 0x0000C1C5 File Offset: 0x0000A3C5
		private void IncreaseScoreAndManipulateCachedLeaderboard()
		{
		}

		// Token: 0x060023C9 RID: 9161 RVA: 0x0000C1C7 File Offset: 0x0000A3C7
		private bool CanIncreaseScore()
		{
			return false;
		}

		// Token: 0x060023CA RID: 9162 RVA: 0x0000C1CA File Offset: 0x0000A3CA
		private void ResetScore()
		{
		}

		// Token: 0x060023CB RID: 9163 RVA: 0x0000C1CC File Offset: 0x0000A3CC
		public List<WeeklyTournamentLeaderboardPlayerViewModel> GetLeaderboardViewModels()
		{
			return null;
		}

		// Token: 0x060023CC RID: 9164 RVA: 0x0000C1CF File Offset: 0x0000A3CF
		public void SendGetLeaderboardRequest()
		{
		}

		// Token: 0x060023CD RID: 9165 RVA: 0x0000C1D1 File Offset: 0x0000A3D1
		private void CacheLeaderboardResponse(WeeklyGetLeaderboardResponse response)
		{
		}

		// Token: 0x060023CE RID: 9166 RVA: 0x0000C1D3 File Offset: 0x0000A3D3
		private void TryHandleNotSyncedScoreAndManipulateResponse(WeeklyGetLeaderboardResponse response)
		{
		}

		// Token: 0x060023CF RID: 9167 RVA: 0x0000C1D5 File Offset: 0x0000A3D5
		[CanBeNull]
		private WeeklyLeaderBoardPlayer FindPlayer(List<WeeklyLeaderBoardPlayer> players)
		{
			return null;
		}

		// Token: 0x060023D0 RID: 9168 RVA: 0x0000C1D8 File Offset: 0x0000A3D8
		private void OnCachedLeaderboardChanged(WeeklyGetLeaderboardResponse response)
		{
		}

		// Token: 0x060023D1 RID: 9169 RVA: 0x0002910C File Offset: 0x0002730C
		public DateTime GetEndDate()
		{
			return default(DateTime);
		}

		// Token: 0x060023D2 RID: 9170 RVA: 0x0000C1DA File Offset: 0x0000A3DA
		private void ManipulateLeaderboardResponse(WeeklyGetLeaderboardResponse response)
		{
		}

		// Token: 0x060023D3 RID: 9171 RVA: 0x0000C1DC File Offset: 0x0000A3DC
		public Task<ApiResponse<WeeklyLeaderboardClaimResponse>> ClaimRewardRequestAndGetNewWeeklyTournament()
		{
			return null;
		}

		// Token: 0x060023D4 RID: 9172 RVA: 0x0000C1DF File Offset: 0x0000A3DF
		private void CacheLeaderBoardClaimResponse(WeeklyLeaderboardClaimResponse claimResponse)
		{
		}

		// Token: 0x060023D5 RID: 9173 RVA: 0x0000C1E1 File Offset: 0x0000A3E1
		private void OnNewTournamentStarted()
		{
		}

		// Token: 0x060023D6 RID: 9174 RVA: 0x0000C1E3 File Offset: 0x0000A3E3
		public void SendSetScoreRequest()
		{
		}

		// Token: 0x060023D7 RID: 9175 RVA: 0x0000C1E5 File Offset: 0x0000A3E5
		public bool TryGetTournamentReward(out List<RewardModel> rewards)
		{
			rewards = null;
			return false;
		}

		// Token: 0x060023D8 RID: 9176 RVA: 0x0000C1EB File Offset: 0x0000A3EB
		private int GetRewardAmountByRank(int rank)
		{
			return 0;
		}

		// Token: 0x060023D9 RID: 9177 RVA: 0x0000C1EE File Offset: 0x0000A3EE
		public void TryIncreaseWinCount(int rank)
		{
		}

		// Token: 0x060023DA RID: 9178 RVA: 0x0000C1F0 File Offset: 0x0000A3F0
		public int GetRank()
		{
			return 0;
		}

		// Token: 0x060023DB RID: 9179 RVA: 0x0000C1F3 File Offset: 0x0000A3F3
		public int GetWinCount()
		{
			return 0;
		}

		// Token: 0x060023DC RID: 9180 RVA: 0x0000C1F6 File Offset: 0x0000A3F6
		public void DeleteData()
		{
		}

		// Token: 0x060023DD RID: 9181 RVA: 0x0000C1F8 File Offset: 0x0000A3F8
		public void DeleteCachedLeaderboard()
		{
		}

		// Token: 0x060023DE RID: 9182 RVA: 0x0000C1FA File Offset: 0x0000A3FA
		public void MarkWeeklyIntroduced()
		{
		}

		// Token: 0x060023DF RID: 9183 RVA: 0x0000C1FC File Offset: 0x0000A3FC
		public int GetRemainingSeconds()
		{
			return 0;
		}

		// Token: 0x060023E0 RID: 9184 RVA: 0x0000C1FF File Offset: 0x0000A3FF
		public long GetStartTimeAsUnix()
		{
			return 0L;
		}

		// Token: 0x060023E1 RID: 9185 RVA: 0x0000C203 File Offset: 0x0000A403
		public void SetWeeklyTournamentSeenByUser()
		{
		}

		// Token: 0x060023E2 RID: 9186 RVA: 0x0000C205 File Offset: 0x0000A405
		public void OnWeeklyTournamentSeenByUser()
		{
		}

		// Token: 0x060023E3 RID: 9187 RVA: 0x0000C207 File Offset: 0x0000A407
		public void OnResultShowed()
		{
		}

		// Token: 0x060023E4 RID: 9188 RVA: 0x0000C209 File Offset: 0x0000A409
		public int GetLiveOpsStateForLevelEvent()
		{
			return 0;
		}

		// Token: 0x04001320 RID: 4896
		private WeeklyTournamentDataService _weeklyTournamentDataService;

		// Token: 0x04001321 RID: 4897
		private WeeklyTournamentRemoteService _remoteService;

		// Token: 0x04001322 RID: 4898
		private IPlayerService _playerService;

		// Token: 0x04001323 RID: 4899
		private CustomUpdater _customUpdater;

		// Token: 0x04001324 RID: 4900
		private ProfileSpriteCacheService _profileSpriteCacheService;

		// Token: 0x04001325 RID: 4901
		private SecondTimer _secondTimer;

		// Token: 0x04001326 RID: 4902
		private RemoteConfigs _remoteConfig;
	}
}
