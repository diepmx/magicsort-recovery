using System;

namespace Modules.Contexts.Home.Store.Scripts
{
	// Token: 0x0200061C RID: 1564
	public class InAppPurchaseHistoryModel
	{
		// Token: 0x17000831 RID: 2097
		// (get) Token: 0x06002F06 RID: 12038 RVA: 0x0000F863 File Offset: 0x0000DA63
		// (set) Token: 0x06002F07 RID: 12039 RVA: 0x0000F86B File Offset: 0x0000DA6B
		public int InAppCount { get; set; }

		// Token: 0x17000832 RID: 2098
		// (get) Token: 0x06002F08 RID: 12040 RVA: 0x0000F874 File Offset: 0x0000DA74
		// (set) Token: 0x06002F09 RID: 12041 RVA: 0x0000F87C File Offset: 0x0000DA7C
		public float InAppLtv { get; set; }

		// Token: 0x17000833 RID: 2099
		// (get) Token: 0x06002F0A RID: 12042 RVA: 0x0000F885 File Offset: 0x0000DA85
		// (set) Token: 0x06002F0B RID: 12043 RVA: 0x0000F88D File Offset: 0x0000DA8D
		public bool IsAnyNormalBundlePurchased { get; set; }
	}
}
