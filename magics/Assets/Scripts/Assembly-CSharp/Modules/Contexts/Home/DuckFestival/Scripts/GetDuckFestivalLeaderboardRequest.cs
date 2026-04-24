using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.DuckFestival.Scripts
{
	// Token: 0x02000A1C RID: 2588
	public class GetDuckFestivalLeaderboardRequest
	{
		// Token: 0x17001081 RID: 4225
		// (get) Token: 0x0600577B RID: 22395 RVA: 0x0001CA58 File Offset: 0x0001AC58
		// (set) Token: 0x0600577C RID: 22396 RVA: 0x0001CA60 File Offset: 0x0001AC60
		[JsonProperty("tournament_id")]
		public string TournamentID { get; set; }

		// Token: 0x17001082 RID: 4226
		// (get) Token: 0x0600577D RID: 22397 RVA: 0x0001CA69 File Offset: 0x0001AC69
		// (set) Token: 0x0600577E RID: 22398 RVA: 0x0001CA71 File Offset: 0x0001AC71
		[JsonProperty("tournament_type")]
		public int TournamentType { get; set; }

		// Token: 0x17001083 RID: 4227
		// (get) Token: 0x0600577F RID: 22399 RVA: 0x0001CA7A File Offset: 0x0001AC7A
		// (set) Token: 0x06005780 RID: 22400 RVA: 0x0001CA82 File Offset: 0x0001AC82
		[JsonProperty("score")]
		public int Score { get; set; }
	}
}
