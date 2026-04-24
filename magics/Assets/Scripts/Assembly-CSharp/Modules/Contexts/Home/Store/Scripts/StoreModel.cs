using System;

namespace Modules.Contexts.Home.Store.Scripts
{
	// Token: 0x0200062D RID: 1581
	public class StoreModel
	{
		// Token: 0x1700084F RID: 2127
		// (get) Token: 0x06002F83 RID: 12163 RVA: 0x0000FB50 File Offset: 0x0000DD50
		// (set) Token: 0x06002F84 RID: 12164 RVA: 0x0000FB58 File Offset: 0x0000DD58
		public int CurrentSpecialOfferRank { get; set; }

		// Token: 0x17000850 RID: 2128
		// (get) Token: 0x06002F85 RID: 12165 RVA: 0x0000FB61 File Offset: 0x0000DD61
		// (set) Token: 0x06002F86 RID: 12166 RVA: 0x0000FB69 File Offset: 0x0000DD69
		public int MaxPurchasedBundleIndex { get; set; }
	}
}
