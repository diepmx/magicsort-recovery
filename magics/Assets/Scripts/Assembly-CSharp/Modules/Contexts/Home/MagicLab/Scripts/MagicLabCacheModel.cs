using System;
using System.Collections.Generic;

namespace Modules.Contexts.Home.MagicLab.Scripts
{
	// Token: 0x0200091A RID: 2330
	[Serializable]
	public class MagicLabCacheModel
	{
		// Token: 0x17000E54 RID: 3668
		// (get) Token: 0x06004D81 RID: 19841 RVA: 0x00019505 File Offset: 0x00017705
		// (set) Token: 0x06004D82 RID: 19842 RVA: 0x0001950D File Offset: 0x0001770D
		public string EventId { get; set; }

		// Token: 0x17000E55 RID: 3669
		// (get) Token: 0x06004D83 RID: 19843 RVA: 0x00019516 File Offset: 0x00017716
		// (set) Token: 0x06004D84 RID: 19844 RVA: 0x0001951E File Offset: 0x0001771E
		public string Segment { get; set; }

		// Token: 0x17000E56 RID: 3670
		// (get) Token: 0x06004D85 RID: 19845 RVA: 0x00019527 File Offset: 0x00017727
		// (set) Token: 0x06004D86 RID: 19846 RVA: 0x0001952F File Offset: 0x0001772F
		public List<MagicLabStage> Stages { get; set; }

		// Token: 0x17000E57 RID: 3671
		// (get) Token: 0x06004D87 RID: 19847 RVA: 0x00019538 File Offset: 0x00017738
		// (set) Token: 0x06004D88 RID: 19848 RVA: 0x00019540 File Offset: 0x00017740
		public int CurrentStage { get; set; }

		// Token: 0x17000E58 RID: 3672
		// (get) Token: 0x06004D89 RID: 19849 RVA: 0x00019549 File Offset: 0x00017749
		// (set) Token: 0x06004D8A RID: 19850 RVA: 0x00019551 File Offset: 0x00017751
		public int LastSeenStage { get; set; }

		// Token: 0x17000E59 RID: 3673
		// (get) Token: 0x06004D8B RID: 19851 RVA: 0x0001955A File Offset: 0x0001775A
		// (set) Token: 0x06004D8C RID: 19852 RVA: 0x00019562 File Offset: 0x00017762
		public long StartTime { get; set; }

		// Token: 0x17000E5A RID: 3674
		// (get) Token: 0x06004D8D RID: 19853 RVA: 0x0001956B File Offset: 0x0001776B
		// (set) Token: 0x06004D8E RID: 19854 RVA: 0x00019573 File Offset: 0x00017773
		public long FinishTime { get; set; }

		// Token: 0x17000E5B RID: 3675
		// (get) Token: 0x06004D8F RID: 19855 RVA: 0x0001957C File Offset: 0x0001777C
		// (set) Token: 0x06004D90 RID: 19856 RVA: 0x00019584 File Offset: 0x00017784
		public bool IsClaimed { get; set; }

		// Token: 0x17000E5C RID: 3676
		// (get) Token: 0x06004D91 RID: 19857 RVA: 0x0001958D File Offset: 0x0001778D
		// (set) Token: 0x06004D92 RID: 19858 RVA: 0x00019595 File Offset: 0x00017795
		public int EventType { get; set; }
	}
}
