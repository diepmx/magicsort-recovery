using System;
using System.Collections.Generic;

namespace Modules.Contexts.Home.ChampionsLeague.Services
{
	// Token: 0x02000ADE RID: 2782
	public class ChampionsLeagueSyncModel
	{
		// Token: 0x17001188 RID: 4488
		// (get) Token: 0x06005DF1 RID: 24049 RVA: 0x0001E8B8 File Offset: 0x0001CAB8
		// (set) Token: 0x06005DF2 RID: 24050 RVA: 0x0001E8C0 File Offset: 0x0001CAC0
		public string TournamentID { get; set; }

		// Token: 0x17001189 RID: 4489
		// (get) Token: 0x06005DF3 RID: 24051 RVA: 0x0001E8C9 File Offset: 0x0001CAC9
		// (set) Token: 0x06005DF4 RID: 24052 RVA: 0x0001E8D1 File Offset: 0x0001CAD1
		public long StartTime { get; set; }

		// Token: 0x1700118A RID: 4490
		// (get) Token: 0x06005DF5 RID: 24053 RVA: 0x0001E8DA File Offset: 0x0001CADA
		// (set) Token: 0x06005DF6 RID: 24054 RVA: 0x0001E8E2 File Offset: 0x0001CAE2
		public long FinishTime { get; set; }

		// Token: 0x1700118B RID: 4491
		// (get) Token: 0x06005DF7 RID: 24055 RVA: 0x0001E8EB File Offset: 0x0001CAEB
		// (set) Token: 0x06005DF8 RID: 24056 RVA: 0x0001E8F3 File Offset: 0x0001CAF3
		public long JoinWindowEpoch { get; set; }

		// Token: 0x1700118C RID: 4492
		// (get) Token: 0x06005DF9 RID: 24057 RVA: 0x0001E8FC File Offset: 0x0001CAFC
		// (set) Token: 0x06005DFA RID: 24058 RVA: 0x0001E904 File Offset: 0x0001CB04
		public Status State { get; set; }

		// Token: 0x1700118D RID: 4493
		// (get) Token: 0x06005DFB RID: 24059 RVA: 0x0001E90D File Offset: 0x0001CB0D
		// (set) Token: 0x06005DFC RID: 24060 RVA: 0x0001E915 File Offset: 0x0001CB15
		public int Elo { get; set; }

		// Token: 0x1700118E RID: 4494
		// (get) Token: 0x06005DFD RID: 24061 RVA: 0x0001E91E File Offset: 0x0001CB1E
		// (set) Token: 0x06005DFE RID: 24062 RVA: 0x0001E926 File Offset: 0x0001CB26
		public int PreJoinScore { get; set; }

		// Token: 0x1700118F RID: 4495
		// (get) Token: 0x06005DFF RID: 24063 RVA: 0x0001E92F File Offset: 0x0001CB2F
		// (set) Token: 0x06005E00 RID: 24064 RVA: 0x0001E937 File Offset: 0x0001CB37
		public Dictionary<int, int> EloPromotedUserCountMap { get; set; }

		// Token: 0x17001190 RID: 4496
		// (get) Token: 0x06005E01 RID: 24065 RVA: 0x0001E940 File Offset: 0x0001CB40
		// (set) Token: 0x06005E02 RID: 24066 RVA: 0x0001E948 File Offset: 0x0001CB48
		public Dictionary<int, int> EloDemotedUserCountMap { get; set; }

		// Token: 0x17001191 RID: 4497
		// (get) Token: 0x06005E03 RID: 24067 RVA: 0x0001E951 File Offset: 0x0001CB51
		// (set) Token: 0x06005E04 RID: 24068 RVA: 0x0001E959 File Offset: 0x0001CB59
		public int Capacity { get; set; }

		// Token: 0x17001192 RID: 4498
		// (get) Token: 0x06005E05 RID: 24069 RVA: 0x0001E962 File Offset: 0x0001CB62
		// (set) Token: 0x06005E06 RID: 24070 RVA: 0x0001E96A File Offset: 0x0001CB6A
		public bool IsTournamentRewardClaimed { get; set; }

		// Token: 0x17001193 RID: 4499
		// (get) Token: 0x06005E07 RID: 24071 RVA: 0x0001E973 File Offset: 0x0001CB73
		// (set) Token: 0x06005E08 RID: 24072 RVA: 0x0001E97B File Offset: 0x0001CB7B
		public bool IsPromotionAnimationShown { get; set; }

		// Token: 0x17001194 RID: 4500
		// (get) Token: 0x06005E09 RID: 24073 RVA: 0x0001E984 File Offset: 0x0001CB84
		// (set) Token: 0x06005E0A RID: 24074 RVA: 0x0001E98C File Offset: 0x0001CB8C
		public int LastElo { get; set; }

		// Token: 0x040036CF RID: 14031
		public ChampionsLeagueProfileData ChampionsLeagueProfileData;

		// Token: 0x040036D0 RID: 14032
		public int PreviousPromotionInfo;
	}
}
