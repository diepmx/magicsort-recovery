using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.ChampionsLeague.Services
{
	// Token: 0x02000AE6 RID: 2790
	public class GetChampionsLeaguePreJoinScoreRequest
	{
		// Token: 0x170011B7 RID: 4535
		// (get) Token: 0x06005E95 RID: 24213 RVA: 0x0001ECA5 File Offset: 0x0001CEA5
		// (set) Token: 0x06005E96 RID: 24214 RVA: 0x0001ECAD File Offset: 0x0001CEAD
		[JsonProperty("tournament_id")]
		public string TournamentID { get; set; }

		// Token: 0x170011B8 RID: 4536
		// (get) Token: 0x06005E97 RID: 24215 RVA: 0x0001ECB6 File Offset: 0x0001CEB6
		// (set) Token: 0x06005E98 RID: 24216 RVA: 0x0001ECBE File Offset: 0x0001CEBE
		[JsonProperty("score")]
		public long Score { get; set; }
	}
}
