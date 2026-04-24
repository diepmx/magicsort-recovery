using System;

namespace Modules.Contexts.Home.MagicPass.Scripts
{
	// Token: 0x020008EF RID: 2287
	public enum MagicPassStateType
	{
		// Token: 0x04002B6C RID: 11116
		Disable,
		// Token: 0x04002B6D RID: 11117
		InsufficientLevel,
		// Token: 0x04002B6E RID: 11118
		NotIntroduced,
		// Token: 0x04002B6F RID: 11119
		NoCachedEvent,
		// Token: 0x04002B70 RID: 11120
		InProgress,
		// Token: 0x04002B71 RID: 11121
		ClaimedLocally,
		// Token: 0x04002B72 RID: 11122
		LocalTimeIsUp,
		// Token: 0x04002B73 RID: 11123
		RemoteTimeIsUp
	}
}
