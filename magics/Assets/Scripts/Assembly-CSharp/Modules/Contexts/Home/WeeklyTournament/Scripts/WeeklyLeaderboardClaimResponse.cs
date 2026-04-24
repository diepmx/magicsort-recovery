using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.WeeklyTournament.Scripts
{
	// Token: 0x020004D7 RID: 1239
	public class WeeklyLeaderboardClaimResponse
	{
		// Token: 0x04001315 RID: 4885
		[JsonProperty("tournamentID")]
		public string TournamentId;

		// Token: 0x04001316 RID: 4886
		[JsonProperty("Players")]
		public List<WeeklyLeaderBoardPlayer> Players;

		// Token: 0x04001317 RID: 4887
		[JsonProperty("startTime")]
		public long StartTime;

		// Token: 0x04001318 RID: 4888
		[JsonProperty("finishTime")]
		public long FinishTime;

		// Token: 0x04001319 RID: 4889
		[JsonProperty("isClaimed")]
		public bool IsClaimed;

		// Token: 0x0400131A RID: 4890
		[JsonProperty("isFinished")]
		public bool IsFinished;
	}
}
