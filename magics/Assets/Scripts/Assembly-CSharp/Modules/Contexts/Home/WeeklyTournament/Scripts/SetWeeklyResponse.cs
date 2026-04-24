using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.WeeklyTournament.Scripts
{
	// Token: 0x020004D5 RID: 1237
	public class SetWeeklyResponse
	{
		// Token: 0x1700061A RID: 1562
		// (get) Token: 0x060023AC RID: 9132 RVA: 0x0000C133 File Offset: 0x0000A333
		// (set) Token: 0x060023AD RID: 9133 RVA: 0x0000C13B File Offset: 0x0000A33B
		[JsonProperty("statusCode")]
		public bool StatusCode { get; set; }
	}
}
