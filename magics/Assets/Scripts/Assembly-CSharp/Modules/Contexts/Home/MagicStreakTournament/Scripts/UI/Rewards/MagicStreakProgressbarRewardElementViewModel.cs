using System;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts.UI.Rewards
{
	// Token: 0x0200089C RID: 2204
	public class MagicStreakProgressbarRewardElementViewModel
	{
		// Token: 0x17000CF5 RID: 3317
		// (get) Token: 0x06004744 RID: 18244 RVA: 0x000173E8 File Offset: 0x000155E8
		// (set) Token: 0x06004745 RID: 18245 RVA: 0x000173F0 File Offset: 0x000155F0
		public RewardModel RewardModel { get; private set; }

		// Token: 0x17000CF6 RID: 3318
		// (get) Token: 0x06004746 RID: 18246 RVA: 0x000173F9 File Offset: 0x000155F9
		// (set) Token: 0x06004747 RID: 18247 RVA: 0x00017401 File Offset: 0x00015601
		public bool IsLastReward { get; private set; }

		// Token: 0x17000CF7 RID: 3319
		// (get) Token: 0x06004748 RID: 18248 RVA: 0x0001740A File Offset: 0x0001560A
		// (set) Token: 0x06004749 RID: 18249 RVA: 0x00017412 File Offset: 0x00015612
		public bool IsFirstReward { get; private set; }

		// Token: 0x17000CF8 RID: 3320
		// (get) Token: 0x0600474A RID: 18250 RVA: 0x0001741B File Offset: 0x0001561B
		// (set) Token: 0x0600474B RID: 18251 RVA: 0x00017423 File Offset: 0x00015623
		public bool IsCurrentReward { get; set; }

		// Token: 0x17000CF9 RID: 3321
		// (get) Token: 0x0600474C RID: 18252 RVA: 0x0001742C File Offset: 0x0001562C
		// (set) Token: 0x0600474D RID: 18253 RVA: 0x00017434 File Offset: 0x00015634
		public bool IsClaimed { get; set; }

		// Token: 0x17000CFA RID: 3322
		// (get) Token: 0x0600474E RID: 18254 RVA: 0x0001743D File Offset: 0x0001563D
		// (set) Token: 0x0600474F RID: 18255 RVA: 0x00017445 File Offset: 0x00015645
		public int Rank { get; private set; }

		// Token: 0x17000CFB RID: 3323
		// (get) Token: 0x06004750 RID: 18256 RVA: 0x0001744E File Offset: 0x0001564E
		// (set) Token: 0x06004751 RID: 18257 RVA: 0x00017456 File Offset: 0x00015656
		public int RewardScore { get; private set; }

		// Token: 0x06004752 RID: 18258 RVA: 0x0001745F File Offset: 0x0001565F
		public MagicStreakProgressbarRewardElementViewModel(RewardModel rewardModel, bool isLastReward, bool isFirstReward, bool isCurrentReward, bool isClaimed, int rank, int rewardScore)
		{
		}
	}
}
