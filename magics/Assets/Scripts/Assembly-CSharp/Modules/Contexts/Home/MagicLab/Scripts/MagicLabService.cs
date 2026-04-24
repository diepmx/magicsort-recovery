using System;
using System.Collections.Generic;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Contexts.Home.MagicLab.Scripts.UI;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.MagicLab.Scripts
{
	// Token: 0x02000924 RID: 2340
	public class MagicLabService : IRestartableService, IService, IInitializable, IDisposable, IIntervalUpdate, IDataInitializable
	{
		// Token: 0x17000E74 RID: 3700
		// (get) Token: 0x06004DFB RID: 19963 RVA: 0x00019806 File Offset: 0x00017A06
		public MagicLabStateService StateService
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06004DFC RID: 19964 RVA: 0x00019809 File Offset: 0x00017A09
		public MagicLabService(MagicLabDataService magicLabDataService, MagicLabRemoteService magicLabRemoteService, MagicLabStateService magicLabStateService, CustomUpdater customUpdater, RemoteConfigs remoteConfigs, RewardService rewardService)
		{
		}

		// Token: 0x06004DFD RID: 19965 RVA: 0x00019811 File Offset: 0x00017A11
		public void Initialize()
		{
		}

		// Token: 0x06004DFE RID: 19966 RVA: 0x00019813 File Offset: 0x00017A13
		public void InitializeData()
		{
		}

		// Token: 0x06004DFF RID: 19967 RVA: 0x00019815 File Offset: 0x00017A15
		public void Dispose()
		{
		}

		// Token: 0x06004E00 RID: 19968 RVA: 0x00019817 File Offset: 0x00017A17
		public void IntervalUpdate()
		{
		}

		// Token: 0x06004E01 RID: 19969 RVA: 0x00019819 File Offset: 0x00017A19
		public void TryFetchCurrentEvent()
		{
		}

		// Token: 0x06004E02 RID: 19970 RVA: 0x0001981B File Offset: 0x00017A1B
		private void FetchCurrentEvent()
		{
		}

		// Token: 0x06004E03 RID: 19971 RVA: 0x0001981D File Offset: 0x00017A1D
		private void TryStartNewEvent(MagicLabEventInfoResponse magicLabEventInfoResponse, int eventType)
		{
		}

		// Token: 0x06004E04 RID: 19972 RVA: 0x0001981F File Offset: 0x00017A1F
		public MagicLabViewModel GetViewModel()
		{
			return null;
		}

		// Token: 0x06004E05 RID: 19973 RVA: 0x00019822 File Offset: 0x00017A22
		private static RewardModel GetStageRewardModel(MagicLabStage stage)
		{
			return null;
		}

		// Token: 0x06004E06 RID: 19974 RVA: 0x00019825 File Offset: 0x00017A25
		public void TryIncreaseTaskProgress(MagicLabTaskType taskType, int amount = 1)
		{
		}

		// Token: 0x06004E07 RID: 19975 RVA: 0x00019827 File Offset: 0x00017A27
		public void TryReachTaskProgress(MagicLabTaskType taskType, int reachedProgress)
		{
		}

		// Token: 0x06004E08 RID: 19976 RVA: 0x00019829 File Offset: 0x00017A29
		public void TryReachTaskStepsOnEventStart()
		{
		}

		// Token: 0x06004E09 RID: 19977 RVA: 0x0001982B File Offset: 0x00017A2B
		public int GetRemainingSeconds()
		{
			return 0;
		}

		// Token: 0x06004E0A RID: 19978 RVA: 0x0001982E File Offset: 0x00017A2E
		public int GetRemainingSecondsOfEvent()
		{
			return 0;
		}

		// Token: 0x06004E0B RID: 19979 RVA: 0x0002A15C File Offset: 0x0002835C
		private DateTime ConvertToUtc(long time)
		{
			return default(DateTime);
		}

		// Token: 0x06004E0C RID: 19980 RVA: 0x0002A174 File Offset: 0x00028374
		public DateTime GetEndDate()
		{
			return default(DateTime);
		}

		// Token: 0x06004E0D RID: 19981 RVA: 0x00019831 File Offset: 0x00017A31
		public void ClaimEvent()
		{
		}

		// Token: 0x06004E0E RID: 19982 RVA: 0x00019833 File Offset: 0x00017A33
		public string GetEventId()
		{
			return null;
		}

		// Token: 0x06004E0F RID: 19983 RVA: 0x00019836 File Offset: 0x00017A36
		public long GetStartTimeAsUnix()
		{
			return 0L;
		}

		// Token: 0x06004E10 RID: 19984 RVA: 0x0001983A File Offset: 0x00017A3A
		public void MarkEventIntroducedEverInLifeTime()
		{
		}

		// Token: 0x06004E11 RID: 19985 RVA: 0x0001983C File Offset: 0x00017A3C
		public bool TryGetClaimableStages(out List<int> rewardModels)
		{
			rewardModels = null;
			return false;
		}

		// Token: 0x06004E12 RID: 19986 RVA: 0x00019842 File Offset: 0x00017A42
		public bool TryGetStageRewardsIfEligible(int stageId, out List<RewardModel> rewardModels)
		{
			rewardModels = null;
			return false;
		}

		// Token: 0x06004E13 RID: 19987 RVA: 0x00019848 File Offset: 0x00017A48
		public bool IsStageRewardsEligible(int stageId)
		{
			return false;
		}

		// Token: 0x06004E14 RID: 19988 RVA: 0x0001984B File Offset: 0x00017A4B
		public void TryClaimStage(int stageId)
		{
		}

		// Token: 0x06004E15 RID: 19989 RVA: 0x0001984D File Offset: 0x00017A4D
		public bool IsLastSeenStageRewardEligible()
		{
			return false;
		}

		// Token: 0x06004E16 RID: 19990 RVA: 0x00019850 File Offset: 0x00017A50
		public bool ShouldShowTwoTasksCompletedForcePopUp()
		{
			return false;
		}

		// Token: 0x06004E17 RID: 19991 RVA: 0x00019853 File Offset: 0x00017A53
		public void SyncLastSeen()
		{
		}

		// Token: 0x06004E18 RID: 19992 RVA: 0x00019855 File Offset: 0x00017A55
		public bool ShouldShowAlertView()
		{
			return false;
		}

		// Token: 0x06004E19 RID: 19993 RVA: 0x00019858 File Offset: 0x00017A58
		public int GetCurrentStage()
		{
			return 0;
		}

		// Token: 0x06004E1A RID: 19994 RVA: 0x0001985B File Offset: 0x00017A5B
		public int GetRemainingTaskInStage(int stageId)
		{
			return 0;
		}

		// Token: 0x06004E1B RID: 19995 RVA: 0x0001985E File Offset: 0x00017A5E
		public int GetCompletedTaskCountInStage(int stageId)
		{
			return 0;
		}

		// Token: 0x06004E1C RID: 19996 RVA: 0x00019861 File Offset: 0x00017A61
		public int GetCompletedStageCount()
		{
			return 0;
		}

		// Token: 0x06004E1D RID: 19997 RVA: 0x00019864 File Offset: 0x00017A64
		public int GetClaimedChestCount()
		{
			return 0;
		}

		// Token: 0x06004E1E RID: 19998 RVA: 0x00019867 File Offset: 0x00017A67
		public string GetSegment()
		{
			return null;
		}

		// Token: 0x06004E1F RID: 19999 RVA: 0x0001986A File Offset: 0x00017A6A
		private bool CanAutoClaimEvent()
		{
			return false;
		}

		// Token: 0x06004E20 RID: 20000 RVA: 0x0001986D File Offset: 0x00017A6D
		public string GetReadableEventId()
		{
			return null;
		}

		// Token: 0x04002CDB RID: 11483
		private MagicLabDataService _magicLabDataService;

		// Token: 0x04002CDC RID: 11484
		private MagicLabRemoteService _magicLabRemoteService;

		// Token: 0x04002CDD RID: 11485
		private MagicLabStateService _magicLabStateService;

		// Token: 0x04002CDE RID: 11486
		private CustomUpdater _customUpdater;

		// Token: 0x04002CDF RID: 11487
		private RemoteConfigs _remoteConfigs;

		// Token: 0x04002CE0 RID: 11488
		private RewardService _rewardService;
	}
}
