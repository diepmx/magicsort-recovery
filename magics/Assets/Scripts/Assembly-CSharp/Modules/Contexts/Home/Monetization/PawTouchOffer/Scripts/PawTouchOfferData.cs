using System;

namespace Modules.Contexts.Home.Monetization.PawTouchOffer.Scripts
{
	// Token: 0x020007B7 RID: 1975
	[Serializable]
	public class PawTouchOfferData
	{
		// Token: 0x17000B80 RID: 2944
		// (get) Token: 0x06003F06 RID: 16134 RVA: 0x00014B8B File Offset: 0x00012D8B
		// (set) Token: 0x06003F07 RID: 16135 RVA: 0x00014B93 File Offset: 0x00012D93
		public PawTouchOfferLocalData PawTouchOfferLocalData { get; set; }

		// Token: 0x17000B81 RID: 2945
		// (get) Token: 0x06003F08 RID: 16136 RVA: 0x00014B9C File Offset: 0x00012D9C
		// (set) Token: 0x06003F09 RID: 16137 RVA: 0x00014BA4 File Offset: 0x00012DA4
		public PawTouchOfferSyncableData PawTouchOfferSyncableData { get; set; }
	}
}
