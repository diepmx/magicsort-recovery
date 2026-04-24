using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x0200052D RID: 1325
	public class TeamUpdateMemberRoleRequestModel
	{
		// Token: 0x1700071F RID: 1823
		// (get) Token: 0x060027D3 RID: 10195 RVA: 0x0000D819 File Offset: 0x0000BA19
		// (set) Token: 0x060027D4 RID: 10196 RVA: 0x0000D821 File Offset: 0x0000BA21
		[JsonProperty("team_id")]
		public string TeamId { get; set; }

		// Token: 0x17000720 RID: 1824
		// (get) Token: 0x060027D5 RID: 10197 RVA: 0x0000D82A File Offset: 0x0000BA2A
		// (set) Token: 0x060027D6 RID: 10198 RVA: 0x0000D832 File Offset: 0x0000BA32
		[JsonProperty("user_public_id")]
		public string UserId { get; set; }

		// Token: 0x17000721 RID: 1825
		// (get) Token: 0x060027D7 RID: 10199 RVA: 0x0000D83B File Offset: 0x0000BA3B
		// (set) Token: 0x060027D8 RID: 10200 RVA: 0x0000D843 File Offset: 0x0000BA43
		[JsonProperty("role")]
		public int Role { get; set; }
	}
}
