using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.DuckFestival.Scripts
{
	// Token: 0x02000A1B RID: 2587
	public class JoinDuckFestivalRequest
	{
		// Token: 0x1700107F RID: 4223
		// (get) Token: 0x06005776 RID: 22390 RVA: 0x0001CA2E File Offset: 0x0001AC2E
		// (set) Token: 0x06005777 RID: 22391 RVA: 0x0001CA36 File Offset: 0x0001AC36
		[JsonProperty("tournament_type")]
		public int TournamentType { get; set; }

		// Token: 0x17001080 RID: 4224
		// (get) Token: 0x06005778 RID: 22392 RVA: 0x0001CA3F File Offset: 0x0001AC3F
		// (set) Token: 0x06005779 RID: 22393 RVA: 0x0001CA47 File Offset: 0x0001AC47
		[JsonProperty("score")]
		public int Score { get; set; }
	}
}
