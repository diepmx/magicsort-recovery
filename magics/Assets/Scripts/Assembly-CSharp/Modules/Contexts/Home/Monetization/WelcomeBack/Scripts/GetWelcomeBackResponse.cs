using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Reward.Scripts;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Monetization.WelcomeBack.Scripts
{
	// Token: 0x0200076B RID: 1899
	public class GetWelcomeBackResponse
	{
		// Token: 0x17000AD9 RID: 2777
		// (get) Token: 0x06003BE3 RID: 15331 RVA: 0x00013B6A File Offset: 0x00011D6A
		// (set) Token: 0x06003BE4 RID: 15332 RVA: 0x00013B72 File Offset: 0x00011D72
		[JsonProperty("welcome_back_id")]
		public string WelcomeBackId { get; set; }

		// Token: 0x17000ADA RID: 2778
		// (get) Token: 0x06003BE5 RID: 15333 RVA: 0x00013B7B File Offset: 0x00011D7B
		// (set) Token: 0x06003BE6 RID: 15334 RVA: 0x00013B83 File Offset: 0x00011D83
		[JsonProperty("rewards")]
		public List<RewardModel> RewardModels { get; set; }

		// Token: 0x17000ADB RID: 2779
		// (get) Token: 0x06003BE7 RID: 15335 RVA: 0x00013B8C File Offset: 0x00011D8C
		// (set) Token: 0x06003BE8 RID: 15336 RVA: 0x00013B94 File Offset: 0x00011D94
		[JsonProperty("is_claimed")]
		public bool IsClaimed { get; set; }
	}
}
