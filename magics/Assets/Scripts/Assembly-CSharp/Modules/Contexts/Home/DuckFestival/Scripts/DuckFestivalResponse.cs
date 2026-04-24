using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.DuckFestival.Scripts
{
	// Token: 0x02000A17 RID: 2583
	public class DuckFestivalResponse
	{
		// Token: 0x040031E8 RID: 12776
		[JsonProperty("tournamentID")]
		public string TournamentID;

		// Token: 0x040031E9 RID: 12777
		[JsonProperty("leaderboardID")]
		public string LeaderboardID;

		// Token: 0x040031EA RID: 12778
		[JsonProperty("players")]
		public List<DuckFestivalLeaderboardPlayer> Players;

		// Token: 0x040031EB RID: 12779
		[JsonProperty("startTime")]
		public long StartTime;

		// Token: 0x040031EC RID: 12780
		[JsonProperty("finishTime")]
		public long FinishTime;

		// Token: 0x040031ED RID: 12781
		[JsonProperty("joinWindowEndEpoch")]
		public long JoinWindowEndEpoch;

		// Token: 0x040031EE RID: 12782
		[JsonProperty("capacity")]
		public int Capacity;

		// Token: 0x040031EF RID: 12783
		[JsonProperty("isClaimed")]
		public bool IsClaimed;

		// Token: 0x040031F0 RID: 12784
		[JsonProperty("isFinished")]
		public bool IsFinished;

		// Token: 0x040031F1 RID: 12785
		[JsonProperty("isJoinWindowEnded")]
		public bool IsJoinWindowEnded;

		// Token: 0x040031F2 RID: 12786
		[JsonProperty("preJoinScore")]
		public long PreJoinScore;

		// Token: 0x040031F3 RID: 12787
		[JsonProperty("avgProgress")]
		public long AvgProgress;

		// Token: 0x040031F4 RID: 12788
		[JsonProperty("elo")]
		public int Elo;

		// Token: 0x040031F5 RID: 12789
		[JsonProperty("previousElo")]
		public int PreviousElo;
	}
}
