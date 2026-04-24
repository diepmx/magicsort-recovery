using System;
using System.Collections.Generic;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts
{
	// Token: 0x02000879 RID: 2169
	[Serializable]
	public class MagicStreakTournamentModel
	{
		// Token: 0x17000CD8 RID: 3288
		// (get) Token: 0x060045ED RID: 17901 RVA: 0x00016EB0 File Offset: 0x000150B0
		// (set) Token: 0x060045EE RID: 17902 RVA: 0x00016EB8 File Offset: 0x000150B8
		public string TournamentId { get; set; }

		// Token: 0x17000CD9 RID: 3289
		// (get) Token: 0x060045EF RID: 17903 RVA: 0x00016EC1 File Offset: 0x000150C1
		// (set) Token: 0x060045F0 RID: 17904 RVA: 0x00016EC9 File Offset: 0x000150C9
		public long FinishTime { get; set; }

		// Token: 0x17000CDA RID: 3290
		// (get) Token: 0x060045F1 RID: 17905 RVA: 0x00016ED2 File Offset: 0x000150D2
		// (set) Token: 0x060045F2 RID: 17906 RVA: 0x00016EDA File Offset: 0x000150DA
		public long StartTime { get; set; }

		// Token: 0x17000CDB RID: 3291
		// (get) Token: 0x060045F3 RID: 17907 RVA: 0x00016EE3 File Offset: 0x000150E3
		// (set) Token: 0x060045F4 RID: 17908 RVA: 0x00016EEB File Offset: 0x000150EB
		public bool IsFinished { get; set; }

		// Token: 0x17000CDC RID: 3292
		// (get) Token: 0x060045F5 RID: 17909 RVA: 0x00016EF4 File Offset: 0x000150F4
		// (set) Token: 0x060045F6 RID: 17910 RVA: 0x00016EFC File Offset: 0x000150FC
		public int TournamentScore { get; set; }

		// Token: 0x17000CDD RID: 3293
		// (get) Token: 0x060045F7 RID: 17911 RVA: 0x00016F05 File Offset: 0x00015105
		// (set) Token: 0x060045F8 RID: 17912 RVA: 0x00016F0D File Offset: 0x0001510D
		public List<MagicStreakTournamentLeaderBoardPlayer> Players { get; set; }
	}
}
