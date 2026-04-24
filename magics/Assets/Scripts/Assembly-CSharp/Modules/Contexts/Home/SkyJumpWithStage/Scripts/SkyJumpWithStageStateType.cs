using System;

namespace Modules.Contexts.Home.SkyJumpWithStage.Scripts
{
	// Token: 0x0200067D RID: 1661
	public enum SkyJumpWithStageStateType
	{
		// Token: 0x04001C44 RID: 7236
		Disable,
		// Token: 0x04001C45 RID: 7237
		ProgressNotEnough,
		// Token: 0x04001C46 RID: 7238
		NoCache,
		// Token: 0x04001C47 RID: 7239
		Join,
		// Token: 0x04001C48 RID: 7240
		InProgress,
		// Token: 0x04001C49 RID: 7241
		FinishedByLocal,
		// Token: 0x04001C4A RID: 7242
		FinishedByRemote,
		// Token: 0x04001C4B RID: 7243
		ClaimedLocally = 8
	}
}
