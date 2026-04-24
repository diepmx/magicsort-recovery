using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Persistence;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.MagicLab.Scripts
{
	// Token: 0x0200091E RID: 2334
	public class MagicLabDataService : IRestartableService, IService, IInitializable, IDisposable, ILateUpdate, IDeletable, ISyncable
	{
		// Token: 0x06004DAC RID: 19884 RVA: 0x00019671 File Offset: 0x00017871
		public MagicLabDataService(ISaveLoad<MagicLabModel> saveLoad)
		{
		}

		// Token: 0x06004DAD RID: 19885 RVA: 0x00019679 File Offset: 0x00017879
		public void Initialize()
		{
		}

		// Token: 0x06004DAE RID: 19886 RVA: 0x0001967B File Offset: 0x0001787B
		public void Dispose()
		{
		}

		// Token: 0x06004DAF RID: 19887 RVA: 0x0001967D File Offset: 0x0001787D
		public void ClaimEvent()
		{
		}

		// Token: 0x06004DB0 RID: 19888 RVA: 0x0001967F File Offset: 0x0001787F
		public void StartNewEvent(MagicLabEventInfoResponse magicLabEventInfoResponse, int eventType)
		{
		}

		// Token: 0x06004DB1 RID: 19889 RVA: 0x00019681 File Offset: 0x00017881
		private RewardModel ConvertRewardListToChestReward(List<RewardModel> rewardModels)
		{
			return null;
		}

		// Token: 0x06004DB2 RID: 19890 RVA: 0x00019684 File Offset: 0x00017884
		public string GetEventId()
		{
			return null;
		}

		// Token: 0x06004DB3 RID: 19891 RVA: 0x00019687 File Offset: 0x00017887
		public bool IsEventCached()
		{
			return false;
		}

		// Token: 0x06004DB4 RID: 19892 RVA: 0x0001968A File Offset: 0x0001788A
		public MagicLabCacheModel GetCachedEventInfo()
		{
			return null;
		}

		// Token: 0x06004DB5 RID: 19893 RVA: 0x0001968D File Offset: 0x0001788D
		public int GetCurrentStage()
		{
			return 0;
		}

		// Token: 0x06004DB6 RID: 19894 RVA: 0x00019690 File Offset: 0x00017890
		public int GetLastSeenStage()
		{
			return 0;
		}

		// Token: 0x06004DB7 RID: 19895 RVA: 0x00019693 File Offset: 0x00017893
		public void SyncLastSeen()
		{
		}

		// Token: 0x06004DB8 RID: 19896 RVA: 0x00019695 File Offset: 0x00017895
		public bool IsTaskCompletedInStage(int stageId, MagicLabTaskType taskType)
		{
			return false;
		}

		// Token: 0x06004DB9 RID: 19897 RVA: 0x00019698 File Offset: 0x00017898
		public bool IsAllTaskCompletedInStage(int stageId)
		{
			return false;
		}

		// Token: 0x06004DBA RID: 19898 RVA: 0x0001969B File Offset: 0x0001789B
		public bool IncreaseTaskProgressAndGetStageIfCompleted(MagicLabTaskType magicLabTaskType, int increaseAmount, out int stageIdOfCompletedTask)
		{
			stageIdOfCompletedTask = 0;
			return false;
		}

		// Token: 0x06004DBB RID: 19899 RVA: 0x000196A5 File Offset: 0x000178A5
		public bool ReachTaskProgressAndGetStageIfCompleted(MagicLabTaskType magicLabTaskType, int reachedProgress, out int stageIdOfCompletedTask)
		{
			stageIdOfCompletedTask = 0;
			return false;
		}

		// Token: 0x06004DBC RID: 19900 RVA: 0x000196AF File Offset: 0x000178AF
		public void UpdateCurrentStage()
		{
		}

		// Token: 0x06004DBD RID: 19901 RVA: 0x000196B1 File Offset: 0x000178B1
		private bool IsAllTasksCompletedInStage(int stageId)
		{
			return false;
		}

		// Token: 0x06004DBE RID: 19902 RVA: 0x000196B4 File Offset: 0x000178B4
		private bool IsAllTasksCompletedInStage(MagicLabStage stage)
		{
			return false;
		}

		// Token: 0x06004DBF RID: 19903 RVA: 0x000196B7 File Offset: 0x000178B7
		public bool IsAllTasksCompletedInAllStages()
		{
			return false;
		}

		// Token: 0x06004DC0 RID: 19904 RVA: 0x000196BA File Offset: 0x000178BA
		public void MarkEventIntroducedEverInLifeTime()
		{
		}

		// Token: 0x06004DC1 RID: 19905 RVA: 0x000196BC File Offset: 0x000178BC
		public bool IsEventIntroducedEverInLifeTime()
		{
			return false;
		}

		// Token: 0x06004DC2 RID: 19906 RVA: 0x000196BF File Offset: 0x000178BF
		public bool IsClaimed()
		{
			return false;
		}

		// Token: 0x06004DC3 RID: 19907 RVA: 0x000196C2 File Offset: 0x000178C2
		public void DeleteData()
		{
		}

		// Token: 0x06004DC4 RID: 19908 RVA: 0x000196C4 File Offset: 0x000178C4
		public void LateUpdate()
		{
		}

		// Token: 0x06004DC5 RID: 19909 RVA: 0x000196C6 File Offset: 0x000178C6
		private void MarkDataForLateUpdate()
		{
		}

		// Token: 0x06004DC6 RID: 19910 RVA: 0x000196C8 File Offset: 0x000178C8
		public bool IsDataChangedSinceLastSave()
		{
			return false;
		}

		// Token: 0x06004DC7 RID: 19911 RVA: 0x000196CB File Offset: 0x000178CB
		public void DataSynced()
		{
		}

		// Token: 0x06004DC8 RID: 19912 RVA: 0x000196CD File Offset: 0x000178CD
		public string SerializeModelForSync()
		{
			return null;
		}

		// Token: 0x06004DC9 RID: 19913 RVA: 0x000196D0 File Offset: 0x000178D0
		public string GetSyncName()
		{
			return null;
		}

		// Token: 0x06004DCA RID: 19914 RVA: 0x000196D3 File Offset: 0x000178D3
		public void OverwriteModelFromSync(string data)
		{
		}

		// Token: 0x06004DCB RID: 19915 RVA: 0x000196D5 File Offset: 0x000178D5
		public bool TryClaimStage(int stageId)
		{
			return false;
		}

		// Token: 0x06004DCC RID: 19916 RVA: 0x000196D8 File Offset: 0x000178D8
		public bool TryGetStageRewardsIfEligible(int stageId, out List<RewardModel> rewardModels)
		{
			rewardModels = null;
			return false;
		}

		// Token: 0x06004DCD RID: 19917 RVA: 0x000196DE File Offset: 0x000178DE
		private List<RewardModel> GetStageRewardModels(MagicLabStage stage)
		{
			return null;
		}

		// Token: 0x06004DCE RID: 19918 RVA: 0x000196E1 File Offset: 0x000178E1
		public bool IsStageRewardsEligible(int stageId)
		{
			return false;
		}

		// Token: 0x06004DCF RID: 19919 RVA: 0x000196E4 File Offset: 0x000178E4
		public bool TryGetClaimableStages(out List<int> stages)
		{
			stages = null;
			return false;
		}

		// Token: 0x06004DD0 RID: 19920 RVA: 0x000196EA File Offset: 0x000178EA
		public bool HasAnyEligibleRewardInStages()
		{
			return false;
		}

		// Token: 0x06004DD1 RID: 19921 RVA: 0x000196ED File Offset: 0x000178ED
		public bool HasAnyTaskCompletedInLastSeenStage()
		{
			return false;
		}

		// Token: 0x06004DD2 RID: 19922 RVA: 0x000196F0 File Offset: 0x000178F0
		public bool ShouldShowTwoTasksCompletedForcePopUp()
		{
			return false;
		}

		// Token: 0x06004DD3 RID: 19923 RVA: 0x000196F3 File Offset: 0x000178F3
		public int GetRemainingTaskInStage(int stageId)
		{
			return 0;
		}

		// Token: 0x06004DD4 RID: 19924 RVA: 0x000196F6 File Offset: 0x000178F6
		public int GetCompletedTaskCountInStage(int stageId)
		{
			return 0;
		}

		// Token: 0x06004DD5 RID: 19925 RVA: 0x000196F9 File Offset: 0x000178F9
		public int GetCompletedStageCount()
		{
			return 0;
		}

		// Token: 0x06004DD6 RID: 19926 RVA: 0x000196FC File Offset: 0x000178FC
		public int GetClaimedChestCount()
		{
			return 0;
		}

		// Token: 0x06004DD7 RID: 19927 RVA: 0x000196FF File Offset: 0x000178FF
		public string GetSegment()
		{
			return null;
		}

		// Token: 0x04002CC7 RID: 11463
		private readonly ISaveLoad<MagicLabModel> _saveLoad;

		// Token: 0x04002CC8 RID: 11464
		private MagicLabModel _model;

		// Token: 0x04002CC9 RID: 11465
		private bool _isDataChangedSinceLastSave;

		// Token: 0x04002CCA RID: 11466
		private bool _isMarkedForLateUpdate;
	}
}
