using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.TeamArena
{
	// Token: 0x020005E1 RID: 1505
	public class TeamArenaEventStatusData
	{
		// Token: 0x04001950 RID: 6480
		[JsonProperty("tournamentID")]
		public string TournamentId;

		// Token: 0x04001951 RID: 6481
		[JsonProperty("teamID")]
		public string TeamId;

		// Token: 0x04001952 RID: 6482
		[JsonProperty("startTime")]
		public long StartTime;

		// Token: 0x04001953 RID: 6483
		[JsonProperty("finishTime")]
		public long EndTime;

		// Token: 0x04001954 RID: 6484
		[JsonProperty("isFinished")]
		public bool IsFinished;

		// Token: 0x04001955 RID: 6485
		[JsonProperty("isJoined")]
		public bool IsJoined;

		// Token: 0x04001956 RID: 6486
		[JsonProperty("isJoinWindowEnded")]
		public bool IsJoinWindowEnded;
	}
}
