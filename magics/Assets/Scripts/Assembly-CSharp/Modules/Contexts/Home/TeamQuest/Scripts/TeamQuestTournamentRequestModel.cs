using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.TeamQuest.Scripts
{
	// Token: 0x020005AF RID: 1455
	public class TeamQuestTournamentRequestModel
	{
		// Token: 0x0400181D RID: 6173
		[JsonProperty("score")]
		public int Progress;

		// Token: 0x0400181E RID: 6174
		[JsonProperty("tournamentType")]
		public int TournamentType;

		// Token: 0x0400181F RID: 6175
		[JsonProperty("teamID")]
		public string TeamId;
	}
}
