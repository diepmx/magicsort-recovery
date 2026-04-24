using System;

namespace Modules.Contexts.Home.BroomStreak.Scripts
{
	// Token: 0x02000AF3 RID: 2803
	[Serializable]
	public class BroomStreakModel
	{
		// Token: 0x17001214 RID: 4628
		// (get) Token: 0x06005FE0 RID: 24544 RVA: 0x0001F486 File Offset: 0x0001D686
		// (set) Token: 0x06005FE1 RID: 24545 RVA: 0x0001F48E File Offset: 0x0001D68E
		public int MaxWinCountRecord { get; set; }

		// Token: 0x17001215 RID: 4629
		// (get) Token: 0x06005FE2 RID: 24546 RVA: 0x0001F497 File Offset: 0x0001D697
		// (set) Token: 0x06005FE3 RID: 24547 RVA: 0x0001F49F File Offset: 0x0001D69F
		public int MaxWinCount { get; set; }

		// Token: 0x17001216 RID: 4630
		// (get) Token: 0x06005FE4 RID: 24548 RVA: 0x0001F4A8 File Offset: 0x0001D6A8
		// (set) Token: 0x06005FE5 RID: 24549 RVA: 0x0001F4B0 File Offset: 0x0001D6B0
		public int WinCount { get; set; }

		// Token: 0x17001217 RID: 4631
		// (get) Token: 0x06005FE6 RID: 24550 RVA: 0x0001F4B9 File Offset: 0x0001D6B9
		// (set) Token: 0x06005FE7 RID: 24551 RVA: 0x0001F4C1 File Offset: 0x0001D6C1
		public int MaxClaimedStepIndex { get; set; }

		// Token: 0x17001218 RID: 4632
		// (get) Token: 0x06005FE8 RID: 24552 RVA: 0x0001F4CA File Offset: 0x0001D6CA
		// (set) Token: 0x06005FE9 RID: 24553 RVA: 0x0001F4D2 File Offset: 0x0001D6D2
		public int LastSeenMaxClaimedStepIndex { get; set; }

		// Token: 0x17001219 RID: 4633
		// (get) Token: 0x06005FEA RID: 24554 RVA: 0x0001F4DB File Offset: 0x0001D6DB
		// (set) Token: 0x06005FEB RID: 24555 RVA: 0x0001F4E3 File Offset: 0x0001D6E3
		public int MaxClaimedCheckPointStepIndex { get; set; }

		// Token: 0x1700121A RID: 4634
		// (get) Token: 0x06005FEC RID: 24556 RVA: 0x0001F4EC File Offset: 0x0001D6EC
		// (set) Token: 0x06005FED RID: 24557 RVA: 0x0001F4F4 File Offset: 0x0001D6F4
		public int LastSeenWinCount { get; set; }

		// Token: 0x1700121B RID: 4635
		// (get) Token: 0x06005FEE RID: 24558 RVA: 0x0001F4FD File Offset: 0x0001D6FD
		// (set) Token: 0x06005FEF RID: 24559 RVA: 0x0001F505 File Offset: 0x0001D705
		public int LastSeenWinCountBeforeFallDown { get; set; }

		// Token: 0x1700121C RID: 4636
		// (get) Token: 0x06005FF0 RID: 24560 RVA: 0x0001F50E File Offset: 0x0001D70E
		// (set) Token: 0x06005FF1 RID: 24561 RVA: 0x0001F516 File Offset: 0x0001D716
		public bool IsEventIntroducedEverInLifeTime { get; set; }

		// Token: 0x1700121D RID: 4637
		// (get) Token: 0x06005FF2 RID: 24562 RVA: 0x0001F51F File Offset: 0x0001D71F
		// (set) Token: 0x06005FF3 RID: 24563 RVA: 0x0001F527 File Offset: 0x0001D727
		public BroomStreakCache BroomStreakCache { get; set; }

		// Token: 0x1700121E RID: 4638
		// (get) Token: 0x06005FF4 RID: 24564 RVA: 0x0001F530 File Offset: 0x0001D730
		// (set) Token: 0x06005FF5 RID: 24565 RVA: 0x0001F538 File Offset: 0x0001D738
		public float CircleProgressBarFillRatio { get; set; }
	}
}
