using System;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.MagicPass.Scripts.UI
{
	// Token: 0x0200090F RID: 2319
	public class MagicPassRewardElementViewModel
	{
		// Token: 0x17000E38 RID: 3640
		// (get) Token: 0x06004D2B RID: 19755 RVA: 0x000192E2 File Offset: 0x000174E2
		// (set) Token: 0x06004D2C RID: 19756 RVA: 0x000192EA File Offset: 0x000174EA
		public int StepIndex { get; set; }

		// Token: 0x17000E39 RID: 3641
		// (get) Token: 0x06004D2D RID: 19757 RVA: 0x000192F3 File Offset: 0x000174F3
		// (set) Token: 0x06004D2E RID: 19758 RVA: 0x000192FB File Offset: 0x000174FB
		public RewardModel FreeReward { get; set; }

		// Token: 0x17000E3A RID: 3642
		// (get) Token: 0x06004D2F RID: 19759 RVA: 0x00019304 File Offset: 0x00017504
		// (set) Token: 0x06004D30 RID: 19760 RVA: 0x0001930C File Offset: 0x0001750C
		public RewardModel PaidReward { get; set; }

		// Token: 0x17000E3B RID: 3643
		// (get) Token: 0x06004D31 RID: 19761 RVA: 0x00019315 File Offset: 0x00017515
		// (set) Token: 0x06004D32 RID: 19762 RVA: 0x0001931D File Offset: 0x0001751D
		public bool IsFreeRewardClaimed { get; set; }

		// Token: 0x17000E3C RID: 3644
		// (get) Token: 0x06004D33 RID: 19763 RVA: 0x00019326 File Offset: 0x00017526
		// (set) Token: 0x06004D34 RID: 19764 RVA: 0x0001932E File Offset: 0x0001752E
		public bool IsFreeRewardClaimable { get; set; }

		// Token: 0x17000E3D RID: 3645
		// (get) Token: 0x06004D35 RID: 19765 RVA: 0x00019337 File Offset: 0x00017537
		// (set) Token: 0x06004D36 RID: 19766 RVA: 0x0001933F File Offset: 0x0001753F
		public bool IsPaidRewardClaimed { get; set; }

		// Token: 0x17000E3E RID: 3646
		// (get) Token: 0x06004D37 RID: 19767 RVA: 0x00019348 File Offset: 0x00017548
		// (set) Token: 0x06004D38 RID: 19768 RVA: 0x00019350 File Offset: 0x00017550
		public bool IsPaidRewardClaimable { get; set; }

		// Token: 0x17000E3F RID: 3647
		// (get) Token: 0x06004D39 RID: 19769 RVA: 0x00019359 File Offset: 0x00017559
		// (set) Token: 0x06004D3A RID: 19770 RVA: 0x00019361 File Offset: 0x00017561
		public bool IsPaidRewardLocked { get; set; }

		// Token: 0x17000E40 RID: 3648
		// (get) Token: 0x06004D3B RID: 19771 RVA: 0x0001936A File Offset: 0x0001756A
		// (set) Token: 0x06004D3C RID: 19772 RVA: 0x00019372 File Offset: 0x00017572
		public bool IsLastReward { get; set; }

		// Token: 0x17000E41 RID: 3649
		// (get) Token: 0x06004D3D RID: 19773 RVA: 0x0001937B File Offset: 0x0001757B
		// (set) Token: 0x06004D3E RID: 19774 RVA: 0x00019383 File Offset: 0x00017583
		public bool IsFirstReward { get; set; }

		// Token: 0x17000E42 RID: 3650
		// (get) Token: 0x06004D3F RID: 19775 RVA: 0x0001938C File Offset: 0x0001758C
		// (set) Token: 0x06004D40 RID: 19776 RVA: 0x00019394 File Offset: 0x00017594
		public bool IsCurrentReward { get; set; }

		// Token: 0x17000E43 RID: 3651
		// (get) Token: 0x06004D41 RID: 19777 RVA: 0x0001939D File Offset: 0x0001759D
		// (set) Token: 0x06004D42 RID: 19778 RVA: 0x000193A5 File Offset: 0x000175A5
		public bool IsReachedRewardStep { get; set; }

		// Token: 0x17000E44 RID: 3652
		// (get) Token: 0x06004D43 RID: 19779 RVA: 0x000193AE File Offset: 0x000175AE
		// (set) Token: 0x06004D44 RID: 19780 RVA: 0x000193B6 File Offset: 0x000175B6
		public bool IsClaimActivationSeen { get; set; }

		// Token: 0x06004D45 RID: 19781 RVA: 0x000193BF File Offset: 0x000175BF
		public MagicPassRewardElementViewModel(int stepIndex, RewardModel freeReward, RewardModel paidReward, bool isFreeRewardClaimed, bool isFreeRewardClaimable, bool isPaidRewardClaimed, bool isPaidRewardClaimable, bool isPaidRewardLocked, bool isFirstReward, bool isLastReward, bool isCurrentReward, bool isReachedRewardStep, bool isClaimActivationSeen)
		{
		}
	}
}
