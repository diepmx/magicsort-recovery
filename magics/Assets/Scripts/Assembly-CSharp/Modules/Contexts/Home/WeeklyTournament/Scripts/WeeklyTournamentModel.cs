using System;

namespace Modules.Contexts.Home.WeeklyTournament.Scripts
{
	// Token: 0x020004CD RID: 1229
	public class WeeklyTournamentModel
	{
		// Token: 0x1700060D RID: 1549
		// (get) Token: 0x0600236C RID: 9068 RVA: 0x0000BFD7 File Offset: 0x0000A1D7
		// (set) Token: 0x0600236D RID: 9069 RVA: 0x0000BFDF File Offset: 0x0000A1DF
		public int WinCount { get; set; }

		// Token: 0x1700060E RID: 1550
		// (get) Token: 0x0600236E RID: 9070 RVA: 0x0000BFE8 File Offset: 0x0000A1E8
		// (set) Token: 0x0600236F RID: 9071 RVA: 0x0000BFF0 File Offset: 0x0000A1F0
		public int Score { get; set; }

		// Token: 0x1700060F RID: 1551
		// (get) Token: 0x06002370 RID: 9072 RVA: 0x0000BFF9 File Offset: 0x0000A1F9
		// (set) Token: 0x06002371 RID: 9073 RVA: 0x0000C001 File Offset: 0x0000A201
		public int LastSeenRank { get; set; }

		// Token: 0x17000610 RID: 1552
		// (get) Token: 0x06002372 RID: 9074 RVA: 0x0000C00A File Offset: 0x0000A20A
		// (set) Token: 0x06002373 RID: 9075 RVA: 0x0000C012 File Offset: 0x0000A212
		public int LastFetchedRank { get; set; }

		// Token: 0x17000611 RID: 1553
		// (get) Token: 0x06002374 RID: 9076 RVA: 0x0000C01B File Offset: 0x0000A21B
		// (set) Token: 0x06002375 RID: 9077 RVA: 0x0000C023 File Offset: 0x0000A223
		public bool WeeklyIntroduced { get; set; }

		// Token: 0x17000612 RID: 1554
		// (get) Token: 0x06002376 RID: 9078 RVA: 0x0000C02C File Offset: 0x0000A22C
		// (set) Token: 0x06002377 RID: 9079 RVA: 0x0000C034 File Offset: 0x0000A234
		public bool IsResultIntroduced { get; set; }

		// Token: 0x17000613 RID: 1555
		// (get) Token: 0x06002378 RID: 9080 RVA: 0x0000C03D File Offset: 0x0000A23D
		// (set) Token: 0x06002379 RID: 9081 RVA: 0x0000C045 File Offset: 0x0000A245
		public WeeklyGetLeaderboardResponse CachedLeaderboardResponse { get; set; }
	}
}
