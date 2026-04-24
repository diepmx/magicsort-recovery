using System;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.TowerWinStreak.Scripts
{
	// Token: 0x020004F3 RID: 1267
	[Serializable]
	public class TowerWinStreakStepConfigModel
	{
		// Token: 0x17000684 RID: 1668
		// (get) Token: 0x0600252A RID: 9514 RVA: 0x0000CA25 File Offset: 0x0000AC25
		// (set) Token: 0x0600252B RID: 9515 RVA: 0x0000CA2D File Offset: 0x0000AC2D
		public int Step { get; set; }

		// Token: 0x17000685 RID: 1669
		// (get) Token: 0x0600252C RID: 9516 RVA: 0x0000CA36 File Offset: 0x0000AC36
		// (set) Token: 0x0600252D RID: 9517 RVA: 0x0000CA3E File Offset: 0x0000AC3E
		public RewardModel RewardModel { get; set; }
	}
}
