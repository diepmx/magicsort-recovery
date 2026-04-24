using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000535 RID: 1333
	public class ChangeTeamRequestModel
	{
		// Token: 0x17000732 RID: 1842
		// (get) Token: 0x06002801 RID: 10241 RVA: 0x0000D99C File Offset: 0x0000BB9C
		// (set) Token: 0x06002802 RID: 10242 RVA: 0x0000D9A4 File Offset: 0x0000BBA4
		[JsonProperty("current_team_id")]
		public string CurrentTeamId { get; set; }

		// Token: 0x17000733 RID: 1843
		// (get) Token: 0x06002803 RID: 10243 RVA: 0x0000D9AD File Offset: 0x0000BBAD
		// (set) Token: 0x06002804 RID: 10244 RVA: 0x0000D9B5 File Offset: 0x0000BBB5
		[JsonProperty("changed_team_id")]
		public string NewTeamId { get; set; }
	}
}
