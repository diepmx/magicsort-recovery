using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Application.IAP.Scripts
{
	// Token: 0x02000BC9 RID: 3017
	[Serializable]
	public class IAPPurchaseVerificationRequestModel
	{
		// Token: 0x170013A7 RID: 5031
		// (get) Token: 0x0600685A RID: 26714 RVA: 0x00021C60 File Offset: 0x0001FE60
		// (set) Token: 0x0600685B RID: 26715 RVA: 0x00021C68 File Offset: 0x0001FE68
		[JsonProperty("user_id")]
		public string UserId { get; set; }

		// Token: 0x170013A8 RID: 5032
		// (get) Token: 0x0600685C RID: 26716 RVA: 0x00021C71 File Offset: 0x0001FE71
		// (set) Token: 0x0600685D RID: 26717 RVA: 0x00021C79 File Offset: 0x0001FE79
		[JsonProperty("product_id")]
		public string ProductId { get; set; }

		// Token: 0x170013A9 RID: 5033
		// (get) Token: 0x0600685E RID: 26718 RVA: 0x00021C82 File Offset: 0x0001FE82
		// (set) Token: 0x0600685F RID: 26719 RVA: 0x00021C8A File Offset: 0x0001FE8A
		[JsonProperty("purchase_token")]
		public string PurchaseToken { get; set; }
	}
}
