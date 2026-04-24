using System;

namespace Modules.Contexts.Home.MagicLab.Scripts
{
	// Token: 0x02000926 RID: 2342
	public enum MagicLabStateType
	{
		// Token: 0x04002CE7 RID: 11495
		NoCachedEvent,
		// Token: 0x04002CE8 RID: 11496
		NotIntroduced,
		// Token: 0x04002CE9 RID: 11497
		InProgress,
		// Token: 0x04002CEA RID: 11498
		TimeIsUp,
		// Token: 0x04002CEB RID: 11499
		Claimed,
		// Token: 0x04002CEC RID: 11500
		ClaimedAndTimeIsUp,
		// Token: 0x04002CED RID: 11501
		InsufficientLevel,
		// Token: 0x04002CEE RID: 11502
		Disable
	}
}
