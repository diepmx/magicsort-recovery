using System;

namespace Modules.Contexts.Home.BroomStreak.Scripts
{
	// Token: 0x02000AF2 RID: 2802
	[Serializable]
	public class BroomStreakCache
	{
		// Token: 0x1700120D RID: 4621
		// (get) Token: 0x06005FD1 RID: 24529 RVA: 0x0001F407 File Offset: 0x0001D607
		// (set) Token: 0x06005FD2 RID: 24530 RVA: 0x0001F40F File Offset: 0x0001D60F
		public string EventId { get; set; }

		// Token: 0x1700120E RID: 4622
		// (get) Token: 0x06005FD3 RID: 24531 RVA: 0x0001F418 File Offset: 0x0001D618
		// (set) Token: 0x06005FD4 RID: 24532 RVA: 0x0001F420 File Offset: 0x0001D620
		public long StartTime { get; set; }

		// Token: 0x1700120F RID: 4623
		// (get) Token: 0x06005FD5 RID: 24533 RVA: 0x0001F429 File Offset: 0x0001D629
		// (set) Token: 0x06005FD6 RID: 24534 RVA: 0x0001F431 File Offset: 0x0001D631
		public long FinishTime { get; set; }

		// Token: 0x17001210 RID: 4624
		// (get) Token: 0x06005FD7 RID: 24535 RVA: 0x0001F43A File Offset: 0x0001D63A
		// (set) Token: 0x06005FD8 RID: 24536 RVA: 0x0001F442 File Offset: 0x0001D642
		public bool IsEventIntroduced { get; set; }

		// Token: 0x17001211 RID: 4625
		// (get) Token: 0x06005FD9 RID: 24537 RVA: 0x0001F44B File Offset: 0x0001D64B
		// (set) Token: 0x06005FDA RID: 24538 RVA: 0x0001F453 File Offset: 0x0001D653
		public int EventType { get; set; }

		// Token: 0x17001212 RID: 4626
		// (get) Token: 0x06005FDB RID: 24539 RVA: 0x0001F45C File Offset: 0x0001D65C
		// (set) Token: 0x06005FDC RID: 24540 RVA: 0x0001F464 File Offset: 0x0001D664
		public bool IsClaimed { get; set; }

		// Token: 0x17001213 RID: 4627
		// (get) Token: 0x06005FDD RID: 24541 RVA: 0x0001F46D File Offset: 0x0001D66D
		// (set) Token: 0x06005FDE RID: 24542 RVA: 0x0001F475 File Offset: 0x0001D675
		public BroomStreakConfigModelCache BroomStreakConfigModel { get; set; }
	}
}
