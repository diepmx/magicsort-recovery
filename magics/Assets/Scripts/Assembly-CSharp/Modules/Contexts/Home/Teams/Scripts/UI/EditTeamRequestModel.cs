using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000529 RID: 1321
	public class EditTeamRequestModel : TeamCreateRequestModel
	{
		// Token: 0x17000714 RID: 1812
		// (get) Token: 0x060027B9 RID: 10169 RVA: 0x0000D73E File Offset: 0x0000B93E
		// (set) Token: 0x060027BA RID: 10170 RVA: 0x0000D746 File Offset: 0x0000B946
		[JsonProperty("team_id")]
		public string TeamId { get; set; }

		// Token: 0x17000715 RID: 1813
		// (get) Token: 0x060027BB RID: 10171 RVA: 0x0000D74F File Offset: 0x0000B94F
		// (set) Token: 0x060027BC RID: 10172 RVA: 0x0000D757 File Offset: 0x0000B957
		[JsonProperty("badge")]
		public new int Badge { get; set; }

		// Token: 0x17000716 RID: 1814
		// (get) Token: 0x060027BD RID: 10173 RVA: 0x0000D760 File Offset: 0x0000B960
		// (set) Token: 0x060027BE RID: 10174 RVA: 0x0000D768 File Offset: 0x0000B968
		[JsonProperty("description")]
		public new string Description { get; set; }

		// Token: 0x17000717 RID: 1815
		// (get) Token: 0x060027BF RID: 10175 RVA: 0x0000D771 File Offset: 0x0000B971
		// (set) Token: 0x060027C0 RID: 10176 RVA: 0x0000D779 File Offset: 0x0000B979
		[JsonProperty("level_requirement")]
		public new int LevelRequirement { get; set; }

		// Token: 0x17000718 RID: 1816
		// (get) Token: 0x060027C1 RID: 10177 RVA: 0x0000D782 File Offset: 0x0000B982
		// (set) Token: 0x060027C2 RID: 10178 RVA: 0x0000D78A File Offset: 0x0000B98A
		[JsonProperty("is_open_team")]
		public new bool IsOpen { get; set; }
	}
}
