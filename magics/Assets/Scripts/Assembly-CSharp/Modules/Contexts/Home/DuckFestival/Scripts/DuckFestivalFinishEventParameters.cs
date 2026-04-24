using System;

namespace Modules.Contexts.Home.DuckFestival.Scripts
{
	// Token: 0x02000A18 RID: 2584
	public struct DuckFestivalFinishEventParameters
	{
		// Token: 0x040031F6 RID: 12790
		public int TournamentStartTime;

		// Token: 0x040031F7 RID: 12791
		public int RemainingDuration;

		// Token: 0x040031F8 RID: 12792
		public int TotalUserCount;

		// Token: 0x040031F9 RID: 12793
		public int RealUserCount;

		// Token: 0x040031FA RID: 12794
		public int BotUserCount;

		// Token: 0x040031FB RID: 12795
		public int Rank;

		// Token: 0x040031FC RID: 12796
		public int DuckScore;

		// Token: 0x040031FD RID: 12797
		public int StageCompleted;

		// Token: 0x040031FE RID: 12798
		public long AvgProgress;

		// Token: 0x040031FF RID: 12799
		public int Elo;

		// Token: 0x04003200 RID: 12800
		public string Rewards;

		// Token: 0x04003201 RID: 12801
		public string LeaderboardId;

		// Token: 0x04003202 RID: 12802
		public int PreviousRank;

		// Token: 0x04003203 RID: 12803
		public int PreviousElo;
	}
}
