using System;
using System.Collections.Generic;

namespace Modules.Contexts.Home.ChampionsLeague.Services
{
	// Token: 0x02000AE3 RID: 2787
	public class GetChampionsLeagueLeaderboardResponse
	{
		// Token: 0x170011A5 RID: 4517
		// (get) Token: 0x06005E6E RID: 24174 RVA: 0x0001EB5B File Offset: 0x0001CD5B
		// (set) Token: 0x06005E6F RID: 24175 RVA: 0x0001EB63 File Offset: 0x0001CD63
		public string TournamentID { get; set; }

		// Token: 0x170011A6 RID: 4518
		// (get) Token: 0x06005E70 RID: 24176 RVA: 0x0001EB6C File Offset: 0x0001CD6C
		// (set) Token: 0x06005E71 RID: 24177 RVA: 0x0001EB74 File Offset: 0x0001CD74
		public List<ChampionsLeagueLeaderboardPlayer> Players { get; set; }

		// Token: 0x170011A7 RID: 4519
		// (get) Token: 0x06005E72 RID: 24178 RVA: 0x0001EB7D File Offset: 0x0001CD7D
		// (set) Token: 0x06005E73 RID: 24179 RVA: 0x0001EB85 File Offset: 0x0001CD85
		public long StartTime { get; set; }

		// Token: 0x170011A8 RID: 4520
		// (get) Token: 0x06005E74 RID: 24180 RVA: 0x0001EB8E File Offset: 0x0001CD8E
		// (set) Token: 0x06005E75 RID: 24181 RVA: 0x0001EB96 File Offset: 0x0001CD96
		public long FinishTime { get; set; }

		// Token: 0x170011A9 RID: 4521
		// (get) Token: 0x06005E76 RID: 24182 RVA: 0x0001EB9F File Offset: 0x0001CD9F
		// (set) Token: 0x06005E77 RID: 24183 RVA: 0x0001EBA7 File Offset: 0x0001CDA7
		public long JoinWindowEndEpoch { get; set; }

		// Token: 0x170011AA RID: 4522
		// (get) Token: 0x06005E78 RID: 24184 RVA: 0x0001EBB0 File Offset: 0x0001CDB0
		// (set) Token: 0x06005E79 RID: 24185 RVA: 0x0001EBB8 File Offset: 0x0001CDB8
		public Status State { get; set; }

		// Token: 0x170011AB RID: 4523
		// (get) Token: 0x06005E7A RID: 24186 RVA: 0x0001EBC1 File Offset: 0x0001CDC1
		// (set) Token: 0x06005E7B RID: 24187 RVA: 0x0001EBC9 File Offset: 0x0001CDC9
		public int Elo { get; set; }

		// Token: 0x170011AC RID: 4524
		// (get) Token: 0x06005E7C RID: 24188 RVA: 0x0001EBD2 File Offset: 0x0001CDD2
		// (set) Token: 0x06005E7D RID: 24189 RVA: 0x0001EBDA File Offset: 0x0001CDDA
		public int Capacity { get; set; }

		// Token: 0x170011AD RID: 4525
		// (get) Token: 0x06005E7E RID: 24190 RVA: 0x0001EBE3 File Offset: 0x0001CDE3
		// (set) Token: 0x06005E7F RID: 24191 RVA: 0x0001EBEB File Offset: 0x0001CDEB
		public Dictionary<int, int> EloPromotedUserCountMap { get; set; }

		// Token: 0x170011AE RID: 4526
		// (get) Token: 0x06005E80 RID: 24192 RVA: 0x0001EBF4 File Offset: 0x0001CDF4
		// (set) Token: 0x06005E81 RID: 24193 RVA: 0x0001EBFC File Offset: 0x0001CDFC
		public Dictionary<int, int> EloDemotedUserCountMap { get; set; }
	}
}
