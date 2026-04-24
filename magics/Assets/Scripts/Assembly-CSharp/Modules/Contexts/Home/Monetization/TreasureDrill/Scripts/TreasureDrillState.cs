using System;

namespace Modules.Contexts.Home.Monetization.TreasureDrill.Scripts
{
	// Token: 0x02000798 RID: 1944
	public enum TreasureDrillState
	{
		// Token: 0x04002328 RID: 9000
		Disable,
		// Token: 0x04002329 RID: 9001
		NoCache,
		// Token: 0x0400232A RID: 9002
		NotIntroduced,
		// Token: 0x0400232B RID: 9003
		InsufficientLevel,
		// Token: 0x0400232C RID: 9004
		InProgress,
		// Token: 0x0400232D RID: 9005
		TimeIsUp,
		// Token: 0x0400232E RID: 9006
		ClaimedAndTimeIsUp,
		// Token: 0x0400232F RID: 9007
		Claimed
	}
}
