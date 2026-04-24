using System;
using System.Collections.Generic;

namespace Modules.Contexts.Home.Store.Scripts
{
	// Token: 0x0200062B RID: 1579
	[Serializable]
	public class StoreConfigModelV2
	{
		// Token: 0x1700084B RID: 2123
		// (get) Token: 0x06002F79 RID: 12153 RVA: 0x0000FAFC File Offset: 0x0000DCFC
		// (set) Token: 0x06002F7A RID: 12154 RVA: 0x0000FB04 File Offset: 0x0000DD04
		public List<StoreSpecialBundleModel> StoreSpecialBundles { get; set; }

		// Token: 0x1700084C RID: 2124
		// (get) Token: 0x06002F7B RID: 12155 RVA: 0x0000FB0D File Offset: 0x0000DD0D
		// (set) Token: 0x06002F7C RID: 12156 RVA: 0x0000FB15 File Offset: 0x0000DD15
		public List<StorePermanentBundleModel> StorePermanentBundles { get; set; }

		// Token: 0x1700084D RID: 2125
		// (get) Token: 0x06002F7D RID: 12157 RVA: 0x0000FB1E File Offset: 0x0000DD1E
		// (set) Token: 0x06002F7E RID: 12158 RVA: 0x0000FB26 File Offset: 0x0000DD26
		public List<StoreBundleModel> StoreBundles { get; set; }
	}
}
