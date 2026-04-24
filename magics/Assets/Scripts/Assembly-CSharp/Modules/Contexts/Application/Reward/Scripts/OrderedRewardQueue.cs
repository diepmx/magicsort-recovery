using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Inventory.Scripts;
using Modules.Contexts.Home.Common.Scripts;

namespace Modules.Contexts.Application.Reward.Scripts
{
	// Token: 0x02000B89 RID: 2953
	public class OrderedRewardQueue : IHomeIdleInterrupter
	{
		// Token: 0x06006504 RID: 25860 RVA: 0x00020C50 File Offset: 0x0001EE50
		public void AddReward(CurrencyEarnReason currencyEarnReason, RewardModel reward)
		{
		}

		// Token: 0x06006505 RID: 25861 RVA: 0x00020C52 File Offset: 0x0001EE52
		public RewardModel GetNextReward()
		{
			return null;
		}

		// Token: 0x06006506 RID: 25862 RVA: 0x00020C55 File Offset: 0x0001EE55
		public List<RewardModel> GetAndRemoveRewardsByEarnReasons(List<CurrencyEarnReason> currencyEarnReasons)
		{
			return null;
		}

		// Token: 0x06006507 RID: 25863 RVA: 0x00020C58 File Offset: 0x0001EE58
		public int Count()
		{
			return 0;
		}

		// Token: 0x06006508 RID: 25864 RVA: 0x00020C5B File Offset: 0x0001EE5B
		public void ResetAllRewards()
		{
		}

		// Token: 0x06006509 RID: 25865 RVA: 0x00020C5D File Offset: 0x0001EE5D
		public bool IsInterrupting()
		{
			return false;
		}

		// Token: 0x04003ADC RID: 15068
		private List<RewardQueueModel> _rewardList;
	}
}
