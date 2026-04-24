using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Reward.Scripts;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.WheelOfFortune
{
	// Token: 0x0200049F RID: 1183
	public class WheelOfFortuneRemoteStageModel
	{
		// Token: 0x170005A5 RID: 1445
		// (get) Token: 0x06002117 RID: 8471 RVA: 0x0000B479 File Offset: 0x00009679
		// (set) Token: 0x06002118 RID: 8472 RVA: 0x0000B481 File Offset: 0x00009681
		[JsonProperty("id")]
		public int Id { get; set; }

		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x06002119 RID: 8473 RVA: 0x0000B48A File Offset: 0x0000968A
		// (set) Token: 0x0600211A RID: 8474 RVA: 0x0000B492 File Offset: 0x00009692
		[JsonProperty("rewards")]
		public List<RewardModel> RewardModels { get; set; }

		// Token: 0x170005A7 RID: 1447
		// (get) Token: 0x0600211B RID: 8475 RVA: 0x0000B49B File Offset: 0x0000969B
		// (set) Token: 0x0600211C RID: 8476 RVA: 0x0000B4A3 File Offset: 0x000096A3
		[JsonProperty("rewardsWithCollection")]
		public List<RewardModel> RewardModelsWithCollection { get; set; }

		// Token: 0x170005A8 RID: 1448
		// (get) Token: 0x0600211D RID: 8477 RVA: 0x0000B4AC File Offset: 0x000096AC
		// (set) Token: 0x0600211E RID: 8478 RVA: 0x0000B4B4 File Offset: 0x000096B4
		[JsonProperty("task")]
		public WheelOfFortuneRemoteTaskModel TaskModel { get; set; }
	}
}
