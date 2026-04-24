using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts
{
	// Token: 0x02000880 RID: 2176
	public class MagicStreakTournamentLeaderBoardPlayer
	{
		// Token: 0x04002832 RID: 10290
		[JsonProperty("Nickname")]
		public string NickName;

		// Token: 0x04002833 RID: 10291
		[JsonProperty("Score")]
		public int Score;

		// Token: 0x04002834 RID: 10292
		[JsonProperty("PublicID")]
		public string PublicId;

		// Token: 0x04002835 RID: 10293
		[JsonProperty("Rank")]
		public int Rank;

		// Token: 0x04002836 RID: 10294
		[JsonProperty("IsMe")]
		public bool IsMe;

		// Token: 0x04002837 RID: 10295
		[JsonProperty("IsBot")]
		public bool IsBot;

		// Token: 0x04002838 RID: 10296
		[JsonProperty("ImageUrl")]
		public string ImageUrl;

		// Token: 0x04002839 RID: 10297
		[JsonProperty("ImageID")]
		public string ImageID;
	}
}
