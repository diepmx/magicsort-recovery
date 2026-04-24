using System;

namespace Modules.Contexts.Home.Monetization.ChooseOneSpecialOffer.Scripts
{
	// Token: 0x0200081F RID: 2079
	[Serializable]
	public class ChooseOneSpecialOfferDataModel
	{
		// Token: 0x17000C63 RID: 3171
		// (get) Token: 0x060042C1 RID: 17089 RVA: 0x00016072 File Offset: 0x00014272
		// (set) Token: 0x060042C2 RID: 17090 RVA: 0x0001607A File Offset: 0x0001427A
		public ChooseOneSpecialOfferSyncableDataModel ChooseOneSpecialOfferSyncableDataModel { get; set; }

		// Token: 0x17000C64 RID: 3172
		// (get) Token: 0x060042C3 RID: 17091 RVA: 0x00016083 File Offset: 0x00014283
		// (set) Token: 0x060042C4 RID: 17092 RVA: 0x0001608B File Offset: 0x0001428B
		public ChooseOneSpecialOfferResponse ChooseOneSpecialOfferResponse { get; set; }

		// Token: 0x17000C65 RID: 3173
		// (get) Token: 0x060042C5 RID: 17093 RVA: 0x00016094 File Offset: 0x00014294
		// (set) Token: 0x060042C6 RID: 17094 RVA: 0x0001609C File Offset: 0x0001429C
		public int PopupTriggerCount { get; set; }

		// Token: 0x17000C66 RID: 3174
		// (get) Token: 0x060042C7 RID: 17095 RVA: 0x000160A5 File Offset: 0x000142A5
		// (set) Token: 0x060042C8 RID: 17096 RVA: 0x000160AD File Offset: 0x000142AD
		public bool IsPopupShown { get; set; }
	}
}
