using System;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts
{
	// Token: 0x02000878 RID: 2168
	[Serializable]
	public class MagicStreakModel
	{
		// Token: 0x17000CD1 RID: 3281
		// (get) Token: 0x060045DE RID: 17886 RVA: 0x00016E31 File Offset: 0x00015031
		// (set) Token: 0x060045DF RID: 17887 RVA: 0x00016E39 File Offset: 0x00015039
		public MagicStreakTournamentModel MagicStreakTournamentCache { get; set; }

		// Token: 0x17000CD2 RID: 3282
		// (get) Token: 0x060045E0 RID: 17888 RVA: 0x00016E42 File Offset: 0x00015042
		// (set) Token: 0x060045E1 RID: 17889 RVA: 0x00016E4A File Offset: 0x0001504A
		public bool IsClaimedLocally { get; set; }

		// Token: 0x17000CD3 RID: 3283
		// (get) Token: 0x060045E2 RID: 17890 RVA: 0x00016E53 File Offset: 0x00015053
		// (set) Token: 0x060045E3 RID: 17891 RVA: 0x00016E5B File Offset: 0x0001505B
		public bool IsIntroduced { get; set; }

		// Token: 0x17000CD4 RID: 3284
		// (get) Token: 0x060045E4 RID: 17892 RVA: 0x00016E64 File Offset: 0x00015064
		// (set) Token: 0x060045E5 RID: 17893 RVA: 0x00016E6C File Offset: 0x0001506C
		public int ProgressbarRewardScore { get; set; }

		// Token: 0x17000CD5 RID: 3285
		// (get) Token: 0x060045E6 RID: 17894 RVA: 0x00016E75 File Offset: 0x00015075
		// (set) Token: 0x060045E7 RID: 17895 RVA: 0x00016E7D File Offset: 0x0001507D
		public int ProgressbarRewardIndex { get; set; }

		// Token: 0x17000CD6 RID: 3286
		// (get) Token: 0x060045E8 RID: 17896 RVA: 0x00016E86 File Offset: 0x00015086
		// (set) Token: 0x060045E9 RID: 17897 RVA: 0x00016E8E File Offset: 0x0001508E
		public int MultiplierIndex { get; set; }

		// Token: 0x17000CD7 RID: 3287
		// (get) Token: 0x060045EA RID: 17898 RVA: 0x00016E97 File Offset: 0x00015097
		// (set) Token: 0x060045EB RID: 17899 RVA: 0x00016E9F File Offset: 0x0001509F
		public int TournamentWinCount { get; set; }
	}
}
