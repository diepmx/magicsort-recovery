using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.SkyJumpWithStage.Scripts
{
	// Token: 0x02000674 RID: 1652
	public class SkyJumpWithStageUserDetailsByStepsResponseModel
	{
		// Token: 0x170008B8 RID: 2232
		// (get) Token: 0x060031AA RID: 12714 RVA: 0x0001061D File Offset: 0x0000E81D
		// (set) Token: 0x060031AB RID: 12715 RVA: 0x00010625 File Offset: 0x0000E825
		[JsonProperty("all_user_ids")]
		public List<string> AllUserIds { get; set; }

		// Token: 0x170008B9 RID: 2233
		// (get) Token: 0x060031AC RID: 12716 RVA: 0x0001062E File Offset: 0x0000E82E
		// (set) Token: 0x060031AD RID: 12717 RVA: 0x00010636 File Offset: 0x0000E836
		[JsonProperty("loser_user_ids")]
		public List<string> LoserUserIds { get; set; }

		// Token: 0x170008BA RID: 2234
		// (get) Token: 0x060031AE RID: 12718 RVA: 0x0001063F File Offset: 0x0000E83F
		// (set) Token: 0x060031AF RID: 12719 RVA: 0x00010647 File Offset: 0x0000E847
		[JsonProperty("total_user_count")]
		public int TotalUserCount { get; set; }
	}
}
