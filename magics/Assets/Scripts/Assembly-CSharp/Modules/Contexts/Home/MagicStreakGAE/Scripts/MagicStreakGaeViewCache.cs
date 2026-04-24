using System;
using System.Collections.Generic;
using JetBrains.Annotations;

namespace Modules.Contexts.Home.MagicStreakGAE.Scripts
{
	// Token: 0x020008E2 RID: 2274
	public struct MagicStreakGaeViewCache
	{
		// Token: 0x06004ACF RID: 19151 RVA: 0x000187DA File Offset: 0x000169DA
		public bool ShouldPlayStreakMultiplierStepAnimation()
		{
			return false;
		}

		// Token: 0x06004AD0 RID: 19152 RVA: 0x000187DD File Offset: 0x000169DD
		public bool ShouldPlayRewardAnimation()
		{
			return false;
		}

		// Token: 0x06004AD1 RID: 19153 RVA: 0x000187E0 File Offset: 0x000169E0
		public bool ShouldPlayAnimation()
		{
			return false;
		}

		// Token: 0x04002B0C RID: 11020
		public MagicStreakGaeAnimationType MagicStreakGaeAnimationType;

		// Token: 0x04002B0D RID: 11021
		public MagicStreakGaeProgressViewModel LastSeenMultiplierBarViewModel;

		// Token: 0x04002B0E RID: 11022
		public MagicStreakGaeProgressViewModel CurrentMultiplierBarViewModel;

		// Token: 0x04002B0F RID: 11023
		public int LevelMultiplierForLevelWinAnimation;

		// Token: 0x04002B10 RID: 11024
		public int CurrentRewardScore;

		// Token: 0x04002B11 RID: 11025
		public List<int> Multipliers;

		// Token: 0x04002B12 RID: 11026
		public MagicStreakGaeStepViewModel CurrentStepViewModel;

		// Token: 0x04002B13 RID: 11027
		public MagicStreakGaeStepViewModel LastSeenStepViewModel;

		// Token: 0x04002B14 RID: 11028
		public bool IsAllStepsClaimed;

		// Token: 0x04002B15 RID: 11029
		public DateTime EndDateUtc;

		// Token: 0x04002B16 RID: 11030
		public int CurrentStepIndexInRewards;

		// Token: 0x04002B17 RID: 11031
		public List<MagicStreakGaeRewardElementViewModel> ProgressbarRewards;

		// Token: 0x04002B18 RID: 11032
		[CanBeNull]
		public List<MagicStreakGaeStepViewModel> MagicStreakGaeStepViewModels;
	}
}
