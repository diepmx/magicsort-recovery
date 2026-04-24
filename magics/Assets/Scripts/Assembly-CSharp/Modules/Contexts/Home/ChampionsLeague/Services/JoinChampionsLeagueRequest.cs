using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.ChampionsLeague.Services
{
	// Token: 0x02000AE5 RID: 2789
	public class JoinChampionsLeagueRequest
	{
		// Token: 0x170011B6 RID: 4534
		// (get) Token: 0x06005E92 RID: 24210 RVA: 0x0001EC8C File Offset: 0x0001CE8C
		// (set) Token: 0x06005E93 RID: 24211 RVA: 0x0001EC94 File Offset: 0x0001CE94
		[JsonProperty("tournament_type")]
		public long TournamentType { get; set; }
	}
}
