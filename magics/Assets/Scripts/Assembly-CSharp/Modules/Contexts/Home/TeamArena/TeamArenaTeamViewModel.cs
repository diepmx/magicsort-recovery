using System;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.TeamArena
{
	// Token: 0x020005EF RID: 1519
	public class TeamArenaTeamViewModel : ITeamArenaLeaderboardViewModel
	{
		// Token: 0x0400199E RID: 6558
		public string TeamId;

		// Token: 0x0400199F RID: 6559
		public string Name;

		// Token: 0x040019A0 RID: 6560
		public int BadgeId;

		// Token: 0x040019A1 RID: 6561
		public int Progress;

		// Token: 0x040019A2 RID: 6562
		public RewardModel Reward;

		// Token: 0x040019A3 RID: 6563
		public int Rank;

		// Token: 0x040019A4 RID: 6564
		public bool MyTeam;

		// Token: 0x040019A5 RID: 6565
		public bool IsSelectable;
	}
}
