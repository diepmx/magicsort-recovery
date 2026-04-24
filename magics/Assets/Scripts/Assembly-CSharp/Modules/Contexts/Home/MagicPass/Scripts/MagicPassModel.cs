using System;

namespace Modules.Contexts.Home.MagicPass.Scripts
{
	// Token: 0x020008E7 RID: 2279
	[Serializable]
	public class MagicPassModel
	{
		// Token: 0x17000DE9 RID: 3561
		// (get) Token: 0x06004B0F RID: 19215 RVA: 0x00018983 File Offset: 0x00016B83
		// (set) Token: 0x06004B10 RID: 19216 RVA: 0x0001898B File Offset: 0x00016B8B
		public bool IsEventIntroducedEverInLifeTime { get; set; }

		// Token: 0x17000DEA RID: 3562
		// (get) Token: 0x06004B11 RID: 19217 RVA: 0x00018994 File Offset: 0x00016B94
		// (set) Token: 0x06004B12 RID: 19218 RVA: 0x0001899C File Offset: 0x00016B9C
		public MagicPassCacheModel CacheModel { get; set; }
	}
}
