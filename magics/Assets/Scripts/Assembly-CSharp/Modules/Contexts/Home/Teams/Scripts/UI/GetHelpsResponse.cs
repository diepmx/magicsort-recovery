using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000532 RID: 1330
	public class GetHelpsResponse : TeamsWebResponse
	{
		// Token: 0x1700072E RID: 1838
		// (get) Token: 0x060027F6 RID: 10230 RVA: 0x0000D940 File Offset: 0x0000BB40
		// (set) Token: 0x060027F7 RID: 10231 RVA: 0x0000D948 File Offset: 0x0000BB48
		[JsonProperty]
		public List<TeamHelpData> Helps { get; set; }
	}
}
