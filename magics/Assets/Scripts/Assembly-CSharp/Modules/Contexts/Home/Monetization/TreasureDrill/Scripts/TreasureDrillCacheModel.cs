using System;
using System.Collections.Generic;

namespace Modules.Contexts.Home.Monetization.TreasureDrill.Scripts
{
	// Token: 0x0200078D RID: 1933
	[Serializable]
	public class TreasureDrillCacheModel
	{
		// Token: 0x17000B18 RID: 2840
		// (get) Token: 0x06003D09 RID: 15625 RVA: 0x00014164 File Offset: 0x00012364
		// (set) Token: 0x06003D0A RID: 15626 RVA: 0x0001416C File Offset: 0x0001236C
		public string EventId { get; set; }

		// Token: 0x17000B19 RID: 2841
		// (get) Token: 0x06003D0B RID: 15627 RVA: 0x00014175 File Offset: 0x00012375
		// (set) Token: 0x06003D0C RID: 15628 RVA: 0x0001417D File Offset: 0x0001237D
		public string Segment { get; set; }

		// Token: 0x17000B1A RID: 2842
		// (get) Token: 0x06003D0D RID: 15629 RVA: 0x00014186 File Offset: 0x00012386
		// (set) Token: 0x06003D0E RID: 15630 RVA: 0x0001418E File Offset: 0x0001238E
		public bool IsPurchased { get; set; }

		// Token: 0x17000B1B RID: 2843
		// (get) Token: 0x06003D0F RID: 15631 RVA: 0x00014197 File Offset: 0x00012397
		// (set) Token: 0x06003D10 RID: 15632 RVA: 0x0001419F File Offset: 0x0001239F
		public int Progress { get; set; }

		// Token: 0x17000B1C RID: 2844
		// (get) Token: 0x06003D11 RID: 15633 RVA: 0x000141A8 File Offset: 0x000123A8
		// (set) Token: 0x06003D12 RID: 15634 RVA: 0x000141B0 File Offset: 0x000123B0
		public int LastSeenProgress { get; set; }

		// Token: 0x17000B1D RID: 2845
		// (get) Token: 0x06003D13 RID: 15635 RVA: 0x000141B9 File Offset: 0x000123B9
		// (set) Token: 0x06003D14 RID: 15636 RVA: 0x000141C1 File Offset: 0x000123C1
		public List<TreasureDrillStepModel> Steps { get; set; }

		// Token: 0x17000B1E RID: 2846
		// (get) Token: 0x06003D15 RID: 15637 RVA: 0x000141CA File Offset: 0x000123CA
		// (set) Token: 0x06003D16 RID: 15638 RVA: 0x000141D2 File Offset: 0x000123D2
		public int LastSeenStep { get; set; }

		// Token: 0x17000B1F RID: 2847
		// (get) Token: 0x06003D17 RID: 15639 RVA: 0x000141DB File Offset: 0x000123DB
		// (set) Token: 0x06003D18 RID: 15640 RVA: 0x000141E3 File Offset: 0x000123E3
		public int CurrentStep { get; set; }

		// Token: 0x17000B20 RID: 2848
		// (get) Token: 0x06003D19 RID: 15641 RVA: 0x000141EC File Offset: 0x000123EC
		// (set) Token: 0x06003D1A RID: 15642 RVA: 0x000141F4 File Offset: 0x000123F4
		public long StartTime { get; set; }

		// Token: 0x17000B21 RID: 2849
		// (get) Token: 0x06003D1B RID: 15643 RVA: 0x000141FD File Offset: 0x000123FD
		// (set) Token: 0x06003D1C RID: 15644 RVA: 0x00014205 File Offset: 0x00012405
		public long FinishTime { get; set; }

		// Token: 0x17000B22 RID: 2850
		// (get) Token: 0x06003D1D RID: 15645 RVA: 0x0001420E File Offset: 0x0001240E
		// (set) Token: 0x06003D1E RID: 15646 RVA: 0x00014216 File Offset: 0x00012416
		public bool IsClaimed { get; set; }
	}
}
