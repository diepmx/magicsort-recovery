using System;

namespace Modules.Contexts.Home.WeeklyTournament.Scripts
{
	// Token: 0x020004CB RID: 1227
	[Serializable]
	public class WeeklyTournamentRewards
	{
		// Token: 0x17000605 RID: 1541
		// (get) Token: 0x0600235A RID: 9050 RVA: 0x0000BF3F File Offset: 0x0000A13F
		// (set) Token: 0x0600235B RID: 9051 RVA: 0x0000BF47 File Offset: 0x0000A147
		public int FirstRankCoinRewardAmount { get; set; }

		// Token: 0x17000606 RID: 1542
		// (get) Token: 0x0600235C RID: 9052 RVA: 0x0000BF50 File Offset: 0x0000A150
		// (set) Token: 0x0600235D RID: 9053 RVA: 0x0000BF58 File Offset: 0x0000A158
		public int SecondRankCoinRewardAmount { get; set; }

		// Token: 0x17000607 RID: 1543
		// (get) Token: 0x0600235E RID: 9054 RVA: 0x0000BF61 File Offset: 0x0000A161
		// (set) Token: 0x0600235F RID: 9055 RVA: 0x0000BF69 File Offset: 0x0000A169
		public int ThirdRankCoinRewardAmount { get; set; }
	}
}
