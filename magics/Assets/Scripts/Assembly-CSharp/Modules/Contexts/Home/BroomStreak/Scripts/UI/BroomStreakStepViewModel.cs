using System;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.BroomStreak.Scripts.UI
{
	// Token: 0x02000B16 RID: 2838
	public class BroomStreakStepViewModel
	{
		// Token: 0x17001276 RID: 4726
		// (get) Token: 0x060061B0 RID: 25008 RVA: 0x0001FE22 File Offset: 0x0001E022
		// (set) Token: 0x060061B1 RID: 25009 RVA: 0x0001FE2A File Offset: 0x0001E02A
		public int Step { get; set; }

		// Token: 0x17001277 RID: 4727
		// (get) Token: 0x060061B2 RID: 25010 RVA: 0x0001FE33 File Offset: 0x0001E033
		// (set) Token: 0x060061B3 RID: 25011 RVA: 0x0001FE3B File Offset: 0x0001E03B
		public RewardModel RewardModel { get; set; }

		// Token: 0x17001278 RID: 4728
		// (get) Token: 0x060061B4 RID: 25012 RVA: 0x0001FE44 File Offset: 0x0001E044
		// (set) Token: 0x060061B5 RID: 25013 RVA: 0x0001FE4C File Offset: 0x0001E04C
		public bool IsClaimed { get; set; }

		// Token: 0x17001279 RID: 4729
		// (get) Token: 0x060061B6 RID: 25014 RVA: 0x0001FE55 File Offset: 0x0001E055
		// (set) Token: 0x060061B7 RID: 25015 RVA: 0x0001FE5D File Offset: 0x0001E05D
		public bool IsIntermediateStep { get; set; }

		// Token: 0x1700127A RID: 4730
		// (get) Token: 0x060061B8 RID: 25016 RVA: 0x0001FE66 File Offset: 0x0001E066
		// (set) Token: 0x060061B9 RID: 25017 RVA: 0x0001FE6E File Offset: 0x0001E06E
		public int UpperMainStep { get; set; }

		// Token: 0x1700127B RID: 4731
		// (get) Token: 0x060061BA RID: 25018 RVA: 0x0001FE77 File Offset: 0x0001E077
		// (set) Token: 0x060061BB RID: 25019 RVA: 0x0001FE7F File Offset: 0x0001E07F
		public int LowerMainStep { get; set; }

		// Token: 0x1700127C RID: 4732
		// (get) Token: 0x060061BC RID: 25020 RVA: 0x0001FE88 File Offset: 0x0001E088
		// (set) Token: 0x060061BD RID: 25021 RVA: 0x0001FE90 File Offset: 0x0001E090
		public int UpperCheckPointStep { get; set; }

		// Token: 0x1700127D RID: 4733
		// (get) Token: 0x060061BE RID: 25022 RVA: 0x0001FE99 File Offset: 0x0001E099
		// (set) Token: 0x060061BF RID: 25023 RVA: 0x0001FEA1 File Offset: 0x0001E0A1
		public int LowerCheckPointStep { get; set; }

		// Token: 0x1700127E RID: 4734
		// (get) Token: 0x060061C0 RID: 25024 RVA: 0x0001FEAA File Offset: 0x0001E0AA
		// (set) Token: 0x060061C1 RID: 25025 RVA: 0x0001FEB2 File Offset: 0x0001E0B2
		public int ChestType { get; set; }

		// Token: 0x1700127F RID: 4735
		// (get) Token: 0x060061C2 RID: 25026 RVA: 0x0001FEBB File Offset: 0x0001E0BB
		// (set) Token: 0x060061C3 RID: 25027 RVA: 0x0001FEC3 File Offset: 0x0001E0C3
		public bool IsCheckpoint { get; set; }

		// Token: 0x17001280 RID: 4736
		// (get) Token: 0x060061C4 RID: 25028 RVA: 0x0001FECC File Offset: 0x0001E0CC
		// (set) Token: 0x060061C5 RID: 25029 RVA: 0x0001FED4 File Offset: 0x0001E0D4
		public bool IsRewardClaimedAlready { get; set; }
	}
}
