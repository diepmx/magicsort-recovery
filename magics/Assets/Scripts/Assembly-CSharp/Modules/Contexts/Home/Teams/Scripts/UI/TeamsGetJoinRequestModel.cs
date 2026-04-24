using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000530 RID: 1328
	public class TeamsGetJoinRequestModel
	{
		// Token: 0x17000725 RID: 1829
		// (get) Token: 0x060027E2 RID: 10210 RVA: 0x0000D897 File Offset: 0x0000BA97
		// (set) Token: 0x060027E3 RID: 10211 RVA: 0x0000D89F File Offset: 0x0000BA9F
		[JsonProperty("team_id")]
		public string TeamId { get; set; }
	}
}
