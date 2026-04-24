using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000527 RID: 1319
	public class TeamGetDetailsRequestModel
	{
		// Token: 0x1700070E RID: 1806
		// (get) Token: 0x060027AB RID: 10155 RVA: 0x0000D6C8 File Offset: 0x0000B8C8
		// (set) Token: 0x060027AC RID: 10156 RVA: 0x0000D6D0 File Offset: 0x0000B8D0
		[JsonProperty("team_id")]
		public string TeamId { get; set; }
	}
}
