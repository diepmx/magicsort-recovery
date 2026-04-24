using System;

namespace Modules.Contexts.Home.Monetization.SpecialOffer.Scripts
{
	// Token: 0x020007CE RID: 1998
	public enum SpecialOfferState
	{
		// Token: 0x0400245E RID: 9310
		Disable,
		// Token: 0x0400245F RID: 9311
		ProgressNotEnough,
		// Token: 0x04002460 RID: 9312
		NoCache,
		// Token: 0x04002461 RID: 9313
		Enable,
		// Token: 0x04002462 RID: 9314
		LocalTimeIsUp,
		// Token: 0x04002463 RID: 9315
		RemoteTimeIsUp,
		// Token: 0x04002464 RID: 9316
		Purchased,
		// Token: 0x04002465 RID: 9317
		WrongData,
		// Token: 0x04002466 RID: 9318
		AssetsNotReady
	}
}
