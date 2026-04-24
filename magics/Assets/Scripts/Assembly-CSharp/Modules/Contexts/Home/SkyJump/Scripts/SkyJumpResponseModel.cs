using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.SkyJump.Scripts
{
	// Token: 0x020006AA RID: 1706
	public class SkyJumpResponseModel
	{
		// Token: 0x17000967 RID: 2407
		// (get) Token: 0x06003476 RID: 13430 RVA: 0x000115F0 File Offset: 0x0000F7F0
		// (set) Token: 0x06003477 RID: 13431 RVA: 0x000115F8 File Offset: 0x0000F7F8
		[JsonProperty("tournament_id")]
		public string TournamentId { get; set; }

		// Token: 0x17000968 RID: 2408
		// (get) Token: 0x06003478 RID: 13432 RVA: 0x00011601 File Offset: 0x0000F801
		// (set) Token: 0x06003479 RID: 13433 RVA: 0x00011609 File Offset: 0x0000F809
		[JsonProperty("tournament_type")]
		public int TournamentType { get; set; }

		// Token: 0x17000969 RID: 2409
		// (get) Token: 0x0600347A RID: 13434 RVA: 0x00011612 File Offset: 0x0000F812
		// (set) Token: 0x0600347B RID: 13435 RVA: 0x0001161A File Offset: 0x0000F81A
		[JsonProperty("start_time")]
		public long StartTime { get; set; }

		// Token: 0x1700096A RID: 2410
		// (get) Token: 0x0600347C RID: 13436 RVA: 0x00011623 File Offset: 0x0000F823
		// (set) Token: 0x0600347D RID: 13437 RVA: 0x0001162B File Offset: 0x0000F82B
		[JsonProperty("finish_time")]
		public long FinishTime { get; set; }

		// Token: 0x1700096B RID: 2411
		// (get) Token: 0x0600347E RID: 13438 RVA: 0x00011634 File Offset: 0x0000F834
		// (set) Token: 0x0600347F RID: 13439 RVA: 0x0001163C File Offset: 0x0000F83C
		[JsonProperty("is_finished")]
		public bool IsFinished { get; set; }

		// Token: 0x1700096C RID: 2412
		// (get) Token: 0x06003480 RID: 13440 RVA: 0x00011645 File Offset: 0x0000F845
		// (set) Token: 0x06003481 RID: 13441 RVA: 0x0001164D File Offset: 0x0000F84D
		[JsonProperty("is_claimed")]
		public bool IsClaimed { get; set; }

		// Token: 0x1700096D RID: 2413
		// (get) Token: 0x06003482 RID: 13442 RVA: 0x00011656 File Offset: 0x0000F856
		// (set) Token: 0x06003483 RID: 13443 RVA: 0x0001165E File Offset: 0x0000F85E
		[JsonProperty("user_score")]
		public int Score { get; set; }

		// Token: 0x1700096E RID: 2414
		// (get) Token: 0x06003484 RID: 13444 RVA: 0x00011667 File Offset: 0x0000F867
		// (set) Token: 0x06003485 RID: 13445 RVA: 0x0001166F File Offset: 0x0000F86F
		[JsonProperty("user_max_score")]
		public int MaxScoreReached { get; set; }

		// Token: 0x1700096F RID: 2415
		// (get) Token: 0x06003486 RID: 13446 RVA: 0x00011678 File Offset: 0x0000F878
		// (set) Token: 0x06003487 RID: 13447 RVA: 0x00011680 File Offset: 0x0000F880
		[JsonProperty("user_details_by_steps")]
		public Dictionary<string, SkyJumpUserDetailsByStepsResponseModel> SkyJumpUserDetailsBySteps { get; set; }

		// Token: 0x17000970 RID: 2416
		// (get) Token: 0x06003488 RID: 13448 RVA: 0x00011689 File Offset: 0x0000F889
		// (set) Token: 0x06003489 RID: 13449 RVA: 0x00011691 File Offset: 0x0000F891
		[JsonProperty("players_images")]
		public Dictionary<string, string> PlayerImages { get; set; }
	}
}
