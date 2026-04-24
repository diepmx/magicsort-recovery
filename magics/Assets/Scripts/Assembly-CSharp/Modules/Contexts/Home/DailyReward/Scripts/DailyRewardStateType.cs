using System;

namespace Modules.Contexts.Home.DailyReward.Scripts
{
	// Token: 0x02000A57 RID: 2647
	public enum DailyRewardStateType
	{
		// Token: 0x04003387 RID: 13191
		NoCachedEvent,
		// Token: 0x04003388 RID: 13192
		NotIntroduced,
		// Token: 0x04003389 RID: 13193
		InProgress,
		// Token: 0x0400338A RID: 13194
		TimeIsUp,
		// Token: 0x0400338B RID: 13195
		Claimed,
		// Token: 0x0400338C RID: 13196
		ClaimedAndTimeIsUp,
		// Token: 0x0400338D RID: 13197
		InsufficientLevel,
		// Token: 0x0400338E RID: 13198
		Disable
	}
}
