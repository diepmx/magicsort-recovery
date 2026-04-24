using System;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.MagicStreakGAE.Scripts
{
	// Token: 0x020008C7 RID: 2247
	[Serializable]
	public class MagicStreakGaeRewardStepModel
	{
		// Token: 0x17000D96 RID: 3478
		// (get) Token: 0x0600498E RID: 18830 RVA: 0x00018171 File Offset: 0x00016371
		// (set) Token: 0x0600498F RID: 18831 RVA: 0x00018179 File Offset: 0x00016379
		public int NeededKeyCount { get; set; }

		// Token: 0x17000D97 RID: 3479
		// (get) Token: 0x06004990 RID: 18832 RVA: 0x00018182 File Offset: 0x00016382
		// (set) Token: 0x06004991 RID: 18833 RVA: 0x0001818A File Offset: 0x0001638A
		public RewardModel RewardModel { get; set; }
	}
}
