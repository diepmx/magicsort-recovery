using System;
using System.Collections.Generic;
using Modules.Contexts.Application.IAP.Scripts;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.Monetization.NoAdsOffer.Scripts
{
	// Token: 0x020007E2 RID: 2018
	[Serializable]
	public class NoAdsOfferConfigModel
	{
		// Token: 0x17000BC8 RID: 3016
		// (get) Token: 0x06004066 RID: 16486 RVA: 0x00015293 File Offset: 0x00013493
		// (set) Token: 0x06004067 RID: 16487 RVA: 0x0001529B File Offset: 0x0001349B
		public bool IsEnabled { get; set; }

		// Token: 0x17000BC9 RID: 3017
		// (get) Token: 0x06004068 RID: 16488 RVA: 0x000152A4 File Offset: 0x000134A4
		// (set) Token: 0x06004069 RID: 16489 RVA: 0x000152AC File Offset: 0x000134AC
		public int FirstLevelToShow { get; set; }

		// Token: 0x17000BCA RID: 3018
		// (get) Token: 0x0600406A RID: 16490 RVA: 0x000152B5 File Offset: 0x000134B5
		// (set) Token: 0x0600406B RID: 16491 RVA: 0x000152BD File Offset: 0x000134BD
		public int ForceShowPopupLevelLimit { get; set; }

		// Token: 0x17000BCB RID: 3019
		// (get) Token: 0x0600406C RID: 16492 RVA: 0x000152C6 File Offset: 0x000134C6
		// (set) Token: 0x0600406D RID: 16493 RVA: 0x000152CE File Offset: 0x000134CE
		public int EventType { get; set; }

		// Token: 0x17000BCC RID: 3020
		// (get) Token: 0x0600406E RID: 16494 RVA: 0x000152D7 File Offset: 0x000134D7
		// (set) Token: 0x0600406F RID: 16495 RVA: 0x000152DF File Offset: 0x000134DF
		public IAPConfigModel IAPConfigModel { get; set; }

		// Token: 0x17000BCD RID: 3021
		// (get) Token: 0x06004070 RID: 16496 RVA: 0x000152E8 File Offset: 0x000134E8
		// (set) Token: 0x06004071 RID: 16497 RVA: 0x000152F0 File Offset: 0x000134F0
		public List<RewardModel> RewardModels { get; set; }
	}
}
