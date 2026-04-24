using System;
using System.Collections.Generic;
using Modules.Contexts.Application.IAP.Scripts;
using Modules.Contexts.Application.Reward.Scripts;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Monetization.EndlessPortal.Scripts
{
	// Token: 0x020007F3 RID: 2035
	[Serializable]
	public class EndlessPortalRewardStepModel
	{
		// Token: 0x17000BD4 RID: 3028
		// (get) Token: 0x060040C4 RID: 16580 RVA: 0x0001545B File Offset: 0x0001365B
		// (set) Token: 0x060040C5 RID: 16581 RVA: 0x00015463 File Offset: 0x00013663
		public List<RewardModel> RewardModels { get; set; }

		// Token: 0x17000BD5 RID: 3029
		// (get) Token: 0x060040C6 RID: 16582 RVA: 0x0001546C File Offset: 0x0001366C
		// (set) Token: 0x060040C7 RID: 16583 RVA: 0x00015474 File Offset: 0x00013674
		[JsonProperty("IAPModel")]
		public IAPConfigModel IAPConfigModel { get; set; }
	}
}
