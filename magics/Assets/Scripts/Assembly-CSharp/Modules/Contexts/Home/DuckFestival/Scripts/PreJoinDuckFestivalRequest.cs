using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.DuckFestival.Scripts
{
	// Token: 0x02000A1A RID: 2586
	public class PreJoinDuckFestivalRequest
	{
		// Token: 0x1700107E RID: 4222
		// (get) Token: 0x06005773 RID: 22387 RVA: 0x0001CA15 File Offset: 0x0001AC15
		// (set) Token: 0x06005774 RID: 22388 RVA: 0x0001CA1D File Offset: 0x0001AC1D
		[JsonProperty("tournament_type")]
		public int TournamentType { get; set; }
	}
}
