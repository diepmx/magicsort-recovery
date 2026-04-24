using System;

namespace Modules.Contexts.Home.ChampionsLeague.Services
{
	// Token: 0x02000AE4 RID: 2788
	public class GetPreJoinLeagueLeaderboardResponse
	{
		// Token: 0x170011AF RID: 4527
		// (get) Token: 0x06005E83 RID: 24195 RVA: 0x0001EC0D File Offset: 0x0001CE0D
		// (set) Token: 0x06005E84 RID: 24196 RVA: 0x0001EC15 File Offset: 0x0001CE15
		public string TournamentID { get; set; }

		// Token: 0x170011B0 RID: 4528
		// (get) Token: 0x06005E85 RID: 24197 RVA: 0x0001EC1E File Offset: 0x0001CE1E
		// (set) Token: 0x06005E86 RID: 24198 RVA: 0x0001EC26 File Offset: 0x0001CE26
		public long StartTime { get; set; }

		// Token: 0x170011B1 RID: 4529
		// (get) Token: 0x06005E87 RID: 24199 RVA: 0x0001EC2F File Offset: 0x0001CE2F
		// (set) Token: 0x06005E88 RID: 24200 RVA: 0x0001EC37 File Offset: 0x0001CE37
		public long FinishTime { get; set; }

		// Token: 0x170011B2 RID: 4530
		// (get) Token: 0x06005E89 RID: 24201 RVA: 0x0001EC40 File Offset: 0x0001CE40
		// (set) Token: 0x06005E8A RID: 24202 RVA: 0x0001EC48 File Offset: 0x0001CE48
		public long JoinWindowEndEpoch { get; set; }

		// Token: 0x170011B3 RID: 4531
		// (get) Token: 0x06005E8B RID: 24203 RVA: 0x0001EC51 File Offset: 0x0001CE51
		// (set) Token: 0x06005E8C RID: 24204 RVA: 0x0001EC59 File Offset: 0x0001CE59
		public long PreJoinScore { get; set; }

		// Token: 0x170011B4 RID: 4532
		// (get) Token: 0x06005E8D RID: 24205 RVA: 0x0001EC62 File Offset: 0x0001CE62
		// (set) Token: 0x06005E8E RID: 24206 RVA: 0x0001EC6A File Offset: 0x0001CE6A
		public Status State { get; set; }

		// Token: 0x170011B5 RID: 4533
		// (get) Token: 0x06005E8F RID: 24207 RVA: 0x0001EC73 File Offset: 0x0001CE73
		// (set) Token: 0x06005E90 RID: 24208 RVA: 0x0001EC7B File Offset: 0x0001CE7B
		public int Elo { get; set; }
	}
}
