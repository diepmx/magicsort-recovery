using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.DailyReward.Scripts
{
	// Token: 0x02000A4F RID: 2639
	[Serializable]
	public class DailyRewardModel
	{
		// Token: 0x170010F3 RID: 4339
		// (get) Token: 0x06005983 RID: 22915 RVA: 0x0001D552 File Offset: 0x0001B752
		// (set) Token: 0x06005984 RID: 22916 RVA: 0x0001D55A File Offset: 0x0001B75A
		public bool IsEventIntroducedEverInLifeTime { get; set; }

		// Token: 0x170010F4 RID: 4340
		// (get) Token: 0x06005985 RID: 22917 RVA: 0x0001D563 File Offset: 0x0001B763
		// (set) Token: 0x06005986 RID: 22918 RVA: 0x0001D56B File Offset: 0x0001B76B
		public DailyRewardCacheModel CacheModel { get; set; }

		// Token: 0x170010F5 RID: 4341
		// (get) Token: 0x06005987 RID: 22919 RVA: 0x0001D574 File Offset: 0x0001B774
		// (set) Token: 0x06005988 RID: 22920 RVA: 0x0001D57C File Offset: 0x0001B77C
		public List<RewardModel> LastEarnedRewards { get; set; }
	}
}
