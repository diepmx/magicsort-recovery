using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Application.IAP.Scripts
{
	// Token: 0x02000BC8 RID: 3016
	[Serializable]
	public class IAPPurchaseVerificationResponse
	{
		// Token: 0x170013A6 RID: 5030
		// (get) Token: 0x06006857 RID: 26711 RVA: 0x00021C47 File Offset: 0x0001FE47
		// (set) Token: 0x06006858 RID: 26712 RVA: 0x00021C4F File Offset: 0x0001FE4F
		[JsonProperty("is_in_app_valid")]
		public bool IsInAppValid { get; set; }
	}
}
