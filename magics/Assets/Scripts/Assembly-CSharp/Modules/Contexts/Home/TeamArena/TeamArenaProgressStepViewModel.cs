using System;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.TeamArena
{
	// Token: 0x020005F5 RID: 1525
	public struct TeamArenaProgressStepViewModel
	{
		// Token: 0x17000812 RID: 2066
		// (get) Token: 0x06002DFD RID: 11773 RVA: 0x0000F47E File Offset: 0x0000D67E
		public bool Completed
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040019B8 RID: 6584
		public int Index;

		// Token: 0x040019B9 RID: 6585
		public int Target;

		// Token: 0x040019BA RID: 6586
		public int Progress;

		// Token: 0x040019BB RID: 6587
		public int LastSeenProgress;

		// Token: 0x040019BC RID: 6588
		public RewardModel Reward;
	}
}
