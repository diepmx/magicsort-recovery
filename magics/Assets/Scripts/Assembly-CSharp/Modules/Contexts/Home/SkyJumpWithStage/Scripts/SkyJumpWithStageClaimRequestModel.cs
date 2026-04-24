using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.SkyJumpWithStage.Scripts
{
	// Token: 0x02000676 RID: 1654
	public class SkyJumpWithStageClaimRequestModel
	{
		// Token: 0x170008BE RID: 2238
		// (get) Token: 0x060031B8 RID: 12728 RVA: 0x00010693 File Offset: 0x0000E893
		// (set) Token: 0x060031B9 RID: 12729 RVA: 0x0001069B File Offset: 0x0000E89B
		[JsonProperty("tournament_id")]
		public string TournamentId { get; set; }

		// Token: 0x170008BF RID: 2239
		// (get) Token: 0x060031BA RID: 12730 RVA: 0x000106A4 File Offset: 0x0000E8A4
		// (set) Token: 0x060031BB RID: 12731 RVA: 0x000106AC File Offset: 0x0000E8AC
		[JsonProperty("tournament_type")]
		public int TournamentType { get; set; }

		// Token: 0x170008C0 RID: 2240
		// (get) Token: 0x060031BC RID: 12732 RVA: 0x000106B5 File Offset: 0x0000E8B5
		// (set) Token: 0x060031BD RID: 12733 RVA: 0x000106BD File Offset: 0x0000E8BD
		[JsonProperty("score")]
		public int Score { get; set; }
	}
}
