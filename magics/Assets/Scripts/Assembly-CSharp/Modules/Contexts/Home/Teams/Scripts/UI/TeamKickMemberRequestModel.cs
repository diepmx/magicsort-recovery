using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x0200052B RID: 1323
	public class TeamKickMemberRequestModel
	{
		// Token: 0x1700071C RID: 1820
		// (get) Token: 0x060027CB RID: 10187 RVA: 0x0000D7D6 File Offset: 0x0000B9D6
		// (set) Token: 0x060027CC RID: 10188 RVA: 0x0000D7DE File Offset: 0x0000B9DE
		[JsonProperty("team_id")]
		public string TeamId { get; set; }

		// Token: 0x1700071D RID: 1821
		// (get) Token: 0x060027CD RID: 10189 RVA: 0x0000D7E7 File Offset: 0x0000B9E7
		// (set) Token: 0x060027CE RID: 10190 RVA: 0x0000D7EF File Offset: 0x0000B9EF
		[JsonProperty("user_public_id")]
		public string RequesterId { get; set; }
	}
}
