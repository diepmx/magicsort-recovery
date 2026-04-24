using System;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.TowerWinStreak.Scripts.UI
{
	// Token: 0x02000507 RID: 1287
	public class TowerWinStreakStepViewModel
	{
		// Token: 0x1700069E RID: 1694
		// (get) Token: 0x060025F1 RID: 9713 RVA: 0x0000CCED File Offset: 0x0000AEED
		// (set) Token: 0x060025F2 RID: 9714 RVA: 0x0000CCF5 File Offset: 0x0000AEF5
		public int Step { get; set; }

		// Token: 0x1700069F RID: 1695
		// (get) Token: 0x060025F3 RID: 9715 RVA: 0x0000CCFE File Offset: 0x0000AEFE
		// (set) Token: 0x060025F4 RID: 9716 RVA: 0x0000CD06 File Offset: 0x0000AF06
		public RewardModel RewardModel { get; set; }

		// Token: 0x170006A0 RID: 1696
		// (get) Token: 0x060025F5 RID: 9717 RVA: 0x0000CD0F File Offset: 0x0000AF0F
		// (set) Token: 0x060025F6 RID: 9718 RVA: 0x0000CD17 File Offset: 0x0000AF17
		public bool IsClaimed { get; set; }

		// Token: 0x170006A1 RID: 1697
		// (get) Token: 0x060025F7 RID: 9719 RVA: 0x0000CD20 File Offset: 0x0000AF20
		// (set) Token: 0x060025F8 RID: 9720 RVA: 0x0000CD28 File Offset: 0x0000AF28
		public bool IsIntermediateStep { get; set; }

		// Token: 0x170006A2 RID: 1698
		// (get) Token: 0x060025F9 RID: 9721 RVA: 0x0000CD31 File Offset: 0x0000AF31
		// (set) Token: 0x060025FA RID: 9722 RVA: 0x0000CD39 File Offset: 0x0000AF39
		public int UpperMainStep { get; set; }

		// Token: 0x170006A3 RID: 1699
		// (get) Token: 0x060025FB RID: 9723 RVA: 0x0000CD42 File Offset: 0x0000AF42
		// (set) Token: 0x060025FC RID: 9724 RVA: 0x0000CD4A File Offset: 0x0000AF4A
		public int LowerMainStep { get; set; }

		// Token: 0x170006A4 RID: 1700
		// (get) Token: 0x060025FD RID: 9725 RVA: 0x0000CD53 File Offset: 0x0000AF53
		// (set) Token: 0x060025FE RID: 9726 RVA: 0x0000CD5B File Offset: 0x0000AF5B
		public int ChestType { get; set; }
	}
}
