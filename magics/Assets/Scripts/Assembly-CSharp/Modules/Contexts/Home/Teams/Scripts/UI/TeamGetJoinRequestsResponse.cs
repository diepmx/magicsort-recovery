using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000525 RID: 1317
	public class TeamGetJoinRequestsResponse : TeamsWebResponse
	{
		// Token: 0x1700070C RID: 1804
		// (get) Token: 0x060027A5 RID: 10149 RVA: 0x0000D696 File Offset: 0x0000B896
		// (set) Token: 0x060027A6 RID: 10150 RVA: 0x0000D69E File Offset: 0x0000B89E
		[JsonProperty("requests")]
		public List<TeamJoinRequestInfo> Requests { get; set; }
	}
}
