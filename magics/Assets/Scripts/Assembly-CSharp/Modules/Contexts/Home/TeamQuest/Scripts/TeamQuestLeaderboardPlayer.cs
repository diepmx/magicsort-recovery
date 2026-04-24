using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.TeamQuest.Scripts
{
	// Token: 0x020005AD RID: 1453
	public class TeamQuestLeaderboardPlayer
	{
		// Token: 0x04001810 RID: 6160
		[JsonProperty("userPublicID")]
		public string UserPublicID;

		// Token: 0x04001811 RID: 6161
		[JsonProperty("userName")]
		public string UserName;

		// Token: 0x04001812 RID: 6162
		[JsonProperty("score")]
		public int Score;

		// Token: 0x04001813 RID: 6163
		[JsonProperty("fbImageURL")]
		public string FBImageURL;

		// Token: 0x04001814 RID: 6164
		[JsonProperty("imageID")]
		public string ImageID;

		// Token: 0x04001815 RID: 6165
		[JsonProperty("tokenID")]
		public string TokenID;

		// Token: 0x04001816 RID: 6166
		[JsonProperty("nameStyle")]
		public string NameStyleId;

		// Token: 0x04001817 RID: 6167
		[JsonProperty("frameID")]
		public string FrameId;

		// Token: 0x04001818 RID: 6168
		[JsonProperty("isMe")]
		public bool IsMe;
	}
}
