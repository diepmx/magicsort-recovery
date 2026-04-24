using System;

namespace Modules.Contexts.Home.TowerWinStreak.Scripts
{
	// Token: 0x020004EE RID: 1262
	[Serializable]
	public class TowerWinStreakCache
	{
		// Token: 0x1700066F RID: 1647
		// (get) Token: 0x060024FB RID: 9467 RVA: 0x0000C898 File Offset: 0x0000AA98
		// (set) Token: 0x060024FC RID: 9468 RVA: 0x0000C8A0 File Offset: 0x0000AAA0
		public string EventId { get; set; }

		// Token: 0x17000670 RID: 1648
		// (get) Token: 0x060024FD RID: 9469 RVA: 0x0000C8A9 File Offset: 0x0000AAA9
		// (set) Token: 0x060024FE RID: 9470 RVA: 0x0000C8B1 File Offset: 0x0000AAB1
		public long StartTime { get; set; }

		// Token: 0x17000671 RID: 1649
		// (get) Token: 0x060024FF RID: 9471 RVA: 0x0000C8BA File Offset: 0x0000AABA
		// (set) Token: 0x06002500 RID: 9472 RVA: 0x0000C8C2 File Offset: 0x0000AAC2
		public long FinishTime { get; set; }

		// Token: 0x17000672 RID: 1650
		// (get) Token: 0x06002501 RID: 9473 RVA: 0x0000C8CB File Offset: 0x0000AACB
		// (set) Token: 0x06002502 RID: 9474 RVA: 0x0000C8D3 File Offset: 0x0000AAD3
		public bool IsEventIntroduced { get; set; }

		// Token: 0x17000673 RID: 1651
		// (get) Token: 0x06002503 RID: 9475 RVA: 0x0000C8DC File Offset: 0x0000AADC
		// (set) Token: 0x06002504 RID: 9476 RVA: 0x0000C8E4 File Offset: 0x0000AAE4
		public bool IsClaimed { get; set; }

		// Token: 0x17000674 RID: 1652
		// (get) Token: 0x06002505 RID: 9477 RVA: 0x0000C8ED File Offset: 0x0000AAED
		// (set) Token: 0x06002506 RID: 9478 RVA: 0x0000C8F5 File Offset: 0x0000AAF5
		public TowerWinStreakConfigModelCache TowerWinStreakConfigModel { get; set; }
	}
}
