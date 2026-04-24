using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x0200052C RID: 1324
	public class TeamLeaveRequestModel
	{
		// Token: 0x1700071E RID: 1822
		// (get) Token: 0x060027D0 RID: 10192 RVA: 0x0000D800 File Offset: 0x0000BA00
		// (set) Token: 0x060027D1 RID: 10193 RVA: 0x0000D808 File Offset: 0x0000BA08
		[JsonProperty("team_id")]
		public string TeamId { get; set; }
	}
}
