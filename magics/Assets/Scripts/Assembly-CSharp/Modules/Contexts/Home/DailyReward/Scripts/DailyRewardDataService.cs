using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Modules.Contexts.Application.Inventory.Scripts;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Persistence;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.DailyReward.Scripts
{
	// Token: 0x02000A52 RID: 2642
	public class DailyRewardDataService : IRestartableService, IService, IInitializable, IDisposable, ILateUpdate, IDeletable, ISyncable
	{
		// Token: 0x0600599E RID: 22942 RVA: 0x0001D636 File Offset: 0x0001B836
		public DailyRewardDataService(ISaveLoad<DailyRewardModel> saveLoad)
		{
		}

		// Token: 0x0600599F RID: 22943 RVA: 0x0001D63E File Offset: 0x0001B83E
		public void Initialize()
		{
		}

		// Token: 0x060059A0 RID: 22944 RVA: 0x0001D640 File Offset: 0x0001B840
		public void LateUpdate()
		{
		}

		// Token: 0x060059A1 RID: 22945 RVA: 0x0001D642 File Offset: 0x0001B842
		public void Dispose()
		{
		}

		// Token: 0x060059A2 RID: 22946 RVA: 0x0001D644 File Offset: 0x0001B844
		public void DeleteData()
		{
		}

		// Token: 0x060059A3 RID: 22947 RVA: 0x0001D646 File Offset: 0x0001B846
		public void StartNewEvent(DailyRewardEventInfoResponse response)
		{
		}

		// Token: 0x060059A4 RID: 22948 RVA: 0x0001D648 File Offset: 0x0001B848
		public DailyRewardCacheModel GetCachedEventInfo()
		{
			return null;
		}

		// Token: 0x060059A5 RID: 22949 RVA: 0x0001D64B File Offset: 0x0001B84B
		public void ClaimEvent()
		{
		}

		// Token: 0x060059A6 RID: 22950 RVA: 0x0001D64D File Offset: 0x0001B84D
		public bool IsClaimed()
		{
			return false;
		}

		// Token: 0x060059A7 RID: 22951 RVA: 0x0001D650 File Offset: 0x0001B850
		private void MarkDataForLateUpdate()
		{
		}

		// Token: 0x060059A8 RID: 22952 RVA: 0x0001D652 File Offset: 0x0001B852
		public void MarkEventIntroducedEverInLifeTime()
		{
		}

		// Token: 0x060059A9 RID: 22953 RVA: 0x0001D654 File Offset: 0x0001B854
		public bool IsEventIntroducedEverInLifeTime()
		{
			return false;
		}

		// Token: 0x060059AA RID: 22954 RVA: 0x0001D657 File Offset: 0x0001B857
		public bool IsDataChangedSinceLastSave()
		{
			return false;
		}

		// Token: 0x060059AB RID: 22955 RVA: 0x0001D65A File Offset: 0x0001B85A
		public void DataSynced()
		{
		}

		// Token: 0x060059AC RID: 22956 RVA: 0x0001D65C File Offset: 0x0001B85C
		public string SerializeModelForSync()
		{
			return null;
		}

		// Token: 0x060059AD RID: 22957 RVA: 0x0001D65F File Offset: 0x0001B85F
		public string GetSyncName()
		{
			return null;
		}

		// Token: 0x060059AE RID: 22958 RVA: 0x0001D662 File Offset: 0x0001B862
		public void OverwriteModelFromSync(string data)
		{
		}

		// Token: 0x060059AF RID: 22959 RVA: 0x0001D664 File Offset: 0x0001B864
		public string GetSegment()
		{
			return null;
		}

		// Token: 0x060059B0 RID: 22960 RVA: 0x0001D667 File Offset: 0x0001B867
		public bool IsRewardPoolInitialized()
		{
			return false;
		}

		// Token: 0x060059B1 RID: 22961 RVA: 0x0001D66A File Offset: 0x0001B86A
		public void InitializeRewardPoolV2()
		{
		}

		// Token: 0x060059B2 RID: 22962 RVA: 0x0001D66C File Offset: 0x0001B86C
		public void InitializeRewardPool(DailyRewardProbabilityModel probabilityConfig)
		{
		}

		// Token: 0x060059B3 RID: 22963 RVA: 0x0001D66E File Offset: 0x0001B86E
		private List<CurrencyType> GetSelectedRewardTypes(DailyRewardProbabilityModel probabilityConfig)
		{
			return null;
		}

		// Token: 0x060059B4 RID: 22964 RVA: 0x0001D671 File Offset: 0x0001B871
		private int GetRandomCoinAmountByConfig(DailyRewardProbabilityModel probabilityConfig)
		{
			return 0;
		}

		// Token: 0x060059B5 RID: 22965 RVA: 0x0001D674 File Offset: 0x0001B874
		private int GetRandomUnlimitedLifeTimeByConfig(DailyRewardProbabilityModel probabilityConfig)
		{
			return 0;
		}

		// Token: 0x060059B6 RID: 22966 RVA: 0x0001D677 File Offset: 0x0001B877
		private int GetUnlimitedLifeOpenProbabilityByOpenedRewardCount(int openedRewardCount)
		{
			return 0;
		}

		// Token: 0x060059B7 RID: 22967 RVA: 0x0001D67A File Offset: 0x0001B87A
		public RewardModel SelectRandomRewardV2(List<DailyRewardProbabilityRewardModelV2> probabilities, int selectedRewardIndex)
		{
			return null;
		}

		// Token: 0x060059B8 RID: 22968 RVA: 0x0001D67D File Offset: 0x0001B87D
		private RewardModel GetRandomRewardV2(List<DailyRewardProbabilityRewardModelV2> probabilities)
		{
			return null;
		}

		// Token: 0x060059B9 RID: 22969 RVA: 0x0001D680 File Offset: 0x0001B880
		public RewardModel SelectRandomRewardFromPool(int selectedRewardIndex)
		{
			return null;
		}

		// Token: 0x060059BA RID: 22970 RVA: 0x0001D683 File Offset: 0x0001B883
		private void AddRewardToLastEarnedRewards(RewardModel selectedReward)
		{
		}

		// Token: 0x060059BB RID: 22971 RVA: 0x0001D685 File Offset: 0x0001B885
		public void QueueSelectedReward(RewardModel selectedReward)
		{
		}

		// Token: 0x060059BC RID: 22972 RVA: 0x0001D687 File Offset: 0x0001B887
		public Task GiveBulkRewards()
		{
			return null;
		}

		// Token: 0x060059BD RID: 22973 RVA: 0x0001D68A File Offset: 0x0001B88A
		public bool HasRewardInQueue()
		{
			return false;
		}

		// Token: 0x060059BE RID: 22974 RVA: 0x0001D68D File Offset: 0x0001B88D
		private RewardModel GetRandomRewardFromPool()
		{
			return null;
		}

		// Token: 0x060059BF RID: 22975 RVA: 0x0001D690 File Offset: 0x0001B890
		public bool IsSelectionCompleted()
		{
			return false;
		}

		// Token: 0x060059C0 RID: 22976 RVA: 0x0001D693 File Offset: 0x0001B893
		private bool TryGetSameRepeatedEarnedReward(out RewardModel rewardModel)
		{
			rewardModel = null;
			return false;
		}

		// Token: 0x060059C1 RID: 22977 RVA: 0x0001D699 File Offset: 0x0001B899
		public bool IsPlayerHasNoLifeOrInHardLevel()
		{
			return false;
		}

		// Token: 0x04003374 RID: 13172
		private DailyRewardModel _model;

		// Token: 0x04003375 RID: 13173
		private ISaveLoad<DailyRewardModel> _saveLoad;

		// Token: 0x04003376 RID: 13174
		private bool _isMarkedForLateUpdate;

		// Token: 0x04003377 RID: 13175
		private bool _isDataChangedSinceLastSave;
	}
}
