using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts
{
	// Token: 0x0200087E RID: 2174
	public class MagicStreakTournamentRequestModel
	{
		// Token: 0x04002826 RID: 10278
		[JsonProperty("progress")]
		public int Progress;

		// Token: 0x04002827 RID: 10279
		[JsonProperty("tournament_id")]
		public string TournamentId;

		// Token: 0x04002828 RID: 10280
		[JsonProperty("tournament_type")]
		public int TournamentType;

		// Token: 0x04002829 RID: 10281
		[JsonProperty("hat_count")]
		public int Score;
	}
}
