using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Contexts.Application.Inventory.Scripts;
using Modules.Contexts.Application.Inventory.Scripts.UI;
using Modules.Contexts.Home.Common.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;
using UnityEngine;

namespace Modules.Contexts.Application.Reward.Scripts
{
	// Token: 0x02000B90 RID: 2960
	public class RewardService : IRestartableService, IService, IInitializable, IDisposable, IHomeIdleInterrupter
	{
		// Token: 0x0600652E RID: 25902 RVA: 0x00020D2B File Offset: 0x0001EF2B
		public RewardService(InventoryService inventoryService, OrderedRewardAnimationService orderedRewardAnimationService, BulkRewardAnimationService bulkRewardAnimationService, CollectionRewardAnimationService collectionRewardAnimationService)
		{
		}

		// Token: 0x0600652F RID: 25903 RVA: 0x00020D33 File Offset: 0x0001EF33
		public void Initialize()
		{
		}

		// Token: 0x06006530 RID: 25904 RVA: 0x00020D35 File Offset: 0x0001EF35
		public CurrencyRewardTarget GetCurrencyRewardTarget(CurrencyType currencyType)
		{
			return null;
		}

		// Token: 0x06006531 RID: 25905 RVA: 0x00020D38 File Offset: 0x0001EF38
		public void GiveDirectlyReward(CurrencyEarnReason currencyEarnReason, RewardModel reward)
		{
		}

		// Token: 0x06006532 RID: 25906 RVA: 0x00020D3A File Offset: 0x0001EF3A
		public void GiveDirectlyRewards(CurrencyEarnReason currencyEarnReason, List<RewardModel> rewards)
		{
		}

		// Token: 0x06006533 RID: 25907 RVA: 0x00020D3C File Offset: 0x0001EF3C
		public void QueueRewards(CurrencyEarnReason currencyEarnReason, List<RewardModel> rewards)
		{
		}

		// Token: 0x06006534 RID: 25908 RVA: 0x00020D3E File Offset: 0x0001EF3E
		public void QueueReward(CurrencyEarnReason currencyEarnReason, RewardModel reward)
		{
		}

		// Token: 0x06006535 RID: 25909 RVA: 0x00020D40 File Offset: 0x0001EF40
		public void PendRewards(List<RewardModel> rewards)
		{
		}

		// Token: 0x06006536 RID: 25910 RVA: 0x00020D42 File Offset: 0x0001EF42
		private void PendReward(RewardModel reward)
		{
		}

		// Token: 0x06006537 RID: 25911 RVA: 0x00020D44 File Offset: 0x0001EF44
		public Task GiveNextRewardAsync()
		{
			return null;
		}

		// Token: 0x06006538 RID: 25912 RVA: 0x00020D47 File Offset: 0x0001EF47
		public Tween GiveNextReward()
		{
			return null;
		}

		// Token: 0x06006539 RID: 25913 RVA: 0x00020D4A File Offset: 0x0001EF4A
		public Tween GiveRegularLevelCoinRewards()
		{
			return null;
		}

		// Token: 0x0600653A RID: 25914 RVA: 0x00020D4D File Offset: 0x0001EF4D
		public Tween GiveDailyLevelCoinRewards()
		{
			return null;
		}

		// Token: 0x0600653B RID: 25915 RVA: 0x00020D50 File Offset: 0x0001EF50
		public Task GiveAllRewards()
		{
			return null;
		}

		// Token: 0x0600653C RID: 25916 RVA: 0x00020D53 File Offset: 0x0001EF53
		public Task GiveNextRewardFromPosition(Vector3 position)
		{
			return null;
		}

		// Token: 0x0600653D RID: 25917 RVA: 0x00020D56 File Offset: 0x0001EF56
		public bool HasBulkRewardByCurrencyEarnReason(CurrencyEarnReason currencyEarnReason)
		{
			return false;
		}

		// Token: 0x0600653E RID: 25918 RVA: 0x00020D59 File Offset: 0x0001EF59
		public Task GiveBulkRewards(CurrencyEarnReason currencyEarnReason)
		{
			return null;
		}

		// Token: 0x0600653F RID: 25919 RVA: 0x00020D5C File Offset: 0x0001EF5C
		public Task GiveBulkRewardsCombined(CurrencyEarnReason currencyEarnReason)
		{
			return null;
		}

		// Token: 0x06006540 RID: 25920 RVA: 0x00020D5F File Offset: 0x0001EF5F
		public Task GiveTreasureDrillCoinRewards()
		{
			return null;
		}

		// Token: 0x06006541 RID: 25921 RVA: 0x00020D62 File Offset: 0x0001EF62
		public Task TryShowCollectionRewards()
		{
			return null;
		}

		// Token: 0x06006542 RID: 25922 RVA: 0x00020D65 File Offset: 0x0001EF65
		public void QueueBulkRewards(CurrencyEarnReason currencyEarnReason, List<RewardModel> rewardModels)
		{
		}

		// Token: 0x06006543 RID: 25923 RVA: 0x00020D67 File Offset: 0x0001EF67
		public void QueueBulkReward(CurrencyEarnReason currencyEarnReason, RewardModel rewardModel)
		{
		}

		// Token: 0x06006544 RID: 25924 RVA: 0x00020D69 File Offset: 0x0001EF69
		public void ResetAllRewards()
		{
		}

		// Token: 0x06006545 RID: 25925 RVA: 0x00020D6B File Offset: 0x0001EF6B
		public void Dispose()
		{
		}

		// Token: 0x06006546 RID: 25926 RVA: 0x00020D6D File Offset: 0x0001EF6D
		public bool IsInterrupting()
		{
			return false;
		}

		// Token: 0x04003AFF RID: 15103
		private InventoryService _inventoryService;

		// Token: 0x04003B00 RID: 15104
		private OrderedRewardQueue _orderedRewardQueue;

		// Token: 0x04003B01 RID: 15105
		private OrderedRewardAnimationService _orderedRewardAnimationService;

		// Token: 0x04003B02 RID: 15106
		private BulkRewardAnimationService _bulkRewardAnimationService;

		// Token: 0x04003B03 RID: 15107
		private BulkRewardQueue _bulkRewardQueue;

		// Token: 0x04003B04 RID: 15108
		private CollectionRewardAnimationService _collectionRewardAnimationService;
	}
}
