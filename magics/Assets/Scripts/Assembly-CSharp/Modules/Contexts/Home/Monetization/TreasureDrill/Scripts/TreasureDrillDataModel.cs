using System;

namespace Modules.Contexts.Home.Monetization.TreasureDrill.Scripts
{
	// Token: 0x0200078C RID: 1932
	[Serializable]
	public class TreasureDrillDataModel
	{
		// Token: 0x17000B16 RID: 2838
		// (get) Token: 0x06003D04 RID: 15620 RVA: 0x0001413A File Offset: 0x0001233A
		// (set) Token: 0x06003D05 RID: 15621 RVA: 0x00014142 File Offset: 0x00012342
		public bool IsEventIntroducedEverInLifeTime { get; set; }

		// Token: 0x17000B17 RID: 2839
		// (get) Token: 0x06003D06 RID: 15622 RVA: 0x0001414B File Offset: 0x0001234B
		// (set) Token: 0x06003D07 RID: 15623 RVA: 0x00014153 File Offset: 0x00012353
		public TreasureDrillCacheModel CacheModel { get; set; }
	}
}
