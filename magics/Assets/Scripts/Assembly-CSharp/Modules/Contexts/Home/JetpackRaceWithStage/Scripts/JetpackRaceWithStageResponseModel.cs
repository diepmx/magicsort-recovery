using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.JetpackRaceWithStage.Scripts
{
	// Token: 0x0200097E RID: 2430
	public class JetpackRaceWithStageResponseModel
	{
		// Token: 0x17000F0D RID: 3853
		// (get) Token: 0x06005124 RID: 20772 RVA: 0x0001A737 File Offset: 0x00018937
		// (set) Token: 0x06005125 RID: 20773 RVA: 0x0001A73F File Offset: 0x0001893F
		[JsonProperty("tournamentID")]
		public string TournamentId { get; set; }

		// Token: 0x17000F0E RID: 3854
		// (get) Token: 0x06005126 RID: 20774 RVA: 0x0001A748 File Offset: 0x00018948
		// (set) Token: 0x06005127 RID: 20775 RVA: 0x0001A750 File Offset: 0x00018950
		[JsonProperty("leaderboardID")]
		public string LeaderboardId { get; set; }

		// Token: 0x17000F0F RID: 3855
		// (get) Token: 0x06005128 RID: 20776 RVA: 0x0001A759 File Offset: 0x00018959
		// (set) Token: 0x06005129 RID: 20777 RVA: 0x0001A761 File Offset: 0x00018961
		[JsonProperty("tournamentType")]
		public int TournamentType { get; set; }

		// Token: 0x17000F10 RID: 3856
		// (get) Token: 0x0600512A RID: 20778 RVA: 0x0001A76A File Offset: 0x0001896A
		// (set) Token: 0x0600512B RID: 20779 RVA: 0x0001A772 File Offset: 0x00018972
		[JsonProperty("startTime")]
		public long StartTime { get; set; }

		// Token: 0x17000F11 RID: 3857
		// (get) Token: 0x0600512C RID: 20780 RVA: 0x0001A77B File Offset: 0x0001897B
		// (set) Token: 0x0600512D RID: 20781 RVA: 0x0001A783 File Offset: 0x00018983
		[JsonProperty("finishTime")]
		public long FinishTime { get; set; }

		// Token: 0x17000F12 RID: 3858
		// (get) Token: 0x0600512E RID: 20782 RVA: 0x0001A78C File Offset: 0x0001898C
		// (set) Token: 0x0600512F RID: 20783 RVA: 0x0001A794 File Offset: 0x00018994
		[JsonProperty("isFinished")]
		public bool IsFinished { get; set; }

		// Token: 0x17000F13 RID: 3859
		// (get) Token: 0x06005130 RID: 20784 RVA: 0x0001A79D File Offset: 0x0001899D
		// (set) Token: 0x06005131 RID: 20785 RVA: 0x0001A7A5 File Offset: 0x000189A5
		[JsonProperty("isClaimed")]
		public bool IsClaimed { get; set; }

		// Token: 0x17000F14 RID: 3860
		// (get) Token: 0x06005132 RID: 20786 RVA: 0x0001A7AE File Offset: 0x000189AE
		// (set) Token: 0x06005133 RID: 20787 RVA: 0x0001A7B6 File Offset: 0x000189B6
		[JsonProperty("userScore")]
		public int Score { get; set; }

		// Token: 0x17000F15 RID: 3861
		// (get) Token: 0x06005134 RID: 20788 RVA: 0x0001A7BF File Offset: 0x000189BF
		// (set) Token: 0x06005135 RID: 20789 RVA: 0x0001A7C7 File Offset: 0x000189C7
		[JsonProperty("maxReachableStageScore")]
		public int MaxReachableScore { get; set; }

		// Token: 0x17000F16 RID: 3862
		// (get) Token: 0x06005136 RID: 20790 RVA: 0x0001A7D0 File Offset: 0x000189D0
		// (set) Token: 0x06005137 RID: 20791 RVA: 0x0001A7D8 File Offset: 0x000189D8
		[JsonProperty("players")]
		public List<JetpackRaceWithStageResponseUserModel> Players { get; set; }

		// Token: 0x17000F17 RID: 3863
		// (get) Token: 0x06005138 RID: 20792 RVA: 0x0001A7E1 File Offset: 0x000189E1
		// (set) Token: 0x06005139 RID: 20793 RVA: 0x0001A7E9 File Offset: 0x000189E9
		[JsonProperty("hasUsedLimitlessLife")]
		public bool HasUsedLimitlessLife { get; set; }

		// Token: 0x17000F18 RID: 3864
		// (get) Token: 0x0600513A RID: 20794 RVA: 0x0001A7F2 File Offset: 0x000189F2
		// (set) Token: 0x0600513B RID: 20795 RVA: 0x0001A7FA File Offset: 0x000189FA
		[JsonProperty("currentStage")]
		public int CurrentStage { get; set; }
	}
}
