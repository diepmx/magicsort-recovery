using System;

namespace Modules.Contexts.Home.Collection.Scripts
{
	// Token: 0x02000A82 RID: 2690
	public enum CollectionStateType
	{
		// Token: 0x0400344D RID: 13389
		NoCachedEvent,
		// Token: 0x0400344E RID: 13390
		NotIntroduced,
		// Token: 0x0400344F RID: 13391
		InProgress,
		// Token: 0x04003450 RID: 13392
		TimeIsUp,
		// Token: 0x04003451 RID: 13393
		Claimed,
		// Token: 0x04003452 RID: 13394
		ClaimedAndTimeIsUp,
		// Token: 0x04003453 RID: 13395
		InsufficientLevel,
		// Token: 0x04003454 RID: 13396
		Disable
	}
}
