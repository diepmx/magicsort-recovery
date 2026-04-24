using System;
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Extension;

namespace Modules.Contexts.Application.IAP.Scripts
{
	// Token: 0x02000BC2 RID: 3010
	public class PurchaseResult
	{
		// Token: 0x17001394 RID: 5012
		// (get) Token: 0x0600680E RID: 26638 RVA: 0x00021ABF File Offset: 0x0001FCBF
		// (set) Token: 0x0600680F RID: 26639 RVA: 0x00021AC7 File Offset: 0x0001FCC7
		public bool IsSuccess { get; set; }

		// Token: 0x17001395 RID: 5013
		// (get) Token: 0x06006810 RID: 26640 RVA: 0x00021AD0 File Offset: 0x0001FCD0
		// (set) Token: 0x06006811 RID: 26641 RVA: 0x00021AD8 File Offset: 0x0001FCD8
		public bool IsVerified { get; set; }

		// Token: 0x17001396 RID: 5014
		// (get) Token: 0x06006812 RID: 26642 RVA: 0x00021AE1 File Offset: 0x0001FCE1
		// (set) Token: 0x06006813 RID: 26643 RVA: 0x00021AE9 File Offset: 0x0001FCE9
		public bool FailureReasonIsPurchaseFailureDescription { get; set; }

		// Token: 0x17001397 RID: 5015
		// (get) Token: 0x06006814 RID: 26644 RVA: 0x00021AF2 File Offset: 0x0001FCF2
		// (set) Token: 0x06006815 RID: 26645 RVA: 0x00021AFA File Offset: 0x0001FCFA
		public PurchaseFailureDescription PurchaseFailureDescription { get; set; }

		// Token: 0x17001398 RID: 5016
		// (get) Token: 0x06006816 RID: 26646 RVA: 0x00021B03 File Offset: 0x0001FD03
		// (set) Token: 0x06006817 RID: 26647 RVA: 0x00021B0B File Offset: 0x0001FD0B
		public bool FailureReasonIsPurchaseFailureReason { get; set; }

		// Token: 0x17001399 RID: 5017
		// (get) Token: 0x06006818 RID: 26648 RVA: 0x00021B14 File Offset: 0x0001FD14
		// (set) Token: 0x06006819 RID: 26649 RVA: 0x00021B1C File Offset: 0x0001FD1C
		public PurchaseFailureReason PurchaseFailureReason { get; set; }

		// Token: 0x1700139A RID: 5018
		// (get) Token: 0x0600681A RID: 26650 RVA: 0x00021B25 File Offset: 0x0001FD25
		// (set) Token: 0x0600681B RID: 26651 RVA: 0x00021B2D File Offset: 0x0001FD2D
		public bool FailureReasonIsStorePurchaseFailureReason { get; set; }

		// Token: 0x1700139B RID: 5019
		// (get) Token: 0x0600681C RID: 26652 RVA: 0x00021B36 File Offset: 0x0001FD36
		// (set) Token: 0x0600681D RID: 26653 RVA: 0x00021B3E File Offset: 0x0001FD3E
		public StorePurchaseFailureReason StorePurchaseFailureReason { get; set; }

		// Token: 0x0600681E RID: 26654 RVA: 0x00021B47 File Offset: 0x0001FD47
		public static PurchaseResult Fail(StorePurchaseFailureReason storePurchaseFailureReason)
		{
			return null;
		}

		// Token: 0x0600681F RID: 26655 RVA: 0x00021B4A File Offset: 0x0001FD4A
		public static PurchaseResult Fail(PurchaseFailureDescription purchaseFailureDescription)
		{
			return null;
		}

		// Token: 0x06006820 RID: 26656 RVA: 0x00021B4D File Offset: 0x0001FD4D
		public static PurchaseResult Fail(PurchaseFailureReason purchaseFailureReason)
		{
			return null;
		}

		// Token: 0x06006821 RID: 26657 RVA: 0x00021B50 File Offset: 0x0001FD50
		public static PurchaseResult Success()
		{
			return null;
		}

		// Token: 0x06006822 RID: 26658 RVA: 0x00021B53 File Offset: 0x0001FD53
		public static PurchaseResult UnableToVerify()
		{
			return null;
		}

		// Token: 0x06006823 RID: 26659 RVA: 0x00021B56 File Offset: 0x0001FD56
		public string GetFailReason()
		{
			return null;
		}
	}
}
