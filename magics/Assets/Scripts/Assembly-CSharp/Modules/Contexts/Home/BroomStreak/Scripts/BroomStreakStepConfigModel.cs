using System;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.BroomStreak.Scripts
{
	// Token: 0x02000AF7 RID: 2807
	[Serializable]
	public class BroomStreakStepConfigModel
	{
		// Token: 0x17001228 RID: 4648
		// (get) Token: 0x0600600C RID: 24588 RVA: 0x0001F5FA File Offset: 0x0001D7FA
		// (set) Token: 0x0600600D RID: 24589 RVA: 0x0001F602 File Offset: 0x0001D802
		public int Step { get; set; }

		// Token: 0x17001229 RID: 4649
		// (get) Token: 0x0600600E RID: 24590 RVA: 0x0001F60B File Offset: 0x0001D80B
		// (set) Token: 0x0600600F RID: 24591 RVA: 0x0001F613 File Offset: 0x0001D813
		public bool IsCheckpoint { get; set; }

		// Token: 0x1700122A RID: 4650
		// (get) Token: 0x06006010 RID: 24592 RVA: 0x0001F61C File Offset: 0x0001D81C
		// (set) Token: 0x06006011 RID: 24593 RVA: 0x0001F624 File Offset: 0x0001D824
		public int ChestViewType { get; set; }

		// Token: 0x1700122B RID: 4651
		// (get) Token: 0x06006012 RID: 24594 RVA: 0x0001F62D File Offset: 0x0001D82D
		// (set) Token: 0x06006013 RID: 24595 RVA: 0x0001F635 File Offset: 0x0001D835
		public RewardModel RewardModel { get; set; }

		// Token: 0x1700122C RID: 4652
		// (get) Token: 0x06006014 RID: 24596 RVA: 0x0001F63E File Offset: 0x0001D83E
		// (set) Token: 0x06006015 RID: 24597 RVA: 0x0001F646 File Offset: 0x0001D846
		public RewardModel RewardModelWithCollection { get; set; }
	}
}
