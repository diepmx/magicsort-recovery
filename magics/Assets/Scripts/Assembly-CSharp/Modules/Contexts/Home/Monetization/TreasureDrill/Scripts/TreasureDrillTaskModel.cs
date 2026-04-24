using System;

namespace Modules.Contexts.Home.Monetization.TreasureDrill.Scripts
{
	// Token: 0x0200078F RID: 1935
	[Serializable]
	public class TreasureDrillTaskModel
	{
		// Token: 0x17000B28 RID: 2856
		// (get) Token: 0x06003D2B RID: 15659 RVA: 0x00014284 File Offset: 0x00012484
		// (set) Token: 0x06003D2C RID: 15660 RVA: 0x0001428C File Offset: 0x0001248C
		public TreasureDrillTaskType TreasureDrillTaskType { get; set; }

		// Token: 0x17000B29 RID: 2857
		// (get) Token: 0x06003D2D RID: 15661 RVA: 0x00014295 File Offset: 0x00012495
		// (set) Token: 0x06003D2E RID: 15662 RVA: 0x0001429D File Offset: 0x0001249D
		public int RequiredAmount { get; set; }

		// Token: 0x17000B2A RID: 2858
		// (get) Token: 0x06003D2F RID: 15663 RVA: 0x000142A6 File Offset: 0x000124A6
		// (set) Token: 0x06003D30 RID: 15664 RVA: 0x000142AE File Offset: 0x000124AE
		public bool CompletedSeen { get; set; }
	}
}
