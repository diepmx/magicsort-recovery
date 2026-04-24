using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.TeamArena
{
	// Token: 0x020005E5 RID: 1509
	public class TeamArenaRequestModel
	{
		// Token: 0x06002DAE RID: 11694 RVA: 0x0000F373 File Offset: 0x0000D573
		public override string ToString()
		{
			return null;
		}

		// Token: 0x0400196E RID: 6510
		[JsonProperty("tournamentID")]
		public string TournamentId;

		// Token: 0x0400196F RID: 6511
		[JsonProperty("tournamentType")]
		public int TournamentType;

		// Token: 0x04001970 RID: 6512
		[JsonProperty("teamID")]
		public string TeamId;

		// Token: 0x04001971 RID: 6513
		[JsonProperty("score")]
		public int Score;
	}
}
