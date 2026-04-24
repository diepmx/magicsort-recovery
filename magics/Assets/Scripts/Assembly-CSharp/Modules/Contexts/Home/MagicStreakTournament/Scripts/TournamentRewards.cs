using System;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts
{
	// Token: 0x0200087B RID: 2171
	[Serializable]
	public class TournamentRewards
	{
		// Token: 0x17000CE8 RID: 3304
		// (get) Token: 0x0600460F RID: 17935 RVA: 0x00016FD0 File Offset: 0x000151D0
		// (set) Token: 0x06004610 RID: 17936 RVA: 0x00016FD8 File Offset: 0x000151D8
		public RewardModel FirstRankRewardModel { get; set; }

		// Token: 0x17000CE9 RID: 3305
		// (get) Token: 0x06004611 RID: 17937 RVA: 0x00016FE1 File Offset: 0x000151E1
		// (set) Token: 0x06004612 RID: 17938 RVA: 0x00016FE9 File Offset: 0x000151E9
		public RewardModel SecondRankRewardModel { get; set; }

		// Token: 0x17000CEA RID: 3306
		// (get) Token: 0x06004613 RID: 17939 RVA: 0x00016FF2 File Offset: 0x000151F2
		// (set) Token: 0x06004614 RID: 17940 RVA: 0x00016FFA File Offset: 0x000151FA
		public RewardModel ThirdRankRewardModel { get; set; }

		// Token: 0x17000CEB RID: 3307
		// (get) Token: 0x06004615 RID: 17941 RVA: 0x00017003 File Offset: 0x00015203
		// (set) Token: 0x06004616 RID: 17942 RVA: 0x0001700B File Offset: 0x0001520B
		public RewardModel OtherRanksRewardModel { get; set; }

		// Token: 0x17000CEC RID: 3308
		// (get) Token: 0x06004617 RID: 17943 RVA: 0x00017014 File Offset: 0x00015214
		// (set) Token: 0x06004618 RID: 17944 RVA: 0x0001701C File Offset: 0x0001521C
		public int OtherRanksLimit { get; set; }
	}
}
