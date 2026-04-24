using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.WeeklyTournament.Scripts
{
	// Token: 0x020004D2 RID: 1234
	public class WeeklyGetLeaderboardResponse
	{
		// Token: 0x040012FE RID: 4862
		[JsonProperty("tournamentID")]
		public string TournamentId;

		// Token: 0x040012FF RID: 4863
		[JsonProperty("Players")]
		public List<WeeklyLeaderBoardPlayer> Players;

		// Token: 0x04001300 RID: 4864
		[JsonProperty("startTime")]
		public long StartTime;

		// Token: 0x04001301 RID: 4865
		[JsonProperty("finishTime")]
		public long FinishTime;

		// Token: 0x04001302 RID: 4866
		[JsonProperty("isClaimed")]
		public bool IsClaimed;

		// Token: 0x04001303 RID: 4867
		[JsonProperty("isFinished")]
		public bool IsFinished;
	}
}
