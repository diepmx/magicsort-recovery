using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.SkyJumpWithStage.Scripts
{
	// Token: 0x02000675 RID: 1653
	public class SkyJumpWithStageGetRequestModel
	{
		// Token: 0x170008BB RID: 2235
		// (get) Token: 0x060031B1 RID: 12721 RVA: 0x00010658 File Offset: 0x0000E858
		// (set) Token: 0x060031B2 RID: 12722 RVA: 0x00010660 File Offset: 0x0000E860
		[JsonProperty("tournament_id")]
		public string TournamentId { get; set; }

		// Token: 0x170008BC RID: 2236
		// (get) Token: 0x060031B3 RID: 12723 RVA: 0x00010669 File Offset: 0x0000E869
		// (set) Token: 0x060031B4 RID: 12724 RVA: 0x00010671 File Offset: 0x0000E871
		[JsonProperty("tournament_type")]
		public int TournamentType { get; set; }

		// Token: 0x170008BD RID: 2237
		// (get) Token: 0x060031B5 RID: 12725 RVA: 0x0001067A File Offset: 0x0000E87A
		// (set) Token: 0x060031B6 RID: 12726 RVA: 0x00010682 File Offset: 0x0000E882
		[JsonProperty("score")]
		public int Score { get; set; }
	}
}
