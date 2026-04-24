using System;
using System.Collections.Generic;

namespace Modules.Contexts.Home.BroomStreak.Scripts
{
	// Token: 0x02000AF4 RID: 2804
	[Serializable]
	public class BroomStreakConfigModel
	{
		// Token: 0x1700121F RID: 4639
		// (get) Token: 0x06005FF7 RID: 24567 RVA: 0x0001F549 File Offset: 0x0001D749
		// (set) Token: 0x06005FF8 RID: 24568 RVA: 0x0001F551 File Offset: 0x0001D751
		public bool IsEnabled { get; set; }

		// Token: 0x17001220 RID: 4640
		// (get) Token: 0x06005FF9 RID: 24569 RVA: 0x0001F55A File Offset: 0x0001D75A
		// (set) Token: 0x06005FFA RID: 24570 RVA: 0x0001F562 File Offset: 0x0001D762
		public int EventType { get; set; }

		// Token: 0x17001221 RID: 4641
		// (get) Token: 0x06005FFB RID: 24571 RVA: 0x0001F56B File Offset: 0x0001D76B
		// (set) Token: 0x06005FFC RID: 24572 RVA: 0x0001F573 File Offset: 0x0001D773
		public bool ShouldShowInLevelIcon { get; set; }

		// Token: 0x17001222 RID: 4642
		// (get) Token: 0x06005FFD RID: 24573 RVA: 0x0001F57C File Offset: 0x0001D77C
		// (set) Token: 0x06005FFE RID: 24574 RVA: 0x0001F584 File Offset: 0x0001D784
		public int FirstLevelToShow { get; set; }

		// Token: 0x17001223 RID: 4643
		// (get) Token: 0x06005FFF RID: 24575 RVA: 0x0001F58D File Offset: 0x0001D78D
		// (set) Token: 0x06006000 RID: 24576 RVA: 0x0001F595 File Offset: 0x0001D795
		public List<BroomStreakStepConfigModel> Steps { get; set; }
	}
}
