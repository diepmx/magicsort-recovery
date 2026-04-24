using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.SkyJumpWithStage.Scripts
{
	// Token: 0x02000678 RID: 1656
	public class SkyJumpWithStageGetNextTournamentStartTimeRequestModel
	{
		// Token: 0x170008C2 RID: 2242
		// (get) Token: 0x060031C2 RID: 12738 RVA: 0x000106E7 File Offset: 0x0000E8E7
		// (set) Token: 0x060031C3 RID: 12739 RVA: 0x000106EF File Offset: 0x0000E8EF
		[JsonProperty("tournament_type")]
		public int TournamentType { get; set; }
	}
}
