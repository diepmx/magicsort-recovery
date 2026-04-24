using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Monetization.TreasureDrill.Scripts
{
	// Token: 0x02000794 RID: 1940
	[Serializable]
	public class TreasureDrillRemoteTaskModel
	{
		// Token: 0x17000B35 RID: 2869
		// (get) Token: 0x06003D6B RID: 15723 RVA: 0x000143E4 File Offset: 0x000125E4
		// (set) Token: 0x06003D6C RID: 15724 RVA: 0x000143EC File Offset: 0x000125EC
		[JsonProperty("taskType")]
		public TreasureDrillTaskType TreasureDrillTaskType { get; set; }

		// Token: 0x17000B36 RID: 2870
		// (get) Token: 0x06003D6D RID: 15725 RVA: 0x000143F5 File Offset: 0x000125F5
		// (set) Token: 0x06003D6E RID: 15726 RVA: 0x000143FD File Offset: 0x000125FD
		[JsonProperty("amount")]
		public int RequiredAmount { get; set; }
	}
}
