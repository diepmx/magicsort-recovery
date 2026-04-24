using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.Monetization.SpecialOffer.Scripts
{
	// Token: 0x020007C5 RID: 1989
	[Serializable]
	public class SegmentedOfferPackage
	{
		// Token: 0x17000BA1 RID: 2977
		// (get) Token: 0x06003F7F RID: 16255 RVA: 0x00014E5F File Offset: 0x0001305F
		// (set) Token: 0x06003F80 RID: 16256 RVA: 0x00014E67 File Offset: 0x00013067
		public int IAPProductDiscountAmount { get; set; }

		// Token: 0x17000BA2 RID: 2978
		// (get) Token: 0x06003F81 RID: 16257 RVA: 0x00014E70 File Offset: 0x00013070
		// (set) Token: 0x06003F82 RID: 16258 RVA: 0x00014E78 File Offset: 0x00013078
		public List<RewardModel> RewardModels { get; set; }

		// Token: 0x17000BA3 RID: 2979
		// (get) Token: 0x06003F83 RID: 16259 RVA: 0x00014E81 File Offset: 0x00013081
		// (set) Token: 0x06003F84 RID: 16260 RVA: 0x00014E89 File Offset: 0x00013089
		public string IAPProductId { get; set; }
	}
}
