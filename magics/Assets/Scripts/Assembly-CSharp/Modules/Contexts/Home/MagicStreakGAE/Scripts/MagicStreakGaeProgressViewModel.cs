using System;

namespace Modules.Contexts.Home.MagicStreakGAE.Scripts
{
	// Token: 0x020008DF RID: 2271
	public struct MagicStreakGaeProgressViewModel
	{
		// Token: 0x06004AC9 RID: 19145 RVA: 0x000187B4 File Offset: 0x000169B4
		public MagicStreakGaeProgressViewModel(int streakMultiplierIndex, int streakMultiplierValue)
		{
			this.StreakMultiplierIndex = 0;
			this.StreakMultiplierValue = 0;
		}

		// Token: 0x04002B08 RID: 11016
		public int StreakMultiplierIndex;

		// Token: 0x04002B09 RID: 11017
		public int StreakMultiplierValue;
	}
}
