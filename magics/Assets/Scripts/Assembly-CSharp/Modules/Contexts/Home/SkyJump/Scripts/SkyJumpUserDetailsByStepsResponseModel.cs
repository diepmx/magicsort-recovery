using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.SkyJump.Scripts
{
	// Token: 0x020006AB RID: 1707
	public class SkyJumpUserDetailsByStepsResponseModel
	{
		// Token: 0x17000971 RID: 2417
		// (get) Token: 0x0600348B RID: 13451 RVA: 0x000116A2 File Offset: 0x0000F8A2
		// (set) Token: 0x0600348C RID: 13452 RVA: 0x000116AA File Offset: 0x0000F8AA
		[JsonProperty("all_user_ids")]
		public List<string> AllUserIds { get; set; }

		// Token: 0x17000972 RID: 2418
		// (get) Token: 0x0600348D RID: 13453 RVA: 0x000116B3 File Offset: 0x0000F8B3
		// (set) Token: 0x0600348E RID: 13454 RVA: 0x000116BB File Offset: 0x0000F8BB
		[JsonProperty("loser_user_ids")]
		public List<string> LoserUserIds { get; set; }

		// Token: 0x17000973 RID: 2419
		// (get) Token: 0x0600348F RID: 13455 RVA: 0x000116C4 File Offset: 0x0000F8C4
		// (set) Token: 0x06003490 RID: 13456 RVA: 0x000116CC File Offset: 0x0000F8CC
		[JsonProperty("total_user_count")]
		public int TotalUserCount { get; set; }
	}
}
