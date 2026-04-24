using System;

namespace Modules.Contexts.Home.MagicStreakGAE.Scripts
{
	// Token: 0x020008C5 RID: 2245
	[Serializable]
	public class MagicStreakGaeLiveOpModel
	{
		// Token: 0x17000D88 RID: 3464
		// (get) Token: 0x06004970 RID: 18800 RVA: 0x00018073 File Offset: 0x00016273
		// (set) Token: 0x06004971 RID: 18801 RVA: 0x0001807B File Offset: 0x0001627B
		public string TournamentId { get; set; }

		// Token: 0x17000D89 RID: 3465
		// (get) Token: 0x06004972 RID: 18802 RVA: 0x00018084 File Offset: 0x00016284
		// (set) Token: 0x06004973 RID: 18803 RVA: 0x0001808C File Offset: 0x0001628C
		public long FinishTime { get; set; }

		// Token: 0x17000D8A RID: 3466
		// (get) Token: 0x06004974 RID: 18804 RVA: 0x00018095 File Offset: 0x00016295
		// (set) Token: 0x06004975 RID: 18805 RVA: 0x0001809D File Offset: 0x0001629D
		public long StartTime { get; set; }

		// Token: 0x17000D8B RID: 3467
		// (get) Token: 0x06004976 RID: 18806 RVA: 0x000180A6 File Offset: 0x000162A6
		// (set) Token: 0x06004977 RID: 18807 RVA: 0x000180AE File Offset: 0x000162AE
		public bool IsLastRewardClaimed { get; set; }
	}
}
