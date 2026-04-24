using System;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.MagicStreakGAE.Scripts
{
	// Token: 0x020008D6 RID: 2262
	public struct MagicStreakGaeRewardElementViewModel
	{
		// Token: 0x17000DC1 RID: 3521
		// (get) Token: 0x06004A58 RID: 19032 RVA: 0x000185A1 File Offset: 0x000167A1
		// (set) Token: 0x06004A59 RID: 19033 RVA: 0x000185A9 File Offset: 0x000167A9
		public RewardModel RewardModel { readonly get; set; }

		// Token: 0x17000DC2 RID: 3522
		// (get) Token: 0x06004A5A RID: 19034 RVA: 0x000185B2 File Offset: 0x000167B2
		// (set) Token: 0x06004A5B RID: 19035 RVA: 0x000185BA File Offset: 0x000167BA
		public bool IsLastReward { readonly get; set; }

		// Token: 0x17000DC3 RID: 3523
		// (get) Token: 0x06004A5C RID: 19036 RVA: 0x000185C3 File Offset: 0x000167C3
		// (set) Token: 0x06004A5D RID: 19037 RVA: 0x000185CB File Offset: 0x000167CB
		public bool IsFirstReward { readonly get; set; }

		// Token: 0x17000DC4 RID: 3524
		// (get) Token: 0x06004A5E RID: 19038 RVA: 0x000185D4 File Offset: 0x000167D4
		// (set) Token: 0x06004A5F RID: 19039 RVA: 0x000185DC File Offset: 0x000167DC
		public bool IsCurrentReward { readonly get; set; }

		// Token: 0x17000DC5 RID: 3525
		// (get) Token: 0x06004A60 RID: 19040 RVA: 0x000185E5 File Offset: 0x000167E5
		// (set) Token: 0x06004A61 RID: 19041 RVA: 0x000185ED File Offset: 0x000167ED
		public bool IsClaimed { readonly get; set; }

		// Token: 0x17000DC6 RID: 3526
		// (get) Token: 0x06004A62 RID: 19042 RVA: 0x000185F6 File Offset: 0x000167F6
		// (set) Token: 0x06004A63 RID: 19043 RVA: 0x000185FE File Offset: 0x000167FE
		public int Rank { readonly get; set; }

		// Token: 0x17000DC7 RID: 3527
		// (get) Token: 0x06004A64 RID: 19044 RVA: 0x00018607 File Offset: 0x00016807
		// (set) Token: 0x06004A65 RID: 19045 RVA: 0x0001860F File Offset: 0x0001680F
		public int RewardScore { readonly get; set; }

		// Token: 0x06004A66 RID: 19046 RVA: 0x00018618 File Offset: 0x00016818
		public MagicStreakGaeRewardElementViewModel(RewardModel rewardModel, bool isLastReward, bool isFirstReward, bool isCurrentReward, bool isClaimed, int rank, int rewardScore)
		{
			this.RewardModel = null;
			this.IsLastReward = false;
			this.IsFirstReward = false;
			this.IsCurrentReward = false;
			this.IsClaimed = false;
			this.Rank = 0;
			this.RewardScore = 0;
		}
	}
}
