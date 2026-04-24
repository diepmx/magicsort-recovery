using System;

namespace Modules.Contexts.Home.BroomStreak.Scripts
{
	// Token: 0x02000B00 RID: 2816
	public enum BroomStreakStateType
	{
		// Token: 0x040037CB RID: 14283
		NoCachedEvent,
		// Token: 0x040037CC RID: 14284
		NotIntroduced,
		// Token: 0x040037CD RID: 14285
		InProgress,
		// Token: 0x040037CE RID: 14286
		TimeIsUp,
		// Token: 0x040037CF RID: 14287
		Claimed,
		// Token: 0x040037D0 RID: 14288
		ClaimedAndTimeIsUp,
		// Token: 0x040037D1 RID: 14289
		InsufficientLevel,
		// Token: 0x040037D2 RID: 14290
		Disable
	}
}
