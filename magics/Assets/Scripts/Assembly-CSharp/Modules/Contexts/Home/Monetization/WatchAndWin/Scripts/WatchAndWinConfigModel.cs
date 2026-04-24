using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.Monetization.WatchAndWin.Scripts
{
	// Token: 0x02000775 RID: 1909
	[Serializable]
	public class WatchAndWinConfigModel
	{
		// Token: 0x17000AE6 RID: 2790
		// (get) Token: 0x06003C25 RID: 15397 RVA: 0x00013C91 File Offset: 0x00011E91
		// (set) Token: 0x06003C26 RID: 15398 RVA: 0x00013C99 File Offset: 0x00011E99
		public bool IsEnabled { get; set; }

		// Token: 0x17000AE7 RID: 2791
		// (get) Token: 0x06003C27 RID: 15399 RVA: 0x00013CA2 File Offset: 0x00011EA2
		// (set) Token: 0x06003C28 RID: 15400 RVA: 0x00013CAA File Offset: 0x00011EAA
		public int FirstLevelToShow { get; set; }

		// Token: 0x17000AE8 RID: 2792
		// (get) Token: 0x06003C29 RID: 15401 RVA: 0x00013CB3 File Offset: 0x00011EB3
		// (set) Token: 0x06003C2A RID: 15402 RVA: 0x00013CBB File Offset: 0x00011EBB
		public int EventType { get; set; }

		// Token: 0x17000AE9 RID: 2793
		// (get) Token: 0x06003C2B RID: 15403 RVA: 0x00013CC4 File Offset: 0x00011EC4
		// (set) Token: 0x06003C2C RID: 15404 RVA: 0x00013CCC File Offset: 0x00011ECC
		public List<int> RequiredAdCountsToWatch { get; set; }

		// Token: 0x17000AEA RID: 2794
		// (get) Token: 0x06003C2D RID: 15405 RVA: 0x00013CD5 File Offset: 0x00011ED5
		// (set) Token: 0x06003C2E RID: 15406 RVA: 0x00013CDD File Offset: 0x00011EDD
		public List<RewardModel> Rewards { get; set; }
	}
}
