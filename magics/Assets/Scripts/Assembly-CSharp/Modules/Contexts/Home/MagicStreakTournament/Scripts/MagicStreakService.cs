using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using Modules.Contexts.Application.Notification.Scripts;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Contexts.Home.MagicStreakTournament.Scripts.UI.Leaderboard;
using Modules.Contexts.Home.MagicStreakTournament.Scripts.UI.Rewards;
using Modules.Contexts.Home.UI.Common.Scripts.LobbyEventController;
using Modules.Infrastructure.Common.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts
{
	// Token: 0x02000882 RID: 2178
	public class MagicStreakService : IRestartableService, IService, IInitializable, IDisposable, IIntervalUpdate, IDataInitializable, ILobbyShownService
	{
		// Token: 0x17000CEF RID: 3311
		// (get) Token: 0x06004650 RID: 18000 RVA: 0x000170EC File Offset: 0x000152EC
		public MagicStreakStateService StateService
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000CF0 RID: 3312
		// (get) Token: 0x06004651 RID: 18001 RVA: 0x000170EF File Offset: 0x000152EF
		public MagicStreakDataService DataService
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06004652 RID: 18002 RVA: 0x000170F2 File Offset: 0x000152F2
		public MagicStreakService(MagicStreakStateService stateService, MagicStreakRemoteService remoteService, MagicStreakDataService dataService, CustomUpdater customUpdater, RemoteConfigs remoteConfigs, IPlayerService playerService, NotificationService notificationService, ProfileSpriteCacheService profileSpriteCacheService)
		{
		}

		// Token: 0x06004653 RID: 18003 RVA: 0x000170FA File Offset: 0x000152FA
		public void Initialize()
		{
		}

		// Token: 0x06004654 RID: 18004 RVA: 0x000170FC File Offset: 0x000152FC
		public void Dispose()
		{
		}

		// Token: 0x06004655 RID: 18005 RVA: 0x000170FE File Offset: 0x000152FE
		public void IntervalUpdate()
		{
		}

		// Token: 0x06004656 RID: 18006 RVA: 0x00017100 File Offset: 0x00015300
		public void InitializeData()
		{
		}

		// Token: 0x06004657 RID: 18007 RVA: 0x00017102 File Offset: 0x00015302
		public void ClaimTournamentReward()
		{
		}

		// Token: 0x06004658 RID: 18008 RVA: 0x00017104 File Offset: 0x00015304
		private void TryFetchCurrentEvent()
		{
		}

		// Token: 0x06004659 RID: 18009 RVA: 0x00017106 File Offset: 0x00015306
		private MagicStreakTournamentRequestModel CreateRequestModel()
		{
			return null;
		}

		// Token: 0x0600465A RID: 18010 RVA: 0x00017109 File Offset: 0x00015309
		private void FetchCurrentEvent()
		{
		}

		// Token: 0x0600465B RID: 18011 RVA: 0x0001710B File Offset: 0x0001530B
		private void SendClaimRequest()
		{
		}

		// Token: 0x0600465C RID: 18012 RVA: 0x0001710D File Offset: 0x0001530D
		private void ChangeTournamentCache(MagicStreakTournamentResponse response)
		{
		}

		// Token: 0x0600465D RID: 18013 RVA: 0x0001710F File Offset: 0x0001530F
		private void CacheProfileImages()
		{
		}

		// Token: 0x0600465E RID: 18014 RVA: 0x00017111 File Offset: 0x00015311
		public void OnFeatureIntroduced()
		{
		}

		// Token: 0x0600465F RID: 18015 RVA: 0x00017113 File Offset: 0x00015313
		public List<MagicStreakTournamentLeaderboardPlayerViewModel> GetLeaderboard()
		{
			return null;
		}

		// Token: 0x06004660 RID: 18016 RVA: 0x00017116 File Offset: 0x00015316
		private void UpdateLeaderboard()
		{
		}

		// Token: 0x06004661 RID: 18017 RVA: 0x00017118 File Offset: 0x00015318
		private List<MagicStreakTournamentLeaderboardPlayerViewModel> CreateLeaderboard(MagicStreakTournamentModel cachedModel)
		{
			return null;
		}

		// Token: 0x06004662 RID: 18018 RVA: 0x0001711B File Offset: 0x0001531B
		private int ChoosePlayerScore(bool isMe, bool isFinished, int localScore, int remoteScore)
		{
			return 0;
		}

		// Token: 0x06004663 RID: 18019 RVA: 0x0001711E File Offset: 0x0001531E
		private void AssignTournamentRewardsAndSetRanks(List<MagicStreakTournamentLeaderboardPlayerViewModel> sortedLeaderboard)
		{
		}

		// Token: 0x06004664 RID: 18020 RVA: 0x00017120 File Offset: 0x00015320
		private void AssignTournamentRewardToPlayer(MagicStreakTournamentLeaderboardPlayerViewModel player, int rankIndex, TournamentRewards rewardsConfig)
		{
		}

		// Token: 0x06004665 RID: 18021 RVA: 0x00017122 File Offset: 0x00015322
		public int GetRemainingSeconds()
		{
			return 0;
		}

		// Token: 0x06004666 RID: 18022 RVA: 0x00029ED4 File Offset: 0x000280D4
		public DateTime GetEndDate()
		{
			return default(DateTime);
		}

		// Token: 0x06004667 RID: 18023 RVA: 0x00017125 File Offset: 0x00015325
		private void ScheduleLeaderboardFetchOnTimerEnd()
		{
		}

		// Token: 0x06004668 RID: 18024 RVA: 0x00017127 File Offset: 0x00015327
		public void SendSetScoreRequest()
		{
		}

		// Token: 0x06004669 RID: 18025 RVA: 0x00029EEC File Offset: 0x000280EC
		public MagicStreakTournamentPopupStateType GetPopupState()
		{
			return MagicStreakTournamentPopupStateType.Disable;
		}

		// Token: 0x0600466A RID: 18026 RVA: 0x00017129 File Offset: 0x00015329
		public void IncreaseAllScores()
		{
		}

		// Token: 0x0600466B RID: 18027 RVA: 0x0001712B File Offset: 0x0001532B
		private void IncreaseTournamentScore(int scoreIncrement)
		{
		}

		// Token: 0x0600466C RID: 18028 RVA: 0x0001712D File Offset: 0x0001532D
		private void IncreaseProgressbarRewardScore(int scoreIncrement)
		{
		}

		// Token: 0x0600466D RID: 18029 RVA: 0x0001712F File Offset: 0x0001532F
		private void ResetProgressbarRewardScoreAndMultiplierIndex()
		{
		}

		// Token: 0x0600466E RID: 18030 RVA: 0x00017131 File Offset: 0x00015331
		public void CacheLastSeenProgressbarValues()
		{
		}

		// Token: 0x0600466F RID: 18031 RVA: 0x00017133 File Offset: 0x00015333
		[CanBeNull]
		public List<RewardModel> GetEarnedProgressbarRewards()
		{
			return null;
		}

		// Token: 0x06004670 RID: 18032 RVA: 0x00017136 File Offset: 0x00015336
		public void ResetProgressbarLobbyRewardAnimationCache()
		{
		}

		// Token: 0x06004671 RID: 18033 RVA: 0x00017138 File Offset: 0x00015338
		public bool ShouldPlayProgressbarRewardAnimationLobbyReturn()
		{
			return false;
		}

		// Token: 0x06004672 RID: 18034 RVA: 0x0001713B File Offset: 0x0001533B
		private void IncreaseMultiplier()
		{
		}

		// Token: 0x06004673 RID: 18035 RVA: 0x0001713D File Offset: 0x0001533D
		public int GetCurrentMultiplierIndex()
		{
			return 0;
		}

		// Token: 0x06004674 RID: 18036 RVA: 0x00017140 File Offset: 0x00015340
		public void CacheMultiplierDataOnLevelStart()
		{
		}

		// Token: 0x06004675 RID: 18037 RVA: 0x00017142 File Offset: 0x00015342
		public void ResetMultiplierOnLevelEnd()
		{
		}

		// Token: 0x06004676 RID: 18038 RVA: 0x00017144 File Offset: 0x00015344
		public void ResetStreakCountForAnimation()
		{
		}

		// Token: 0x06004677 RID: 18039 RVA: 0x00017146 File Offset: 0x00015346
		public int GetStreakCountForAnimation()
		{
			return 0;
		}

		// Token: 0x06004678 RID: 18040 RVA: 0x00017149 File Offset: 0x00015349
		public int GetAddedTournamentScoreForAnimation()
		{
			return 0;
		}

		// Token: 0x06004679 RID: 18041 RVA: 0x0001714C File Offset: 0x0001534C
		public void SendGetLeaderboardRequest()
		{
		}

		// Token: 0x0600467A RID: 18042 RVA: 0x0001714E File Offset: 0x0001534E
		public int GetRank()
		{
			return 0;
		}

		// Token: 0x0600467B RID: 18043 RVA: 0x00017151 File Offset: 0x00015351
		public int GetLiveOpsStateForLevelEvent()
		{
			return 0;
		}

		// Token: 0x0600467C RID: 18044 RVA: 0x00017154 File Offset: 0x00015354
		public int GetRankIndex()
		{
			return 0;
		}

		// Token: 0x0600467D RID: 18045 RVA: 0x00017157 File Offset: 0x00015357
		private void CreateProgressbarRewards()
		{
		}

		// Token: 0x0600467E RID: 18046 RVA: 0x00017159 File Offset: 0x00015359
		public List<MagicStreakProgressbarRewardElementViewModel> GetProgressbarAllRewards()
		{
			return null;
		}

		// Token: 0x0600467F RID: 18047 RVA: 0x0001715C File Offset: 0x0001535C
		[CanBeNull]
		public RewardModel GetProgressbarCurrentReward()
		{
			return null;
		}

		// Token: 0x06004680 RID: 18048 RVA: 0x0001715F File Offset: 0x0001535F
		public int GetCurrentProgressbarRewardIndex()
		{
			return 0;
		}

		// Token: 0x06004681 RID: 18049 RVA: 0x00017162 File Offset: 0x00015362
		public int GetCurrentProgressbarRewardStepScore()
		{
			return 0;
		}

		// Token: 0x06004682 RID: 18050 RVA: 0x00017165 File Offset: 0x00015365
		public int GetCurrentProgressbarRewardStepMaxScore()
		{
			return 0;
		}

		// Token: 0x06004683 RID: 18051 RVA: 0x00017168 File Offset: 0x00015368
		public float GetCurrentProgressbarRatio()
		{
			return 0f;
		}

		// Token: 0x06004684 RID: 18052 RVA: 0x0001716F File Offset: 0x0001536F
		public float GetLastProgressbarRatio()
		{
			return 0f;
		}

		// Token: 0x06004685 RID: 18053 RVA: 0x00017176 File Offset: 0x00015376
		private void CacheMultipliers()
		{
		}

		// Token: 0x06004686 RID: 18054 RVA: 0x00017178 File Offset: 0x00015378
		public List<int> GetMultipliers()
		{
			return null;
		}

		// Token: 0x06004687 RID: 18055 RVA: 0x0001717B File Offset: 0x0001537B
		public string GetFinalRankText()
		{
			return null;
		}

		// Token: 0x06004688 RID: 18056 RVA: 0x0001717E File Offset: 0x0001537E
		public RewardModel GetTournamentReward()
		{
			return null;
		}

		// Token: 0x06004689 RID: 18057 RVA: 0x00017181 File Offset: 0x00015381
		public bool ShouldForceOpenPopup()
		{
			return false;
		}

		// Token: 0x0600468A RID: 18058 RVA: 0x00017184 File Offset: 0x00015384
		public bool ShouldShowLobbyIcon()
		{
			return false;
		}

		// Token: 0x0600468B RID: 18059 RVA: 0x00017187 File Offset: 0x00015387
		public bool ShouldShowBanner()
		{
			return false;
		}

		// Token: 0x0600468C RID: 18060 RVA: 0x0001718A File Offset: 0x0001538A
		public bool ShouldShowAreYouSure()
		{
			return false;
		}

		// Token: 0x0600468D RID: 18061 RVA: 0x0001718D File Offset: 0x0001538D
		public void OnInProgressPopupShown()
		{
		}

		// Token: 0x0600468E RID: 18062 RVA: 0x0001718F File Offset: 0x0001538F
		private void CacheLastSeenData()
		{
		}

		// Token: 0x0600468F RID: 18063 RVA: 0x00017191 File Offset: 0x00015391
		public void ResetLastSeenData()
		{
		}

		// Token: 0x06004690 RID: 18064 RVA: 0x00017193 File Offset: 0x00015393
		public int GetLastSeenRank()
		{
			return 0;
		}

		// Token: 0x06004691 RID: 18065 RVA: 0x00017196 File Offset: 0x00015396
		public int GetScore()
		{
			return 0;
		}

		// Token: 0x06004692 RID: 18066 RVA: 0x00017199 File Offset: 0x00015399
		public int GetLastSeenScore()
		{
			return 0;
		}

		// Token: 0x06004693 RID: 18067 RVA: 0x0001719C File Offset: 0x0001539C
		public bool IsRankUp()
		{
			return false;
		}

		// Token: 0x06004694 RID: 18068 RVA: 0x0001719F File Offset: 0x0001539F
		public bool IsElapsedNLevelsSinceLastSeen()
		{
			return false;
		}

		// Token: 0x06004695 RID: 18069 RVA: 0x000171A2 File Offset: 0x000153A2
		public bool ShouldShowScrollBar()
		{
			return false;
		}

		// Token: 0x06004696 RID: 18070 RVA: 0x000171A5 File Offset: 0x000153A5
		public bool ShouldSendStat()
		{
			return false;
		}

		// Token: 0x06004697 RID: 18071 RVA: 0x000171A8 File Offset: 0x000153A8
		public int GetStreakCount()
		{
			return 0;
		}

		// Token: 0x06004698 RID: 18072 RVA: 0x000171AB File Offset: 0x000153AB
		public int GetCurrentMultiplier()
		{
			return 0;
		}

		// Token: 0x06004699 RID: 18073 RVA: 0x000171AE File Offset: 0x000153AE
		public long GetStartTimeAsUnix()
		{
			return 0L;
		}

		// Token: 0x0600469A RID: 18074 RVA: 0x000171B2 File Offset: 0x000153B2
		public int GetClaimedProgressbarStepRank()
		{
			return 0;
		}

		// Token: 0x0600469B RID: 18075 RVA: 0x000171B5 File Offset: 0x000153B5
		public int GetNeededScoreForProgressbarCurrentStep()
		{
			return 0;
		}

		// Token: 0x0600469C RID: 18076 RVA: 0x000171B8 File Offset: 0x000153B8
		public RewardModel GetProgressbarClaimedStepReward()
		{
			return null;
		}

		// Token: 0x0600469D RID: 18077 RVA: 0x000171BB File Offset: 0x000153BB
		public int GetTournamentWinCount()
		{
			return 0;
		}

		// Token: 0x0600469E RID: 18078 RVA: 0x000171BE File Offset: 0x000153BE
		private void IncreaseTournamentWinCount()
		{
		}

		// Token: 0x0600469F RID: 18079 RVA: 0x000171C0 File Offset: 0x000153C0
		public bool IsLobbyShown()
		{
			return false;
		}

		// Token: 0x060046A0 RID: 18080 RVA: 0x000171C3 File Offset: 0x000153C3
		public bool IsLobbyGoingToBeShown()
		{
			return false;
		}

		// Token: 0x0400283D RID: 10301
		private RemoteConfigs _remoteConfigs;

		// Token: 0x0400283E RID: 10302
		private MagicStreakStateService _stateService;

		// Token: 0x0400283F RID: 10303
		private MagicStreakRemoteService _remoteService;

		// Token: 0x04002840 RID: 10304
		private MagicStreakDataService _dataService;

		// Token: 0x04002841 RID: 10305
		private CustomUpdater _customUpdater;

		// Token: 0x04002842 RID: 10306
		private IPlayerService _playerService;

		// Token: 0x04002843 RID: 10307
		private NotificationService _notificationService;

		// Token: 0x04002844 RID: 10308
		private ProfileSpriteCacheService _profileSpriteCacheService;

		// Token: 0x04002845 RID: 10309
		private SecondTimer _secondTimer;

		// Token: 0x04002846 RID: 10310
		private List<int> _multipliers;

		// Token: 0x04002847 RID: 10311
		private List<MagicStreakProgressbarRewardElementViewModel> _progressbarRewards;

		// Token: 0x04002848 RID: 10312
		private List<MagicStreakTournamentLeaderboardPlayerViewModel> _cachedLeaderboard;
	}
}
