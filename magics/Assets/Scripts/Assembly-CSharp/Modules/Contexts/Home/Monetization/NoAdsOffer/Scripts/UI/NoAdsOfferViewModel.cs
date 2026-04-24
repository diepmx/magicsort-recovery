using System;
using System.Collections.Generic;
using Modules.Contexts.Application.IAP.Scripts;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.Monetization.NoAdsOffer.Scripts.UI
{
	// Token: 0x020007F0 RID: 2032
	public class NoAdsOfferViewModel
	{
		// Token: 0x040024E1 RID: 9441
		public IAPConfigModel IAPConfigModel;

		// Token: 0x040024E2 RID: 9442
		public List<RewardModel> RewardModels;

		// Token: 0x040024E3 RID: 9443
		public DateTime EndDate;
	}
}
