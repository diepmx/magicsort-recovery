using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.TeamArena
{
	// Token: 0x020005E0 RID: 1504
	public class TeamArenaEventResponse
	{
		// Token: 0x0400194C RID: 6476
		[JsonProperty("eventStatusResponse")]
		public TeamArenaEventStatusData Status;

		// Token: 0x0400194D RID: 6477
		[JsonProperty("eventLeaderboardResponse")]
		public TeamArenaTournamentData TournamentData;

		// Token: 0x0400194E RID: 6478
		[JsonProperty("custom_error")]
		public int ErrorCode;

		// Token: 0x0400194F RID: 6479
		[JsonProperty("message")]
		public string ErrorMessage;
	}
}
