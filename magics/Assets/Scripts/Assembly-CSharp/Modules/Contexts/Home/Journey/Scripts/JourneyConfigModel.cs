using System;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.Journey.Scripts
{
	// Token: 0x02000952 RID: 2386
	[Serializable]
	public class JourneyConfigModel
	{
		// Token: 0x04002DD0 RID: 11728
		public bool IsEnabled;

		// Token: 0x04002DD1 RID: 11729
		public JourneyRewardsConfig[] JourneyRewardsConfigs;

		// Token: 0x04002DD2 RID: 11730
		public JourneyLoopRewardsConfig JourneyLoopRewardsConfig;

		// Token: 0x04002DD3 RID: 11731
		public JourneyPosterConfig[] JourneyPosterConfigs;

		// Token: 0x04002DD4 RID: 11732
		public RewardModel[] CollectionBackoffRewards;
	}
}
