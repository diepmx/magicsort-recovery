using System;
using Newtonsoft.Json;
using UnityEngine.Purchasing;

namespace Modules.Contexts.Application.IAP.Scripts
{
	// Token: 0x02000BBF RID: 3007
	[JsonObject("IAPModel")]
	[Serializable]
	public class IAPConfigModel
	{
		// Token: 0x17001391 RID: 5009
		// (get) Token: 0x06006803 RID: 26627 RVA: 0x00021A74 File Offset: 0x0001FC74
		// (set) Token: 0x06006804 RID: 26628 RVA: 0x00021A7C File Offset: 0x0001FC7C
		public string ProductId { get; set; }

		// Token: 0x17001392 RID: 5010
		// (get) Token: 0x06006805 RID: 26629 RVA: 0x00021A85 File Offset: 0x0001FC85
		// (set) Token: 0x06006806 RID: 26630 RVA: 0x00021A8D File Offset: 0x0001FC8D
		public ProductType ProductType { get; set; }

		// Token: 0x17001393 RID: 5011
		// (get) Token: 0x06006807 RID: 26631 RVA: 0x00021A96 File Offset: 0x0001FC96
		// (set) Token: 0x06006808 RID: 26632 RVA: 0x00021A9E File Offset: 0x0001FC9E
		public float DollarEquivalent { get; set; }
	}
}
