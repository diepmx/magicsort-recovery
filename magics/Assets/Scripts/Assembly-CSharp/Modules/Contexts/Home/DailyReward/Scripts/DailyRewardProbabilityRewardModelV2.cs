using System;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.DailyReward.Scripts
{
	// Token: 0x02000A4A RID: 2634
	[Serializable]
	public class DailyRewardProbabilityRewardModelV2
	{
		// Token: 0x170010E0 RID: 4320
		// (get) Token: 0x06005958 RID: 22872 RVA: 0x0001D3E7 File Offset: 0x0001B5E7
		// (set) Token: 0x06005959 RID: 22873 RVA: 0x0001D3EF File Offset: 0x0001B5EF
		public RewardModel Reward { get; set; }

		// Token: 0x170010E1 RID: 4321
		// (get) Token: 0x0600595A RID: 22874 RVA: 0x0001D3F8 File Offset: 0x0001B5F8
		// (set) Token: 0x0600595B RID: 22875 RVA: 0x0001D400 File Offset: 0x0001B600
		public int Probability { get; set; }
	}
}
