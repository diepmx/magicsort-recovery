using System;

namespace Modules.Contexts.Home.ChampionsLeague.Services
{
	// Token: 0x02000AEB RID: 2795
	public enum ChampionsLeagueState
	{
		// Token: 0x04003714 RID: 14100
		Disabled,
		// Token: 0x04003715 RID: 14101
		ProgressNotEnough,
		// Token: 0x04003716 RID: 14102
		NoCache,
		// Token: 0x04003717 RID: 14103
		PreJoin,
		// Token: 0x04003718 RID: 14104
		Joined,
		// Token: 0x04003719 RID: 14105
		LocalTimeFinishedUnclaimable,
		// Token: 0x0400371A RID: 14106
		PreJoinWindowClosed,
		// Token: 0x0400371B RID: 14107
		LocalTimeFinishedClaimable,
		// Token: 0x0400371C RID: 14108
		RemoteTimeFinishedClaimable,
		// Token: 0x0400371D RID: 14109
		Claimed
	}
}
