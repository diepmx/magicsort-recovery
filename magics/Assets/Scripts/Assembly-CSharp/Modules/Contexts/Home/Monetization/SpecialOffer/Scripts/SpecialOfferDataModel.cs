using System;

namespace Modules.Contexts.Home.Monetization.SpecialOffer.Scripts
{
	// Token: 0x020007C6 RID: 1990
	[Serializable]
	public class SpecialOfferDataModel
	{
		// Token: 0x17000BA4 RID: 2980
		// (get) Token: 0x06003F86 RID: 16262 RVA: 0x00014E9A File Offset: 0x0001309A
		// (set) Token: 0x06003F87 RID: 16263 RVA: 0x00014EA2 File Offset: 0x000130A2
		public SpecialOfferSyncableDataModel SpecialOfferSyncableDataModel { get; set; }

		// Token: 0x17000BA5 RID: 2981
		// (get) Token: 0x06003F88 RID: 16264 RVA: 0x00014EAB File Offset: 0x000130AB
		// (set) Token: 0x06003F89 RID: 16265 RVA: 0x00014EB3 File Offset: 0x000130B3
		public SpecialOfferResponse SpecialOfferResponse { get; set; }

		// Token: 0x17000BA6 RID: 2982
		// (get) Token: 0x06003F8A RID: 16266 RVA: 0x00014EBC File Offset: 0x000130BC
		// (set) Token: 0x06003F8B RID: 16267 RVA: 0x00014EC4 File Offset: 0x000130C4
		public int PopupTriggerCount { get; set; }

		// Token: 0x17000BA7 RID: 2983
		// (get) Token: 0x06003F8C RID: 16268 RVA: 0x00014ECD File Offset: 0x000130CD
		// (set) Token: 0x06003F8D RID: 16269 RVA: 0x00014ED5 File Offset: 0x000130D5
		public bool IsPopupShown { get; set; }

		// Token: 0x17000BA8 RID: 2984
		// (get) Token: 0x06003F8E RID: 16270 RVA: 0x00014EDE File Offset: 0x000130DE
		// (set) Token: 0x06003F8F RID: 16271 RVA: 0x00014EE6 File Offset: 0x000130E6
		public int PopupTypeForOldSpecialOffer { get; set; }
	}
}
