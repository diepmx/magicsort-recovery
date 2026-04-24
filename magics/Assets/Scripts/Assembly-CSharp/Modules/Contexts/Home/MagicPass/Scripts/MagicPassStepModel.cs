using System;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.MagicPass.Scripts
{
	// Token: 0x020008E6 RID: 2278
	[Serializable]
	public class MagicPassStepModel
	{
		// Token: 0x17000DE4 RID: 3556
		// (get) Token: 0x06004B04 RID: 19204 RVA: 0x00018926 File Offset: 0x00016B26
		// (set) Token: 0x06004B05 RID: 19205 RVA: 0x0001892E File Offset: 0x00016B2E
		public int KeyCount { get; set; }

		// Token: 0x17000DE5 RID: 3557
		// (get) Token: 0x06004B06 RID: 19206 RVA: 0x00018937 File Offset: 0x00016B37
		// (set) Token: 0x06004B07 RID: 19207 RVA: 0x0001893F File Offset: 0x00016B3F
		public RewardModel FreeReward { get; set; }

		// Token: 0x17000DE6 RID: 3558
		// (get) Token: 0x06004B08 RID: 19208 RVA: 0x00018948 File Offset: 0x00016B48
		// (set) Token: 0x06004B09 RID: 19209 RVA: 0x00018950 File Offset: 0x00016B50
		public RewardModel PaidReward { get; set; }

		// Token: 0x17000DE7 RID: 3559
		// (get) Token: 0x06004B0A RID: 19210 RVA: 0x00018959 File Offset: 0x00016B59
		// (set) Token: 0x06004B0B RID: 19211 RVA: 0x00018961 File Offset: 0x00016B61
		public RewardModel FreeRewardWithCollection { get; set; }

		// Token: 0x17000DE8 RID: 3560
		// (get) Token: 0x06004B0C RID: 19212 RVA: 0x0001896A File Offset: 0x00016B6A
		// (set) Token: 0x06004B0D RID: 19213 RVA: 0x00018972 File Offset: 0x00016B72
		public RewardModel PaidRewardWithCollection { get; set; }
	}
}
