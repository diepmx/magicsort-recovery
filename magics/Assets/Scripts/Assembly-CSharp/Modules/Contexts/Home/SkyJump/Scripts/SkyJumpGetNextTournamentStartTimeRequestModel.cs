using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.SkyJump.Scripts
{
	// Token: 0x020006AF RID: 1711
	public class SkyJumpGetNextTournamentStartTimeRequestModel
	{
		// Token: 0x1700097B RID: 2427
		// (get) Token: 0x060034A3 RID: 13475 RVA: 0x0001176C File Offset: 0x0000F96C
		// (set) Token: 0x060034A4 RID: 13476 RVA: 0x00011774 File Offset: 0x0000F974
		[JsonProperty("tournament_type")]
		public int TournamentType { get; set; }
	}
}
