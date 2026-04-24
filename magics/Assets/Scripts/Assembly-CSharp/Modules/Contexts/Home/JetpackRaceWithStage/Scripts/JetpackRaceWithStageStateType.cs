using System;

namespace Modules.Contexts.Home.JetpackRaceWithStage.Scripts
{
	// Token: 0x02000989 RID: 2441
	public enum JetpackRaceWithStageStateType
	{
		// Token: 0x04002EF3 RID: 12019
		Disable,
		// Token: 0x04002EF4 RID: 12020
		ProgressNotEnough,
		// Token: 0x04002EF5 RID: 12021
		NoCache,
		// Token: 0x04002EF6 RID: 12022
		Join,
		// Token: 0x04002EF7 RID: 12023
		InProgress,
		// Token: 0x04002EF8 RID: 12024
		LocalTimeIsUp,
		// Token: 0x04002EF9 RID: 12025
		RemoteTimeIsUp,
		// Token: 0x04002EFA RID: 12026
		ClaimedLocally,
		// Token: 0x04002EFB RID: 12027
		LastStageWinLimitReached
	}
}
