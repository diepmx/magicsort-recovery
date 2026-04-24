using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.Monetization.PawTouchOffer.Scripts
{
	// Token: 0x020007BA RID: 1978
	[Serializable]
	public class PawTouchOfferPackage
	{
		// Token: 0x17000B8B RID: 2955
		// (get) Token: 0x06003F1F RID: 16159 RVA: 0x00014C5E File Offset: 0x00012E5E
		// (set) Token: 0x06003F20 RID: 16160 RVA: 0x00014C66 File Offset: 0x00012E66
		public string IAPProductId { get; set; }

		// Token: 0x17000B8C RID: 2956
		// (get) Token: 0x06003F21 RID: 16161 RVA: 0x00014C6F File Offset: 0x00012E6F
		// (set) Token: 0x06003F22 RID: 16162 RVA: 0x00014C77 File Offset: 0x00012E77
		public int IAPProductDiscountAmount { get; set; }

		// Token: 0x17000B8D RID: 2957
		// (get) Token: 0x06003F23 RID: 16163 RVA: 0x00014C80 File Offset: 0x00012E80
		// (set) Token: 0x06003F24 RID: 16164 RVA: 0x00014C88 File Offset: 0x00012E88
		public List<RewardModel> RewardModels { get; set; }
	}
}
