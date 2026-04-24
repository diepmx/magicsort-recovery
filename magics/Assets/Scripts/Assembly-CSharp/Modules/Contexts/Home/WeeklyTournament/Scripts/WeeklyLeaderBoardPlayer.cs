using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.WeeklyTournament.Scripts
{
	// Token: 0x020004D3 RID: 1235
	public class WeeklyLeaderBoardPlayer
	{
		// Token: 0x04001304 RID: 4868
		[JsonProperty("Nickname")]
		public string NickName;

		// Token: 0x04001305 RID: 4869
		[JsonProperty("Score")]
		public int Score;

		// Token: 0x04001306 RID: 4870
		[JsonProperty("PublicID")]
		public string PublicId;

		// Token: 0x04001307 RID: 4871
		[JsonProperty("Rank")]
		public int Rank;

		// Token: 0x04001308 RID: 4872
		[JsonProperty("IsMe")]
		public bool IsMe;

		// Token: 0x04001309 RID: 4873
		[JsonProperty("IsBot")]
		public bool IsBot;

		// Token: 0x0400130A RID: 4874
		[JsonProperty("ImageUrl")]
		public string ImageUrl;

		// Token: 0x0400130B RID: 4875
		[JsonProperty("ImageID")]
		public string ImageID;

		// Token: 0x0400130C RID: 4876
		[JsonProperty("TokenID")]
		public string TokenID;

		// Token: 0x0400130D RID: 4877
		[JsonProperty("FrameID")]
		public string FrameID;

		// Token: 0x0400130E RID: 4878
		[JsonProperty("NameStyle")]
		public string NameStyle;

		// Token: 0x0400130F RID: 4879
		[JsonProperty("TeamName")]
		public string TeamName;
	}
}
