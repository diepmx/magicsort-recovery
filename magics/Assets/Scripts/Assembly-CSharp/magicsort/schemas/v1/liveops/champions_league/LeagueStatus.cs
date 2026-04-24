using System;

namespace magicsort.schemas.v1.liveops.champions_league
{
	// Token: 0x02000CF5 RID: 3317
	public enum LeagueStatus : sbyte
	{
		// Token: 0x0400405A RID: 16474
		Unknown,
		// Token: 0x0400405B RID: 16475
		NewUser,
		// Token: 0x0400405C RID: 16476
		PreJoined,
		// Token: 0x0400405D RID: 16477
		Joined,
		// Token: 0x0400405E RID: 16478
		NonJoinable,
		// Token: 0x0400405F RID: 16479
		NonClaimableFinish,
		// Token: 0x04004060 RID: 16480
		ClaimableFinish,
		// Token: 0x04004061 RID: 16481
		Claimed
	}
}
