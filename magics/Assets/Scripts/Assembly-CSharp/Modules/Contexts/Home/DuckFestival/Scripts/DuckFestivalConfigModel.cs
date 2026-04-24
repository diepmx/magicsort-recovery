using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.DuckFestival.Scripts
{
	// Token: 0x02000A13 RID: 2579
	[Serializable]
	public class DuckFestivalConfigModel
	{
		// Token: 0x1700106D RID: 4205
		// (get) Token: 0x06005712 RID: 22290 RVA: 0x0001C82B File Offset: 0x0001AA2B
		// (set) Token: 0x06005713 RID: 22291 RVA: 0x0001C833 File Offset: 0x0001AA33
		public List<DuckFestivalRewardStepModel> GaeRewardStepsWithCollection { get; set; }

		// Token: 0x040031D6 RID: 12758
		public List<DuckFestivalRewardStepModel> GaeRewardSteps;

		// Token: 0x040031D8 RID: 12760
		public int EventOpenLevel;

		// Token: 0x040031D9 RID: 12761
		public bool IsEventEnabled;

		// Token: 0x040031DA RID: 12762
		public int TournamentType;

		// Token: 0x040031DB RID: 12763
		public List<RewardModel> LeaderboardRewards;

		// Token: 0x040031DC RID: 12764
		public List<RewardModel> LeaderboardRewardsWithCollection;
	}
}
