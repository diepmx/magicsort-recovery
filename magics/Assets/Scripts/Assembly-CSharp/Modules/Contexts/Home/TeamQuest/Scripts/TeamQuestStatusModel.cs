using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.TeamQuest.Scripts
{
	// Token: 0x020005AC RID: 1452
	public class TeamQuestStatusModel
	{
		// Token: 0x04001809 RID: 6153
		[JsonProperty("tournamentID")]
		public string TournamentID;

		// Token: 0x0400180A RID: 6154
		[JsonProperty("teamID")]
		public string TeamID;

		// Token: 0x0400180B RID: 6155
		[JsonProperty("startTime")]
		public long StartTime;

		// Token: 0x0400180C RID: 6156
		[JsonProperty("finishTime")]
		public long FinishTime;

		// Token: 0x0400180D RID: 6157
		[JsonProperty("isFinished")]
		public bool IsFinished;

		// Token: 0x0400180E RID: 6158
		[JsonProperty("isJoined")]
		public bool IsJoined;

		// Token: 0x0400180F RID: 6159
		[JsonProperty("isJoinWindowEnded")]
		public bool IsJoinWindowEnded;
	}
}
