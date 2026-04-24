using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.TeamArena
{
	// Token: 0x020005E2 RID: 1506
	public class TeamArenaTournamentData
	{
		// Token: 0x04001957 RID: 6487
		[JsonProperty("isClaimed")]
		public bool IsClaimed;

		// Token: 0x04001958 RID: 6488
		[JsonProperty("totalScore")]
		public int TotalScore;

		// Token: 0x04001959 RID: 6489
		[JsonProperty("canContribute")]
		public bool CanContribute;

		// Token: 0x0400195A RID: 6490
		[JsonProperty("teamRank")]
		public int TeamRank;

		// Token: 0x0400195B RID: 6491
		[JsonProperty("previousElo")]
		public long PreviousElo;

		// Token: 0x0400195C RID: 6492
		[JsonProperty("elo")]
		public long CurrentElo;

		// Token: 0x0400195D RID: 6493
		[JsonProperty("teamCompetitionLeaderboard")]
		public List<TeamArenaTeamData> TeamLeaderboard;

		// Token: 0x0400195E RID: 6494
		[JsonProperty("teamCompetitionUserLeaderboard")]
		public List<TeamArenaUserData> UserLeaderboard;
	}
}
