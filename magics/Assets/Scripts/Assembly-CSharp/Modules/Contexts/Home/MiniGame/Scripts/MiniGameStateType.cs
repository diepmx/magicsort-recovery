using System;

namespace Modules.Contexts.Home.MiniGame.Scripts
{
	// Token: 0x02000841 RID: 2113
	public enum MiniGameStateType
	{
		// Token: 0x040026EA RID: 9962
		NoCachedEvent,
		// Token: 0x040026EB RID: 9963
		NotIntroduced,
		// Token: 0x040026EC RID: 9964
		InProgress,
		// Token: 0x040026ED RID: 9965
		TimeIsUp,
		// Token: 0x040026EE RID: 9966
		Claimed,
		// Token: 0x040026EF RID: 9967
		ClaimedAndTimeIsUp,
		// Token: 0x040026F0 RID: 9968
		InsufficientLevel,
		// Token: 0x040026F1 RID: 9969
		Disable
	}
}
