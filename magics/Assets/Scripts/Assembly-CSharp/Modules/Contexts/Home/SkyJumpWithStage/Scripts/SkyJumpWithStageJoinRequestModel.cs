using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.SkyJumpWithStage.Scripts
{
	// Token: 0x02000677 RID: 1655
	public class SkyJumpWithStageJoinRequestModel
	{
		// Token: 0x170008C1 RID: 2241
		// (get) Token: 0x060031BF RID: 12735 RVA: 0x000106CE File Offset: 0x0000E8CE
		// (set) Token: 0x060031C0 RID: 12736 RVA: 0x000106D6 File Offset: 0x0000E8D6
		[JsonProperty("tournament_type")]
		public int TournamentType { get; set; }
	}
}
