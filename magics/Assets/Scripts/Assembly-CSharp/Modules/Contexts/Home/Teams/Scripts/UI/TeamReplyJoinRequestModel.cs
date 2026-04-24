using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x0200052A RID: 1322
	public class TeamReplyJoinRequestModel
	{
		// Token: 0x17000719 RID: 1817
		// (get) Token: 0x060027C4 RID: 10180 RVA: 0x0000D79B File Offset: 0x0000B99B
		// (set) Token: 0x060027C5 RID: 10181 RVA: 0x0000D7A3 File Offset: 0x0000B9A3
		[JsonProperty("team_id")]
		public string TeamId { get; set; }

		// Token: 0x1700071A RID: 1818
		// (get) Token: 0x060027C6 RID: 10182 RVA: 0x0000D7AC File Offset: 0x0000B9AC
		// (set) Token: 0x060027C7 RID: 10183 RVA: 0x0000D7B4 File Offset: 0x0000B9B4
		[JsonProperty("requester_id")]
		public string RequesterId { get; set; }

		// Token: 0x1700071B RID: 1819
		// (get) Token: 0x060027C8 RID: 10184 RVA: 0x0000D7BD File Offset: 0x0000B9BD
		// (set) Token: 0x060027C9 RID: 10185 RVA: 0x0000D7C5 File Offset: 0x0000B9C5
		[JsonProperty("is_accepted")]
		public bool IsAccepted { get; set; }
	}
}
