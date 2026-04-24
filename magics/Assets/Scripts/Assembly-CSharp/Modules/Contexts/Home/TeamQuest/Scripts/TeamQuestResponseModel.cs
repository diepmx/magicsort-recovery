using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.TeamQuest.Scripts
{
	// Token: 0x020005AA RID: 1450
	public class TeamQuestResponseModel
	{
		// Token: 0x040017FF RID: 6143
		[JsonProperty("eventStatusResponse")]
		public TeamQuestStatusModel TeamQuestStatus;

		// Token: 0x04001800 RID: 6144
		[JsonProperty("eventLeaderboardResponse")]
		public TeamQuestLeaderboardModel TeamQuestLeaderboard;

		// Token: 0x04001801 RID: 6145
		[JsonProperty("custom_error")]
		public int CustomError;

		// Token: 0x04001802 RID: 6146
		[JsonProperty("message")]
		public string Message;
	}
}
