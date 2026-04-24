using System;

namespace Modules.Contexts.Home.Monetization.ChooseOneSpecialOffer.Scripts
{
	// Token: 0x02000826 RID: 2086
	public enum ChooseOneSpecialOfferState
	{
		// Token: 0x04002617 RID: 9751
		Disable,
		// Token: 0x04002618 RID: 9752
		ProgressNotEnough,
		// Token: 0x04002619 RID: 9753
		NoCache,
		// Token: 0x0400261A RID: 9754
		Enable,
		// Token: 0x0400261B RID: 9755
		LocalTimeIsUp,
		// Token: 0x0400261C RID: 9756
		RemoteTimeIsUp,
		// Token: 0x0400261D RID: 9757
		Purchased,
		// Token: 0x0400261E RID: 9758
		WrongData
	}
}
