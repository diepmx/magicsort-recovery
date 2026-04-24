using System;

namespace Modules.Contexts.Home.ChampionsLeague.Services
{
	// Token: 0x02000AE1 RID: 2785
	public enum Status
	{
		// Token: 0x040036DA RID: 14042
		None,
		// Token: 0x040036DB RID: 14043
		NewUser,
		// Token: 0x040036DC RID: 14044
		PreJoined,
		// Token: 0x040036DD RID: 14045
		Joined,
		// Token: 0x040036DE RID: 14046
		NonJoinableStatus,
		// Token: 0x040036DF RID: 14047
		NonClaimableFinish,
		// Token: 0x040036E0 RID: 14048
		ClaimableFinish,
		// Token: 0x040036E1 RID: 14049
		Claimed
	}
}
