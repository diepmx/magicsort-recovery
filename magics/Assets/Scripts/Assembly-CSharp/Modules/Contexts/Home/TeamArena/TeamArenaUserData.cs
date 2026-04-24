using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.TeamArena
{
	// Token: 0x020005E4 RID: 1508
	public class TeamArenaUserData
	{
		// Token: 0x04001965 RID: 6501
		[JsonProperty("userPublicId")]
		public string PublicId;

		// Token: 0x04001966 RID: 6502
		[JsonProperty("userName")]
		public string Name;

		// Token: 0x04001967 RID: 6503
		[JsonProperty("score")]
		public int Score;

		// Token: 0x04001968 RID: 6504
		[JsonProperty("fbImageUrl")]
		public string AvatarUrl;

		// Token: 0x04001969 RID: 6505
		[JsonProperty("imageID")]
		public string AvatarId;

		// Token: 0x0400196A RID: 6506
		[JsonProperty("tokenID")]
		public string TokenId;

		// Token: 0x0400196B RID: 6507
		[JsonProperty("frameID")]
		public string FrameId;

		// Token: 0x0400196C RID: 6508
		[JsonProperty("nameStyle")]
		public string NameStyleId;

		// Token: 0x0400196D RID: 6509
		[JsonProperty("isMe")]
		public bool IsMe;
	}
}
