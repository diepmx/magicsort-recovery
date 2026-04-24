using System;
using Modules.Contexts.Application.Reward.Scripts;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Monetization.TreasureDrill.Scripts
{
	// Token: 0x02000793 RID: 1939
	public class TreasureDrillRemoteStepModel
	{
		// Token: 0x17000B31 RID: 2865
		// (get) Token: 0x06003D62 RID: 15714 RVA: 0x00014398 File Offset: 0x00012598
		// (set) Token: 0x06003D63 RID: 15715 RVA: 0x000143A0 File Offset: 0x000125A0
		[JsonProperty("id")]
		public int Id { get; set; }

		// Token: 0x17000B32 RID: 2866
		// (get) Token: 0x06003D64 RID: 15716 RVA: 0x000143A9 File Offset: 0x000125A9
		// (set) Token: 0x06003D65 RID: 15717 RVA: 0x000143B1 File Offset: 0x000125B1
		[JsonProperty("reward")]
		public RewardModel RewardModel { get; set; }

		// Token: 0x17000B33 RID: 2867
		// (get) Token: 0x06003D66 RID: 15718 RVA: 0x000143BA File Offset: 0x000125BA
		// (set) Token: 0x06003D67 RID: 15719 RVA: 0x000143C2 File Offset: 0x000125C2
		[JsonProperty("rewardWithCollection")]
		public RewardModel RewardModelWithCollection { get; set; }

		// Token: 0x17000B34 RID: 2868
		// (get) Token: 0x06003D68 RID: 15720 RVA: 0x000143CB File Offset: 0x000125CB
		// (set) Token: 0x06003D69 RID: 15721 RVA: 0x000143D3 File Offset: 0x000125D3
		[JsonProperty("task")]
		public TreasureDrillRemoteTaskModel TreasureDrillTaskModel { get; set; }
	}
}
