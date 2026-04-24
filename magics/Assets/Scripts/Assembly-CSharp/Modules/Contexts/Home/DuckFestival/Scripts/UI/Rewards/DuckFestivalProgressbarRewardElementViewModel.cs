using System;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.DuckFestival.Scripts.UI.Rewards
{
	// Token: 0x02000A32 RID: 2610
	public class DuckFestivalProgressbarRewardElementViewModel
	{
		// Token: 0x170010B7 RID: 4279
		// (get) Token: 0x06005881 RID: 22657 RVA: 0x0001CFE9 File Offset: 0x0001B1E9
		// (set) Token: 0x06005882 RID: 22658 RVA: 0x0001CFF1 File Offset: 0x0001B1F1
		public RewardModel RewardModel { get; private set; }

		// Token: 0x170010B8 RID: 4280
		// (get) Token: 0x06005883 RID: 22659 RVA: 0x0001CFFA File Offset: 0x0001B1FA
		// (set) Token: 0x06005884 RID: 22660 RVA: 0x0001D002 File Offset: 0x0001B202
		public bool IsLastReward { get; private set; }

		// Token: 0x170010B9 RID: 4281
		// (get) Token: 0x06005885 RID: 22661 RVA: 0x0001D00B File Offset: 0x0001B20B
		// (set) Token: 0x06005886 RID: 22662 RVA: 0x0001D013 File Offset: 0x0001B213
		public bool IsFirstReward { get; private set; }

		// Token: 0x170010BA RID: 4282
		// (get) Token: 0x06005887 RID: 22663 RVA: 0x0001D01C File Offset: 0x0001B21C
		// (set) Token: 0x06005888 RID: 22664 RVA: 0x0001D024 File Offset: 0x0001B224
		public bool IsCurrentReward { get; set; }

		// Token: 0x170010BB RID: 4283
		// (get) Token: 0x06005889 RID: 22665 RVA: 0x0001D02D File Offset: 0x0001B22D
		// (set) Token: 0x0600588A RID: 22666 RVA: 0x0001D035 File Offset: 0x0001B235
		public bool IsClaimed { get; set; }

		// Token: 0x170010BC RID: 4284
		// (get) Token: 0x0600588B RID: 22667 RVA: 0x0001D03E File Offset: 0x0001B23E
		// (set) Token: 0x0600588C RID: 22668 RVA: 0x0001D046 File Offset: 0x0001B246
		public int Rank { get; private set; }

		// Token: 0x0600588D RID: 22669 RVA: 0x0001D04F File Offset: 0x0001B24F
		public DuckFestivalProgressbarRewardElementViewModel(RewardModel rewardModel, bool isLastReward, bool isFirstReward, bool isCurrentReward, bool isClaimed, int rank)
		{
		}
	}
}
