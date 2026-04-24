using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.Journey.Scripts
{
	// Token: 0x0200095D RID: 2397
	public class RewardViewModel : IJourneyItemViewModel
	{
		// Token: 0x17000ECA RID: 3786
		// (get) Token: 0x06004FF2 RID: 20466 RVA: 0x0001A0FF File Offset: 0x000182FF
		// (set) Token: 0x06004FF3 RID: 20467 RVA: 0x0001A107 File Offset: 0x00018307
		public int Level { get; set; }

		// Token: 0x17000ECB RID: 3787
		// (get) Token: 0x06004FF4 RID: 20468 RVA: 0x0001A110 File Offset: 0x00018310
		// (set) Token: 0x06004FF5 RID: 20469 RVA: 0x0001A118 File Offset: 0x00018318
		public bool IsClaimed { get; set; }

		// Token: 0x04002DEE RID: 11758
		public List<RewardModel> Rewards;
	}
}
