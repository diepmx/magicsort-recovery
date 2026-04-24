using System;

namespace Modules.Contexts.Home.MagicStreakGAE.Scripts
{
	// Token: 0x020008C4 RID: 2244
	[Serializable]
	public class MagicStreakGaeModel
	{
		// Token: 0x17000D7F RID: 3455
		// (get) Token: 0x0600495D RID: 18781 RVA: 0x00017FD2 File Offset: 0x000161D2
		// (set) Token: 0x0600495E RID: 18782 RVA: 0x00017FDA File Offset: 0x000161DA
		public bool IsEventIntroducedEverInLifeTime { get; set; }

		// Token: 0x17000D80 RID: 3456
		// (get) Token: 0x0600495F RID: 18783 RVA: 0x00017FE3 File Offset: 0x000161E3
		// (set) Token: 0x06004960 RID: 18784 RVA: 0x00017FEB File Offset: 0x000161EB
		public bool IsEventIntroduced { get; set; }

		// Token: 0x17000D81 RID: 3457
		// (get) Token: 0x06004961 RID: 18785 RVA: 0x00017FF4 File Offset: 0x000161F4
		// (set) Token: 0x06004962 RID: 18786 RVA: 0x00017FFC File Offset: 0x000161FC
		public int ProgressBarRewardScore { get; set; }

		// Token: 0x17000D82 RID: 3458
		// (get) Token: 0x06004963 RID: 18787 RVA: 0x00018005 File Offset: 0x00016205
		// (set) Token: 0x06004964 RID: 18788 RVA: 0x0001800D File Offset: 0x0001620D
		public int StreakMultiplierIndex { get; set; }

		// Token: 0x17000D83 RID: 3459
		// (get) Token: 0x06004965 RID: 18789 RVA: 0x00018016 File Offset: 0x00016216
		// (set) Token: 0x06004966 RID: 18790 RVA: 0x0001801E File Offset: 0x0001621E
		public int MagicStreakGaeWinCount { get; set; }

		// Token: 0x17000D84 RID: 3460
		// (get) Token: 0x06004967 RID: 18791 RVA: 0x00018027 File Offset: 0x00016227
		// (set) Token: 0x06004968 RID: 18792 RVA: 0x0001802F File Offset: 0x0001622F
		public MagicStreakGaeLiveOpModel CachedLiveOpModel { get; set; }

		// Token: 0x17000D85 RID: 3461
		// (get) Token: 0x06004969 RID: 18793 RVA: 0x00018038 File Offset: 0x00016238
		// (set) Token: 0x0600496A RID: 18794 RVA: 0x00018040 File Offset: 0x00016240
		public string Segment { get; set; }

		// Token: 0x17000D86 RID: 3462
		// (get) Token: 0x0600496B RID: 18795 RVA: 0x00018049 File Offset: 0x00016249
		// (set) Token: 0x0600496C RID: 18796 RVA: 0x00018051 File Offset: 0x00016251
		public int CumulativePlayOnCount { get; set; }

		// Token: 0x17000D87 RID: 3463
		// (get) Token: 0x0600496D RID: 18797 RVA: 0x0001805A File Offset: 0x0001625A
		// (set) Token: 0x0600496E RID: 18798 RVA: 0x00018062 File Offset: 0x00016262
		public int PlayOnCountBetweenSteps { get; set; }
	}
}
