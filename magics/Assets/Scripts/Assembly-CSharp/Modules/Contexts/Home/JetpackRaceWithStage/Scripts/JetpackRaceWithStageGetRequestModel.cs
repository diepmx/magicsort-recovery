using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.JetpackRaceWithStage.Scripts
{
	// Token: 0x02000980 RID: 2432
	public class JetpackRaceWithStageGetRequestModel
	{
		// Token: 0x17000F21 RID: 3873
		// (get) Token: 0x0600514E RID: 20814 RVA: 0x0001A89B File Offset: 0x00018A9B
		// (set) Token: 0x0600514F RID: 20815 RVA: 0x0001A8A3 File Offset: 0x00018AA3
		[JsonProperty("leaderboard_id")]
		public string LeaderboardId { get; set; }

		// Token: 0x17000F22 RID: 3874
		// (get) Token: 0x06005150 RID: 20816 RVA: 0x0001A8AC File Offset: 0x00018AAC
		// (set) Token: 0x06005151 RID: 20817 RVA: 0x0001A8B4 File Offset: 0x00018AB4
		[JsonProperty("tournament_type")]
		public int TournamentType { get; set; }

		// Token: 0x17000F23 RID: 3875
		// (get) Token: 0x06005152 RID: 20818 RVA: 0x0001A8BD File Offset: 0x00018ABD
		// (set) Token: 0x06005153 RID: 20819 RVA: 0x0001A8C5 File Offset: 0x00018AC5
		[JsonProperty("score")]
		public int Score { get; set; }
	}
}
