using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.ChampionsLeague.Services
{
	// Token: 0x02000AE7 RID: 2791
	public class GetChampionsLeagueLeaderboardRequest
	{
		// Token: 0x170011B9 RID: 4537
		// (get) Token: 0x06005E9A RID: 24218 RVA: 0x0001ECCF File Offset: 0x0001CECF
		// (set) Token: 0x06005E9B RID: 24219 RVA: 0x0001ECD7 File Offset: 0x0001CED7
		[JsonProperty("tournament_id")]
		public string TournamentID { get; set; }

		// Token: 0x170011BA RID: 4538
		// (get) Token: 0x06005E9C RID: 24220 RVA: 0x0001ECE0 File Offset: 0x0001CEE0
		// (set) Token: 0x06005E9D RID: 24221 RVA: 0x0001ECE8 File Offset: 0x0001CEE8
		[JsonProperty("tournament_type")]
		public long TournamentType { get; set; }

		// Token: 0x170011BB RID: 4539
		// (get) Token: 0x06005E9E RID: 24222 RVA: 0x0001ECF1 File Offset: 0x0001CEF1
		// (set) Token: 0x06005E9F RID: 24223 RVA: 0x0001ECF9 File Offset: 0x0001CEF9
		[JsonProperty("score")]
		public long Score { get; set; }
	}
}
