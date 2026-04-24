using System;
using System.Threading.Tasks;

namespace Modules.Contexts.Application.IAP.Scripts
{
	// Token: 0x02000BCD RID: 3021
	public class RequestedIAP
	{
		// Token: 0x0600686D RID: 26733 RVA: 0x00021CCE File Offset: 0x0001FECE
		public RequestedIAP(string productId)
		{
		}

		// Token: 0x04003CD8 RID: 15576
		public TaskCompletionSource<PurchaseResult> purchaseCompletionSource;

		// Token: 0x04003CD9 RID: 15577
		public string productId;
	}
}
