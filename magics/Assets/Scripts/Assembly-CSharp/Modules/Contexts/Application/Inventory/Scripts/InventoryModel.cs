using System;
using System.Collections.Generic;

namespace Modules.Contexts.Application.Inventory.Scripts
{
	// Token: 0x02000BAE RID: 2990
	[Serializable]
	public class InventoryModel
	{
		// Token: 0x17001328 RID: 4904
		// (get) Token: 0x060066A5 RID: 26277 RVA: 0x000212EB File Offset: 0x0001F4EB
		// (set) Token: 0x060066A6 RID: 26278 RVA: 0x000212F3 File Offset: 0x0001F4F3
		public bool UsedPlayOnForFree { get; set; }

		// Token: 0x04003BCD RID: 15309
		public Dictionary<int, int> CurrencyAmountByType;

		// Token: 0x04003BCE RID: 15310
		public Dictionary<int, DateTime> TimedCurrencyEndDateByType;

		// Token: 0x04003BCF RID: 15311
		public Dictionary<int, DateTime> LimitlessCurrencyEndDateByType;

		// Token: 0x04003BD0 RID: 15312
		public Dictionary<int, int> PendingCurrencyAmountByType;

		// Token: 0x04003BD1 RID: 15313
		public Dictionary<int, TimeSpan> PendingTimedCurrencyByType;

		// Token: 0x04003BD2 RID: 15314
		public Dictionary<int, TimeSpan> PendingLimitlessCurrencyByType;

		// Token: 0x04003BD3 RID: 15315
		public DateTime LifeFillDate;

		// Token: 0x04003BD5 RID: 15317
		public Dictionary<int, int> PendingCollectionPackAmountByType;

		// Token: 0x04003BD6 RID: 15318
		public int SpendCoin;

		// Token: 0x04003BD7 RID: 15319
		public bool SpendEventSent;
	}
}
