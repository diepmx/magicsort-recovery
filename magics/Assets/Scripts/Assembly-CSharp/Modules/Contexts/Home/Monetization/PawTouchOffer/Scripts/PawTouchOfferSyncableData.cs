using System;

namespace Modules.Contexts.Home.Monetization.PawTouchOffer.Scripts
{
	// Token: 0x020007B9 RID: 1977
	[Serializable]
	public class PawTouchOfferSyncableData
	{
		// Token: 0x17000B86 RID: 2950
		// (get) Token: 0x06003F14 RID: 16148 RVA: 0x00014C01 File Offset: 0x00012E01
		// (set) Token: 0x06003F15 RID: 16149 RVA: 0x00014C09 File Offset: 0x00012E09
		public string EventId { get; set; }

		// Token: 0x17000B87 RID: 2951
		// (get) Token: 0x06003F16 RID: 16150 RVA: 0x00014C12 File Offset: 0x00012E12
		// (set) Token: 0x06003F17 RID: 16151 RVA: 0x00014C1A File Offset: 0x00012E1A
		public bool IsPurchased { get; set; }

		// Token: 0x17000B88 RID: 2952
		// (get) Token: 0x06003F18 RID: 16152 RVA: 0x00014C23 File Offset: 0x00012E23
		// (set) Token: 0x06003F19 RID: 16153 RVA: 0x00014C2B File Offset: 0x00012E2B
		public bool IsShowed { get; set; }

		// Token: 0x17000B89 RID: 2953
		// (get) Token: 0x06003F1A RID: 16154 RVA: 0x00014C34 File Offset: 0x00012E34
		// (set) Token: 0x06003F1B RID: 16155 RVA: 0x00014C3C File Offset: 0x00012E3C
		public long ShowEndDate { get; set; }

		// Token: 0x17000B8A RID: 2954
		// (get) Token: 0x06003F1C RID: 16156 RVA: 0x00014C45 File Offset: 0x00012E45
		// (set) Token: 0x06003F1D RID: 16157 RVA: 0x00014C4D File Offset: 0x00012E4D
		public bool IsClaimSent { get; set; }
	}
}
