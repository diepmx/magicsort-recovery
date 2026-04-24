using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.JetpackRace.Scripts
{
	// Token: 0x020009AD RID: 2477
	public class JetPackRaceResponseModel
	{
		// Token: 0x17000F8E RID: 3982
		// (get) Token: 0x06005367 RID: 21351 RVA: 0x0001B38E File Offset: 0x0001958E
		// (set) Token: 0x06005368 RID: 21352 RVA: 0x0001B396 File Offset: 0x00019596
		[JsonProperty("tournamentID")]
		public string TournamentId { get; set; }

		// Token: 0x17000F8F RID: 3983
		// (get) Token: 0x06005369 RID: 21353 RVA: 0x0001B39F File Offset: 0x0001959F
		// (set) Token: 0x0600536A RID: 21354 RVA: 0x0001B3A7 File Offset: 0x000195A7
		[JsonProperty("tournamentType")]
		public int TournamentType { get; set; }

		// Token: 0x17000F90 RID: 3984
		// (get) Token: 0x0600536B RID: 21355 RVA: 0x0001B3B0 File Offset: 0x000195B0
		// (set) Token: 0x0600536C RID: 21356 RVA: 0x0001B3B8 File Offset: 0x000195B8
		[JsonProperty("startTime")]
		public long StartTime { get; set; }

		// Token: 0x17000F91 RID: 3985
		// (get) Token: 0x0600536D RID: 21357 RVA: 0x0001B3C1 File Offset: 0x000195C1
		// (set) Token: 0x0600536E RID: 21358 RVA: 0x0001B3C9 File Offset: 0x000195C9
		[JsonProperty("finishTime")]
		public long FinishTime { get; set; }

		// Token: 0x17000F92 RID: 3986
		// (get) Token: 0x0600536F RID: 21359 RVA: 0x0001B3D2 File Offset: 0x000195D2
		// (set) Token: 0x06005370 RID: 21360 RVA: 0x0001B3DA File Offset: 0x000195DA
		[JsonProperty("isFinished")]
		public bool IsFinished { get; set; }

		// Token: 0x17000F93 RID: 3987
		// (get) Token: 0x06005371 RID: 21361 RVA: 0x0001B3E3 File Offset: 0x000195E3
		// (set) Token: 0x06005372 RID: 21362 RVA: 0x0001B3EB File Offset: 0x000195EB
		[JsonProperty("isClaimed")]
		public bool IsClaimed { get; set; }

		// Token: 0x17000F94 RID: 3988
		// (get) Token: 0x06005373 RID: 21363 RVA: 0x0001B3F4 File Offset: 0x000195F4
		// (set) Token: 0x06005374 RID: 21364 RVA: 0x0001B3FC File Offset: 0x000195FC
		[JsonProperty("userScore")]
		public int Score { get; set; }

		// Token: 0x17000F95 RID: 3989
		// (get) Token: 0x06005375 RID: 21365 RVA: 0x0001B405 File Offset: 0x00019605
		// (set) Token: 0x06005376 RID: 21366 RVA: 0x0001B40D File Offset: 0x0001960D
		[JsonProperty("maxReachableScore")]
		public int MaxReachableScore { get; set; }

		// Token: 0x17000F96 RID: 3990
		// (get) Token: 0x06005377 RID: 21367 RVA: 0x0001B416 File Offset: 0x00019616
		// (set) Token: 0x06005378 RID: 21368 RVA: 0x0001B41E File Offset: 0x0001961E
		[JsonProperty("players")]
		public List<JetPackRaceResponseUserModel> Players { get; set; }

		// Token: 0x17000F97 RID: 3991
		// (get) Token: 0x06005379 RID: 21369 RVA: 0x0001B427 File Offset: 0x00019627
		// (set) Token: 0x0600537A RID: 21370 RVA: 0x0001B42F File Offset: 0x0001962F
		[JsonProperty("hasUsedLimitlessLife")]
		public bool HasUsedLimitlessLife { get; set; }
	}
}
