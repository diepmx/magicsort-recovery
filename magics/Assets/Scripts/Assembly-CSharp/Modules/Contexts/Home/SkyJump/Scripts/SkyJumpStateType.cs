using System;

namespace Modules.Contexts.Home.SkyJump.Scripts
{
	// Token: 0x020006B4 RID: 1716
	public enum SkyJumpStateType
	{
		// Token: 0x04001DCE RID: 7630
		Disable,
		// Token: 0x04001DCF RID: 7631
		ProgressNotEnough,
		// Token: 0x04001DD0 RID: 7632
		NoCache,
		// Token: 0x04001DD1 RID: 7633
		Join,
		// Token: 0x04001DD2 RID: 7634
		InProgress,
		// Token: 0x04001DD3 RID: 7635
		FinishedByLocal,
		// Token: 0x04001DD4 RID: 7636
		FinishedByRemote,
		// Token: 0x04001DD5 RID: 7637
		ClaimedLocally = 8
	}
}
