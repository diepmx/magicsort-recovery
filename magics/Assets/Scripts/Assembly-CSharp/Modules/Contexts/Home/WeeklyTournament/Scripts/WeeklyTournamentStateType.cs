using System;

namespace Modules.Contexts.Home.WeeklyTournament.Scripts
{
	// Token: 0x020004DA RID: 1242
	public enum WeeklyTournamentStateType
	{
		// Token: 0x04001328 RID: 4904
		InProgress,
		// Token: 0x04001329 RID: 4905
		Result,
		// Token: 0x0400132A RID: 4906
		Disable,
		// Token: 0x0400132B RID: 4907
		InsufficientLevel,
		// Token: 0x0400132C RID: 4908
		NoCachedTournament,
		// Token: 0x0400132D RID: 4909
		NotFinishedAtBackendResponseButTimeIsUp,
		// Token: 0x0400132E RID: 4910
		FinishedAtBackendResponseButTimeIsNotUp,
		// Token: 0x0400132F RID: 4911
		ResultIntroduced
	}
}
