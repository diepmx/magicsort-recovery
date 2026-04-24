using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.Monetization.ChooseOneSpecialOffer.Scripts
{
	// Token: 0x0200081E RID: 2078
	[Serializable]
	public class SegmentedChooseOneOfferPackage
	{
		// Token: 0x17000C5F RID: 3167
		// (get) Token: 0x060042B8 RID: 17080 RVA: 0x00016026 File Offset: 0x00014226
		// (set) Token: 0x060042B9 RID: 17081 RVA: 0x0001602E File Offset: 0x0001422E
		public int PackageId { get; set; }

		// Token: 0x17000C60 RID: 3168
		// (get) Token: 0x060042BA RID: 17082 RVA: 0x00016037 File Offset: 0x00014237
		// (set) Token: 0x060042BB RID: 17083 RVA: 0x0001603F File Offset: 0x0001423F
		public int IAPProductDiscountAmount { get; set; }

		// Token: 0x17000C61 RID: 3169
		// (get) Token: 0x060042BC RID: 17084 RVA: 0x00016048 File Offset: 0x00014248
		// (set) Token: 0x060042BD RID: 17085 RVA: 0x00016050 File Offset: 0x00014250
		public List<RewardModel> RewardModels { get; set; }

		// Token: 0x17000C62 RID: 3170
		// (get) Token: 0x060042BE RID: 17086 RVA: 0x00016059 File Offset: 0x00014259
		// (set) Token: 0x060042BF RID: 17087 RVA: 0x00016061 File Offset: 0x00014261
		public string IAPProductId { get; set; }
	}
}
