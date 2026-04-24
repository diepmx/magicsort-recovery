using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.JetpackRaceWithStage.Scripts
{
	// Token: 0x02000981 RID: 2433
	public class JetpackRaceWithStageClaimRequestModel
	{
		// Token: 0x17000F24 RID: 3876
		// (get) Token: 0x06005155 RID: 20821 RVA: 0x0001A8D6 File Offset: 0x00018AD6
		// (set) Token: 0x06005156 RID: 20822 RVA: 0x0001A8DE File Offset: 0x00018ADE
		[JsonProperty("leaderboard_id")]
		public string LeaderboardId { get; set; }

		// Token: 0x17000F25 RID: 3877
		// (get) Token: 0x06005157 RID: 20823 RVA: 0x0001A8E7 File Offset: 0x00018AE7
		// (set) Token: 0x06005158 RID: 20824 RVA: 0x0001A8EF File Offset: 0x00018AEF
		[JsonProperty("tournament_type")]
		public int TournamentType { get; set; }

		// Token: 0x17000F26 RID: 3878
		// (get) Token: 0x06005159 RID: 20825 RVA: 0x0001A8F8 File Offset: 0x00018AF8
		// (set) Token: 0x0600515A RID: 20826 RVA: 0x0001A900 File Offset: 0x00018B00
		[JsonProperty("score")]
		public int Score { get; set; }
	}
}
