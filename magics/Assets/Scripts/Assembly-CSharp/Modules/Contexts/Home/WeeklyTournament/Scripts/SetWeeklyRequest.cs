using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.WeeklyTournament.Scripts
{
	// Token: 0x020004D4 RID: 1236
	public class SetWeeklyRequest
	{
		// Token: 0x17000618 RID: 1560
		// (get) Token: 0x060023A7 RID: 9127 RVA: 0x0000C109 File Offset: 0x0000A309
		// (set) Token: 0x060023A8 RID: 9128 RVA: 0x0000C111 File Offset: 0x0000A311
		[JsonProperty("points")]
		public int Points { get; set; }

		// Token: 0x17000619 RID: 1561
		// (get) Token: 0x060023A9 RID: 9129 RVA: 0x0000C11A File Offset: 0x0000A31A
		// (set) Token: 0x060023AA RID: 9130 RVA: 0x0000C122 File Offset: 0x0000A322
		[JsonProperty("tournament_id")]
		public string TournamentId { get; set; }

		// Token: 0x04001311 RID: 4881
		[JsonProperty("progress")]
		public int Progress;
	}
}
