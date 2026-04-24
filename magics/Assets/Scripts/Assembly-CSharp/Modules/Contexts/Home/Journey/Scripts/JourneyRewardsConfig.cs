using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.Journey.Scripts
{
	// Token: 0x02000959 RID: 2393
	[Serializable]
	public class JourneyRewardsConfig
	{
		// Token: 0x04002DDA RID: 11738
		public int Level;

		// Token: 0x04002DDB RID: 11739
		public List<RewardModel> Rewards;
	}
}
