using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Reward.Scripts;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Monetization.Compensation.Scripts
{
	// Token: 0x02000815 RID: 2069
	public class GetCompensationResponse
	{
		// Token: 0x17000C4C RID: 3148
		// (get) Token: 0x06004276 RID: 17014 RVA: 0x00015EA1 File Offset: 0x000140A1
		// (set) Token: 0x06004277 RID: 17015 RVA: 0x00015EA9 File Offset: 0x000140A9
		[JsonProperty("compensation_id")]
		public string CompensationId { get; set; }

		// Token: 0x17000C4D RID: 3149
		// (get) Token: 0x06004278 RID: 17016 RVA: 0x00015EB2 File Offset: 0x000140B2
		// (set) Token: 0x06004279 RID: 17017 RVA: 0x00015EBA File Offset: 0x000140BA
		[JsonProperty("rewards")]
		public List<RewardModel> RewardModels { get; set; }

		// Token: 0x17000C4E RID: 3150
		// (get) Token: 0x0600427A RID: 17018 RVA: 0x00015EC3 File Offset: 0x000140C3
		// (set) Token: 0x0600427B RID: 17019 RVA: 0x00015ECB File Offset: 0x000140CB
		[JsonProperty("is_claimed")]
		public bool IsClaimed { get; set; }
	}
}
