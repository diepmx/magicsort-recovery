using System;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.MagicStreakGAE.Scripts
{
	// Token: 0x020008DE RID: 2270
	public struct MagicStreakGaeStepViewModel
	{
		// Token: 0x06004AC8 RID: 19144 RVA: 0x00018796 File Offset: 0x00016996
		public MagicStreakGaeStepViewModel(int currentProgress, int maxProgress, int targetProgress, RewardModel rewardModel)
		{
			this.currentProgress = 0;
			this.maxProgress = 0;
			this.targetProgress = 0;
			this.rewardModel = null;
		}

		// Token: 0x04002B04 RID: 11012
		public int currentProgress;

		// Token: 0x04002B05 RID: 11013
		public int maxProgress;

		// Token: 0x04002B06 RID: 11014
		public int targetProgress;

		// Token: 0x04002B07 RID: 11015
		public RewardModel rewardModel;
	}
}
