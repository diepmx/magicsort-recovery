using System;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts.UI.Leaderboard
{
	// Token: 0x020008AF RID: 2223
	public class MagicStreakTournamentLeaderboardPlayerViewModel
	{
		// Token: 0x17000D1C RID: 3356
		// (get) Token: 0x0600480B RID: 18443 RVA: 0x000177CC File Offset: 0x000159CC
		// (set) Token: 0x0600480C RID: 18444 RVA: 0x000177D4 File Offset: 0x000159D4
		public int Rank { get; private set; }

		// Token: 0x17000D1D RID: 3357
		// (get) Token: 0x0600480D RID: 18445 RVA: 0x000177DD File Offset: 0x000159DD
		// (set) Token: 0x0600480E RID: 18446 RVA: 0x000177E5 File Offset: 0x000159E5
		public string UserName { get; private set; }

		// Token: 0x17000D1E RID: 3358
		// (get) Token: 0x0600480F RID: 18447 RVA: 0x000177EE File Offset: 0x000159EE
		// (set) Token: 0x06004810 RID: 18448 RVA: 0x000177F6 File Offset: 0x000159F6
		public int CoinReward { get; private set; }

		// Token: 0x17000D1F RID: 3359
		// (get) Token: 0x06004811 RID: 18449 RVA: 0x000177FF File Offset: 0x000159FF
		// (set) Token: 0x06004812 RID: 18450 RVA: 0x00017807 File Offset: 0x00015A07
		public bool IsMe { get; private set; }

		// Token: 0x17000D20 RID: 3360
		// (get) Token: 0x06004813 RID: 18451 RVA: 0x00017810 File Offset: 0x00015A10
		// (set) Token: 0x06004814 RID: 18452 RVA: 0x00017818 File Offset: 0x00015A18
		public int Score { get; private set; }

		// Token: 0x17000D21 RID: 3361
		// (get) Token: 0x06004815 RID: 18453 RVA: 0x00017821 File Offset: 0x00015A21
		// (set) Token: 0x06004816 RID: 18454 RVA: 0x00017829 File Offset: 0x00015A29
		public string UserId { get; private set; }

		// Token: 0x17000D22 RID: 3362
		// (get) Token: 0x06004817 RID: 18455 RVA: 0x00017832 File Offset: 0x00015A32
		// (set) Token: 0x06004818 RID: 18456 RVA: 0x0001783A File Offset: 0x00015A3A
		public string ProfilePictureUrl { get; private set; }

		// Token: 0x17000D23 RID: 3363
		// (get) Token: 0x06004819 RID: 18457 RVA: 0x00017843 File Offset: 0x00015A43
		// (set) Token: 0x0600481A RID: 18458 RVA: 0x0001784B File Offset: 0x00015A4B
		public string PictureId { get; private set; }

		// Token: 0x17000D24 RID: 3364
		// (get) Token: 0x0600481B RID: 18459 RVA: 0x00017854 File Offset: 0x00015A54
		// (set) Token: 0x0600481C RID: 18460 RVA: 0x0001785C File Offset: 0x00015A5C
		public RewardModel RewardModel { get; set; }

		// Token: 0x17000D25 RID: 3365
		// (get) Token: 0x0600481D RID: 18461 RVA: 0x00017865 File Offset: 0x00015A65
		// (set) Token: 0x0600481E RID: 18462 RVA: 0x0001786D File Offset: 0x00015A6D
		public bool IsBot { get; set; }

		// Token: 0x0600481F RID: 18463 RVA: 0x00017876 File Offset: 0x00015A76
		public MagicStreakTournamentLeaderboardPlayerViewModel(int rank, string userName, bool isMe, int score, string userId, string profilePictureUrl, string pictureId, bool isBot)
		{
		}

		// Token: 0x06004820 RID: 18464 RVA: 0x0001787E File Offset: 0x00015A7E
		public MagicStreakTournamentLeaderboardPlayerViewModel Clone()
		{
			return null;
		}

		// Token: 0x06004821 RID: 18465 RVA: 0x00017881 File Offset: 0x00015A81
		public void SetRank(int rank)
		{
		}
	}
}
