using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.WeeklyTournament.Scripts
{
	// Token: 0x020004D6 RID: 1238
	public class WeeklyLeaderboardClaimRequest
	{
		// Token: 0x1700061B RID: 1563
		// (get) Token: 0x060023AF RID: 9135 RVA: 0x0000C14C File Offset: 0x0000A34C
		// (set) Token: 0x060023B0 RID: 9136 RVA: 0x0000C154 File Offset: 0x0000A354
		[JsonProperty("Progress")]
		public int Progress { get; set; }
	}
}
