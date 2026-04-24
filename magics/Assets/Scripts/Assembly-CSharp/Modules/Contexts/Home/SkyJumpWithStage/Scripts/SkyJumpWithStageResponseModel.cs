using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.SkyJumpWithStage.Scripts
{
	// Token: 0x02000673 RID: 1651
	public class SkyJumpWithStageResponseModel
	{
		// Token: 0x170008AD RID: 2221
		// (get) Token: 0x06003193 RID: 12691 RVA: 0x0001055A File Offset: 0x0000E75A
		// (set) Token: 0x06003194 RID: 12692 RVA: 0x00010562 File Offset: 0x0000E762
		[JsonProperty("tournament_id")]
		public string TournamentId { get; set; }

		// Token: 0x170008AE RID: 2222
		// (get) Token: 0x06003195 RID: 12693 RVA: 0x0001056B File Offset: 0x0000E76B
		// (set) Token: 0x06003196 RID: 12694 RVA: 0x00010573 File Offset: 0x0000E773
		[JsonProperty("tournament_type")]
		public int TournamentType { get; set; }

		// Token: 0x170008AF RID: 2223
		// (get) Token: 0x06003197 RID: 12695 RVA: 0x0001057C File Offset: 0x0000E77C
		// (set) Token: 0x06003198 RID: 12696 RVA: 0x00010584 File Offset: 0x0000E784
		[JsonProperty("start_time")]
		public long StartTime { get; set; }

		// Token: 0x170008B0 RID: 2224
		// (get) Token: 0x06003199 RID: 12697 RVA: 0x0001058D File Offset: 0x0000E78D
		// (set) Token: 0x0600319A RID: 12698 RVA: 0x00010595 File Offset: 0x0000E795
		[JsonProperty("finish_time")]
		public long FinishTime { get; set; }

		// Token: 0x170008B1 RID: 2225
		// (get) Token: 0x0600319B RID: 12699 RVA: 0x0001059E File Offset: 0x0000E79E
		// (set) Token: 0x0600319C RID: 12700 RVA: 0x000105A6 File Offset: 0x0000E7A6
		[JsonProperty("is_finished")]
		public bool IsFinished { get; set; }

		// Token: 0x170008B2 RID: 2226
		// (get) Token: 0x0600319D RID: 12701 RVA: 0x000105AF File Offset: 0x0000E7AF
		// (set) Token: 0x0600319E RID: 12702 RVA: 0x000105B7 File Offset: 0x0000E7B7
		[JsonProperty("is_claimed")]
		public bool IsClaimed { get; set; }

		// Token: 0x170008B3 RID: 2227
		// (get) Token: 0x0600319F RID: 12703 RVA: 0x000105C0 File Offset: 0x0000E7C0
		// (set) Token: 0x060031A0 RID: 12704 RVA: 0x000105C8 File Offset: 0x0000E7C8
		[JsonProperty("user_score")]
		public int Score { get; set; }

		// Token: 0x170008B4 RID: 2228
		// (get) Token: 0x060031A1 RID: 12705 RVA: 0x000105D1 File Offset: 0x0000E7D1
		// (set) Token: 0x060031A2 RID: 12706 RVA: 0x000105D9 File Offset: 0x0000E7D9
		[JsonProperty("user_max_step_reached")]
		public int MaxScoreReached { get; set; }

		// Token: 0x170008B5 RID: 2229
		// (get) Token: 0x060031A3 RID: 12707 RVA: 0x000105E2 File Offset: 0x0000E7E2
		// (set) Token: 0x060031A4 RID: 12708 RVA: 0x000105EA File Offset: 0x0000E7EA
		[JsonProperty("user_details_by_steps")]
		public Dictionary<string, SkyJumpWithStageUserDetailsByStepsResponseModel> SkyJumpWithStageUserDetailsBySteps { get; set; }

		// Token: 0x170008B6 RID: 2230
		// (get) Token: 0x060031A5 RID: 12709 RVA: 0x000105F3 File Offset: 0x0000E7F3
		// (set) Token: 0x060031A6 RID: 12710 RVA: 0x000105FB File Offset: 0x0000E7FB
		[JsonProperty("players_images")]
		public Dictionary<string, string> PlayerImages { get; set; }

		// Token: 0x170008B7 RID: 2231
		// (get) Token: 0x060031A7 RID: 12711 RVA: 0x00010604 File Offset: 0x0000E804
		// (set) Token: 0x060031A8 RID: 12712 RVA: 0x0001060C File Offset: 0x0000E80C
		[JsonProperty("stage")]
		public int CurrentStage { get; set; }
	}
}
