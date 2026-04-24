using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Inventory.Scripts;
using Modules.Contexts.Home.Common.Scripts;

namespace Modules.Contexts.Application.Reward.Scripts
{
	// Token: 0x02000B85 RID: 2949
	public class BulkRewardQueue : IHomeIdleInterrupter
	{
		// Token: 0x060064D3 RID: 25811 RVA: 0x00020BA6 File Offset: 0x0001EDA6
		public void AddReward(CurrencyEarnReason currencyEarnReason, RewardModel reward)
		{
		}

		// Token: 0x060064D4 RID: 25812 RVA: 0x00020BA8 File Offset: 0x0001EDA8
		public void AddRewards(CurrencyEarnReason currencyEarnReason, List<RewardModel> rewards)
		{
		}

		// Token: 0x060064D5 RID: 25813 RVA: 0x00020BAA File Offset: 0x0001EDAA
		public List<RewardModel> GetAndRemoveRewardsByEarnReason(CurrencyEarnReason currencyEarnReason)
		{
			return null;
		}

		// Token: 0x060064D6 RID: 25814 RVA: 0x00020BAD File Offset: 0x0001EDAD
		public bool HasReward(CurrencyEarnReason currencyEarnReason)
		{
			return false;
		}

		// Token: 0x060064D7 RID: 25815 RVA: 0x00020BB0 File Offset: 0x0001EDB0
		public void ResetAllRewards()
		{
		}

		// Token: 0x060064D8 RID: 25816 RVA: 0x00020BB2 File Offset: 0x0001EDB2
		public bool IsInterrupting()
		{
			return false;
		}

		// Token: 0x04003ACB RID: 15051
		private readonly Dictionary<CurrencyEarnReason, List<RewardModel>> _rewards;
	}
}
