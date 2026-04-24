using System;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.TeamArena
{
	// Token: 0x020005EE RID: 1518
	public class TeamArenaPlayerViewModel : ITeamArenaLeaderboardViewModel
	{
		// Token: 0x04001991 RID: 6545
		public string UserId;

		// Token: 0x04001992 RID: 6546
		public string UserName;

		// Token: 0x04001993 RID: 6547
		public string TeamName;

		// Token: 0x04001994 RID: 6548
		public string AvatarUrl;

		// Token: 0x04001995 RID: 6549
		public string AvatarId;

		// Token: 0x04001996 RID: 6550
		public string TokenId;

		// Token: 0x04001997 RID: 6551
		public string NameStyleId;

		// Token: 0x04001998 RID: 6552
		public string FrameId;

		// Token: 0x04001999 RID: 6553
		public int Progress;

		// Token: 0x0400199A RID: 6554
		public int Rank;

		// Token: 0x0400199B RID: 6555
		public bool IsMe;

		// Token: 0x0400199C RID: 6556
		public RewardModel Reward;

		// Token: 0x0400199D RID: 6557
		public bool IsSelectable;
	}
}
