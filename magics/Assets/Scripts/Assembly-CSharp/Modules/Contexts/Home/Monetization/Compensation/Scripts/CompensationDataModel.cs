using System;

namespace Modules.Contexts.Home.Monetization.Compensation.Scripts
{
	// Token: 0x02000811 RID: 2065
	[Serializable]
	public class CompensationDataModel
	{
		// Token: 0x17000C45 RID: 3141
		// (get) Token: 0x06004264 RID: 16996 RVA: 0x00015E0A File Offset: 0x0001400A
		// (set) Token: 0x06004265 RID: 16997 RVA: 0x00015E12 File Offset: 0x00014012
		public CompensationLocalData LocalData { get; set; }

		// Token: 0x17000C46 RID: 3142
		// (get) Token: 0x06004266 RID: 16998 RVA: 0x00015E1B File Offset: 0x0001401B
		// (set) Token: 0x06004267 RID: 16999 RVA: 0x00015E23 File Offset: 0x00014023
		public CompensationSyncableData SyncableData { get; set; }
	}
}
