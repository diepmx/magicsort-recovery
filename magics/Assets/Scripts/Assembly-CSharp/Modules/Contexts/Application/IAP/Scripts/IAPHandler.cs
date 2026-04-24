using System;
using System.Threading.Tasks;

namespace Modules.Contexts.Application.IAP.Scripts
{
	// Token: 0x02000BC1 RID: 3009
	public class IAPHandler
	{
		// Token: 0x0600680A RID: 26634 RVA: 0x00021AAF File Offset: 0x0001FCAF
		public Task<bool> OnClickButton(string productId, IAPOrigin iapOrigin, IAPReason iapReason, IAPContext context, bool giveRewardsWithoutAnimation)
		{
			return null;
		}

		// Token: 0x0600680B RID: 26635 RVA: 0x00021AB2 File Offset: 0x0001FCB2
		private Task<bool> PurchaseAsync(string productId, IAPOrigin iapOrigin, IAPReason iapReason, IAPContext context, bool giveRewardsWithoutAnimation)
		{
			return null;
		}

		// Token: 0x0600680C RID: 26636 RVA: 0x00021AB5 File Offset: 0x0001FCB5
		private void SendPurchaseFailed(string productId, IAPReason iapReason, PurchaseResult purchaseResult)
		{
		}
	}
}
