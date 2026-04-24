using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.TeamQuest.Scripts
{
	// Token: 0x020005AB RID: 1451
	public class TeamQuestLeaderboardModel
	{
		// Token: 0x04001803 RID: 6147
		[JsonProperty("isClaimed")]
		public bool IsClaimed;

		// Token: 0x04001804 RID: 6148
		[JsonProperty("totalScore")]
		public int TotalScore;

		// Token: 0x04001805 RID: 6149
		[JsonProperty("elo")]
		public int Elo;

		// Token: 0x04001806 RID: 6150
		[JsonProperty("scoreAtUserJoin")]
		public int ScoreAtUserJoin;

		// Token: 0x04001807 RID: 6151
		[JsonProperty("teamAdventureLeaderboard")]
		public List<TeamQuestLeaderboardPlayer> TeamQuestLeaderboard;

		// Token: 0x04001808 RID: 6152
		[JsonProperty("teamAdventureSteps")]
		public List<TeamQuestStep> TeamQuestSteps;
	}
}
