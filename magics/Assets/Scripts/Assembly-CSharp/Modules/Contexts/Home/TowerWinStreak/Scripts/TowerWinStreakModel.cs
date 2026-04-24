using System;

namespace Modules.Contexts.Home.TowerWinStreak.Scripts
{
	// Token: 0x020004EF RID: 1263
	[Serializable]
	public class TowerWinStreakModel
	{
		// Token: 0x17000675 RID: 1653
		// (get) Token: 0x06002508 RID: 9480 RVA: 0x0000C906 File Offset: 0x0000AB06
		// (set) Token: 0x06002509 RID: 9481 RVA: 0x0000C90E File Offset: 0x0000AB0E
		public int MaxWinCountRecord { get; set; }

		// Token: 0x17000676 RID: 1654
		// (get) Token: 0x0600250A RID: 9482 RVA: 0x0000C917 File Offset: 0x0000AB17
		// (set) Token: 0x0600250B RID: 9483 RVA: 0x0000C91F File Offset: 0x0000AB1F
		public int MaxWinCount { get; set; }

		// Token: 0x17000677 RID: 1655
		// (get) Token: 0x0600250C RID: 9484 RVA: 0x0000C928 File Offset: 0x0000AB28
		// (set) Token: 0x0600250D RID: 9485 RVA: 0x0000C930 File Offset: 0x0000AB30
		public int WinCount { get; set; }

		// Token: 0x17000678 RID: 1656
		// (get) Token: 0x0600250E RID: 9486 RVA: 0x0000C939 File Offset: 0x0000AB39
		// (set) Token: 0x0600250F RID: 9487 RVA: 0x0000C941 File Offset: 0x0000AB41
		public int LastSeenWinCount { get; set; }

		// Token: 0x17000679 RID: 1657
		// (get) Token: 0x06002510 RID: 9488 RVA: 0x0000C94A File Offset: 0x0000AB4A
		// (set) Token: 0x06002511 RID: 9489 RVA: 0x0000C952 File Offset: 0x0000AB52
		public int LastSeenWinCountBeforeReset { get; set; }

		// Token: 0x1700067A RID: 1658
		// (get) Token: 0x06002512 RID: 9490 RVA: 0x0000C95B File Offset: 0x0000AB5B
		// (set) Token: 0x06002513 RID: 9491 RVA: 0x0000C963 File Offset: 0x0000AB63
		public bool IsEventIntroducedEverInLifeTime { get; set; }

		// Token: 0x1700067B RID: 1659
		// (get) Token: 0x06002514 RID: 9492 RVA: 0x0000C96C File Offset: 0x0000AB6C
		// (set) Token: 0x06002515 RID: 9493 RVA: 0x0000C974 File Offset: 0x0000AB74
		public TowerWinStreakCache TowerWinStreakCache { get; set; }

		// Token: 0x1700067C RID: 1660
		// (get) Token: 0x06002516 RID: 9494 RVA: 0x0000C97D File Offset: 0x0000AB7D
		// (set) Token: 0x06002517 RID: 9495 RVA: 0x0000C985 File Offset: 0x0000AB85
		public float CircleProgressBarFillRatio { get; set; }
	}
}
