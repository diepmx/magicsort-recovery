using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.TeamArena
{
	// Token: 0x020005E3 RID: 1507
	public class TeamArenaTeamData
	{
		// Token: 0x0400195F RID: 6495
		[JsonProperty("name")]
		public string Name;

		// Token: 0x04001960 RID: 6496
		[JsonProperty("teamID")]
		public string Id;

		// Token: 0x04001961 RID: 6497
		[JsonProperty("badge")]
		public int BadgeId;

		// Token: 0x04001962 RID: 6498
		[JsonProperty("memberCount")]
		public int MemberCount;

		// Token: 0x04001963 RID: 6499
		[JsonProperty("activityType")]
		public int ActivityType;

		// Token: 0x04001964 RID: 6500
		[JsonProperty("score")]
		public int Score;
	}
}
