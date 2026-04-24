using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.Monetization.ChooseOneSpecialOffer.Scripts
{
	// Token: 0x0200081D RID: 2077
	[Serializable]
	public class FallbackRewardMapping
	{
		// Token: 0x17000C5D RID: 3165
		// (get) Token: 0x060042B3 RID: 17075 RVA: 0x00015FFC File Offset: 0x000141FC
		// (set) Token: 0x060042B4 RID: 17076 RVA: 0x00016004 File Offset: 0x00014204
		public List<string> ProductIds { get; set; }

		// Token: 0x17000C5E RID: 3166
		// (get) Token: 0x060042B5 RID: 17077 RVA: 0x0001600D File Offset: 0x0001420D
		// (set) Token: 0x060042B6 RID: 17078 RVA: 0x00016015 File Offset: 0x00014215
		public List<RewardModel> RewardModels { get; set; }
	}
}
