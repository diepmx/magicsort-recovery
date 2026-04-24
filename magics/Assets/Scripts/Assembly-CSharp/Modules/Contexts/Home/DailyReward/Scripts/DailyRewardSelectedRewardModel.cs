using System;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.DailyReward.Scripts
{
	// Token: 0x02000A51 RID: 2641
	[Serializable]
	public class DailyRewardSelectedRewardModel
	{
		// Token: 0x170010FD RID: 4349
		// (get) Token: 0x06005999 RID: 22937 RVA: 0x0001D60C File Offset: 0x0001B80C
		// (set) Token: 0x0600599A RID: 22938 RVA: 0x0001D614 File Offset: 0x0001B814
		public int SelectedRewardIndex { get; set; }

		// Token: 0x170010FE RID: 4350
		// (get) Token: 0x0600599B RID: 22939 RVA: 0x0001D61D File Offset: 0x0001B81D
		// (set) Token: 0x0600599C RID: 22940 RVA: 0x0001D625 File Offset: 0x0001B825
		public RewardModel SelectedReward { get; set; }
	}
}
