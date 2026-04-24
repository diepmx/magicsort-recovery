using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Contexts.Home.MagicLab.Scripts;
using Modules.Infrastructure.Common.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.MagicStreakGAE.Scripts
{
	// Token: 0x020008DA RID: 2266
	public class MagicStreakGaeService : IRestartableService, IService, IInitializable, IDisposable, IIntervalUpdate, IDataInitializable
	{
		// Token: 0x17000DC9 RID: 3529
		// (get) Token: 0x06004A76 RID: 19062 RVA: 0x0002A024 File Offset: 0x00028224
		public MagicStreakGaeViewCache ViewCache
		{
			get
			{
				return default(MagicStreakGaeViewCache);
			}
		}

		// Token: 0x17000DCA RID: 3530
		// (get) Token: 0x06004A77 RID: 19063 RVA: 0x0001867A File Offset: 0x0001687A
		public MagicStreakGaeStateService StateService
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06004A78 RID: 19064 RVA: 0x0001867D File Offset: 0x0001687D
		public MagicStreakGaeService(RemoteConfigs remoteConfigs, MagicStreakGaeStateService stateService, MagicStreakGaeRemoteService remoteService, MagicStreakGaeDataService dataService, CustomUpdater customUpdater, IPlayerService playerService, SegmentService segmentService, MagicLabService magicLabService)
		{
		}

		// Token: 0x06004A79 RID: 19065 RVA: 0x00018685 File Offset: 0x00016885
		public void Initialize()
		{
		}

		// Token: 0x06004A7A RID: 19066 RVA: 0x00018687 File Offset: 0x00016887
		public void Dispose()
		{
		}

		// Token: 0x06004A7B RID: 19067 RVA: 0x00018689 File Offset: 0x00016889
		public void InitializeData()
		{
		}

		// Token: 0x06004A7C RID: 19068 RVA: 0x0001868B File Offset: 0x0001688B
		public void CacheViewModel()
		{
		}

		// Token: 0x06004A7D RID: 19069 RVA: 0x0001868D File Offset: 0x0001688D
		public int GetCurrentStreakMultiplierIndex()
		{
			return 0;
		}

		// Token: 0x06004A7E RID: 19070 RVA: 0x00018690 File Offset: 0x00016890
		public void IntervalUpdate()
		{
		}

		// Token: 0x06004A7F RID: 19071 RVA: 0x00018692 File Offset: 0x00016892
		public bool ShouldShowAreYouSure()
		{
			return false;
		}

		// Token: 0x06004A80 RID: 19072 RVA: 0x00018695 File Offset: 0x00016895
		public int GetRewardStepsCount()
		{
			return 0;
		}

		// Token: 0x06004A81 RID: 19073 RVA: 0x00018698 File Offset: 0x00016898
		public List<MagicStreakGaeRewardStepModel> GetRewardSteps()
		{
			return null;
		}

		// Token: 0x06004A82 RID: 19074 RVA: 0x0001869B File Offset: 0x0001689B
		public void CacheLastSeenProgressBarValues()
		{
		}

		// Token: 0x06004A83 RID: 19075 RVA: 0x0001869D File Offset: 0x0001689D
		private void CacheMultipliers()
		{
		}

		// Token: 0x06004A84 RID: 19076 RVA: 0x0001869F File Offset: 0x0001689F
		public List<int> GetStreakMultipliers()
		{
			return null;
		}

		// Token: 0x06004A85 RID: 19077 RVA: 0x000186A2 File Offset: 0x000168A2
		private int GetStepIndexInRewards()
		{
			return 0;
		}

		// Token: 0x06004A86 RID: 19078 RVA: 0x000186A5 File Offset: 0x000168A5
		private int GetTotalHatCountInRewards()
		{
			return 0;
		}

		// Token: 0x06004A87 RID: 19079 RVA: 0x0002A03C File Offset: 0x0002823C
		public DateTime GetEndDateUtc()
		{
			return default(DateTime);
		}

		// Token: 0x06004A88 RID: 19080 RVA: 0x000186A8 File Offset: 0x000168A8
		private void CreateRewardElementViewModels()
		{
		}

		// Token: 0x06004A89 RID: 19081 RVA: 0x000186AA File Offset: 0x000168AA
		private List<MagicStreakGaeRewardElementViewModel> GetProgressbarAllRewards(int totalRewardScore)
		{
			return null;
		}

		// Token: 0x06004A8A RID: 19082 RVA: 0x000186AD File Offset: 0x000168AD
		private int CalculateCurrentRewardIndex(int totalRewardScore)
		{
			return 0;
		}

		// Token: 0x06004A8B RID: 19083 RVA: 0x000186B0 File Offset: 0x000168B0
		public bool IsLocalTimeIsUp()
		{
			return false;
		}

		// Token: 0x06004A8C RID: 19084 RVA: 0x000186B3 File Offset: 0x000168B3
		public bool IsAllStepsAreClaimed()
		{
			return false;
		}

		// Token: 0x06004A8D RID: 19085 RVA: 0x000186B6 File Offset: 0x000168B6
		public bool IsOnGrandPrize()
		{
			return false;
		}

		// Token: 0x06004A8E RID: 19086 RVA: 0x000186B9 File Offset: 0x000168B9
		public void OnLevelWin()
		{
		}

		// Token: 0x06004A8F RID: 19087 RVA: 0x000186BB File Offset: 0x000168BB
		public void OnLevelLose()
		{
		}

		// Token: 0x06004A90 RID: 19088 RVA: 0x000186BD File Offset: 0x000168BD
		private void TryFetchCurrentEvent()
		{
		}

		// Token: 0x06004A91 RID: 19089 RVA: 0x000186BF File Offset: 0x000168BF
		private void FetchCurrentEvent()
		{
		}

		// Token: 0x06004A92 RID: 19090 RVA: 0x000186C1 File Offset: 0x000168C1
		private void ScheduleEventFetchOnTimerEnd()
		{
		}

		// Token: 0x06004A93 RID: 19091 RVA: 0x000186C3 File Offset: 0x000168C3
		private void ChangeEventCache(MagicStreakGaeResponseModel responseData)
		{
		}

		// Token: 0x06004A94 RID: 19092 RVA: 0x000186C5 File Offset: 0x000168C5
		private void ResetRewardScoreAndStreakMultiplierIndex()
		{
		}

		// Token: 0x06004A95 RID: 19093 RVA: 0x000186C7 File Offset: 0x000168C7
		private List<MagicStreakGaeStepViewModel> GetMagicStreakGaeAnimationSteps()
		{
			return null;
		}

		// Token: 0x06004A96 RID: 19094 RVA: 0x0002A054 File Offset: 0x00028254
		private MagicStreakGaeAnimationType GetAnimationType(List<MagicStreakGaeStepViewModel> steps)
		{
			return MagicStreakGaeAnimationType.NoAnimation;
		}

		// Token: 0x06004A97 RID: 19095 RVA: 0x0002A06C File Offset: 0x0002826C
		public MagicStreakGaeStepViewModel GetViewModel(bool getLastSeenView = false)
		{
			return default(MagicStreakGaeStepViewModel);
		}

		// Token: 0x06004A98 RID: 19096 RVA: 0x0002A084 File Offset: 0x00028284
		private MagicStreakGaeProgressViewModel GetMultiplierBarViewModel(bool shouldUseLastSeenValue = false)
		{
			return default(MagicStreakGaeProgressViewModel);
		}

		// Token: 0x06004A99 RID: 19097 RVA: 0x000186CA File Offset: 0x000168CA
		public void IncreaseScoreAndStreakMultiplier()
		{
		}

		// Token: 0x06004A9A RID: 19098 RVA: 0x000186CC File Offset: 0x000168CC
		private void TryIncreaseWinMagicStreakGaeCount()
		{
		}

		// Token: 0x06004A9B RID: 19099 RVA: 0x000186CE File Offset: 0x000168CE
		public List<RewardModel> GetEarnedRewardsAndSendStepCompletedEvent()
		{
			return null;
		}

		// Token: 0x06004A9C RID: 19100 RVA: 0x000186D1 File Offset: 0x000168D1
		private void OnStepReached(MagicStreakGaeRewardStepModel rewardStep, int stepRank)
		{
		}

		// Token: 0x06004A9D RID: 19101 RVA: 0x000186D3 File Offset: 0x000168D3
		private void ClearPlayOnCountBetweenSteps()
		{
		}

		// Token: 0x06004A9E RID: 19102 RVA: 0x000186D5 File Offset: 0x000168D5
		public int GetPlayOnCountBetweenSteps()
		{
			return 0;
		}

		// Token: 0x06004A9F RID: 19103 RVA: 0x000186D8 File Offset: 0x000168D8
		public int GetCumulativePlayOnCount()
		{
			return 0;
		}

		// Token: 0x06004AA0 RID: 19104 RVA: 0x000186DB File Offset: 0x000168DB
		public void TryIncreasePlayOnCount()
		{
		}

		// Token: 0x06004AA1 RID: 19105 RVA: 0x000186DD File Offset: 0x000168DD
		public void ResetStreakMultiplier()
		{
		}

		// Token: 0x06004AA2 RID: 19106 RVA: 0x000186DF File Offset: 0x000168DF
		public int GetStreakCountForAnimation()
		{
			return 0;
		}

		// Token: 0x06004AA3 RID: 19107 RVA: 0x000186E2 File Offset: 0x000168E2
		public void ResetStreakCountForAnimation()
		{
		}

		// Token: 0x06004AA4 RID: 19108 RVA: 0x000186E4 File Offset: 0x000168E4
		public void MarkIntroduced()
		{
		}

		// Token: 0x06004AA5 RID: 19109 RVA: 0x000186E6 File Offset: 0x000168E6
		public void MarkIntroducedEverInLifeTime()
		{
		}

		// Token: 0x06004AA6 RID: 19110 RVA: 0x000186E8 File Offset: 0x000168E8
		public string GetTournamentId()
		{
			return null;
		}

		// Token: 0x06004AA7 RID: 19111 RVA: 0x000186EB File Offset: 0x000168EB
		public long GetEndTimeAsUnix()
		{
			return 0L;
		}

		// Token: 0x06004AA8 RID: 19112 RVA: 0x000186EF File Offset: 0x000168EF
		public long GetStartTimeAsUnix()
		{
			return 0L;
		}

		// Token: 0x06004AA9 RID: 19113 RVA: 0x000186F3 File Offset: 0x000168F3
		public string GetSegment()
		{
			return null;
		}

		// Token: 0x06004AAA RID: 19114 RVA: 0x000186F6 File Offset: 0x000168F6
		public int GetRemainingSeconds()
		{
			return 0;
		}

		// Token: 0x06004AAB RID: 19115 RVA: 0x000186F9 File Offset: 0x000168F9
		public int GetTotalCompletedStepCount()
		{
			return 0;
		}

		// Token: 0x04002AE3 RID: 10979
		private RemoteConfigs _remoteConfigs;

		// Token: 0x04002AE4 RID: 10980
		private MagicStreakGaeStateService _stateService;

		// Token: 0x04002AE5 RID: 10981
		private MagicStreakGaeRemoteService _remoteService;

		// Token: 0x04002AE6 RID: 10982
		private MagicStreakGaeDataService _dataService;

		// Token: 0x04002AE7 RID: 10983
		private CustomUpdater _customUpdater;

		// Token: 0x04002AE8 RID: 10984
		private IPlayerService _playerService;

		// Token: 0x04002AE9 RID: 10985
		private SegmentService _segmentService;

		// Token: 0x04002AEA RID: 10986
		private MagicLabService _magicLabService;

		// Token: 0x04002AEB RID: 10987
		private SecondTimer _secondTimer;

		// Token: 0x04002AEC RID: 10988
		private List<int> _streakMultipliers;

		// Token: 0x04002AED RID: 10989
		private List<MagicStreakGaeRewardElementViewModel> _rewardElementViewModels;

		// Token: 0x04002AEE RID: 10990
		private bool _shouldSyncWithBackend;

		// Token: 0x04002AEF RID: 10991
		private MagicStreakGaeViewCache _viewCache;
	}
}
