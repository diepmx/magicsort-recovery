using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.TeamArena
{
	// Token: 0x020005F2 RID: 1522
	public class TeamArenaEventResultViewModel
	{
		// Token: 0x040019A6 RID: 6566
		public int TeamRank;

		// Token: 0x040019A7 RID: 6567
		public int PlayerRank;

		// Token: 0x040019A8 RID: 6568
		public RewardModel TeamLeaderboardReward;

		// Token: 0x040019A9 RID: 6569
		public RewardModel PlayerLeaderboardReward;

		// Token: 0x040019AA RID: 6570
		public List<ITeamArenaLeaderboardViewModel> TeamLeaderboard;

		// Token: 0x040019AB RID: 6571
		public List<ITeamArenaLeaderboardViewModel> PlayersLeaderboard;

		// Token: 0x040019AC RID: 6572
		public bool ShowNoContribution;
	}
}
