using System;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.Collection.Scripts
{
	// Token: 0x02000A72 RID: 2674
	[Serializable]
	public class CollectionBonusChestModel
	{
		// Token: 0x1700111C RID: 4380
		// (get) Token: 0x06005A7E RID: 23166 RVA: 0x0001DA09 File Offset: 0x0001BC09
		// (set) Token: 0x06005A7F RID: 23167 RVA: 0x0001DA11 File Offset: 0x0001BC11
		public int StarCount { get; set; }

		// Token: 0x1700111D RID: 4381
		// (get) Token: 0x06005A80 RID: 23168 RVA: 0x0001DA1A File Offset: 0x0001BC1A
		// (set) Token: 0x06005A81 RID: 23169 RVA: 0x0001DA22 File Offset: 0x0001BC22
		public RewardModel ChestReward { get; set; }

		// Token: 0x1700111E RID: 4382
		// (get) Token: 0x06005A82 RID: 23170 RVA: 0x0001DA2B File Offset: 0x0001BC2B
		// (set) Token: 0x06005A83 RID: 23171 RVA: 0x0001DA33 File Offset: 0x0001BC33
		public RewardModel ChestRewardWithoutCollection { get; set; }
	}
}
