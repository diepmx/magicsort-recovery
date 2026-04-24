using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Contexts.Home.ChampionsLeague.UI;
using Modules.Infrastructure.Common.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.ChampionsLeague.Services
{
	// Token: 0x02000AEA RID: 2794
	public class ChampionsLeagueService : IRestartableService, IService, IInitializable, IDisposable, IDataInitializable, IIntervalUpdate
	{
		// Token: 0x06005EB1 RID: 24241 RVA: 0x0001ED42 File Offset: 0x0001CF42
		public ChampionsLeagueService(IPlayerService playerService, ChampionsLeagueStateService stateService, ChampionsLeagueRemoteService championsLeagueRemoteService, ChampionsLeagueDataService championsLeagueDataService, RemoteConfigs remoteConfigs, CustomUpdater customUpdater)
		{
		}

		// Token: 0x06005EB2 RID: 24242 RVA: 0x0001ED4A File Offset: 0x0001CF4A
		public void Initialize()
		{
		}

		// Token: 0x06005EB3 RID: 24243 RVA: 0x0001ED4C File Offset: 0x0001CF4C
		public void Dispose()
		{
		}

		// Token: 0x06005EB4 RID: 24244 RVA: 0x0001ED4E File Offset: 0x0001CF4E
		public void IntervalUpdate()
		{
		}

		// Token: 0x06005EB5 RID: 24245 RVA: 0x0001ED50 File Offset: 0x0001CF50
		public void InitializeData()
		{
		}

		// Token: 0x06005EB6 RID: 24246 RVA: 0x0001ED52 File Offset: 0x0001CF52
		public bool IsActive()
		{
			return false;
		}

		// Token: 0x06005EB7 RID: 24247 RVA: 0x0001ED55 File Offset: 0x0001CF55
		public List<IChampionsLeagueLeaderboardViewModel> GetLeaderboardPlayers()
		{
			return null;
		}

		// Token: 0x06005EB8 RID: 24248 RVA: 0x0001ED58 File Offset: 0x0001CF58
		private bool CanPromoteThisLeague()
		{
			return false;
		}

		// Token: 0x06005EB9 RID: 24249 RVA: 0x0001ED5B File Offset: 0x0001CF5B
		private bool CanDemoteThisLeague()
		{
			return false;
		}

		// Token: 0x06005EBA RID: 24250 RVA: 0x0001ED5E File Offset: 0x0001CF5E
		public int GetLastElo()
		{
			return 0;
		}

		// Token: 0x06005EBB RID: 24251 RVA: 0x0001ED61 File Offset: 0x0001CF61
		public int GetMyPlayerRank()
		{
			return 0;
		}

		// Token: 0x06005EBC RID: 24252 RVA: 0x0001ED64 File Offset: 0x0001CF64
		public int GetMyPlayerScore()
		{
			return 0;
		}

		// Token: 0x06005EBD RID: 24253 RVA: 0x0001ED67 File Offset: 0x0001CF67
		public bool GetMyPlayerPromotionZoneState()
		{
			return false;
		}

		// Token: 0x06005EBE RID: 24254 RVA: 0x0002A714 File Offset: 0x00028914
		public int? GetMyPlayerLastSeenRank()
		{
			return null;
		}

		// Token: 0x06005EBF RID: 24255 RVA: 0x0001ED6A File Offset: 0x0001CF6A
		public void SetMyPlayerLastSeenRank(int lastSeenRank)
		{
		}

		// Token: 0x06005EC0 RID: 24256 RVA: 0x0002A72C File Offset: 0x0002892C
		public bool? GetMyPlayerLastSeenPromotionZoneState()
		{
			return null;
		}

		// Token: 0x06005EC1 RID: 24257 RVA: 0x0001ED6C File Offset: 0x0001CF6C
		public void SetMyPlayerLastSeenPromotionZoneState(bool isInPromotionZone)
		{
		}

		// Token: 0x06005EC2 RID: 24258 RVA: 0x0002A744 File Offset: 0x00028944
		public int? GetMyPlayerLastSeenScore()
		{
			return null;
		}

		// Token: 0x06005EC3 RID: 24259 RVA: 0x0001ED6E File Offset: 0x0001CF6E
		public void SetMyPlayerLastSeenScore(int lastSeenScore)
		{
		}

		// Token: 0x06005EC4 RID: 24260 RVA: 0x0001ED70 File Offset: 0x0001CF70
		public bool CanShowLobbyButton()
		{
			return false;
		}

		// Token: 0x06005EC5 RID: 24261 RVA: 0x0001ED73 File Offset: 0x0001CF73
		public bool CanShowPreJoinPopup()
		{
			return false;
		}

		// Token: 0x06005EC6 RID: 24262 RVA: 0x0001ED76 File Offset: 0x0001CF76
		public bool IsInPreJoin()
		{
			return false;
		}

		// Token: 0x06005EC7 RID: 24263 RVA: 0x0001ED79 File Offset: 0x0001CF79
		public int GetPreJoinScore()
		{
			return 0;
		}

		// Token: 0x06005EC8 RID: 24264 RVA: 0x0001ED7C File Offset: 0x0001CF7C
		public int GetTargetPreJoinScore()
		{
			return 0;
		}

		// Token: 0x06005EC9 RID: 24265 RVA: 0x0001ED7F File Offset: 0x0001CF7F
		public bool CanShowJoinPopup()
		{
			return false;
		}

		// Token: 0x06005ECA RID: 24266 RVA: 0x0001ED82 File Offset: 0x0001CF82
		public bool CanShowLeaderboard()
		{
			return false;
		}

		// Token: 0x06005ECB RID: 24267 RVA: 0x0001ED85 File Offset: 0x0001CF85
		public bool CanShowLeaderboardResult()
		{
			return false;
		}

		// Token: 0x06005ECC RID: 24268 RVA: 0x0001ED88 File Offset: 0x0001CF88
		public bool ShouldEnforceGetLeaderboard()
		{
			return false;
		}

		// Token: 0x06005ECD RID: 24269 RVA: 0x0001ED8B File Offset: 0x0001CF8B
		public bool HasAvailableLeaderboardData()
		{
			return false;
		}

		// Token: 0x06005ECE RID: 24270 RVA: 0x0001ED8E File Offset: 0x0001CF8E
		public bool IsInLocalTimeFinishedClaimable()
		{
			return false;
		}

		// Token: 0x06005ECF RID: 24271 RVA: 0x0001ED91 File Offset: 0x0001CF91
		public bool CanShowClaimButton()
		{
			return false;
		}

		// Token: 0x06005ED0 RID: 24272 RVA: 0x0001ED94 File Offset: 0x0001CF94
		public bool IsLeaderboardEntitySelectable()
		{
			return false;
		}

		// Token: 0x06005ED1 RID: 24273 RVA: 0x0001ED97 File Offset: 0x0001CF97
		public bool IsClaimed()
		{
			return false;
		}

		// Token: 0x06005ED2 RID: 24274 RVA: 0x0001ED9A File Offset: 0x0001CF9A
		public bool CanShowAreYouSure()
		{
			return false;
		}

		// Token: 0x06005ED3 RID: 24275 RVA: 0x0001ED9D File Offset: 0x0001CF9D
		public bool CanShowProgressIncrease()
		{
			return false;
		}

		// Token: 0x06005ED4 RID: 24276 RVA: 0x0001EDA0 File Offset: 0x0001CFA0
		public bool TryGrantRewards(out RewardModel rewards)
		{
			rewards = null;
			return false;
		}

		// Token: 0x06005ED5 RID: 24277 RVA: 0x0001EDA6 File Offset: 0x0001CFA6
		private bool TryGetRewardsOfRank(long rank, out RewardModel rewardModel)
		{
			rewardModel = null;
			return false;
		}

		// Token: 0x06005ED6 RID: 24278 RVA: 0x0001EDAC File Offset: 0x0001CFAC
		private List<RewardModel> GetEloRewards(int elo)
		{
			return null;
		}

		// Token: 0x06005ED7 RID: 24279 RVA: 0x0002A75C File Offset: 0x0002895C
		public PromotionInfo GetPromotionInfo()
		{
			return default(PromotionInfo);
		}

		// Token: 0x06005ED8 RID: 24280 RVA: 0x0001EDAF File Offset: 0x0001CFAF
		public int GetCurrentElo()
		{
			return 0;
		}

		// Token: 0x06005ED9 RID: 24281 RVA: 0x0002A774 File Offset: 0x00028974
		public DateTime GetEndDate()
		{
			return default(DateTime);
		}

		// Token: 0x06005EDA RID: 24282 RVA: 0x0001EDB2 File Offset: 0x0001CFB2
		public int GetRemainingSecondsToPreJoinWindow()
		{
			return 0;
		}

		// Token: 0x06005EDB RID: 24283 RVA: 0x0001EDB5 File Offset: 0x0001CFB5
		public void SavePreClaimState()
		{
		}

		// Token: 0x06005EDC RID: 24284 RVA: 0x0001EDB7 File Offset: 0x0001CFB7
		public void SaveTournamentRewardClaimState()
		{
		}

		// Token: 0x06005EDD RID: 24285 RVA: 0x0001EDB9 File Offset: 0x0001CFB9
		public bool IsTournamentRewardAlreadyClaimed()
		{
			return false;
		}

		// Token: 0x06005EDE RID: 24286 RVA: 0x0001EDBC File Offset: 0x0001CFBC
		public void SavePromotionAnimationShownState()
		{
		}

		// Token: 0x06005EDF RID: 24287 RVA: 0x0001EDBE File Offset: 0x0001CFBE
		public bool IsPromotionAnimationAlreadyShown()
		{
			return false;
		}

		// Token: 0x06005EE0 RID: 24288 RVA: 0x0001EDC1 File Offset: 0x0001CFC1
		public int GetDemotionCountInCurrentElo()
		{
			return 0;
		}

		// Token: 0x06005EE1 RID: 24289 RVA: 0x0001EDC4 File Offset: 0x0001CFC4
		public int GetPromotionCountOfElo(int elo)
		{
			return 0;
		}

		// Token: 0x06005EE2 RID: 24290 RVA: 0x0001EDC7 File Offset: 0x0001CFC7
		private void AttemptToIncreaseProfileWinCount()
		{
		}

		// Token: 0x06005EE3 RID: 24291 RVA: 0x0001EDC9 File Offset: 0x0001CFC9
		public string GetEloLocalizationKey(int elo)
		{
			return null;
		}

		// Token: 0x06005EE4 RID: 24292 RVA: 0x0002A78C File Offset: 0x0002898C
		public ChampionsLeagueProfileData GetProfileData()
		{
			return default(ChampionsLeagueProfileData);
		}

		// Token: 0x06005EE5 RID: 24293 RVA: 0x0001EDCC File Offset: 0x0001CFCC
		private void FetchCurrentEvent()
		{
		}

		// Token: 0x06005EE6 RID: 24294 RVA: 0x0001EDCE File Offset: 0x0001CFCE
		private void FetchOnTimerEnd()
		{
		}

		// Token: 0x06005EE7 RID: 24295 RVA: 0x0001EDD0 File Offset: 0x0001CFD0
		public void OnLevelWin()
		{
		}

		// Token: 0x06005EE8 RID: 24296 RVA: 0x0001EDD2 File Offset: 0x0001CFD2
		public void FinishEvent()
		{
		}

		// Token: 0x06005EE9 RID: 24297 RVA: 0x0001EDD4 File Offset: 0x0001CFD4
		public void ForceFetchCurrentEvent()
		{
		}

		// Token: 0x06005EEA RID: 24298 RVA: 0x0001EDD6 File Offset: 0x0001CFD6
		private Task SendGetLeaderboardRequestAsync()
		{
			return null;
		}

		// Token: 0x06005EEB RID: 24299 RVA: 0x0001EDD9 File Offset: 0x0001CFD9
		private Task SendGetPreJoinScoreRequestAsync()
		{
			return null;
		}

		// Token: 0x06005EEC RID: 24300 RVA: 0x0001EDDC File Offset: 0x0001CFDC
		private Task SendPreJoinRequestAsync()
		{
			return null;
		}

		// Token: 0x06005EED RID: 24301 RVA: 0x0001EDDF File Offset: 0x0001CFDF
		private void FetchAndClearPreJoinRequestState()
		{
		}

		// Token: 0x06005EEE RID: 24302 RVA: 0x0001EDE1 File Offset: 0x0001CFE1
		public Task<bool> SendJoinRequestAsync()
		{
			return null;
		}

		// Token: 0x06005EEF RID: 24303 RVA: 0x0001EDE4 File Offset: 0x0001CFE4
		public Task<bool> SendClaimRequestAsync()
		{
			return null;
		}

		// Token: 0x06005EF0 RID: 24304 RVA: 0x0001EDE7 File Offset: 0x0001CFE7
		private bool IsTournamentIdValid(string tournamentId)
		{
			return false;
		}

		// Token: 0x06005EF1 RID: 24305 RVA: 0x0001EDEA File Offset: 0x0001CFEA
		private bool ValidateResponse<T>(ApiResponse<T> response)
		{
			return false;
		}

		// Token: 0x06005EF2 RID: 24306 RVA: 0x0001EDED File Offset: 0x0001CFED
		public void ResetLeaderboardCheat()
		{
		}

		// Token: 0x06005EF3 RID: 24307 RVA: 0x0001EDEF File Offset: 0x0001CFEF
		public void SetPreviousScoreOnQuit()
		{
		}

		// Token: 0x06005EF4 RID: 24308 RVA: 0x0001EDF1 File Offset: 0x0001CFF1
		public bool ShouldPlayPlayButtonAnimation()
		{
			return false;
		}

		// Token: 0x06005EF5 RID: 24309 RVA: 0x0001EDF4 File Offset: 0x0001CFF4
		public bool IsCrownEnabled()
		{
			return false;
		}

		// Token: 0x06005EF6 RID: 24310 RVA: 0x0001EDF7 File Offset: 0x0001CFF7
		public void IncreaseProgressBy10Cheat()
		{
		}

		// Token: 0x06005EF7 RID: 24311 RVA: 0x0001EDF9 File Offset: 0x0001CFF9
		public ChampionsLeagueSessionCacheModel GetSessionCacheModel()
		{
			return null;
		}

		// Token: 0x06005EF8 RID: 24312 RVA: 0x0001EDFC File Offset: 0x0001CFFC
		public string GetTournamentId()
		{
			return null;
		}

		// Token: 0x06005EF9 RID: 24313 RVA: 0x0001EDFF File Offset: 0x0001CFFF
		public long GetStartTimeAsUnix()
		{
			return 0L;
		}

		// Token: 0x06005EFA RID: 24314 RVA: 0x0001EE03 File Offset: 0x0001D003
		public int GetRemainingSecondsOfEvent()
		{
			return 0;
		}

		// Token: 0x06005EFB RID: 24315 RVA: 0x0001EE06 File Offset: 0x0001D006
		public void SavePreviousPromotionInfo(PromotionInfo promotionInfo)
		{
		}

		// Token: 0x06005EFC RID: 24316 RVA: 0x0001EE08 File Offset: 0x0001D008
		public int GetPreviousPromotionInfo()
		{
			return 0;
		}

		// Token: 0x06005EFD RID: 24317 RVA: 0x0001EE0B File Offset: 0x0001D00B
		public int GetPlayerCountInTheLeague()
		{
			return 0;
		}

		// Token: 0x06005EFE RID: 24318 RVA: 0x0001EE0E File Offset: 0x0001D00E
		public int GetLeaderScore()
		{
			return 0;
		}

		// Token: 0x06005EFF RID: 24319 RVA: 0x0001EE11 File Offset: 0x0001D011
		public int GetJoinStateForAnalyticsEvents()
		{
			return 0;
		}

		// Token: 0x06005F00 RID: 24320 RVA: 0x0001EE14 File Offset: 0x0001D014
		public bool CanShowLeaguePoster()
		{
			return false;
		}

		// Token: 0x06005F01 RID: 24321 RVA: 0x0001EE17 File Offset: 0x0001D017
		public bool CanSelectLeaguePoster()
		{
			return false;
		}

		// Token: 0x06005F02 RID: 24322 RVA: 0x0001EE1A File Offset: 0x0001D01A
		public bool GetPosterSelected()
		{
			return false;
		}

		// Token: 0x06005F03 RID: 24323 RVA: 0x0001EE1D File Offset: 0x0001D01D
		public void SetPosterSelected(bool selected)
		{
		}

		// Token: 0x0400370A RID: 14090
		private readonly ChampionsLeagueStateService _stateService;

		// Token: 0x0400370B RID: 14091
		private readonly ChampionsLeagueRemoteService _championsLeagueRemoteService;

		// Token: 0x0400370C RID: 14092
		private readonly ChampionsLeagueDataService _championsLeagueDataService;

		// Token: 0x0400370D RID: 14093
		private readonly IPlayerService _playerService;

		// Token: 0x0400370E RID: 14094
		private readonly RemoteConfigs _remoteConfigs;

		// Token: 0x0400370F RID: 14095
		private readonly CustomUpdater _customUpdater;

		// Token: 0x04003710 RID: 14096
		private bool _isInInvalidState;

		// Token: 0x04003711 RID: 14097
		private bool _isPreJoinRequestScheduled;

		// Token: 0x04003712 RID: 14098
		private SecondTimer _secondTimer;
	}
}
