using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x0200052F RID: 1327
	public class TeamJoinRequestModel
	{
		// Token: 0x17000724 RID: 1828
		// (get) Token: 0x060027DF RID: 10207 RVA: 0x0000D87E File Offset: 0x0000BA7E
		// (set) Token: 0x060027E0 RID: 10208 RVA: 0x0000D886 File Offset: 0x0000BA86
		[JsonProperty("team_id")]
		public string TeamId { get; set; }
	}
}
