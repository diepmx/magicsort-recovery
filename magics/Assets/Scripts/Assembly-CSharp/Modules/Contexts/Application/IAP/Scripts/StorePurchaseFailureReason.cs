using System;

namespace Modules.Contexts.Application.IAP.Scripts
{
	// Token: 0x02000BC3 RID: 3011
	public enum StorePurchaseFailureReason
	{
		// Token: 0x04003C95 RID: 15509
		NotInitialized = 1,
		// Token: 0x04003C96 RID: 15510
		NotRequestedInApp,
		// Token: 0x04003C97 RID: 15511
		ProductIdIsNull,
		// Token: 0x04003C98 RID: 15512
		ProductIdIsNotAvailableToPurchaseSomehow,
		// Token: 0x04003C99 RID: 15513
		CouldNotVerifyFromBackend
	}
}
