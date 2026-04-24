using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts
{
	// Token: 0x0200087F RID: 2175
	public class MagicStreakTournamentResponse
	{
		// Token: 0x0400282A RID: 10282
		[JsonProperty("TournamentId")]
		public string TournamentId;

		// Token: 0x0400282B RID: 10283
		[JsonProperty("TournamentType")]
		public int TournamentType;

		// Token: 0x0400282C RID: 10284
		[JsonProperty("Players")]
		public List<MagicStreakTournamentLeaderBoardPlayer> Players;

		// Token: 0x0400282D RID: 10285
		[JsonProperty("startTime")]
		public long StartTime;

		// Token: 0x0400282E RID: 10286
		[JsonProperty("finishTime")]
		public long FinishTime;

		// Token: 0x0400282F RID: 10287
		[JsonProperty("isClaimed")]
		public bool IsClaimed;

		// Token: 0x04002830 RID: 10288
		[JsonProperty("isFinished")]
		public bool IsFinished;

		// Token: 0x04002831 RID: 10289
		[JsonProperty("userScore")]
		public int Score;
	}
}
